using System.Text;

namespace Velle.Docs;

internal static class LlmDocumentation
{
    private sealed record MarkdownPage(string File, string Title, string Description, string Body);

    public static void Add(GeneratedFiles output, IReadOnlyList<BlazorComponentDoc> blazorComponents, string version,
        string blazorVersion, string guide, IReadOnlyList<TokenFile> tokens, IReadOnlyList<UtilitySection> utilities)
    {
        MarkdownPage[] reference =
        [
            new("guide.md", "Guide", "Velle.Blazor installation, Static SSR + Alpine.js CSP architecture, and static web asset paths", guide),
            new("tokens.md", "Tokens", "Design tokens: colors, typography, sizes, borders, shadows, animations", Tokens(tokens)),
            new("utilities.md", "Utilities", "Utility classes for layout, spacing, typography and color", Utilities(utilities)),
        ];

        var intro = "# Velle\n\n" +
            "> Blazor Static SSR component library (`Velle.Blazor`) built on plain CSS design tokens, utilities, and Alpine.js CSP — interactive modals, tabs, and datepickers without a SignalR circuit or WebAssembly runtime.\n\n" +
            $"Velle.Blazor {blazorVersion} (CSS registry {version}). Load styles in `Components/App.razor` with `<VelleStyles IncludeDatepicker=\"true\" />`; " +
            "`blazor.web.js` automatically loads `_content/Velle.Blazor/Velle.Blazor.lib.module.js`.\n";
        var index = new StringBuilder(intro);
        var full = new StringBuilder(intro);

        AddSection("Docs", reference);

        foreach (var category in BlazorComponents.Categories.Prepend("Setup"))
        {
            var pages = blazorComponents
                .Where(component => component.Category == category)
                .OrderBy(component => component.Name, StringComparer.Ordinal)
                .Select(component => new MarkdownPage(
                    component.Slug + ".md",
                    component.Name,
                    component.Summary,
                    BlazorComponentReference(component)))
                .ToArray();
            if (pages.Length > 0)
            {
                AddSection(category, pages);
            }
        }

        index.Append("\n## Optional\n\n")
            .Append($"- [Full reference]({Documentation.SiteUrl}llms-full.txt): every page above in one file\n")
            .Append($"- [Source]({Documentation.Repository}): `src/Velle.Blazor/` contains the Razor Class Library and `registry/components/<name>/` contains the CSS source\n");
        output.Add("llms.txt", index.ToString());
        output.Add("llms-full.txt", full.ToString());

        void AddSection(string title, IEnumerable<MarkdownPage> pages)
        {
            index.Append($"\n## {title}\n\n");
            foreach (var page in pages)
            {
                index.Append($"- [{page.Title}]({Documentation.SiteUrl}{page.File}): {page.Description}\n");
                full.Append('\n').Append(page.Body);
                output.Add(page.File, page.Body);
            }
        }
    }

    private static string BlazorComponentReference(BlazorComponentDoc component)
    {
        var body = new StringBuilder()
            .Append($"# {component.Name}\n\n{component.Summary}\n\nNamespace: `Velle.Blazor`.\n");

        if (component.Parameters.Length > 0)
        {
            body.Append("\n## Parameters\n\n");
            AppendParameters(body, component.Parameters);
        }

        foreach (var companion in component.Companions)
        {
            body.Append($"\n## {companion.Name}\n\n{companion.Summary}\n\n");
            if (companion.Parameters.Length > 0)
            {
                AppendParameters(body, companion.Parameters);
            }
        }

        foreach (var type in component.Types)
        {
            body.Append($"\n## {type.Name} ({type.Kind})\n\n{type.Description}\n\n");
            foreach (var member in type.Members)
                body.Append($"- `{member.Name}`: {member.Description}\n");
        }

        if (component.Notes.Length > 0)
        {
            body.Append("\n## Static SSR & behavior notes\n\n");
            foreach (var note in component.Notes)
                body.Append("- ").Append(note).Append('\n');
        }

        if (component.Examples.Length > 0)
            body.Append("\n## Examples\n");
        foreach (var example in component.Examples)
        {
            body.Append($"\n### {example.Title}\n\n");
            if (example.Description.Length > 0)
                body.Append(example.Description).Append("\n\n");
            body.Append($"```razor\n{example.RazorCode}\n```\n");
        }

        return body.ToString();
    }

    private static void AppendParameters(StringBuilder body, IReadOnlyList<BlazorParameterDoc> parameters)
    {
        foreach (var param in parameters)
        {
            var req = param.Required ? " (required)" : $" (default `{param.Default}`)";
            body.Append($"- `{param.Name}` (`{param.Type}`){req}: {param.Description}\n");
        }
    }

    private static string Tokens(IReadOnlyList<TokenFile> files)
    {
        var body = new StringBuilder("# Tokens\n\nDesign tokens are CSS custom properties defined on :root and loaded via `<VelleStyles />`. Use them in your own CSS, e.g. `padding: var(--size-4)`.\n");
        foreach (var file in files)
        {
            body.Append($"\n## {file.Title} ({file.File})\n");
            foreach (var section in file.Sections)
            {
                if (section.Title.Length > 0)
                    body.Append($"\n### {section.Title}\n");
                body.Append('\n');
                foreach (var token in section.Tokens)
                {
                    body.Append($"- `{token.Name}: {token.Value}`");
                    if (token.Comment.Length > 0)
                        body.Append($" ({token.Comment})");
                    body.Append('\n');
                }
            }
        }

        return body.ToString();
    }

    private static string Utilities(IReadOnlyList<UtilitySection> sections)
    {
        var body = new StringBuilder("# Utilities\n\nUtility classes included in `velle.css` via `<VelleStyles />`. Utilities load last so they override component styles.\n");
        foreach (var section in sections)
        {
            body.Append($"\n## {section.Title}\n\n");
            foreach (var rule in section.Rules)
                body.Append($"- `.{rule.Class}` {{ {rule.Declarations} }}\n");
        }

        return body.ToString();
    }
}
