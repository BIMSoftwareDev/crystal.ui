using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Built-in expand indicator kind of <see cref="Expander"/>.
    /// </summary>
    public enum ExpanderToggleKind
    {
        /// <summary>Rotating chevron.</summary>
        Chevron = 0,

        /// <summary>Smooth Plus / Minus icon swap.</summary>
        PlusMinus = 1,

        /// <summary>No indicator.</summary>
        None = 2
    }

    /// <summary>
    /// Placement of the expand indicator in the horizontal header of <see cref="Expander"/>.
    /// </summary>
    public enum ExpanderTogglePlacement
    {
        /// <summary>Pinned to the right edge of the header (default).</summary>
        Right = 0,

        /// <summary>On the left, before the icon and the title (tree / property inspector style).</summary>
        Left = 1,

        /// <summary>Right after the title text.</summary>
        Inline = 2
    }

    /// <summary>
    /// Attached properties for appearance, header slots, animation and grouping of <see cref="Expander"/>.
    /// </summary>
    public static partial class ExpanderAssist
    {
        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly Thickness _defaultHorizontalHeaderPadding = new(12, 8, 12, 8);
        private static readonly Thickness _defaultVerticalHeaderPadding = new(8, 12, 8, 12);
        private static readonly Duration _defaultAnimationDuration = new(TimeSpan.FromMilliseconds(200));

        [ThreadStatic]
        private static Dictionary<string, List<WeakReference<Expander>>>? _accordionGroups;



    }
}