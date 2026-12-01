using System.Text.RegularExpressions;
using Velle.Blazor;

namespace Velle.Docs;

public sealed record BlazorComponentDoc(
    string Slug,
    string Name,
    string Category,
    string Summary,
    string[] Badges,
    BlazorExampleDoc[] Examples,
    BlazorParameterDoc[] Parameters,
    BlazorCompanionDoc[] Companions,
    BlazorTypeDoc[] Types,
    string[] Notes);

public sealed record BlazorExampleDoc(
    string Id,
    string Title,
    string Description,
    string RazorCode,
    bool HasPreview = true);

public sealed record BlazorParameterDoc(
    string Name,
    string Type,
    bool Required,
    string Default,
    string Description);

public sealed record BlazorCompanionDoc(
    string Name,
    string Summary,
    BlazorParameterDoc[] Parameters);

public sealed record BlazorTypeDoc(
    string Name,
    string Kind,
    string Description,
    BlazorMemberDoc[] Members);

public sealed record BlazorMemberDoc(string Name, string Description);

internal static class BlazorComponents
{
    private static readonly Regex KebabBoundary = new("(?<=[a-z0-9])(?=[A-Z])", RegexOptions.Compiled);

    public static readonly string[] Categories = ["Elements", "Forms", "Overlays", "Layout", "Behaviors"];

    private sealed record ExampleSpec(
        string Id,
        string Title,
        string Description,
        string? CodeOverride = null,
        bool HasPreview = true);

    private sealed record ComponentSpec(
        Type ComponentType,
        string Category,
        string[] Badges,
        ExampleSpec[] Examples,
        string[]? Notes = null,
        Type[]? Companions = null,
        Type[]? ExtraTypes = null);

    private static readonly ComponentSpec[] Specs =
    [
        // Setup
        new(typeof(VelleStyles), "Setup",
            ["Blazor Static SSR", "Head Asset Helper"],
            [
                new("basic-styles", "Include core and optional stylesheets",
                    "Place <VelleStyles /> inside <head> in Components/App.razor. It resolves fingerprinted URLs via Blazor's built-in Assets collection.",
                    CodeOverride: """
                        <head>
                            <meta charset="utf-8" />
                            <meta name="viewport" content="width=device-width, initial-scale=1" />
                            <base href="/" />
                            <VelleStyles IncludeDatepicker="true" IncludeEditor="true" />
                            <link rel="stylesheet" href="@Assets["app.css"]" />
                            <HeadOutlet />
                        </head>
                        """,
                    HasPreview: false),
            ],
            Notes:
            [
                "Requires app.MapStaticAssets() in Program.cs so @Assets[...] resolves fingerprinted static web assets.",
                "JavaScript loads automatically through blazor.web.js via _content/Velle.Blazor/Velle.Blazor.lib.module.js.",
            ]),

        // Elements
        new(typeof(VelleAccordion), "Elements",
            ["Blazor Static SSR", "Native HTML"],
            [new("accordion-basic", "Exclusive accordion group", "Set GroupName so only one section stays open at a time using native <details name=\"...\">.")],
            Notes: ["Zero JavaScript required; animations degrade gracefully when ::details-content is unavailable."]),

        new(typeof(VelleAlert), "Elements",
            ["Blazor Static SSR"],
            [new("alert-variants", "Default and negative alerts", "Combine Title, Icon, Variant, and optional Action slots.")]),

        new(typeof(VelleAvatar), "Elements",
            ["Blazor Static SSR"],
            [new("avatar-basic", "Images, initials, sizes, and status badges", "Pass Src for an image or Initials for text fallback. Wrap multiple avatars in <VelleAvatarGroup> to overlap them.")],
            Notes: ["Use <VelleAvatarGroup> to render overlapping avatar rows."],
            Companions: [typeof(VelleAvatarGroup)]),

        new(typeof(VelleBadge), "Elements",
            ["Blazor Static SSR"],
            [new("badge-variants", "Variants and links", "Set Href to render a clickable <a> badge.")]),

        new(typeof(VelleBreadcrumb), "Elements",
            ["Blazor Static SSR"],
            [new("breadcrumb-basic", "Hierarchy trail", "Omit Href on the final item to mark the active page.")]),

        new(typeof(VelleButton), "Elements",
            ["Blazor Static SSR"],
            [new("button-variants", "Variants, sizes, and links", "Set Type=\"submit\" inside an EditForm, or set Href to render a styled <a> link.")]),

        new(typeof(VelleCard), "Elements",
            ["Blazor Static SSR"],
            [new("card-basic", "Card with header, body, and footer", "Use Title and Description for standard cards, or Header for custom layouts.")]),

        new(typeof(VelleCarousel), "Elements",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("carousel-basic", "Scroll-snap slide carousel", "Compose VelleCarousel with VelleCarouselItem slides. ArrowLeft and ArrowRight scroll between items.")],
            Notes: ["Uses native CSS scroll-snap on .carousel__content with smooth horizontal scrolling via Alpine.js."],
            Companions: [typeof(VelleCarouselItem)]),

