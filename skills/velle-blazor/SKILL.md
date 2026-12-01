---
name: velle-blazor
description: >-
  Build ASP.NET Core Blazor Static SSR user interfaces with the Velle.Blazor Razor
  component library, Velle CSS design tokens, and Alpine.js CSP interactivity.
  USE FOR: installing or configuring Velle.Blazor, using any <Velle*> component
  (buttons, cards, forms, EditForm/EditContext binding, dialogs, sheets, tabs,
  datepickers, charts, rich text editor, icons, sortable lists, layouts, behaviors),
  styling with Velle CSS tokens/utilities, and extending Velle's Alpine.js CSP
  instance with custom components or plugins (such as Alpine AJAX).
  DO NOT USE FOR: Blazor Server SignalR or WebAssembly interactive component libraries
  (MudBlazor, Radzen, Fluent UI, Ignite UI) or projects not using Velle.Blazor.
---

# Velle.Blazor

`Velle.Blazor` is a **Blazor Static SSR** component library for **.NET 10** combining plain CSS design tokens with a locally bundled **Alpine.js CSP** runtime — no SignalR circuit, no WebAssembly runtime, and no `unsafe-eval`.

Consult [references/components.md](references/components.md) for the exact catalog of all 75 Razor components, `[EditorRequired]` parameters, subcomponents, enums, and record types before writing markup.

## 1. Setup

1. Install the package:
   ```sh
   dotnet add package Velle.Blazor --prerelease
   ```
2. Import the namespace in `Components/_Imports.razor`:
   ```razor
   @using Velle.Blazor
   ```
3. Add `<VelleStyles />` in `Components/App.razor` inside `<head>`, and keep Blazor's standard `blazor.web.js` script:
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
   - Only set `IncludeDatepicker="true"` when using `VelleDatepicker`.
   - Only set `IncludeEditor="true"` when using `VelleEditor`.
   - Do **not** add manual `<script>` tags for Velle or Alpine.js — `blazor.web.js` automatically discovers and executes `_content/Velle.Blazor/Velle.Blazor.lib.module.js`.
4. Ensure `Program.cs` calls `app.MapStaticAssets();` and `app.MapRazorComponents<App>();`.

## 2. Core Razor Conventions

- **Unified namespace:** All components, enums, and records live in `Velle.Blazor` (`@using Velle.Blazor`).
- **Class & attribute merging:** Every component exposes `Class` (merged onto the primary element without overwriting Velle base classes) and `[Parameter(CaptureUnmatchedValues = true)] AdditionalAttributes` for standard HTML/ARIA attributes (`required`, `disabled`, `aria-describedby`, `data-*`, etc.).
- **Required parameters:** Parameters marked `[EditorRequired]` (such as `Name`, `Id`, `Title`, `Items`, `Data`, `Keys`, `Href`, `Value`, `PageUrl`) must always be provided; omitting them triggers Razor compiler warning `RZ2012`.
- **No Blazor `@onclick` / `@bind` in Static SSR:** Static SSR has no server circuit. Use standard HTML `<form>` / `<EditForm FormName="..." Enhance>`, links (`Href`), native `<dialog>` / Popover API, or Alpine.js CSP directives for client interactivity.

## 3. Forms & `EditContext` Validation (Static SSR)

All form controls (`VelleInput`, `VelleInputClearable`, `VelleInputMask`, `VelleInputOtp`, `VelleInputRevealable`, `VelleCombobox`, `VelleDatepicker`, `VelleDualRange`, `VelleEditor`, `VelleSwitch`, `VelleToggle`) integrate with Blazor Static SSR `EditForm`:

```razor
<EditForm Model="Input" FormName="profile" Enhance OnValidSubmit="Save" class="flex flex-col gap">
    <DataAnnotationsValidator />

    <VelleInput Name="Input.DisplayName"
                Label="Display name"
                For="() => Input.DisplayName"
                required />
    <ValidationMessage For="() => Input.DisplayName" />

    <VelleDatepicker Name="Input.BirthDate"
                     Label="Birth date"
                     For="() => Input.BirthDate" />

    <VelleSwitch Name="Input.Newsletter"
                 Label="Product updates"
                 For="() => Input.Newsletter" />

    <VelleButton Variant="VelleButtonVariant.Primary" Type="submit">Save</VelleButton>
</EditForm>

@code {
    [SupplyParameterFromForm(FormName = "profile")]
    private ProfileModel Input { get; set; } = new();

    private void Save() { /* persist Input */ }
}
```

