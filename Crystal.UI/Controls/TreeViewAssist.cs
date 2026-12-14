using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Визуальный вариант выделения узлов <see cref="TreeView"/>.
    /// </summary>
    public enum CrystalTreeVariant
    {
        /// <summary>Нейтральная подложка выбранной строки + левый акцентный индикатор (GitHub Primer).</summary>
        Subtle = 0,

        /// <summary>Акцентная подложка и текст выбранной строки (Material / shadcn Accent).</summary>
        Accent = 1
    }

    /// <summary>
    /// Размерная шкала строк дерева.
    /// </summary>
    public enum CrystalTreeSize
    {
        Sm = 0,
        Md = 1,
        Lg = 2
    }

    /// <summary>
    /// Режим отображения правого слота действий (<see cref="TreeViewItemAssist.TrailingContentProperty"/>).
    /// </summary>
    public enum TreeTrailingContentDisplay
    {
        /// <summary>Слот виден всегда.</summary>
        Always = 0,

        /// <summary>Слот виден при наведении на строку или на выбранном узле.</summary>
        HoverOrSelected = 1,

        /// <summary>Слот виден только при наведении мыши на строку.</summary>
        HoverOnly = 2
    }

    /// <summary>
    /// Аргументы события изменения состояния чекбокса узла дерева.
    /// </summary>
    public sealed class TreeViewItemCheckedChangedEventArgs(
        RoutedEvent routedEvent,
        object source,
        TreeViewItem treeViewItem,
        object? item,
        bool? isChecked)
        : RoutedEventArgs(routedEvent, source)
    {
        public TreeViewItem TreeViewItem { get; } = treeViewItem ?? throw new ArgumentNullException(nameof(treeViewItem));

        public object? Item { get; } = item;

        public bool? IsChecked { get; } = isChecked;
    }

    /// <summary>
    /// Присоединенные свойства, маршрутизируемые события и обработчики уровня <see cref="TreeView"/>.
    /// </summary>
    public static class TreeViewAssist
    {
        internal const string HeaderRowPartName = "PART_HeaderRow";

        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;

            internal static object? BoxNullable(bool? value) => value.HasValue ? (value.Value ? TrueBox : FalseBox) : null;
        }

        [ThreadStatic]
        private static bool _isCascadingCheckState;

        [ThreadStatic]
        private static bool _isBringingHeaderIntoView;

        static TreeViewAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.MouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnTreeViewItemMouseLeftButtonDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.PreviewMouseRightButtonDownEvent,
                new MouseButtonEventHandler(OnTreeViewItemPreviewMouseRightButtonDown),
                handledEventsToo: false);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.PreviewMouseDownEvent,
                new MouseButtonEventHandler(OnTreeViewItemPreviewMouseDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnTreeViewItemGotKeyboardFocus),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.LostKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnTreeViewItemLostKeyboardFocus),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.KeyDownEvent,
                new KeyEventHandler(OnTreeViewItemKeyDown),
                handledEventsToo: false);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                FrameworkElement.RequestBringIntoViewEvent,
                new RequestBringIntoViewEventHandler(OnTreeViewItemRequestBringIntoView),
                handledEventsToo: false);
        }

        #region Routed Events (ItemCheckedChanged)

        public static readonly RoutedEvent ItemCheckedChangedEvent =
            EventManager.RegisterRoutedEvent(
                "ItemCheckedChanged",
                RoutingStrategy.Bubble,
                typeof(EventHandler<TreeViewItemCheckedChangedEventArgs>),
                typeof(TreeViewAssist));

        public static void AddItemCheckedChangedHandler(DependencyObject element, EventHandler<TreeViewItemCheckedChangedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.AddHandler(ItemCheckedChangedEvent, handler);
        }

        public static void RemoveItemCheckedChangedHandler(DependencyObject element, EventHandler<TreeViewItemCheckedChangedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.RemoveHandler(ItemCheckedChangedEvent, handler);
        }

        #endregion Routed Events (ItemCheckedChanged)

        #region Variant, Size & Container Geometry

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTreeVariant),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(CrystalTreeVariant.Subtle));

        public static CrystalTreeVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTreeVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTreeSize),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(CrystalTreeSize.Md));

        public static CrystalTreeSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTreeSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(default(CornerRadius)));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Внутренний отступ строки узла (сохранено имя для полной обратной совместимости).
        /// </summary>
        public static readonly DependencyProperty TreeViewItemPaddingProperty =
            DependencyProperty.RegisterAttached(
                "TreeViewItemPadding",
                typeof(Thickness),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(new Thickness(6, 4, 8, 4)));

        public static void SetTreeViewItemPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TreeViewItemPaddingProperty, value);
        }

        public static Thickness GetTreeViewItemPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(TreeViewItemPaddingProperty);
        }

        public static readonly DependencyProperty RowMarginProperty =
            DependencyProperty.RegisterAttached(
                "RowMargin",
                typeof(Thickness),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 1, 0, 1)));

        public static Thickness GetRowMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(RowMarginProperty);
        }

        public static void SetRowMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RowMarginProperty, value);
        }

        #endregion Variant, Size & Container Geometry

        #region Indentation & Hierarchy Guides

        public static readonly DependencyProperty IndentSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndentSize",
                typeof(double),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(16.0),
                IsValidNonNegativeDouble);

        public static double GetIndentSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndentSizeProperty);
        }

        public static void SetIndentSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentSizeProperty, value);
        }

        public static readonly DependencyProperty ShowIndentGuidesProperty =
            DependencyProperty.RegisterAttached(
                "ShowIndentGuides",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowIndentGuides(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowIndentGuidesProperty);
        }

        public static void SetShowIndentGuides(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowIndentGuidesProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IndentGuideBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndentGuideBrush",
                typeof(Brush),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetIndentGuideBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndentGuideBrushProperty);
        }

        public static void SetIndentGuideBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentGuideBrushProperty, value);
        }

        public static readonly DependencyProperty IndentGuideThicknessProperty =
            DependencyProperty.RegisterAttached(
                "IndentGuideThickness",
                typeof(double),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(1.0),
                IsValidNonNegativeDouble);

        public static double GetIndentGuideThickness(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndentGuideThicknessProperty);
        }

        public static void SetIndentGuideThickness(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentGuideThicknessProperty, value);
        }

        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        #endregion Indentation & Hierarchy Guides

        #region Visual Feedback (Hover, Selection, Indicator, Expander)

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, BooleanBoxes.Box(value));
        }

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, BooleanBoxes.Box(value));
        }

        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorBrush",
                typeof(Brush),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndicatorBrushProperty);
        }

        public static void SetIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorBrushProperty, value);
        }

        public static readonly DependencyProperty SelectedFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectedFontWeight",
                typeof(FontWeight),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(FontWeights.Medium));

        public static FontWeight GetSelectedFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(SelectedFontWeightProperty);
        }

        public static void SetSelectedFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedFontWeightProperty, value);
        }

        public static readonly DependencyProperty ShowExpanderProperty =
            DependencyProperty.RegisterAttached(
                "ShowExpander",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowExpander(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowExpanderProperty);
        }

        public static void SetShowExpander(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowExpanderProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingContentDisplayProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentDisplay",
                typeof(TreeTrailingContentDisplay),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(TreeTrailingContentDisplay.Always));

        public static TreeTrailingContentDisplay GetTrailingContentDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TreeTrailingContentDisplay)element.GetValue(TrailingContentDisplayProperty);
        }

        public static void SetTrailingContentDisplay(DependencyObject element, TreeTrailingContentDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentDisplayProperty, value);
        }

        #endregion Visual Feedback (Hover, Selection, Indicator, Expander)

        #region Interaction, Animation & MVVM SelectedItem

        public static readonly DependencyProperty IsExpandAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsExpandAnimationEnabled",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetIsExpandAnimationEnabled(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsExpandAnimationEnabledProperty);
        }

        public static void SetIsExpandAnimationEnabled(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsExpandAnimationEnabledProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ExpandOnClickProperty =
            DependencyProperty.RegisterAttached(
                "ExpandOnClick",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetExpandOnClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ExpandOnClickProperty);
        }

        public static void SetExpandOnClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ExpandOnClickProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty SelectOnRightClickProperty =
            DependencyProperty.RegisterAttached(
                "SelectOnRightClick",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetSelectOnRightClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(SelectOnRightClickProperty);
        }

        public static void SetSelectOnRightClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectOnRightClickProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty SuppressHorizontalAutoScrollProperty =
            DependencyProperty.RegisterAttached(
                "SuppressHorizontalAutoScroll",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetSuppressHorizontalAutoScroll(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(SuppressHorizontalAutoScrollProperty);
        }

        public static void SetSuppressHorizontalAutoScroll(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SuppressHorizontalAutoScrollProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty _isSelectionHookedProperty =
            DependencyProperty.RegisterAttached(
                "IsSelectionHooked",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        private static readonly DependencyProperty _isSyncingSelectionProperty =
            DependencyProperty.RegisterAttached(
                "IsSyncingSelection",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Двусторонняя привязка выбранного элемента для стандартного <see cref="TreeView"/>.
        /// </summary>
        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.RegisterAttached(
                "SelectedItem",
                typeof(object),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBindableSelectedItemChanged));

        public static object? GetSelectedItem(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(SelectedItemProperty);
        }

        public static void SetSelectedItem(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedItemProperty, value);
        }

        private static void OnBindableSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TreeView treeView)
                return;

            EnsureSelectionHooked(treeView);

            if ((bool)treeView.GetValue(_isSyncingSelectionProperty))
                return;

            SelectItemInTree(treeView, e.NewValue);
        }

        internal static void EnsureSelectionHooked(TreeView treeView)
        {
            if ((bool)treeView.GetValue(_isSelectionHookedProperty))
                return;

            treeView.SetValue(_isSelectionHookedProperty, BooleanBoxes.TrueBox);
            treeView.SelectedItemChanged += OnTreeViewSelectedItemChanged;
        }

        private static void OnTreeViewSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (sender is not TreeView treeView || (bool)treeView.GetValue(_isSyncingSelectionProperty))
                return;

            try
            {
                treeView.SetValue(_isSyncingSelectionProperty, BooleanBoxes.TrueBox);
                treeView.SetCurrentValue(SelectedItemProperty, e.NewValue);
            }
            finally
            {
                treeView.SetValue(_isSyncingSelectionProperty, BooleanBoxes.FalseBox);
            }
        }

        internal static void SelectItemInTree(TreeView treeView, object? targetItem)
        {
            if (Equals(treeView.SelectedItem, targetItem))
                return;

            if (targetItem is null)
            {
                ClearTreeSelection(treeView);
                return;
            }

            if (targetItem is TreeViewItem directContainer)
            {
                directContainer.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                return;
            }

            if (treeView.ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
            {
                treeView.Dispatcher.BeginInvoke(
                    DispatcherPriority.Loaded,
                    new Action(() =>
                    {
                        if (!Equals(treeView.SelectedItem, targetItem))
                            TrySelectGeneratedContainerRecursive(treeView, targetItem);
                    }));
                return;
            }

            TrySelectGeneratedContainerRecursive(treeView, targetItem);
        }

        private static void ClearTreeSelection(ItemsControl parent)
        {
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem container)
                    continue;

                if (container.IsSelected)
                {
                    container.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.FalseBox);
                    return;
                }

                if (container.HasItems)
                    ClearTreeSelection(container);
            }
        }

        private static bool TrySelectGeneratedContainerRecursive(ItemsControl parent, object targetItem)
        {
            if (parent.ItemContainerGenerator.ContainerFromItem(targetItem) is TreeViewItem directMatch)
            {
                directMatch.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                directMatch.BringIntoView();
                return true;
            }

            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is TreeViewItem childContainer &&
                    childContainer.HasItems &&
                    TrySelectGeneratedContainerRecursive(childContainer, targetItem))
                {
                    return true;
                }
            }

            return false;
        }

        private static DependencyObject? GetContainerAtIndex(ItemsControl parent, int index)
        {
            var rawItem = parent.Items[index];
            return rawItem is TreeViewItem direct
                ? direct
                : parent.ItemContainerGenerator.ContainerFromIndex(index);
        }

        #endregion Interaction, Animation & MVVM SelectedItem

        #region Node CheckBoxes & Tri-State Cascading

        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsThreeStateProperty =
            DependencyProperty.RegisterAttached(
                "IsThreeState",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsThreeState(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsThreeStateProperty);
        }

        public static void SetIsThreeState(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsThreeStateProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Автоматически синхронизировать состояние <see cref="TreeViewItemAssist.IsCheckedProperty"/>
        /// вниз по дочерним узлам и вверх к родителям (с поддержкой неопределенного состояния <c>null</c>).
        /// </summary>
        public static readonly DependencyProperty IsCheckBoxCascadingProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxCascading",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsCheckBoxCascading(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxCascadingProperty);
        }

        public static void SetIsCheckBoxCascading(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxCascadingProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCheckCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CheckCommandProperty);
        }

        public static void SetCheckCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandProperty, value);
        }

        internal static void NotifyItemCheckedChanged(TreeViewItem treeViewItem, bool? newValue)
        {
            var ownerTree = FindAncestorTreeView(treeViewItem);

            if (!_isCascadingCheckState && ownerTree is not null && GetIsCheckBoxCascading(ownerTree))
            {
                try
                {
                    _isCascadingCheckState = true;

                    if (newValue.HasValue)
                        SetDescendantsCheckedRecursive(treeViewItem, newValue.Value);

                    UpdateAncestorsCheckedState(treeViewItem);
                }
                finally
                {
                    _isCascadingCheckState = false;
                }
            }

            var dataItem = ResolveDataItem(treeViewItem);
            var args = new TreeViewItemCheckedChangedEventArgs(
                ItemCheckedChangedEvent,
                (object?)ownerTree ?? treeViewItem,
                treeViewItem,
                dataItem,
                newValue);
            treeViewItem.RaiseEvent(args);

            if (!_isCascadingCheckState)
            {
                var command = TreeViewItemAssist.GetCheckCommand(treeViewItem)
                              ?? (ownerTree is not null ? GetCheckCommand(ownerTree) : null);

                if (command is not null)
                {
                    var parameter = TreeViewItemAssist.GetCheckCommandParameter(treeViewItem) ?? dataItem;
                    if (command.CanExecute(parameter))
                        command.Execute(parameter);
                }
            }
        }

        private static void SetDescendantsCheckedRecursive(ItemsControl parent, bool isChecked)
        {
            var count = parent.Items.Count;
            var boxed = BooleanBoxes.Box(isChecked);

            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem child)
                    continue;

                child.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, boxed);

                if (child.HasItems)
                    SetDescendantsCheckedRecursive(child, isChecked);
            }
        }

        private static void UpdateAncestorsCheckedState(TreeViewItem changedItem)
        {
            var parent = ItemsControl.ItemsControlFromItemContainer(changedItem) as TreeViewItem;
            while (parent is not null)
            {
                var count = parent.Items.Count;
                var anyRealized = false;
                var allTrue = true;
                var allFalse = true;

                for (var i = 0; i < count; i++)
                {
                    if (GetContainerAtIndex(parent, i) is not TreeViewItem sibling)
                        continue;

                    anyRealized = true;
                    var state = TreeViewItemAssist.GetIsChecked(sibling);
                    if (state != true)
                        allTrue = false;
                    if (state != false)
                        allFalse = false;
                }

                if (anyRealized)
                {
                    bool? parentState = allTrue ? true : (allFalse ? false : null);
                    parent.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, BooleanBoxes.BoxNullable(parentState));
                }

                parent = ItemsControl.ItemsControlFromItemContainer(parent) as TreeViewItem;
            }
        }

        private static object? ResolveDataItem(TreeViewItem treeViewItem)
        {
            var parentItemsControl = ItemsControl.ItemsControlFromItemContainer(treeViewItem);
            if (parentItemsControl is null)
                return treeViewItem;

            var item = parentItemsControl.ItemContainerGenerator.ItemFromContainer(treeViewItem);
            return item == DependencyProperty.UnsetValue ? treeViewItem : item;
        }

        #endregion Node CheckBoxes & Tri-State Cascading

        #region Class Event Handlers

        private static void OnTreeViewItemMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 1 || sender is not TreeViewItem { IsEnabled: true, HasItems: true } treeViewItem)
                return;

            if (!IsWithinOwnHeaderRow(treeViewItem, e.OriginalSource as DependencyObject, out var headerRow))
                return;

            if (IsInteractiveDescendant(e.OriginalSource as DependencyObject, headerRow))
                return;

            var expandOnClick = GetExpandOnClick(treeViewItem);
            if (!expandOnClick)
            {
                var ownerTree = FindAncestorTreeView(treeViewItem);
                if (ownerTree is not null)
                    expandOnClick = GetExpandOnClick(ownerTree);
            }

            if (expandOnClick)
                treeViewItem.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.Box(!treeViewItem.IsExpanded));
        }

        private static void OnTreeViewItemPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not TreeViewItem { IsEnabled: true } treeViewItem)
                return;

            if (!IsWithinOwnHeaderRow(treeViewItem, e.OriginalSource as DependencyObject, out _))
                return;

            var ownerTree = FindAncestorTreeView(treeViewItem);
            var selectOnRightClick = ownerTree is not null
                ? GetSelectOnRightClick(ownerTree)
                : GetSelectOnRightClick(treeViewItem);

            if (selectOnRightClick && !treeViewItem.IsSelected)
            {
                treeViewItem.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                treeViewItem.Focus();
            }
        }

        private static void OnTreeViewItemPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is TreeViewItem treeViewItem && TreeViewItemAssist.GetIsKeyboardFocusVisible(treeViewItem))
                TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, false);
        }

        private static void OnTreeViewItemGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not TreeViewItem treeViewItem || !ReferenceEquals(e.NewFocus, treeViewItem))
                return;

            var fromKeyboard = InputManager.Current.MostRecentInputDevice is KeyboardDevice;
            TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, fromKeyboard);
        }

        private static void OnTreeViewItemLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is TreeViewItem treeViewItem)
                TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, false);
        }

        private static void OnTreeViewItemKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled || sender is not TreeViewItem { IsEnabled: true } treeViewItem)
                return;

            if (!ReferenceEquals(e.OriginalSource, treeViewItem))
                return;

            if (e.Key is Key.Up or Key.Down or Key.Left or Key.Right or Key.Home or Key.End)
                TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, true);

            if (e.Key == Key.Space && TreeViewItemAssist.GetIsCheckBoxVisible(treeViewItem))
            {
                var current = TreeViewItemAssist.GetIsChecked(treeViewItem);
                var next = current != true;
                treeViewItem.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, BooleanBoxes.Box(next));
                e.Handled = true;
            }
        }

        private static void OnTreeViewItemRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
        {
            if (_isBringingHeaderIntoView ||
                sender is not TreeViewItem treeViewItem ||
                !ReferenceEquals(e.TargetObject, treeViewItem))
            {
                return;
            }

            var ownerTree = FindAncestorTreeView(treeViewItem);
            var suppressHorizontal = ownerTree is not null
                ? GetSuppressHorizontalAutoScroll(ownerTree)
                : GetSuppressHorizontalAutoScroll(treeViewItem);

            if (!suppressHorizontal)
                return;

            if (treeViewItem.Template?.FindName(HeaderRowPartName, treeViewItem) is not FrameworkElement headerRow)
                return;

            e.Handled = true;

            try
            {
                _isBringingHeaderIntoView = true;
                var targetWidth = Math.Min(16.0, Math.Max(1.0, headerRow.ActualWidth));
                var targetHeight = Math.Max(1.0, headerRow.ActualHeight);
                headerRow.BringIntoView(new Rect(0.0, 0.0, targetWidth, targetHeight));
            }
            finally
            {
                _isBringingHeaderIntoView = false;
            }
        }

        internal static TreeView? FindAncestorTreeView(DependencyObject? current)
        {
            while (current is not null)
            {
                if (current is TreeView treeView)
                    return treeView;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        private static bool IsWithinOwnHeaderRow(
            TreeViewItem treeViewItem,
            DependencyObject? source,
            out DependencyObject? headerRow)
        {
            headerRow = treeViewItem.Template?.FindName(HeaderRowPartName, treeViewItem) as DependencyObject;
            if (source is null)
                return false;

            var stopAt = headerRow ?? treeViewItem;
            var current = source;

            while (current is not null)
            {
                if (ReferenceEquals(current, stopAt))
                    return true;

                // Отсекаем события, пришедшие из дочерних TreeViewItem поддерева
                if (current is TreeViewItem && !ReferenceEquals(current, treeViewItem))
                    return false;

                if (headerRow is not null && ReferenceEquals(current, treeViewItem))
                    return false;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        private static bool IsInteractiveDescendant(DependencyObject? current, DependencyObject? stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ButtonBase or TextBoxBase or Thumb)
                    return true;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        #endregion Class Event Handlers
    }
}