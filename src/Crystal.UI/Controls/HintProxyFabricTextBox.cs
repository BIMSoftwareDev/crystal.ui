using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Registry of builders that create the hint proxy observed by the hint and label layer of a text input template, including the built-in text box proxy.
    /// </summary>
    public static partial class HintProxyFabric
    {
        private sealed class TextBoxHintProxy : IHintProxy
        {
            private readonly TextBox _textBox;
            private bool _isDisposed;

            /// <summary>
            /// Initializes a new instance of the <c>TextBoxHintProxy</c> class and subscribes it to the events of the given text box.
            /// </summary>
            /// <param name="textBox">The text box the proxy reports hints for.</param>
            public TextBoxHintProxy(TextBox textBox)
            {
                _textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
                _textBox.TextChanged += OnTextBoxTextChanged;
                _textBox.Loaded += OnTextBoxLoaded;
                _textBox.IsVisibleChanged += OnTextBoxIsVisibleChanged;
                _textBox.IsKeyboardFocusWithinChanged += OnTextBoxIsKeyboardFocusWithinChanged;
            }

            /// <summary>
            /// Gets a value indicating whether the text box has been loaded into the visual tree.
            /// </summary>
            public bool IsLoaded => _textBox.IsLoaded;

            /// <summary>
            /// Gets a value indicating whether the text box is visible.
            /// </summary>
            public bool IsVisible => _textBox.IsVisible;

            /// <summary>
            /// Returns a value indicating whether the text of the text box is empty.
            /// </summary>
            public bool IsEmpty() => string.IsNullOrEmpty(_textBox.Text);

            /// <summary>
            /// Returns a value indicating whether the text box has the keyboard focus.
            /// </summary>
            public bool IsFocused() => _textBox.IsKeyboardFocusWithin;

            /// <summary>
            /// Occurs when the text of the text box changes.
            /// </summary>
            public event EventHandler? ContentChanged;

            /// <summary>
            /// Occurs when the visibility of the text box changes.
            /// </summary>
            public event EventHandler? IsVisibleChanged;

            /// <summary>
            /// Occurs when the text box has been loaded into the visual tree.
            /// </summary>
            public event EventHandler? Loaded;

            /// <summary>
            /// Occurs when the keyboard focus of the text box changes.
            /// </summary>
            public event EventHandler? FocusedChanged;

            private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
                => ContentChanged?.Invoke(this, EventArgs.Empty);

            private void OnTextBoxLoaded(object sender, RoutedEventArgs e)
                => Loaded?.Invoke(this, EventArgs.Empty);

            private void OnTextBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
                => IsVisibleChanged?.Invoke(this, EventArgs.Empty);

            private void OnTextBoxIsKeyboardFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
                => FocusedChanged?.Invoke(this, EventArgs.Empty);

            /// <summary>
            /// Unsubscribes the proxy from the events of the text box. Calling it more than once has no effect.
            /// </summary>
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