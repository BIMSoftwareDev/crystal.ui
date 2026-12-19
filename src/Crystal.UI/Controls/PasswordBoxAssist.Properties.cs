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
    /// Attached properties of a <c>PasswordBox</c>: the reveal ("eye") toggle, the bindable password, its length and the has-password flag.
    /// </summary>
    public static partial class PasswordBoxAssist
    {
        #region Reveal Password ("eye")

        /// <summary>
        /// Whether the password box shows the reveal ("eye") button that temporarily shows the typed password. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty CanRevealPasswordProperty =
            DependencyProperty.RegisterAttached(
                "CanRevealPassword",
                typeof(bool),
                typeof(PasswordBoxAssist),
                new PropertyMetadata(true));

        /// <summary>
        /// Sets the value of the <c>CanRevealPassword</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCanRevealPassword(DependencyObject element, bool value)
            => element.SetValue(CanRevealPasswordProperty, value);

        /// <summary>
        /// Gets the value of the <c>CanRevealPassword</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetCanRevealPassword(DependencyObject element)
            => (bool)element.GetValue(CanRevealPasswordProperty);

        /// <summary>
        /// Whether the password is currently shown as plain text; two-way bound by default so the reveal button and the view model agree.
        /// </summary>
        public static readonly DependencyProperty IsPasswordRevealedProperty =
            DependencyProperty.RegisterAttached(
                "IsPasswordRevealed",
                typeof(bool),
                typeof(PasswordBoxAssist),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsPasswordRevealedChanged));

        /// <summary>
        /// Sets the value of the <c>IsPasswordRevealed</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIsPasswordRevealed(DependencyObject element, bool value)
            => element.SetValue(IsPasswordRevealedProperty, value);

        /// <summary>
        /// Gets the value of the <c>IsPasswordRevealed</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetIsPasswordRevealed(DependencyObject element)
            => (bool)element.GetValue(IsPasswordRevealedProperty);

        #endregion Reveal Password ("eye")
        #region BindablePassword (MVVM)

        /// <summary>
        /// Optional property for two-way MVVM binding of the password and for validation (INotifyDataErrorInfo / ValidationRules).
        /// If the property is not bound, no open row is created in memory.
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

        /// <summary>
        /// Sets the value of the <c>BindablePassword</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetBindablePassword(DependencyObject element, string? value)
            => element.SetValue(BindablePasswordProperty, value);

        /// <summary>
        /// Gets the value of the <c>BindablePassword</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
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

        /// <summary>
        /// Identifies the <c>PasswordLength</c> attached property.
        /// </summary>
        public static readonly DependencyProperty PasswordLengthProperty =
            PasswordLengthPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>PasswordLength</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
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

        /// <summary>
        /// Identifies the <c>HasPassword</c> attached property.
        /// </summary>
        public static readonly DependencyProperty HasPasswordProperty =
            HasPasswordPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasPassword</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetHasPassword(DependencyObject element)
            => (bool)element.GetValue(HasPasswordProperty);

        private static void SetHasPassword(DependencyObject element, bool value)
            => element.SetValue(HasPasswordPropertyKey, value);

        #endregion Read-Only State (HasPassword & PasswordLength)
    }
}
