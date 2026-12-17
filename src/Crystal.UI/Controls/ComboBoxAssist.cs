using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml;
using Expression = System.Linq.Expressions.Expression;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public enum ComboBoxState
    {
        None,
        Error,
        Warning,
        Success
    }

    public enum ComboBoxSize
    {
        Xs,
        Sm,
        Md,
        Lg
    }

    public enum LabelPlacement
    {
        Top,
        Left
    }

    public static class ComboBoxAssist
    {
        internal const string EditableTextBoxPartName = "PART_EditableTextBox";
        internal const string SearchTextBoxPartName = "PART_SearchTextBox";
        internal const string SearchHeaderPartName = "PART_SearchHeader";
        internal const string PopupPartName = "PART_Popup";
        internal const string PopupScrollViewerPartName = "PART_PopupScrollViewer";
        internal const string FieldRootPartName = "PART_FieldRoot";

        public static readonly RoutedUICommand ClearCommand =
            new("Clear", nameof(ClearCommand), typeof(ComboBoxAssist));

        public static readonly RoutedUICommand ClearSearchCommand =
            new("ClearSearch", nameof(ClearSearchCommand), typeof(ComboBoxAssist));

        private static readonly ConcurrentDictionary<(Type OwnerType, string PropertyPath), Func<object, object?>?> PropertyAccessorCache = new();

        private sealed class SearchSessionState
        {
            public object? SavedSelectedItem;
            public bool HasSavedSelection;
            public bool UserCommittedSelection;
            public bool IsUpdatingFilter;
            public bool IsSyncingSearchText;
            public bool AllowItemKeyboardFocus;
            public bool UserEditingEditableText;
            public Popup? SubscribedPopup;
            public EventHandler? PopupOpenedHandler;
        }

        private static readonly DependencyProperty SearchSessionStateProperty =
            DependencyProperty.RegisterAttached(
                "SearchSessionState",
                typeof(SearchSessionState),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        static ComboBoxAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(ComboBox),
                new CommandBinding(ClearCommand, OnClearCommandExecuted, OnClearCommandCanExecute));

            CommandManager.RegisterClassCommandBinding(
                typeof(ComboBox),
                new CommandBinding(ClearSearchCommand, OnClearSearchCommandExecuted, OnClearSearchCommandCanExecute));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnComboBoxLoaded));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                FrameworkElement.UnloadedEvent,
                new RoutedEventHandler(OnComboBoxUnloaded));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                Selector.SelectionChangedEvent,
                new SelectionChangedEventHandler(OnComboBoxSelectionChanged));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                TextBoxBase.TextChangedEvent,
                new TextChangedEventHandler(OnComboBoxInnerTextChanged));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewTextInputEvent,
                new TextCompositionEventHandler(OnComboBoxPreviewTextInput));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                DataObject.PastingEvent,
                new DataObjectPastingEventHandler(OnComboBoxPasting));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewKeyDownEvent,
                new KeyEventHandler(OnComboBoxPreviewKeyDown));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.KeyDownEvent,
                new KeyEventHandler(OnComboBoxKeyDown));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                Keyboard.PreviewGotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnComboBoxPreviewGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnComboBoxGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewMouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnComboBoxPreviewMouseLeftButtonDown));
        }

        #region Size & Geometry

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ComboBoxSize),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxSize.Md));

        public static void SetSize(DependencyObject element, ComboBoxSize value) => element.SetValue(SizeProperty, value);
        public static ComboBoxSize GetSize(DependencyObject element) => (ComboBoxSize)element.GetValue(SizeProperty);

        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(32.0));

        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);
        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);
        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        #endregion Size & Geometry

        #region Interactive Brushes & Focus Ring

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);
        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);
        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);
        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);
        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        public static readonly DependencyProperty ShowFocusRingProperty =
            DependencyProperty.RegisterAttached(
                "ShowFocusRing",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowFocusRing(DependencyObject element, bool value) => element.SetValue(ShowFocusRingProperty, value);
        public static bool GetShowFocusRing(DependencyObject element) => (bool)element.GetValue(ShowFocusRingProperty);

        #endregion Interactive Brushes & Focus Ring

        #region Header (Label, Placement, IsRequired, HeaderTrailingContent)

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLabel(DependencyObject element, object? value) => element.SetValue(LabelProperty, value);
        public static object? GetLabel(DependencyObject element) => element.GetValue(LabelProperty);

        public static readonly DependencyProperty LabelPlacementProperty =
            DependencyProperty.RegisterAttached(
                "LabelPlacement",
                typeof(LabelPlacement),
                typeof(ComboBoxAssist),
                new PropertyMetadata(LabelPlacement.Top));

        public static void SetLabelPlacement(DependencyObject element, LabelPlacement value) => element.SetValue(LabelPlacementProperty, value);
        public static LabelPlacement GetLabelPlacement(DependencyObject element) => (LabelPlacement)element.GetValue(LabelPlacementProperty);

        public static readonly DependencyProperty IsRequiredProperty =
            DependencyProperty.RegisterAttached(
                "IsRequired",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetIsRequired(DependencyObject element, bool value) => element.SetValue(IsRequiredProperty, value);
        public static bool GetIsRequired(DependencyObject element) => (bool)element.GetValue(IsRequiredProperty);

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHeaderTrailingContent(DependencyObject element, object? value) => element.SetValue(HeaderTrailingContentProperty, value);
        public static object? GetHeaderTrailingContent(DependencyObject element) => element.GetValue(HeaderTrailingContentProperty);

        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 0, 0, 6)));

        public static void SetLabelMargin(DependencyObject element, Thickness value) => element.SetValue(LabelMarginProperty, value);
        public static Thickness GetLabelMargin(DependencyObject element) => (Thickness)element.GetValue(LabelMarginProperty);

        public static readonly DependencyProperty LabelFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "LabelFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
                new PropertyMetadata(FontWeights.Medium));

        public static void SetLabelFontWeight(DependencyObject element, FontWeight value) => element.SetValue(LabelFontWeightProperty, value);
        public static FontWeight GetLabelFontWeight(DependencyObject element) => (FontWeight)element.GetValue(LabelFontWeightProperty);

        public static readonly DependencyProperty LabelForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LabelForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLabelForeground(DependencyObject element, Brush? value) => element.SetValue(LabelForegroundProperty, value);
        public static Brush? GetLabelForeground(DependencyObject element) => (Brush?)element.GetValue(LabelForegroundProperty);

        #endregion Header

        #region Hint (Placeholder)

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.RegisterAttached(
                "Hint",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHint(DependencyObject element, object? value) => element.SetValue(HintProperty, value);
        public static object? GetHint(DependencyObject element) => element.GetValue(HintProperty);

        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HintTemplate",
                typeof(DataTemplate),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintTemplate(DependencyObject element, DataTemplate? value) => element.SetValue(HintTemplateProperty, value);
        public static DataTemplate? GetHintTemplate(DependencyObject element) => (DataTemplate?)element.GetValue(HintTemplateProperty);

        public static readonly DependencyProperty HintForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HintForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintForeground(DependencyObject element, Brush? value) => element.SetValue(HintForegroundProperty, value);
        public static Brush? GetHintForeground(DependencyObject element) => (Brush?)element.GetValue(HintForegroundProperty);

        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.RegisterAttached(
                "HintOpacity",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(1.0));

        public static void SetHintOpacity(DependencyObject element, double value) => element.SetValue(HintOpacityProperty, value);
        public static double GetHintOpacity(DependencyObject element) => (double)element.GetValue(HintOpacityProperty);

        public static readonly DependencyProperty HideHintOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "HideHintOnFocus",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHideHintOnFocus(DependencyObject element, bool value) => element.SetValue(HideHintOnFocusProperty, value);
        public static bool GetHideHintOnFocus(DependencyObject element) => (bool)element.GetValue(HideHintOnFocusProperty);

        #endregion Hint (Placeholder)

        #region Icons & Addons (+ Backward-Compatible Aliases)

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value);
        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);
        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                SetHasLeadingIcon(d, true);
        }

        public static readonly DependencyProperty LeadingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);
        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        public static readonly DependencyProperty ChevronIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "ChevronIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(14.0));

        public static void SetChevronIconSize(DependencyObject element, double value) => element.SetValue(ChevronIconSizeProperty, value);
        public static double GetChevronIconSize(DependencyObject element) => (double)element.GetValue(ChevronIconSizeProperty);

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);
        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLeadingContent(DependencyObject element, object? value) => element.SetValue(LeadingContentProperty, value);
        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.RegisterAttached(
                "HasIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, static (d, e) => SetHasLeadingIcon(d, (bool)e.NewValue)));

        public static void SetHasIcon(DependencyObject element, bool value) => element.SetValue(HasIconProperty, value);
        public static bool GetHasIcon(DependencyObject element) => GetHasLeadingIcon(element);

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
                new PropertyMetadata(default(PackIconKind), static (d, e) => SetLeadingIcon(d, (PackIconKind)e.NewValue)));

        public static void SetIcon(DependencyObject element, PackIconKind value) => element.SetValue(IconProperty, value);
        public static PackIconKind GetIcon(DependencyObject element) => GetLeadingIcon(element);

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0, static (d, e) => SetLeadingIconSize(d, (double)e.NewValue)));

        public static void SetIconSize(DependencyObject element, double value) => element.SetValue(IconSizeProperty, value);
        public static double GetIconSize(DependencyObject element) => GetLeadingIconSize(element);

        #endregion Icons & Addons

        #region Footer (HelperText & Validation)

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHelperText(DependencyObject element, object? value) => element.SetValue(HelperTextProperty, value);
        public static object? GetHelperText(DependencyObject element) => element.GetValue(HelperTextProperty);

        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 4, 0, 0)));

        public static void SetHelperTextMargin(DependencyObject element, Thickness value) => element.SetValue(HelperTextMarginProperty, value);
        public static Thickness GetHelperTextMargin(DependencyObject element) => (Thickness)element.GetValue(HelperTextMarginProperty);

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value) => element.SetValue(HelperTextFontWeightProperty, value);
        public static FontWeight GetHelperTextFontWeight(DependencyObject element) => (FontWeight)element.GetValue(HelperTextFontWeightProperty);

        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowValidationError(DependencyObject element, bool value) => element.SetValue(ShowValidationErrorProperty, value);
        public static bool GetShowValidationError(DependencyObject element) => (bool)element.GetValue(ShowValidationErrorProperty);

        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowValidationIcon(DependencyObject element, bool value) => element.SetValue(ShowValidationIconProperty, value);
        public static bool GetShowValidationIcon(DependencyObject element) => (bool)element.GetValue(ShowValidationIconProperty);

        #endregion Footer

        #region Behavior, Clear Button & States

        public static readonly DependencyProperty StateProperty =
            DependencyProperty.RegisterAttached(
                "State",
                typeof(ComboBoxState),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxState.None));

        public static void SetState(DependencyObject element, ComboBoxState value) => element.SetValue(StateProperty, value);
        public static ComboBoxState GetState(DependencyObject element) => (ComboBoxState)element.GetValue(StateProperty);

        public static readonly DependencyProperty HasClearButtonProperty =
            DependencyProperty.RegisterAttached(
                "HasClearButton",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasClearButton(DependencyObject element, bool value) => element.SetValue(HasClearButtonProperty, value);
        public static bool GetHasClearButton(DependencyObject element) => (bool)element.GetValue(HasClearButtonProperty);

        public static readonly DependencyProperty SelectAllOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "SelectAllOnFocus",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetSelectAllOnFocus(DependencyObject element, bool value) => element.SetValue(SelectAllOnFocusProperty, value);
        public static bool GetSelectAllOnFocus(DependencyObject element) => (bool)element.GetValue(SelectAllOnFocusProperty);

        public static readonly DependencyProperty ShowCheckMarkProperty =
            DependencyProperty.RegisterAttached(
                "ShowCheckMark",
                typeof(bool),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

        public static void SetShowCheckMark(DependencyObject element, bool value) => element.SetValue(ShowCheckMarkProperty, value);
        public static bool GetShowCheckMark(DependencyObject element) => (bool)element.GetValue(ShowCheckMarkProperty);

        private static readonly DependencyPropertyKey HasValuePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasValue",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasValueProperty = HasValuePropertyKey.DependencyProperty;

        public static bool GetHasValue(DependencyObject element) => (bool)element.GetValue(HasValueProperty);
        private static void SetHasValue(DependencyObject element, bool value) => element.SetValue(HasValuePropertyKey, value);

        #endregion Behavior, Clear Button & States

        #region Dropdown Popup, Search (shadcn Combobox), Empty & Loader States

        public static readonly DependencyProperty IsSearchEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsSearchEnabled",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnIsSearchEnabledChanged));

        public static void SetIsSearchEnabled(DependencyObject element, bool value) => element.SetValue(IsSearchEnabledProperty, value);
        public static bool GetIsSearchEnabled(DependencyObject element) => (bool)element.GetValue(IsSearchEnabledProperty);

        public static readonly DependencyProperty AutoFilterProperty =
            DependencyProperty.RegisterAttached(
                "AutoFilter",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true, OnSearchConfigurationChanged));

        public static void SetAutoFilter(DependencyObject element, bool value) => element.SetValue(AutoFilterProperty, value);
        public static bool GetAutoFilter(DependencyObject element) => (bool)element.GetValue(AutoFilterProperty);

        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.RegisterAttached(
                "SearchText",
                typeof(string),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnSearchTextChanged));

        public static void SetSearchText(DependencyObject element, string? value) => element.SetValue(SearchTextProperty, value ?? string.Empty);
        public static string GetSearchText(DependencyObject element) => (string?)element.GetValue(SearchTextProperty) ?? string.Empty;

        public static readonly DependencyProperty SearchHintProperty =
            DependencyProperty.RegisterAttached(
                "SearchHint",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(CrystalStrings.ComboBoxSearchHint));

        public static void SetSearchHint(DependencyObject element, object? value) => element.SetValue(SearchHintProperty, value);
        public static object? GetSearchHint(DependencyObject element) => element.GetValue(SearchHintProperty);

        public static readonly DependencyProperty ClearSearchOnCloseProperty =
            DependencyProperty.RegisterAttached(
                "ClearSearchOnClose",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetClearSearchOnClose(DependencyObject element, bool value) => element.SetValue(ClearSearchOnCloseProperty, value);
        public static bool GetClearSearchOnClose(DependencyObject element) => (bool)element.GetValue(ClearSearchOnCloseProperty);

        public static readonly DependencyProperty CustomFilterProperty =
            DependencyProperty.RegisterAttached(
                "CustomFilter",
                typeof(Func<object, string, bool>),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null, OnSearchConfigurationChanged));

        public static void SetCustomFilter(DependencyObject element, Func<object, string, bool>? value) => element.SetValue(CustomFilterProperty, value);
        public static Func<object, string, bool>? GetCustomFilter(DependencyObject element) => (Func<object, string, bool>?)element.GetValue(CustomFilterProperty);

        public static readonly DependencyProperty NotFoundTextProperty =
            DependencyProperty.RegisterAttached(
                "NotFoundText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(CrystalStrings.ComboBoxNotFoundText));

        public static void SetNotFoundText(DependencyObject element, string? value) => element.SetValue(NotFoundTextProperty, value);
        public static string? GetNotFoundText(DependencyObject element) => (string?)element.GetValue(NotFoundTextProperty);

        public static readonly DependencyProperty ShowNotFoundTextProperty =
            DependencyProperty.RegisterAttached(
                "ShowNotFoundText",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowNotFoundText(DependencyObject element, bool value) => element.SetValue(ShowNotFoundTextProperty, value);
        public static bool GetShowNotFoundText(DependencyObject element) => (bool)element.GetValue(ShowNotFoundTextProperty);

        public static readonly DependencyProperty ShowNotFoundWhenEmptyProperty =
            DependencyProperty.RegisterAttached(
                "ShowNotFoundWhenEmpty",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowNotFoundWhenEmpty(DependencyObject element, bool value) => element.SetValue(ShowNotFoundWhenEmptyProperty, value);
        public static bool GetShowNotFoundWhenEmpty(DependencyObject element) => (bool)element.GetValue(ShowNotFoundWhenEmptyProperty);

        public static readonly DependencyProperty ShowLoaderProperty =
            DependencyProperty.RegisterAttached(
                "ShowLoader",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowLoader(DependencyObject element, bool value) => element.SetValue(ShowLoaderProperty, value);
        public static bool GetShowLoader(DependencyObject element) => (bool)element.GetValue(ShowLoaderProperty);

        public static readonly DependencyProperty LoadingTextProperty =
            DependencyProperty.RegisterAttached(
                "LoadingText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLoadingText(DependencyObject element, string? value) => element.SetValue(LoadingTextProperty, value);
        public static string? GetLoadingText(DependencyObject element) => (string?)element.GetValue(LoadingTextProperty);

        public static readonly DependencyProperty PopupFooterContentProperty =
            DependencyProperty.RegisterAttached(
                "PopupFooterContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetPopupFooterContent(DependencyObject element, object? value) => element.SetValue(PopupFooterContentProperty, value);
        public static object? GetPopupFooterContent(DependencyObject element) => element.GetValue(PopupFooterContentProperty);

        public static readonly DependencyProperty MaxDropDownWidthProperty =
            DependencyProperty.RegisterAttached(
                "MaxDropDownWidth",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(double.PositiveInfinity));

        public static void SetMaxDropDownWidth(DependencyObject element, double value) => element.SetValue(MaxDropDownWidthProperty, value);
        public static double GetMaxDropDownWidth(DependencyObject element) => (double)element.GetValue(MaxDropDownWidthProperty);

        public static readonly DependencyProperty DropDownVerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "DropDownVerticalOffset",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(4.0));

        public static void SetDropDownVerticalOffset(DependencyObject element, double value) => element.SetValue(DropDownVerticalOffsetProperty, value);
        public static double GetDropDownVerticalOffset(DependencyObject element) => (double)element.GetValue(DropDownVerticalOffsetProperty);

        public static readonly DependencyProperty UseSmartPopupPlacementProperty =
            DependencyProperty.RegisterAttached(
                "UseSmartPopupPlacement",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnUseSmartPopupPlacementChanged));

        public static void SetUseSmartPopupPlacement(DependencyObject element, bool value) => element.SetValue(UseSmartPopupPlacementProperty, value);
        public static bool GetUseSmartPopupPlacement(DependencyObject element) => (bool)element.GetValue(UseSmartPopupPlacementProperty);

        #endregion Dropdown Popup, Search, Empty & Loader States

        #region Popup Placement Calculation

        private static void OnUseSmartPopupPlacementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Popup popup)
                return;

            if ((bool)e.NewValue)
            {
                popup.Placement = PlacementMode.Custom;
                popup.CustomPopupPlacementCallback = (popupSize, targetSize, _) => CalculatePopupPlacement(popup, popupSize, targetSize);
            }
            else
            {
                popup.CustomPopupPlacementCallback = null;
                popup.Placement = PlacementMode.Bottom;
            }
        }

        private static CustomPopupPlacement[] CalculatePopupPlacement(Popup popup, Size popupSize, Size targetSize)
        {
            Visual? referenceVisual = popup.PlacementTarget ?? popup.Child;
            var scaleX = 1.0;
            var scaleY = 1.0;

            if (referenceVisual is not null)
            {
                var dpi = VisualTreeHelper.GetDpi(referenceVisual);
                scaleX = dpi.DpiScaleX;
                scaleY = dpi.DpiScaleY;
            }

            var childMargin = (popup.Child as FrameworkElement)?.Margin ?? default;
            var marginLeft = childMargin.Left * scaleX;
            var marginRight = childMargin.Right * scaleX;
            var marginTop = childMargin.Top * scaleY;
            var marginBottom = childMargin.Bottom * scaleY;

            var gapDip = popup.TemplatedParent is DependencyObject templatedParent
                ? GetDropDownVerticalOffset(templatedParent)
                : 4.0;
            var gapY = gapDip * scaleY;

            var cardWidth = Math.Max(0.0, popupSize.Width - marginLeft - marginRight);
            var cardHeight = Math.Max(0.0, popupSize.Height - marginTop - marginBottom);

            var isRtl = (popup.PlacementTarget as FrameworkElement)?.FlowDirection == FlowDirection.RightToLeft;
            var x = isRtl ? -cardWidth - marginRight : -marginLeft;

            var bottomPlacement = new CustomPopupPlacement(
                new Point(x, targetSize.Height + gapY - marginTop),
                PopupPrimaryAxis.Horizontal);

            var topPlacement = new CustomPopupPlacement(
                new Point(x, -cardHeight - gapY - marginTop),
                PopupPrimaryAxis.Horizontal);

            return [bottomPlacement, topPlacement];
        }

        #endregion Popup Placement Calculation

        #region Search & Filtering Logic

        private static void OnIsSearchEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ComboBox comboBox)
                return;

            var enabled = (bool)e.NewValue;
            AttachDropDownHandlers(comboBox, enabled);

            if (!enabled)
            {
                DetachPopupOpenedHandler(comboBox);
                ClearItemsFilter(comboBox);
                comboBox.ClearValue(SearchSessionStateProperty);
            }
        }

        private static void AttachDropDownHandlers(ComboBox comboBox, bool subscribe)
        {
            comboBox.DropDownOpened -= OnSearchableDropDownOpened;
            comboBox.DropDownClosed -= OnSearchableDropDownClosed;

            if (subscribe)
            {
                comboBox.DropDownOpened += OnSearchableDropDownOpened;
                comboBox.DropDownClosed += OnSearchableDropDownClosed;
            }
            else
            {
                DetachPopupOpenedHandler(comboBox);
            }
        }

        private static void EnsurePopupOpenedSubscription(ComboBox comboBox, SearchSessionState state)
        {
            if (FindTemplatePart<Popup>(comboBox, PopupPartName) is not { } popup)
                return;

            if (ReferenceEquals(state.SubscribedPopup, popup))
                return;

            DetachPopupOpenedHandler(comboBox);

            EventHandler handler = (_, _) => ScheduleFocusSearchTextBox(comboBox);
            popup.Opened += handler;
            state.SubscribedPopup = popup;
            state.PopupOpenedHandler = handler;
        }

        private static void DetachPopupOpenedHandler(ComboBox comboBox)
        {
            if (comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState { SubscribedPopup: { } popup, PopupOpenedHandler: { } handler } state)
            {
                popup.Opened -= handler;
                state.SubscribedPopup = null;
                state.PopupOpenedHandler = null;
            }
        }

        private static void OnSearchConfigurationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox { IsLoaded: true } comboBox && GetIsSearchEnabled(comboBox))
                ApplySearchFilter(comboBox);
        }

        private static void OnSearchTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ComboBox comboBox)
                return;

            var state = GetOrCreateSearchState(comboBox);

            // Если свойство изменилось программно / из ViewModel / кнопкой очистки — синхронизируем в PART_SearchTextBox.
            // Если изменение пришло из самого PART_SearchTextBox (IsSyncingSearchText == true) — НЕ трогаем TextBox и его каретку!
            if (!state.IsSyncingSearchText &&
                !comboBox.IsEditable &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox)
            {
                var targetText = (e.NewValue as string) ?? string.Empty;
                if (!string.Equals(searchBox.Text, targetText, StringComparison.Ordinal))
                {
                    state.IsSyncingSearchText = true;
                    try
                    {
                        searchBox.Text = targetText;
                        searchBox.CaretIndex = targetText.Length;
                    }
                    finally
                    {
                        state.IsSyncingSearchText = false;
                    }
                }
            }

            CommandManager.InvalidateRequerySuggested();

            if (GetIsSearchEnabled(comboBox) && !state.IsUpdatingFilter)
                ApplySearchFilter(comboBox);
        }

        private static void SyncSearchBoxFromProperty(ComboBox comboBox, SearchSessionState state)
        {
            if (comboBox.IsEditable || FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is not { } searchBox)
                return;

            var currentQuery = GetSearchText(comboBox);
            if (!string.Equals(searchBox.Text, currentQuery, StringComparison.Ordinal))
            {
                state.IsSyncingSearchText = true;
                try
                {
                    searchBox.Text = currentQuery;
                }
                finally
                {
                    state.IsSyncingSearchText = false;
                }
            }
        }

        private static void OnSearchableDropDownOpened(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox || !GetIsSearchEnabled(comboBox))
                return;

            var state = GetOrCreateSearchState(comboBox);
            state.SavedSelectedItem = comboBox.SelectedItem;
            state.HasSavedSelection = comboBox.SelectedItem is not null;
            state.UserCommittedSelection = false;
            state.AllowItemKeyboardFocus = false;

            if (!comboBox.IsEditable)
            {
                EnsurePopupOpenedSubscription(comboBox, state);
                SyncSearchBoxFromProperty(comboBox, state);

                if (GetAutoFilter(comboBox) && !string.IsNullOrEmpty(GetSearchText(comboBox)))
                    ApplySearchFilter(comboBox);

                ScheduleFocusSearchTextBox(comboBox);
            }
        }

        private static void ScheduleFocusSearchTextBox(ComboBox comboBox)
        {
            comboBox.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() => FocusSearchTextBox(comboBox)));
        }

        private static void FocusSearchTextBox(ComboBox comboBox)
        {
            if (!comboBox.IsDropDownOpen || !GetIsSearchEnabled(comboBox) || comboBox.IsEditable)
                return;

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is not { IsVisible: true } searchBox)
                return;

            // Если фокус уже в PART_SearchTextBox — ни в коем случае не перезаписываем CaretIndex!
            if (searchBox.IsKeyboardFocusWithin)
                return;

            searchBox.Focus();
            Keyboard.Focus(searchBox);
            searchBox.CaretIndex = searchBox.Text.Length;
        }

        private static void OnSearchableDropDownClosed(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox || !GetIsSearchEnabled(comboBox))
                return;

            var state = (SearchSessionState?)comboBox.GetValue(SearchSessionStateProperty);
            if (state is not null)
            {
                state.AllowItemKeyboardFocus = false;
                state.UserEditingEditableText = false;
            }

            if (GetClearSearchOnClose(comboBox))
            {
                if (state is not null)
                    state.IsUpdatingFilter = true;

                try
                {
                    if (!string.IsNullOrEmpty(GetSearchText(comboBox)))
                    {
                        comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
                        comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                    }
                    else if (!comboBox.IsEditable &&
                             FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { Text.Length: > 0 } searchBox)
                    {
                        if (state is not null)
                            state.IsSyncingSearchText = true;
                        try
                        {
                            searchBox.Text = string.Empty;
                        }
                        finally
                        {
                            if (state is not null)
                                state.IsSyncingSearchText = false;
                        }
                    }

                    ClearItemsFilter(comboBox);
                }
                finally
                {
                    if (state is not null)
                        state.IsUpdatingFilter = false;
                }
            }

            if (!comboBox.IsEditable &&
                state is { UserCommittedSelection: false, HasSavedSelection: true } &&
                comboBox.SelectedItem is null)
            {
                comboBox.SetCurrentValue(Selector.SelectedItemProperty, state.SavedSelectedItem);
            }

            UpdateHasValue(comboBox);
        }

        private static void ApplySearchFilter(ComboBox comboBox)
        {
            if (!GetAutoFilter(comboBox))
                return;

            ICollectionView view = comboBox.Items;
            if (!view.CanFilter)
                return;

            var state = GetOrCreateSearchState(comboBox);
            var query = GetSearchText(comboBox).Trim();

            var editableBox = comboBox.IsEditable
                ? FindTemplatePart<TextBox>(comboBox, EditableTextBoxPartName)
                : null;
            var savedEditableText = editableBox?.Text;
            var savedSelectionStart = editableBox?.SelectionStart ?? 0;
            var savedSelectionLength = editableBox?.SelectionLength ?? 0;

            state.IsUpdatingFilter = true;
            try
            {
                if (query.Length == 0)
                {
                    if (view.Filter is not null)
                        view.Filter = null;

                    if (!comboBox.IsEditable &&
                        !state.UserCommittedSelection &&
                        state.HasSavedSelection &&
                        comboBox.SelectedItem is null)
                    {
                        comboBox.SetCurrentValue(Selector.SelectedItemProperty, state.SavedSelectedItem);
                    }
                }
                else
                {
                    var customFilter = GetCustomFilter(comboBox);
                    var propertyPath = TextSearch.GetTextPath(comboBox);
                    if (string.IsNullOrEmpty(propertyPath))
                        propertyPath = comboBox.DisplayMemberPath;

                    view.Filter = item => MatchesSearchQuery(item, query, propertyPath, customFilter);
                }

                if (editableBox is not null && savedEditableText is not null && editableBox.Text != savedEditableText)
                {
                    comboBox.SetCurrentValue(ComboBox.TextProperty, savedEditableText);
                    editableBox.Text = savedEditableText;
                    var start = Math.Min(savedSelectionStart, savedEditableText.Length);
                    var length = Math.Min(savedSelectionLength, savedEditableText.Length - start);
                    editableBox.Select(start, length);
                }

                if (FindTemplatePart<ScrollViewer>(comboBox, PopupScrollViewerPartName) is { } scrollViewer)
                    scrollViewer.ScrollToTop();
            }
            finally
            {
                state.IsUpdatingFilter = false;
            }

            // Возвращаем фокус только если он реально потерялся из PART_SearchTextBox
            if (comboBox.IsDropDownOpen &&
                !comboBox.IsEditable &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { IsVisible: true, IsKeyboardFocusWithin: false } lostFocusBox)
            {
                lostFocusBox.Focus();
                Keyboard.Focus(lostFocusBox);
            }
        }

        private static void ClearItemsFilter(ComboBox comboBox)
        {
            ICollectionView view = comboBox.Items;
            if (view.CanFilter && view.Filter is not null)
                view.Filter = null;
        }

        private static bool MatchesSearchQuery(
            object? item,
            string query,
            string? propertyPath,
            Func<object, string, bool>? customFilter)
        {
            if (item is null)
                return false;

            if (customFilter is not null)
                return customFilter(item, query);

            var candidate = ExtractItemText(item, propertyPath);
            return !string.IsNullOrEmpty(candidate) &&
                   candidate!.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static string? ExtractItemText(object item, string? propertyPath)
        {
            if (item is string str)
                return str;

            if (item is ComboBoxItem comboBoxItem)
            {
                var attachedText = TextSearch.GetText(comboBoxItem);
                if (!string.IsNullOrEmpty(attachedText))
                    return attachedText;

                if (comboBoxItem.Content is string contentStr)
                    return contentStr;

                if (comboBoxItem.Content is DependencyObject contentDo && ExtractFirstTextBlockText(contentDo) is { Length: > 0 } tbText)
                    return tbText;

                return comboBoxItem.Content?.ToString();
            }

            if (item is XmlNode xmlNode)
            {
                if (!string.IsNullOrEmpty(propertyPath))
                {
                    var attrName = propertyPath!.TrimStart('@');
                    if (xmlNode.Attributes?[attrName] is { } attr)
                        return attr.Value;
                }

                return xmlNode.InnerText;
            }

            if (item is DependencyObject dependencyObject)
            {
                var attachedText = TextSearch.GetText(dependencyObject);
                if (!string.IsNullOrEmpty(attachedText))
                    return attachedText;
            }

            if (!string.IsNullOrEmpty(propertyPath))
            {
                var accessor = PropertyAccessorCache.GetOrAdd(
                    (item.GetType(), propertyPath!),
                    static key => BuildFastPropertyGetter(key.OwnerType, key.PropertyPath));

                if (accessor is not null)
                    return accessor(item)?.ToString();
            }

            return item.ToString();
        }

        private static string? ExtractFirstTextBlockText(DependencyObject root)
        {
            if (root is TextBlock tb)
                return tb.Text;

            foreach (var child in LogicalTreeHelper.GetChildren(root))
            {
                if (child is DependencyObject childDo && ExtractFirstTextBlockText(childDo) is { Length: > 0 } found)
                    return found;
            }

            return null;
        }

        private static Func<object, object?>? BuildFastPropertyGetter(Type ownerType, string propertyPath)
        {
            try
            {
                var param = Expression.Parameter(typeof(object), "target");
                Expression current = Expression.Convert(param, ownerType);

                foreach (var segment in propertyPath.Split('.'))
                {
                    if (string.IsNullOrEmpty(segment))
                        return null;

                    PropertyInfo? prop = current.Type.GetProperty(
                        segment,
                        BindingFlags.Instance | BindingFlags.Public);

                    if (prop is null || !prop.CanRead)
                        return null;

                    current = Expression.Property(current, prop);
                }

                Expression boxed = current.Type.IsValueType
                    ? Expression.Convert(current, typeof(object))
                    : current;

                return Expression.Lambda<Func<object, object?>>(boxed, param).Compile();
            }
            catch
            {
                return null;
            }
        }

        private static SearchSessionState GetOrCreateSearchState(ComboBox comboBox)
        {
            if (comboBox.GetValue(SearchSessionStateProperty) is not SearchSessionState state)
            {
                state = new SearchSessionState();
                comboBox.SetValue(SearchSessionStateProperty, state);
            }

            return state;
        }

        #endregion Search & Filtering Logic

        #region Class Event & Command Handlers

        private static void OnComboBoxLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            UpdateHasValue(comboBox);

            if (GetIsSearchEnabled(comboBox))
                AttachDropDownHandlers(comboBox, subscribe: true);
        }

        private static void OnComboBoxUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (GetIsSearchEnabled(comboBox))
            {
                AttachDropDownHandlers(comboBox, subscribe: false);
                if (GetAutoFilter(comboBox))
                    ClearItemsFilter(comboBox);
            }
        }

        private static void OnComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState { IsUpdatingFilter: false } state &&
                e.AddedItems.Count > 0)
            {
                state.UserCommittedSelection = true;
                state.SavedSelectedItem = comboBox.SelectedItem;
                state.HasSavedSelection = comboBox.SelectedItem is not null;
            }

            UpdateHasValue(comboBox);
        }

        private static void OnComboBoxInnerTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                UpdateHasValue(comboBox);

                if (comboBox.IsEditable &&
                    GetIsSearchEnabled(comboBox) &&
                    comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState { IsUpdatingFilter: false, UserEditingEditableText: true } state)
                {
                    state.UserEditingEditableText = false;

                    // Сохраняем позицию каретки ДО открытия Popup, т.к. нативный ComboBox при открытии вызывает SelectAll()
                    var currentText = editableBox.Text;
                    var selectionStart = editableBox.SelectionStart;
                    var selectionLength = editableBox.SelectionLength;

                    if (!comboBox.IsDropDownOpen && editableBox.IsKeyboardFocusWithin)
                        comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, true);

                    state.IsSyncingSearchText = true;
                    try
                    {
                        comboBox.SetCurrentValue(SearchTextProperty, currentText);
                        comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                    }
                    finally
                    {
                        state.IsSyncingSearchText = false;
                    }

                    var restoredStart = Math.Min(selectionStart, editableBox.Text.Length);
                    var restoredLength = Math.Min(selectionLength, editableBox.Text.Length - restoredStart);
                    if (editableBox.SelectionStart != restoredStart || editableBox.SelectionLength != restoredLength)
                        editableBox.Select(restoredStart, restoredLength);
                }

                return;
            }

            if (e.OriginalSource is TextBox { Name: SearchTextBoxPartName } searchBox &&
                ReferenceEquals(searchBox.TemplatedParent, comboBox))
            {
                var state = GetOrCreateSearchState(comboBox);
                if (state.IsSyncingSearchText)
                    return;

                state.IsSyncingSearchText = true;
                try
                {
                    comboBox.SetCurrentValue(SearchTextProperty, searchBox.Text);
                    comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                }
                finally
                {
                    state.IsSyncingSearchText = false;
                }
            }
        }

        private static void OnComboBoxPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not ComboBox comboBox || string.IsNullOrEmpty(e.Text))
                return;

            if (comboBox.IsEditable &&
                GetIsSearchEnabled(comboBox) &&
                e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                GetOrCreateSearchState(comboBox).UserEditingEditableText = true;
                return;
            }

            if (!comboBox.IsEditable &&
                comboBox.IsDropDownOpen &&
                GetIsSearchEnabled(comboBox) &&
                !char.IsControl(e.Text[0]) &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { IsVisible: true } searchBox &&
                !ReferenceEquals(e.OriginalSource, searchBox))
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
                ReplaceSelectionWithText(searchBox, e.Text);
                e.Handled = true;
            }
        }

        private static void OnComboBoxPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is ComboBox { IsEditable: true } comboBox &&
                GetIsSearchEnabled(comboBox) &&
                e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                GetOrCreateSearchState(comboBox).UserEditingEditableText = true;
            }
        }

        private static void OnComboBoxPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox ||
                comboBox.IsEditable ||
                !comboBox.IsDropDownOpen ||
                !GetIsSearchEnabled(comboBox))
            {
                return;
            }

            if (e.NewFocus is ComboBoxItem item &&
                ItemsControl.ItemsControlFromItemContainer(item) == comboBox &&
                Mouse.LeftButton != MouseButtonState.Pressed &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { IsKeyboardFocusWithin: true })
            {
                var state = GetOrCreateSearchState(comboBox);
                if (!state.AllowItemKeyboardFocus)
                {
                    e.Handled = true;
                }
            }
        }

        private static void OnClearCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is ComboBox { IsEnabled: true, IsReadOnly: false } comboBox && GetHasValue(comboBox);
        }

        private static void OnClearCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not ComboBox { IsEnabled: true, IsReadOnly: false } comboBox)
                return;

            if (comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState state)
            {
                state.SavedSelectedItem = null;
                state.HasSavedSelection = false;
                state.UserCommittedSelection = true;
                state.UserEditingEditableText = false;
            }

            if (comboBox.IsEditable)
            {
                comboBox.SetCurrentValue(ComboBox.TextProperty, string.Empty);
                comboBox.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
            }

            comboBox.SetCurrentValue(Selector.SelectedItemProperty, null);
            comboBox.SetCurrentValue(Selector.SelectedIndexProperty, -1);
            comboBox.SetCurrentValue(Selector.SelectedValueProperty, null);

            comboBox.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
            comboBox.GetBindingExpression(Selector.SelectedValueProperty)?.UpdateSource();
            comboBox.GetBindingExpression(Selector.SelectedIndexProperty)?.UpdateSource();

            if (GetIsSearchEnabled(comboBox))
            {
                comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
                comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                ClearItemsFilter(comboBox);
            }

            UpdateHasValue(comboBox);

            if (comboBox.IsEditable && FindTemplatePart<TextBox>(comboBox, EditableTextBoxPartName) is { } editableTextBox)
                editableTextBox.Focus();
            else
                comboBox.Focus();
        }

        private static void OnClearSearchCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is ComboBox comboBox && GetSearchText(comboBox).Length > 0;
        }

        private static void OnClearSearchCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
            comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox)
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
            }
        }

        private static void OnComboBoxPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox comboBox || !GetIsSearchEnabled(comboBox))
                return;

            if (comboBox.IsEditable &&
                e.Key is Key.Back or Key.Delete &&
                e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                GetOrCreateSearchState(comboBox).UserEditingEditableText = true;
                return;
            }

            if (!comboBox.IsDropDownOpen || comboBox.IsEditable)
                return;

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is not { IsVisible: true } searchBox)
                return;

            if (e.Key == Key.Up &&
                e.OriginalSource is ComboBoxItem currentItem &&
                ItemsControl.ItemsControlFromItemContainer(currentItem) == comboBox &&
                comboBox.ItemContainerGenerator.IndexFromContainer(currentItem) == 0)
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
                searchBox.CaretIndex = searchBox.Text.Length;
                e.Handled = true;
                return;
            }

            if (!ReferenceEquals(e.OriginalSource, searchBox))
            {
                if (e.Key == Key.Back)
                {
                    searchBox.Focus();
                    Keyboard.Focus(searchBox);
                    if (searchBox.SelectionLength > 0)
                    {
                        ReplaceSelectionWithText(searchBox, string.Empty);
                    }
                    else if (searchBox.CaretIndex > 0)
                    {
                        var caret = searchBox.CaretIndex;
                        searchBox.Text = searchBox.Text.Remove(caret - 1, 1);
                        searchBox.CaretIndex = caret - 1;
                    }

                    e.Handled = true;
                }
                else if (e.Key == Key.Space)
                {
                    searchBox.Focus();
                    Keyboard.Focus(searchBox);
                    ReplaceSelectionWithText(searchBox, " ");
                    e.Handled = true;
                }
            }
        }

        private static void OnComboBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox comboBox || e.Handled)
                return;

            if (e.OriginalSource is TextBox { Name: SearchTextBoxPartName } searchBox &&
                ReferenceEquals(searchBox.TemplatedParent, comboBox))
            {
                var key = e.Key == Key.System ? e.SystemKey : e.Key;

                if ((Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt && key is Key.Up or Key.Down)
                {
                    comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false);
                    comboBox.Focus();
                    e.Handled = true;
                    return;
                }

                switch (key)
                {
                    case Key.Escape:
                    case Key.F4:
                        comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false);
                        comboBox.Focus();
                        e.Handled = true;
                        return;

                    case Key.Down:
                        FocusFirstOrSelectedDropDownItem(comboBox);
                        e.Handled = true;
                        return;

                    case Key.Up:
                        e.Handled = true;
                        return;

                    case Key.Enter:
                        CommitSearchSelection(comboBox);
                        e.Handled = true;
                        return;

                    case Key.Left:
                    case Key.Right:
                    case Key.Home:
                    case Key.End:
                    case Key.PageUp:
                    case Key.PageDown:
                        e.Handled = true;
                        return;

                    default:
                        return;
                }
            }

            if (!comboBox.IsDropDownOpen &&
                !comboBox.IsEditable &&
                comboBox.IsEnabled &&
                e.Key is Key.Space or Key.Enter)
            {
                comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, true);
                e.Handled = true;
            }
        }

        private static void CommitSearchSelection(ComboBox comboBox)
        {
            if (comboBox.Items.Count > 0)
            {
                var hasActiveQuery = GetSearchText(comboBox).Trim().Length > 0;
                var targetItem = !hasActiveQuery && comboBox.SelectedItem is not null
                    ? comboBox.SelectedItem
                    : comboBox.Items[0]!;

                var state = GetOrCreateSearchState(comboBox);
                state.UserCommittedSelection = true;
                state.SavedSelectedItem = targetItem;
                state.HasSavedSelection = true;

                comboBox.SetCurrentValue(Selector.SelectedItemProperty, targetItem);
                comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false);
                comboBox.Focus();
            }
        }

        private static void FocusFirstOrSelectedDropDownItem(ComboBox comboBox)
        {
            if (comboBox.Items.Count == 0)
                return;

            var hasActiveQuery = GetSearchText(comboBox).Trim().Length > 0;
            var targetIndex = !hasActiveQuery && comboBox.SelectedIndex >= 0 ? comboBox.SelectedIndex : 0;

            var state = GetOrCreateSearchState(comboBox);
            state.AllowItemKeyboardFocus = true;
            try
            {
                if (comboBox.ItemContainerGenerator.ContainerFromIndex(targetIndex) is ComboBoxItem container)
                {
                    container.Focus();
                    Keyboard.Focus(container);
                    return;
                }

                if (FindVisualChild<VirtualizingStackPanel>(comboBox) is { } vsp)
                    vsp.BringIndexIntoViewPublic(targetIndex);

                comboBox.UpdateLayout();
                if (comboBox.ItemContainerGenerator.ContainerFromIndex(targetIndex) is ComboBoxItem realized)
                {
                    realized.Focus();
                    Keyboard.Focus(realized);
                }
            }
            finally
            {
                state.AllowItemKeyboardFocus = false;
            }
        }

        private static void ReplaceSelectionWithText(TextBox textBox, string text)
        {
            var start = textBox.SelectionStart;
            var length = textBox.SelectionLength;
            var current = textBox.Text ?? string.Empty;

            if (length > 0 && start + length <= current.Length)
                current = current.Remove(start, length);

            start = Math.Min(start, current.Length);
            textBox.Text = current.Insert(start, text);
            textBox.CaretIndex = start + text.Length;
        }

        private static void OnComboBoxGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not ComboBox { IsEditable: true } comboBox || !GetSelectAllOnFocus(comboBox))
                return;

            if (e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                editableBox.SelectAll();
            }
        }

        private static void OnComboBoxPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            var source = e.OriginalSource as DependencyObject;

            if (!comboBox.IsEditable &&
                comboBox.IsDropDownOpen &&
                GetIsSearchEnabled(comboBox) &&
                FindTemplatePart<FrameworkElement>(comboBox, SearchHeaderPartName) is { } searchHeader &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox &&
                IsDescendantOf(source, searchHeader) &&
                !IsDescendantOf(source, searchBox) &&
                !IsDescendantOfInteractiveControl(source, searchHeader))
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
                searchBox.CaretIndex = searchBox.Text.Length;
                e.Handled = true;
                return;
            }

            if (!comboBox.IsEditable)
                return;

            if (IsDescendantOfInteractiveControl(source, comboBox))
                return;

            if (FindTemplatePart<FrameworkElement>(comboBox, FieldRootPartName) is not { } fieldRoot ||
                !IsDescendantOf(source, fieldRoot))
            {
                return;
            }

            if (FindTemplatePart<TextBox>(comboBox, EditableTextBoxPartName) is not { } editableBox)
                return;

            if (!IsDescendantOf(source, editableBox))
            {
                editableBox.Focus();
                e.Handled = true;
                return;
            }

            if (GetSelectAllOnFocus(comboBox) && !editableBox.IsKeyboardFocusWithin)
            {
                editableBox.Focus();
                e.Handled = true;
            }
        }

        private static void UpdateHasValue(ComboBox comboBox)
        {
            var hasValue = comboBox.SelectedItem is not null ||
                           comboBox.SelectedIndex >= 0 ||
                           (comboBox.IsEditable && !string.IsNullOrEmpty(comboBox.Text));

            SetHasValue(comboBox, hasValue);
        }

        private static T? FindTemplatePart<T>(Control control, string partName) where T : class
            => control.Template?.FindName(partName, control) as T;

        private static T? FindVisualChild<T>(DependencyObject? root) where T : DependencyObject
        {
            if (root is null)
                return null;

            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T match)
                    return match;

                if (FindVisualChild<T>(child) is { } nested)
                    return nested;
            }

            return null;
        }

        private static bool IsDescendantOfInteractiveControl(DependencyObject? current, DependencyObject stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ButtonBase or Thumb or ScrollBar)
                    return true;

                current = GetParent(current);
            }

            return false;
        }

        private static bool IsDescendantOf(DependencyObject? current, DependencyObject targetAncestor)
        {
            while (current is not null)
            {
                if (ReferenceEquals(current, targetAncestor))
                    return true;

                current = GetParent(current);
            }

            return false;
        }

        private static DependencyObject? GetParent(DependencyObject current)
            => current is Visual or Visual3D
                ? VisualTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);

        #endregion Class Event & Command Handlers
    }
}