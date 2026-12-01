namespace Velle.Blazor;

// ============================================================================
// Setup
// ============================================================================

/// <summary>
/// Renders fingerprinted <c>&lt;link rel="stylesheet"&gt;</c> tags for Velle CSS assets inside <c>&lt;head&gt;</c>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="IncludeDatepicker"/> (default <c>false</c>), <see cref="IncludeEditor"/> (default <c>false</c>).</para>
/// <para>No manual <c>&lt;script&gt;</c> tags are needed: Blazor automatically discovers and runs <c>Velle.Blazor.lib.module.js</c>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;head&gt;
///     &lt;VelleStyles IncludeDatepicker="true" IncludeEditor="true" /&gt;
///     &lt;HeadOutlet /&gt;
/// &lt;/head&gt;
/// </code>
/// </example>
public partial class VelleStyles { }

// ============================================================================
// Elements
// ============================================================================

/// <summary>
/// Renders a vertical stack of native HTML <c>&lt;details&gt;</c> / <c>&lt;summary&gt;</c> accordion sections with zero JavaScript required.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Items"/> (<see cref="VelleAccordionItem"/> list), <see cref="GroupName"/> (shared <c>name</c> attribute for single-open exclusive mode), <see cref="ChildContent"/> (custom <c>&lt;details&gt;</c> markup), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAccordion GroupName="faq" Items="@items" /&gt;
/// </code>
/// </example>
public partial class VelleAccordion { }

/// <summary>
/// Renders an inline callout banner for informational notices, status updates, or error messages.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Variant"/> (<see cref="VelleAlertVariant.Default"/> or <see cref="VelleAlertVariant.Negative"/>), <see cref="Title"/>, <see cref="Icon"/> (Lucide icon name), <see cref="Action"/>, <see cref="Role"/> (default <c>"alert"</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAlert Variant="VelleAlertVariant.Negative" Icon="circle-alert" Title="Save failed"&gt;
///     Please review the highlighted fields and try again.
/// &lt;/VelleAlert&gt;
/// </code>
/// </example>
public partial class VelleAlert { }

/// <summary>
/// Renders a circular user or entity avatar image with initials fallback and an optional status badge.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Src"/>, <see cref="Alt"/>, <see cref="Initials"/>, <see cref="Size"/> (<see cref="VelleAvatarSize"/>), <see cref="Badge"/>, <see cref="BadgeColor"/>, <see cref="BadgeLabel"/>, <see cref="Class"/>.</para>
/// <para>Group multiple avatars with <see cref="VelleAvatarGroup"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAvatar Src="/images/ada.jpg" Alt="Ada Lovelace" Initials="AL" BadgeColor="var(--green-500)" BadgeLabel="Online" /&gt;
/// </code>
/// </example>
public partial class VelleAvatar { }

/// <summary>
/// Stacks overlapping <see cref="VelleAvatar"/> elements into a compact horizontal group.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ChildContent"/> (<see cref="VelleAvatar"/> items), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAvatarGroup&gt;
///     &lt;VelleAvatar Initials="AL" /&gt;
///     &lt;VelleAvatar Initials="GH" /&gt;
/// &lt;/VelleAvatarGroup&gt;
/// </code>
/// </example>
public partial class VelleAvatarGroup { }

/// <summary>
/// Renders a compact pill badge or linked pill for labels, statuses, and counts.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Variant"/> (<see cref="VelleBadgeVariant"/>), <see cref="Href"/> (renders an <c>&lt;a&gt;</c> when set), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleBadge Variant="VelleBadgeVariant.Primary"&gt;Published&lt;/VelleBadge&gt;
/// </code>
/// </example>
public partial class VelleBadge { }

/// <summary>
/// Renders an accessible <c>&lt;nav&gt;</c> breadcrumb trail with separators and <c>aria-current="page"</c> on the active crumb.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Items"/> (<see cref="VelleBreadcrumbItem"/> list), <see cref="Label"/> (default <c>"Breadcrumb"</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleBreadcrumb Items="@crumbs" /&gt;
/// </code>
/// </example>
public partial class VelleBreadcrumb { }

/// <summary>
/// Renders a styled <c>&lt;button&gt;</c> or button-styled <c>&lt;a&gt;</c> (when <see cref="Href"/> is provided) supporting visual variants, sizes, icon-only layout, and busy/feedback states.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Variant"/> (<see cref="VelleButtonVariant"/>), <see cref="Size"/> (<see cref="VelleButtonSize"/>), <see cref="Href"/>, <see cref="Type"/> (default <c>"button"</c>), <see cref="IconOnly"/>, <see cref="Feedback"/>, <see cref="Busy"/>, <see cref="Disabled"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleButton Variant="VelleButtonVariant.Primary" Type="submit"&gt;Save changes&lt;/VelleButton&gt;
/// </code>
/// </example>
public partial class VelleButton { }

/// <summary>
/// Renders a bordered surface container with optional header, title, description, body, and footer slots.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Title"/>, <see cref="Description"/>, <see cref="Header"/>, <see cref="ChildContent"/>, <see cref="Footer"/>, <see cref="FooterClass"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCard Title="Billing" Description="Manage your subscription."&gt;
///     &lt;p&gt;Pro plan — active&lt;/p&gt;
/// &lt;/VelleCard&gt;
/// </code>
/// </example>
public partial class VelleCard { }

/// <summary>
/// Renders a horizontally scrollable CSS scroll-snap carousel with Alpine.js previous/next navigation controls.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (default <c>"Carousel"</c>), <see cref="PreviousLabel"/>, <see cref="NextLabel"/>, <see cref="ChildContent"/> (<see cref="VelleCarouselItem"/> slides), <see cref="Class"/>, <see cref="ContentClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCarousel Label="Product screenshots"&gt;
///     &lt;VelleCarouselItem&gt;&lt;img src="/img/1.png" alt="Dashboard" /&gt;&lt;/VelleCarouselItem&gt;
///     &lt;VelleCarouselItem&gt;&lt;img src="/img/2.png" alt="Reports" /&gt;&lt;/VelleCarouselItem&gt;
/// &lt;/VelleCarousel&gt;
/// </code>
/// </example>
public partial class VelleCarousel { }

