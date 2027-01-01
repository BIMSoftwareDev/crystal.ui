using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// String-guard for helper-text propagation (round-26 F26-A11Y-02): the input
    /// assists type HelperText as <c>object</c> so element content can be shown, but
    /// AutomationProperties.HelpText is a string - only text helper content becomes
    /// the assistive description; element content yields
    /// <see cref="DependencyProperty.UnsetValue"/> (no description) instead of a
    /// ToString() type name leaking to screen readers. Whitespace-only strings
    /// yield <see cref="DependencyProperty.UnsetValue"/> too: they carry no
    /// description text, matching the string assists (round-27 F27-CMP-03).
    /// </summary>
    internal sealed class HelperTextToHelpTextConverter : IValueConverter
    {
        /// <summary>Shared instance of the converter.</summary>
        public static readonly HelperTextToHelpTextConverter Instance = new();

        /// <summary>Returns the helper text when it is a string, otherwise no value.</summary>
        /// <param name="value">The helper-text value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is string text && !string.IsNullOrWhiteSpace(text) ? text : DependencyProperty.UnsetValue;

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
