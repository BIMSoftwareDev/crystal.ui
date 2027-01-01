# Name-referenced coverage inventory

Which public types of `Crystal.UI` are named by at least one test source outside comments
and string literals, and which are guarded only by the public-API snapshot text
(round-14 F14-QA-03, honestly relabelled round-15 F15-QA-02). This is a name-reference
scan, not executed coverage: a type counts as referenced when its simple name appears as a
whole word in comment/string-stripped `tests/**/*.cs` text (the snapshot generator and
this inventory's own guard are excluded), or, when simple names collide across the
universe, when a qualified `Outer.Inner` (or fuller suffix) form appears instead. The
universe is every exported type including nested ones; today no simple name collides, and
the guard pins the universe, nested, collision and snapshot-only counts, so a new nested
or colliding type breaks the pin instead of silently joining the tail. Simple names still
collapse across namespaces and generic arity, and XAML-only usage (converters referenced
from theme dictionaries) does not show in `.cs` text, so the scan can both
over- and under-count real execution. The list is a triage inventory, not a coverage
claim. Build output (`bin/`/`obj/`) is excluded from the scan on both sides so the set
is identical locally and in CI.

`NameReferencedCoverageInventoryTests` recomputes the scan from the built assembly on the net10 leg
and fails when the snapshot-only set drifts from the list below, so new public types must
be named by a test or added here deliberately.

## Golden matrix pockets (accepted risks, round-21 F21-QA-05)

The golden matrix deliberately leaves these pockets unrendered rather than paying for a full cartesian product; each is an accepted, named risk instead of silent absence:

- HighContrast demo pages beyond the six README-screenshot pages (Home, Button, Card, Input, TreeView, Snackbar render HC since round-22 22-G; the other 24 views run Light+Dark at 96 dpi/1160 px only): an HC-only demo-page regression there rides on the widened resolved-parity pins instead.
- Dark chrome goldens (chrome goldens are Light/96 only; samples and template views render Dark since round-22 22-G).
- Narrow width beyond the Input view (narrow rendering covers Input Light+Dark at 480 px since round-22 22-G; the 144 dpi disabled/error scenes landed with the same slice).
- Single-leg goldens since 2.0.0: the root baseline folders hold the net10.0-windows actuals (25 scene + 85 non-scene), and a baseline refresh harvests actuals from the net10 leg only.


### Golden drift ledger (round-27 F27-QA-01)

Every harvested golden refresh records pocket drifts that were left uncopied, with disposition and expiry version below; a copied drift needs no ledger row.

- `shell/mainwindow-dark`: 424 differing pixels in the theme-toggle corner in run 53121854139, left uncopied at 666bf4c. Disposition: a background-pump settle trial in slice 27-A was reverted after runs 53142374310, 53142843400 and 53143427333 showed pumping destabilizes time-based and virtualized demo pockets (DataGrid flipped 43309 differing pixels between the last two runs); the identical 424-pixel shell drift persisted unchanged in run 53143427333. Expires at 2.4.0.
- `views/input` and `views-dark/input`: 40 differing pixels in run 53121854139, left uncopied. Disposition: superseded by the F27-UXW-02 text change and its harvest in slice 27-A. Expires at 2.4.0.

- Demo-view settle trial (reverted in slice 27-A): two background passes before rendering changed 13 views in run 53142374310, flipped Actionbar/ScrollViewer/Snackbar between runs 53142374310 and 53142843400 (2068/1711/6017 differing pixels), and flipped DataGrid between runs 53142843400 and 53143427333 (43309 differing pixels) - detached-root rendering plus time-based demo content makes pumped cycles wall-clock-variable, so demo views render at t=0 exactly as before the slice. Expires at 2.4.0.

### Snapshot-only triage (round-22 F22-ARCH-06)

The 146 snapshot-only types below split by kind (name-based triage, reviewed at each harvest; `NameReferencedCoverageInventoryTests` pins the list itself, this grouping is the review lens): 14 event-args shapes and 100 other shape-only types (enums, records, DTOs, options and the six pure dialog/window shapes marked snapshot-only by design below) where the snapshot is the right guard, against 32 behavioral candidates (assists, converters, hosts, controls, factories and services with logic) whose exercise rides on indirect golden/demo coverage rather than a name-referenced contract. Trend: 188 snapshot-only types before the 2.0.0 removals -> 146 now (58% of the 251 exported types; round-25 slice 25-B moved TreeViewIndentPresenter, CrystalTabStripPanel, DividerPanel and ElevationRadiusConverter out of the snapshot-only set with their new name-referenced facts, round-26 slice 26-E moved PopupShadowOffsetConverter out with its finite-guard fact, and round-27 slice 27-C moved ObjectNotNullOrEmptyToVisibilityConverter out with its whitespace-collapse fact, round-28 slice 28-A moved GroupBoxAssist and TextVisibilityConverter out with their whitespace facts); future surface growth is reviewed by kind here, not by count alone, and a new snapshot-only type is classified in the same change that pins it.

Behavioral candidates: `BooleanConverter` `CoalesceValueConverter` `ContentToElementVerticalAlignmentConverter`
`CornerRadiusOffsetConverter` `CrystalTabControl` `CrystalTabControlAutomationPeer`
`CrystalWindowCommands` `CrystalWindowCommandsItem`
`DataGridValueToVisibilityConverter`
`DialogHostOpenDialogCommandDataContextSource`
`DialogSession` `ElevationMarginConverter`
`ExpanderHeaderCornerRadiusConverter` `FirstValidationErrorConverter`
`GroupBoxHeaderCornerRadiusConverter` `IModalHost` `ISnackbarMessageQueue`
`InverseBooleanToVisibilityConverter` `ListViewAssist` `ListViewItemAssist`
`OverscrollBehavior` `PasswordBoxAssist`
`ResizeGripAssist`
`ScrollViewerAssist` `SnackbarMessageTypeConverter`
`TextBlockAssist` `ToolTipMaxWidthResolverConverter`
`ToolTipObjectResolverConverter` `TransitionAssist` `TreeItemsCollapseDecorator` `ValidationAssist`
`VerticalAlignmentConverter`.

Indirect-funnel pointers (round-23 F23-ARCH-05, gradual): the converters above are exercised through demo and sample bindings and theme-dictionary resources rendered by the golden scenes; the assists through the demo pages that set them (`GroupBoxView`, `ListViewView`, `ScrollViewerView`, `InputView` and siblings); the hosts, sessions and commands (`IModalHost`, `ISnackbarMessageQueue`, `DialogSession`, `CrystalWindowCommands`, `CrystalWindowCommandsItem`, `DialogHostOpenDialogCommandDataContextSource`) through the DialogHost, snackbar and template-pane areas rendered by the goldens; `CrystalTabControl` and its peer through the demo tab pages; and `TreeItemsCollapseDecorator`/`OverscrollBehavior` through the TreeView and ScrollViewer scenes. Per-type funnel pointers are recorded for a behavioral type in the same change that gives it logic (round-24 F24-ARCH-03); until then these group pointers are the audit surface. The six pure shapes (`DialogClosedEventHandler`, `DialogClosingEventHandler`, `DialogOpenedEventHandler`, `DialogLevelType`, `DialogHostControlOptions`, `CrystalWindowBannerOptions`) are snapshot-only by design (round-24 F24-ARCH-03): delegate, enum and options shapes with no logic of their own, carried by the snapshot plus compile-time use in demo and template sources; a per-type smoke fact remains the upgrade path for any of them that gains logic, in the same change that would move it into the behavioral list above.

## Snapshot-only types (pinned by NameReferencedCoverageInventoryTests)
AcceptButtonType
ActionbarAutomationPeer
Arc
BadgePlacementMode
BannerClosingEventArgs
BannerClosingEventHandler
BannerColor
BannerLayout
BannerSize
BannerVariant
BaseNavigationItem
BooleanConverter
Bottom
CheckBoxContentPlacement
CheckBoxSize
CoalesceValueConverter
ComboBoxSize
ComboBoxState
ContentToElementVerticalAlignmentConverter
CornerRadiusOffsetConverter
CrystalButtonSize
CrystalDisplayPaletteColor
CrystalProgressSize
CrystalProgressVariant
CrystalTabControl
CrystalTabControlAutomationPeer
CrystalTabSize
CrystalTabVariant
CrystalTreeSize
CrystalTreeVariant
CrystalWindowBannerOptions
CrystalWindowCommands
CrystalWindowCommandsItem
DataGridDensity
DataGridHeaderPanel
DataGridValueToVisibilityConverter
DialogClosedEventArgs
DialogClosedEventHandler
DialogClosingEventArgs
DialogClosingEventHandler
DialogHostControlOptions
DialogHostOpenDialogCommandDataContextSource
DialogLevelType
DialogOpenedEventArgs
DialogOpenedEventHandler
DialogSession
DisplayPaletteBrushExtension
DividerHeaderPlacement
DividerLine
DividerLineStyle
DrawerClosedEventArgs
DrawerClosingEventArgs
DrawerOpenedEventArgs
Easings
ElevationMarginConverter
ExpanderHeaderCornerRadiusConverter
ExpanderHeaderToggleButton
ExpanderToggleKind
ExpanderTogglePlacement
FirstValidationErrorConverter
FocusVisual
Fonts
GroupBoxAssist
GroupBoxHeaderCornerRadiusConverter
IModalHost
ISnackbarMessageQueue
InverseBooleanToVisibilityConverter
LabelPlacement
ListSortDirectionIndicator
ListViewAssist
ListViewItemAssist
MathOperation
NavigationItemSelectedCallback
NavigationItemSelectedEventArgs
NavigationItemSelectedEventHandler
NotSelectableNavigationItem
OverscrollBehavior
PackIconContainerColor
PackIconContainerShape
PackIconContainerSize
PackIconContainerSurface
PackIconContainerVariant
PackIconExtension
PackIconFlipOrientation
PackIconImageExtension
PackIconKindExtensions
Paddings
Palette
PaletteBrushExtension
PasswordBoxAssist
PopupBoxPlacementMode
PopupEx
PopupOffsetAxis
PropertyChangeNotifier
RadioButtonContentPlacement
RadioButtonSize
ResizableTextBox
ResizeDirection
ResizeGripAssist
ResizeGripCorner
ResizeGripDirection
ResizeGripMode
ResizeGripSize
ResizeGripVariant
Right
ScrollBarPlacement
ScrollViewerAssist
SecondLevelNavigationItem
Shadows
Sizes
SnackbarActionButtonPlacementMode
SnackbarAppearance
SnackbarHelper
SnackbarMessageEventArgs
SnackbarMessageEventHandler
SnackbarMessageTypeConverter
SnackbarOptions
SnackbarPlacement
SnackbarSlideDirection
Snackbars
Spacing
Strokes
TabCloseButtonDisplay
TabItemClosedEventArgs
TabItemClosingEventArgs
TabItemExAutomationPeer
TagClosingEventArgs
TagClosingEventHandler
TagSize
TextBlockAssist
TextBoxSize
TextBoxState
TextVisibilityConverter
ToolTipAlignment
ToolTipMaxWidthResolverConverter
ToolTipObjectResolverConverter
ToolTipPlacement
ToolTipTimings
ToolTipVariant
TransitionAssist
TreeItemsCollapseDecorator
TreeTrailingContentDisplay
TreeViewItemCheckedChangedEventArgs
ValidationAssist
VerticalAlignmentConverter
WillSelectNavigationItemCallbackAsync
WillSelectNavigationItemEventArgs
WillSelectNavigationItemEventHandler
## How to shrink this list

Name the type in an executed test: a converter theory, a peer test, or a realized-control
fact. Moving a name off this list is the deliberate act the guard exists to force.