/// <summary>
/// Represents a single slide inside <see cref="VelleCarousel"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (<c>aria-label</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCarouselItem Label="Slide 1"&gt;...&lt;/VelleCarouselItem&gt;
/// </code>
/// </example>
public partial class VelleCarouselItem { }

/// <summary>
/// Renders a responsive <c>&lt;canvas&gt;</c> chart powered by a vendored, lazy-loaded Chart.js instance that adapts automatically to light/dark theme changes and Blazor enhanced navigation.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Data"/> (Chart.js data object serialized as JSON).</para>
/// <para><b>Optional parameters:</b> <see cref="Type"/> (<see cref="VelleChartType"/>, default <see cref="VelleChartType.Line"/>), <see cref="Options"/>, <see cref="Label"/> (default <c>"Chart"</c>), <see cref="Class"/>, <see cref="CanvasClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleChart Type="VelleChartType.Bar" Label="Monthly revenue" Data="@chartData" /&gt;
/// </code>
/// </example>
public partial class VelleChart { }

/// <summary>
/// Renders an expandable disclosure panel backed by native <c>&lt;details&gt;</c> (with <see cref="Summary"/>) or an Alpine-controlled trigger (with <see cref="TriggerText"/> / <see cref="Trigger"/>).
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Summary"/>, <see cref="TriggerText"/>, <see cref="Trigger"/>, <see cref="Open"/>, <see cref="ChildContent"/>, <see cref="Class"/>, <see cref="TriggerClass"/>, <see cref="DetailsClass"/>, <see cref="SummaryClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCollapsible Summary="Advanced options"&gt;
///     &lt;p&gt;Additional configuration fields.&lt;/p&gt;
/// &lt;/VelleCollapsible&gt;
/// </code>
/// </example>
public partial class VelleCollapsible { }

/// <summary>
/// Joins adjacent buttons, inputs, or badges into a seamless horizontal or vertical control group with shared borders.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Orientation"/> (<see cref="VelleOrientation.Horizontal"/> or <see cref="VelleOrientation.Vertical"/>), <see cref="Label"/> (<c>aria-label</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleGroup Label="Text alignment"&gt;
///     &lt;VelleButton&gt;Left&lt;/VelleButton&gt;
///     &lt;VelleButton&gt;Center&lt;/VelleButton&gt;
///     &lt;VelleButton&gt;Right&lt;/VelleButton&gt;
/// &lt;/VelleGroup&gt;
/// </code>
/// </example>
public partial class VelleGroup { }

/// <summary>
/// Renders any of the 2,453 bundled Lucide icons as an inline <c>&lt;svg&gt;</c>, or falls back to a CSS mask <c>&lt;span&gt;</c> for animated <c>"loading"</c> and custom <c>.icon--*</c> classes.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (Lucide icon name in kebab-case, e.g. <c>"check"</c>, <c>"arrow-right"</c>, <c>"settings"</c>, or <c>"loading"</c>).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (accessible label; omit for decorative <c>aria-hidden="true"</c> icons), <see cref="StrokeWidth"/> (default <c>2</c>), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleIcon Name="sparkles" /&gt;
/// &lt;VelleIcon Name="triangle-alert" Label="Warning" StrokeWidth="1.75" /&gt;
/// </code>
/// </example>
public partial class VelleIcon { }

/// <summary>
/// Renders a keyboard shortcut keycap (<c>&lt;kbd&gt;</c>) with optional tooltip styling.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Tooltip"/> (default <c>false</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleKbd&gt;⌘K&lt;/VelleKbd&gt;
/// </code>
/// </example>
public partial class VelleKbd { }

/// <summary>
/// Renders a structured vertical list container for <see cref="VelleListRow"/> items.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ChildContent"/> (<see cref="VelleListRow"/> items), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleList&gt;
///     &lt;VelleListRow Icon="user" Title="Profile" Description="Update your name and avatar" Href="/profile" /&gt;
/// &lt;/VelleList&gt;
/// </code>
/// </example>
public partial class VelleList { }

/// <summary>
/// Renders a single row inside <see cref="VelleList"/> with optional leading icon/media, title, description, trailing content, and link navigation.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Variant"/> (<see cref="VelleListRowVariant"/>), <see cref="Href"/>, <see cref="Selectable"/>, <see cref="Title"/>, <see cref="Description"/>, <see cref="Icon"/>, <see cref="Media"/>, <see cref="Trailing"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleListRow Icon="mail" Title="Notifications" Description="Email digest frequency" Href="/settings/notifications" /&gt;
/// </code>
/// </example>
public partial class VelleListRow { }

/// <summary>
/// Renders an accessible Static SSR pagination navigation bar with previous/next controls and page links.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="CurrentPage"/>, <see cref="TotalPages"/>, <see cref="PageUrl"/> (function mapping a 1-based page number to its URL).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (default <c>"Pagination"</c>), <see cref="IconsOnly"/>, <see cref="PreviousText"/>, <see cref="NextText"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VellePagination CurrentPage="@page" TotalPages="@totalPages" PageUrl="@(p => $"/items?page={p}")" /&gt;
/// </code>
/// </example>
public partial class VellePagination { }

/// <summary>
/// Renders a native <c>&lt;progress&gt;</c> bar supporting determinate and indeterminate states with optional label and percentage display.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Value"/> (omit for indeterminate), <see cref="Max"/> (default <c>100</c>), <see cref="Label"/>, <see cref="ShowValue"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleProgress Value="65" Max="100" Label="Uploading" ShowValue="true" /&gt;
/// </code>
/// </example>
public partial class VelleProgress { }

