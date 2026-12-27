using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Row density of the data grid; the theme derives the row height, cell padding and header size from it.</summary>
    public enum DataGridDensity
    {
        /// <summary>Compact rows (32 units high) with the caption font size and narrower cell padding.</summary>
        Compact,
        /// <summary>Default row height and cell padding.</summary>
        Standard,
        /// <summary>Comfortable rows (52 units high) with wider cell padding.</summary>
        Comfortable
    }

    /// <summary>
    /// Attached properties and behaviors of a <c>DataGrid</c>: density, direct editing, scroll stabilisation
    /// and column styles.
    /// </summary>
    public static partial class DataGridAssist
    {
        private static readonly object _trueBox = true;
        private static readonly object _falseBox = false;

        private const double _uniformCornerRadiusDefault = 8.4;

        private static readonly RoutedEventHandler _directEditMouseDownHandler = OnMouseLeftButtonDown;
        private static readonly RequestBringIntoViewEventHandler _rowBringIntoViewHandler = OnRowRequestBringIntoView;

        private sealed class ColumnStyleSubscription(DataGrid owner)
        {
            private readonly WeakReference<DataGrid> _owner = new(owner);
            /// <summary>The columns collection the subscription is currently attached to.</summary>
            public INotifyCollectionChanged? SubscribedCollection;

            /// <summary>Applies the configured styles to the columns that were added, or to all columns when the collection was reset.</summary>
            /// <param name="sender">The columns collection that raised the event.</param>
            /// <param name="e">The event data of the collection change.</param>
            public void OnColumnsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
            {
                if (!_owner.TryGetTarget(out var dataGrid) || !GetApplyColumnStyles(dataGrid))
                    return;

                if (e.Action == NotifyCollectionChangedAction.Reset)
                {
                    ApplyStylesToAllColumns(dataGrid);
                    return;
                }

                if (e.NewItems is null)
                    return;

                foreach (var item in e.NewItems)
                {
                    if (item is DataGridColumn column)
                        ApplyColumnStyleForColumn(dataGrid, column);
                }
            }
        }

        private static readonly DependencyProperty _columnStyleSubscriptionProperty =
            DependencyProperty.RegisterAttached(
                "_columnStyleSubscription",
                typeof(ColumnStyleSubscription),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        private static readonly DependencyProperty _isElementStyleManagedProperty =
            DependencyProperty.RegisterAttached(
                "_isElementStyleManaged",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(false));

        private static readonly DependencyProperty _isEditingElementStyleManagedProperty =
            DependencyProperty.RegisterAttached(
                "_isEditingElementStyleManaged",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(false));

        static DataGridAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(DataGridRow),
                FrameworkElement.RequestBringIntoViewEvent,
                _rowBringIntoViewHandler);
        }


        #region Direct Editing & Scroll Stabilization

        /// <summary>Identifies the attached property that starts editing on a single click in a cell and on the Space key. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty EnableEditBoxAssistProperty =
            DependencyProperty.RegisterAttached(
                "EnableEditBoxAssist",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(false, OnEnableEditBoxAssistChanged));

        /// <summary>Gets whether the edit box assist is enabled for the data grid.</summary>
        /// <param name="element">The data grid whose attached property value is being read.</param>
        public static bool GetEnableEditBoxAssist(DataGrid element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(EnableEditBoxAssistProperty);
        }

        /// <summary>Sets whether the edit box assist is enabled for the data grid.</summary>
        /// <param name="element">The data grid whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetEnableEditBoxAssist(DataGrid element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EnableEditBoxAssistProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Lets you disable entering edit mode on text cells with a single click (keeping F2 / double click / keyboard input),
        /// while keeping one-click editing for CheckBox and ComboBox. True by default.
        /// </summary>
        public static readonly DependencyProperty EditTextOnSingleClickProperty =
            DependencyProperty.RegisterAttached(
                "EditTextOnSingleClick",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(true));

        /// <summary>Gets whether a single click starts editing of a text cell (F2, double click and typing always do).</summary>
        /// <param name="element">The data grid whose attached property value is being read.</param>
        public static bool GetEditTextOnSingleClick(DataGrid element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(EditTextOnSingleClickProperty);
        }

        /// <summary>Sets whether a single click starts editing of a text cell.</summary>
        /// <param name="element">The data grid whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetEditTextOnSingleClick(DataGrid element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EditTextOnSingleClickProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Prevents the sudden reset of the horizontal scroll to the start of the row when clicking wide tables with the mouse.
        /// </summary>
        public static readonly DependencyProperty PreventHorizontalJumpOnClickProperty =
            DependencyProperty.RegisterAttached(
                "PreventHorizontalJumpOnClick",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets whether the automatic horizontal scroll to the start of a wide row is suppressed on click.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetPreventHorizontalJumpOnClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(PreventHorizontalJumpOnClickProperty);
        }

        /// <summary>Sets whether the automatic horizontal scroll to the start of a wide row is suppressed on click.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetPreventHorizontalJumpOnClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(PreventHorizontalJumpOnClickProperty, value ? _trueBox : _falseBox);
        }

        private static void OnRowRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
        {
            // Suppress only the automatic jump of the whole wide row (TargetRect.IsEmpty), keeping keyboard scrolling to a specific cell
            if (sender is DataGridRow row &&
                ReferenceEquals(e.TargetObject, row) &&
                e.TargetRect.IsEmpty &&
                GetPreventHorizontalJumpOnClick(row))
            {
                e.Handled = true;
            }
        }

        private static void OnEnableEditBoxAssistChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not DataGrid dataGrid)
                return;

            dataGrid.RemoveHandler(UIElement.MouseLeftButtonDownEvent, _directEditMouseDownHandler);
            dataGrid.PreviewKeyDown -= EditOnSpacebarPress;

            if ((bool)e.NewValue)
            {
                dataGrid.AddHandler(UIElement.MouseLeftButtonDownEvent, _directEditMouseDownHandler, handledEventsToo: true);
                dataGrid.PreviewKeyDown += EditOnSpacebarPress;
            }
        }

        private static void OnMouseLeftButtonDown(object sender, RoutedEventArgs e)
        {
            if (sender is DataGrid dataGrid && e is MouseButtonEventArgs mouseArgs)
                AllowDirectEditWithoutFocus(dataGrid, mouseArgs);
        }

        private static void EditOnSpacebarPress(object sender, KeyEventArgs e)
        {
            if (sender is not DataGrid dataGrid ||
                dataGrid.IsReadOnly ||
                e.Key != Key.Space ||
                Keyboard.Modifiers != ModifierKeys.None ||
                e.OriginalSource is not DataGridCell cell)
            {
                return;
            }

            if (cell.IsReadOnly || cell.IsEditing || cell.Column is null || cell.Column.IsReadOnly)
                return;

            if (cell.Column is not DataGridComboBoxColumn && cell.Column is not DataGridTextColumn)
                return;

            if (dataGrid.BeginEdit())
            {
                cell.UpdateLayout();
                if (cell.Content is ComboBox comboBox)
                {
                    comboBox.Focus();
                    comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, true);
                    e.Handled = true;
                }
                else if (cell.Content is System.Windows.Controls.TextBox textBox)
                {
                    // The keystroke that opened the editor never reaches it (the editor is
                    // created after PreviewKeyDown has passed): insert the space at the caret,
                    // replacing the selection like a typed key, instead of swallowing it
                    // (round-12 F12-CMP-16).
                    var text = textBox.Text ?? string.Empty;
                    var selectionStart = Math.Min(textBox.SelectionStart, text.Length);
                    var selectionLength = Math.Min(textBox.SelectionLength, text.Length - selectionStart);
                    textBox.Text = text.Remove(selectionStart, selectionLength).Insert(selectionStart, " ");
                    textBox.CaretIndex = selectionStart + 1;
                    e.Handled = true;
                }
            }
        }

        private static void AllowDirectEditWithoutFocus(DataGrid dataGrid, MouseButtonEventArgs e)
        {
            // Do not interfere with multi-selection via Ctrl+Click / Shift+Click
            if (dataGrid.IsReadOnly || Keyboard.Modifiers != ModifierKeys.None)
                return;

            var originalSource = e.OriginalSource as DependencyObject;
            if (originalSource is null)
                return;

            // Ignore clicks on scrollbars, headers and buttons
            if (IsInteractiveChrome(originalSource, dataGrid))
                return;

            var dataGridCell = FindAncestor<DataGridCell>(originalSource);
            if (dataGridCell is null || dataGridCell.IsReadOnly || dataGridCell.IsEditing)
                return;

            var column = dataGridCell.Column;
            if (column is null || column.IsReadOnly || column is DataGridTemplateColumn)
                return;

            if (column is DataGridTextColumn && !GetEditTextOnSingleClick(dataGrid))
                return;

            // Guard against click interception from a nested DataGrid (for example inside RowDetailsTemplate)
            if (!ReferenceEquals(FindAncestor<DataGrid>(dataGridCell), dataGrid))
                return;

            if (dataGridCell.Content is not UIElement displayElement)
                return;

            // For a CheckBox, require a hit on the indicator itself before entering edit mode
            var isCheckBoxHit = false;
            if (displayElement is ToggleButton)
            {
                var pos = e.GetPosition(displayElement);
                var hitBox = new Rect(displayElement.RenderSize);
                if (!hitBox.Contains(pos))
                    return;

                isCheckBoxHit = true;
            }

            if (!dataGridCell.IsFocused)
                dataGridCell.Focus();

            if (dataGrid.SelectionUnit != DataGridSelectionUnit.FullRow)
            {
                if (!dataGridCell.IsSelected)
                    dataGridCell.IsSelected = true;
            }
            else if (FindAncestor<DataGridRow>(dataGridCell) is { IsSelected: false } row)
            {
                if (dataGrid.SelectionMode == DataGridSelectionMode.Single)
                    dataGrid.SelectedItems.Clear();

                row.IsSelected = true;
            }

            dataGrid.CurrentCell = new DataGridCellInfo(dataGridCell);
            if (!dataGrid.BeginEdit(e))
                return;

            // Required geometry pass on the new editor before positioning the caret or opening the Popup
            dataGridCell.UpdateLayout();

            switch (dataGridCell.Content)
            {
                case TextBoxBase textBox:
                    {
                        textBox.Focus();
                        var mouseDownEvent = new MouseButtonEventArgs(e.MouseDevice, e.Timestamp, e.ChangedButton)
                        {
                            RoutedEvent = Mouse.MouseDownEvent,
                            Source = textBox
                        };
                        // Fault isolation (round-18 F18-CMP-04): the synthetic raise
                        // must not escape the editor input handler.
                        try
                        {
                            textBox.RaiseEvent(mouseDownEvent);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Trace.TraceError($"Crystal.UI: a synthetic editor MouseDown handler threw: {ex}");
                        }
                        break;
                    }

                case ToggleButton toggleButton when isCheckBoxHit:
                    {
                        toggleButton.Focus();
                        var newMouseEvent = new MouseButtonEventArgs(e.MouseDevice, e.Timestamp, e.ChangedButton)
                        {
                            RoutedEvent = Mouse.MouseDownEvent,
                            Source = toggleButton
                        };
                        try
                        {
                            toggleButton.RaiseEvent(newMouseEvent);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Trace.TraceError($"Crystal.UI: a synthetic editor MouseDown handler threw: {ex}");
                        }
                        break;
                    }

                case ComboBox comboBox:
                    {
                        comboBox.Focus();
                        comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, true);
                        e.Handled = true;
                        break;
                    }
            }
        }

        #endregion Direct Editing & Scroll Stabilization


    }

    /// <summary>
    /// Compact panel for a column header: places the sort icon right next to the text
    /// with Left / Center / Right alignment support and correct TextTrimming when the column narrows.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DataGridHeaderPanel : Panel
    {
        /// <summary>Measures the header content and the sort icon; the content receives the width that is left by the icon.</summary>
        /// <param name="availableSize">The available size that the parent can give to this element.</param>
        protected override Size MeasureOverride(Size availableSize)
        {
            var count = InternalChildren.Count;
            if (count == 0)
                return default;

            var content = count > 0 ? InternalChildren[0] : null;
            var sortIcon = count > 1 ? InternalChildren[1] : null;

            var iconWidth = 0.0;
            var iconHeight = 0.0;

            if (sortIcon is { Visibility: not Visibility.Collapsed })
            {
                sortIcon.Measure(availableSize);
                iconWidth = sortIcon.DesiredSize.Width;
                iconHeight = sortIcon.DesiredSize.Height;
            }

            var maxContentWidth = double.IsInfinity(availableSize.Width)
                ? double.PositiveInfinity
                : Math.Max(0.0, availableSize.Width - iconWidth);

            var contentWidth = 0.0;
            var contentHeight = 0.0;

            if (content is { Visibility: not Visibility.Collapsed })
            {
                content.Measure(new Size(maxContentWidth, availableSize.Height));
                contentWidth = content.DesiredSize.Width;
                contentHeight = content.DesiredSize.Height;
            }

            return new Size(contentWidth + iconWidth, Math.Max(contentHeight, iconHeight));
        }

        /// <summary>Places the header content first and the sort icon right after it, both centred vertically.</summary>
        /// <param name="finalSize">The final size this element has been given.</param>
        protected override Size ArrangeOverride(Size finalSize)
        {
            var count = InternalChildren.Count;
            if (count == 0)
                return finalSize;

            var content = count > 0 ? InternalChildren[0] : null;
            var sortIcon = count > 1 ? InternalChildren[1] : null;

            var iconWidth = sortIcon is { Visibility: not Visibility.Collapsed } ? sortIcon.DesiredSize.Width : 0.0;
            var iconHeight = sortIcon is { Visibility: not Visibility.Collapsed } ? sortIcon.DesiredSize.Height : 0.0;

            var contentWidth = Math.Max(0.0, Math.Min(
                content?.DesiredSize.Width ?? 0.0,
                finalSize.Width - iconWidth));

            if (content is { Visibility: not Visibility.Collapsed })
            {
                var contentHeight = Math.Min(finalSize.Height, content.DesiredSize.Height);
                var contentY = (finalSize.Height - contentHeight) * 0.5;
                content.Arrange(new Rect(0.0, contentY, contentWidth, contentHeight));
            }

            if (sortIcon is { Visibility: not Visibility.Collapsed })
            {
                var iconY = (finalSize.Height - iconHeight) * 0.5;
                sortIcon.Arrange(new Rect(contentWidth, iconY, iconWidth, iconHeight));
            }

            return finalSize;
        }
    }

    /// <summary>
    /// Internal singleton converter that checks for a non-empty value (null / empty string -> Collapsed).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DataGridValueToVisibilityConverter : IValueConverter
    {
        /// <summary>Shared instance of the converter.</summary>
        public static DataGridValueToVisibilityConverter Instance { get; } = new();

        private DataGridValueToVisibilityConverter()
        {
        }

        /// <summary>Returns <c>Visibility.Visible</c> when the value is not null and not an empty string, <c>Visibility.Collapsed</c> otherwise.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var hasValue = value switch
            {
                null => false,
                string s => s.Length > 0,
                _ => true
            };

            return hasValue ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Not supported: always throws <c>NotSupportedException</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}