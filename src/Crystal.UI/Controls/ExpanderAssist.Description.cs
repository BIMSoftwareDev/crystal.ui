using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties for appearance, header slots, animation and grouping of an <c>Expander</c>;
    /// this part covers the description line under the header.
    /// </summary>
    public static partial class ExpanderAssist
    {
        #region Description

        private static readonly DependencyPropertyKey _hasDescriptionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasDescription",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>HasDescription</c> attached property.</summary>
        public static readonly DependencyProperty HasDescriptionProperty = _hasDescriptionPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasDescription</c> attached property for the specified element:
        /// <c>true</c> while a description is set.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        [Browsable(false)]
        public static bool GetHasDescription(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasDescriptionProperty);
        }

        /// <summary>Identifies the <c>Description</c> attached property.</summary>
        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, OnDescriptionChanged));

        /// <summary>Gets the value of the <c>Description</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static object? GetDescription(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(DescriptionProperty);
        }

        /// <summary>Sets the value of the <c>Description</c> attached property, the secondary line shown under the expander header.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDescription(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionProperty, value);
        }

        private static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasValue = e.NewValue switch
            {
                null => false,
                string s => !string.IsNullOrWhiteSpace(s),
                _ => true
            };
            d.SetValue(_hasDescriptionPropertyKey, BooleanBoxes.Box(hasValue));
        }

        /// <summary>Identifies the <c>DescriptionTemplate</c> attached property.</summary>
        public static readonly DependencyProperty DescriptionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionTemplate",
                typeof(DataTemplate),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>DescriptionTemplate</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DataTemplate? GetDescriptionTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(DescriptionTemplateProperty);
        }

        /// <summary>Sets the value of the <c>DescriptionTemplate</c> attached property, the template that renders the description.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDescriptionTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionTemplateProperty, value);
        }

        /// <summary>Identifies the <c>DescriptionStringFormat</c> attached property.</summary>
        public static readonly DependencyProperty DescriptionStringFormatProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionStringFormat",
                typeof(string),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>DescriptionStringFormat</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static string? GetDescriptionStringFormat(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(DescriptionStringFormatProperty);
        }

        /// <summary>Sets the value of the <c>DescriptionStringFormat</c> attached property, the format string applied to the description content.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDescriptionStringFormat(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>DescriptionForeground</c> attached property.</summary>
        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the value of the <c>DescriptionForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetDescriptionForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(DescriptionForegroundProperty);
        }

        /// <summary>Sets the value of the <c>DescriptionForeground</c> attached property, the brush the description text is painted with.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionForegroundProperty, value);
        }

        /// <summary>Identifies the <c>DescriptionFontSize</c> attached property.</summary>
        public static readonly DependencyProperty DescriptionFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionFontSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        /// <summary>Gets the value of the <c>DescriptionFontSize</c> attached property for the specified element; 12 by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetDescriptionFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(DescriptionFontSizeProperty);
        }

        /// <summary>Sets the value of the <c>DescriptionFontSize</c> attached property, the font size of the description text.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDescriptionFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionFontSizeProperty, value);
        }

        /// <summary>Identifies the <c>DescriptionMargin</c> attached property.</summary>
        public static readonly DependencyProperty DescriptionMarginProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 6, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the value of the <c>DescriptionMargin</c> attached property for the specified element; 6 pixels of top margin by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetDescriptionMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(DescriptionMarginProperty);
        }

        /// <summary>Sets the value of the <c>DescriptionMargin</c> attached property, the margin around the description text.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDescriptionMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionMarginProperty, value);
        }

        #endregion Description
    }
}
