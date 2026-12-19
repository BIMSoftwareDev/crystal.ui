using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that configure the toggle indicator and the expander button of an expander.</summary>
    public static partial class ExpanderAssist
    {
        #region Toggle Indicator

        /// <summary>Identifies the <c>ToggleKind</c> attached property.</summary>
        public static readonly DependencyProperty ToggleKindProperty =
            DependencyProperty.RegisterAttached(
                "ToggleKind",
                typeof(ExpanderToggleKind),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(ExpanderToggleKind.Chevron, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the value of the <c>ToggleKind</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ExpanderToggleKind GetToggleKind(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ExpanderToggleKind)element.GetValue(ToggleKindProperty);
        }

        /// <summary>Sets the value of the <c>ToggleKind</c> attached property, the shape of the indicator that toggles the expander; a chevron by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetToggleKind(DependencyObject element, ExpanderToggleKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleKindProperty, value);
        }

        /// <summary>Identifies the <c>TogglePlacement</c> attached property.</summary>
        public static readonly DependencyProperty TogglePlacementProperty =
            DependencyProperty.RegisterAttached(
                "TogglePlacement",
                typeof(ExpanderTogglePlacement),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(ExpanderTogglePlacement.Right, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the value of the <c>TogglePlacement</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ExpanderTogglePlacement GetTogglePlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ExpanderTogglePlacement)element.GetValue(TogglePlacementProperty);
        }

        /// <summary>Sets the value of the <c>TogglePlacement</c> attached property, the side of the header the toggle indicator is placed at; on the right by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTogglePlacement(DependencyObject element, ExpanderTogglePlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TogglePlacementProperty, value);
        }

        /// <summary>Identifies the <c>ToggleForeground</c> attached property.</summary>
        public static readonly DependencyProperty ToggleForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ToggleForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the value of the <c>ToggleForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetToggleForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ToggleForegroundProperty);
        }

        /// <summary>Sets the value of the <c>ToggleForeground</c> attached property, the brush of the toggle indicator.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetToggleForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleForegroundProperty, value);
        }

        /// <summary>Identifies the <c>ToggleSize</c> attached property.</summary>
        public static readonly DependencyProperty ToggleSizeProperty =
            DependencyProperty.RegisterAttached(
                "ToggleSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        /// <summary>Gets the value of the <c>ToggleSize</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static double GetToggleSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ToggleSizeProperty);
        }

        /// <summary>Sets the value of the <c>ToggleSize</c> attached property, the size of the toggle indicator.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the read only <c>HasExpanderButtonContent</c> attached property.</summary>
        public static readonly DependencyProperty HasExpanderButtonContentProperty =
            _hasExpanderButtonContentPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the expander has custom expander button content, that is whether <c>ExpanderButtonContent</c> is set.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasExpanderButtonContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasExpanderButtonContentProperty);
        }

        /// <summary>Identifies the <c>ExpanderButtonContent</c> attached property.</summary>
        public static readonly DependencyProperty ExpanderButtonContentProperty =
            DependencyProperty.RegisterAttached(
                "ExpanderButtonContent",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasExpanderButtonContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the value of the <c>ExpanderButtonContent</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetExpanderButtonContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(ExpanderButtonContentProperty);
        }

        /// <summary>Sets the value of the <c>ExpanderButtonContent</c> attached property, the content shown inside the expander button.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the read only <c>HasToggleButtonStyle</c> attached property.</summary>
        public static readonly DependencyProperty HasToggleButtonStyleProperty =
            _hasToggleButtonStylePropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the expander has a custom toggle button style, that is whether <c>ToggleButtonStyle</c> is set.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasToggleButtonStyle(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasToggleButtonStyleProperty);
        }

        /// <summary>Identifies the <c>ToggleButtonStyle</c> attached property.</summary>
        public static readonly DependencyProperty ToggleButtonStyleProperty =
            DependencyProperty.RegisterAttached(
                "ToggleButtonStyle",
                typeof(Style),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasToggleButtonStylePropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the value of the <c>ToggleButtonStyle</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Style? GetToggleButtonStyle(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Style?)element.GetValue(ToggleButtonStyleProperty);
        }

        /// <summary>Sets the value of the <c>ToggleButtonStyle</c> attached property, the style applied to the button that toggles the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetToggleButtonStyle(DependencyObject element, Style? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleButtonStyleProperty, value);
        }

        #endregion Toggle Indicator
    }
}
