using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum CheckBoxSize
    {
        Sm,
        Md,
        Lg
    }

    public enum CheckBoxContentPlacement
    {
        Right,
        Left
    }

    public static partial class CheckBoxAssist
    {
        public static IValueConverter FocusRingRadiusConverter { get; } = new AddCornerRadiusConverter();
        public static IValueConverter HalfRadiusConverter { get; } = new HalfToCornerRadiusConverter();
        public static IMultiValueConverter ThumbOffsetConverter { get; } = new SwitchThumbOffsetMultiConverter();


    }
}