using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Расширенный <see cref="TabControl"/> с опциональным кэшированием визуального дерева вкладок
    /// без выгрузки состояния (<see cref="IsContentCached"/>) и поддержкой событий закрытия вкладок.
    /// </summary>
    [TemplatePart(Name = ItemsHolderPartName, Type = typeof(Panel))]
    [TemplatePart(Name = SelectedContentHostPartName, Type = typeof(ContentPresenter))]
    public class CrystalTabControl : TabControl
    {
        public const string ItemsHolderPartName = "PART_ItemsHolder";
        public const string SelectedContentHostPartName = "PART_SelectedContentHost";

        private Panel? _itemsHolderPanel;
        private ContentPresenter? _selectedContentHost;
        private readonly Dictionary<TabItem, ContentPresenter> _cachedPresenters = new();
        private bool _waitingForContainers;

        public static readonly RoutedEvent TabItemClosingEvent =
            TabAssist.TabItemClosingEvent.AddOwner(typeof(CrystalTabControl));

        public static readonly RoutedEvent TabItemClosedEvent =
            TabAssist.TabItemClosedEvent.AddOwner(typeof(CrystalTabControl));

        static CrystalTabControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalTabControl),
                new FrameworkPropertyMetadata(typeof(CrystalTabControl)));
        }

        public CrystalTabControl()
        {
            ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
        }

        public event EventHandler<TabItemClosingEventArgs> TabItemClosing
        {
            add => AddHandler(TabItemClosingEvent, value);
            remove => RemoveHandler(TabItemClosingEvent, value);
        }

        public event EventHandler<TabItemClosedEventArgs> TabItemClosed
        {
            add => AddHandler(TabItemClosedEvent, value);
            remove => RemoveHandler(TabItemClosedEvent, value);
        }

        public static readonly DependencyProperty IsContentCachedProperty =
            DependencyProperty.Register(
                nameof(IsContentCached),
                typeof(bool),
                typeof(CrystalTabControl),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox, OnIsContentCachedChanged));

        /// <summary>
        /// Сохранять ли созданные визуальные деревья посещенных вкладок в памяти при переключении.
        /// </summary>
        public bool IsContentCached
        {
            get => (bool)GetValue(IsContentCachedProperty);
            set => SetValue(IsContentCachedProperty, TabAssist.BooleanBoxes.Box(value));
        }

        private static void OnIsContentCachedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CrystalTabControl control)
                control.SyncHostMode();
        }

        public override void OnApplyTemplate()
        {
            ClearCachedPresenters();

            base.OnApplyTemplate();

            _itemsHolderPanel = GetTemplateChild(ItemsHolderPartName) as Panel;
            _selectedContentHost = GetTemplateChild(SelectedContentHostPartName) as ContentPresenter;

            SyncHostMode();
        }

        protected override AutomationPeer OnCreateAutomationPeer()
            => new CrystalTabControlAutomationPeer(this);

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            base.OnSelectionChanged(e);

            if (IsContentCached)
                UpdateSelectedCachedContent();
        }

        protected override void OnItemsSourceChanged(IEnumerable oldValue, IEnumerable newValue)
        {
            ClearCachedPresenters();
            base.OnItemsSourceChanged(oldValue, newValue);

            if (IsContentCached)
                UpdateSelectedCachedContent();
        }

        protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);

            if (!IsContentCached || _itemsHolderPanel is null)
                return;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Reset:
                    PruneOrphanedPresenters();
                    UpdateSelectedCachedContent();
                    break;

                case NotifyCollectionChangedAction.Remove:
                case NotifyCollectionChangedAction.Replace:
                    PruneOrphanedPresenters();
                    UpdateSelectedCachedContent();
                    break;

                case NotifyCollectionChangedAction.Add:
                    UpdateSelectedCachedContent();
                    break;
            }
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (IsContentCached &&
                (e.Property == ContentTemplateProperty ||
                 e.Property == ContentTemplateSelectorProperty ||
                 e.Property == ContentStringFormatProperty))
            {
                RefreshFallbackContentTemplates();
            }
        }

        internal ContentPresenter? FindChildContentPresenter(object? data, TabItem? tabItem = null)
        {
            if (!IsContentCached || _itemsHolderPanel is null)
                return null;

            if (tabItem is not null && _cachedPresenters.TryGetValue(tabItem, out var direct))
                return direct;

            if (data is TabItem dataAsTab && _cachedPresenters.TryGetValue(dataAsTab, out var byDataTab))
                return byDataTab;

            foreach (var pair in _cachedPresenters)
            {
                if (ReferenceEquals(pair.Key.Content, data) || Equals(pair.Key.DataContext, data))
                    return pair.Value;
            }

            return null;
        }

        private void SyncHostMode()
        {
            if (_itemsHolderPanel is null)
                return;

            if (IsContentCached)
            {
                // Отключаем штатный PART_SelectedContentHost, чтобы прямые UIElement внутри TabItem.Content
                // не получали конфликт двух визуальных родителей.
                if (_selectedContentHost is not null)
                {
                    BindingOperations.ClearBinding(_selectedContentHost, ContentPresenter.ContentProperty);
                    _selectedContentHost.Content = null;
                    _selectedContentHost.Visibility = Visibility.Collapsed;
                }

                _itemsHolderPanel.Visibility = Visibility.Visible;
                UpdateSelectedCachedContent();
            }
            else
            {
                ClearCachedPresenters();
                _itemsHolderPanel.Visibility = Visibility.Collapsed;

                if (_selectedContentHost is not null)
                {
                    _selectedContentHost.Visibility = Visibility.Visible;
                    _selectedContentHost.SetBinding(
                        ContentPresenter.ContentProperty,
                        new Binding(nameof(SelectedContent)) { Source = this });
                }
            }
        }

        private void OnGeneratorStatusChanged(object? sender, EventArgs e)
        {
            if (_waitingForContainers && ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
            {
                _waitingForContainers = false;
                if (IsContentCached)
                    UpdateSelectedCachedContent();
            }
        }

        private void UpdateSelectedCachedContent()
        {
            if (!IsContentCached || _itemsHolderPanel is null)
                return;

            var selectedTab = GetSelectedTabItem();
            if (selectedTab is null && SelectedItem is not null && ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
            {
                _waitingForContainers = true;
                return;
            }

            foreach (var pair in _cachedPresenters)
            {
                if (!ReferenceEquals(pair.Key, selectedTab) && pair.Value.Visibility != Visibility.Collapsed)
                    pair.Value.Visibility = Visibility.Collapsed;
            }

            if (selectedTab is null)
                return;

            var presenter = GetOrCreateCachedPresenter(selectedTab);
            if (presenter.Visibility != Visibility.Visible)
                presenter.Visibility = Visibility.Visible;
        }

        private ContentPresenter GetOrCreateCachedPresenter(TabItem tabItem)
        {
            if (_cachedPresenters.TryGetValue(tabItem, out var existing))
            {
                ApplyPresenterTemplateFallbacks(tabItem, existing);
                return existing;
            }

            var presenter = new ContentPresenter
            {
                Visibility = Visibility.Collapsed,
                SnapsToDevicePixels = SnapsToDevicePixels,
                UseLayoutRounding = UseLayoutRounding
            };

            presenter.SetBinding(ContentPresenter.ContentProperty, new Binding(nameof(TabItem.Content)) { Source = tabItem });
            presenter.SetBinding(HorizontalAlignmentProperty, new Binding(nameof(TabItem.HorizontalContentAlignment)) { Source = tabItem });
            presenter.SetBinding(VerticalAlignmentProperty, new Binding(nameof(TabItem.VerticalContentAlignment)) { Source = tabItem });

            ApplyPresenterTemplateFallbacks(tabItem, presenter);

            _cachedPresenters[tabItem] = presenter;
            _itemsHolderPanel!.Children.Add(presenter);
            return presenter;
        }

        private void ApplyPresenterTemplateFallbacks(TabItem tabItem, ContentPresenter presenter)
        {
            presenter.ContentTemplate = tabItem.ContentTemplate ?? ContentTemplate;
            presenter.ContentTemplateSelector = tabItem.ContentTemplateSelector ?? ContentTemplateSelector;
            presenter.ContentStringFormat = tabItem.ContentStringFormat ?? ContentStringFormat;
        }

        private void RefreshFallbackContentTemplates()
        {
            if (!IsContentCached)
                return;

            foreach (var pair in _cachedPresenters)
                ApplyPresenterTemplateFallbacks(pair.Key, pair.Value);
        }

        private TabItem? GetSelectedTabItem()
        {
            var selectedItem = SelectedItem;
            if (selectedItem is null)
                return null;

            if (selectedItem is TabItem directTab)
                return directTab;

            return ItemContainerGenerator.ContainerFromIndex(SelectedIndex) as TabItem
                   ?? ItemContainerGenerator.ContainerFromItem(selectedItem) as TabItem;
        }

        private void PruneOrphanedPresenters()
        {
            if (_cachedPresenters.Count == 0)
                return;

            var liveTabs = new HashSet<TabItem>();
            for (var i = 0; i < Items.Count; i++)
            {
                var tab = Items[i] as TabItem ?? ItemContainerGenerator.ContainerFromIndex(i) as TabItem;
                if (tab is not null)
                    liveTabs.Add(tab);
            }

            List<TabItem>? toRemove = null;
            foreach (var pair in _cachedPresenters)
            {
                if (!liveTabs.Contains(pair.Key))
                {
                    toRemove ??= [];
                    toRemove.Add(pair.Key);
                }
            }

            if (toRemove is null)
                return;

            for (var i = 0; i < toRemove.Count; i++)
            {
                var key = toRemove[i];
                if (_cachedPresenters.TryGetValue(key, out var presenter))
                {
                    DetachPresenter(presenter);
                    _cachedPresenters.Remove(key);
                }
            }
        }

        private void ClearCachedPresenters()
        {
            if (_cachedPresenters.Count == 0)
            {
                _itemsHolderPanel?.Children.Clear();
                return;
            }

            foreach (var pair in _cachedPresenters)
                DetachPresenter(pair.Value);

            _cachedPresenters.Clear();
            _itemsHolderPanel?.Children.Clear();
        }

        private void DetachPresenter(ContentPresenter presenter)
        {
            BindingOperations.ClearAllBindings(presenter);
            presenter.Content = null;
            presenter.ContentTemplate = null;
            presenter.ContentTemplateSelector = null;
            _itemsHolderPanel?.Children.Remove(presenter);
        }
    }
}