using System.Windows;
using System.Windows.Media;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    public enum CrystalButtonSize
    {
        Default,
        Xs,
        Sm,
        Lg,
        Icon,
        IconXs,
        IconSm,
        IconLg
    }

    public static class ButtonAssist
    {
        private static readonly object _true = true, _false = false;
        private static readonly CornerRadius _defaultCornerRadius = new(CrystalTheme.DefaultBaseRadius);

        #region CornerRadius

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached(
            "CornerRadius",
            typeof(CornerRadius),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_defaultCornerRadius));

        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);

        #endregion CornerRadius

        #region Size & IsCompact

        public static readonly DependencyProperty SizeProperty = DependencyProperty.RegisterAttached(
            "Size",
            typeof(CrystalButtonSize),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(CrystalButtonSize.Default, OnSizeChanged));

        public static CrystalButtonSize GetSize(DependencyObject element) => (CrystalButtonSize)element.GetValue(SizeProperty);

        public static void SetSize(DependencyObject element, CrystalButtonSize value) => element.SetValue(SizeProperty, value);

        private static readonly DependencyPropertyKey _isCompactPropertyKey = DependencyProperty.RegisterAttachedReadOnly(
            "IsCompact",
            typeof(bool),
            typeof(ButtonAssist),
            new PropertyMetadata(_false));

        public static readonly DependencyProperty IsCompactProperty = _isCompactPropertyKey.DependencyProperty;

        public static bool GetIsCompact(DependencyObject element) => (bool)element.GetValue(IsCompactProperty);

        private static void OnSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
            d.SetValue(_isCompactPropertyKey,
                e.NewValue is CrystalButtonSize.Xs or CrystalButtonSize.Sm
                           or CrystalButtonSize.IconXs or CrystalButtonSize.IconSm ? _true : _false);

        #endregion Size & IsCompact

        #region HasLeadingIcon & LeadingIcon

        public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.RegisterAttached(
            "HasLeadingIcon",
            typeof(bool),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_false));

        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value ? _true : _false);

        public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.RegisterAttached(
            "LeadingIcon",
            typeof(PackIconKind),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(PackIconKind)));

        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);

        public static readonly DependencyProperty LeadingIconSizeProperty = DependencyProperty.RegisterAttached(
            "LeadingIconSize",
            typeof(double),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(16d));

        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);

        public static readonly DependencyProperty LeadingIconMarginProperty = DependencyProperty.RegisterAttached(
            "LeadingIconMargin",
            typeof(Thickness),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(Thickness)));

        public static Thickness GetLeadingIconMargin(DependencyObject element) => (Thickness)element.GetValue(LeadingIconMarginProperty);

        public static void SetLeadingIconMargin(DependencyObject element, Thickness value) => element.SetValue(LeadingIconMarginProperty, value);

        #endregion HasLeadingIcon & LeadingIcon

        #region HasTrailingIcon & TrailingIcon

        public static readonly DependencyProperty HasTrailingIconProperty = DependencyProperty.RegisterAttached(
            "HasTrailingIcon",
            typeof(bool),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_false));

        public static bool GetHasTrailingIcon(DependencyObject element) => (bool)element.GetValue(HasTrailingIconProperty);

        public static void SetHasTrailingIcon(DependencyObject element, bool value) => element.SetValue(HasTrailingIconProperty, value ? _true : _false);

        public static readonly DependencyProperty TrailingIconProperty = DependencyProperty.RegisterAttached(
            "TrailingIcon",
            typeof(PackIconKind),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(PackIconKind)));

        public static PackIconKind GetTrailingIcon(DependencyObject element) => (PackIconKind)element.GetValue(TrailingIconProperty);

        public static void SetTrailingIcon(DependencyObject element, PackIconKind value) => element.SetValue(TrailingIconProperty, value);

        public static readonly DependencyProperty TrailingIconSizeProperty = DependencyProperty.RegisterAttached(
            "TrailingIconSize",
            typeof(double),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(16d));

        public static double GetTrailingIconSize(DependencyObject element) => (double)element.GetValue(TrailingIconSizeProperty);

        public static void SetTrailingIconSize(DependencyObject element, double value) => element.SetValue(TrailingIconSizeProperty, value);

        public static readonly DependencyProperty TrailingIconMarginProperty = DependencyProperty.RegisterAttached(
            "TrailingIconMargin",
            typeof(Thickness),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(Thickness)));

        public static Thickness GetTrailingIconMargin(DependencyObject element) => (Thickness)element.GetValue(TrailingIconMarginProperty);

        public static void SetTrailingIconMargin(DependencyObject element, Thickness value) => element.SetValue(TrailingIconMarginProperty, value);

        #endregion HasTrailingIcon & TrailingIcon

        #region IconForeground & TextMargin

        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.RegisterAttached(
            "IconForeground",
            typeof(Brush),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(null));

        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);

        public static readonly DependencyProperty TextMarginProperty = DependencyProperty.RegisterAttached(
            "TextMargin",
            typeof(Thickness),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(Thickness)));

        public static Thickness GetTextMargin(DependencyObject element) => (Thickness)element.GetValue(TextMarginProperty);

        public static void SetTextMargin(DependencyObject element, Thickness value) => element.SetValue(TextMarginProperty, value);

        #endregion IconForeground & TextMargin

        #region Interactive States (Hover, Pressed, Underline)

        public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.RegisterAttached(
            "HoverBackground",
            typeof(Brush),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(null));

        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);

        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.RegisterAttached(
            "PressedBackground",
            typeof(Brush),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(null));

        public static Brush? GetPressedBackground(DependencyObject element) => (Brush?)element.GetValue(PressedBackgroundProperty);

        public static void SetPressedBackground(DependencyObject element, Brush? value) => element.SetValue(PressedBackgroundProperty, value);

        public static readonly DependencyProperty UnderlineOnHoverProperty = DependencyProperty.RegisterAttached(
            "UnderlineOnHover",
            typeof(bool),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_false));

        public static bool GetUnderlineOnHover(DependencyObject element) => (bool)element.GetValue(UnderlineOnHoverProperty);

        public static void SetUnderlineOnHover(DependencyObject element, bool value) => element.SetValue(UnderlineOnHoverProperty, value ? _true : _false);

        #endregion Interactive States (Hover, Pressed, Underline)

        #region UniformCornerRadius

        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.RegisterAttached("UniformCornerRadius", typeof(double), typeof(ButtonAssist), new PropertyMetadata(12.0));

        public static double GetUniformCornerRadius(DependencyObject element) => (double)element.GetValue(UniformCornerRadiusProperty);

        public static void SetUniformCornerRadius(DependencyObject element, double value) => element.SetValue(UniformCornerRadiusProperty, value);

        #endregion UniformCornerRadius
    }
}