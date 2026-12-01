# Velle.Blazor Component Reference

All components live in `@namespace Velle.Blazor`. Unless noted, every component also supports optional `Class` (`string?`) and `AdditionalAttributes` (`Dictionary<string, object>?`).

## Setup

| Component | Required (`[EditorRequired]`) | Key Optional Parameters | Notes |
| --- | --- | --- | --- |
| `VelleStyles` | — | `IncludeDatepicker`, `IncludeEditor` | Renders fingerprinted CSS `<link>` tags in `<head>`. |

## Elements

| Component | Required (`[EditorRequired]`) | Key Optional Parameters | Notes |
| --- | --- | --- | --- |
| `VelleAccordion` | — | `Items` (`IReadOnlyList<VelleAccordionItem>`), `GroupName`, `ChildContent` | Native `<details>` accordion; set `GroupName` for exclusive open. |
| `VelleAlert` | — | `Variant` (`VelleAlertVariant`), `Title`, `Icon`, `Action`, `Role`, `ChildContent` | Callout banner (`Default`, `Negative`). |
| `VelleAvatar` | — | `Src`, `Alt`, `Initials`, `Size` (`VelleAvatarSize`), `Badge`, `BadgeColor`, `BadgeLabel` | User avatar with initials fallback and status dot. |
| `VelleAvatarGroup` | — | `ChildContent` | Overlaps child `VelleAvatar` elements. |
| `VelleBadge` | — | `Variant` (`VelleBadgeVariant`), `Href`, `ChildContent` | Pill label or link (`Default`, `Primary`, `Secondary`, `Negative`). |
| `VelleBreadcrumb` | — | `Items` (`IReadOnlyList<VelleBreadcrumbItem>`), `Label`, `ChildContent` | Navigation trail; omit `Href` on current page item. |
| `VelleButton` | — | `Variant` (`VelleButtonVariant`), `Size` (`VelleButtonSize`), `Href`, `Type`, `IconOnly`, `Feedback`, `Busy`, `Disabled`, `ChildContent` | Renders `<button>` or `<a>` (when `Href` is set). |
| `VelleCard` | — | `Title`, `Description`, `Header`, `ChildContent`, `Footer`, `FooterClass` | Bordered surface container. |
| `VelleCarousel` | — | `Label`, `PreviousLabel`, `NextLabel`, `ChildContent`, `ContentClass` | Scroll-snap carousel; wrap slides in `VelleCarouselItem` (`Label`). |
| `VelleChart` | `Data` (`object`) | `Type` (`VelleChartType`), `Options`, `Label`, `CanvasClass` | Lazy-loaded Chart.js `<canvas>`; syncs with light/dark theme. |
| `VelleCollapsible` | — | `Summary`, `TriggerText`, `Trigger`, `Open`, `ChildContent`, `TriggerClass`, `DetailsClass`, `SummaryClass` | Native `<details>` or Alpine trigger disclosure. |
| `VelleGroup` | — | `Orientation` (`VelleOrientation`), `Label`, `ChildContent` | Joins adjacent buttons/inputs/badges with shared borders. |
| `VelleIcon` | `Name` | `Label`, `StrokeWidth` (default `2`) | Inline SVG from 2,453 bundled Lucide icons, `"loading"`, or custom `.icon--*`. |
| `VelleKbd` | — | `Tooltip`, `ChildContent` | Keyboard shortcut `<kbd>` keycap. |
| `VelleList` | — | `ChildContent` | Vertical list container for `VelleListRow`. |
| `VelleListRow` | — | `Variant` (`VelleListRowVariant`), `Href`, `Selectable`, `Title`, `Description`, `Icon`, `Media`, `Trailing`, `ChildContent` | Row inside `VelleList`. |
| `VellePagination` | `CurrentPage`, `TotalPages`, `PageUrl` (`Func<int, string>`) | `Label`, `IconsOnly`, `PreviousText`, `NextText` | Static SSR page links. |
| `VelleProgress` | — | `Value`, `Max` (default `100`), `Label`, `ShowValue`, `Id`, `WrapperClass` | Omit `Value` for indeterminate bar. |
| `VelleSeparator` | — | `Orientation` (`VelleOrientation`) | Horizontal or vertical divider. |
| `VelleSkeleton` | — | `Width`, `Height`, `Rounded` | Animated loading placeholder. |
| `VelleSortable` | — | `Group`, `OrderName`, `Url`, `Method`, `ParentId`, `ShowGhost`, `ChildContent`, `ListClass` | `@alpinejs/sort` drag-and-drop list. |
| `VelleSortableItem` | `Key` | `Url`, `ChildContent` | Draggable item inside `VelleSortable`. |
| `VelleSortableHandle` | — | `Label`, `ChildContent` | Optional drag handle inside `VelleSortableItem`. |
| `VelleTable` | — | `Caption`, `Header`, `Body`, `Footer`, `ChildContent`, `WrapperClass` | Responsive scrollable table. |
| `VelleTabs` | `Id`, `Label`, `Items` (`IReadOnlyList<VelleTab>`) | `SelectedIndex` | WAI-ARIA tablist with keyboard navigation and enhanced-load sync. |

