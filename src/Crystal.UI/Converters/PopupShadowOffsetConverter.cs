using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public enum PopupOffsetAxis
    {
        Horizontal,
        Vertical
    }

    public sealed class PopupShadowOffsetConverter : IValueConverter
    {
        public static readonly PopupShadowOffsetConverter Horizontal = new() { Axis = PopupOffsetAxis.Horizontal };
        public static readonly PopupShadowOffsetConverter Vertical = new() { Axis = PopupOffsetAxis.Vertical };

        public PopupOffsetAxis Axis { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var extra = 0.0;
            if (parameter is double d)
            {
                extra = d;
            }
            else if (parameter is string s &&
                     double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            {
                extra = parsed;
            }

            if (value is not Thickness margin)
                return extra;

            var shadowInset = Axis == PopupOffsetAxis.Horizontal ? margin.Left : margin.Top;
            return -shadowInset + extra;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}