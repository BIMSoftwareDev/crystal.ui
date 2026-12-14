using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Crystal.UI.Controls
{
    public static partial class HintProxyFabric
    {
        private sealed class PasswordBoxHintProxy : IHintProxy
        {
            private readonly PasswordBox _passwordBox;
            private readonly TextChangedEventHandler _revealTextChangedHandler;
            private WeakReference<TextBox>? _revealTextBoxRef;
            private bool _isDisposed;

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

            public bool IsLoaded => _passwordBox.IsLoaded;

            public bool IsVisible => _passwordBox.IsVisible;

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

            public bool IsFocused() => _passwordBox.IsKeyboardFocusWithin;

            public event EventHandler? ContentChanged;

            public event EventHandler? IsVisibleChanged;

            public event EventHandler? Loaded;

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