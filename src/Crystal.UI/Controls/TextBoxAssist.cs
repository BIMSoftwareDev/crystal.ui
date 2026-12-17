using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum TextBoxState
    {
        None,
        Error,
        Warning,
        Success
    }

    public enum TextBoxSize
    {
        Xs,
        Sm,
        Md,
        Lg
    }

    public enum ResizeDirection
    {
        None,
        Horizontal,
        Vertical,
        Both
    }

    public static partial class TextBoxAssist
    {
        internal const string FieldRootPartName = "PART_FieldRoot";
        internal const string ResizeThumbPartName = "PART_ResizeThumb";

        public static readonly RoutedUICommand ClearCommand = new("Clear", nameof(ClearCommand), typeof(TextBoxAssist));

        static TextBoxAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(TextBox),
                new CommandBinding(ClearCommand, OnClearCommandExecuted, OnClearCommandCanExecute));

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