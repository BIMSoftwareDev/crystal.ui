using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Controls.Primitives;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Automation;
using Crystal.UI.Localization;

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

        // SideNavigation synthesized toggle names (round-22 F22-A11Y-03): the single
        // mechanism lives here in the base class (round-23 F23-ARCH-06 removed the
        // former NavigationRail copy; the rail delegates to this class), so a
        // label-less item is never announced unnamed. NavigationRail overrides
        // InitItems without calling base; the pass triggers from HookSideContainers
        // (round-26 F26-ARCH-06), before its same-control early return, so the rail
        // gets names from the hook alone and repeat inits stay idempotent.
        private ItemsControl? _sideHookedControl;

        private readonly HashSet<INavigationItem> _sideObservedItems = [];

        // Items whose toggle currently carries a side-synthesized automation name.
        private readonly HashSet<INavigationItem> _sideSynthesizedItems = [];

        private bool _sideRetryScheduled;

        // Advanced on every unload (round-19 F19-ARCH-04): a scheduled retry
        // captures the generation and applies only if no unload intervened.
        private int _sideRetryGeneration;

        // Bounded synthesized-name retry (round-15 F15-CMP-15): generations can lag
        // layout, but polling Background forever for a toggle that never realizes
        // (detached host, virtualized-away container) must stop and trace once.
        internal const int MaxSideNameRetries = 25;

        private int _sideRetryCount;

        private bool _sideRetryTracedMissingToggle;

        // Names this control applied itself, so authored toggle names are respected
        // while side-applied names may be superseded.
        private ConditionalWeakTable<ToggleButton, string> _sideAppliedNames = new();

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

            ClearSideNameSubscriptions();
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

                    if (_isUnloadedSuspended)
                    {
                        _pendingNavigationItem = null;
                        _pendingToggleButton = null;
                        _hasPendingNavigationRequest = false;
                        break;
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
            // Round-22 F22-ARCH-07: a detached host raises no WillSelect side-effects.
            // The flag is clear before first load, so the pre-load path is preserved.
            if (_isUnloadedSuspended)
            {
                return;
            }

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

        internal void HookSideContainers()
        {
            // Track the hooked control instance (round-14 F14-CMP-04): a re-template swaps
            // the items control, and the generator subscription must move to the new control
            // or synthesized names never re-apply for the new template.
            var control = NavigationItemsControl;
            // Round-26 F26-ARCH-06: the synthesized-name pass triggers here, before the
            // same-control early return, so every InitItems path that hooks containers
            // (the base class's own, and any subclass override that hooks without calling
            // base) applies names with no second manual call to forget. The pass is
            // idempotent (observed/synthesized items are tracked and retries are bounded
            // and generation-guarded), so a repeat InitItems on the same control simply
            // re-walks settled items.
            ApplySynthesizedSideNames();
            if (control is null || ReferenceEquals(control, _sideHookedControl))
            {
                return;
            }

            if (_sideHookedControl is not null)
            {
                _sideHookedControl.ItemContainerGenerator.StatusChanged -= OnSideContainersStatusChanged;
            }

            _sideHookedControl = control;
            control.ItemContainerGenerator.StatusChanged += OnSideContainersStatusChanged;
        }

        internal void OnSideContainersStatusChanged(object? sender, EventArgs e)
        {
            if (NavigationItemsControl?.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
            {
                ApplySynthesizedSideNames();
            }
        }

        // Names a side toggle that has no Label without mutating the item (round-22
        // F22-A11Y-03; the only copy of the mechanism since round-23 F23-ARCH-06):
        // the synthesized name is applied to the
        // realized toggle only when the toggle would otherwise be unnamed (empty Label
        // binding result), so the same item instance keeps its real Label for other hosts.
        // Subclass contract (round-26 F26-ARCH-06): HookSideContainers triggers this
        // pass before its same-control early return, and both the base InitItems and
        // NavigationRail's override end by hooking, so a subclass that overrides
        // InitItems without calling base gets synthesized names by hooking alone,
        // with no manual pass call left to forget. The NavigationFunnelTests name
        // pins (including the hook-only subclass fact) are the regression guard.
        internal void ApplySynthesizedSideNames()
        {
            if (NavigationItemsControl is null)
            {
                return;
            }

            var items = NavigationItemsControl.Items;
            var missingToggle = false;
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is not INavigationItem navigationItem)
                {
                    continue;
                }

                var toggle = FindSideToggle(navigationItem);
                if (toggle is null)
                {
                    missingToggle = true;
                    // The container exists but its content (the toggle) may not be realized
                    // yet at generation time: retry once when the dispatcher drains past
                    // layout, instead of waiting for a Loaded event a detached toggle
                    // never gets.
                    if (!_sideRetryScheduled && _sideRetryCount < MaxSideNameRetries && NavigationItemsControl is not null)
                    {
                        _sideRetryScheduled = true;
                        _sideRetryCount++;
                        var retryGeneration = _sideRetryGeneration;
                        NavigationItemsControl.Dispatcher.BeginInvoke(
                            System.Windows.Threading.DispatcherPriority.Background,
                            new Action(() =>
                            {
                                _sideRetryScheduled = false;

                                // Round-19 F19-ARCH-04: a retry queued before an unload
                                // (generation advanced) must not re-observe items.
                                if (retryGeneration == _sideRetryGeneration)
                                {
                                    ApplySynthesizedSideNames();
                                }
                            }));
                    }
                    else if (!_sideRetryScheduled && !_sideRetryTracedMissingToggle)
                    {
                        _sideRetryTracedMissingToggle = true;
                        System.Diagnostics.Trace.TraceWarning($"Crystal.UI: a {GetType().Name} toggle stayed unrealized after the bounded synthesized-name retries; its name is applied on the next items/property change instead of polling forever (round-22 F22-A11Y-03).");
                    }

                    continue;
                }

                if (_sideObservedItems.Add(navigationItem) && navigationItem is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged += OnSideItemPropertyChanged;
                }

                var label = (navigationItem as NavigationItem)?.Label;
                if (!string.IsNullOrWhiteSpace(label))
                {
                    // A real label supersedes any synthesized name: forget the synthesis
                    // so clearing the label later re-synthesizes. An authored toggle name
                    // this control did not apply wins over the label: consumer-authored
                    // names are never overwritten.
                    _sideSynthesizedItems.Remove(navigationItem);
                    var currentName = AutomationProperties.GetName(toggle);
                    var appliedBySide = _sideAppliedNames.TryGetValue(toggle, out var appliedLabel)
                                        && string.Equals(appliedLabel, currentName, StringComparison.Ordinal);
                    if (!string.IsNullOrWhiteSpace(currentName) && !appliedBySide)
                    {
                        continue;
                    }

                    if (currentName != label)
                    {
                        AutomationProperties.SetName(toggle, label);
                        _sideAppliedNames.Remove(toggle);
                        _sideAppliedNames.Add(toggle, label);
                    }

                    continue;
                }

                if (_sideSynthesizedItems.Contains(navigationItem))
                {
                    continue;
                }

                // Always yields a name: an authored shape (string icon, named
                // element/descendant) wins, otherwise the localized positional generic
                // name, so a side toggle is never left unnamed. Respect an authored
                // toggle name this control did not apply: synthesized names never
                // overwrite consumer-authored names.
                var existingName = AutomationProperties.GetName(toggle);
                var sideApplied = _sideAppliedNames.TryGetValue(toggle, out var appliedSynthesized)
                                  && string.Equals(appliedSynthesized, existingName, StringComparison.Ordinal);
                if (!string.IsNullOrWhiteSpace(existingName) && !sideApplied)
                {
                    _sideSynthesizedItems.Add(navigationItem);
                    continue;
                }

                var synthesizedName = SynthesizeSideItemName(navigationItem, toggle, i, items.Count);
                // Deterministic against binding timing: the template's Label binding would
                // re-push its null over a plain SetName whenever it (re)evaluates, so the
                // synthesized name replaces the binding; later Label/Icon changes
                // re-apply through OnSideItemPropertyChanged.
                System.Windows.Data.BindingOperations.ClearBinding(toggle, AutomationProperties.NameProperty);
                AutomationProperties.SetName(toggle, synthesizedName);
                _sideAppliedNames.Remove(toggle);
                _sideAppliedNames.Add(toggle, synthesizedName);
                _sideSynthesizedItems.Add(navigationItem);
            }

            // Round-23 F23-A11Y-03: the retry counter resets only when a pass completes
            // with no missing toggle; a mixed pass must not re-arm the bounded retry
            // forever, so the exhaustion trace above can actually fire.
            // Round-24 F24-A11Y-01: the traced flag resets with it, so a later ghost
            // cohort in the same loaded lifetime traces when its retries exhaust.
            if (!missingToggle)
            {
                _sideRetryCount = 0;
                _sideRetryTracedMissingToggle = false;
            }
        }

        internal void OnSideItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == nameof(NavigationItem.Label))
            {
                ApplySynthesizedSideNames();
            }
            else if (e.PropertyName == nameof(NavigationItem.Icon) || e.PropertyName == nameof(NavigationItem.IconTemplate))
            {
                // An icon swap must re-synthesize: forget the previous synthesized name
                // first, otherwise the pass skips this item as done. The realized toggle
                // content can lag the model change by a layout pass, so a second pass on
                // Background re-synthesizes once the new content is in place.
                if (sender is INavigationItem changedItem)
                {
                    _sideSynthesizedItems.Remove(changedItem);
                    ApplySynthesizedSideNames();
                    var itemToResynthesize = changedItem;
                    var retryGeneration = _sideRetryGeneration;
                    Dispatcher.BeginInvoke(
                        System.Windows.Threading.DispatcherPriority.Background,
                        new Action(() =>
                        {
                            // Round-20 F20-ARCH-01: an unload before this drains advances
                            // the generation; re-applying would re-observe items.
                            if (retryGeneration != _sideRetryGeneration)
                            {
                                return;
                            }

                            _sideSynthesizedItems.Remove(itemToResynthesize);
                            ApplySynthesizedSideNames();
                        }));
                }
                else
                {
                    ApplySynthesizedSideNames();
                }
            }
        }

        // Detaches the side name subscriptions with the control (called from the
        // existing UnloadedHandler, round-22 F22-A11Y-03).
        internal void ClearSideNameSubscriptions()
        {
            if (_sideHookedControl is not null)
            {
                _sideHookedControl.ItemContainerGenerator.StatusChanged -= OnSideContainersStatusChanged;
                _sideHookedControl = null;
            }

            foreach (var item in _sideObservedItems)
            {
                if (item is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged -= OnSideItemPropertyChanged;
                }
            }

            _sideObservedItems.Clear();
            _sideSynthesizedItems.Clear();
            _sideAppliedNames = new ConditionalWeakTable<ToggleButton, string>();
            _sideRetryCount = 0;
            _sideRetryScheduled = false;
            _sideRetryGeneration++;
            _sideRetryTracedMissingToggle = false;
        }

        /// <summary>
        /// Fills the navigation items control with the given items and hooks their selection callback.
        /// </summary>
        /// <param name="values">The items to fill the navigation items control with.</param>
        protected virtual void InitItems(IList? values) =>
            InitItemsCore(values, static item => item as INavigationItem);

        /// <summary>The one InitItems sequence (round-28 F28-ARCH-06 internal template):
        /// guard, filter through <paramref name="selectItem"/>, assign ItemsSource, then
        /// prune, track, adopt the preset selection and hook containers (hooking also runs
        /// the synthesized-name pass). NavigationRail overrides InitItems only to supply
        /// its FirstLevelNavigationItem filter; the sequence itself lives here once. A
        /// protected template-method widening stays a MINOR decision, out of scope here.</summary>
        /// <param name="values">The raw items to fill the control with.</param>
        /// <param name="selectItem">Maps a raw entry to the item to keep, or null to skip it.</param>
        internal void InitItemsCore(IList? values, Func<object?, INavigationItem?> selectItem)
        {
            if (NavigationItemsControl == null)
                return;

            var navigationItems = new List<INavigationItem>();

            if (values != null)
            {
                foreach (var item in values)
                {
                    var navigationItem = selectItem(item);
                    if (navigationItem != null)
                    {
                        navigationItems.Add(navigationItem);
                    }
                }
            }

            NavigationItemsControl.ItemsSource = navigationItems;

            PruneSideSubscriptions(navigationItems);

            TrackItems(navigationItems);

            AdoptPresetSelection(navigationItems);

            // Hooking also triggers the synthesized-name pass (round-26
            // F26-ARCH-06), so no separate base pass call remains here.
            HookSideContainers();
        }

        /// <summary>Prunes side name subscriptions for items a replacement dropped and forgets
        /// synthesized names so positional numbering re-synthesizes for the new set
        /// (round-22 F22-A11Y-03; round-27 F27-ARCH-05 internal helper over the private state, like HookSideContainers).</summary>
        internal void PruneSideSubscriptions(IEnumerable<INavigationItem> currentItems)
        {
            var currentSideItems = new HashSet<INavigationItem>(currentItems);
            foreach (var observed in _sideObservedItems.ToList())
            {
                if (!currentSideItems.Contains(observed))
                {
                    if (observed is INotifyPropertyChanged notifyingSideItem)
                    {
                        notifyingSideItem.PropertyChanged -= OnSideItemPropertyChanged;
                    }

                    _sideObservedItems.Remove(observed);
                }
            }

            _sideSynthesizedItems.Clear();
        }

        /// <summary>Adopts the initial selection for a replacement item set: non-selectable
        /// items cannot hold it (round-12 F12-CMP-04); a preset SelectedItem bound before Items
        /// wins when present and selectable (round-14 F14-CMP-03), otherwise the first selectable
        /// selected item; a vanished selection is cleared with a trace warning.</summary>
        internal void AdoptPresetSelection(IEnumerable<INavigationItem> navigationItems)
        {
            var items = navigationItems.ToList();
            foreach (var item in items)
            {
                if (!item.IsSelectable && item.IsSelected)
                {
                    item.IsSelected = false;
                }
            }

            INavigationItem? selectedItem = null;
            if (SelectedItem is { IsSelectable: true } preset &&
                items.Any(item => ReferenceEquals(item, preset)))
            {
                preset.IsSelected = true;
                selectedItem = preset;
            }
            else
            {
                selectedItem = items.FirstOrDefault(item => item.IsSelectable && item.IsSelected);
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

        private ToggleButton? FindSideToggle(INavigationItem item)
        {
            if (NavigationItemsControl?.ItemContainerGenerator.ContainerFromItem(item) is not DependencyObject container)
            {
                return null;
            }

            return container as ToggleButton ?? FindDescendant<ToggleButton>(container);
        }

        // Synthesized side name precedence (round-22 F22-A11Y-03): an authored string
        // icon or a named icon element, then any realized descendant's own automation
        // name, otherwise the localized positional generic name. The rail's existing
        // CrystalStrings.NavigationRailItem string is reused, so no new public member
        // or resx entry is introduced and the public API snapshot is unchanged.
        // Enum/PackIcon kind identifiers are CLR names, not localized text, so they
        // deliberately fall through to the generic name instead of being announced verbatim.
        private static string SynthesizeSideItemName(INavigationItem item, ToggleButton toggle, int index, int count)
        {
            // Authored model shapes first (deterministic, independent of how fully the toggle
            // template has realized its icon presenter yet), then the realized descendants
            // (which cover the IconTemplate-only shape).
            if (item is NavigationItem navigationItem)
            {
                var fromModel = navigationItem.Icon switch
                {
                    string text when !string.IsNullOrWhiteSpace(text) => text,
                    FrameworkElement element when !string.IsNullOrWhiteSpace(AutomationProperties.GetName(element)) => AutomationProperties.GetName(element),
                    _ => null,
                };
                if (fromModel is not null)
                {
                    return fromModel;
                }
            }

            if (FindNamedDescendant(toggle) is { } namedDescendant)
            {
                return namedDescendant;
            }

            return string.Format(CultureInfo.CurrentCulture, CrystalStrings.NavigationRailItem, index + 1, count);
        }

        private static string? FindNamedDescendant(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is FrameworkElement element && !string.IsNullOrWhiteSpace(AutomationProperties.GetName(element)))
                {
                    return AutomationProperties.GetName(element);
                }

                if (FindNamedDescendant(child) is { } nested)
                {
                    return nested;
                }
            }

            return null;
        }

        private static T? FindDescendant<T>(DependencyObject root)
            where T : DependencyObject
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T match)
                {
                    return match;
                }

                if (FindDescendant<T>(child) is { } nested)
                {
                    return nested;
                }
            }

            return null;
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