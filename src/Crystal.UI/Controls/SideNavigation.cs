using System.Collections;
using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Vertical navigation control that shows a list of navigation items with an icon and a label and keeps one of them selected.
    /// </summary>
    public class SideNavigation : Control
    {
        private const string _navigationItemsControlName = "PART_NavigationItemsControl";

        /// <summary>
        /// Items control of the template that hosts the navigation items; filled from <c>Items</c>.
        /// </summary>
        protected ItemsControl? NavigationItemsControl;

        #region IconForegroundProperty

        /// <summary>
        /// Identifies the <c>IconForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty
            = DependencyProperty.Register(nameof(IconForeground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Brush of the navigation item icons; when <c>null</c> the theme foreground is used.
        /// </summary>
        [Obsolete("Not consumed by the item template since 1.4.0 (icons inherit the item Foreground, including the selected state). Scheduled for removal in 2.0.")]
        public Brush IconForeground
        {
            get => (Brush)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        #endregion IconForegroundProperty

        #region LabelFontSizeProperty

        /// <summary>
        /// Identifies the <c>LabelFontSize</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LabelFontSizeProperty
            = DependencyProperty.Register(nameof(LabelFontSize), typeof(double), typeof(SideNavigation), new PropertyMetadata(13.0, null));

        /// <summary>
        /// Font size of the navigation item labels, in device-independent pixels. 13 by default.
        /// </summary>
        public double LabelFontSize
        {
            get => (double)GetValue(LabelFontSizeProperty);
            set => SetValue(LabelFontSizeProperty, value);
        }

        #endregion LabelFontSizeProperty

        #region LabelForegroundProperty

        /// <summary>
        /// Identifies the <c>LabelForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LabelForegroundProperty
            = DependencyProperty.Register(nameof(LabelForeground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Brush of the navigation item labels; when <c>null</c> the theme foreground is used.
        /// </summary>
        public Brush LabelForeground
        {
            get => (Brush)GetValue(LabelForegroundProperty);
            set => SetValue(LabelForegroundProperty, value);
        }

        #endregion LabelForegroundProperty

        #region NavigationItemFeedback

        /// <summary>
        /// Identifies the <c>NavigationItemFeedback</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty NavigationItemFeedbackProperty
            = DependencyProperty.Register(nameof(NavigationItemFeedback), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Brush of the hover feedback behind a navigation item; when <c>null</c> the theme hover brush is used.
        /// </summary>
        public Brush NavigationItemFeedback
        {
            get => (Brush)GetValue(NavigationItemFeedbackProperty);
            set => SetValue(NavigationItemFeedbackProperty, value);
        }

        #endregion NavigationItemFeedback

        #region SelectionBackground

        /// <summary>
        /// Identifies the <c>SelectionBackground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectionBackgroundProperty
            = DependencyProperty.Register(nameof(SelectionBackground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Brush of the background of the selected navigation item; when <c>null</c> the theme accent brush is used.
        /// </summary>
        public Brush SelectionBackground
        {
            get => (Brush)GetValue(SelectionBackgroundProperty);
            set => SetValue(SelectionBackgroundProperty, value);
        }

        #endregion SelectionBackground

        #region SelectionBackgroundOpacity

        /// <summary>
        /// Identifies the <c>SelectionBackgroundOpacity</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectionBackgroundOpacityProperty
            = DependencyProperty.Register(nameof(SelectionBackgroundOpacity), typeof(double), typeof(SideNavigation), new PropertyMetadata(0.08, null));

        /// <summary>
        /// Opacity of <c>SelectionBackground</c> on the selected item. 0.08 by default.
        /// </summary>
        [Obsolete("Not consumed by the item template (the selected background is the opaque SelectionBackground brush). Scheduled for removal in 2.0.")]
        public double SelectionBackgroundOpacity
        {
            get => (double)GetValue(SelectionBackgroundOpacityProperty);
            set => SetValue(SelectionBackgroundOpacityProperty, value);
        }

        #endregion SelectionBackgroundOpacity

        #region SelectionCornerRadius

        /// <summary>
        /// Identifies the <c>SelectionCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectionCornerRadiusProperty
            = DependencyProperty.Register(nameof(SelectionCornerRadius), typeof(CornerRadius), typeof(SideNavigation), new PropertyMetadata(new CornerRadius(8), null));

        /// <summary>
        /// Corner radius of the selection marker of the selected navigation item. 8 by default.
        /// </summary>
        public CornerRadius SelectionCornerRadius
        {
            get => (CornerRadius)GetValue(SelectionCornerRadiusProperty);
            set => SetValue(SelectionCornerRadiusProperty, value);
        }

        #endregion SelectionCornerRadius

        #region SelectionForeground

        /// <summary>
        /// Identifies the <c>SelectionForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectionForegroundProperty
            = DependencyProperty.Register(nameof(SelectionForeground), typeof(Brush), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Brush of the icon and label of the selected navigation item; when <c>null</c> the theme accent foreground is used.
        /// </summary>
        public Brush SelectionForeground
        {
            get => (Brush)GetValue(SelectionForegroundProperty);
            set => SetValue(SelectionForegroundProperty, value);
        }

        #endregion SelectionForeground

        #region SelectionMargin

        /// <summary>
        /// Identifies the <c>SelectionMargin</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectionMarginProperty
            = DependencyProperty.Register(nameof(SelectionMargin), typeof(Thickness), typeof(SideNavigation), new PropertyMetadata(new Thickness(0), null));

        /// <summary>
        /// Margin of the selection marker inside the navigation item.
        /// </summary>
        public Thickness SelectionMargin
        {
            get => (Thickness)GetValue(SelectionMarginProperty);
            set => SetValue(SelectionMarginProperty, value);
        }

        #endregion SelectionMargin

        #region Items

        /// <summary>
        /// Identifies the <c>Items</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ItemsProperty
            = DependencyProperty.Register(nameof(Items), typeof(IList), typeof(SideNavigation), new PropertyMetadata(null, ItemsChangedHandler));

        /// <summary>
        /// Navigation items shown by the control.
        /// </summary>
        public IList Items
        {
            get => (IList)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        #endregion Items

        #region SelectedItem

        /// <summary>
        /// Identifies the <c>SelectedItem</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectedItemProperty
            = DependencyProperty.Register(nameof(SelectedItem), typeof(INavigationItem), typeof(SideNavigation), new PropertyMetadata(null, SelectedItemChangedHandler));

        /// <summary>
        /// Navigation item that is currently selected, or <c>null</c> when nothing is selected.
        /// Programmatic assignment applies directly (it bypasses the WillSelect veto chain),
        /// but a non-selectable item can never become the selection: assigning one is
        /// rejected and the previous selection is kept (round-12 F12-CMP-04).
        /// </summary>
        public INavigationItem? SelectedItem
        {
            get => (INavigationItem)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        #endregion SelectedItem

        #region NavigationItemSelectedCommand

        /// <summary>
        /// Identifies the <c>NavigationItemSelectedCommand</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty NavigationItemSelectedCommandProperty
            = DependencyProperty.Register(nameof(NavigationItemSelectedCommand), typeof(ICommand), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Command executed with the selected navigation item as its parameter after the selection has changed.
        /// </summary>
        public ICommand NavigationItemSelectedCommand
        {
            get => (ICommand)GetValue(NavigationItemSelectedCommandProperty);
            set => SetValue(NavigationItemSelectedCommandProperty, value);
        }

        #endregion NavigationItemSelectedCommand

        #region WillSelectNavigationItemCommand

        /// <summary>
        /// Asynchronous callback that runs before the selection changes; returning <c>false</c> cancels the selection.
        /// </summary>
        public WillSelectNavigationItemCallbackAsync? WillSelectNavigationItemCallbackAsync { get; set; }

        /// <summary>
        /// Identifies the <c>WillSelectNavigationItemCommand</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty WillSelectNavigationItemCommandProperty
            = DependencyProperty.Register(nameof(WillSelectNavigationItemCommand), typeof(ICommand), typeof(SideNavigation), new PropertyMetadata(null, null));

        /// <summary>
        /// Command executed before the selection changes; it receives the <c>WillSelectNavigationItemEventArgs</c> of the pending selection.
        /// </summary>
        public ICommand WillSelectNavigationItemCommand
        {
            get => (ICommand)GetValue(WillSelectNavigationItemCommandProperty);
            set => SetValue(WillSelectNavigationItemCommandProperty, value);
        }

        #endregion WillSelectNavigationItemCommand

        #region NavigationItemSelectedEvent

        /// <summary>
        /// Identifies the <c>NavigationItemSelected</c> routed event.
        /// </summary>
        public static readonly RoutedEvent NavigationItemSelectedEvent
            = EventManager.RegisterRoutedEvent(nameof(NavigationItemSelected), RoutingStrategy.Bubble, typeof(NavigationItemSelectedEventHandler), typeof(SideNavigation));

        /// <summary>
        /// Occurs after a navigation item has been selected.
        /// </summary>
        public event NavigationItemSelectedEventHandler NavigationItemSelected
        {
            add => AddHandler(NavigationItemSelectedEvent, value);
            remove => RemoveHandler(NavigationItemSelectedEvent, value);
        }

        #endregion NavigationItemSelectedEvent

        #region WillSelectNavigationItemEvent

        /// <summary>
        /// Identifies the <c>WillSelectNavigationItem</c> routed event.
        /// </summary>
        public static readonly RoutedEvent WillSelectNavigationItemEvent
            = EventManager.RegisterRoutedEvent(nameof(WillSelectNavigationItem), RoutingStrategy.Bubble, typeof(WillSelectNavigationItemEventHandler), typeof(SideNavigation));

        /// <summary>
        /// Occurs before the selection changes; the handler can cancel the pending selection.
        /// </summary>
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

        private bool _isApplyingSelection;

        // True while a rejected SelectedItem assignment restores the previous selection inside
        // SelectedItemChangedHandler (round-13 F13-CMP-01): the restore re-enters the handler
        // synchronously and must sync item toggles without re-firing the selection event/command.
        private bool _isRestoringSelection;

        private bool _isReassertingToggle;
        private bool _isSelectingNavigationItem;
        private bool _hasPendingNavigationRequest;
        private INavigationItem? _pendingNavigationItem;
        private ToggleButton? _pendingToggleButton;

        // Items whose IsSelected the host currently reconciles (round-11 CMP-04).
        private readonly List<INavigationItem> _trackedItems = [];

        /// <summary>
        /// Initializes a new instance of the <c>SideNavigation</c> class and binds the selection command.
        /// </summary>
        public SideNavigation()
        {
            Loaded += LoadedHandler;
            Unloaded += UnloadedHandler;

            CommandBindings.Add(new CommandBinding(SideNavigationCommands.SelectNavigationItemCommand, SelectNavigationItemCommandHandlerAsync));

            // The item toggles are the selection input: Checked/Unchecked bubble here from the
            // item templates and funnel through the same selection logic as the command, so
            // keyboard and UIA Toggle activation select exactly like a mouse click.
            AddHandler(ToggleButton.CheckedEvent, new RoutedEventHandler(OnNavigationItemToggleAsync));
            AddHandler(ToggleButton.UncheckedEvent, new RoutedEventHandler(OnNavigationItemToggleAsync));
        }

        /// <summary>
        /// Applies the control template: finds the items control and fills it with the navigation items of the template.
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            var previousControl = NavigationItemsControl;
            NavigationItemsControl = Template.FindName(_navigationItemsControlName, this) as ItemsControl;

            // Re-templating does not re-fire Loaded (round-14 F14-CMP-04): a swapped items
            // control must receive the current items immediately or the host renders empty
            // until the next reload. InitItems is virtual, so NavigationRail re-hooks its
            // container generator for the new control from here as well.
            if (NavigationItemsControl is not null &&
                !ReferenceEquals(previousControl, NavigationItemsControl) &&
                Items is not null)
            {
                InitItems(Items);
            }
        }

        private void LoadedHandler(object sender, RoutedEventArgs args)
        {
            _isUnloadedSuspended = false;
            // Subscribe through INotifyCollectionChanged, not the exact generic instantiation
            // (round-13 F13-CMP-06): an ObservableCollection<FirstLevelNavigationItem> (the rail's
            // natural shape) must re-run InitItems on Add/Remove just like
            // ObservableCollection<INavigationItem> does.
            if (Items is INotifyCollectionChanged items)
            {
                items.CollectionChanged -= ItemsCollectionChanged;
                items.CollectionChanged += ItemsCollectionChanged;
            }

            InitItems(Items);
        }

        private void UnloadedHandler(object sender, RoutedEventArgs args)
        {
            _isUnloadedSuspended = true;
            if (Items is INotifyCollectionChanged items)
            {
                items.CollectionChanged -= ItemsCollectionChanged;
            }

            UntrackItems();
        }

        private static void ItemsChangedHandler(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            (obj as SideNavigation)?.ItemsChangedHandler(args.OldValue, args.NewValue);
        }

        private void ItemsChangedHandler(object oldValue, object newValue)
        {
            if (oldValue is INotifyCollectionChanged oldItems)
            {
                oldItems.CollectionChanged -= ItemsCollectionChanged;
            }

            // Round-19 F19-ARCH-02: after an unload (until the next load) the
            // new collection is neither observed nor materialized;
            // LoadedHandler subscribes the current Items and inits on load.
            if (_isUnloadedSuspended)
            {
                return;
            }

            if (newValue is INotifyCollectionChanged newItems)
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
            (obj as SideNavigation)?.SelectedItemChangedHandler(args.NewValue as INavigationItem, args.OldValue as INavigationItem);
        }

        private void SelectedItemChangedHandler(INavigationItem? navigationItem, INavigationItem? previousItem)
        {
            if (navigationItem is { } rejected && !rejected.IsSelectable)
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: ignoring the selection of the non-selectable navigation item '{rejected.GetType().Name}'.");
                // Round-13 F13-CMP-01: the previous item may itself have become non-selectable
                // at runtime (its flip is reconciled by OnNavigationItemPropertyChanged, but a
                // programmatic assignment can land in between). Restoring it unconditionally
                // ping-ponged between two non-selectable items until the stack overflowed.
                // Restore only a selectable previous item (or clear); the restore is the
                // application of the kept selection, not a fresh one, so it must not re-fire
                // NavigationItemSelected / the command.
                var restored = previousItem is { IsSelectable: true } selectablePrevious ? selectablePrevious : null;
                _isRestoringSelection = true;
                try
                {
                    SelectedItem = restored;
                }
                catch (Exception ex)
                {
                    // Fault isolation (round-16 F16-CMP-06): a throwing item setter must
                    // not escape this DP callback with the selection half-applied;
                    // trace, then fall back to clearing the selection.
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: restoring the previous navigation selection threw: {ex}");
                    try
                    {
                        SelectedItem = null;
                    }
                    catch (Exception clearEx)
                    {
                        System.Diagnostics.Trace.TraceError($"Crystal.UI: clearing the navigation selection after a failed restore threw: {clearEx}");
                    }
                }
                finally
                {
                    _isRestoringSelection = false;
                }

                return;
            }

            if (NavigationItemsControl is { ItemsSource: not null })
            {
                // Binding pushes from these assignments raise Checked/Unchecked on the item
                // toggles; the funnel must not treat the application of a selection as input.
                _isApplyingSelection = true;
                try
                {
                    foreach (INavigationItem item in NavigationItemsControl.ItemsSource)
                    {
                        try
                        {
                            item.IsSelected = item == navigationItem;
                        }
                        catch (Exception ex)
                        {
                            // Per-item isolation (round-16 F16-CMP-06): one throwing
                            // setter is traced and skipped, the rest still apply.
                            System.Diagnostics.Trace.TraceError($"Crystal.UI: applying a navigation selection threw for an item: {ex}");
                        }
                    }
                }
                finally
                {
                    _isApplyingSelection = false;
                }
            }

            if (_isRestoringSelection)
            {
                return;
            }

            if (navigationItem != null)
            {
                // Fault isolation (round-15 F15-CMP-13): a throwing event handler is
                // traced at the raise level and must not suppress the selected command
                // below, nor escape the DP callback after the selection was applied.
                try
                {
                    NavigationItemSelectedEventArgs eventArgs = new(NavigationItemSelectedEvent, this, navigationItem);
                    RaiseEvent(eventArgs);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a NavigationItemSelected handler threw: {ex}");
                }
            }

            // The command DP defaults to null: dereferencing it crashed every
            // programmatic selection in consumers that never set the command
            // (found by the round-11 realized funnel tests).
            if (NavigationItemSelectedCommand is { } selectedCommand)
            {
                // Isolated like the raise above (F15-CMP-13): a faulting command is
                // traced instead of escaping the DP callback with state applied.
                try
                {
                    if (selectedCommand.CanExecute(navigationItem))
                        selectedCommand.Execute(navigationItem);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: NavigationItemSelectedCommand threw: {ex}");
                }
            }
        }

#pragma warning disable VSTHRD100 // WPF routed-event handlers have to be async void; the whole bodies are wrapped in try/catch.
        private async void SelectNavigationItemCommandHandlerAsync(object sender, ExecutedRoutedEventArgs args)
        {
            try
            {
                await RequestSelectionAsync(args.Parameter as INavigationItem, null);
            }
            catch (Exception ex)
            {
                // async void: an exception in the command handler would otherwise crash the whole process.
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }

        private async void OnNavigationItemToggleAsync(object sender, RoutedEventArgs args)
        {
            try
            {
                if (_isReassertingToggle || _isApplyingSelection || args.OriginalSource is not ToggleButton toggleButton)
                {
                    return;
                }

                // Only this host's own item toggles are selection input (round-11 CMP-03):
                // functional toggles inside item content and nested navigations keep their
                // own behavior instead of being hijacked by the bubbling funnel.
                if (!IsItemToggleOfThisHost(toggleButton))
                {
                    return;
                }

                INavigationItem? navigationItem = toggleButton.DataContext as INavigationItem;
                if (navigationItem is null)
                {
                    // A toggle without an item DataContext is not selection input; only the
                    // explicit SelectNavigationItem command may clear the selection (CMP-05).
                    return;
                }

                // A binding-driven Unchecked for an item that is not selected is synchronization,
                // not user input (e.g. a direct IsSelected=false write unchecks the toggle before
                // reconciliation clears SelectedItem): treating it as a select request would
                // resurrect the just-deselected item. A user re-click of the selected item still
                // arrives with IsSelected=true and funnels through normally.
                if (args.RoutedEvent == ToggleButton.UncheckedEvent && !navigationItem.IsSelected)
                {
                    return;
                }

                // Legacy templates that bind the select command to the toggle itself route
                // the click through the command; funnelling it here too would run the
                // WillSelect logic twice (round-11 CMP-05).
                if (ReferenceEquals(toggleButton.Command, SideNavigationCommands.SelectNavigationItemCommand))
                {
                    return;
                }

                // Selection is serialized through one pump for both entry points (toggle funnel
                // and the SelectNavigationItem command - round-12 F12-CMP-02): a request arriving
                // while an async WillSelect callback is in flight is latched (latest wins) and
                // processed right after, so the earliest click cannot finish last.
                await RequestSelectionAsync(navigationItem, toggleButton);
            }
            catch (Exception ex)
            {
                // async void: an exception in the toggle funnel would otherwise crash
                // the whole process (round-18 F18-CMP-03, aligned with the command twin).
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }

        /// <summary>The one serialized selection pump behind the toggle funnel and the
        /// <c>SelectNavigationItem</c> command (round-12 F12-CMP-02/F12-A11Y-02). A latched
        /// request replaces the pending one; the overwritten toggle is re-asserted at once so
        /// it cannot strand a stale checked state, and every toggle is re-asserted when its
        /// request starts processing so UIA never exposes a checked state the veto has not
        /// (yet) granted.</summary>
        private async Task RequestSelectionAsync(INavigationItem? navigationItem, ToggleButton? toggleButton)
        {
            if (toggleButton is not null)
            {
                ReassertToggle(toggleButton, navigationItem);
            }

            if (_isSelectingNavigationItem)
            {
                if (_hasPendingNavigationRequest && _pendingToggleButton is not null && !ReferenceEquals(_pendingToggleButton, toggleButton))
                {
                    ReassertToggle(_pendingToggleButton, _pendingNavigationItem);
                }

                _pendingNavigationItem = navigationItem;
                _pendingToggleButton = toggleButton;
                _hasPendingNavigationRequest = true;
                return;
            }

            _isSelectingNavigationItem = true;
            try
            {
                var currentItem = navigationItem;
                var currentToggle = toggleButton;
                while (true)
                {
                    try
                    {
                        await SelectNavigationItemAsync(currentItem);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError(ex.ToString());
                    }
                    finally
                    {
                        ReassertToggle(currentToggle, currentItem);
                    }

                    if (!_hasPendingNavigationRequest)
                    {
                        break;
                    }

                    currentItem = _pendingNavigationItem;
                    currentToggle = _pendingToggleButton;
                    _pendingNavigationItem = null;
                    _pendingToggleButton = null;
                    _hasPendingNavigationRequest = false;

                    if (currentToggle is not null)
                    {
                        ReassertToggle(currentToggle, currentItem);
                    }
                }
            }
            finally
            {
                _isSelectingNavigationItem = false;
            }
        }

        /// <summary>Re-pushes the toggle state from the selection outcome. The toggle flipped
        /// before the outcome was known (cancel, veto, re-click of the selected item), and the
        /// one-way binding only pushes on <c>IsSelected</c> changes \u2014 so clear the local value
        /// the user's click wrote and let the binding re-push. Writing a local value instead
        /// would freeze <c>IsChecked</c> there and ignore every later binding push (round-11 CMP-01).</summary>
        private void ReassertToggle(ToggleButton? toggleButton, INavigationItem? navigationItem)
        {
            if (toggleButton == null || navigationItem == null)
            {
                return;
            }

            _isReassertingToggle = true;
            try
            {
                toggleButton.ClearValue(ToggleButton.IsCheckedProperty);
            }
            catch (Exception ex)
            {
                // A throwing consumer binding/converter on IsChecked must not escape
                // the selection pump (round-18 F18-CMP-03).
                System.Diagnostics.Trace.TraceError($"Crystal.UI: re-asserting a navigation toggle threw: {ex}");
            }
            finally
            {
                _isReassertingToggle = false;
            }
        }

        /// <summary>Whether the toggle is this host's item toggle: its container sits in this
        /// host's items control with no other toggle or navigation host in between (round-11 CMP-03).</summary>
        private bool IsItemToggleOfThisHost(ToggleButton toggle)
        {
            var sawItemsControl = false;
            for (DependencyObject? current = VisualTreeHelper.GetParent(toggle);
                 current is not null;
                 current = VisualTreeHelper.GetParent(current))
            {
                if (current is ToggleButton)
                {
                    return false;
                }

                if (ReferenceEquals(current, NavigationItemsControl))
                {
                    sawItemsControl = true;
                }
                else if (current is SideNavigation other)
                {
                    return sawItemsControl && ReferenceEquals(other, this);
                }
            }

            return false;
        }

        /// <summary>Subscribes the host to each item's <c>PropertyChanged</c> so direct
        /// <c>IsSelected</c> writes reconcile into <see cref="SelectedItem"/>; also used by
        /// <see cref="NavigationRail"/> so both hosts share the reconciliation contract.</summary>
        protected void TrackItems(IList<INavigationItem> items)
        {
            UntrackItems();
            foreach (var item in items)
            {
                if (item is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged += OnNavigationItemPropertyChanged;
                }
            }

            _trackedItems.AddRange(items);
        }

        private void UntrackItems()
        {
            foreach (var item in _trackedItems)
            {
                if (item is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged -= OnNavigationItemPropertyChanged;
                }
            }

            _trackedItems.Clear();
        }

        // Direct IsSelected writes are reconciled into SelectedItem (round-11 CMP-04):
        // selecting an item adopts it (and unselects the rest via the selection handler),
        // deselecting the current item clears the selection. Writes made by
        // SelectedItemChangedHandler itself (under _isApplyingSelection) are the
        // application of a selection, not consumer input, and are ignored here.
        private void OnNavigationItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // PropertyChanged(null)/("") is the INPC "everything changed" signal (round-12
            // F12-CMP-06): treat it as an IsSelected and IsSelectable notification and re-read
            // the item state (round-13 F13-CMP-01).
            if (_isApplyingSelection || sender is not INavigationItem item)
            {
                return;
            }

            var isAllProperties = string.IsNullOrEmpty(e.PropertyName);
            var isSelectedNotification = isAllProperties || e.PropertyName == nameof(INavigationItem.IsSelected);
            var isSelectableNotification = isAllProperties || e.PropertyName == nameof(INavigationItem.IsSelectable);
            if (!isSelectedNotification && !isSelectableNotification)
            {
                return;
            }

            // The selected item became non-selectable at runtime ("disable the current
            // destination", round-13 F13-CMP-01): clear the selection instead of holding a
            // disabled-but-selected item the F12-CMP-04 guards assumed impossible.
            if (isSelectableNotification && ReferenceEquals(SelectedItem, item) && !item.IsSelectable)
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: clearing the selection because the selected navigation item '{item.GetType().Name}' is no longer selectable.");
                SelectedItem = null;
                if (item.IsSelected)
                {
                    _isApplyingSelection = true;
                    try
                    {
                        item.IsSelected = false;
                    }
                    finally
                    {
                        _isApplyingSelection = false;
                    }
                }

                return;
            }

            if (!isSelectedNotification)
            {
                return;
            }

            if (item.IsSelected)
            {
                if (!item.IsSelectable)
                {
                    // A non-selectable item (section header) can never become the selection
                    // (round-12 F12-CMP-04): clear the stray IsSelected write instead of
                    // adopting it.
                    System.Diagnostics.Trace.TraceWarning($"Crystal.UI: ignoring the selection of the non-selectable navigation item '{item.GetType().Name}'.");
                    _isApplyingSelection = true;
                    try
                    {
                        item.IsSelected = false;
                    }
                    finally
                    {
                        _isApplyingSelection = false;
                    }

                    return;
                }

                if (!ReferenceEquals(SelectedItem, item))
                {
                    SelectedItem = item;
                }
            }
            else if (ReferenceEquals(SelectedItem, item))
            {
                SelectedItem = null;
            }
        }

        private async Task SelectNavigationItemAsync(INavigationItem? navigationItemToSelect)
        {
            // Non-selectable items (section headers) can never become the selection,
            // from any entry point (round-11 CMP-05). Checked before the WillSelect
            // event so veto prompts do not fire for a selection that cannot happen.
            if (navigationItemToSelect is { } item && !item.IsSelectable)
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: ignoring the selection of the non-selectable navigation item '{item.GetType().Name}'.");
                return;
            }

            WillSelectNavigationItemEventArgs eventArgs = new(WillSelectNavigationItemEvent, this, SelectedItem, navigationItemToSelect);

            // Per-stage isolation (round-18 F18-CMP-03): a throwing WillSelect handler
            // or command is traced and the callback/selection below still run, as on
            // the NavigationItemSelected path.
            try
            {
                RaiseEvent(eventArgs);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a WillSelectNavigationItem handler threw: {ex}");
            }

            try
            {
                if (WillSelectNavigationItemCommand != null && WillSelectNavigationItemCommand.CanExecute(eventArgs))
                {
                    WillSelectNavigationItemCommand.Execute(eventArgs);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a WillSelectNavigationItem command threw: {ex}");
            }

            var canSelect = !eventArgs.Cancel;
            if (canSelect && WillSelectNavigationItemCallbackAsync != null)
            {
                canSelect = await WillSelectNavigationItemCallbackAsync(SelectedItem, navigationItemToSelect);
            }

            // Round-21 F21-ARCH-03: the control may have unloaded while the callback
            // was awaited; applying the selection then fires selection events on a
            // detached control. _isUnloadedSuspended (not IsLoaded) keeps the
            // pre-first-load path intact.
            if (canSelect && !_isUnloadedSuspended)
            {
                SelectedItem = navigationItemToSelect;
            }
        }

#pragma warning restore VSTHRD100

        // Round-19 F19-ARCH-02: set on unload, cleared on load; while set, Items
        // changes are neither observed nor materialized (LoadedHandler re-inits
        // the current Items on the next load). Before the first load the flag
        // is clear, preserving the pre-load init behaviour.
        private bool _isUnloadedSuspended;

        /// <summary>
        /// Fills the navigation items control with the given items and hooks their selection callback.
        /// </summary>
        /// <param name="values">The items to fill the navigation items control with.</param>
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
            TrackItems(navigationItems);

            // Non-selectable items cannot hold the initial selection (round-12 F12-CMP-04):
            // clear a stray IsSelected on them and adopt the first selectable selected item.
            foreach (var item in navigationItems)
            {
                if (!item.IsSelectable && item.IsSelected)
                {
                    item.IsSelected = false;
                }
            }

            // A SelectedItem assigned before Items (the usual MVVM binding order) does not
            // make its item IsSelected, so the IsSelected scan alone would silently drop it
            // (round-14 F14-CMP-03). Adopt a present, selectable preset first; only a preset
            // that is absent from the new list (or no longer selectable) is cleared, traced.
            INavigationItem? selectedItem = null;
            if (SelectedItem is { IsSelectable: true } preset &&
                navigationItems.Any(item => ReferenceEquals(item, preset)))
            {
                preset.IsSelected = true;
                selectedItem = preset;
            }
            else
            {
                selectedItem = navigationItems.FirstOrDefault(item => item.IsSelectable && item.IsSelected);
            }

            if (selectedItem != null)
            {
                if (SelectedItem != selectedItem)
                {
                    SelectedItem = selectedItem;
                }
            }
            else
            {
                if (SelectedItem is not null)
                {
                    System.Diagnostics.Trace.TraceWarning($"Crystal.UI: clearing the {GetType().Name} selection '{SelectedItem.GetType().Name}' because it is not a selectable item in the current items.");
                }

                SelectedItem = null;
            }
        }
    }

    /// <summary>
    /// Arguments of the event raised before the selection of a navigation item changes.
    /// </summary>
    public class WillSelectNavigationItemEventArgs(
        RoutedEvent routedEvent,
        object source,
        INavigationItem? currentNavigationItem,
        INavigationItem? navigationToSelect)
        : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>
        /// Whether the pending selection is cancelled; set it to <c>true</c> to keep the current item.
        /// </summary>
        public bool Cancel { get; set; } = false;
        /// <summary>
        /// Navigation item that is currently selected.
        /// </summary>
        public INavigationItem? CurrentNavigationItem { get; private set; } = currentNavigationItem;
        /// <summary>
        /// Navigation item the selection is about to move to.
        /// </summary>
        public INavigationItem? NavigationItemToSelect { get; private set; } = navigationToSelect;
    }

    /// <summary>
    /// Handler of the event raised before the selection of a navigation item changes.
    /// </summary>
    public delegate void WillSelectNavigationItemEventHandler(object sender, WillSelectNavigationItemEventArgs args);

    /// <summary>
    /// Asynchronous callback that decides whether a navigation item may be selected: it receives the current and the pending item and returns whether to proceed.
    /// </summary>
    public delegate Task<bool> WillSelectNavigationItemCallbackAsync(INavigationItem? currentNavigationItem, INavigationItem? navigationToSelect);

    /// <summary>
    /// Arguments of the event raised after a navigation item has been selected.
    /// </summary>
    public class NavigationItemSelectedEventArgs(RoutedEvent routedEvent, object source, INavigationItem navigationItem)
        : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>
        /// Navigation item that was selected.
        /// </summary>
        public INavigationItem NavigationItem { get; private set; } = navigationItem;
    }

    /// <summary>
    /// Handler of the event raised after a navigation item has been selected.
    /// </summary>
    public delegate void NavigationItemSelectedEventHandler(object sender, NavigationItemSelectedEventArgs args);
}