        new(typeof(VelleChart), "Elements",
            ["Blazor Static SSR", "Alpine.js CSP", "Chart.js (Lazy)"],
            [new("chart-basic", "Bar and line charts with C# data objects", "Chart.js (vendored locally) is dynamically imported only on pages that render <VelleChart> — zero bytes downloaded otherwise.")],
            Notes:
            [
                "Destroys and recreates cleanly across Blazor enhanced navigations and updates theme colors on velle:color-scheme:change.",
                "Dispatches a bubbling velle:chart:ready CustomEvent with { detail: { chart } } for advanced customization.",
            ]),

        new(typeof(VelleCollapsible), "Elements",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("collapsible-basic", "Disclosure with external toggle button", "Set TriggerText (or a custom Trigger fragment) to control the disclosure from outside the <summary>.")],
            Notes: ["Works without JavaScript via native <details> while Alpine enables programmatic open(), close(), and toggle() triggers."]),

        new(typeof(VelleGroup), "Elements",
            ["Blazor Static SSR"],
            [new("group-basic", "Segmented button group", "Supports Horizontal (default) and Vertical orientations.")]),

        new(typeof(VelleIcon), "Elements",
            ["Blazor Static SSR", "Full Lucide Set (2,400+)"],
            [
                new("icon-basic", "Use any Lucide icon by name",
                    "Pass any icon name from lucide.dev/icons — VelleIcon resolves it server-side from an embedded Brotli catalog and emits clean inline SVG."),
                new("icon-gallery", "Popular icon quick-pick gallery",
                    "Click any tile below to copy its Razor tag. Every icon on lucide.dev/icons works the exact same way — over 2,400 icons are embedded with zero client CSS overhead.",
                    CodeOverride: """
                        @* Browse all 2,400+ names at https://lucide.dev/icons *@
                        <VelleIcon Name="pencil" />
                        <VelleIcon Name="trash-2" />
                        <VelleIcon Name="grip-vertical" />
                        """),
                new("icon-custom", "Sizing, coloring, stroke width, and custom SVGs",
                    "Override --icon-size, --icon-color, or StrokeWidth. For non-Lucide custom brand icons, define one CSS rule with --svg and VelleIcon falls back to <span class=\"icon icon--...\"> automatically."),
            ],
            Notes:
            [
                "All 2,400+ Lucide icons are stored in a single ~77 KB Brotli-compressed embedded resource inside Velle.Blazor.dll — browsers only receive the ~100 bytes of SVG for icons actually rendered on the page.",
                "Works automatically across VelleAlert, VelleMenuItem, VelleCommandItem, VelleListRow, and VelleFlash via their Icon parameter.",
                "The spinning \"loading\" icon and any user-defined .icon--* CSS masks continue to render as <span class=\"icon icon--...\">.",
            ],
            ExtraTypes: [typeof(VelleIcons)]),

        new(typeof(VelleKbd), "Elements",
            ["Blazor Static SSR"],
            [new("kbd-basic", "Inline shortcuts", "Set Tooltip=\"true\" for dark or inverted button/tooltip surfaces.")]),

        new(typeof(VelleList), "Elements",
            ["Blazor Static SSR"],
            [new("list-basic", "Rows with variants and links", "Use VelleListRow inside VelleList. Set Href for link rows or Selectable=\"true\" for checkbox/radio rows.")],
            Companions: [typeof(VelleListRow)]),

        new(typeof(VellePagination), "Elements",
            ["Blazor Static SSR"],
            [new("pagination-basic", "Pagination with automatic windowing", "Supply CurrentPage, TotalPages, and a PageUrl generator for enhanced Static SSR navigation.")],
            Notes: ["Generates standard <a> links so Blazor enhanced navigation patches paginated tables smoothly without full reloads."]),

        new(typeof(VelleProgress), "Elements",
            ["Blazor Static SSR", "Native HTML"],
            [new("progress-basic", "Determinate, labeled, and indeterminate", "Omit Value to render an indeterminate loading bar.")]),

        new(typeof(VelleSeparator), "Elements",
            ["Blazor Static SSR"],
            [new("separator-basic", "Horizontal and vertical dividers", "Use Orientation=\"VelleOrientation.Vertical\" inside flex rows.")]),

        new(typeof(VelleSkeleton), "Elements",
            ["Blazor Static SSR"],
            [new("skeleton-basic", "Avatar and text placeholders", "Size with Width/Height parameters or utility classes.")],
            Notes: ["Pairs cleanly with Blazor Static SSR [StreamRendering] loading templates."]),

        new(typeof(VelleSortable), "Elements",
            ["Blazor Static SSR", "Alpine.js CSP", "@alpinejs/sort"],
            [new("sortable-basic", "Drag handles and EditForm order sync", "Set OrderName to keep a hidden input synced with comma-separated item keys, or set Url to PATCH order changes directly.")],
            Notes: ["Powered by @alpinejs/sort (vendored locally) and dispatches bubbling velle:sortable:move, velle:sortable:success, and velle:sortable:error events."],
            Companions: [typeof(VelleSortableItem), typeof(VelleSortableHandle)]),

        new(typeof(VelleTable), "Elements",
            ["Blazor Static SSR"],
            [new("table-basic", "Structured table with caption and footer", "Automatically wraps <table> in an overflow-i-auto container.")]),

        new(typeof(VelleTabs), "Elements",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("tabs-basic", "Tabbed sections in Static SSR", "Pass an ordered list of VelleTab records so both the tablist header and tabpanels render in a single deterministic server pass.")],
            Notes:
            [
                "Why Items instead of child <VelleTabItem> tags? In Blazor Static SSR, child components render after their parent, so passing Items ensures the role=\"tablist\" buttons and role=\"tabpanel\" panels render cleanly in one server pass.",
                "Supports ArrowLeft, ArrowRight, Home, and End keyboard navigation with wrapping focus.",
            ]),

        // Forms
        new(typeof(VelleAutosave), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("autosave-basic", "Enhanced EditForm autosave", "Set Mode=\"Submit\" to invoke form.requestSubmit() through Blazor's Enhanced EditForm pipeline, or Mode=\"Fetch\" for silent background saves.")],
            Notes: ["Flushes pending dirty changes cleanly if the component is torn down during navigation."]),

        new(typeof(VelleCheckAll), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("check-all-basic", "Master and dependant checkboxes", "Mark the master checkbox with data-velle-check-all-dependee and each child checkbox with data-velle-check-all-dependant.")],
            Notes: ["Automatically sets indeterminate = true on mount when only some dependants are initially checked."]),

        new(typeof(VelleCombobox), "Forms",
            ["Blazor Static SSR", "EditForm Ready"],
            [new("combobox-basic", "Bound select with option groups", "Options sharing a Group string are automatically wrapped in <optgroup> elements.")],
            Notes: ["Automatically sets aria-invalid=\"true\" and merges EditContext validation classes inside an EditForm."]),

        new(typeof(VelleDatepicker), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "Bundled Flatpickr"],
            [
                new("datepicker-editform", "Bound to DateOnly in an enhanced EditForm",
                    "Pass For=\"() => Input!.Date\" to format DateOnly/DateTime/TimeOnly automatically and mirror EditContext validation state (aria-invalid and CSS classes) onto the visible input."),
                new("datepicker-range", "Date range and time modes with strongly-typed enums",
                    "Use VelleDatepickerType and VelleDatepickerMode enums for compile-time safety."),
            ],
            Notes:
            [
                "Include <VelleStyles IncludeDatepicker=\"true\" /> in App.razor to load Flatpickr's base CSS and Velle's theme.",
                "Flatpickr's JS is bundled locally under _content/Velle.Blazor/lib/flatpickr/ and lazy-loaded on mount.",
            ]),

        new(typeof(VelleDropzone), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("dropzone-basic", "Validated multi-file dropzone", "Synchronizes accepted files back into the native <input type=\"file\"> via DataTransfer so standard multipart POST works out of the box.")],
            Notes: ["Dispatches a bubbling velle:dropzone:change CustomEvent with { detail: { files, rejected } } whenever the queue changes."]),

        new(typeof(VelleDualRange), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "EditContext Ready"],
            [new("dual-range-basic", "Price range slider", "Bind MinName/MaxName (and optional MinFor/MaxFor expressions) for Static SSR form submission.")],
            Notes: ["Re-initializes cleanly on velle-enhanced-load so server-updated bounds repaint immediately."]),

        new(typeof(VelleEditor), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "Lexxy (Lazy)", "EditContext Ready"],
            [new("editor-basic", "EditForm integration with Markdown shortcuts and .NET uploads", "Enable <VelleStyles IncludeEditor=\"true\" /> in App.razor. Pass UploadUrl to enable file/image attachments backed by any ASP.NET Core Minimal API endpoint returning VelleAttachmentResult.")],
            Notes:
            [
                "Lexxy JS is lazy-loaded only on pages containing <VelleEditor>; add <VelleStyles IncludeEditor=\"true\" /> in App.razor for its Velle-themed stylesheet.",
                "Automatically normalizes empty <p><br></p> state to \"\" so ASP.NET Core [Required] validation works accurately.",
                "Forwards the nearest form's __RequestVerificationToken header automatically when uploading attachments to UploadUrl.",
            ],
            ExtraTypes: [typeof(VelleAttachmentResult)]),

        new(typeof(VelleFormHelper), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("form-helper-basic", "Debounced search form", "Wrap a GET search form in VelleFormHelper and wire x-on:input=\"debouncedSubmit\" on the search input.")],
            Notes: ["Mark a submit button with data-velle-form-submit to toggle its disabled state via x-on:input=\"validate\"."]),

        new(typeof(VelleInput), "Forms",
            ["Blazor Static SSR", "EditForm Ready"],
            [new("input-basic", "Text, email, and multiline textarea", "Pass For=\"() => Input!.Email\" inside an EditForm for automatic value rendering and aria-invalid validation styling.")],
            Notes: ["Automatically sets aria-invalid=\"true\" and merges EditContext.FieldCssClass(...) when validation messages exist."]),

        new(typeof(VelleInputClearable), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "EditForm Ready"],
            [new("clearable-basic", "Clearable search input", "Uses CSS :placeholder-shown to hide the clear button when empty and Alpine.js CSP to clear and refocus on click.")]),

        new(typeof(VelleInputCopyable), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("copyable-basic", "Copyable API token", "Copies Value to navigator.clipboard and triggers Velle's .input--copied animation.")]),

        new(typeof(VelleInputMask), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "@alpinejs/mask", "EditContext Ready"],
            [new("input-mask-basic", "Pattern and money masks", "Use Mode=\"Pattern\" (9 = digit, a = letter, * = alphanumeric) or Mode=\"Money\" for dynamic thousands/decimal formatting.")],
            Notes: ["Uses the officially vendored @alpinejs/mask plugin — zero npm setup or external CDN required."]),

        new(typeof(VelleInputOtp), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "EditForm Ready"],
            [new("otp-basic", "6-digit OTP split into two groups", "Set GroupSize=\"3\" to insert a visual divider between groups, and Pattern to control allowed characters.")],
            Notes: ["Dispatches a bubbling velle:input-otp:complete CustomEvent with { detail: { value } } when all slots are filled."]),

        new(typeof(VelleInputRevealable), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP", "EditForm Ready"],
            [new("revealable-basic", "Password input with visibility toggle", "Integrates with EditForm and EditContext validation state.")]),

        new(typeof(VelleSwitch), "Forms",
            ["Blazor Static SSR", "EditForm Ready"],
            [new("switch-basic", "Basic and described switches", "Includes a hidden false fallback input by default so unchecking a true-default switch binds false on POST.")]),

        new(typeof(VelleToggle), "Forms",
            ["Blazor Static SSR", "EditForm Ready"],
            [new("toggle-basic", "Single toggle and formatting toolbar", "Combine multiple VelleToggle controls inside <VelleGroup>.")]),

        new(typeof(VelleUploadPreview), "Forms",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("upload-preview-basic", "Avatar upload with live preview", "Displays a local object URL immediately on file selection and resets back to DefaultImage when cleared.")],
            Notes: ["Automatically revokes object URLs once the preview <img> finishes loading to prevent memory leaks."]),

        // Overlays
        new(typeof(VelleCommand), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("command-basic", "Searchable command menu", "Nest VelleCommandGroup, VelleCommandItem, and VelleCommandSeparator inside VelleCommand.")],
            Notes: ["Dispatches a bubbling velle:command:select CustomEvent with { detail: { item, value } } when an item is activated."],
            Companions: [typeof(VelleCommandGroup), typeof(VelleCommandItem), typeof(VelleCommandSeparator)]),

        new(typeof(VelleConfirm), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("confirm-basic", "Global confirmation dialog in MainLayout", "Mount one <VelleConfirm /> in your layout, then add data-confirm to any destructive button, form, or link.")],
            Notes: ["Intercepts form submit events and link/button clicks in capture phase, re-submitting cleanly via requestSubmit() once confirmed."]),

        new(typeof(VelleContextMenu), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("context-menu-basic", "Right-click trigger surface", "Wrap any target surface in VelleContextMenu and supply VelleMenuItem entries via MenuContent.")],
            Notes: ["Reuses VelleMenu keyboard roving focus and automatically clamps popover coordinates within the viewport."]),

        new(typeof(VelleDialog), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [
                new("dialog-form", "Dialog with an enhanced EditForm",
                    "Bind Open to a server boolean so validation errors keep the modal open after an enhanced POST, while successful submissions close it cleanly."),
                new("dialog-custom-chrome", "Custom trigger and footer slots",
                    "Supply Trigger or Footer fragments when you need custom button variants, destructive styling, or <form method=\"dialog\"> actions."),
            ],
            Notes:
            [
                "Alpine syncs native modal state on velle-enhanced-load so Blazor DOM patches never leave a modal stuck in the top layer.",
                "Native Escape, backdrop clicks, and <form method=\"dialog\"> buttons fire the close event and reset data-velle-open.",
            ]),

        new(typeof(VelleDropdown), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("dropdown-basic", "Dropdown with headers, shortcuts, and separators", "Compose VelleMenuHeader, VelleMenuItem, and VelleMenuSeparator inside <VelleDropdown>.")],
            Notes: ["Button menu items inside <VelleDropdown> automatically close the dropdown on click via cascaded popovertarget."]),

        new(typeof(VelleFlash), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("flash-basic", "Render a toast after a form post", "Conditionally render <VelleFlash> when a server submit handler sets a status message; hovering or focusing pauses auto-dismiss.")],
            Notes: ["Alpine calls showPopover() on mount and hides the popover when the CSS slide animation finishes."]),

        new(typeof(VelleLightbox), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("lightbox-basic", "Image gallery with lightbox preview", "Wrap thumbnail links in VelleLightbox and VelleLightboxLink. Clicking any link opens the full-resolution image in a modal dialog.")],
            Notes: ["Modifier-clicks (Cmd/Ctrl/Shift/middle-click) bypass the modal so users can open images in a new tab normally."],
            Companions: [typeof(VelleLightboxLink)]),

        new(typeof(VelleMenu), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("menu-basic", "Standalone menu", "Use directly inside custom popovers or sidebars, or via <VelleDropdown>.")],
            Notes: ["Automatically focuses the first enabled item whenever the menu enters the viewport via IntersectionObserver."],
            Companions: [typeof(VelleMenuHeader), typeof(VelleMenuItem), typeof(VelleMenuSeparator)]),

        new(typeof(VellePopover), "Overlays",
            ["Blazor Static SSR", "Native Popover", "Alpine.js CSP"],
            [new("popover-basic", "Click popover and hover tooltip", "Use Placement to anchor above or below the trigger, and TriggerMode=\"VellePopoverTrigger.Hover\" for hover cards or tooltips.")]),

        new(typeof(VelleSheet), "Overlays",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("sheet-basic", "Right-side sheet drawer", "Set Side=\"VelleSheetSide.Left\" for slide-out navigation drawers, or bind Open for server-driven validation reopens.")],
            Notes: ["Reuses the velleDialog Alpine controller so Escape, backdrop clicks, and enhanced form validation behave identically to VelleDialog."]),

        // Layout
        new(typeof(VelleColorScheme), "Layout",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("color-scheme-basic", "Header theme switcher", "Add data-color-scheme to <html> in App.razor and place <VelleColorScheme /> in your navigation bar.")],
            Notes: ["Dispatches a velle:color-scheme:change event on document whenever the theme changes."]),

        new(typeof(VelleLayout), "Layout",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("layout-sidebar", "Collapsible sidebar shell", "Sidebar variant renders #header, #sidebar, and #main with built-in velleToggleClass wiring so any button with x-on:click=\"toggle\" collapses the sidebar.")],
            Notes: ["Pair with <VelleSidebarMenu> inside the Sidebar slot for grouped navigation links and a pinned footer."],
            Companions: [typeof(VelleSidebarMenu)]),

        new(typeof(VelleResizable), "Layout",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("resizable-basic", "Horizontal two-pane split", "Combine VelleResizable, VelleResizablePanel (with optional InitialSize/MinSize/MaxSize), and VelleResizableHandle.")],
            Notes: ["Supports Arrow keys (1% step), Shift+Arrow (10% step), Home, and End on focused handles, and dispatches velle:resizable:resize."],
            Companions: [typeof(VelleResizablePanel), typeof(VelleResizableHandle)]),

        // Behaviors
        new(typeof(VelleAutoAnimate), "Behaviors",
            ["Blazor Static SSR", "CSS Only"],
            [new("auto-animate-basic", "Animated list container", "Wrap dynamic server-rendered lists in VelleAutoAnimate to apply view-transition-name: match-element to direct children.")],
            Notes: ["Pure CSS (.auto-animate > *) with no JavaScript runtime overhead."]),

        new(typeof(VelleAutoSelect), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("auto-select-basic", "Select text on focus/mount", "Wrap an input with autofocus (or set Always=\"true\") so its existing value is pre-selected for quick replacement.")],
            Notes: ["Re-runs automatically on velle-enhanced-load events."]),

        new(typeof(VelleFullscreen), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("fullscreen-basic", "Toggle document or container fullscreen", "Leave TargetSelector null to toggle document.documentElement, or pass any CSS selector such as #preview-stage.")],
            Notes: ["Automatically sets hidden on browsers where Fullscreen API is unavailable."]),

        new(typeof(VelleHotkey), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("hotkey-basic", "Focus search input on '/'", "Use mod+k for Cmd+K on macOS and Ctrl+K on Windows/Linux, or a single key such as '/'.")],
            Notes: ["Ignores shortcuts while focus is inside <input>, <textarea>, <select>, or [contenteditable] elements."]),

        new(typeof(VelleLocalTime), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("local-time-basic", "Localized absolute and relative timestamps", "Outputs an ISO-8601 fallback on the server and upgrades to the user's locale and timezone on mount (and on enhanced loads).")],
            Notes: ["Populates the title attribute with the full localized date and time for hover inspection."]),

        new(typeof(VelleTimezoneCookie), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("timezone-cookie-basic", "Detect visitor timezone once in MainLayout", "Drop <VelleTimezoneCookie /> in MainLayout.razor and read Request.Cookies[\"timezone\"] in Static SSR pages.")],
            Notes: ["Uses path=/ and samesite=lax so subsequent Static SSR requests receive the user's timezone automatically."]),

        new(typeof(VelleToggleClass), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("toggle-class-basic", "Toggle a CSS state class", "Bind x-on:click=\"toggle\", \"add\", or \"remove\" on any button inside VelleToggleClass.")],
            Notes: ["Used internally by VelleLayout (Sidebar variant) to toggle the .closed sidebar state."]),

        new(typeof(VelleWebShare), "Behaviors",
            ["Blazor Static SSR", "Alpine.js CSP"],
            [new("web-share-basic", "Share current page or file", "Provide Title, Text, Url, and optional FileUrl. The button hides itself automatically when navigator.share is absent unless AlwaysShow is true.")],
            Notes: ["Swallows AbortError silently when the visitor cancels the native share sheet."]),
    ];

    public static IReadOnlyList<BlazorComponentDoc> Load(BlazorApiReflector reflector, ExampleSourceExtractor exampleSources) =>
        Specs.Select(spec =>
        {
            var companions = spec.Companions ?? [];
            var extraTypes = spec.ExtraTypes ?? [];
            return new BlazorComponentDoc(
                Slug: ToSlug(spec.ComponentType.Name),
                Name: spec.ComponentType.Name,
                Category: spec.Category,
                Summary: reflector.SummaryOf(spec.ComponentType),
                Badges: spec.Badges,
                Examples: spec.Examples.Select(ex => new BlazorExampleDoc(
                    ex.Id,
                    ex.Title,
                    ex.Description,
                    ex.CodeOverride ?? exampleSources.GetRazorCode(ex.Id),
                    ex.HasPreview)).ToArray(),
                Parameters: reflector.ParametersOf(spec.ComponentType),
                Companions: reflector.CompanionsOf(companions),
                Types: reflector.SupportingTypesOf(spec.ComponentType, companions, extraTypes),
                Notes: spec.Notes ?? []);
        }).ToArray();

    private static string ToSlug(string typeName) =>
        KebabBoundary.Replace(typeName, "-").ToLowerInvariant();
}
