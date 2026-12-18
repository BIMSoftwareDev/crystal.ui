using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties for the header, icon, action and validation of a <c>GroupBox</c> group: validation callbacks of its value ranges.</summary>
    public static partial class GroupBoxAssist
    {
        #region Validation Callbacks

        private static bool IsValidUniformCornerRadius(object value)
        {
            var r = (double)value;
            return !double.IsNaN(r) && !double.IsInfinity(r) && r >= 0.0;
        }

        private static bool IsValidCornerRadiusStruct(object value)
        {
            var cr = (CornerRadius)value;
            return IsValidUniformCornerRadius(cr.TopLeft)
                && IsValidUniformCornerRadius(cr.TopRight)
                && IsValidUniformCornerRadius(cr.BottomRight)
                && IsValidUniformCornerRadius(cr.BottomLeft);
        }

        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static bool IsValidFontSize(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v > 0.0;
        }

        #endregion Validation Callbacks
    }
}
