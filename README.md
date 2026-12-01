# Velle.Blazor

A **Blazor Static SSR** component library built on plain CSS design tokens and [Alpine.js (CSP build)](https://alpinejs.dev/advanced/csp) for lightweight client-side interactivity — no Blazor Server SignalR circuit or WebAssembly runtime required.

Browse live interactive previews, parameter tables, and Razor examples at **[codedbyshoe.github.io/Velle](https://codedbyshoe.github.io/Velle/)**.

---

## How It Works

Every `<Velle*>` component renders semantic, accessible HTML on the server using Velle's plain CSS design tokens. Blazor's `blazor.web.js` automatically loads Velle's JS initializer (`_content/Velle.Blazor/Velle.Blazor.lib.module.js`) to start the bundled **Alpine.js CSP** runtime (zero `unsafe-eval`, zero manual `<script>` tags) and broadcasts `velle-enhanced-load` whenever Blazor's enhanced navigation or `EditForm Enhance` patches the DOM so client widgets stay in sync.

---

## Getting Started

Requires the **.NET 10 SDK** and a Blazor Web App using Static SSR with `app.MapStaticAssets()` and `blazor.web.js`.

### 1. Install the package

```sh
dotnet add package Velle.Blazor --version 0.1.0-alpha.3
```

### 2. Import the namespace

Add `Velle.Blazor` to `Components/_Imports.razor`:

```razor
@using Velle.Blazor
```

### 3. Add `<VelleStyles />` in `Components/App.razor`

```razor
<head>
    ...
    <VelleStyles IncludeDatepicker="true" IncludeEditor="true" />
    <HeadOutlet />
</head>
<body>
    <Routes />
    <script src="@Assets["_framework/blazor.web.js"]"></script>
</body>
```

Set `IncludeDatepicker="true"` only if you use `VelleDatepicker`, and `IncludeEditor="true"` only if you use `VelleEditor`. Make sure `Program.cs` calls `app.MapStaticAssets();`.

---

## Components

All **60 components** share one unified Razor API in `@namespace Velle.Blazor` with strongly-typed enums, XML hover documentation, `[EditorRequired]` parameter checks, `Class`, and `AdditionalAttributes`:

- **Setup:** `VelleStyles`
- **Elements:** `VelleAccordion`, `VelleAlert`, `VelleAvatar` (`VelleAvatarGroup`), `VelleBadge`, `VelleBreadcrumb`, `VelleButton`, `VelleCard`, `VelleCarousel` (`VelleCarouselItem`), `VelleChart`, `VelleCollapsible`, `VelleGroup`, `VelleIcon` (2,453 bundled Lucide icons), `VelleKbd`, `VelleList` (`VelleListRow`), `VellePagination`, `VelleProgress`, `VelleSeparator`, `VelleSkeleton`, `VelleSortable` (`VelleSortableItem`, `VelleSortableHandle`), `VelleTable`, `VelleTabs`
- **Forms (`EditContext` + `For` ready):** `VelleAutosave`, `VelleCheckAll`, `VelleCombobox`, `VelleDatepicker`, `VelleDropzone`, `VelleDualRange`, `VelleEditor`, `VelleFormHelper`, `VelleInput`, `VelleInputClearable`, `VelleInputCopyable`, `VelleInputMask`, `VelleInputOtp`, `VelleInputRevealable`, `VelleSwitch`, `VelleToggle`, `VelleUploadPreview`
- **Overlays:** `VelleCommand` (`VelleCommandGroup`, `VelleCommandItem`, `VelleCommandSeparator`), `VelleConfirm`, `VelleContextMenu`, `VelleDialog`, `VelleDropdown`, `VelleFlash`, `VelleLightbox` (`VelleLightboxLink`), `VelleMenu` (`VelleMenuHeader`, `VelleMenuItem`, `VelleMenuSeparator`), `VellePopover`, `VelleSheet`
- **Layout:** `VelleColorScheme`, `VelleLayout` (`VelleSidebarMenu`), `VelleResizable` (`VelleResizablePanel`, `VelleResizableHandle`)
- **Behaviors:** `VelleAutoAnimate`, `VelleAutoSelect`, `VelleFullscreen`, `VelleHotkey`, `VelleLocalTime`, `VelleTimezoneCookie`, `VelleToggleClass`, `VelleWebShare`

See **[codedbyshoe.github.io/Velle](https://codedbyshoe.github.io/Velle/)** for parameter references, component-specific sync behavior, and live previews.

---

## Extending Alpine.js

Velle exposes its Alpine instance on `window.Alpine` (or reuses an existing `window.Alpine` if your app loads Alpine itself) and dispatches `velle:before-start` right before `Alpine.start()`. Use it to register third-party Alpine plugins (such as [Alpine AJAX](https://alpine-ajax.js.org/)) or your own CSP-safe components:

```html
<!-- Components/App.razor (before blazor.web.js) -->
<script type="module">
  import ajax from "https://cdn.jsdelivr.net/npm/@imacrayon/alpine-ajax@0.12.6/dist/module.esm.js"

  window.addEventListener("velle:before-start", ({ detail: { Alpine } }) => {
    Alpine.plugin(ajax)
    Alpine.data("myCounter", () => ({
      count: 0,
      increment() { this.count++ },
    }))
  })
</script>
<script src="@Assets["_framework/blazor.web.js"]"></script>
```

---

## AI Agent Skills

This repository includes an [Agent Skill](skills/velle-blazor/SKILL.md) for AI coding assistants so they can generate idiomatic `Velle.Blazor` Static SSR markup out of the box:

```sh
npx skills add codedByShoe/Velle
```

Machine-readable docs are also published at [`llms.txt`](https://codedbyshoe.github.io/Velle/llms.txt) and [`llms-full.txt`](https://codedbyshoe.github.io/Velle/llms-full.txt).

---

## Local Development & Testing

```sh
# Build and run C# / bUnit tests
dotnet build Velle.slnx
dotnet test Velle.slnx

# Run the Static SSR sample app
dotnet run --project samples/Velle.Blazor.Sample

# Preview documentation locally
dotnet run --project src/Velle.Docs -- --serve

# Run browser & docs verification suites
npm ci
npx playwright install chromium --only-shell
npm run test:blazor
npm run test:docs
```

---

## Credit

- [css-zero](https://github.com/lazaronixon/css-zero) — Velle's CSS design tokens and component styles originated as a port of `css-zero`.
- [Lucide](https://lucide.dev) — Icons.
- [Alpine.js](https://alpinejs.dev), [Flatpickr](https://flatpickr.js.org), [Chart.js](https://www.chartjs.org), and [Lexxy](https://github.com/basecamp/lexxy) — Bundled browser libraries.

## License

MIT. See [LICENSE](LICENSE).
