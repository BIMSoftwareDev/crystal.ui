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
    public static partial class ToolTipAssist
    {
        #region Global ToolTipService Defaults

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

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ToolTipVariant),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipVariant.Auto));

        public static void SetVariant(DependencyObject element, ToolTipVariant value)
            => element.SetValue(VariantProperty, value);

        public static ToolTipVariant GetVariant(DependencyObject element)
            => (ToolTipVariant)element.GetValue(VariantProperty);

        #endregion Variant

        #region Header, Shortcut & Icon

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.RegisterAttached(
                "Header",
                typeof(object),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetHeader(DependencyObject element, object? value)
            => element.SetValue(HeaderProperty, value);

        public static object? GetHeader(DependencyObject element)
            => element.GetValue(HeaderProperty);

        public static readonly DependencyProperty ShortcutProperty =
            DependencyProperty.RegisterAttached(
                "Shortcut",
                typeof(string),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetShortcut(DependencyObject element, string? value)
            => element.SetValue(ShortcutProperty, value);

        public static string? GetShortcut(DependencyObject element)
            => (string?)element.GetValue(ShortcutProperty);

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetIcon(DependencyObject element, object? value)
            => element.SetValue(IconProperty, value);

        public static object? GetIcon(DependencyObject element)
            => element.GetValue(IconProperty);

        #endregion Header, Shortcut & Icon

        #region Placement, Alignment & SideOffset

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(ToolTipPlacement),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipPlacement.Auto));

        public static void SetPlacement(DependencyObject element, ToolTipPlacement value)
            => element.SetValue(PlacementProperty, value);

        public static ToolTipPlacement GetPlacement(DependencyObject element)
            => (ToolTipPlacement)element.GetValue(PlacementProperty);

        public static readonly DependencyProperty AlignmentProperty =
            DependencyProperty.RegisterAttached(
                "Alignment",
                typeof(ToolTipAlignment),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipAlignment.Auto));

        public static void SetAlignment(DependencyObject element, ToolTipAlignment value)
            => element.SetValue(AlignmentProperty, value);

        public static ToolTipAlignment GetAlignment(DependencyObject element)
            => (ToolTipAlignment)element.GetValue(AlignmentProperty);

        public static readonly DependencyProperty SideOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SideOffset",
                typeof(double),
                typeof(ToolTipAssist),
                new PropertyMetadata(double.NaN));

        [TypeConverter(typeof(LengthConverter))]
        public static void SetSideOffset(DependencyObject element, double value)
            => element.SetValue(SideOffsetProperty, value);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetSideOffset(DependencyObject element)
            => (double)element.GetValue(SideOffsetProperty);

        #endregion Placement, Alignment & SideOffset

        #region Appearance & Behavior

        public static readonly DependencyProperty MaxWidthProperty =
            DependencyProperty.RegisterAttached(
                "MaxWidth",
                typeof(double),
                typeof(ToolTipAssist),
                new PropertyMetadata(double.NaN));

        [TypeConverter(typeof(LengthConverter))]
        public static void SetMaxWidth(DependencyObject element, double value)
            => element.SetValue(MaxWidthProperty, value);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetMaxWidth(DependencyObject element)
            => (double)element.GetValue(MaxWidthProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ToolTipAssist),
                new PropertyMetadata(default(CornerRadius)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        public static readonly DependencyProperty ShadowEffectProperty =
            DependencyProperty.RegisterAttached(
                "ShadowEffect",
                typeof(Effect),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetShadowEffect(DependencyObject element, Effect? value)
            => element.SetValue(ShadowEffectProperty, value);

        public static Effect? GetShadowEffect(DependencyObject element)
            => (Effect?)element.GetValue(ShadowEffectProperty);

        public static readonly DependencyProperty ShowShadowProperty =
            DependencyProperty.RegisterAttached(
                "ShowShadow",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(true));

        public static void SetShowShadow(DependencyObject element, bool value)
            => element.SetValue(ShowShadowProperty, value);

        public static bool GetShowShadow(DependencyObject element)
            => (bool)element.GetValue(ShowShadowProperty);

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsAnimationEnabled",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(true));

        public static void SetIsAnimationEnabled(DependencyObject element, bool value)
            => element.SetValue(IsAnimationEnabledProperty, value);

        public static bool GetIsAnimationEnabled(DependencyObject element)
            => (bool)element.GetValue(IsAnimationEnabledProperty);

        public static readonly DependencyProperty IsInteractiveProperty =
            DependencyProperty.RegisterAttached(
                "IsInteractive",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false));

        public static void SetIsInteractive(DependencyObject element, bool value)
            => element.SetValue(IsInteractiveProperty, value);

        public static bool GetIsInteractive(DependencyObject element)
            => (bool)element.GetValue(IsInteractiveProperty);

        #endregion Appearance & Behavior

        #region Internal Theme Sub-Tokens (Template Infrastructure)

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
            => element.SetValue(DescriptionForegroundProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetDescriptionForeground(DependencyObject element)
            => (Brush?)element.GetValue(DescriptionForegroundProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "KbdBackground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdBackground(DependencyObject element, Brush? value)
            => element.SetValue(KbdBackgroundProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdBackground(DependencyObject element)
            => (Brush?)element.GetValue(KbdBackgroundProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "KbdBorderBrush",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdBorderBrush(DependencyObject element, Brush? value)
            => element.SetValue(KbdBorderBrushProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdBorderBrush(DependencyObject element)
            => (Brush?)element.GetValue(KbdBorderBrushProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdForegroundProperty =
            DependencyProperty.RegisterAttached(
                "KbdForeground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdForeground(DependencyObject element, Brush? value)
            => element.SetValue(KbdForegroundProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdForeground(DependencyObject element)
            => (Brush?)element.GetValue(KbdForegroundProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty IsManagedProperty =
            DependencyProperty.RegisterAttached(
                "IsManaged",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false, OnIsManagedChanged));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetIsManaged(DependencyObject element, bool value)
            => element.SetValue(IsManagedProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool GetIsManaged(DependencyObject element)
            => (bool)element.GetValue(IsManagedProperty);

        #endregion Internal Theme Sub-Tokens (Template Infrastructure)

    }
}
