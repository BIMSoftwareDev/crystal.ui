using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties of a <c>GroupBox</c> that hold the description shown under its header.</summary>
    public static partial class GroupBoxAssist
    {
        #region Description

        private static readonly DependencyPropertyKey HasDescriptionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasDescription",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        /// <summary>Identifies the attached read-only property that says whether a description is set.</summary>
        public static readonly DependencyProperty HasDescriptionProperty =
            HasDescriptionPropertyKey.DependencyProperty;

        /// <summary>Gets whether a description is set for the group box.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasDescription(DependencyObject element)
            => (bool)element.GetValue(HasDescriptionProperty);

        private static void SetHasDescription(DependencyObject element, bool value)
            => element.SetValue(HasDescriptionPropertyKey, value);

        /// <summary>Identifies the attached property that holds the description shown under the group box header.</summary>
        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(object),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, OnDescriptionChanged));

        /// <summary>Gets the description of the group box.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetDescription(DependencyObject element)
            => element.GetValue(DescriptionProperty);

        /// <summary>Sets the description of the group box; a non-empty value also sets the has description flag.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescription(DependencyObject element, object? value)
            => element.SetValue(DescriptionProperty, value);

        private static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasValue = e.NewValue switch
            {
                null => false,
                string s => !string.IsNullOrWhiteSpace(s),
                _ => true
            };
            SetHasDescription(d, hasValue);
        }

        /// <summary>Identifies the attached property that holds the template used to present the description.</summary>
        public static readonly DependencyProperty DescriptionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionTemplate",
                typeof(DataTemplate),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the template used to present the description.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetDescriptionTemplate(DependencyObject element)
            => (DataTemplate?)element.GetValue(DescriptionTemplateProperty);

        /// <summary>Sets the template used to present the description.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescriptionTemplate(DependencyObject element, DataTemplate? value)
            => element.SetValue(DescriptionTemplateProperty, value);

        /// <summary>Identifies the attached property that holds the string format applied to the description.</summary>
        public static readonly DependencyProperty DescriptionStringFormatProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionStringFormat",
                typeof(string),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the string format applied to the description.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetDescriptionStringFormat(DependencyObject element)
            => (string?)element.GetValue(DescriptionStringFormatProperty);

        /// <summary>Sets the string format applied to the description.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescriptionStringFormat(DependencyObject element, string? value)
            => element.SetValue(DescriptionStringFormatProperty, value);

        /// <summary>Identifies the attached property that holds the brush of the description text.</summary>
        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the brush of the description text.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetDescriptionForeground(DependencyObject element)
            => (Brush?)element.GetValue(DescriptionForegroundProperty);

        /// <summary>Sets the brush of the description text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
            => element.SetValue(DescriptionForegroundProperty, value);

        /// <summary>Identifies the attached property that holds the font size of the description text; 12 by default.</summary>
        public static readonly DependencyProperty DescriptionFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionFontSize",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        /// <summary>Gets the font size of the description text.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetDescriptionFontSize(DependencyObject element)
            => (double)element.GetValue(DescriptionFontSizeProperty);

        /// <summary>Sets the font size of the description text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescriptionFontSize(DependencyObject element, double value)
            => element.SetValue(DescriptionFontSizeProperty, value);

        /// <summary>Identifies the attached property that holds the margin around the description text.</summary>
        public static readonly DependencyProperty DescriptionMarginProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 4, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the margin around the description text.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetDescriptionMargin(DependencyObject element)
            => (Thickness)element.GetValue(DescriptionMarginProperty);

        /// <summary>Sets the margin around the description text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescriptionMargin(DependencyObject element, Thickness value)
            => element.SetValue(DescriptionMarginProperty, value);

        #endregion Description
    }
}
