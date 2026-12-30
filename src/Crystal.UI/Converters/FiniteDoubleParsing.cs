using System;
using System.Globalization;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Finite-number parsing shared by the numeric converters (round-19 F19-QA-07): pure
    /// object/string-to-double logic with no WPF types, so the plain-net10.0 LogicTests can
    /// link this file directly while the WPF-typed converters stay in Crystal.UI.Tests.
    /// </summary>
    internal static class FiniteDoubleParsing
    {
        /// <summary>Parses a value (string in the given culture, anything else via
        /// <see cref="Convert.ToDouble(object, IFormatProvider)"/>) and reports whether the
        /// result is a finite number. Null, unparsable, overflowing and non-finite inputs
        /// report <c>false</c> instead of throwing (round-18 F18-I18N-04).</summary>
        /// <param name="value">The value to parse.</param>
        /// <param name="culture">The culture for string parsing and conversion.</param>
        /// <param name="result">The parsed finite value, or 0 when parsing fails.</param>
        /// <returns>Whether the value parsed as a finite number.</returns>
        public static bool TryParseFinite(object? value, CultureInfo culture, out double result)
        {
            result = 0.0;
            if (value is null)
            {
                return false;
            }

            if (value is string text)
            {
                return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result)
                       && IsFinite(result);
            }

            try
            {
                result = Convert.ToDouble(value, culture);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is InvalidOperationException || ex is ArgumentException)
            {
                return false;
            }

            return IsFinite(result);
        }

        /// <summary>Parses a string in the given culture and reports whether the result is finite.</summary>
        /// <param name="text">The text to parse.</param>
        /// <param name="culture">The culture to parse with.</param>
        /// <param name="result">The parsed finite value, or 0 when parsing fails.</param>
        /// <returns>Whether the text parsed as a finite number.</returns>
        public static bool TryParseFiniteString(string text, CultureInfo culture, out double result)
            => double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result)
               && IsFinite(result);

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
    }
}
