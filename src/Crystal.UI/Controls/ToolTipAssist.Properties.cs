using Crystal.UI.Theming;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// ToolTipAssist part with the attached properties of the library tooltip: variant, header, shortcut, icon,
    /// placement, alignment, offset, width, corner radius, shadow and animation.
    /// </summary>
    public static partial class ToolTipAssist
    {
        #region Global ToolTipService Defaults

        /// <summary>
        /// Overrides the default timings of the <c>ToolTipService</c>: initial show delay, between show delay,
        /// show duration and show on disabled. Applied once; metadata already overridden elsewhere is left alone.
        /// </summary>
        /// <param name="initialShowDelay">The time in milliseconds before a tooltip appears.</param>
        /// <param name="betweenShowDelay">The time in milliseconds between showing the tooltips of two adjacent elements.</param>
        /// <param name="showDuration">The time in milliseconds a tooltip stays visible.</param>
        /// <param name="showOnDisabled">Whether a tooltip is shown for a disabled element.</param>
        public static void ApplyDefaultServiceTimings(
            int initialShowDelay = 250,
            int betweenShowDelay = 100,
            int showDuration = 12000,
            bool showOnDisabled = true)
        {
            if (_serviceDefaultsApplied)
                return;

            _serviceDefaultsApplied = true;

            TryOverrideMetadata(ToolTipService.InitialShowDelayProperty, initialShowDelay);
            TryOverrideMetadata(ToolTipService.BetweenShowDelayProperty, betweenShowDelay);
            TryOverrideMetadata(ToolTipService.ShowDurationProperty, showDuration);
            TryOverrideMetadata(ToolTipService.ShowOnDisabledProperty, showOnDisabled);
        }

        private static void TryOverrideMetadata(DependencyProperty property, object defaultValue)
        {
            TryOverrideForType(property, typeof(FrameworkElement), defaultValue);
            TryOverrideForType(property, typeof(FrameworkContentElement), defaultValue);
        }

        private static void TryOverrideForType(DependencyProperty property, Type targetType, object defaultValue)
        {
            try
            {
                property.OverrideMetadata(targetType, new FrameworkPropertyMetadata(defaultValue));
            }
            catch (ArgumentException)
            {
                // The metadata for this type has already been overridden by the host application or a third-party library.
            }
        }

        #endregion Global ToolTipService Defaults

        #region Variant

        /// <summary>Identifies the attached property that holds the visual variant of the tooltip. Default is <c>Auto</c>.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ToolTipVariant),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipVariant.Auto));

        /// <summary>Sets the visual variant of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, ToolTipVariant value)
            => element.SetValue(VariantProperty, value);

        /// <summary>Gets the visual variant of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ToolTipVariant GetVariant(DependencyObject element)
            => (ToolTipVariant)element.GetValue(VariantProperty);

        #endregion Variant

        #region Header, Shortcut & Icon

        /// <summary>Identifies the attached property that holds the header shown at the top of the tooltip.</summary>
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.RegisterAttached(
                "Header",
                typeof(object),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the header shown at the top of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeader(DependencyObject element, object? value)
            => element.SetValue(HeaderProperty, value);

        /// <summary>Gets the header shown at the top of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHeader(DependencyObject element)
            => element.GetValue(HeaderProperty);

        /// <summary>Identifies the attached property that holds the keyboard shortcut shown in the tooltip as a key cap.</summary>
        public static readonly DependencyProperty ShortcutProperty =
            DependencyProperty.RegisterAttached(
                "Shortcut",
                typeof(string),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the keyboard shortcut shown in the tooltip as a key cap.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShortcut(DependencyObject element, string? value)
            => element.SetValue(ShortcutProperty, value);

        /// <summary>Gets the keyboard shortcut shown in the tooltip as a key cap.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetShortcut(DependencyObject element)
            => (string?)element.GetValue(ShortcutProperty);

        /// <summary>Identifies the attached property that holds the icon shown in the tooltip.</summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the icon shown in the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIcon(DependencyObject element, object? value)
            => element.SetValue(IconProperty, value);

        /// <summary>Gets the icon shown in the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetIcon(DependencyObject element)
            => element.GetValue(IconProperty);

        #endregion Header, Shortcut & Icon

        #region Placement, Alignment & SideOffset

        /// <summary>Identifies the attached property that holds the side of the target the tooltip appears on. Default is <c>Auto</c>.</summary>
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(ToolTipPlacement),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipPlacement.Auto));

        /// <summary>Sets the side of the target the tooltip appears on.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetPlacement(DependencyObject element, ToolTipPlacement value)
            => element.SetValue(PlacementProperty, value);

        /// <summary>Gets the side of the target the tooltip appears on.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ToolTipPlacement GetPlacement(DependencyObject element)
            => (ToolTipPlacement)element.GetValue(PlacementProperty);

        /// <summary>Identifies the attached property that holds the alignment of the tooltip along the edge of the target. Default is <c>Auto</c>.</summary>
        public static readonly DependencyProperty AlignmentProperty =
            DependencyProperty.RegisterAttached(
                "Alignment",
                typeof(ToolTipAlignment),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipAlignment.Auto));

        /// <summary>Sets the alignment of the tooltip along the edge of the target.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAlignment(DependencyObject element, ToolTipAlignment value)
            => element.SetValue(AlignmentProperty, value);

        /// <summary>Gets the alignment of the tooltip along the edge of the target.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ToolTipAlignment GetAlignment(DependencyObject element)
            => (ToolTipAlignment)element.GetValue(AlignmentProperty);

        /// <summary>Identifies the attached property that holds the distance between the tooltip and its target. <c>NaN</c> uses the theme gap.</summary>
        public static readonly DependencyProperty SideOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SideOffset",
                typeof(double),
                typeof(ToolTipAssist),
                new PropertyMetadata(double.NaN));

        /// <summary>Sets the distance between the tooltip and its target.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static void SetSideOffset(DependencyObject element, double value)
            => element.SetValue(SideOffsetProperty, value);

        /// <summary>Gets the distance between the tooltip and its target.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static double GetSideOffset(DependencyObject element)
            => (double)element.GetValue(SideOffsetProperty);

        #endregion Placement, Alignment & SideOffset

        #region Appearance & Behavior

        /// <summary>Identifies the attached property that holds the maximum width of the tooltip. <c>NaN</c> uses the theme width.</summary>
        public static readonly DependencyProperty MaxWidthProperty =
            DependencyProperty.RegisterAttached(
                "MaxWidth",
                typeof(double),
                typeof(ToolTipAssist),
                new PropertyMetadata(double.NaN));

        /// <summary>Sets the maximum width of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static void SetMaxWidth(DependencyObject element, double value)
            => element.SetValue(MaxWidthProperty, value);

        /// <summary>Gets the maximum width of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static double GetMaxWidth(DependencyObject element)
            => (double)element.GetValue(MaxWidthProperty);

        /// <summary>Identifies the attached property that holds the corner radius of the tooltip surface.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ToolTipAssist),
                new PropertyMetadata(default(CornerRadius)));

        /// <summary>Sets the corner radius of the tooltip surface.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        /// <summary>Gets the corner radius of the tooltip surface.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>Identifies the attached property that holds the shadow effect of the tooltip surface.</summary>
        public static readonly DependencyProperty ShadowEffectProperty =
            DependencyProperty.RegisterAttached(
                "ShadowEffect",
                typeof(Effect),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the shadow effect of the tooltip surface.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShadowEffect(DependencyObject element, Effect? value)
            => element.SetValue(ShadowEffectProperty, value);

        /// <summary>Gets the shadow effect of the tooltip surface.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Effect? GetShadowEffect(DependencyObject element)
            => (Effect?)element.GetValue(ShadowEffectProperty);

        /// <summary>Identifies the attached property that says whether the tooltip casts a shadow. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty ShowShadowProperty =
            DependencyProperty.RegisterAttached(
                "ShowShadow",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(true));

        /// <summary>Sets whether the tooltip casts a shadow.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowShadow(DependencyObject element, bool value)
            => element.SetValue(ShowShadowProperty, value);

        /// <summary>Gets whether the tooltip casts a shadow.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowShadow(DependencyObject element)
            => (bool)element.GetValue(ShowShadowProperty);

        /// <summary>Identifies the attached property that says whether the tooltip opens and closes with an animation. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsAnimationEnabled",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(true));

        /// <summary>Sets whether the tooltip opens and closes with an animation.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsAnimationEnabled(DependencyObject element, bool value)
            => element.SetValue(IsAnimationEnabledProperty, value);

        /// <summary>Gets whether the tooltip opens and closes with an animation.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsAnimationEnabled(DependencyObject element)
            => (bool)element.GetValue(IsAnimationEnabledProperty);

        /// <summary>Identifies the attached property that says whether the tooltip takes mouse input, so its content can be hovered or clicked. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty IsInteractiveProperty =
            DependencyProperty.RegisterAttached(
                "IsInteractive",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false));

        /// <summary>Sets whether the tooltip takes mouse input.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsInteractive(DependencyObject element, bool value)
            => element.SetValue(IsInteractiveProperty, value);

        /// <summary>Gets whether the tooltip takes mouse input.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsInteractive(DependencyObject element)
            => (bool)element.GetValue(IsInteractiveProperty);

        #endregion Appearance & Behavior

        #region Internal Theme Sub-Tokens (Template Infrastructure)

        /// <summary>Identifies the attached property that holds the brush of the description text of the tooltip.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the brush of the description text of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
            => element.SetValue(DescriptionForegroundProperty, value);

        /// <summary>Gets the brush of the description text of the tooltip.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetDescriptionForeground(DependencyObject element)
            => (Brush?)element.GetValue(DescriptionForegroundProperty);

        /// <summary>Identifies the attached property that holds the background brush of the key cap shown for the shortcut.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "KbdBackground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the background brush of the key cap shown for the shortcut.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdBackground(DependencyObject element, Brush? value)
            => element.SetValue(KbdBackgroundProperty, value);

        /// <summary>Gets the background brush of the key cap shown for the shortcut.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdBackground(DependencyObject element)
            => (Brush?)element.GetValue(KbdBackgroundProperty);

        /// <summary>Identifies the attached property that holds the border brush of the key cap shown for the shortcut.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "KbdBorderBrush",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the border brush of the key cap shown for the shortcut.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdBorderBrush(DependencyObject element, Brush? value)
            => element.SetValue(KbdBorderBrushProperty, value);

        /// <summary>Gets the border brush of the key cap shown for the shortcut.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdBorderBrush(DependencyObject element)
            => (Brush?)element.GetValue(KbdBorderBrushProperty);

        /// <summary>Identifies the attached property that holds the text brush of the key cap shown for the shortcut.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdForegroundProperty =
            DependencyProperty.RegisterAttached(
                "KbdForeground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the text brush of the key cap shown for the shortcut.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdForeground(DependencyObject element, Brush? value)
            => element.SetValue(KbdForegroundProperty, value);

        /// <summary>Gets the text brush of the key cap shown for the shortcut.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdForeground(DependencyObject element)
            => (Brush?)element.GetValue(KbdForegroundProperty);

        /// <summary>Identifies the attached property that marks a tooltip as managed by this assist class, which enables its open and close animation. The default is <c>false</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty IsManagedProperty =
            DependencyProperty.RegisterAttached(
                "IsManaged",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false, OnIsManagedChanged));

        /// <summary>Sets whether the tooltip is managed by this assist class.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetIsManaged(DependencyObject element, bool value)
            => element.SetValue(IsManagedProperty, value);

        /// <summary>Gets whether the tooltip is managed by this assist class.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool GetIsManaged(DependencyObject element)
            => (bool)element.GetValue(IsManagedProperty);

        #endregion Internal Theme Sub-Tokens (Template Infrastructure)

    }
}
