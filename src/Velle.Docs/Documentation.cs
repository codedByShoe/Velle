using System.Text.RegularExpressions;
using Velle.Docs.Examples;
using Velle.Docs.Pages;

namespace Velle.Docs;

internal sealed class Documentation(Registry registry, Bundles bundles, string version, string blazorVersion)
{
    public const string Repository = "https://github.com/codedByShoe/Velle";
    public const string SiteUrl = "https://codedbyshoe.github.io/Velle/";
    private static readonly HashSet<string> FramedBlazorExamples = new(StringComparer.Ordinal) { "layout-sidebar" };

    private readonly ResourceFiles inputs = new("docs/");
    private readonly ResourceFiles blazorAssets = new("blazor-assets/");

    public static string Slugify(string title) =>
        Regex.Replace(title.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');

    public (GeneratedFiles Files, int ComponentCount) Build(string css)
    {
        var outputs = new GeneratedFiles();
        var blazorComponents = BlazorComponents.Load(new BlazorApiReflector(), new ExampleSourceExtractor(inputs));
        var nav = Navigation(blazorComponents);
        var flatNav = nav.SelectMany(group => group.Links).ToArray();
        var blazorGroups = BlazorComponents.Categories
            .Select(category => new BlazorComponentGroup(
                category,
                blazorComponents
                    .Where(component => component.Category == category)
                    .OrderBy(component => component.Name, StringComparer.Ordinal)
                    .ToArray()))
            .Where(group => group.Components.Count > 0)
            .ToArray();

        var site = new Site(version, blazorVersion, Repository, nav, blazorGroups);
        var tokens = ReferenceCss.Tokens(registry);
        var utilities = ReferenceCss.Utilities(registry);

        var renderer = new BlazorPreviewRenderer();
        try
        {
            Render(new Page(site, PageKind.Index, "Introduction", "index.html"));
            Render(new Page(site, PageKind.JavaScript, "Alpine & Interop", "javascript.html"));
            Render(new Page(site, PageKind.Tokens, "Tokens", "tokens.html") { Tokens = tokens });
            Render(new Page(site, PageKind.Utilities, "Utilities", "utilities.html") { Utilities = utilities });

            foreach (var blazorComponent in blazorComponents)
            {
                var extraStyles = new List<string>();
                if (blazorComponent.Slug == "velle-datepicker")
                {
                    extraStyles.Add("assets/blazor/lib/flatpickr/flatpickr.min.css");
                    extraStyles.Add("assets/adapters/datepicker.css");
                }
                else if (blazorComponent.Slug == "velle-editor")
                {
                    extraStyles.Add("assets/blazor/lib/lexxy/lexxy.css");
                    extraStyles.Add("assets/blazor/css/editor.css");
                }

                var examples = blazorComponent.Examples.Select(example => RenderBlazorExample(renderer, example)).ToArray();

                Render(new Page(site, PageKind.BlazorComponent, blazorComponent.Name, blazorComponent.Slug + ".html")
                {
                    BlazorComponent = new BlazorComponentPage(blazorComponent, examples, extraStyles),
                });
            }
        }
        finally
        {
            renderer.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        var guide = inputs.ReadText("templates/guide.md")
            .Replace("{{ blazor_version }}", blazorVersion, StringComparison.Ordinal)
            .Replace("{{ version }}", version, StringComparison.Ordinal);
        LlmDocumentation.Add(outputs, blazorComponents, version, blazorVersion, guide, tokens, utilities);

        foreach (var path in inputs.Paths.Where(path => path.StartsWith("assets/", StringComparison.Ordinal)))
            outputs.Add(path, inputs.Read(path));
        foreach (var path in blazorAssets.Paths)
            outputs.Add("assets/blazor/" + path, blazorAssets.Read(path));
        foreach (var path in bundles.Adapters(".css"))
            outputs.Add("assets/adapters/" + Path.GetFileName(path), bundles.Adapter(path));

        outputs.Add("assets/velle.css", css);
        outputs.Add("assets/images/avatar.svg", registry.Read("components/avatar/avatar.svg"));
        outputs.Add(".nojekyll", Array.Empty<byte>());
        return (outputs, blazorComponents.Count);

        void Render(Page page)
        {
            var index = Array.FindIndex(flatNav, link => link.Href == page.Href);
            if (index > 0) page.Previous = flatNav[index - 1];
            if (index >= 0 && index + 1 < flatNav.Length) page.Next = flatNav[index + 1];

            var html = renderer.RenderDocument<DocsLayout>(new Dictionary<string, object?> { ["Page"] = page });
            outputs.Add(page.Href, html);
        }
    }

    private static IReadOnlyList<NavGroup> Navigation(IReadOnlyList<BlazorComponentDoc> blazorComponents)
    {
        var groups = new List<NavGroup>
        {
            new("Getting started",
            [
                new("Introduction", "index.html"),
                new(SidebarLabel("VelleStyles"), "velle-styles.html", "Setup", "VelleStyles"),
                new("Alpine & Interop", "javascript.html"),
                new("Tokens", "tokens.html"),
                new("Utilities", "utilities.html"),
            ]),
        };

        foreach (var category in BlazorComponents.Categories)
        {
            var links = blazorComponents
                .Where(component => component.Category == category)
                .Select(component => new NavLink(SidebarLabel(component.Name), component.Slug + ".html", "", component.Name))
                .OrderBy(link => link.Title, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            if (links.Length > 0)
            {
                groups.Add(new NavGroup(category, links));
            }
        }

        return groups;
    }

    private static string SidebarLabel(string componentName)
    {
        var trimmed = componentName.StartsWith("Velle", StringComparison.Ordinal)
            ? componentName["Velle".Length..]
            : componentName;
        var spaced = Regex.Replace(trimmed, "(?<=[a-z])(?=[A-Z])", " ");
        return Regex.Replace(spaced, @"\bOtp\b", "OTP");
    }

    private static RenderedBlazorExample RenderBlazorExample(BlazorPreviewRenderer renderer, BlazorExampleDoc example)
    {
        if (!example.HasPreview)
        {
            return new RenderedBlazorExample(example.Id, example.Title, example.Description, "", "", "", example.RazorCode);
        }

        var html = renderer.Render<ElementExamples>(example.Id);
        if (html.Length == 0) html = renderer.Render<FormExamples>(example.Id);
        if (html.Length == 0) html = renderer.Render<OverlayLayoutBehaviorExamples>(example.Id);

        if (html.Length == 0)
        {
            throw new InvalidDataException($"Blazor preview '{example.Id}' rendered empty HTML.");
        }

        if (FramedBlazorExamples.Contains(example.Id))
        {
            var frameDoc = renderer.RenderDocument<PreviewFrame>(new Dictionary<string, object?> { ["Html"] = html });
            return new RenderedBlazorExample(example.Id, example.Title, example.Description, "", frameDoc, "22rem", example.RazorCode);
        }

        return new RenderedBlazorExample(example.Id, example.Title, example.Description, html, "", "", example.RazorCode);
    }
}

public enum PageKind
{
    Index,
    JavaScript,
    Tokens,
    Utilities,
    BlazorComponent,
}

public sealed record Site(
    string Version,
    string BlazorVersion,
    string Repo,
    IReadOnlyList<NavGroup> Nav,
    IReadOnlyList<BlazorComponentGroup> BlazorGroups);
public sealed record BlazorComponentGroup(string Title, IReadOnlyList<BlazorComponentDoc> Components);
public sealed record NavGroup(string Title, IReadOnlyList<NavLink> Links);
public sealed record NavLink(string Title, string Href, string Badge = "", string SearchTerms = "");

public sealed record Page(Site Site, PageKind Kind, string Title, string Href)
{
    public BlazorComponentPage? BlazorComponent { get; init; }
    public IReadOnlyList<TokenFile> Tokens { get; init; } = [];
    public IReadOnlyList<UtilitySection> Utilities { get; init; } = [];
    public NavLink? Previous { get; set; }
    public NavLink? Next { get; set; }
}

public sealed record BlazorComponentPage(
    BlazorComponentDoc Metadata,
    IReadOnlyList<RenderedBlazorExample> Examples,
    IReadOnlyList<string> Stylesheets);

public sealed record RenderedBlazorExample(
    string Id,
    string Title,
    string Description,
    string PreviewHtml,
    string FrameDoc,
    string FrameHeight,
    string RazorCode);
