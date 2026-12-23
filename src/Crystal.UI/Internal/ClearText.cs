using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Crystal.UI.Internal
{
    /// <summary>
    /// Attached behavior that binds a clear routed command to a text input so the input can be emptied
    /// from a command, a key binding or a button.
    /// </summary>
    internal static class ClearText
    {
        /// <summary>The routed command that clears the value of the element it is executed on.</summary>
        public static readonly RoutedCommand ClearCommand = new();

        /// <summary>
        /// Identifies the <c>HandlesClearCommand</c> attached property that adds or removes the clear command
        /// binding on an element.
        /// </summary>
        public static readonly DependencyProperty HandlesClearCommandProperty
            = DependencyProperty.RegisterAttached("HandlesClearCommand",
                typeof(bool), typeof(ClearText), new PropertyMetadata(false, OnHandlesClearCommandChanged));

        /// <summary>Gets whether the element handles the <c>ClearCommand</c>.</summary>
        /// <param name="obj">The element whose attached property value is being read.</param>
        public static bool GetHandlesClearCommand(DependencyObject obj) => (bool)obj.GetValue(HandlesClearCommandProperty);

        /// <summary>Sets whether the element handles the <c>ClearCommand</c>, binding or unbinding the command.</summary>
        /// <param name="obj">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHandlesClearCommand(DependencyObject obj, bool value) => obj.SetValue(HandlesClearCommandProperty, value);

        private static void OnHandlesClearCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not UIElement element)
                return;

            if ((bool)e.NewValue)
            {
                element.CommandBindings.Add(new CommandBinding(ClearCommand, OnClearCommand));
            }
            else
            {
                for (var i = element.CommandBindings.Count - 1; i >= 0; i--)
                {
                    if (element.CommandBindings[i].Command == ClearCommand)
                    {
                        element.CommandBindings.RemoveAt(i);
                    }
                }
            }
        }

        private static void OnClearCommand(object sender, ExecutedRoutedEventArgs e)
        {
            switch (sender)
            {
                case DatePicker datePicker:
                    datePicker.SetCurrentValue(DatePicker.SelectedDateProperty, null);
                    break;

                case TextBox textBox:
                    textBox.SetCurrentValue(TextBox.TextProperty, null);
                    break;

                case ComboBox comboBox:
                    comboBox.SetCurrentValue(ComboBox.TextProperty, null);
                    comboBox.SetCurrentValue(Selector.SelectedItemProperty, null);
                    break;

                case PasswordBox passwordBox:
                    passwordBox.Password = null!;
                    break;
            }

            e.Handled = true;
        }
    }
}