## Forms (`EditContext` + `For` Ready)

| Component | Required (`[EditorRequired]`) | Key Optional Parameters | Notes |
| --- | --- | --- | --- |
| `VelleAutosave` | — | `IntervalMs` (default `3000`), `Mode` (`VelleAutosaveMode`: `Fetch` or `Submit`), `ChildContent` | Debounced auto-saving wrapper for forms. |
| `VelleCheckAll` | — | `ChildContent` | Links `[data-velle-check-all-master]` and `[data-velle-check-all-item]` checkboxes. |
| `VelleCombobox` | `Name` | `Options` (`IReadOnlyList<VelleSelectOption>`), `Label`, `Placeholder`, `Value`, `For`, `Id`, `ChildContent`, `WrapperClass` | Searchable select backed by a hidden input. |
| `VelleDatepicker` | `Name`, `Label` | `For`, `Value`, `Placeholder`, `Type` (`VelleDatepickerType`), `Mode` (`VelleDatepickerMode`), `DisabledDates`, `ShowMonths`, `DateFormat`, `DateTimeFormat`, `Id`, `WrapperClass` | Lazy-loaded Flatpickr. Requires `<VelleStyles IncludeDatepicker="true" />`. |
| `VelleDropzone` | `Name` | `Label`, `Description`, `Accept`, `Multiple`, `Disabled`, `MaxFileSizeMb`, `MaxFiles`, `TypeMessage`, `SizeMessage`, `CountMessage`, `IconContent`, `Id` | Drag-and-drop file upload with client validation. |
| `VelleDualRange` | `MinName`, `MaxName` | `Min`, `Max`, `Step`, `MinValue`, `MaxValue`, `MinFor`, `MaxFor`, `MinLabel`, `MaxLabel`, `Precision`, `Disabled`, `MinId`, `MaxId` | Dual-thumb numeric range slider. |
| `VelleEditor` | `Name` | `Label`, `Description`, `Value`, `For`, `Placeholder`, `Markdown`, `Tables`, `CodeBlocks`, `Toolbar`, `UploadUrl`, `UploadFieldName`, `PermittedAttachmentTypes`, `Required`, `Disabled`, `Id`, `WrapperClass` | Lazy-loaded Lexxy rich text editor. Requires `<VelleStyles IncludeEditor="true" />`. |
| `VelleFormHelper` | — | `DebounceMs` (default `300`), `ChildContent` | Debounced auto-submit, dirty state, and reset helpers. |
| `VelleInput` | `Name` | `Label`, `Description`, `Type`, `Multiline`, `Rows`, `Value`, `Checked`, `For`, `Placeholder`, `Id`, `WrapperClass` | Standard input or `<textarea>` (`Multiline="true"`). |
| `VelleInputClearable` | `Name` | `Label`, `Type`, `Value`, `For`, `Placeholder`, `ClearLabel`, `Id`, `WrapperClass` | Input with clear button. |
| `VelleInputCopyable` | `Value` | `Name`, `Id`, `Label`, `CopyLabel`, `WrapperClass` | Read-only input with copy-to-clipboard button. |
| `VelleInputMask` | `Name` | `Mode` (`VelleInputMaskMode`: `Pattern` or `Money`), `Mask`, `DecimalSeparator`, `ThousandsSeparator`, `Precision`, `Label`, `Description`, `Value`, `For`, `Placeholder`, `InputMode`, `Id`, `WrapperClass` | Powered by `@alpinejs/mask`. |
| `VelleInputOtp` | `Name` | `Length` (default `6`), `GroupSize`, `Pattern` (`VelleOtpPattern`), `Large`, `Label`, `Value`, `For`, `Id`, `WrapperClass` | Multi-box OTP code input synced to one hidden field. |
| `VelleInputRevealable` | `Name` | `Label`, `Value`, `For`, `Placeholder`, `ToggleLabel`, `Id`, `WrapperClass` | Password input with show/hide toggle. |
| `VelleSwitch` | `Name`, `Label` | `Description`, `Checked`, `For`, `Value`, `IncludeHiddenFalse`, `Size` (`VelleSwitchSize`), `Id`, `WrapperClass` | Accessible `role="switch"` toggle with hidden false field. |
| `VelleToggle` | `Name` | `Checked`, `For`, `Value`, `IncludeHiddenFalse`, `Disabled`, `Id`, `ChildContent` | Pressable toggle button backed by a checkbox. |
| `VelleUploadPreview` | `Name`, `DefaultImage` | `CurrentImage`, `RemoveName`, `Accept`, `Alt`, `UploadLabel`, `RemoveLabel`, `PreviewSize`, `ShowRemove`, `Disabled`, `Id` | Image upload with instant preview and remove option. |

