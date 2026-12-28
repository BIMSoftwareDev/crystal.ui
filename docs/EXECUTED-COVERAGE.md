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

`NameReferencedCoverageInventoryTests` recomputes the scan from the built assembly on every leg
and fails when the snapshot-only set drifts from the list below, so new public types must
be named by a test or added here deliberately.

## Golden matrix pockets (accepted risks, round-21 F21-QA-05)

The golden matrix deliberately leaves these pockets unrendered rather than paying for a full cartesian product; each is an accepted, named risk instead of silent absence:

- HighContrast demo pages (all 30 views run Light+Dark at 96 dpi/1160 px; HC exists only in the scene set): an HC-only demo-page regression rides on the widened resolved-parity pins instead.
- Dark samples and template views (samples/template/chrome goldens are Light/96 only).
- Narrow width beyond the single Light Input view, and 144 dpi disabled/error scenes (the scene set covers HC and disabled/error at 96 dpi only).
- net48 renders scenes and chrome against the shared net8 baselines (CRYSTAL_GOLDENS is net8/net10 only): rasterisation differences ride the widened delta gates, and a baseline refresh must always harvest net8 actuals for the shared folders, never net48 ones.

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
BooleanAndConverter
BooleanAndToVisibilityConverter
BooleanConverter
BooleanOrConverter
BooleanOrToVisibilityConverter
Bottom
BrushRoundConverter
CheckBoxContentPlacement
CheckBoxSize
CoalesceValueConverter
ComboBoxDropdownMenuWidthConverter
ComboBoxSize
ComboBoxState
ContentToElementVerticalAlignmentConverter
CornerRadiusOffsetConverter
CountToVisibilityConverter
CrystalButtonSize
CrystalDisplayPaletteColor
CrystalProgressSize
CrystalProgressVariant
CrystalTabControl
CrystalTabControlAutomationPeer
CrystalTabSize
CrystalTabStripPanel
CrystalTabVariant
CrystalTreeSize
CrystalTreeVariant
CrystalWindowBannerOptions
CrystalWindowCommands
CrystalWindowCommandsItem
CursorConverter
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
Divider
DividerAutomationPeer
DividerHeaderPlacement
DividerLine
DividerLineStyle
DividerPanel
DrawerClosedEventArgs
DrawerClosingEventArgs
DrawerOffsetConverter
DrawerOpenedEventArgs
Easings
ElevationMarginConverter
ElevationRadiusConverter
EmptyEnumerableToBoolConverter
EmptyEnumerableVisibilityConverter
EqualityToVisibilityConverter
ExpanderHeaderCornerRadiusConverter
ExpanderHeaderToggleButton
ExpanderToggleKind
ExpanderTogglePlacement
FirstValidationErrorConverter
FocusVisual
Fonts
GroupBoxAssist
GroupBoxHeaderCornerRadiusConverter
HeightToUniformCornerRadiusConverter
HintProxyFabricConverter
HorizontalThicknessConverter
IModalHost
ISnackbarMessageQueue
InverseBooleanToVisibilityConverter
IsNotNullConverter
IsTransparentBrushConverter
LabelPlacement
ListSortDirectionIndicator
ListViewAssist
ListViewItemAssist
NavigationItemSelectedCallback
NavigationItemSelectedEventArgs
NavigationItemSelectedEventHandler
NotConverter
NotNullBooleanConverter
NotNullToVisibilityConverter
NotSelectableNavigationItem
NotZeroToVisibilityConverter
NullableToVisibilityConverter
ObjectCollectionToVisibilityConverter
ObjectNotNullOrEmptyToVisibilityConverter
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
PopupShadowOffsetConverter
PropertyChangeNotifier
RadioButtonContentPlacement
RadioButtonSize
RangeLengthConverter
ResizableTextBox
ResizeDirection
ResizeGripAssist
ResizeGripCorner
ResizeGripDirection
ResizeGripMode
ResizeGripSize
ResizeGripVariant
Right
ScrollBarAssist
ScrollBarPlacement
ScrollBarThumbThicknessConverter
ScrollViewerAssist
SecondLevelNavigationItem
Shadows
Sizes
SnackbarActionButtonPlacementMode
SnackbarActionButtonPlacementModeConverter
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
TextFieldHelperTextVisibilityConverter
TextFieldHintVisibilityConverter
TextFieldPrefixTextVisibilityConverter
TextVisibilityConverter
ThicknessCloneConverter
ThicknessEdges
ToolBarOverflowButtonVisibilityConverter
ToolTipAlignment
ToolTipMaxWidthResolverConverter
ToolTipObjectResolverConverter
ToolTipPlacement
ToolTipTimings
ToolTipVariant
TransitionAssist
TreeItemsCollapseDecorator
TreeTrailingContentDisplay
TreeViewIndentPresenter
TreeViewItemCheckedChangedEventArgs
ValidationAssist
VerticalAlignmentConverter
WillSelectNavigationItemCallbackAsync
WillSelectNavigationItemEventArgs
WillSelectNavigationItemEventHandler
## How to shrink this list

Name the type in an executed test: a converter theory, a peer test, or a realized-control
fact. Moving a name off this list is the deliberate act the guard exists to force.