/// <summary>
/// Renders a horizontal or vertical visual divider with proper ARIA separator semantics.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Orientation"/> (<see cref="VelleOrientation.Horizontal"/> or <see cref="VelleOrientation.Vertical"/>), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSeparator /&gt;
/// </code>
/// </example>
public partial class VelleSeparator { }

/// <summary>
/// Renders an animated placeholder block for loading states.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Width"/>, <see cref="Height"/>, <see cref="Rounded"/> (circular avatar placeholder), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSkeleton Width="12rem" Height="1rem" /&gt;
/// </code>
/// </example>
public partial class VelleSkeleton { }

/// <summary>
/// Renders a drag-and-drop sortable list powered by <c>@alpinejs/sort</c> that can sync order into a hidden form field or persist changes to an endpoint.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Group"/> (shared cross-list drag group), <see cref="OrderName"/> (hidden input name synced with CSV item keys), <see cref="Url"/> (endpoint for reorder requests), <see cref="Method"/> (default <c>"PATCH"</c>), <see cref="ParentId"/>, <see cref="ShowGhost"/>, <see cref="ChildContent"/> (<see cref="VelleSortableItem"/> items), <see cref="Class"/>, <see cref="ListClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSortable OrderName="Input.Order"&gt;
///     &lt;VelleSortableItem Key="1"&gt;&lt;VelleSortableHandle /&gt; First task&lt;/VelleSortableItem&gt;
///     &lt;VelleSortableItem Key="2"&gt;&lt;VelleSortableHandle /&gt; Second task&lt;/VelleSortableItem&gt;
/// &lt;/VelleSortable&gt;
/// </code>
/// </example>
public partial class VelleSortable { }

/// <summary>
/// Renders a dedicated drag handle inside a <see cref="VelleSortableItem"/> so dragging only starts from the handle.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (default <c>"Drag to reorder"</c>), <see cref="ChildContent"/> (defaults to a grip icon), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSortableHandle /&gt;
/// </code>
/// </example>
public partial class VelleSortableHandle { }

/// <summary>
/// Represents a draggable item inside <see cref="VelleSortable"/> identified by a stable <see cref="Key"/>.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Key"/> (unique item identifier emitted in sort order payloads).</para>
/// <para><b>Optional parameters:</b> <see cref="Url"/> (per-item endpoint override), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSortableItem Key="@task.Id.ToString()"&gt;@task.Title&lt;/VelleSortableItem&gt;
/// </code>
/// </example>
public partial class VelleSortableItem { }

/// <summary>
/// Renders a responsive, scrollable <c>&lt;table&gt;</c> wrapper with optional caption, header, body, and footer slots.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Caption"/>, <see cref="Header"/>, <see cref="Body"/>, <see cref="Footer"/>, <see cref="ChildContent"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleTable Caption="Invoices"&gt;
///     &lt;Header&gt;&lt;tr&gt;&lt;th&gt;Number&lt;/th&gt;&lt;th&gt;Amount&lt;/th&gt;&lt;/tr&gt;&lt;/Header&gt;
///     &lt;Body&gt;&lt;tr&gt;&lt;td&gt;#1042&lt;/td&gt;&lt;td&gt;$49.00&lt;/td&gt;&lt;/tr&gt;&lt;/Body&gt;
/// &lt;/VelleTable&gt;
/// </code>
/// </example>
public partial class VelleTable { }

/// <summary>
/// Renders a WAI-ARIA tablist and panels with keyboard navigation (<c>ArrowLeft</c>, <c>ArrowRight</c>, <c>Home</c>, <c>End</c>) and enhanced-navigation state sync.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/>, <see cref="Label"/> (<c>aria-label</c>), <see cref="Items"/> (<see cref="VelleTab"/> definitions).</para>
/// <para><b>Optional parameters:</b> <see cref="SelectedIndex"/> (default <c>0</c>), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleTabs Id="account-tabs" Label="Account sections" Items="@tabs" /&gt;
/// </code>
/// </example>
public partial class VelleTabs { }

// ============================================================================
// Forms
// ============================================================================

/// <summary>
/// Automatically saves the enclosed form after changes settle, using either background <c>fetch()</c> or Blazor Enhanced form submission.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="IntervalMs"/> (debounce delay in milliseconds, default <c>3000</c>), <see cref="Mode"/> (<see cref="VelleAutosaveMode.Fetch"/> or <see cref="VelleAutosaveMode.Submit"/>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAutosave IntervalMs="1500" Mode="VelleAutosaveMode.Submit"&gt;
///     &lt;EditForm Model="@Input" FormName="draft" Enhance OnValidSubmit="Save"&gt;...&lt;/EditForm&gt;
/// &lt;/VelleAutosave&gt;
/// </code>
/// </example>
public partial class VelleAutosave { }

/// <summary>
/// Coordinates a master "select all" checkbox (<c>data-velle-check-all-master</c>) with dependent item checkboxes (<c>data-velle-check-all-item</c>), including indeterminate state.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCheckAll&gt;
///     &lt;label&gt;&lt;input type="checkbox" class="input" data-velle-check-all-master /&gt; Select all&lt;/label&gt;
///     &lt;label&gt;&lt;input type="checkbox" class="input" data-velle-check-all-item /&gt; Item 1&lt;/label&gt;
/// &lt;/VelleCheckAll&gt;
/// </code>
/// </example>
public partial class VelleCheckAll { }

/// <summary>
/// Renders a searchable dropdown combobox backed by a hidden form input, with keyboard navigation and <c>EditContext</c> validation support.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Options"/> (<see cref="VelleSelectOption"/> list), <see cref="Label"/>, <see cref="Placeholder"/>, <see cref="Value"/>, <see cref="For"/> (model expression for value and validation), <see cref="Id"/>, <see cref="ChildContent"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCombobox Name="Input.Country" Label="Country" For="() =&gt; Input!.Country" Options="@countries" Placeholder="Search countries..." /&gt;
/// </code>
/// </example>
public partial class VelleCombobox { }

