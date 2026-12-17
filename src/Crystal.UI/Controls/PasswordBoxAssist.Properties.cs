using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public static partial class PasswordBoxAssist
    {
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
    }
}
