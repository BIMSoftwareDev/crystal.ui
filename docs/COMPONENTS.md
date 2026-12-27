# Crystal.UI Components

The index is assembled from the demo application (`src/Crystal.UI.Demo/Views`) — every section
of a demo view becomes a list item. Live examples and XAML snippets are in the demo itself.

## Actionbar

- **A context panel when rows are selected in the table (DataGrid)** — When one or more checkboxes are selected, an Actionbar with a counter of selected rows slides in at the bottom of the table. Clicking the cross (×) or pressing Esc clears the selection.
- **An arbitrary header (Header) and extra commands** — The Header property overrides the text counter and lets you place a status indicator or any UI content to the left of the commands.

## Badge

- **Variants (Variant)** — Eight semantic style variants of the standalone Badge control.
- **Formatting, limits and shape** — Number abbreviation above MaxValue, control of zero display (ShowZero), a compact dot mode (IsDot) and a pill toggle (IsPill).
- **The Badged container and the cutout outline (ShowCutout)** — The Badged control wraps arbitrary content. The ShowCutout property creates a contrasting border in the background color around the badge.
- **Attached badge (BadgeAssist)** — Lets you attach a badge to any FrameworkElement through AdornerLayer without wrapping it in an extra container.
- **Positioning (BadgePlacementMode)** — Eight anchor points for placing the indicator relative to the target element.
- **Dynamic update and animation (AnimateOnChange)** — A scale pulse animation runs when the value changes. At 0 the badge with ShowZero=False hides automatically.

## Banner

- **Semantic colors (Color)** — Six color schemes in the base Subtle variant. The icon is picked automatically from the chosen color.
- **Appearance variants (Variant)** — Comparison of the Subtle (soft background), Filled (contrasting fill) and Outline (outlined on a clean background) styles.
- **Layout and size (Size)** — The Inline mode places the header and text on a single line; the Stacked mode puts the description below the header and stretches the content to full width.
- **Actions (ActionContent), icons and states** — The ActionContent property lets you embed action buttons to the right of the text. The icon can be turned off with ShowIcon=False.
- **Interactive closing (IsClosable and two-way IsOpen binding)** — Click the cross on the right of any banner to execute DismissCommand and hide it. The button in the section header brings all banners back.

## Button

- **Style variants (Styles)** — Seven base style variants. The Crystal.Button.Primary style is applied to Button by default.
- **Button sizes (ButtonAssist.Size)** — Four height sizes for text buttons: Xs, Sm, Default and Lg.
- **Buttons with icons (LeadingIcon and TrailingIcon)** — The attached properties HasLeadingIcon / LeadingIcon and HasTrailingIcon / TrailingIcon add icons on the left, on the right or on both sides without overriding ContentTemplate.
- **Icon buttons (IconXs, IconSm, Icon, IconLg)** — With Content={x:Null} and one of the icon sizes selected, the button becomes square and automatically zeroes the outer padding of the icon.
- **Shape and effect customization (ButtonAssist)** — Corner radius settings through ButtonAssist.CornerRadius, text underline on hover (UnderlineOnHover) and shadows (ElevationAssist).
- **Activity states (IsEnabled)** — With IsEnabled=False the root container of the button automatically lowers its opacity to Crystal.Opacity.Disabled and switches the cursor to the standard arrow.

## Card

- **Card structure (Header, Content, Footer)** — A card may consist of the body only, or have a header, a footer or all three sections at once.
- **Section dividers and auto-hiding of the body** — The IsHeaderDividerVisible and IsFooterDividerVisible properties add separator lines and automatically align the inner padding of the sections. If Content is not set, PART_Body hides automatically.
- **Clipping to the outline (ClipContent) and the corner radius** — With ClipContent=True the inner container is clipped by a RectangleGeometry that accounts for UniformCornerRadius and border thickness — ideal for banners and cards with a media header.
- **Shadow and surface variants** — By default a card has a medium shadow (Elevation=Medium). For nested cards or flat panels the shadow can be turned off (Elevation=None) and the background brush changed.
- **Interactive parameter tuning** — Toggle the section dividers and content clipping in real time.

## Colors

- **The PaletteBrush and DisplayPaletteBrush markup extensions** — Let you access any shade of the base or Display palette right in XAML with automatic refresh when the theme changes.
- **Semantic brushes (Crystal.Brush.*)** — The main surface, status and chart tokens that the library controls use.
- **Base palette (CrystalPaletteColor)** — The Neutral scale (0..13) and 8 base color scales (0..9). Click a shade to copy the resource key Crystal.Brush.Palette.*.
- **Display palette (CrystalDisplayPaletteColor)** — 19 extended color scales (0..9) for avatars, charts, labels and data categorization.

