using System.Globalization;
using Crystal.UI.Converters;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Size of a <c>CheckBox</c>.
    /// </summary>
    public enum CheckBoxSize
    {
        /// <summary>
        /// Small size.
        /// </summary>
        Sm,
        /// <summary>
        /// Medium (default) size.
        /// </summary>
        Md,
        /// <summary>
        /// Large size.
        /// </summary>
        Lg
    }

    /// <summary>
    /// Side of the check box indicator on which the content is placed.
    /// </summary>
    public enum CheckBoxContentPlacement
    {
        /// <summary>
        /// Content is placed to the right of the indicator.
        /// </summary>
        Right,
        /// <summary>
        /// Content is placed to the left of the indicator.
        /// </summary>
        Left
    }

    /// <summary>
    /// Attached properties and converters that customize the size, geometry and brushes of <c>CheckBox</c> and its switch variant.
    /// </summary>
    public static partial class CheckBoxAssist
    {
        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        static CheckBoxAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(CheckBox),
                UIElement.PreviewMouseDownEvent,
                new MouseButtonEventHandler(OnCheckBoxPreviewMouseDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(CheckBox),
                UIElement.PreviewKeyDownEvent,
                new KeyEventHandler(OnCheckBoxPreviewKeyDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(CheckBox),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnCheckBoxGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(CheckBox),
                UIElement.LostKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnCheckBoxLostKeyboardFocus));
        }

        /// <summary>
        /// Converter that adds the focus ring offset to a corner radius, so the focus visual follows the rounded indicator.
        /// </summary>
        public static IValueConverter FocusRingRadiusConverter { get; } = new AddCornerRadiusConverter();
        /// <summary>
        /// Converter that halves a size, turning it into the corner radius of a circle.
        /// </summary>
        public static IValueConverter HalfRadiusConverter { get; } = HalfToCornerRadiusConverter.Instance;
        /// <summary>
        /// Multi-value converter that computes the horizontal offset of the switch thumb from its progress and the track width.
        /// </summary>
        public static IMultiValueConverter ThumbOffsetConverter { get; } = new SwitchThumbOffsetMultiConverter();


    }
}