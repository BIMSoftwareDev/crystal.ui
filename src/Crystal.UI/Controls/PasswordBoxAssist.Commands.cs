using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties and helpers that extend a <c>PasswordBox</c> with reveal, clear and bindable password support.
    /// </summary>
    public static partial class PasswordBoxAssist
    {
        #region Commands & Focus Handling

        private static void OnClearCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is PasswordBox { IsEnabled: true } passwordBox && GetHasPassword(passwordBox);
        }

        private static void OnClearCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not PasswordBox { IsEnabled: true } passwordBox)
                return;

            if (GetIsPasswordRevealed(passwordBox) && FindRevealTextBox(passwordBox) is { } revealTextBox)
            {
                revealTextBox.Clear();
                BindingOperations.GetBindingExpression(passwordBox, BindablePasswordProperty)?.UpdateSource();
                revealTextBox.Focus();
            }
            else
            {
                passwordBox.Clear();
                BindingOperations.GetBindingExpression(passwordBox, BindablePasswordProperty)?.UpdateSource();
                passwordBox.Focus();
            }
        }

        private static void OnPasswordBoxGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox)
                return;

            var selectAll = TextBoxAssist.GetSelectAllOnFocus(passwordBox);

            if (GetIsPasswordRevealed(passwordBox) && FindRevealTextBox(passwordBox) is { } revealTextBox)
            {
                if (ReferenceEquals(e.NewFocus, passwordBox))
                {
                    revealTextBox.Focus();
                    if (selectAll)
                        revealTextBox.SelectAll();
                }
                else if (ReferenceEquals(e.NewFocus, revealTextBox) && selectAll)
                {
                    revealTextBox.SelectAll();
                }
            }
            else if (ReferenceEquals(e.NewFocus, passwordBox) && selectAll)
            {
                passwordBox.SelectAll();
            }
        }

        private static void OnPasswordBoxPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not PasswordBox passwordBox)
                return;

            var source = e.OriginalSource as DependencyObject;
            if (IsDescendantOfButtonOrThumb(source, passwordBox))
                return;

            var isRevealed = GetIsPasswordRevealed(passwordBox);
            var revealTextBox = isRevealed ? FindRevealTextBox(passwordBox) : null;

            // If text mode is on and the click landed on the padding/icons around PART_RevealTextBox — focus PART_RevealTextBox
            if (isRevealed && revealTextBox is not null && !IsDescendantOf(source, revealTextBox))
            {
                revealTextBox.Focus();
                e.Handled = true;
                return;
            }

            if (TextBoxAssist.GetSelectAllOnFocus(passwordBox) && !passwordBox.IsKeyboardFocusWithin)
            {
                if (revealTextBox is not null)
                    revealTextBox.Focus();
                else
                    passwordBox.Focus();

                e.Handled = true;
            }
        }

        #endregion Commands & Focus Handling
        #region Helpers

        private static TextBox? FindRevealTextBox(PasswordBox passwordBox)
            => passwordBox.Template?.FindName(RevealTextBoxPartName, passwordBox) as TextBox;

        private static bool IsBindablePasswordActive(PasswordBox passwordBox)
            => BindingOperations.IsDataBound(passwordBox, BindablePasswordProperty) ||
               passwordBox.ReadLocalValue(BindablePasswordProperty) != DependencyProperty.UnsetValue;

        private static void UpdateLengthMetadataFromSecurePassword(PasswordBox passwordBox)
        {
            using var secure = passwordBox.SecurePassword;
            UpdateLengthMetadata(passwordBox, secure.Length);
        }

        private static void UpdateLengthMetadata(PasswordBox passwordBox, int length)
        {
            SetPasswordLength(passwordBox, length);
            SetHasPassword(passwordBox, length > 0);
        }

        private static bool IsDescendantOfButtonOrThumb(DependencyObject? current, DependencyObject stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ButtonBase or Thumb)
                    return true;

                current = GetParent(current);
            }

            return false;
        }

        private static bool IsDescendantOf(DependencyObject? current, DependencyObject targetAncestor)
        {
            while (current is not null)
            {
                if (ReferenceEquals(current, targetAncestor))
                    return true;

                current = GetParent(current);
            }

            return false;
        }

        private static DependencyObject? GetParent(DependencyObject current)
            => current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);

        #endregion Helpers
    }
}