/// <summary>
/// Renders a labeled date, date-time, or time picker enhanced by a locally vendored, lazy-loaded Flatpickr instance with <c>EditContext</c> validation and Blazor enhanced-navigation cleanup.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted field name), <see cref="Label"/>.</para>
/// <para><b>Optional parameters:</b> <see cref="For"/> (formats <c>DateOnly</c>, <c>DateTime</c>, <c>DateTimeOffset</c>, <c>TimeOnly</c>), <see cref="Value"/>, <see cref="Placeholder"/>, <see cref="Type"/> (<see cref="VelleDatepickerType"/>), <see cref="Mode"/> (<see cref="VelleDatepickerMode"/>), <see cref="DisabledDates"/>, <see cref="ShowMonths"/>, <see cref="DateFormat"/>, <see cref="DateTimeFormat"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// <para>Enable datepicker styles via <c>&lt;VelleStyles IncludeDatepicker="true" /&gt;</c>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleDatepicker Name="Input.DueDate" Label="Due date" For="() =&gt; Input!.DueDate" /&gt;
/// </code>
/// </example>
public partial class VelleDatepicker { }

/// <summary>
/// Renders a drag-and-drop file upload zone with client-side MIME type, file size, and file count validation.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (file input field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="Description"/>, <see cref="Accept"/>, <see cref="Multiple"/> (default <c>true</c>), <see cref="Disabled"/>, <see cref="MaxFileSizeMb"/>, <see cref="MaxFiles"/>, <see cref="TypeMessage"/>, <see cref="SizeMessage"/>, <see cref="CountMessage"/>, <see cref="IconContent"/>, <see cref="Id"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleDropzone Name="Input.Files" Accept="image/*,.pdf" MaxFileSizeMb="10" MaxFiles="5" /&gt;
/// </code>
/// </example>
public partial class VelleDropzone { }

/// <summary>
/// Renders a synchronized dual-thumb range slider for selecting a minimum and maximum numeric bound in Static SSR forms.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="MinName"/>, <see cref="MaxName"/> (submitted form field names).</para>
/// <para><b>Optional parameters:</b> <see cref="Min"/> (default <c>0</c>), <see cref="Max"/> (default <c>100</c>), <see cref="Step"/> (default <c>1</c>), <see cref="MinValue"/>, <see cref="MaxValue"/>, <see cref="MinFor"/>, <see cref="MaxFor"/>, <see cref="MinLabel"/>, <see cref="MaxLabel"/>, <see cref="Precision"/>, <see cref="Disabled"/>, <see cref="MinId"/>, <see cref="MaxId"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleDualRange MinName="Filter.MinPrice" MaxName="Filter.MaxPrice" Min="0" Max="500" MinValue="50" MaxValue="250" /&gt;
/// </code>
/// </example>
public partial class VelleDualRange { }

/// <summary>
/// Renders a rich text HTML editor powered by a lazy-loaded Lexxy instance with Markdown shortcuts, optional tables/code blocks, file attachment uploads, and <c>EditContext</c> form binding.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted HTML form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="Description"/>, <see cref="Value"/>, <see cref="For"/>, <see cref="Placeholder"/>, <see cref="Markdown"/> (default <c>true</c>), <see cref="Tables"/> (default <c>true</c>), <see cref="CodeBlocks"/> (default <c>true</c>), <see cref="Toolbar"/> (default <c>true</c>), <see cref="UploadUrl"/> (endpoint returning <see cref="VelleAttachmentResult"/>), <see cref="UploadFieldName"/>, <see cref="PermittedAttachmentTypes"/>, <see cref="Required"/>, <see cref="Disabled"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// <para>Enable editor styles via <c>&lt;VelleStyles IncludeEditor="true" /&gt;</c>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleEditor Name="Input.Body" Label="Article body" For="() =&gt; Input!.Body" UploadUrl="/api/uploads" /&gt;
/// </code>
/// </example>
public partial class VelleEditor { }

/// <summary>
/// Wraps a form or controls to provide Alpine helpers for debounced auto-submission, dirty tracking, and reset actions.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="DebounceMs"/> (default <c>300</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleFormHelper DebounceMs="250"&gt;
///     &lt;form method="get" action="/search"&gt;...&lt;/form&gt;
/// &lt;/VelleFormHelper&gt;
/// </code>
/// </example>
public partial class VelleFormHelper { }

/// <summary>
/// Renders a styled text input, textarea (<see cref="Multiline"/>), or native input type with optional label, description, and <c>EditContext</c> validation state.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="Description"/>, <see cref="Type"/> (default <c>"text"</c>), <see cref="Multiline"/>, <see cref="Rows"/>, <see cref="Value"/>, <see cref="Checked"/>, <see cref="For"/>, <see cref="Placeholder"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleInput Name="Input.Email" Label="Email address" Type="email" For="() =&gt; Input!.Email" required /&gt;
/// </code>
/// </example>
public partial class VelleInput { }

/// <summary>
/// Renders a text input with a client-side clear button that appears when the field has a value.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="Type"/> (default <c>"text"</c>), <see cref="Value"/>, <see cref="For"/>, <see cref="Placeholder"/>, <see cref="ClearLabel"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleInputClearable Name="Query" Label="Search" Placeholder="Filter items..." /&gt;
/// </code>
/// </example>
public partial class VelleInputClearable { }

/// <summary>
/// Renders a read-only input paired with a one-click copy-to-clipboard button and visual confirmation feedback.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Value"/> (text displayed and copied to the clipboard).</para>
/// <para><b>Optional parameters:</b> <see cref="Name"/>, <see cref="Id"/>, <see cref="Label"/>, <see cref="CopyLabel"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleInputCopyable Label="API Key" Value="vl_live_1234567890" /&gt;
/// </code>
/// </example>
public partial class VelleInputCopyable { }