## Overlays

| Component | Required (`[EditorRequired]`) | Key Optional Parameters | Notes |
| --- | --- | --- | --- |
| `VelleCommand` | `Id` | `Label`, `SearchLabel`, `Placeholder`, `EmptyText`, `ChildContent` | Searchable command palette; compose with `VelleCommandGroup` (`Heading` required), `VelleCommandItem` (`Href`, `Icon`, `Shortcut`, `Keywords`, `Disabled`), `VelleCommandSeparator`. |
| `VelleConfirm` | — | `Id` (default `"velle-confirm"`), `DefaultText`, `CancelText`, `ConfirmText`, `ConfirmVariant` | Global confirmation `<dialog>` intercepting `data-confirm` triggers. |
| `VelleContextMenu` | `Id` | `Label`, `ChildContent`, `MenuContent`, `PopoverClass` | Right-click menu positioned at cursor; put `VelleMenuItem` in `MenuContent`. |
| `VelleDialog` | `Id`, `Title` | `TriggerText`, `TriggerClass`, `Trigger`, `Open`, `ShowCloseButton`, `CloseText`, `Footer`, `ChildContent` | Native `<dialog>` modal synced with server `Open` on enhanced load. |
| `VelleDropdown` | `Id`, `Label` | `Placement` (`VellePopoverPlacement`), `TriggerText`, `TriggerClass`, `Trigger`, `ChildContent` | Anchored menu popover containing `VelleMenuItem`, `VelleMenuHeader`, `VelleMenuSeparator`. |
| `VelleFlash` | — | `Message`, `Icon`, `Extended`, `Role`, `ChildContent`, `ContentClass` | Auto-dismissing toast banner. |
| `VelleLightbox` | — | `Label`, `CloseLabel`, `DownloadLabel`, `ShowDownload`, `ChildContent` | Media modal viewer for `VelleLightboxLink` (`Href` required, `DownloadUrl`). |
| `VelleMenu` | — | `ChildContent` | Standalone keyboard-navigable menu container (`VelleMenuHeader`, `VelleMenuItem`, `VelleMenuSeparator`). |
| `VellePopover` | `Id` | `Placement` (`VellePopoverPlacement`), `TriggerMode` (`Click` / `Hover`), `PopoverMode`, `TriggerText`, `TriggerClass`, `Trigger`, `Role`, `Label`, `ChildContent` | Anchored HTML Popover API surface. |
| `VelleSheet` | `Id` | `Side` (`VelleSheetSide`: `Right` / `Left`), `Title`, `Description`, `Label`, `TriggerText`, `TriggerClass`, `Trigger`, `Open`, `ShowCloseButton`, `CloseLabel`, `ChildContent`, `ContentClass` | Slide-over drawer modal backed by `<dialog>`. |

## Layout

| Component | Required (`[EditorRequired]`) | Key Optional Parameters | Notes |
| --- | --- | --- | --- |
| `VelleColorScheme` | — | `Id`, `Placement`, `Label`, `LightText`, `DarkText`, `SystemText` | Light / Dark / System theme dropdown persisted in `localStorage`. |
| `VelleLayout` | — | `Variant` (`VelleLayoutVariant`: `Sidebar`, `Header`, `Centered`), `SidebarClosed`, `Header`, `Sidebar`, `ChildContent`, `HeaderClass`, `SidebarClass`, `MainClass` | Responsive application shell grid. |
| `VelleSidebarMenu` | — | `Label`, `ChildContent`, `Footer` | Navigation landmark with scrollable list and optional footer. |
| `VelleResizable` | — | `Orientation` (`VelleOrientation`), `ChildContent` | Split-pane layout containing `VelleResizablePanel` (`InitialSize`, `MinSize`, `MaxSize`) and `VelleResizableHandle` (`Label`). |

