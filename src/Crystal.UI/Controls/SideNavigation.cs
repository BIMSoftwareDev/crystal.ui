using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public class SideNavigation : Control
    {
        private const string _navigationItemsControlName = "PART_NavigationItemsControl";

        protected ItemsControl? NavigationItemsControl;

        #region IconForegroundProperty

        public static readonly DependencyProperty IconForegroundProperty
            = DependencyProperty.Register(nameof(IconForeground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        public Brush IconForeground
        {
            get => (Brush)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        #endregion IconForegroundProperty

        #region LabelFontSizeProperty

        public static readonly DependencyProperty LabelFontSizeProperty
            = DependencyProperty.Register(nameof(LabelFontSize), typeof(double), typeof(SideNavigation), new PropertyMetadata(13.0, null));

        public double LabelFontSize
        {
            get => (double)GetValue(LabelFontSizeProperty);
            set => SetValue(LabelFontSizeProperty, value);
        }

        #endregion LabelFontSizeProperty

        #region LabelForegroundProperty

        public static readonly DependencyProperty LabelForegroundProperty
            = DependencyProperty.Register(nameof(LabelForeground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        public Brush LabelForeground
        {
            get => (Brush)GetValue(LabelForegroundProperty);
            set => SetValue(LabelForegroundProperty, value);
        }

        #endregion LabelForegroundProperty

        #region NavigationItemFeedback

        public static readonly DependencyProperty NavigationItemFeedbackProperty
            = DependencyProperty.Register(nameof(NavigationItemFeedback), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        public Brush NavigationItemFeedback
        {
            get => (Brush)GetValue(NavigationItemFeedbackProperty);
            set => SetValue(NavigationItemFeedbackProperty, value);
        }

        #endregion NavigationItemFeedback

        #region SelectionBackground

        public static readonly DependencyProperty SelectionBackgroundProperty
            = DependencyProperty.Register(nameof(SelectionBackground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        public Brush SelectionBackground
        {
            get => (Brush)GetValue(SelectionBackgroundProperty);
            set => SetValue(SelectionBackgroundProperty, value);
        }

        #endregion SelectionBackground

        #region SelectionBackgroundOpacity

        public static readonly DependencyProperty SelectionBackgroundOpacityProperty
            = DependencyProperty.Register(nameof(SelectionBackgroundOpacity), typeof(double), typeof(SideNavigation), new PropertyMetadata(0.08, null));

        public double SelectionBackgroundOpacity
        {
            get => (double)GetValue(SelectionBackgroundOpacityProperty);
            set => SetValue(SelectionBackgroundOpacityProperty, value);
        }

        #endregion SelectionBackgroundOpacity

        #region SelectionCornerRadius

        public static readonly DependencyProperty SelectionCornerRadiusProperty
            = DependencyProperty.Register(nameof(SelectionCornerRadius), typeof(CornerRadius), typeof(SideNavigation), new PropertyMetadata(new CornerRadius(8), null));

        public CornerRadius SelectionCornerRadius
        {
            get => (CornerRadius)GetValue(SelectionCornerRadiusProperty);
            set => SetValue(SelectionCornerRadiusProperty, value);
        }

        #endregion SelectionCornerRadius

        #region SelectionForeground

        public static readonly DependencyProperty SelectionForegroundProperty
            = DependencyProperty.Register(nameof(SelectionForeground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        public Brush SelectionForeground
        {
            get => (Brush)GetValue(SelectionForegroundProperty);
            set => SetValue(SelectionForegroundProperty, value);
        }

        #endregion SelectionForeground

        #region SelectionMargin

        public static readonly DependencyProperty SelectionMarginProperty
            = DependencyProperty.Register(nameof(SelectionMargin), typeof(Thickness), typeof(SideNavigation), new PropertyMetadata(new Thickness(0), null));

        public Thickness SelectionMargin
        {
            get => (Thickness)GetValue(SelectionMarginProperty);
            set => SetValue(SelectionMarginProperty, value);
        }

        #endregion SelectionMargin

        #region Items

        public static readonly DependencyProperty ItemsProperty
            = DependencyProperty.Register(nameof(Items), typeof(IList), typeof(SideNavigation), new PropertyMetadata(null, ItemsChangedHandler));

        public IList Items
        {
            get => (IList)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        #endregion Items

        #region SelectedItem

        public static readonly DependencyProperty SelectedItemProperty
            = DependencyProperty.Register(nameof(SelectedItem), typeof(INavigationItem), typeof(SideNavigation), new PropertyMetadata(null, SelectedItemChangedHandler));

        public INavigationItem? SelectedItem
        {
            get => (INavigationItem)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        #endregion SelectedItem

        #region NavigationItemSelectedCommand

        public static readonly DependencyProperty NavigationItemSelectedCommandProperty
            = DependencyProperty.Register(nameof(NavigationItemSelectedCommand), typeof(ICommand), typeof(SideNavigation), new PropertyMetadata(null, null));

        public ICommand NavigationItemSelectedCommand
        {
            get => (ICommand)GetValue(NavigationItemSelectedCommandProperty);
            set => SetValue(NavigationItemSelectedCommandProperty, value);
        }

        #endregion NavigationItemSelectedCommand

        #region WillSelectNavigationItemCommand

        public WillSelectNavigationItemCallbackAsync? WillSelectNavigationItemCallbackAsync { get; set; }

        public static readonly DependencyProperty WillSelectNavigationItemCommandProperty
            = DependencyProperty.Register(nameof(WillSelectNavigationItemCommand), typeof(ICommand), typeof(SideNavigation), new PropertyMetadata(null, null));

        public ICommand WillSelectNavigationItemCommand
        {
            get => (ICommand)GetValue(WillSelectNavigationItemCommandProperty);
            set => SetValue(WillSelectNavigationItemCommandProperty, value);
        }

        #endregion WillSelectNavigationItemCommand

        #region NavigationItemSelectedEvent

        public static readonly RoutedEvent NavigationItemSelectedEvent
            = EventManager.RegisterRoutedEvent(nameof(NavigationItemSelected), RoutingStrategy.Bubble, typeof(NavigationItemSelectedEventHandler), typeof(SideNavigation));

        public event NavigationItemSelectedEventHandler NavigationItemSelected
        {
            add => AddHandler(NavigationItemSelectedEvent, value);
            remove => RemoveHandler(NavigationItemSelectedEvent, value);
        }

        #endregion NavigationItemSelectedEvent

        #region WillSelectNavigationItemEvent

        public static readonly RoutedEvent WillSelectNavigationItemEvent
            = EventManager.RegisterRoutedEvent(nameof(WillSelectNavigationItem), RoutingStrategy.Bubble, typeof(WillSelectNavigationItemEventHandler), typeof(SideNavigation));

        public event WillSelectNavigationItemEventHandler WillSelectNavigationItem
        {
            add => AddHandler(WillSelectNavigationItemEvent, value);
            remove => RemoveHandler(WillSelectNavigationItemEvent, value);
        }

        #endregion WillSelectNavigationItemEvent

        static SideNavigation()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SideNavigation), new FrameworkPropertyMetadata(typeof(SideNavigation)));
        }

        public SideNavigation()
        {
            Loaded += LoadedHandler;
            Unloaded += UnloadedHandler;

            CommandBindings.Add(new CommandBinding(SideNavigationCommands.SelectNavigationItemCommand, SelectNavigationItemCommandHandlerAsync));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            NavigationItemsControl = Template.FindName(_navigationItemsControlName, this) as ItemsControl;
        }

        private void LoadedHandler(object sender, RoutedEventArgs args)
        {
            if (Items is ObservableCollection<INavigationItem> items)
            {
                items.CollectionChanged -= ItemsCollectionChanged;
                items.CollectionChanged += ItemsCollectionChanged;
            }

            InitItems(Items);
        }

        private void UnloadedHandler(object sender, RoutedEventArgs args)
        {
            if (Items is ObservableCollection<INavigationItem> items)
            {
                items.CollectionChanged -= ItemsCollectionChanged;
            }
        }

        private static void ItemsChangedHandler(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            (obj as SideNavigation)?.ItemsChangedHandler(args.OldValue, args.NewValue);
        }

        private void ItemsChangedHandler(object oldValue, object newValue)
        {
            if (oldValue is ObservableCollection<INavigationItem> oldItems)
            {
                oldItems.CollectionChanged -= ItemsCollectionChanged;
            }

            if (newValue is ObservableCollection<INavigationItem> newItems)
            {
                newItems.CollectionChanged += ItemsCollectionChanged;
            }

            InitItems(newValue as IList);
        }

        private void ItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
        {
            InitItems(Items);
        }

        private static void SelectedItemChangedHandler(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            (obj as SideNavigation)?.SelectedItemChangedHandler(args.NewValue as INavigationItem);
        }

        private void SelectedItemChangedHandler(INavigationItem? navigationItem)
        {
            if (NavigationItemsControl is { ItemsSource: not null })
            {
                foreach (INavigationItem item in NavigationItemsControl.ItemsSource)
                {
                    item.IsSelected = item == navigationItem;
                }
            }

            if (navigationItem != null)
            {
                NavigationItemSelectedEventArgs eventArgs = new(NavigationItemSelectedEvent, this, navigationItem);
                RaiseEvent(eventArgs);
            }

            if (NavigationItemSelectedCommand.CanExecute(navigationItem))
            {
                NavigationItemSelectedCommand.Execute(navigationItem);
            }
        }

        private async void SelectNavigationItemCommandHandlerAsync(object sender, ExecutedRoutedEventArgs args)
        {
            try
            {
                var navigationItemToSelect = args.Parameter as INavigationItem;

                WillSelectNavigationItemEventArgs eventArgs = new(WillSelectNavigationItemEvent, this, SelectedItem, navigationItemToSelect);
                RaiseEvent(eventArgs);

                if (WillSelectNavigationItemCommand != null && WillSelectNavigationItemCommand.CanExecute(eventArgs))
                {
                    WillSelectNavigationItemCommand.Execute(eventArgs);
                }

                if (!eventArgs.Cancel && (WillSelectNavigationItemCallbackAsync == null || !(await WillSelectNavigationItemCallbackAsync(SelectedItem, navigationItemToSelect))))
                {
                    SelectedItem = navigationItemToSelect;
                }
            }
            catch (Exception ex)
            {
                // async void: an exception in the command handler would otherwise crash the whole process.
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }

        protected virtual void InitItems(IList? values)
        {
            if (NavigationItemsControl == null)
                return;

            IList<INavigationItem> navigationItems = new List<INavigationItem>();

            if (values != null)
            {
                foreach (var item in values)
                {
                    if (item is INavigationItem navigationItem)
                    {
                        navigationItems.Add(navigationItem);
                    }
                }
            }

            NavigationItemsControl.ItemsSource = navigationItems;

            var selectedItem = navigationItems.FirstOrDefault(item => item.IsSelected);

            if (selectedItem != null)
            {
                if (SelectedItem != selectedItem)
                {
                    SelectedItem = selectedItem;
                }
            }
            else
            {
                SelectedItem = null;
            }
        }
    }

    public class WillSelectNavigationItemEventArgs(
        RoutedEvent routedEvent,
        object source,
        INavigationItem? currentNavigationItem,
        INavigationItem? navigationToSelect)
        : RoutedEventArgs(routedEvent, source)
    {
        public bool Cancel { get; set; } = false;
        public INavigationItem? CurrentNavigationItem { get; private set; } = currentNavigationItem;
        public INavigationItem? NavigationItemToSelect { get; private set; } = navigationToSelect;
    }

    public delegate void WillSelectNavigationItemEventHandler(object sender, WillSelectNavigationItemEventArgs args);

    public delegate Task<bool> WillSelectNavigationItemCallbackAsync(INavigationItem? currentNavigationItem, INavigationItem? navigationToSelect);

    public class NavigationItemSelectedEventArgs(RoutedEvent routedEvent, object source, INavigationItem navigationItem)
        : RoutedEventArgs(routedEvent, source)
    {
        public INavigationItem NavigationItem { get; private set; } = navigationItem;
    }

    public delegate void NavigationItemSelectedEventHandler(object sender, NavigationItemSelectedEventArgs args);
}