/// <summary>
/// Renders a formatted input powered by <c>@alpinejs/mask</c> supporting static pattern masks (phone, date, postal code) and dynamic money formatting.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Mode"/> (<see cref="VelleInputMaskMode.Pattern"/> or <see cref="VelleInputMaskMode.Money"/>), <see cref="Mask"/> (e.g. <c>"(999) 999-9999"</c>), <see cref="DecimalSeparator"/>, <see cref="ThousandsSeparator"/>, <see cref="Precision"/>, <see cref="Label"/>, <see cref="Description"/>, <see cref="Value"/>, <see cref="For"/>, <see cref="Placeholder"/>, <see cref="InputMode"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleInputMask Name="Input.Phone" Label="Phone" Mask="(999) 999-9999" Placeholder="(555) 123-4567" /&gt;
/// </code>
/// </example>
public partial class VelleInputMask { }

/// <summary>
/// Renders a multi-slot one-time passcode (OTP) input with automatic focus advance, paste splitting, and a single synchronized hidden form field.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted combined code field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Length"/> (default <c>6</c>), <see cref="GroupSize"/>, <see cref="Pattern"/> (<see cref="VelleOtpPattern"/>), <see cref="Large"/>, <see cref="Label"/>, <see cref="Value"/>, <see cref="For"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleInputOtp Name="Input.Code" Label="Verification code" Length="6" GroupSize="3" /&gt;
/// </code>
/// </example>
public partial class VelleInputOtp { }

/// <summary>
/// Renders a password input with a toggle button to reveal or mask the entered value.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="Value"/>, <see cref="For"/>, <see cref="Placeholder"/>, <see cref="ToggleLabel"/>, <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleInputRevealable Name="Input.Password" Label="Password" For="() =&gt; Input!.Password" /&gt;
/// </code>
/// </example>
public partial class VelleInputRevealable { }

/// <summary>
/// Renders a labeled toggle switch checkbox (<c>role="switch"</c>) with optional description, hidden false input for Static SSR model binding, and <c>EditContext</c> validation support.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/>, <see cref="Label"/>.</para>
/// <para><b>Optional parameters:</b> <see cref="Description"/>, <see cref="Checked"/>, <see cref="For"/>, <see cref="Value"/> (default <c>"true"</c>), <see cref="IncludeHiddenFalse"/> (default <c>true</c>), <see cref="Size"/> (<see cref="VelleSwitchSize"/>), <see cref="Id"/>, <see cref="Class"/>, <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSwitch Name="Input.EmailAlerts" Label="Email alerts" Description="Receive weekly digests." For="() =&gt; Input!.EmailAlerts" /&gt;
/// </code>
/// </example>
public partial class VelleSwitch { }

/// <summary>
/// Renders a pressable toggle button backed by a checkbox input for Static SSR form submission.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (submitted form field name).</para>
/// <para><b>Optional parameters:</b> <see cref="Checked"/>, <see cref="For"/>, <see cref="Value"/> (default <c>"true"</c>), <see cref="IncludeHiddenFalse"/> (default <c>true</c>), <see cref="Disabled"/>, <see cref="Id"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleToggle Name="Input.Pinned" For="() =&gt; Input!.Pinned"&gt;Pin to top&lt;/VelleToggle&gt;
/// </code>
/// </example>
public partial class VelleToggle { }

/// <summary>
/// Renders an image upload control with instant client-side preview and optional removal checkbox for Static SSR forms.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Name"/> (file input name), <see cref="DefaultImage"/> (fallback placeholder URL).</para>
/// <para><b>Optional parameters:</b> <see cref="CurrentImage"/>, <see cref="RemoveName"/>, <see cref="Accept"/>, <see cref="Alt"/>, <see cref="UploadLabel"/>, <see cref="RemoveLabel"/>, <see cref="PreviewSize"/>, <see cref="ShowRemove"/>, <see cref="Disabled"/>, <see cref="Id"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleUploadPreview Name="Input.Avatar" CurrentImage="@user.AvatarUrl" DefaultImage="/images/default-avatar.svg" RemoveName="Input.RemoveAvatar" /&gt;
/// </code>
/// </example>
public partial class VelleUploadPreview { }

// ============================================================================
// Overlays
// ============================================================================

/// <summary>
/// Renders a searchable command palette with instant client-side filtering and keyboard arrow/Enter navigation.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/> (unique DOM identifier).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="SearchLabel"/>, <see cref="Placeholder"/>, <see cref="EmptyText"/>, <see cref="ChildContent"/> (<see cref="VelleCommandGroup"/>, <see cref="VelleCommandItem"/>, <see cref="VelleCommandSeparator"/>), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCommand Id="quick-open" Placeholder="Jump to..."&gt;
///     &lt;VelleCommandGroup Heading="Navigation"&gt;
///         &lt;VelleCommandItem Href="/dashboard" Icon="layout-dashboard"&gt;Dashboard&lt;/VelleCommandItem&gt;
///     &lt;/VelleCommandGroup&gt;
/// &lt;/VelleCommand&gt;
/// </code>
/// </example>
public partial class VelleCommand { }

/// <summary>
/// Groups related <see cref="VelleCommandItem"/> entries under a labeled heading inside <see cref="VelleCommand"/>.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Heading"/>.</para>
/// <para><b>Optional parameters:</b> <see cref="Id"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCommandGroup Heading="Actions"&gt;...&lt;/VelleCommandGroup&gt;
/// </code>
/// </example>
public partial class VelleCommandGroup { }

/// <summary>
/// Renders a filterable action button or link inside <see cref="VelleCommand"/> or <see cref="VelleCommandGroup"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Href"/> (renders a link when set), <see cref="Type"/>, <see cref="Value"/>, <see cref="Keywords"/> (extra search terms), <see cref="Icon"/>, <see cref="Shortcut"/>, <see cref="Disabled"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCommandItem Href="/settings" Icon="settings" Shortcut="⌘," Keywords="preferences account"&gt;Settings&lt;/VelleCommandItem&gt;
/// </code>
/// </example>
public partial class VelleCommandItem { }

