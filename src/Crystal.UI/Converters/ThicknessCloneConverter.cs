using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that copies selected edges of a thickness into a new one, replacing the other edges with a fixed value or offsetting them.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class ThicknessCloneConverter : IValueConverter
    {
        /// <summary>
        /// Edges copied from the source thickness. All edges by default.
        /// </summary>
        public ThicknessEdges CloneEdges { get; set; } = ThicknessEdges.All;

        /// <summary>
        /// Value given to an edge that is not cloned.
        /// </summary>
        public double NonClonedEdgeValue { get; set; }
        /// <summary>
        /// Fixed thickness of the left edge; 0 means the edge comes from the source thickness.
        /// </summary>
        public double FixedLeft { get; set; }
        /// <summary>
        /// Fixed thickness of the top edge; 0 means the edge comes from the source thickness.
        /// </summary>
        public double FixedTop { get; set; }
        /// <summary>
        /// Fixed thickness of the right edge; 0 means the edge comes from the source thickness.
        /// </summary>
        public double FixedRight { get; set; }
        /// <summary>
        /// Fixed thickness of the bottom edge; 0 means the edge comes from the source thickness.
        /// </summary>
        public double FixedBottom { get; set; }
        /// <summary>
        /// Offset added to the left edge of the result.
        /// </summary>
        public double AdditionalOffsetLeft { get; set; }
        /// <summary>
        /// Offset added to the top edge of the result.
        /// </summary>
        public double AdditionalOffsetTop { get; set; }
        /// <summary>
        /// Offset added to the right edge of the result.
        /// </summary>
        public double AdditionalOffsetRight { get; set; }
        /// <summary>
        /// Offset added to the bottom edge of the result.
        /// </summary>
        public double AdditionalOffsetBottom { get; set; }

        /// <summary>
        /// Builds a thickness from the cloned edges of the value, the fixed edges and the offsets; returns the unset value when the input is not a thickness.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not Thickness thickness)
                return DependencyProperty.UnsetValue;

            var left = FixedLeft == 0 ? (CloneEdges.HasFlag(ThicknessEdges.Left) ? thickness.Left : NonClonedEdgeValue) + AdditionalOffsetLeft : 0;
            var top = FixedTop == 0 ? (CloneEdges.HasFlag(ThicknessEdges.Top) ? thickness.Top : NonClonedEdgeValue) + AdditionalOffsetTop : 0;
            var right = FixedRight == 0 ? (CloneEdges.HasFlag(ThicknessEdges.Right) ? thickness.Right : NonClonedEdgeValue) + AdditionalOffsetRight : 0;
            var bottom = FixedBottom == 0 ? (CloneEdges.HasFlag(ThicknessEdges.Bottom) ? thickness.Bottom : NonClonedEdgeValue) + AdditionalOffsetBottom : 0;

            return new Thickness(left, top, right, bottom);
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Edges of a thickness, as flags so several of them can be cloned at once.
    /// </summary>
    [Flags]
    public enum ThicknessEdges
    {
        /// <summary>
        /// No edge.
        /// </summary>
        None = 0,
        /// <summary>
        /// The left edge.
        /// </summary>
        Left = 1,
        /// <summary>
        /// The top edge.
        /// </summary>
        Top = 2,
        /// <summary>
        /// The right edge.
        /// </summary>
        Right = 4,
        /// <summary>
        /// The bottom edge.
        /// </summary>
        Bottom = 8,
        /// <summary>
        /// All four edges.
        /// </summary>
        All = Left | Top | Right | Bottom
    }
}