using System.Windows;
using System.Windows.Media;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    /// <summary>Selects the size of a button or of an icon only button that uses <c>ButtonAssist</c>.</summary>
    public enum CrystalButtonSize
    {
        /// <summary>Default size.</summary>
        Default,
        /// <summary>Extra small size.</summary>
        Xs,
        /// <summary>Small size.</summary>
        Sm,
        /// <summary>Large size.</summary>
        Lg,
        /// <summary>Default size, icon only.</summary>
        Icon,
        /// <summary>Extra small size, icon only.</summary>
        IconXs,
        /// <summary>Small size, icon only.</summary>
        IconSm,
        /// <summary>Large size, icon only.</summary>
        IconLg
    }

    /// <summary>Provides attached properties for the appearance and the icon content of buttons and button like controls.</summary>
    public static class ButtonAssist
    {
        private static readonly object _true = true, _false = false;
        private static readonly CornerRadius _defaultCornerRadius = new(CrystalTheme.DefaultBaseRadius);

        #region CornerRadius

        /// <summary>Identifies the <c>CornerRadius</c> attached property.</summary>
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached(
            "CornerRadius",
            typeof(CornerRadius),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_defaultCornerRadius));

        /// <summary>Gets the value of the <c>CornerRadius</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>Sets the value of the <c>CornerRadius</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);

        #endregion CornerRadius

        #region Size & IsCompact

        /// <summary>Identifies the <c>Size</c> attached property.</summary>
        public static readonly DependencyProperty SizeProperty = DependencyProperty.RegisterAttached(
            "Size",
            typeof(CrystalButtonSize),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(CrystalButtonSize.Default, OnSizeChanged));

        /// <summary>Gets the value of the <c>Size</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalButtonSize GetSize(DependencyObject element) => (CrystalButtonSize)element.GetValue(SizeProperty);

        /// <summary>Sets the value of the <c>Size</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSize(DependencyObject element, CrystalButtonSize value) => element.SetValue(SizeProperty, value);

        private static readonly DependencyPropertyKey _isCompactPropertyKey = DependencyProperty.RegisterAttachedReadOnly(
            "IsCompact",
            typeof(bool),
            typeof(ButtonAssist),
            new PropertyMetadata(_false));

        /// <summary>Identifies the read only <c>IsCompact</c> attached property.</summary>
        public static readonly DependencyProperty IsCompactProperty = _isCompactPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the size of the element is one of the compact sizes, that is extra small or small.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCompact(DependencyObject element) => (bool)element.GetValue(IsCompactProperty);

        private static void OnSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
            d.SetValue(_isCompactPropertyKey,
                e.NewValue is CrystalButtonSize.Xs or CrystalButtonSize.Sm
                           or CrystalButtonSize.IconXs or CrystalButtonSize.IconSm ? _true : _false);

        #endregion Size & IsCompact

        #region HasLeadingIcon & LeadingIcon

        /// <summary>Identifies the <c>HasLeadingIcon</c> attached property.</summary>
        public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.RegisterAttached(
            "HasLeadingIcon",
            typeof(bool),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_false));

        /// <summary>Gets the value of the <c>HasLeadingIcon</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        /// <summary>Sets the value of the <c>HasLeadingIcon</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value ? _true : _false);

        /// <summary>Identifies the <c>LeadingIcon</c> attached property.</summary>
        public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.RegisterAttached(
            "LeadingIcon",
            typeof(PackIconKind),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(PackIconKind)));

        /// <summary>Gets the value of the <c>LeadingIcon</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        /// <summary>Sets the value of the <c>LeadingIcon</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);

        /// <summary>Identifies the <c>LeadingIconSize</c> attached property.</summary>
        public static readonly DependencyProperty LeadingIconSizeProperty = DependencyProperty.RegisterAttached(
            "LeadingIconSize",
            typeof(double),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(16d),
            IsValidLengthOrAuto);

        /// <summary>Gets the value of the <c>LeadingIconSize</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        /// <summary>Sets the value of the <c>LeadingIconSize</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);

        /// <summary>Identifies the <c>LeadingIconMargin</c> attached property.</summary>
        public static readonly DependencyProperty LeadingIconMarginProperty = DependencyProperty.RegisterAttached(
            "LeadingIconMargin",
            typeof(Thickness),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(Thickness)));

        /// <summary>Gets the value of the <c>LeadingIconMargin</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetLeadingIconMargin(DependencyObject element) => (Thickness)element.GetValue(LeadingIconMarginProperty);

        /// <summary>Sets the value of the <c>LeadingIconMargin</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLeadingIconMargin(DependencyObject element, Thickness value) => element.SetValue(LeadingIconMarginProperty, value);

        #endregion HasLeadingIcon & LeadingIcon

        #region HasTrailingIcon & TrailingIcon

        /// <summary>Identifies the <c>HasTrailingIcon</c> attached property.</summary>
        public static readonly DependencyProperty HasTrailingIconProperty = DependencyProperty.RegisterAttached(
            "HasTrailingIcon",
            typeof(bool),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_false));

        /// <summary>Gets the value of the <c>HasTrailingIcon</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasTrailingIcon(DependencyObject element) => (bool)element.GetValue(HasTrailingIconProperty);

        /// <summary>Sets the value of the <c>HasTrailingIcon</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHasTrailingIcon(DependencyObject element, bool value) => element.SetValue(HasTrailingIconProperty, value ? _true : _false);

        /// <summary>Identifies the <c>TrailingIcon</c> attached property.</summary>
        public static readonly DependencyProperty TrailingIconProperty = DependencyProperty.RegisterAttached(
            "TrailingIcon",
            typeof(PackIconKind),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(PackIconKind)));

        /// <summary>Gets the value of the <c>TrailingIcon</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetTrailingIcon(DependencyObject element) => (PackIconKind)element.GetValue(TrailingIconProperty);

        /// <summary>Sets the value of the <c>TrailingIcon</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTrailingIcon(DependencyObject element, PackIconKind value) => element.SetValue(TrailingIconProperty, value);

        /// <summary>Identifies the <c>TrailingIconSize</c> attached property.</summary>
        public static readonly DependencyProperty TrailingIconSizeProperty = DependencyProperty.RegisterAttached(
            "TrailingIconSize",
            typeof(double),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(16d),
            IsValidLengthOrAuto);

        /// <summary>Gets the value of the <c>TrailingIconSize</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetTrailingIconSize(DependencyObject element) => (double)element.GetValue(TrailingIconSizeProperty);

        /// <summary>Sets the value of the <c>TrailingIconSize</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTrailingIconSize(DependencyObject element, double value) => element.SetValue(TrailingIconSizeProperty, value);
        // Round-21 F21-CMP-07: negative/infinite sizes bound into Width/Height failed
        // inside the binding; NaN stays accepted as Auto, matching the validated siblings.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        /// <summary>Identifies the <c>TrailingIconMargin</c> attached property.</summary>
        public static readonly DependencyProperty TrailingIconMarginProperty = DependencyProperty.RegisterAttached(
            "TrailingIconMargin",
            typeof(Thickness),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(Thickness)));

        /// <summary>Gets the value of the <c>TrailingIconMargin</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetTrailingIconMargin(DependencyObject element) => (Thickness)element.GetValue(TrailingIconMarginProperty);

        /// <summary>Sets the value of the <c>TrailingIconMargin</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTrailingIconMargin(DependencyObject element, Thickness value) => element.SetValue(TrailingIconMarginProperty, value);

        #endregion HasTrailingIcon & TrailingIcon

        #region IconForeground & TextMargin

        /// <summary>Identifies the <c>IconForeground</c> attached property.</summary>
        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.RegisterAttached(
            "IconForeground",
            typeof(Brush),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>IconForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        /// <summary>Sets the value of the <c>IconForeground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);

        /// <summary>Identifies the <c>TextMargin</c> attached property.</summary>
        public static readonly DependencyProperty TextMarginProperty = DependencyProperty.RegisterAttached(
            "TextMargin",
            typeof(Thickness),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(default(Thickness)));

        /// <summary>Gets the value of the <c>TextMargin</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetTextMargin(DependencyObject element) => (Thickness)element.GetValue(TextMarginProperty);

        /// <summary>Sets the value of the <c>TextMargin</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTextMargin(DependencyObject element, Thickness value) => element.SetValue(TextMarginProperty, value);

        #endregion IconForeground & TextMargin

        #region Interactive States (Hover, Pressed, Underline)

        /// <summary>Identifies the <c>HoverBackground</c> attached property.</summary>
        public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.RegisterAttached(
            "HoverBackground",
            typeof(Brush),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>HoverBackground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        /// <summary>Sets the value of the <c>HoverBackground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);

        /// <summary>Identifies the <c>PressedBackground</c> attached property.</summary>
        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.RegisterAttached(
            "PressedBackground",
            typeof(Brush),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>PressedBackground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetPressedBackground(DependencyObject element) => (Brush?)element.GetValue(PressedBackgroundProperty);

        /// <summary>Sets the value of the <c>PressedBackground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetPressedBackground(DependencyObject element, Brush? value) => element.SetValue(PressedBackgroundProperty, value);

        /// <summary>Identifies the <c>UnderlineOnHover</c> attached property.</summary>
        public static readonly DependencyProperty UnderlineOnHoverProperty = DependencyProperty.RegisterAttached(
            "UnderlineOnHover",
            typeof(bool),
            typeof(ButtonAssist),
            new FrameworkPropertyMetadata(_false));

        /// <summary>Gets the value of the <c>UnderlineOnHover</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetUnderlineOnHover(DependencyObject element) => (bool)element.GetValue(UnderlineOnHoverProperty);

        /// <summary>Sets the value of the <c>UnderlineOnHover</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetUnderlineOnHover(DependencyObject element, bool value) => element.SetValue(UnderlineOnHoverProperty, value ? _true : _false);

        #endregion Interactive States (Hover, Pressed, Underline)

        // Round-20 F20-CMP-07: the last unguarded UniformCornerRadius registration;
        // NaN/negative/infinite radii are rejected like Card.UniformCornerRadius does.
        private static bool IsValidUniformCornerRadius(object value)
        {
            var radius = (double)value;
            return !double.IsNaN(radius) && !double.IsInfinity(radius) && radius >= 0.0;
        }

        #region UniformCornerRadius

        /// <summary>Identifies the <c>UniformCornerRadius</c> attached property.</summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.RegisterAttached("UniformCornerRadius", typeof(double), typeof(ButtonAssist), new PropertyMetadata(12.0), IsValidUniformCornerRadius);

        /// <summary>Gets the value of the <c>UniformCornerRadius</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetUniformCornerRadius(DependencyObject element) => (double)element.GetValue(UniformCornerRadiusProperty);

        /// <summary>Sets the value of the <c>UniformCornerRadius</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetUniformCornerRadius(DependencyObject element, double value) => element.SetValue(UniformCornerRadiusProperty, value);

        #endregion UniformCornerRadius
    }
}