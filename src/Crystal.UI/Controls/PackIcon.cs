using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// How the glyph of a <c>PackIcon</c> is flipped.
    /// </summary>
    public enum PackIconFlipOrientation
    {
        /// <summary>
        /// The glyph is not flipped.
        /// </summary>
        None,
        /// <summary>
        /// The glyph is flipped horizontally (mirrored left to right).
        /// </summary>
        Horizontal,
        /// <summary>
        /// The glyph is flipped vertically (mirrored top to bottom).
        /// </summary>
        Vertical,
        /// <summary>
        /// The glyph is flipped both horizontally and vertically.
        /// </summary>
        Both
    }

    /// <summary>
    /// Control that draws a glyph of the bundled icon set, colored by <c>Foreground</c>.
    /// </summary>
    [TemplatePart(Name = PathPartName, Type = typeof(Path))]
    public partial class PackIcon : Control
    {
        /// <summary>
        /// Name of the template part that carries the glyph geometry.
        /// </summary>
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
 private bool _spinMotionAttached;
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