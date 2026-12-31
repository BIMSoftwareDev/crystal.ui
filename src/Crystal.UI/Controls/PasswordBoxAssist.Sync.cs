using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>PasswordBoxAssist part that keeps the password of the box in sync with the bindable attached property.</summary>
    public static partial class PasswordBoxAssist
    {
        #region Sync & Event Logic

        private static void OnBindablePasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not PasswordBox passwordBox || (bool)passwordBox.GetValue(IsSyncingProperty))
                return;

            var newPassword = e.NewValue as string ?? string.Empty;

            passwordBox.SetValue(IsSyncingProperty, true);
            try
            {
                if (passwordBox.Password != newPassword)
                {
                    passwordBox.Password = newPassword;
                }

                if (GetIsPasswordRevealed(passwordBox) &&
                    FindRevealTextBox(passwordBox) is { } revealTextBox &&
                    revealTextBox.Text != newPassword)
                {
                    revealTextBox.Text = newPassword;
                }

                UpdateLengthMetadata(passwordBox, newPassword.Length);
            }
            finally
            {
                passwordBox.SetValue(IsSyncingProperty, false);
            }
        }

        private static void OnIsPasswordRevealedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not PasswordBox passwordBox)
                return;

            passwordBox.ApplyTemplate();
            if (FindRevealTextBox(passwordBox) is not { } revealTextBox)
                return;

            var isRevealed = (bool)e.NewValue;
            var hadFocus = passwordBox.IsKeyboardFocusWithin;

            passwordBox.SetValue(IsSyncingProperty, true);
            try
            {
                if (isRevealed)
                {
                    revealTextBox.Text = passwordBox.Password;
                }
                else
                {
                    // Wipe the revealed password when hiding
                    revealTextBox.Clear();
                }
            }
            finally
            {
                passwordBox.SetValue(IsSyncingProperty, false);
            }

            if (hadFocus)
            {
                if (isRevealed)
                {
                    revealTextBox.Dispatcher.BeginInvoke(
                        DispatcherPriority.Input,
                        new Action(() =>
                        {
                            // Round-25 F25-CMP-02: recheck on dispatch, mirroring the
                            // DrawerHost restore pattern; an unload or hide between the
                            // toggle and this queued action must not steal focus back.
                            if (!revealTextBox.IsLoaded || !revealTextBox.IsVisible)
                            {
                                return;
                            }

                            revealTextBox.Focus();
                            revealTextBox.CaretIndex = revealTextBox.Text.Length;
                        }));
                }
                else
                {
                    passwordBox.Focus();
                }
            }
        }

        private static void OnPasswordBoxLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox)
                return;

            // If BindablePassword is set in the ViewModel before load, sync it into the PasswordBox
            if (IsBindablePasswordActive(passwordBox))
            {
                var boundPassword = GetBindablePassword(passwordBox) ?? string.Empty;
                if (!string.IsNullOrEmpty(boundPassword) && passwordBox.Password != boundPassword)
                {
                    passwordBox.SetValue(IsSyncingProperty, true);
                    try
                    {
                        passwordBox.Password = boundPassword;
                        if (GetIsPasswordRevealed(passwordBox) && FindRevealTextBox(passwordBox) is { } revealTextBox)
                        {
                            revealTextBox.Text = boundPassword;
                        }
                    }
                    finally
                    {
                        passwordBox.SetValue(IsSyncingProperty, false);
                    }
                }
            }

            UpdateLengthMetadataFromSecurePassword(passwordBox);
        }

        private static void OnPasswordBoxUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox && GetIsPasswordRevealed(passwordBox))
            {
                passwordBox.SetCurrentValue(IsPasswordRevealedProperty, false);
            }
        }

        private static void OnPasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox)
                return;

            UpdateLengthMetadataFromSecurePassword(passwordBox);

            if ((bool)passwordBox.GetValue(IsSyncingProperty))
                return;

            passwordBox.SetValue(IsSyncingProperty, true);
            try
            {
                var isRevealed = GetIsPasswordRevealed(passwordBox);
                var hasBindable = IsBindablePasswordActive(passwordBox);

                if (isRevealed || hasBindable)
                {
                    var currentPassword = passwordBox.Password;

                    if (isRevealed &&
                        FindRevealTextBox(passwordBox) is { } revealTextBox &&
                        revealTextBox.Text != currentPassword)
                    {
                        revealTextBox.Text = currentPassword;
                    }

                    if (hasBindable)
                    {
                        passwordBox.SetCurrentValue(BindablePasswordProperty, currentPassword);
                    }
                }
            }
            finally
            {
                passwordBox.SetValue(IsSyncingProperty, false);
            }
        }

        private static void OnRevealTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox || (bool)passwordBox.GetValue(IsSyncingProperty))
                return;

            if (e.OriginalSource is not TextBox revealTextBox ||
                !ReferenceEquals(revealTextBox.TemplatedParent, passwordBox))
            {
                return;
            }

            var currentText = revealTextBox.Text;

            passwordBox.SetValue(IsSyncingProperty, true);
            try
            {
                passwordBox.Password = currentText;
                UpdateLengthMetadata(passwordBox, currentText.Length);

                if (IsBindablePasswordActive(passwordBox))
                {
                    passwordBox.SetCurrentValue(BindablePasswordProperty, currentText);
                }
            }
            finally
            {
                passwordBox.SetValue(IsSyncingProperty, false);
            }
        }

        #endregion Sync & Event Logic
    }
}