/// <summary>
/// Renders a visual divider between groups or items inside <see cref="VelleCommand"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleCommandSeparator /&gt;
/// </code>
/// </example>
public partial class VelleCommandSeparator { }

/// <summary>
/// Renders a reusable global confirmation <c>&lt;dialog role="alertdialog"&gt;</c> that intercepts clicks and form submissions carrying <c>data-confirm</c>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Id"/> (default <c>"velle-confirm"</c>), <see cref="DefaultText"/>, <see cref="CancelText"/>, <see cref="ConfirmText"/>, <see cref="ConfirmVariant"/> (<see cref="VelleButtonVariant.Negative"/> by default), <see cref="Class"/>.</para>
/// <para>Place once in your main layout and annotate destructive buttons, links, or forms with <c>data-confirm="Delete project?"</c>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleConfirm ConfirmText="Delete" /&gt;
/// &lt;button type="submit" class="btn btn--negative" data-confirm="Delete this item?"&gt;Delete&lt;/button&gt;
/// </code>
/// </example>
public partial class VelleConfirm { }

/// <summary>
/// Renders a right-click context menu positioned at the pointer using the native HTML Popover API and Alpine.js.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/> (unique popover identifier).</para>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (default <c>"Context menu"</c>), <see cref="ChildContent"/> (right-click target region), <see cref="MenuContent"/> (<see cref="VelleMenuItem"/>, <see cref="VelleMenuHeader"/>, <see cref="VelleMenuSeparator"/>), <see cref="Class"/>, <see cref="PopoverClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleContextMenu Id="row-menu"&gt;
///     &lt;ChildContent&gt;&lt;div class="card"&gt;Right-click here&lt;/div&gt;&lt;/ChildContent&gt;
///     &lt;MenuContent&gt;&lt;VelleMenuItem Icon="copy"&gt;Duplicate&lt;/VelleMenuItem&gt;&lt;/MenuContent&gt;
/// &lt;/VelleContextMenu&gt;
/// </code>
/// </example>
public partial class VelleContextMenu { }

/// <summary>
/// Renders a native <c>&lt;dialog&gt;</c> modal managed by Alpine.js with optional trigger button and server-driven <see cref="Open"/> synchronization across enhanced form posts.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/>, <see cref="Title"/>.</para>
/// <para><b>Optional parameters:</b> <see cref="TriggerText"/>, <see cref="TriggerClass"/>, <see cref="Trigger"/> (custom trigger calling <c>x-on:click="show"</c>), <see cref="Open"/> (keep open on server validation error), <see cref="ShowCloseButton"/> (default <c>true</c>), <see cref="CloseText"/>, <see cref="Footer"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleDialog Id="edit-dialog" Title="Edit profile" TriggerText="Edit" Open="@dialogOpen"&gt;
///     &lt;p&gt;Dialog body content.&lt;/p&gt;
/// &lt;/VelleDialog&gt;
/// </code>
/// </example>
public partial class VelleDialog { }

/// <summary>
/// Renders a trigger button and an anchored dropdown menu popover with keyboard arrow navigation.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/>, <see cref="Label"/>.</para>
/// <para><b>Optional parameters:</b> <see cref="Placement"/> (<see cref="VellePopoverPlacement"/>), <see cref="TriggerText"/>, <see cref="TriggerClass"/>, <see cref="Trigger"/>, <see cref="ChildContent"/> (<see cref="VelleMenuItem"/>, <see cref="VelleMenuHeader"/>, <see cref="VelleMenuSeparator"/>), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleDropdown Id="actions" Label="Item actions" TriggerText="Actions"&gt;
///     &lt;VelleMenuItem Icon="pencil" Href="/edit"&gt;Edit&lt;/VelleMenuItem&gt;
///     &lt;VelleMenuSeparator /&gt;
///     &lt;VelleMenuItem Icon="trash-2"&gt;Delete&lt;/VelleMenuItem&gt;
/// &lt;/VelleDropdown&gt;
/// </code>
/// </example>
public partial class VelleDropdown { }

/// <summary>
/// Renders an auto-dismissing toast notification banner suitable for Static SSR flash messages.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Message"/>, <see cref="Icon"/> (Lucide icon name), <see cref="Extended"/> (longer display duration), <see cref="Role"/> (default <c>"status"</c>), <see cref="ChildContent"/>, <see cref="Class"/>, <see cref="ContentClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleFlash Icon="check" Message="Changes saved." /&gt;
/// </code>
/// </example>
public partial class VelleFlash { }

/// <summary>
/// Renders a modal media lightbox container that opens full-size previews when nested <see cref="VelleLightboxLink"/> items are clicked.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Label"/>, <see cref="CloseLabel"/>, <see cref="DownloadLabel"/>, <see cref="ShowDownload"/>, <see cref="ChildContent"/> (<see cref="VelleLightboxLink"/> triggers), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleLightbox ShowDownload="true"&gt;
///     &lt;VelleLightboxLink Href="/images/full.jpg"&gt;&lt;img src="/images/thumb.jpg" alt="Preview" /&gt;&lt;/VelleLightboxLink&gt;
/// &lt;/VelleLightbox&gt;
/// </code>
/// </example>
public partial class VelleLightbox { }

/// <summary>
/// Renders a clickable media thumbnail trigger inside <see cref="VelleLightbox"/>.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Href"/> (full-size image URL).</para>
/// <para><b>Optional parameters:</b> <see cref="DownloadUrl"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleLightboxLink Href="/images/photo-full.jpg"&gt;&lt;img src="/images/photo-thumb.jpg" alt="Photo" /&gt;&lt;/VelleLightboxLink&gt;
/// </code>
/// </example>
public partial class VelleLightboxLink { }

