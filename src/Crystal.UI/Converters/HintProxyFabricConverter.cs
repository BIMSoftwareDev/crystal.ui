using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that resolves the hint proxy fabric of a control, used to bind the placeholder of a field.</summary>
    public class HintProxyFabricConverter : IValueConverter
    {
        private static readonly Lazy<HintProxyFabricConverter> _instance = new();

        /// <summary>Shared instance of the converter for use from XAML.</summary>
        public static HintProxyFabricConverter Instance => _instance.Value;

        /// <summary>Returns the hint proxy fabric of the bound control, or <c>null</c> when the value is not a control.</summary>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => HintProxyFabric.Get(value as Control);

        /// <summary>Not supported: returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}