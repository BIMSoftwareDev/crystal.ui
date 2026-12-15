using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public static class PasswordBoxAssist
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

        #region Reveal Password ("Глазик")

        public static readonly DependencyProperty CanRevealPasswordProperty =
            DependencyProperty.RegisterAttached(
                "CanRevealPassword",
                typeof(bool),
                typeof(PasswordBoxAssist),
                new PropertyMetadata(true));

        public static void SetCanRevealPassword(DependencyObject element, bool value)
            => element.SetValue(CanRevealPasswordProperty, value);

        public static bool GetCanRevealPassword(DependencyObject element)
            => (bool)element.GetValue(CanRevealPasswordProperty);

        public static readonly DependencyProperty IsPasswordRevealedProperty =
            DependencyProperty.RegisterAttached(
                "IsPasswordRevealed",
                typeof(bool),
                typeof(PasswordBoxAssist),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsPasswordRevealedChanged));

        public static void SetIsPasswordRevealed(DependencyObject element, bool value)
            => element.SetValue(IsPasswordRevealedProperty, value);

        public static bool GetIsPasswordRevealed(DependencyObject element)
            => (bool)element.GetValue(IsPasswordRevealedProperty);

        #endregion Reveal Password ("Глазик")

        #region BindablePassword (MVVM)

        /// <summary>
        /// Опциональное свойство для двусторонней MVVM-привязки пароля и валидации (INotifyDataErrorInfo / ValidationRules).
        /// Если свойство не привязано, открытая строка в памяти не создаётся.
        /// </summary>
        public static readonly DependencyProperty BindablePasswordProperty =
            DependencyProperty.RegisterAttached(
                "BindablePassword",
                typeof(string),
                typeof(PasswordBoxAssist),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBindablePasswordChanged));

        public static void SetBindablePassword(DependencyObject element, string? value)
            => element.SetValue(BindablePasswordProperty, value);

        public static string? GetBindablePassword(DependencyObject element)
            => (string?)element.GetValue(BindablePasswordProperty);

        #endregion BindablePassword (MVVM)

        #region Read-Only State (HasPassword & PasswordLength)

        private static readonly DependencyPropertyKey PasswordLengthPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "PasswordLength",
                typeof(int),
                typeof(PasswordBoxAssist),
                new PropertyMetadata(0));

        public static readonly DependencyProperty PasswordLengthProperty =
            PasswordLengthPropertyKey.DependencyProperty;

        public static int GetPasswordLength(DependencyObject element)
            => (int)element.GetValue(PasswordLengthProperty);

        private static void SetPasswordLength(DependencyObject element, int value)
            => element.SetValue(PasswordLengthPropertyKey, value);

        private static readonly DependencyPropertyKey HasPasswordPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasPassword",
                typeof(bool),
                typeof(PasswordBoxAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasPasswordProperty =
            HasPasswordPropertyKey.DependencyProperty;

        public static bool GetHasPassword(DependencyObject element)
            => (bool)element.GetValue(HasPasswordProperty);

        private static void SetHasPassword(DependencyObject element, bool value)
            => element.SetValue(HasPasswordPropertyKey, value);

        #endregion Read-Only State (HasPassword & PasswordLength)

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
                    // Затираем открытый пароль при скрытии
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

            // Если BindablePassword задан во ViewModel до загрузки, синхронизируем его в PasswordBox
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

            // Если открыт режим текста и клик пришёлся по отступам/иконкам вокруг PART_RevealTextBox — фокусируем PART_RevealTextBox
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