using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    #region Lightweight Singleton Converters

    /// <summary>
    /// Converter that collapses its target when the value is <c>null</c> or an empty or
    /// whitespace-only string (round-27 F27-CMP-03: a whitespace-only slot shows no
    /// glyphs, so it collapses like the empty string instead of keeping its spacing) and shows it otherwise.
    /// </summary>
    public sealed class ObjectNotNullOrEmptyToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Shared instance of the converter.
        /// </summary>
        public static readonly ObjectNotNullOrEmptyToVisibilityConverter Instance = new();

        /// <summary>
        /// Returns <c>Collapsed</c> for <c>null</c> and for an empty or whitespace-only string, <c>Visible</c> for any other value.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null)
                return Visibility.Collapsed;

            if (value is string text && string.IsNullOrWhiteSpace(text))
                return Visibility.Collapsed;

            return Visibility.Visible;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>
    /// Converter that turns the vertical alignment of a content into the alignment of the element holding it.
    /// </summary>
    public sealed class ContentToElementVerticalAlignmentConverter : IValueConverter
    {
        /// <summary>
        /// Shared instance of the converter.
        /// </summary>
        public static readonly ContentToElementVerticalAlignmentConverter Instance = new();

        /// <summary>
        /// Returns the given alignment, or <c>Center</c> when it is <c>Stretch</c> or not an alignment.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is VerticalAlignment alignment && alignment != VerticalAlignment.Stretch
                ? alignment
                : VerticalAlignment.Center;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>
    /// Converter that grows every corner radius by an offset, so a child surface follows the rounded corners of its parent.
    /// </summary>
    public sealed class CornerRadiusOffsetConverter : IValueConverter
    {
        /// <summary>
        /// Shared instance of the converter.
        /// </summary>
        public static readonly CornerRadiusOffsetConverter Instance = new();

        /// <summary>
        /// Adds the offset (3 by default, or the parameter) to each corner and never goes below zero.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not CornerRadius radius)
                return new CornerRadius(0);

            var offset = 3.0;
            if (parameter is double d)
                offset = d;
            else if (parameter is string s && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                offset = parsed;

            return new CornerRadius(
                Math.Max(0, radius.TopLeft + offset),
                Math.Max(0, radius.TopRight + offset),
                Math.Max(0, radius.BottomRight + offset),
                Math.Max(0, radius.BottomLeft + offset));
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    /// <summary>
    /// Converter that formats the character counter of a text box: the current length, and the maximum when one is set.
    /// </summary>
    public sealed class TextBoxCharacterCounterConverter : IMultiValueConverter
    {
        /// <summary>
        /// Shared instance of the converter.
        /// </summary>
        public static readonly TextBoxCharacterCounterConverter Instance = new();

        /// <summary>
        /// Returns "length / maxLength" when a positive maximum is given, and the length alone otherwise.
        /// </summary>
        /// <param name="values">The values produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            var length = values.Length > 0
                ? values[0] switch
                {
                    string text => text.Length,
                    int count => count,
                    _ => 0
                }
                : 0;

            var maxLength = values.Length > 1 && values[1] is int max ? max : 0;

            return maxLength > 0
                ? string.Format(culture, CrystalStrings.TextBoxCharacterCounterFormat, length, maxLength)
                : length.ToString(culture);
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetTypes">The types to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>
    /// Converter that extracts the first validation error message of a text box.
    /// </summary>
    public sealed class FirstValidationErrorConverter : IMultiValueConverter
    {
        /// <summary>
        /// Shared instance of the converter.
        /// </summary>
        public static readonly FirstValidationErrorConverter Instance = new();

        /// <summary>
        /// Returns the content of the first error when validation is active and errors are present, <c>null</c> otherwise.
        /// </summary>
        /// <param name="values">The values produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object? Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] is not true)
                return null;

            return values[1] is IList<ValidationError> { Count: > 0 } errors
                ? errors[0].ErrorContent
                : null;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetTypes">The types to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    #endregion Lightweight Singleton Converters
}
