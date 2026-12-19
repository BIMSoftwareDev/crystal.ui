using System.ComponentModel;
using System.Globalization;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Type converter that turns a string written in XAML into a <c>SnackbarMessage</c> whose content is that string.
    /// </summary>
    public class SnackbarMessageTypeConverter : TypeConverter
    {
        /// <summary>Returns <c>true</c> for strings in addition to the source types the base converter accepts.</summary>
        /// <param name="context">The type descriptor context of the conversion.</param>
        /// <param name="sourceType">The type to convert from.</param>
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        /// <summary>Wraps a string into a <c>SnackbarMessage</c> with that string as its content; other values go to the base converter.</summary>
        /// <param name="context">The type descriptor context of the conversion.</param>
        /// <param name="culture">The culture to use for the conversion.</param>
        /// <param name="value">The value to convert.</param>
        public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object? value)
        {
            if (value is string s)
            {
                return new SnackbarMessage
                {
                    Content = s
                };
            }

            return base.ConvertFrom(context, culture, value!);
        }
    }
}