using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    #region Lightweight Singleton Converters

    public sealed class ObjectNotNullOrEmptyToVisibilityConverter : IValueConverter
    {
        public static readonly ObjectNotNullOrEmptyToVisibilityConverter Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null)
                return Visibility.Collapsed;

            if (value is string text && string.IsNullOrEmpty(text))
                return Visibility.Collapsed;

            return Visibility.Visible;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    public sealed class ContentToElementVerticalAlignmentConverter : IValueConverter
    {
        public static readonly ContentToElementVerticalAlignmentConverter Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is VerticalAlignment alignment && alignment != VerticalAlignment.Stretch
                ? alignment
                : VerticalAlignment.Center;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    public sealed class CornerRadiusOffsetConverter : IValueConverter
    {
        public static readonly CornerRadiusOffsetConverter Instance = new();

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

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    public sealed class TextBoxCharacterCounterConverter : IMultiValueConverter
    {
        public static readonly TextBoxCharacterCounterConverter Instance = new();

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
                ? $"{length} / {maxLength}"
                : length.ToString(CultureInfo.InvariantCulture);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    public sealed class FirstValidationErrorConverter : IMultiValueConverter
    {
        public static readonly FirstValidationErrorConverter Instance = new();

        public object? Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] is not true)
                return null;

            return values[1] is IList<ValidationError> { Count: > 0 } errors
                ? errors[0].ErrorContent
                : null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    #endregion Lightweight Singleton Converters
}
