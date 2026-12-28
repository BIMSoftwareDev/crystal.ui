using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Attached behaviors of a <c>PasswordBox</c>: the clear command, the reveal button and the placeholder hint.</summary>
    public static partial class PasswordBoxAssist
    {
        internal const string RevealTextBoxPartName = "PART_RevealTextBox";

        private static readonly DependencyProperty IsSyncingProperty =
            DependencyProperty.RegisterAttached(
                "IsSyncing",
                typeof(bool),
                typeof(PasswordBoxAssist),
                new PropertyMetadata(false));

        static PasswordBoxAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(PasswordBox),
                new CommandBinding(
                    TextBoxAssist.ClearCommand,
                    OnClearCommandExecuted,
                    OnClearCommandCanExecute));

            ValidationErrorAnnouncer.RegisterPasswordBox();

            EventManager.RegisterClassHandler(
                typeof(PasswordBox),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnPasswordBoxLoaded));

            EventManager.RegisterClassHandler(
                typeof(PasswordBox),
                FrameworkElement.UnloadedEvent,
                new RoutedEventHandler(OnPasswordBoxUnloaded));

            EventManager.RegisterClassHandler(
                typeof(PasswordBox),
                PasswordBox.PasswordChangedEvent,
                new RoutedEventHandler(OnPasswordBoxPasswordChanged));

            EventManager.RegisterClassHandler(
                typeof(PasswordBox),
                TextBoxBase.TextChangedEvent,
                new TextChangedEventHandler(OnRevealTextBoxTextChanged));

            EventManager.RegisterClassHandler(
                typeof(PasswordBox),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnPasswordBoxGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(PasswordBox),
                UIElement.PreviewMouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnPasswordBoxPreviewMouseLeftButtonDown));
        }


    }
}