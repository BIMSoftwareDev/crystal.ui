using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Crystal.UI.Controls
{
    public static partial class HintProxyFabric
    {
        private sealed class ComboBoxHintProxy : IHintProxy
        {
            private readonly ComboBox _comboBox;
            private readonly TextChangedEventHandler _comboBoxTextChangedHandler;
            private bool _isDisposed;

            public ComboBoxHintProxy(ComboBox comboBox)
            {
                _comboBox = comboBox ?? throw new ArgumentNullException(nameof(comboBox));
                _comboBoxTextChangedHandler = OnComboBoxTextChanged;

                _comboBox.AddHandler(TextBoxBase.TextChangedEvent, _comboBoxTextChangedHandler);
                _comboBox.SelectionChanged += OnComboBoxSelectionChanged;
                _comboBox.DropDownOpened += OnComboBoxDropDownStateChanged;
                _comboBox.DropDownClosed += OnComboBoxDropDownStateChanged;
                _comboBox.Loaded += OnComboBoxLoaded;
                _comboBox.IsVisibleChanged += OnComboBoxIsVisibleChanged;
                _comboBox.IsKeyboardFocusWithinChanged += OnComboBoxIsKeyboardFocusWithinChanged;
            }

            public bool IsLoaded => _comboBox.IsLoaded;

            public bool IsVisible => _comboBox.IsVisible;

            public bool IsEmpty()
                => _comboBox.IsEditable
                    ? string.IsNullOrEmpty(_comboBox.Text)
                    : _comboBox.SelectedItem is null && string.IsNullOrEmpty(_comboBox.Text);

            public bool IsFocused() => _comboBox.IsKeyboardFocusWithin || _comboBox.IsDropDownOpen;

            public event EventHandler? ContentChanged;

            public event EventHandler? IsVisibleChanged;

            public event EventHandler? Loaded;

            public event EventHandler? FocusedChanged;

            private void OnComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
                => ContentChanged?.Invoke(this, EventArgs.Empty);

            private void OnComboBoxTextChanged(object sender, TextChangedEventArgs e)
                => ContentChanged?.Invoke(this, EventArgs.Empty);

            private void OnComboBoxDropDownStateChanged(object? sender, EventArgs e)
                => FocusedChanged?.Invoke(this, EventArgs.Empty);

            private void OnComboBoxLoaded(object sender, RoutedEventArgs e)
                => Loaded?.Invoke(this, EventArgs.Empty);

            private void OnComboBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
                => IsVisibleChanged?.Invoke(this, EventArgs.Empty);

            private void OnComboBoxIsKeyboardFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
                => FocusedChanged?.Invoke(this, EventArgs.Empty);

            public void Dispose()
            {
                if (_isDisposed)
                    return;

                _isDisposed = true;
                _comboBox.RemoveHandler(TextBoxBase.TextChangedEvent, _comboBoxTextChangedHandler);
                _comboBox.SelectionChanged -= OnComboBoxSelectionChanged;
                _comboBox.DropDownOpened -= OnComboBoxDropDownStateChanged;
                _comboBox.DropDownClosed -= OnComboBoxDropDownStateChanged;
                _comboBox.Loaded -= OnComboBoxLoaded;
                _comboBox.IsVisibleChanged -= OnComboBoxIsVisibleChanged;
                _comboBox.IsKeyboardFocusWithinChanged -= OnComboBoxIsKeyboardFocusWithinChanged;
            }
        }
    }
}