## DataGrid

- **An interactive table, column types and Chrome slots** — Supports Label, Description, ToolbarContent and FooterContent. One-click cell editing (EnableEditBoxAssist) is enabled, as well as automatic styling of Text, CheckBox, ComboBox and Hyperlink columns.
- **Row density (Density) and the Striped style** — The DataGridAssist.Density property controls the height of rows, headers and the inner padding of cells: Compact (32px), Standard (40px) and Comfortable (52px).
- **Loading (IsLoading) and empty table (EmptyState) states** — When ItemsSource is empty the table automatically shows EmptyText or a custom EmptyContent below the column headers. With IsLoading=True a non-blocking overlay with a spinner is shown above the rows.
- **Surface variants (Elevated and Flat)** — Crystal.DataGrid.Elevated adds a shadow to the table card, while Crystal.DataGrid.Flat removes the outer border and corner radius for embedding inside other containers.

## DialogHost

- **Dialog levels (DialogHostControl)** — Passing a ready DialogHostControl instance through the CommandParameter of the DialogHost.OpenDialogCommand command.
- **Arbitrary content (DialogContent)** — Any XAML markup or form can be placed inside DialogContent and closed through DialogHost.CloseDialogCommand.
- **Interactive container settings** — Control of closing on a click outside the window (CloseOnClickAway), by Esc (CloseOnEscape) and of the opening animation (AreTransitionsEnabled).
- **An asynchronous call from the ViewModel (DialogHost.Show)** — Calling the static method DialogHost.Show(content, identifier) from a ViewModel command and awaiting the closing result.

## Divider

- **Line style (LineStyle) and base styles** — Solid, Dashed and Dotted modes are supported, as well as the soft Crystal.Divider.Muted style and the Inset line offset.
- **Ready-made styles: Section, Chip and icons** — Built-in styles Crystal.Divider.Section for section headers, Crystal.Divider.Chip for chips in a line break, plus PackIcon support.
- **Header positioning (HeaderPlacement)** — Placement of the header in the line break (Left, Center, Right with the EdgeLineLength parameter), above the line (*Top) and below the line (*Bottom).
- **Vertical mode (Crystal.Divider.Vertical)** — Used to separate buttons in toolbars, breadcrumbs and side panels, including with text in the break.
- **Interactive parameter validation** — Switch the header position and the line style in the card header.

## DrawerHost

- **Modal panels (OpenMode = Modal)** — Panels slide in over the content with a dimmed background. They close on a click outside the panel, with the Esc key or with the DrawerHost.CloseDrawerCommand command.
- **Pushing mode (OpenMode = Standard)** — In Standard mode the side panel shares one grid with the work area, pushing the main content without a blocking overlay.
- **A combined mode and protection against accidental closing** — Each side can have its own mode: for example a permanent menu on the left (LeftDrawerOpenMode=Standard) and a modal form on the right with closing on click-away disabled (RightDrawerCloseOnClickAway=False).

## ElementCard

- **Element card (plugin composite)** — Model element card: a header with name and type, semantic status tags, parameters and actions in the footer. Built from Card, Tag, Badge, PackIcon and Button — no new controls.

## Expander

- **Appearance variants (Styles)** — Five built-in styles: base transparent (Crystal.Expander), card (Outlined), with a highlighted header (Headered), inset (Inset) and minimalistic (Accordion).
- **An extended header (LeadingIcon, Description, HeaderAction)** — The ExpanderAssist attached properties add a leading icon, a two-line description and interactive elements on the right side of the header.
- **An accordion with single expansion (ExpanderAssist.GroupName)** — Elements sharing the same ExpanderAssist.GroupName automatically collapse neighbouring sections when the active one opens.
- **Indicator kind and position (ToggleKind & TogglePlacement)** — Control of the icon (Chevron, PlusMinus, None) and its position in the header (Right, Left, Inline).
- **Expand directions (ExpandDirection)** — Support for expanding upwards (Up) and sideways (Right / Left) with a vertical header orientation.

## GroupBox

- **Style variants** — Four built-in styles: the standard CrystalGroupBox (default), CrystalInsetGroupBox, CrystalHeaderedGroupBox and the lightweight CrystalMiniGroupBox.
- **Icon, description and divider (GroupBoxAssist)** — The attached properties Icon, Description and IsHeaderDividerVisible let you build informative headers without overriding HeaderTemplate.
- **Header actions (HeaderAction)** — The GroupBoxAssist.HeaderAction property places buttons, badges or toggles on the right side of the header.
- **Rounding, the compact mode without content and the states** — UniformCornerRadius settings, showing a GroupBox without a body (HasContent = False) and the IsEnabled = False state.

