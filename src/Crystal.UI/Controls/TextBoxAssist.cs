using System.Globalization;
using Crystal.UI.Localization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Validation state of an extended text box, which sets the color of its border and the glyph in the trailing slot.
    /// </summary>
    public enum TextBoxState
    {
        /// <summary>
        /// Neutral state without a validation accent.
        /// </summary>
        None,
        /// <summary>
        /// Error state with the destructive accent.
        /// </summary>
        Error,
        /// <summary>
        /// Warning state with the warning accent.
        /// </summary>
        Warning,
        /// <summary>
        /// Success state with the success accent.
        /// </summary>
        Success
    }

    /// <summary>
    /// Size of an extended text box: its height, padding and font size.
    /// </summary>
    public enum TextBoxSize
    {
        /// <summary>
        /// Extra small size.
        /// </summary>
        Xs,
        /// <summary>
        /// Small size.
        /// </summary>
        Sm,
        /// <summary>
        /// Default (medium) size.
        /// </summary>
        Md,
        /// <summary>
        /// Large size.
        /// </summary>
        Lg
    }

    /// <summary>
    /// Direction an extended text box can be resized in with its resize grip.
    /// </summary>
    public enum ResizeDirection
    {
        /// <summary>
        /// The text box cannot be resized.
        /// </summary>
        None,
        /// <summary>
        /// The text box is resized horizontally.
        /// </summary>
        Horizontal,
        /// <summary>
        /// The text box is resized vertically.
        /// </summary>
        Vertical,
        /// <summary>
        /// The text box is resized both horizontally and vertically.
        /// </summary>
        Both
    }

    /// <summary>
    /// Attached properties and helpers that extend a <c>TextBox</c> with a label, clear and reveal buttons, a validation state, a character counter and resizing.
    /// </summary>
    public static partial class TextBoxAssist
    {
        internal const string FieldRootPartName = "PART_FieldRoot";
        internal const string ResizeThumbPartName = "PART_ResizeThumb";

        /// <summary>
        /// Command that clears the text of the text box it is invoked on. Its text is read
        /// from <see cref="CrystalStrings"/> at first use: set the culture before touching
        /// the command.
        /// </summary>
        public static readonly RoutedUICommand ClearCommand = new(CrystalStrings.ControlClear, nameof(ClearCommand), typeof(TextBoxAssist));

        static TextBoxAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(TextBox),
                new CommandBinding(ClearCommand, OnClearCommandExecuted, OnClearCommandCanExecute));

            ValidationErrorAnnouncer.RegisterTextBox();

            EventManager.RegisterClassHandler(
                typeof(TextBox),
                Thumb.DragDeltaEvent,
                new DragDeltaEventHandler(OnResizeThumbDragDelta));

            EventManager.RegisterClassHandler(
                typeof(TextBox),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnTextBoxGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(TextBox),
                UIElement.PreviewMouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnTextBoxPreviewMouseLeftButtonDown));
        }

    }

}
