using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    /// <summary>Creates a copy of a solid colour brush with the opacity given by the converter parameter.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class BrushOpacityConverter : IValueConverter
    {
        /// <summary>
        /// Returns a new <c>SolidColorBrush</c> with the colour of the source brush and the opacity
        /// read from the converter parameter, or <c>null</c> when the value is not a solid colour brush, or <c>Binding.DoNothing</c> when the parameter is not a finite invariant number.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not SolidColorBrush brush)
                return null;

            // Invariant parameter (round-17 F17-I18N-01): the opacity is XAML-authored,
            // so "0.5" means one half in every culture (see MathConverter). A parameter
            // that is not a finite invariant number does nothing instead of throwing
            // or silently producing an invisible brush (round-18 F18-I18N-04).
            if (!TryParseOpacity(parameter, out var opacity))
                return Binding.DoNothing;

            return new SolidColorBrush(brush.Color)
            {
                Opacity = opacity
            };
        }

        private static bool TryParseOpacity(object? parameter, out double opacity)
            => FiniteDoubleParsing.TryParseFinite(parameter, CultureInfo.InvariantCulture, out opacity);

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}