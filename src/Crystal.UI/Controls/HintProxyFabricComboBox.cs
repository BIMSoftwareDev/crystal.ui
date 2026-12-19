using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Crystal.UI.Controls
{
    /// <summary>Fabric part that creates the hint proxy of a <c>ComboBox</c>.</summary>
    public static partial class HintProxyFabric
    {
        private sealed class ComboBoxHintProxy : IHintProxy
        {
            private readonly ComboBox _comboBox;
            private readonly TextChangedEventHandler _comboBoxTextChangedHandler;
            private bool _isDisposed;

            /// <summary>Initializes a new instance of the <c>ComboBoxHintProxy</c> class and subscribes to the notifications of the combo box.</summary>
            /// <param name="comboBox">The combo box whose notifications are observed.</param>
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

            /// <summary>Gets whether the combo box is loaded.</summary>
            public bool IsLoaded => _comboBox.IsLoaded;

            /// <summary>Gets whether the combo box is visible.</summary>
            public bool IsVisible => _comboBox.IsVisible;

            /// <summary>Returns whether the combo box shows no content: empty text for an editable box, otherwise no selected item and empty text.</summary>
            public bool IsEmpty()
                => _comboBox.IsEditable
                    ? string.IsNullOrEmpty(_comboBox.Text)
                    : _comboBox.SelectedItem is null && string.IsNullOrEmpty(_comboBox.Text);

            /// <summary>Returns whether the combo box has keyboard focus or its drop-down is open.</summary>
            public bool IsFocused() => _comboBox.IsKeyboardFocusWithin || _comboBox.IsDropDownOpen;

            /// <summary>Occurs when the selected item or the text of the combo box changes.</summary>
            public event EventHandler? ContentChanged;

            /// <summary>Occurs when the visibility of the combo box changes.</summary>
            public event EventHandler? IsVisibleChanged;

            /// <summary>Occurs when the combo box is loaded.</summary>
            public event EventHandler? Loaded;

            /// <summary>Occurs when keyboard focus enters or leaves the combo box, or its drop-down opens or closes.</summary>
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

            /// <summary>Unsubscribes from the combo box events and releases the proxy.</summary>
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