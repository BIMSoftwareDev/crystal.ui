using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that resolves the hint proxy fabric of a control, used to bind the placeholder of a field.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class HintProxyFabricConverter : IValueConverter
    {
        private static readonly Lazy<HintProxyFabricConverter> _instance = new();

        /// <summary>Shared instance of the converter for use from XAML.</summary>
        public static HintProxyFabricConverter Instance => _instance.Value;

        /// <summary>Returns the hint proxy fabric of the bound control, or <c>null</c> when the value is not a control.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => HintProxyFabric.Get(value as Control);

        /// <summary>Not supported: returns <c>Binding.DoNothing</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}