## Home

- **Quick start (App.xaml)** — Include the root CrystalTheme dictionary with a single line — it loads metrics, shadows, the corner radius scale, the theme palette and the control styles.
- **How to use the catalogue** — An interactive playground for exploring visual states and copying markup.

## Input

- **Surface variants (Variants)** — Four base field styles: Outline (default), Inset, Filled and Ghost, plus the ReadOnly and Disabled states.
- **Sizes (Size)** — Four standardized control heights (Xs, Sm, Md, Lg), synchronized between TextBox, PasswordBox and ComboBox.
- **TextBox: icons, addons and character counter** — Support for leading/trailing icons, text prefixes and suffixes, a clear button (HasClearButton), required fields (IsRequired) and a length counter.
- **A multi-line field (Textarea and ResizeDirection)** — The Crystal.TextBox.Textarea style enables line wrapping and resizing by dragging the bottom-right corner (Vertical, Horizontal, Both, None).
- **Password field (PasswordBox)** — Supports all TextBoxAssist visual properties, a built-in password reveal button (CanRevealPassword), a clear button and a character counter.
- **Drop-down list (ComboBox and ComboBoxAssist)** — Built-in search with real-time filtering (IsSearchEnabled), a reset button, a pinned footer, a loading indicator and an option to place the label on the left.
- **Semantic states (State)** — Consistent highlighting of the border, focus ring, helper text and error icon (ShowValidationIcon) for TextBox, PasswordBox and ComboBox.
- **Resizable text box (ResizableTextBox)** — A multi-line text box that can be resized by its corner (ResizableTextBox, ResizeDirection).
- **Slider (Slider)** — Horizontal sliders with tick marks (Slider, TickPlacement, TickFrequency); vertical sliders show no ticks. The focus ring shows the keyboard state.

## List

- **The base list and the navigation mode (CrystalNavigationListView)** — The default style (CrystalListView) and the style with a side indicator of the active item (CrystalNavigationListView).
- **Item and indicator customization (ListViewItemAssist)** — Settings for the side indicator geometry, an individual indicator color for particular rows and custom selection brushes.
- **Grid mode (GridView)** — Styled column headers (CrystalGridViewColumnHeader) with resize dividers and automatic horizontal scroll synchronization.
- **A static list (ShowHover=False, ShowSelected=False)** — Disabling the visual hover and selection response through ListViewAssist for informational lists and logs.
- **List box (ListBox)** — A virtualizing list box with the Crystal ListBox/ListBoxItem styles (selection and focus ring).

## Menu

- **Horizontal menu (Menu)** — A standard menu bar with drop-down submenus (TopLevelHeader), single click items (TopLevelItem), checkboxes and nested levels (SubmenuHeader).
- **Shortcut keys (UseKbdShortcut) and groups (IsLabel)** — When MenuAssist.UseKbdShortcut=True is set on the parent Menu or ContextMenu, key combinations are rendered as Kbd keys.
- **Items with a secondary description (MenuAssist.Description)** — Lets you add an explanatory subtitle to menu items and nested groups.
- **Context menu (ContextMenu) and scrolling (MaxDropDownHeight)** — Right-click the cards below to open a ContextMenu.

## ModelBrowser

- **Model browser (plugin composite)** — Model category tree with cascading checkboxes and counters, a search box and a summary of the checked categories. Built from Card, TextBox, TreeView and Tag — no new controls.

## PackIcon

- **Sizes and presets (Size & Styles)** — The size is set by the Size property, by style presets (Xs..Xl) or by the inherited PackIcon.DefaultSize property on a parent container.
- **Transformations and rotation (Flip, Rotation, Spin)** — Flipping on the axes (Flip), a static rotation (Rotation) and a hardware-accelerated spin animation (Spin, SpinDuration, SpinAutoReverse).
- **Icon container: Variants (PackIconContainer.Variant)** — Five variants of the container surface design: Outline, Subtle, Soft, Filled and Ghost.
- **Icon container: Color schemes (ColorScheme)** — Nine preset semantic palettes. They adapt the background, border and glyph color automatically.
- **Icon container: Sizes and Shape (Size & Shape)** — Five size presets (Xs 24px .. Xl 44px) and three geometric shapes (Rounded, Circle, Square).

## ProgressBar

