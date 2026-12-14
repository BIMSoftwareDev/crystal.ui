using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class TabItemAssist
    {
        #region Synchronized Variant, Size, Hover & CloseButtonDisplay

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTabVariant),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(CrystalTabVariant.Underlined));

        public static CrystalTabVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTabVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTabSize),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(CrystalTabSize.Md));

        public static CrystalTabSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTabSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        public static readonly DependencyProperty CloseButtonDisplayProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonDisplay",
                typeof(TabCloseButtonDisplay),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabCloseButtonDisplay.Always));

        public static TabCloseButtonDisplay GetCloseButtonDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TabCloseButtonDisplay)element.GetValue(CloseButtonDisplayProperty);
        }

        public static void SetCloseButtonDisplay(DependencyObject element, TabCloseButtonDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseButtonDisplayProperty, value);
        }

        #endregion Synchronized Variant, Size, Hover & CloseButtonDisplay

        #region Selection Indicator (Vertical Left Pill — ListViewItem Style)

        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Индивидуальная кисть бокового индикатора для конкретной вкладки.
        /// Если равна null, используется кисть родительского TabControl (SelectionIndicatorBrush / IndicatorBrush).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(4.0),
                TabAssist.IsValidNonNegativeDouble);

        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Высота бокового индикатора. По умолчанию double.NaN (растягивается по высоте вкладки с учетом SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(double.NaN),
                TabAssist.IsValidLengthOrAuto);

        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.DefaultIndicatorCornerRadius));

        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.DefaultIndicatorMargin));

        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

        public static void SetSelectionIndicatorMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorMarginProperty, value);
        }

        #endregion Selection Indicator (Vertical Left Pill — ListViewItem Style)

        #region Leading & Trailing Icons

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TabItemAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static PackIconKind GetLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(LeadingIconProperty);
        }

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasLeadingIconProperty, TabAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetHasTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingIconProperty);
        }

        public static void SetHasTrailingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasTrailingIconProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TabItemAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        public static PackIconKind GetTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(TrailingIconProperty);
        }

        public static void SetTrailingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconProperty, value);
        }

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasTrailingIconProperty, TabAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(TabItemAssist),
                new PropertyMetadata(16.0));

        public static double GetIconSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IconSizeProperty);
        }

        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty LeadingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static Brush? GetLeadingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(LeadingIconForegroundProperty);
        }

        public static void SetLeadingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconForegroundProperty, value);
        }

        public static readonly DependencyProperty TrailingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static Brush? GetTrailingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(TrailingIconForegroundProperty);
        }

        public static void SetTrailingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconForegroundProperty, value);
        }

        #endregion Leading & Trailing Icons

        #region Custom Leading & Trailing Content

        private static readonly DependencyPropertyKey _hasLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasLeadingContent",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasLeadingContentProperty =
            _hasLeadingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingContentProperty);
        }

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasLeadingContentPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetLeadingContent(DependencyObject element)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            return element.GetValue(LeadingContentProperty);
        }

        public static void SetLeadingContent(DependencyObject element, object? value)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            element.SetValue(LeadingContentProperty, value);
        }

        private static readonly DependencyPropertyKey _hasTrailingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasTrailingContent",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasTrailingContentProperty =
            _hasTrailingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingContentProperty);
        }

        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasTrailingContentPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(TrailingContentProperty);
        }

        public static void SetTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentProperty, value);
        }

        #endregion Custom Leading & Trailing Content

        #region Counter

        public static readonly DependencyProperty HasCounterProperty =
            DependencyProperty.RegisterAttached(
                "HasCounter",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetHasCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterProperty);
        }

        public static void SetHasCounter(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasCounterProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.RegisterAttached(
                "Counter",
                typeof(string),
                typeof(TabItemAssist),
                new PropertyMetadata(null, OnCounterChanged));

        public static string? GetCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(CounterProperty);
        }

        public static void SetCounter(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterProperty, value);
        }

        private static void OnCounterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasCounterProperty) == DependencyProperty.UnsetValue)
            {
                var hasValue = e.NewValue is string s && !string.IsNullOrEmpty(s);
                d.SetCurrentValue(HasCounterProperty, TabAssist.BooleanBoxes.Box(hasValue));
            }
        }

        private static readonly DependencyPropertyKey _hasCounterBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterBackground",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasCounterBackgroundProperty =
            _hasCounterBackgroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterBackgroundProperty);
        }

        public static readonly DependencyProperty CounterBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterBackground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterBackgroundPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterBackgroundProperty);
        }

        public static void SetCounterBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterBackgroundProperty, value);
        }

        private static readonly DependencyPropertyKey _hasCounterForegroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterForeground",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasCounterForegroundProperty =
            _hasCounterForegroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterForegroundProperty);
        }

        public static readonly DependencyProperty CounterForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterForegroundPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterForegroundProperty);
        }

        public static void SetCounterForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterForegroundProperty, value);
        }

        #endregion Counter

        #region Per-Tab Closing

        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.RegisterAttached(
                "IsClosable",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetIsClosable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsClosableProperty);
        }

        public static void SetIsClosable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsClosableProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommand",
                typeof(ICommand),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCloseCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CloseCommandProperty);
        }

        public static void SetCloseCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CloseCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommandParameter",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static object? GetCloseCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CloseCommandParameterProperty);
        }

        public static void SetCloseCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseToolTipProperty =
            DependencyProperty.RegisterAttached(
                "CloseToolTip",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static object? GetCloseToolTip(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CloseToolTipProperty);
        }

        public static void SetCloseToolTip(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseToolTipProperty, value);
        }

        #endregion Per-Tab Closing
    }
}