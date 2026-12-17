using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class ExpanderAssist
    {
        #region Toggle Indicator

        public static readonly DependencyProperty ToggleKindProperty =
            DependencyProperty.RegisterAttached(
                "ToggleKind",
                typeof(ExpanderToggleKind),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(ExpanderToggleKind.Chevron, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static ExpanderToggleKind GetToggleKind(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ExpanderToggleKind)element.GetValue(ToggleKindProperty);
        }

        public static void SetToggleKind(DependencyObject element, ExpanderToggleKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleKindProperty, value);
        }

        public static readonly DependencyProperty TogglePlacementProperty =
            DependencyProperty.RegisterAttached(
                "TogglePlacement",
                typeof(ExpanderTogglePlacement),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(ExpanderTogglePlacement.Right, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static ExpanderTogglePlacement GetTogglePlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ExpanderTogglePlacement)element.GetValue(TogglePlacementProperty);
        }

        public static void SetTogglePlacement(DependencyObject element, ExpanderTogglePlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TogglePlacementProperty, value);
        }

        public static readonly DependencyProperty ToggleForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ToggleForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetToggleForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ToggleForegroundProperty);
        }

        public static void SetToggleForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleForegroundProperty, value);
        }

        public static readonly DependencyProperty ToggleSizeProperty =
            DependencyProperty.RegisterAttached(
                "ToggleSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetToggleSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ToggleSizeProperty);
        }

        public static void SetToggleSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleSizeProperty, value);
        }

        private static readonly DependencyPropertyKey _hasExpanderButtonContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasExpanderButtonContent",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasExpanderButtonContentProperty =
            _hasExpanderButtonContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasExpanderButtonContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasExpanderButtonContentProperty);
        }

        public static readonly DependencyProperty ExpanderButtonContentProperty =
            DependencyProperty.RegisterAttached(
                "ExpanderButtonContent",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasExpanderButtonContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetExpanderButtonContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(ExpanderButtonContentProperty);
        }

        public static void SetExpanderButtonContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ExpanderButtonContentProperty, value);
        }

        private static readonly DependencyPropertyKey _hasToggleButtonStylePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasToggleButtonStyle",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasToggleButtonStyleProperty =
            _hasToggleButtonStylePropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasToggleButtonStyle(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasToggleButtonStyleProperty);
        }

        public static readonly DependencyProperty ToggleButtonStyleProperty =
            DependencyProperty.RegisterAttached(
                "ToggleButtonStyle",
                typeof(Style),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasToggleButtonStylePropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static Style? GetToggleButtonStyle(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Style?)element.GetValue(ToggleButtonStyleProperty);
        }

        public static void SetToggleButtonStyle(DependencyObject element, Style? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleButtonStyleProperty, value);
        }

        #endregion Toggle Indicator
    }
}