- **Color variants (ProgressBarAssist.Variant)** — Six semantic color schemes to reflect the process status.
- **Sizes, rounding geometry and states** — Four preset sizes (Xs, Sm, Md, Lg), switching between a pill shape (IsPill) and a fixed CornerRadius, plus the Indeterminate and Disabled states.
- **Circular indicator and Spinner** — The Crystal.ProgressBar.Circular and Crystal.ProgressBar.Spinner styles support sizes Xs–Lg, line thickness (StrokeThickness) and all color variants.
- **The composite control (ProgressControl)** — A ready-made task indicator block with a header, explanatory text, completion percentage, a counter and an optional cancel button.
- **Smooth value animation (IsSmoothAnimationEnabled)** — When the Value property changes, the linear and circular indicators smoothly interpolate the width/arc angle with CubicEase (EaseOut).

## RulesEditor

- **Clash rules editor (plugin composite)** — List of clash rules: an enable switch, severity as a tag, description and removal. An "Add rule" button in the section header. Built from Card, ListView, CheckBox (Switch), Tag and Button. Hard clashes are Critical; soft clashes (clearance under tolerance) are Needs review.

## Scroller

- **Placement and auto-hide (IsAutoHideEnabled)** — Overlay draws the bar over the content, Docked reserves a separate column for it. IsAutoHideEnabled smoothly hides the bars when the cursor leaves the area.
- **Horizontal scrolling (SupportHorizontalScroll)** — Enables horizontal scrolling with Shift + mouse wheel or with the side tilt of the wheel (WM_MOUSEHWHEEL).
- **Scroll chaining in nested containers (OverscrollBehavior)** — Contain locks scrolling inside the container even at the edges; Auto passes the wheel to the parent page when the edge is reached; None isolates the wheel completely.
- **Scrollbar customization (ScrollBarAssist)** — Attached properties for the base thumb thickness, the hover thickness, the corner radius and the expansion.

## Snackbar

- **An interactive queue (SnackbarMessageQueue)** — The queue manages display time automatically, pauses the timer on mouse hover and moves errors (Error / Persistent) to the front.
- **Semantic types (SnackbarKind)** — Built-in vector status icons and an animated indicator for background tasks (Loading).
- **Surface styles (SnackbarAppearance)** — Four visual modes: Surface (default), Inverted (contrasting), Subtle (soft tint) and Filled (saturated fill).
- **Headers, actions (ActionContent) and custom icons** — Automatic or forced placement of the action button on the same line (Inline) or on the bottom line (SeparateLine).
- **Positioning (SnackbarPlacement)** — Click any dot to show a pop-up notification in the corresponding part of the view area.

## Tab

- **Appearance variants (Variant)** — Three base TabControl styles: Underlined (with a bottom line), Segmented (a switch on a track) and Pills (capsules).
- **Icons, counters and custom content (TabItemAssist)** — Support for LeadingIcon, TrailingIcon, built-in Counter chips (with custom brushes) and arbitrary content in the header.
- **Size scale (Size) and the IsFullWidth mode** — Three tab sizes (Sm, Md, Lg) and even filling of the available width through CrystalTabStripPanel (IsFullWidth=True).
- **Vertical tabs and the side indicator** — The Crystal.TabControl.Navigation style (TabStripPlacement=Left, Variant=Pills) with a side selection indicator (ShowSelectionIndicator).
- **Strip scrolling (IsScrollable) and header slots** — When content overflows, scroll buttons appear automatically and the mouse wheel works. The HeaderLeadingContent and HeaderTrailingContent slots are available on the left and right of the bar.
- **Closable and dynamic tabs (AreTabsClosable / CanUserAddTab)** — Closing by the cross button, by a middle mouse click (CloseOnMiddleClick=True) and adding through the "+" button (CanUserAddTab=True) are supported.

## Tag

- **Visual variants (Variant)** — Four base surface styles: Outline (default), Subtle (tinted with a border), Soft (tinted without a border) and Filled (contrasting fill).
- **Color semantics and palette (Color)** — Nine preset colors combined with the Subtle, Outline and Filled variants.
- **Sizes and shape (Size, IsPill)** — Three steps of the size scale (Sm, Md, Lg) and the IsPill capsule mode with automatic optical compensation of the side padding.
- **A dot indicator, icons and content slots** — A built-in status dot (ShowDot), a vector icon (LeadingIcon) and extra LeftContent / RightContent slots for counters or metadata.
- **Interactive chips and filters (Filter & Action Chips)** — Click the tags: the IsCheckable mode toggles IsSelected and shows a check mark, while IsClickable enables the hover and pressed visual states.
- **Dismissible tags (ShowCloseButton)** — The ShowCloseButton property adds a close button (also triggered by Delete/Backspace when focused). With AutoCollapseOnClose=True the tag hides itself automatically when the cross is clicked.

## Toggle

