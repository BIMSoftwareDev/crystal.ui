using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Registry of builders that create the hint proxy observed by the hint and label layer of a text input template;
    /// this part builds the proxy of a <c>PasswordBox</c>.
    /// </summary>
    public static partial class HintProxyFabric
    {
        private sealed class PasswordBoxHintProxy : IHintProxy
        {
            private readonly PasswordBox _passwordBox;
            private readonly TextChangedEventHandler _revealTextChangedHandler;
            private WeakReference<TextBox>? _revealTextBoxRef;
            private bool _isDisposed;

            /// <summary>
            /// Initializes a new instance of the <c>PasswordBoxHintProxy</c> class and subscribes to the password,
            /// reveal-text, load, visibility and focus changes of the given box.
            /// </summary>
            /// <param name="passwordBox">The password box whose changes are observed.</param>
            public PasswordBoxHintProxy(PasswordBox passwordBox)
            {
                _passwordBox = passwordBox ?? throw new ArgumentNullException(nameof(passwordBox));
                _revealTextChangedHandler = OnRevealTextBoxTextChanged;

                _passwordBox.PasswordChanged += OnPasswordBoxPasswordChanged;
                _passwordBox.AddHandler(TextBoxBase.TextChangedEvent, _revealTextChangedHandler, handledEventsToo: true);
                _passwordBox.Loaded += OnPasswordBoxLoaded;
                _passwordBox.IsVisibleChanged += OnPasswordBoxIsVisibleChanged;
                _passwordBox.IsKeyboardFocusWithinChanged += OnPasswordBoxIsKeyboardFocusWithinChanged;
            }

            /// <summary>Gets a value indicating whether the password box has been loaded into the visual tree.</summary>
            public bool IsLoaded => _passwordBox.IsLoaded;

            /// <summary>Gets a value indicating whether the password box is visible.</summary>
            public bool IsVisible => _passwordBox.IsVisible;

            /// <summary>
            /// Returns a value indicating whether the box is empty: the secure password has no characters and the reveal
            /// box, when it is shown, holds no text either.
            /// </summary>
            public bool IsEmpty()
            {
                using (var secure = _passwordBox.SecurePassword)
                {
                    if (secure.Length > 0)
                        return false;
                }

                if (_revealTextBoxRef is not null &&
                    _revealTextBoxRef.TryGetTarget(out var revealTextBox) &&
                    revealTextBox.IsVisible &&
                    !string.IsNullOrEmpty(revealTextBox.Text))
                {
                    return false;
                }

                return true;
            }

            /// <summary>Returns a value indicating whether the password box or one of its children has the keyboard focus.</summary>
            public bool IsFocused() => _passwordBox.IsKeyboardFocusWithin;

            /// <summary>Occurs when the password of the box or the text of its reveal box changes.</summary>
            public event EventHandler? ContentChanged;

            /// <summary>Occurs when the visibility of the password box changes.</summary>
            public event EventHandler? IsVisibleChanged;

            /// <summary>Occurs when the password box has been loaded into the visual tree.</summary>
            public event EventHandler? Loaded;

            /// <summary>Occurs when the keyboard focus of the password box changes.</summary>
            public event EventHandler? FocusedChanged;

            private void OnPasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
                => ContentChanged?.Invoke(this, EventArgs.Empty);

            private void OnRevealTextBoxTextChanged(object sender, TextChangedEventArgs e)
            {
                if (e.OriginalSource is TextBox innerTextBox &&
                    ReferenceEquals(innerTextBox.TemplatedParent, _passwordBox))
                {
                    if (_revealTextBoxRef is null ||
                        !_revealTextBoxRef.TryGetTarget(out var cached) ||
                        !ReferenceEquals(cached, innerTextBox))
                    {
                        _revealTextBoxRef = new WeakReference<TextBox>(innerTextBox);
                    }

                    ContentChanged?.Invoke(this, EventArgs.Empty);
                }
            }

            private void OnPasswordBoxLoaded(object sender, RoutedEventArgs e)
                => Loaded?.Invoke(this, EventArgs.Empty);

            private void OnPasswordBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
                => IsVisibleChanged?.Invoke(this, EventArgs.Empty);

            private void OnPasswordBoxIsKeyboardFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
                => FocusedChanged?.Invoke(this, EventArgs.Empty);

            /// <summary>Unsubscribes from the events of the password box and drops the reference to its reveal box.</summary>
            public void Dispose()
            {
                if (_isDisposed)
                    return;

                _isDisposed = true;
                _revealTextBoxRef = null;

                _passwordBox.PasswordChanged -= OnPasswordBoxPasswordChanged;
                _passwordBox.RemoveHandler(TextBoxBase.TextChangedEvent, _revealTextChangedHandler);
                _passwordBox.Loaded -= OnPasswordBoxLoaded;
                _passwordBox.IsVisibleChanged -= OnPasswordBoxIsVisibleChanged;
                _passwordBox.IsKeyboardFocusWithinChanged -= OnPasswordBoxIsKeyboardFocusWithinChanged;
            }
        }
    }
}