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
    public enum DataGridDensity
    {
        Compact,
        Standard,
        Comfortable
    }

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
            public INotifyCollectionChanged? SubscribedCollection;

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
                new PropertyMetadata(_falseBox));

        private static readonly DependencyProperty _isEditingElementStyleManagedProperty =
            DependencyProperty.RegisterAttached(
                "_isEditingElementStyleManaged",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(_falseBox));

        static DataGridAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(DataGridRow),
                FrameworkElement.RequestBringIntoViewEvent,
                _rowBringIntoViewHandler);
        }


        #region Direct Editing & Scroll Stabilization

        public static readonly DependencyProperty EnableEditBoxAssistProperty =
            DependencyProperty.RegisterAttached(
                "EnableEditBoxAssist",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(_falseBox, OnEnableEditBoxAssistChanged));

        public static bool GetEnableEditBoxAssist(DataGrid element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(EnableEditBoxAssistProperty);
        }

        public static void SetEnableEditBoxAssist(DataGrid element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EnableEditBoxAssistProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Позволяет отключить вход в редактирование текстовых ячеек по одиночному клику (оставив F2 / двойной клик / ввод с клавиатуры),
        /// сохраняя при этом редактирование в 1 клик для CheckBox и ComboBox. По умолчанию True.
        /// </summary>
        public static readonly DependencyProperty EditTextOnSingleClickProperty =
            DependencyProperty.RegisterAttached(
                "EditTextOnSingleClick",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(_trueBox));

        public static bool GetEditTextOnSingleClick(DataGrid element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(EditTextOnSingleClickProperty);
        }

        public static void SetEditTextOnSingleClick(DataGrid element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EditTextOnSingleClickProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Предотвращает резкий сброс горизонтального скролла к началу строки при клике мышью по широким таблицам.
        /// </summary>
        public static readonly DependencyProperty PreventHorizontalJumpOnClickProperty =
            DependencyProperty.RegisterAttached(
                "PreventHorizontalJumpOnClick",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(_trueBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetPreventHorizontalJumpOnClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(PreventHorizontalJumpOnClickProperty);
        }

        public static void SetPreventHorizontalJumpOnClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(PreventHorizontalJumpOnClickProperty, value ? _trueBox : _falseBox);
        }

        private static void OnRowRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
        {
            // Гасим только авто-прыжок всей широкой строки (TargetRect.IsEmpty), сохраняя прокрутку клавиатурой к конкретной ячейке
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
                }

                e.Handled = true;
            }
        }

        private static void AllowDirectEditWithoutFocus(DataGrid dataGrid, MouseButtonEventArgs e)
        {
            // Не мешаем множественному выделению через Ctrl+Click / Shift+Click
            if (dataGrid.IsReadOnly || Keyboard.Modifiers != ModifierKeys.None)
                return;

            var originalSource = e.OriginalSource as DependencyObject;
            if (originalSource is null)
                return;

            // Игнорируем клики по полосам прокрутки, заголовкам и кнопкам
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

            // Защита от перехвата кликов из вложенного DataGrid (например, внутри RowDetailsTemplate)
            if (!ReferenceEquals(FindAncestor<DataGrid>(dataGridCell), dataGrid))
                return;

            if (dataGridCell.Content is not UIElement displayElement)
                return;

            // Для CheckBox проверяем попадание именно по индикатору до входа в режим редактирования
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

            // Обязательный расчёт геометрии нового редактора перед позиционированием каретки или открытием Popup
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
                        textBox.RaiseEvent(mouseDownEvent);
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
                        toggleButton.RaiseEvent(newMouseEvent);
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
    /// Компактная панель для заголовка колонки: располагает иконку сортировки вплотную к тексту
    /// с поддержкой Left / Center / Right выравнивания и корректного TextTrimming при сужении колонки.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DataGridHeaderPanel : Panel
    {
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
    /// Внутренний singleton-конвертер проверки на непустое значение (null / пустая строка -> Collapsed).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DataGridValueToVisibilityConverter : IValueConverter
    {
        public static DataGridValueToVisibilityConverter Instance { get; } = new();

        private DataGridValueToVisibilityConverter()
        {
        }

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

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}