- **CheckBox — states and sizes** — Support for three states (Unchecked, Checked, Indeterminate), disabling and three sizes through CheckBoxAssist.Size (Sm, Md, Lg).
- **CheckBox — descriptions, text placement and errors** — Additional helper text (HelperText), label side inversion (ContentPlacement) and error display (IsInvalid + ErrorText).
- **Switch (Crystal.SwitchCheckBox)** — A toggle switch based on CheckBox. Supports Sm/Md/Lg sizes, an indeterminate state, helper text and custom colors.
- **Switch (Crystal.SwitchCheckBox.GH)** — A toggle switch based on SwitchCheckBox in the GitHub style. Supports Sm/Md/Lg sizes, an indeterminate state, helper text and custom colors.
- **RadioButton — sizes, descriptions and states** — Single selection from a group of options with RadioButtonAssist support (Size, HelperText, ContentPlacement, IsInvalid).
- **Card radio buttons (CrystalCardRadioButton)** — The CrystalCardRadioButton style turns a RadioButton into a full-fledged interactive card with an accent border when selected.

## Tokens

- **Typography** — Font families (#Inter for the interface and #Comfortaa for headings) and the font size scale from Metrics.xaml.
- **Radius scale** — Computed dynamically in CrystalTheme from BaseRadius (6 by default): Sm (0.6x), Md (0.8x), Lg (1.0x), Xl (1.4x), Xl2 (1.8x), Xl3 (2.2x), Xl4 (2.6x).
- **Spacing scale** — Crystal.Spacing.* tokens (4, 8, 12, 16, 24, 32 px).
- **Control heights (ControlHeight)** — Standard heights of interactive elements (24, 28, 32, 36 px).

## ToolTip

- **Compact hints and hotkeys (Compact & Shortcut)** — The contrasting Compact variant is used by default. The ToolTipAssist.Shortcut property adds a styled Kbd badge directly from the target control.
- **Extended tooltips (Variant = Rich)** — The Rich mode uses the light/surface Popover palette and suits detailed explanations with a header, an icon and a multi-line description.
- **Positioning (ToolTipPlacement)** — The preferred side where the tooltip appears relative to the control (Top, Bottom, Left, Right), flipping automatically at screen edges.
- **Alignment and distance (Alignment & SideOffset)** — Alignment of the tooltip to the start (Start), center (Center) or end (End) of the target control, plus the SideOffset inset setting.
- **Display parameters and states** — Width limit (MaxWidth), shadow suppression (ShowShadow), animation suppression (IsAnimationEnabled) and showing on a disabled control (ShowOnDisabled).

## Tree

- **Appearance variants (Variant and Bordered)** — Subtle marks the row with a neutral background and a left indicator; Accent fills the row with the accent color; the Crystal.TreeView.Bordered style puts the tree inside a card.
- **Size scale** — Three preset sizes for rows, icons and hierarchy indentation: Sm, Md and Lg.
- **Icons, counters (Counter) and an action slot (TrailingContent)** — Settings for colored icons, counter badges and context buttons that appear on node hover (TrailingContentDisplay=HoverOrSelected).
- **Checkboxes and cascading selection (IsCheckBoxCascading)** — With IsCheckBoxCascading and IsThreeState enabled, checking a parent node automatically checks all its children, and a partial selection puts the parent into the indeterminate state.
- **MVVM: SelectedItem and CheckCommand binding** — The TreeViewAssist.SelectedItem property supports TwoWay binding out of the box, including programmatic selection of a nested node from the ViewModel.

## Window

- **Modal windows (CrystalWindows / CrystalDialog / CrystalErrorDialog)** — Showing native modal windows with automatic attachment to the active CrystalWindow and enabling of the dimming mode (IsModalActive).
- **In-window DialogHost** — Displays dialogs over content without creating a separate Windows window. Both the static DialogHost.Show call and RoutedCommands are supported.
- **The pin toggle (CrystalWindow.ShowPinButton)** — A toggle button in the window header bound two-way to Window.Topmost; on by default, ShowPinButton=False hides it. The icon and the tooltip of the toggle follow its state (Window.PinToolTip / Window.UnpinToolTip).
- **The built-in window banner (CrystalWindow.ShowBanner)** — CrystalWindow contains PART_Banner right below the window header. The ShowBanner method uses SetCurrentValue without breaking MVVM bindings.
- **The notification queue (Snackbar) and the modal scope (EnterModal)** — Control of the built-in PART_Snackbar at the top of the window, and a check of how the CrystalWindow.EnterModal() modality counter works.
- **Navigation (SideNavigation / NavigationRail)** — SideNavigation and NavigationRail with selectable navigation items.
