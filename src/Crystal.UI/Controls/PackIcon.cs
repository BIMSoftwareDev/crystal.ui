using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    public enum PackIconFlipOrientation
    {
        None,
        Horizontal,
        Vertical,
        Both
    }

    [TemplatePart(Name = PathPartName, Type = typeof(Path))]
    public partial class PackIcon : Control
    {
        public const string PathPartName = "PART_Path";

        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private Path? _pathElement;
        private ScaleTransform? _flipTransform;
        private RotateTransform? _rotateTransform;
        private RotateTransform? _spinTransform;
        private bool _spinEventsAttached;
        private bool _isSpinning;

        static PackIcon()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PackIcon),
                new FrameworkPropertyMetadata(typeof(PackIcon)));

            FocusableProperty.OverrideMetadata(
                typeof(PackIcon),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
        }

    }

}