/// <summary>
/// Renders a keyboard-navigable menu list container for <see cref="VelleMenuItem"/>, <see cref="VelleMenuHeader"/>, and <see cref="VelleMenuSeparator"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleMenu&gt;
///     &lt;VelleMenuHeader&gt;Account&lt;/VelleMenuHeader&gt;
///     &lt;VelleMenuItem Href="/profile" Icon="user"&gt;Profile&lt;/VelleMenuItem&gt;
/// &lt;/VelleMenu&gt;
/// </code>
/// </example>
public partial class VelleMenu { }

/// <summary>
/// Renders a non-interactive section heading inside <see cref="VelleMenu"/>, <see cref="VelleDropdown"/>, or <see cref="VelleContextMenu"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleMenuHeader&gt;Workspace&lt;/VelleMenuHeader&gt;
/// </code>
/// </example>
public partial class VelleMenuHeader { }

/// <summary>
/// Renders a menu action button or link inside <see cref="VelleMenu"/>, <see cref="VelleDropdown"/>, or <see cref="VelleContextMenu"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Href"/>, <see cref="Type"/> (default <c>"button"</c>), <see cref="Icon"/>, <see cref="Shortcut"/>, <see cref="Disabled"/>, <see cref="PopoverTarget"/>, <see cref="CloseOnClick"/> (default <c>true</c>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleMenuItem Icon="log-out" Shortcut="⇧⌘Q"&gt;Sign out&lt;/VelleMenuItem&gt;
/// </code>
/// </example>
public partial class VelleMenuItem { }

/// <summary>
/// Renders a horizontal separator between groups of items inside <see cref="VelleMenu"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleMenuSeparator /&gt;
/// </code>
/// </example>
public partial class VelleMenuSeparator { }

/// <summary>
/// Renders a floating popover anchored to a trigger using the native HTML Popover API with click or hover activation.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/> (unique popover identifier).</para>
/// <para><b>Optional parameters:</b> <see cref="Placement"/> (<see cref="VellePopoverPlacement"/>), <see cref="TriggerMode"/> (<see cref="VellePopoverTrigger.Click"/> or <see cref="VellePopoverTrigger.Hover"/>), <see cref="PopoverMode"/> (default <c>"auto"</c>), <see cref="TriggerText"/>, <see cref="TriggerClass"/>, <see cref="Trigger"/>, <see cref="Role"/>, <see cref="Label"/>, <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VellePopover Id="info-pop" TriggerText="More info"&gt;
///     &lt;p&gt;Helpful details shown in an anchored popover.&lt;/p&gt;
/// &lt;/VellePopover&gt;
/// </code>
/// </example>
public partial class VellePopover { }

/// <summary>
/// Renders a slide-over drawer modal backed by a native <c>&lt;dialog&gt;</c> that enters from the left or right edge.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Id"/> (unique dialog identifier).</para>
/// <para><b>Optional parameters:</b> <see cref="Side"/> (<see cref="VelleSheetSide.Right"/> or <see cref="VelleSheetSide.Left"/>), <see cref="Title"/>, <see cref="Description"/>, <see cref="Label"/>, <see cref="TriggerText"/>, <see cref="TriggerClass"/>, <see cref="Trigger"/>, <see cref="Open"/>, <see cref="ShowCloseButton"/> (default <c>true</c>), <see cref="CloseLabel"/>, <see cref="ChildContent"/>, <see cref="Class"/>, <see cref="ContentClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSheet Id="filters-sheet" Title="Filters" TriggerText="Filters" Side="VelleSheetSide.Right"&gt;
///     &lt;p&gt;Filter controls.&lt;/p&gt;
/// &lt;/VelleSheet&gt;
/// </code>
/// </example>
public partial class VelleSheet { }

// ============================================================================
// Layout
// ============================================================================

/// <summary>
/// Renders a Light / Dark / System theme switcher dropdown that persists the selected color scheme in <c>localStorage</c> and updates <c>document.documentElement</c>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Id"/> (default <c>"color-scheme"</c>), <see cref="Placement"/>, <see cref="Label"/>, <see cref="LightText"/>, <see cref="DarkText"/>, <see cref="SystemText"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleColorScheme /&gt;
/// </code>
/// </example>
public partial class VelleColorScheme { }

/// <summary>
/// Renders an application page shell supporting sidebar, header-only, or centered layout grids.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Variant"/> (<see cref="VelleLayoutVariant.Sidebar"/>, <see cref="VelleLayoutVariant.Header"/>, or <see cref="VelleLayoutVariant.Centered"/>), <see cref="SidebarClosed"/>, <see cref="Header"/>, <see cref="Sidebar"/>, <see cref="ChildContent"/>, <see cref="Class"/>, <see cref="HeaderClass"/>, <see cref="SidebarClass"/>, <see cref="MainClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleLayout Variant="VelleLayoutVariant.Sidebar"&gt;
///     &lt;Header&gt;App Bar&lt;/Header&gt;
///     &lt;Sidebar&gt;&lt;VelleSidebarMenu&gt;...&lt;/VelleSidebarMenu&gt;&lt;/Sidebar&gt;
///     &lt;ChildContent&gt;Main content&lt;/ChildContent&gt;
/// &lt;/VelleLayout&gt;
/// </code>
/// </example>
public partial class VelleLayout { }

/// <summary>
/// Renders a sidebar navigation landmark with scrollable content and an optional pinned footer slot, typically used inside <see cref="VelleLayout.Sidebar"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (default <c>"Sidebar navigation"</c>), <see cref="ChildContent"/>, <see cref="Footer"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleSidebarMenu Label="Main navigation"&gt;
///     &lt;a class="btn sidebar-menu__button" href="/"&gt;Home&lt;/a&gt;
/// &lt;/VelleSidebarMenu&gt;
/// </code>
/// </example>
public partial class VelleSidebarMenu { }

