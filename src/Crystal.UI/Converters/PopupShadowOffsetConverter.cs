using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Axis along which the shadow offset of a popup is computed.
    /// </summary>
    public enum PopupOffsetAxis
    {
        /// <summary>
        /// Horizontal axis; the left margin of the popup is used.
        /// </summary>
        Horizontal,
        /// <summary>
        /// Vertical axis; the top margin of the popup is used.
        /// </summary>
        Vertical
    }

    /// <summary>
    /// Converts the margin of a popup into a shadow offset along a chosen axis.
    /// </summary>
    public sealed class PopupShadowOffsetConverter : IValueConverter
    {
        /// <summary>
        /// Gets the shared converter that works along the horizontal axis.
        /// </summary>
        public static readonly PopupShadowOffsetConverter Horizontal = new() { Axis = PopupOffsetAxis.Horizontal };
        /// <summary>
        /// Gets the shared converter that works along the vertical axis.
        /// </summary>
        public static readonly PopupShadowOffsetConverter Vertical = new() { Axis = PopupOffsetAxis.Vertical };

        /// <summary>
        /// Gets or sets the axis along which the offset is computed.
        /// </summary>
        public PopupOffsetAxis Axis { get; set; }

        /// <summary>
        /// Returns the negated inset of the margin on the chosen axis, plus an optional numeric parameter.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var extra = 0.0;
            if (parameter is double d)
            {
                extra = d;
            }
            else if (parameter is string s &&
                     FiniteDoubleParsing.TryParseFiniteString(s, CultureInfo.InvariantCulture, out var parsed))
            {
                extra = parsed;
            }

            // Round-26 F26-CMP-01: a non-finite parameter (double.NaN/Infinity or a
            // parsed "NaN"/"Infinity" string) collapses to the neutral 0 instead of
            // propagating into the popup offset (the AddCornerRadiusConverter clamp
            // of F25-CMP-05, against 0 here rather than a default radius increment).
            if (!double.IsFinite(extra))
            {
                extra = 0.0;
            }

            if (value is not Thickness margin)
                return extra;

            var shadowInset = Axis == PopupOffsetAxis.Horizontal ? margin.Left : margin.Top;
            // A non-finite margin component collapses to a 0 inset instead of
            // propagating NaN/Infinity into the popup offset.
            if (!double.IsFinite(shadowInset))
            {
                shadowInset = 0.0;
            }

            var result = -shadowInset + extra;
            return double.IsFinite(result) ? result : 0.0;
        }

        /// <summary>
        /// Always does nothing; the conversion is one way only.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}