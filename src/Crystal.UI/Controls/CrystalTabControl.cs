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
    /// Extended <see cref="TabControl"/> with optional caching of the tab visual tree
    /// without unloading state (<see cref="IsContentCached"/>) and with tab close event support.
    /// </summary>
    [TemplatePart(Name = ItemsHolderPartName, Type = typeof(Panel))]
    [TemplatePart(Name = SelectedContentHostPartName, Type = typeof(ContentPresenter))]
    public class CrystalTabControl : TabControl
    {
        /// <summary>Name of the template panel that holds the cached content presenters (<c>PART_ItemsHolder</c>).</summary>
        public const string ItemsHolderPartName = "PART_ItemsHolder";
        /// <summary>Name of the template content presenter used when tab content is not cached (<c>PART_SelectedContentHost</c>).</summary>
        public const string SelectedContentHostPartName = "PART_SelectedContentHost";

        private Panel? _itemsHolderPanel;
        private ContentPresenter? _selectedContentHost;
        private readonly Dictionary<TabItem, ContentPresenter> _cachedPresenters = new();
        private bool _waitingForContainers;

        /// <summary>Identifies the <c>TabItemClosing</c> routed event.</summary>
        public static readonly RoutedEvent TabItemClosingEvent =
            TabAssist.TabItemClosingEvent.AddOwner(typeof(CrystalTabControl));

        /// <summary>Identifies the <c>TabItemClosed</c> routed event.</summary>
        public static readonly RoutedEvent TabItemClosedEvent =
            TabAssist.TabItemClosedEvent.AddOwner(typeof(CrystalTabControl));

        static CrystalTabControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalTabControl),
                new FrameworkPropertyMetadata(typeof(CrystalTabControl)));
        }

        /// <summary>Initializes a new instance of the <c>CrystalTabControl</c> class and listens to the generation of its tab containers.</summary>
        public CrystalTabControl()
        {
            ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
        }

        /// <summary>Occurs before a tab is closed; setting <c>Cancel</c> in the event arguments keeps the tab open.</summary>
        public event EventHandler<TabItemClosingEventArgs> TabItemClosing
        {
            add => AddHandler(TabItemClosingEvent, value);
            remove => RemoveHandler(TabItemClosingEvent, value);
        }

        /// <summary>Occurs after a tab has been closed.</summary>
        public event EventHandler<TabItemClosedEventArgs> TabItemClosed
        {
            add => AddHandler(TabItemClosedEvent, value);
            remove => RemoveHandler(TabItemClosedEvent, value);
        }

        /// <summary>Identifies the <c>IsContentCached</c> dependency property.</summary>
        public static readonly DependencyProperty IsContentCachedProperty =
            DependencyProperty.Register(
                nameof(IsContentCached),
                typeof(bool),
                typeof(CrystalTabControl),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox, OnIsContentCachedChanged));

        /// <summary>
        /// Whether the created visual trees of visited tabs are kept in memory when switching.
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

        /// <summary>Finds the items holder and the selected content host template parts and switches the host to the caching mode of the control.</summary>
        public override void OnApplyTemplate()
        {
            ClearCachedPresenters();

            base.OnApplyTemplate();

            _itemsHolderPanel = GetTemplateChild(ItemsHolderPartName) as Panel;
            _selectedContentHost = GetTemplateChild(SelectedContentHostPartName) as ContentPresenter;

            SyncHostMode();
        }

        /// <summary>Creates the automation peer of the tab control.</summary>
        protected override AutomationPeer OnCreateAutomationPeer()
            => new CrystalTabControlAutomationPeer(this);

        /// <summary>Updates the cached content of the newly selected tab when content caching is on.</summary>
        /// <param name="e">The event data of the selection change.</param>
        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            base.OnSelectionChanged(e);

            if (IsContentCached)
                UpdateSelectedCachedContent();
        }

        /// <summary>Clears the cached presenters when the items source changes and refreshes the content of the selected tab.</summary>
        /// <param name="oldValue">The previous items source.</param>
        /// <param name="newValue">The new items source.</param>
        protected override void OnItemsSourceChanged(IEnumerable oldValue, IEnumerable newValue)
        {
            ClearCachedPresenters();
            base.OnItemsSourceChanged(oldValue, newValue);

            if (IsContentCached)
                UpdateSelectedCachedContent();
        }

        /// <summary>Keeps the cached presenters in step with the tabs: drops the ones of removed tabs and refreshes the content of the selected tab.</summary>
        /// <param name="e">The event data of the collection change.</param>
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

        /// <summary>Refreshes the fallback content templates of the cached presenters when a content template property of the tab control changes.</summary>
        /// <param name="e">The event data of the property change.</param>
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
                // Disable the built-in PART_SelectedContentHost so that direct UIElement children inside TabItem.Content
                // not get a conflict of two visual parents.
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

                // Waiting state (round-15 F15-CMP-06): no realized selection yet, so no
                // cached presenter may stay visible showing stale content.
                foreach (var pair in _cachedPresenters)
                {
                    if (pair.Value.Visibility != Visibility.Collapsed)
                        pair.Value.Visibility = Visibility.Collapsed;
                }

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

            // Liveness is keyed on realized containers below, so pruning is only sound
            // once generation has completed (round-15 F15-CMP-06): until then a tab that
            // exists in Items but is not generated yet would lose its cached presenter
            // and its kept-without-unloading content state. Pruning resumes on the next
            // generation-completed pass.
            if (ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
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