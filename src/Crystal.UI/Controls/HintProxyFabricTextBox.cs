using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public static partial class HintProxyFabric
    {
        private sealed class TextBoxHintProxy : IHintProxy
        {
            private readonly TextBox _textBox;
            private bool _isDisposed;

            public TextBoxHintProxy(TextBox textBox)
            {
                _textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
                _textBox.TextChanged += OnTextBoxTextChanged;
                _textBox.Loaded += OnTextBoxLoaded;
                _textBox.IsVisibleChanged += OnTextBoxIsVisibleChanged;
                _textBox.IsKeyboardFocusWithinChanged += OnTextBoxIsKeyboardFocusWithinChanged;
            }

            public bool IsLoaded => _textBox.IsLoaded;

            public bool IsVisible => _textBox.IsVisible;

            public bool IsEmpty() => string.IsNullOrEmpty(_textBox.Text);

            public bool IsFocused() => _textBox.IsKeyboardFocusWithin;

            public event EventHandler? ContentChanged;

            public event EventHandler? IsVisibleChanged;

            public event EventHandler? Loaded;

            public event EventHandler? FocusedChanged;

            private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
                => ContentChanged?.Invoke(this, EventArgs.Empty);

            private void OnTextBoxLoaded(object sender, RoutedEventArgs e)
                => Loaded?.Invoke(this, EventArgs.Empty);

            private void OnTextBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
                => IsVisibleChanged?.Invoke(this, EventArgs.Empty);

            private void OnTextBoxIsKeyboardFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
                => FocusedChanged?.Invoke(this, EventArgs.Empty);

            public void Dispose()
            {
                if (_isDisposed)
                    return;

                _isDisposed = true;
                _textBox.TextChanged -= OnTextBoxTextChanged;
                _textBox.Loaded -= OnTextBoxLoaded;
                _textBox.IsVisibleChanged -= OnTextBoxIsVisibleChanged;
                _textBox.IsKeyboardFocusWithinChanged -= OnTextBoxIsKeyboardFocusWithinChanged;
            }
        }
    }
}