Key form rules:
- Always match `Name` to the `[SupplyParameterFromForm]` property path (e.g. `Name="Input.DisplayName"`).
- Pass `For="() => Input.Property"` so the component resolves initial values, `EditContext` validation classes, and `aria-invalid="true"`.
- For modal forms inside `VelleDialog`, set `Open="@dialogOpen"` and `OnInvalidSubmit="() => dialogOpen = true"` so the dialog stays open when server validation fails.
- For `VelleEditor` file uploads, point `UploadUrl` at an ASP.NET Core endpoint returning JSON matching `VelleAttachmentResult(Url, Filename, ContentType, ByteSize, Previewable, SignedId)`.

## 4. Icons (`<VelleIcon />`)

- `<VelleIcon Name="sparkles" />` renders any of the **2,453 bundled Lucide icons** as an inline `<svg class="icon icon--sparkles">` directly from an embedded catalog — zero external network requests.
- Use kebab-case Lucide names (e.g. `"check"`, `"arrow-right"`, `"trash-2"`, `"circle-alert"`).
- Pass `StrokeWidth="1.75"` to adjust stroke thickness, and pass `Label="..."` for non-decorative icons (omit `Label` for decorative `aria-hidden="true"` icons).
- Special name `"loading"` renders an animated spinner (`<span class="icon icon--loading">`), and unknown names fall back to `<span class="icon icon--{Name}">` for custom CSS mask icons.

## 5. Extending Alpine.js (Plugins & Custom Components)

Velle dispatches `velle:before-start` on `window` right before calling `Alpine.start()`. Register third-party Alpine plugins (such as **Alpine AJAX**) or custom components **before** `blazor.web.js`:

```html
<!-- Components/App.razor (before blazor.web.js) -->
<script type="module">
  import ajax from "https://cdn.jsdelivr.net/npm/@imacrayon/alpine-ajax@0.12.6/dist/module.esm.js"

  window.addEventListener("velle:before-start", ({ detail: { Alpine } }) => {
    Alpine.plugin(ajax)
    Alpine.data("myCounter", () => ({
      count: 0,
      increment() {
        this.count++
      },
    }))
  })
</script>
<script src="@Assets["_framework/blazor.web.js"]"></script>
```

**Strict CSP rule:** Velle ships the **Alpine.js CSP build** (`alpine-csp.min.js`) along with `@alpinejs/mask` and `@alpinejs/sort`. Never write inline JavaScript expressions inside `x-on:*`, `x-bind:*`, `x-show`, or `x-text` (e.g. avoid `x-on:click="count++"` or `x-show="count > 0"`). Instead, expose methods and boolean getters on `Alpine.data(...)` and reference them by name (`x-on:click="increment"`, `x-show="hasItems"`).

If an app requires a non-CSP Alpine plugin, load your own standard `window.Alpine` before `blazor.web.js`; Velle detects and reuses `window.Alpine` without calling `Alpine.start()` twice.

## 6. Styling & Layout Utilities

- `velle.css` provides semantic light/dark CSS variables (`--color-*`, `--size-*`, `--text-*`, `--rounded-*`, `--shadow-*`), component classes, and logical layout utilities (`flex`, `flex-col`, `items-center`, `justify-between`, `gap`, `gap-half`, `text-sm`, `text-subtle`, `font-medium`, `font-semibold`).
- Prefer customizing component tokens (e.g. `--btn-background`) or passing `Class="..."` rather than overriding internal selectors.
- Place `<VelleColorScheme />` in your header for Light / Dark / System theme switching, and `<VelleConfirm />` once in your layout to intercept `data-confirm="..."` triggers.