/// <summary>
/// Renders a split-pane container whose <see cref="VelleResizablePanel"/> children can be resized with pointer drag or keyboard arrows via <see cref="VelleResizableHandle"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Orientation"/> (<see cref="VelleOrientation.Horizontal"/> or <see cref="VelleOrientation.Vertical"/>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleResizable&gt;
///     &lt;VelleResizablePanel InitialSize="30" MinSize="20"&gt;Sidebar&lt;/VelleResizablePanel&gt;
///     &lt;VelleResizableHandle /&gt;
///     &lt;VelleResizablePanel InitialSize="70"&gt;Editor&lt;/VelleResizablePanel&gt;
/// &lt;/VelleResizable&gt;
/// </code>
/// </example>
public partial class VelleResizable { }

/// <summary>
/// Renders an interactive drag and keyboard-accessible splitter handle between two <see cref="VelleResizablePanel"/> siblings inside <see cref="VelleResizable"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Label"/> (default <c>"Resize panels"</c>), <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleResizableHandle Label="Resize sidebar" /&gt;
/// </code>
/// </example>
public partial class VelleResizableHandle { }

/// <summary>
/// Represents an individual resizable pane inside <see cref="VelleResizable"/>.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="InitialSize"/> (percentage), <see cref="MinSize"/> (percentage), <see cref="MaxSize"/> (percentage), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleResizablePanel InitialSize="40" MinSize="20" MaxSize="70"&gt;Pane content&lt;/VelleResizablePanel&gt;
/// </code>
/// </example>
public partial class VelleResizablePanel { }

// ============================================================================
// Behaviors
// ============================================================================

/// <summary>
/// Smoothly animates DOM additions, removals, and reorders of direct child elements using FLIP transitions.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAutoAnimate class="flex flex-col gap"&gt;
///     @foreach (var item in Items) { &lt;div&gt;@item&lt;/div&gt; }
/// &lt;/VelleAutoAnimate&gt;
/// </code>
/// </example>
public partial class VelleAutoAnimate { }

/// <summary>
/// Automatically selects text inside a nested input or textarea when it receives focus.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Always"/> (re-select on every focus instead of first focus only), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleAutoSelect&gt;
///     &lt;input class="input" value="Select me on focus" /&gt;
/// &lt;/VelleAutoSelect&gt;
/// </code>
/// </example>
public partial class VelleAutoSelect { }

/// <summary>
/// Renders a button that toggles the browser Fullscreen API on the page or a target element matched by CSS selector.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="TargetSelector"/> (defaults to <c>document.documentElement</c>), <see cref="Label"/>, <see cref="Variant"/> (<see cref="VelleButtonVariant"/>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleFullscreen TargetSelector="#chart-card" Label="Toggle fullscreen" /&gt;
/// </code>
/// </example>
public partial class VelleFullscreen { }

/// <summary>
/// Binds a global keyboard shortcut (such as <c>"/"</c> or <c>"meta+k"</c>) to click or focus the first interactive element inside <see cref="ChildContent"/>.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Keys"/> (shortcut specification, e.g. <c>"/"</c>, <c>"meta+k"</c>, <c>"ctrl+s"</c>).</para>
/// <para><b>Optional parameters:</b> <see cref="Action"/> (<see cref="VelleHotkeyAction.Click"/> or <see cref="VelleHotkeyAction.Focus"/>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleHotkey Keys="/" Action="VelleHotkeyAction.Focus"&gt;
///     &lt;input type="search" class="input" placeholder="Search (/)" /&gt;
/// &lt;/VelleHotkey&gt;
/// </code>
/// </example>
public partial class VelleHotkey { }

/// <summary>
/// Renders a <c>&lt;time&gt;</c> element formatted on the server as a fallback and progressively enhanced in the browser into the visitor's local timezone and locale.
/// </summary>
/// <remarks>
/// <para><b>Required parameters:</b> <see cref="Value"/> (<see cref="DateTimeOffset"/> timestamp).</para>
/// <para><b>Optional parameters:</b> <see cref="Format"/> (<see cref="VelleLocalTimeFormat"/>, default <see cref="VelleLocalTimeFormat.DateTime"/>), <see cref="FallbackFormat"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleLocalTime Value="@post.PublishedAt" Format="VelleLocalTimeFormat.Ago" /&gt;
/// </code>
/// </example>
public partial class VelleLocalTime { }

/// <summary>
/// Writes the visitor's IANA timezone identifier (e.g. <c>"America/Chicago"</c>) into a browser cookie so server-rendered pages can read it on subsequent requests.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="CookieName"/> (default <c>"timezone"</c>).</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleTimezoneCookie CookieName="tz" /&gt;
/// </code>
/// </example>
public partial class VelleTimezoneCookie { }

/// <summary>
/// Provides an Alpine scope exposing <c>toggle</c>, <c>add</c>, and <c>remove</c> actions to toggle a CSS class on the wrapper or a target element.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="ClassName"/> (default <c>"closed"</c>), <see cref="TargetSelector"/> (defaults to the wrapper itself), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleToggleClass ClassName="open" TargetSelector="#panel"&gt;
///     &lt;button type="button" class="btn" x-on:click="toggle"&gt;Toggle panel&lt;/button&gt;
/// &lt;/VelleToggleClass&gt;
/// </code>
/// </example>
public partial class VelleToggleClass { }

/// <summary>
/// Renders a Web Share API button that opens the native OS share sheet on supported browsers and optionally hides itself where unsupported.
/// </summary>
/// <remarks>
/// <para><b>Optional parameters:</b> <see cref="Title"/>, <see cref="Text"/>, <see cref="Url"/>, <see cref="FileUrl"/>, <see cref="Label"/>, <see cref="AlwaysShow"/>, <see cref="Variant"/> (<see cref="VelleButtonVariant"/>), <see cref="ChildContent"/>, <see cref="Class"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VelleWebShare Title="Velle.Blazor" Url="https://codedbyshoe.github.io/Velle/" Label="Share" /&gt;
/// </code>
/// </example>
public partial class VelleWebShare { }