## Behaviors

| Component | Required (`[EditorRequired]`) | Key Optional Parameters | Notes |
| --- | --- | --- | --- |
| `VelleAutoAnimate` | — | `ChildContent` | FLIP-animates child additions, removals, and reorders. |
| `VelleAutoSelect` | — | `Always`, `ChildContent` | Selects input/textarea text on focus. |
| `VelleFullscreen` | — | `TargetSelector`, `Label`, `Variant`, `ChildContent` | Fullscreen API toggle button. |
| `VelleHotkey` | `Keys` | `Action` (`VelleHotkeyAction`: `Click` / `Focus`), `ChildContent` | Global shortcut binding (e.g. `"/"`, `"meta+k"`). |
| `VelleLocalTime` | `Value` (`DateTimeOffset`) | `Format` (`VelleLocalTimeFormat`), `FallbackFormat` | Progressive local-timezone `<time>` element (`DateTime`, `Date`, `ShortDate`, `Time`, `Ago`). |
| `VelleTimezoneCookie` | — | `CookieName` (default `"timezone"`) | Persists visitor's IANA timezone into a browser cookie. |
| `VelleToggleClass` | — | `ClassName` (default `"closed"`), `TargetSelector`, `ChildContent` | Alpine scope exposing `toggle`, `add`, and `remove`. |
| `VelleWebShare` | — | `Title`, `Text`, `Url`, `FileUrl`, `Label`, `AlwaysShow`, `Variant`, `ChildContent` | Web Share API button. |

## Supporting Records & Enums

- **Records:**
  - `VelleTab(string Label, RenderFragment Content)`
  - `VelleAccordionItem(string Title, RenderFragment Content, bool Open = false, bool Disabled = false)`
  - `VelleBreadcrumbItem(string Label, string? Href = null)`
  - `VelleSelectOption(string Value, string Label, bool Disabled = false, string? Group = null)`
  - `VelleAttachmentResult(string Url, string? Filename = null, string? ContentType = null, long? ByteSize = null, bool? Previewable = null, string? SignedId = null)`
- **Enums:**
  - `VelleButtonVariant`: `Default`, `Primary`, `Secondary`, `Borderless`, `Negative`, `Plain`
  - `VelleButtonSize`: `Default`, `ExtraSmall`, `Small`, `Large`
  - `VelleAlertVariant`: `Default`, `Negative`
  - `VelleBadgeVariant`: `Default`, `Primary`, `Secondary`, `Negative`
  - `VelleAvatarSize`: `Default`, `Small`, `Large`
  - `VelleOrientation`: `Horizontal`, `Vertical`
  - `VelleListRowVariant`: `Default`, `Muted`, `Borderless`
  - `VelleSwitchSize`: `Default`, `Small`
  - `VelleSheetSide`: `Right`, `Left`
  - `VellePopoverPlacement`: `BlockEndStart`, `BlockEndCenter`, `BlockEndEnd`, `BlockStartStart`, `BlockStartCenter`, `BlockStartEnd`, `Unanchored`
  - `VellePopoverTrigger`: `Click`, `Hover`
  - `VelleDatepickerType`: `Date`, `DateTime`, `Time`
  - `VelleDatepickerMode`: `Single`, `Range`, `Multiple`
  - `VelleOtpPattern`: `Digits`, `Chars`, `DigitsAndChars`
  - `VelleLocalTimeFormat`: `DateTime`, `Date`, `ShortDate`, `Time`, `Ago`
  - `VelleLayoutVariant`: `Sidebar`, `Header`, `Centered`
  - `VelleHotkeyAction`: `Click`, `Focus`
  - `VelleAutosaveMode`: `Fetch`, `Submit`
  - `VelleInputMaskMode`: `Pattern`, `Money`
  - `VelleChartType`: `Line`, `Bar`, `Doughnut`, `Pie`, `Radar`, `PolarArea`, `Scatter`, `Bubble`
