using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    public class HintProxyFabricConverter : IValueConverter
    {
        private static readonly Lazy<HintProxyFabricConverter> _instance = new();

        public static HintProxyFabricConverter Instance => _instance.Value;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => HintProxyFabric.Get(value as Control);

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}