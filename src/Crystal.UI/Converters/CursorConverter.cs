using System.Globalization;
using System.Windows.Data;
using System.Windows.Input;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Returns the incoming value when it is a <c>Cursor</c>, otherwise a fallback cursor.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public sealed class CursorConverter : IValueConverter
    {
        /// <summary>
        /// Gets or sets the cursor returned when the value is not a <c>Cursor</c>. Default is <c>Cursors.Arrow</c>.
        /// </summary>
        public Cursor FallbackCursor { get; set; } = Cursors.Arrow;

        /// <summary>
        /// Returns the value as a cursor, or <c>FallbackCursor</c> when the value is not a cursor.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value as Cursor ?? FallbackCursor;

        /// <summary>
        /// Not supported; the conversion is one way only.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}