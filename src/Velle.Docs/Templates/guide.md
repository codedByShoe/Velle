# Velle (`Velle.Blazor`) Guide

`Velle.Blazor` is a **Blazor Static SSR** component library built on plain CSS design tokens, utility classes, and [Alpine.js (CSP build)](https://alpinejs.dev/advanced/csp) for lightweight client-side interactivity — no Blazor Server SignalR circuit or WebAssembly runtime required.

## Install `Velle.Blazor`

Install `Velle.Blazor` v{{ blazor_version }} from [NuGet.org](https://www.nuget.org/packages/Velle.Blazor/{{ blazor_version }}):

```sh
dotnet add package Velle.Blazor --version {{ blazor_version }}
```

Import the namespace in `Components/_Imports.razor`:

```razor
@using Velle.Blazor
```

Add `<VelleStyles />` in `Components/App.razor` (set `IncludeDatepicker="true"` when using `VelleDatepicker` and `IncludeEditor="true"` when using `VelleEditor`) and ensure `Program.cs` calls `app.MapStaticAssets()`:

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

No manual JavaScript `<script>` tag is required: `blazor.web.js` automatically discovers and executes `_content/Velle.Blazor/Velle.Blazor.lib.module.js`.

## Alpine.js CSP, Enhanced Navigation & Plugins

In `afterWebStarted(blazor)`, `Velle.Blazor.lib.module.js`:

1. Reuses `window.Alpine` if already loaded, or exposes Velle's bundled Alpine.js CSP build on `window.Alpine`.
2. Registers Velle's Alpine components and vendored `@alpinejs/mask` and `@alpinejs/sort` plugins.
3. Dispatches `velle:before-start` on `window` with `{ detail: { Alpine } }` right before calling `Alpine.start()` so you can register third-party plugins, custom components, or stores.
4. Listens to Blazor's `enhancedload` event and dispatches `velle-enhanced-load` on `window` so mounted widgets re-sync with server-patched DOM state across enhanced navigation and `EditForm Enhance` posts.

Register third-party Alpine plugins (such as Alpine AJAX) or custom CSP-safe components before `blazor.web.js`:

```html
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

## Static Web Asset Paths

- `_content/Velle.Blazor/Velle.Blazor.lib.module.js` — automatic Blazor JS initializer
- `_content/Velle.Blazor/css/velle.css` — reset, tokens, base styles, component classes, and utilities
- `_content/Velle.Blazor/css/datepicker.css` — Velle theme for Flatpickr
- `_content/Velle.Blazor/css/editor.css` — Velle theme for Lexxy
- `_content/Velle.Blazor/lib/alpine/alpine-csp.min.js` — bundled Alpine.js CSP build

## Styling Conventions

- Components use BEM-style classes (`.btn`, `.btn--primary`, `.card__header`, `.input`).
- Customize components via CSS custom properties (for example `--btn-background`) rather than overriding internal rules.
- Mark decorative icons `aria-hidden="true"` and give icon-only buttons an `aria-label`.
