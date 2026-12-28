using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Placeholder hint of an input control: it shows the hint while the field is empty and not focused, and hides it as soon as the user types.</summary>
    [TemplatePart(Name = HintPresenterPartName, Type = typeof(ContentPresenter))]
    [TemplateVisualState(GroupName = ContentStatesGroupName, Name = HintVisibleStateName)]
    [TemplateVisualState(GroupName = ContentStatesGroupName, Name = HintHiddenStateName)]
    public class SmartHint : Control
    {
        /// <summary>Name of the template content presenter that shows the hint (<c>PART_HintPresenter</c>).</summary>
        public const string HintPresenterPartName = "PART_HintPresenter";
        /// <summary>Name of the visual state group of the hint (<c>ContentStates</c>).</summary>
        public const string ContentStatesGroupName = "ContentStates";
        /// <summary>Name of the visual state shown while the hint is visible (<c>HintVisible</c>).</summary>
        public const string HintVisibleStateName = "HintVisible";
        /// <summary>Name of the visual state shown while the hint is hidden (<c>HintHidden</c>).</summary>
        public const string HintHiddenStateName = "HintHidden";

        private IHintProxy? _autoProxy;
        private bool _isSubscribedToExternalProxy;
        private bool _isTemplateApplied;
        private bool? _lastVisualStateVisible;

        static SmartHint()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(SmartHint),
                new FrameworkPropertyMetadata(typeof(SmartHint)));
        }

        /// <summary>Initializes a new instance of the <c>SmartHint</c> class and follows the load and unload events of the element.</summary>
        public SmartHint()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region Target & HintProxy

        /// <summary>
        /// Target input control (<see cref="TextBox"/>, <see cref="PasswordBox"/>, <see cref="ComboBox"/> etc.).
        /// Automatically creates and releases the <see cref="IHintProxy"/> through <see cref="HintProxyFabric"/>.
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.Register(
                nameof(Target),
                typeof(Control),
                typeof(SmartHint),
                new PropertyMetadata(null, OnTargetChanged));

        /// <summary>Control the hint belongs to; setting it creates the hint proxy through <c>HintProxyFabric</c>.</summary>
        public Control? Target
        {
            get => (Control?)GetValue(TargetProperty);
            set => SetValue(TargetProperty, value);
        }

        /// <summary>
        /// Explicit proxy for custom scenarios. When set, it takes priority over <see cref="Target"/>.
        /// The consumer retains ownership: SmartHint unsubscribes but never disposes
        /// an externally supplied proxy (round-19 F19-ARCH-06).
        /// </summary>
        public static readonly DependencyProperty HintProxyProperty =
            DependencyProperty.Register(
                nameof(HintProxy),
                typeof(IHintProxy),
                typeof(SmartHint),
                new PropertyMetadata(null, OnHintProxyChanged));

        /// <summary>Explicit hint proxy for custom scenarios; when set, it takes priority over <c>Target</c>.</summary>
        public IHintProxy? HintProxy
        {
            get => (IHintProxy?)GetValue(HintProxyProperty);
            set => SetValue(HintProxyProperty, value);
        }

        #endregion Target & HintProxy

        #region Hint Presentation

        /// <summary>Identifies the <c>Hint</c> dependency property.</summary>
        public static readonly DependencyProperty HintProperty =
            DependencyProperty.Register(
                nameof(Hint),
                typeof(object),
                typeof(SmartHint),
                new PropertyMetadata(null, OnHintChanged));

        /// <summary>Text or content shown as the hint while the field is empty.</summary>
        public object? Hint
        {
            get => GetValue(HintProperty);
            set => SetValue(HintProperty, value);
        }

        /// <summary>Identifies the <c>HintTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.Register(
                nameof(HintTemplate),
                typeof(DataTemplate),
                typeof(SmartHint),
                new PropertyMetadata(null));

        /// <summary>Template that renders the <c>Hint</c> content.</summary>
        public DataTemplate? HintTemplate
        {
            get => (DataTemplate?)GetValue(HintTemplateProperty);
            set => SetValue(HintTemplateProperty, value);
        }

        /// <summary>Identifies the <c>HintStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty HintStringFormatProperty =
            DependencyProperty.Register(
                nameof(HintStringFormat),
                typeof(string),
                typeof(SmartHint),
                new PropertyMetadata(null));

        /// <summary>Format string applied when the hint content is shown as text.</summary>
        public string? HintStringFormat
        {
            get => (string?)GetValue(HintStringFormatProperty);
            set => SetValue(HintStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>HintOpacity</c> dependency property.</summary>
        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.Register(
                nameof(HintOpacity),
                typeof(double),
                typeof(SmartHint),
                new PropertyMetadata(1.0));

        /// <summary>Opacity of the hint text; 1 by default.</summary>
        public double HintOpacity
        {
            get => (double)GetValue(HintOpacityProperty);
            set => SetValue(HintOpacityProperty, value);
        }

        /// <summary>Identifies the <c>HideOnFocus</c> dependency property.</summary>
        public static readonly DependencyProperty HideOnFocusProperty =
            DependencyProperty.Register(
                nameof(HideOnFocus),
                typeof(bool),
                typeof(SmartHint),
                new PropertyMetadata(false, OnHideOnFocusChanged));

        /// <summary>Whether the hint is hidden while the field has keyboard focus; off by default, so the hint stays visible until text is entered.</summary>
        public bool HideOnFocus
        {
            get => (bool)GetValue(HideOnFocusProperty);
            set => SetValue(HideOnFocusProperty, value);
        }

        /// <summary>Identifies the <c>TextAlignment</c> dependency property.</summary>
        public static readonly DependencyProperty TextAlignmentProperty =
            DependencyProperty.Register(
                nameof(TextAlignment),
                typeof(TextAlignment),
                typeof(SmartHint),
                new PropertyMetadata(TextAlignment.Left));

        /// <summary>Horizontal alignment of the hint text; left by default.</summary>
        public TextAlignment TextAlignment
        {
            get => (TextAlignment)GetValue(TextAlignmentProperty);
            set => SetValue(TextAlignmentProperty, value);
        }

        /// <summary>Identifies the <c>TextWrapping</c> dependency property.</summary>
        public static readonly DependencyProperty TextWrappingProperty =
            DependencyProperty.Register(
                nameof(TextWrapping),
                typeof(TextWrapping),
                typeof(SmartHint),
                new PropertyMetadata(TextWrapping.NoWrap));

        /// <summary>How the hint text wraps when it is longer than the field; no wrapping by default.</summary>
        public TextWrapping TextWrapping
        {
            get => (TextWrapping)GetValue(TextWrappingProperty);
            set => SetValue(TextWrappingProperty, value);
        }

        /// <summary>Identifies the <c>TextTrimming</c> dependency property.</summary>
        public static readonly DependencyProperty TextTrimmingProperty =
            DependencyProperty.Register(
                nameof(TextTrimming),
                typeof(TextTrimming),
                typeof(SmartHint),
                new PropertyMetadata(TextTrimming.None));

        /// <summary>How the hint text is trimmed when it does not fit; no trimming by default.</summary>
        public TextTrimming TextTrimming
        {
            get => (TextTrimming)GetValue(TextTrimmingProperty);
            set => SetValue(TextTrimmingProperty, value);
        }

        #endregion Hint Presentation

        #region Read-Only State Properties

        private static readonly DependencyPropertyKey HasHintPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHint),
                typeof(bool),
                typeof(SmartHint),
                new PropertyMetadata(false));

        /// <summary>Identifies the read-only <c>HasHint</c> dependency property.</summary>
        public static readonly DependencyProperty HasHintProperty = HasHintPropertyKey.DependencyProperty;

        /// <summary>Whether a non-empty hint is set on the control.</summary>
        public bool HasHint
        {
            get => (bool)GetValue(HasHintProperty);
            private set => SetValue(HasHintPropertyKey, value);
        }

        private static readonly DependencyPropertyKey IsContentNullOrEmptyPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsContentNullOrEmpty),
                typeof(bool),
                typeof(SmartHint),
                new PropertyMetadata(true));

        /// <summary>Identifies the read-only <c>IsContentNullOrEmpty</c> dependency property.</summary>
        public static readonly DependencyProperty IsContentNullOrEmptyProperty = IsContentNullOrEmptyPropertyKey.DependencyProperty;

        /// <summary>Whether the field the hint belongs to is empty, so the hint may be shown.</summary>
        public bool IsContentNullOrEmpty
        {
            get => (bool)GetValue(IsContentNullOrEmptyProperty);
            private set => SetValue(IsContentNullOrEmptyPropertyKey, value);
        }

        private static readonly DependencyPropertyKey IsHintVisiblePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsHintVisible),
                typeof(bool),
                typeof(SmartHint),
                new PropertyMetadata(false));

        /// <summary>Identifies the read-only <c>IsHintVisible</c> dependency property.</summary>
        public static readonly DependencyProperty IsHintVisibleProperty = IsHintVisiblePropertyKey.DependencyProperty;

        /// <summary>Whether the hint is currently shown: it has content, the field is empty and, when <c>HideOnFocus</c> is set, the field is not focused.</summary>
        public bool IsHintVisible
        {
            get => (bool)GetValue(IsHintVisibleProperty);
            private set => SetValue(IsHintVisiblePropertyKey, value);
        }

        #endregion Read-Only State Properties

        private IHintProxy? ActiveProxy => HintProxy ?? _autoProxy;

        /// <summary>Finds the hint presenter, attaches the hint proxy and switches the visual state to the current visibility of the hint.</summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _isTemplateApplied = true;
            _lastVisualStateVisible = null;

            if (IsLoaded || DesignerProperties.GetIsInDesignMode(this))
            {
                EnsureProxyAttached();
            }

            UpdateState(useTransitions: false);
        }

        #region Property Changed Callbacks

        private static void OnTargetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not SmartHint smartHint)
                return;

            smartHint.DisposeAutoProxy();

            if (smartHint.HintProxy is null && (smartHint.IsLoaded || DesignerProperties.GetIsInDesignMode(smartHint)))
            {
                smartHint.EnsureProxyAttached();
            }

            smartHint.UpdateState(useTransitions: false);
        }

        private static void OnHintProxyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not SmartHint smartHint)
                return;

            if (e.OldValue is IHintProxy oldProxy)
            {
                smartHint.UnsubscribeProxy(oldProxy);
                smartHint._isSubscribedToExternalProxy = false;

                // Round-19 F19-ARCH-06: an externally supplied proxy stays owned
                // by the consumer; unsubscribing is all SmartHint may do with it.
            }

            if (e.NewValue is IHintProxy)
            {
                smartHint.DisposeAutoProxy();
            }

            if (smartHint.IsLoaded || DesignerProperties.GetIsInDesignMode(smartHint))
            {
                smartHint.EnsureProxyAttached();
            }

            smartHint.UpdateState(useTransitions: false);
        }

        private static void OnHintChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SmartHint smartHint)
                smartHint.UpdateState(useTransitions: false);
        }

        private static void OnHideOnFocusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SmartHint smartHint)
                smartHint.UpdateState(useTransitions: smartHint.IsLoaded);
        }

        #endregion Property Changed Callbacks

        #region Lifecycle & Proxy Events

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            EnsureProxyAttached();
            UpdateState(useTransitions: false);
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DisposeAutoProxy();

            if (HintProxy is IHintProxy externalProxy && _isSubscribedToExternalProxy)
            {
                UnsubscribeProxy(externalProxy);
                _isSubscribedToExternalProxy = false;
            }
        }

        private void EnsureProxyAttached()
        {
            if (HintProxy is IHintProxy externalProxy)
            {
                if (!_isSubscribedToExternalProxy)
                {
                    SubscribeProxy(externalProxy);
                    _isSubscribedToExternalProxy = true;
                }

                return;
            }

            if (_autoProxy is null && Target is Control target)
            {
                _autoProxy = HintProxyFabric.Get(target);
                if (_autoProxy is not null)
                {
                    SubscribeProxy(_autoProxy);
                }
            }
        }

        private void DisposeAutoProxy()
        {
            if (_autoProxy is null)
                return;

            UnsubscribeProxy(_autoProxy);
            try
            {
                _autoProxy.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: disposing a hint proxy threw: {ex}");
            }

            _autoProxy = null;
        }

        private void SubscribeProxy(IHintProxy proxy)
        {
            UnsubscribeProxy(proxy);

            // Round-20 F20-ARCH-05: isolate each accessor. One throwing subscribe must
            // not strand the remaining handlers unsubscribed while the caller believes
            // the proxy is fully wired; likewise one throwing removal must not skip
            // the other three removals and root this hint in a long-lived proxy.
            TryProxyEventOperation(() => proxy.ContentChanged += OnProxyContentChanged);
            TryProxyEventOperation(() => proxy.IsVisibleChanged += OnProxyIsVisibleChanged);
            TryProxyEventOperation(() => proxy.Loaded += OnProxyLoaded);
            TryProxyEventOperation(() => proxy.FocusedChanged += OnProxyFocusedChanged);
        }

        private void UnsubscribeProxy(IHintProxy proxy)
        {
            TryProxyEventOperation(() => proxy.ContentChanged -= OnProxyContentChanged);
            TryProxyEventOperation(() => proxy.IsVisibleChanged -= OnProxyIsVisibleChanged);
            TryProxyEventOperation(() => proxy.Loaded -= OnProxyLoaded);
            TryProxyEventOperation(() => proxy.FocusedChanged -= OnProxyFocusedChanged);
        }

        private static void TryProxyEventOperation(Action operation)
        {
            try
            {
                operation();
            }
            catch (Exception ex)
            {
                // Round-19 F19-ARCH-05: a consumer proxy whose event accessors
                // throw is traced; hint state falls back to the target checks.
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a hint proxy event accessor threw: {ex}");
            }
        }

        /// <summary>Refreshes the visible state of the hint when the content of the field changes.</summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnProxyContentChanged(object? sender, EventArgs e)
            => UpdateState(useTransitions: IsLoaded);

        /// <summary>Refreshes the visible state of the hint when the focus of the field changes, while <c>HideOnFocus</c> is set.</summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnProxyFocusedChanged(object? sender, EventArgs e)
        {
            if (HideOnFocus)
            {
                UpdateState(useTransitions: IsLoaded);
            }
        }

        /// <summary>Refreshes the visible state of the hint when the field is loaded.</summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnProxyLoaded(object? sender, EventArgs e)
            => UpdateState(useTransitions: false);

        /// <summary>Refreshes the visible state of the hint when the visibility of the field changes.</summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnProxyIsVisibleChanged(object? sender, EventArgs e)
            => UpdateState(useTransitions: false);

        #endregion Lifecycle & Proxy Events

        private void UpdateState(bool useTransitions)
        {
            var hasHint = HasHintContent(Hint);
            HasHint = hasHint;

            bool isEmpty;
            bool isFocused;

            if (ActiveProxy is IHintProxy proxy)
            {
                // Round-19 F19-ARCH-05: a consumer proxy whose members throw is
                // traced and falls back to the fabric checks on the target, the
                // same isolation HintProxyFabric.Get applies to builders.
                try
                {
                    isEmpty = proxy.IsEmpty();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a hint proxy threw from IsEmpty: {ex}");
                    isEmpty = Target is Control emptyTarget ? HintProxyFabric.IsEmpty(emptyTarget) : true;
                }

                try
                {
                    isFocused = HideOnFocus && proxy.IsFocused();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a hint proxy threw from IsFocused: {ex}");
                    isFocused = HideOnFocus && Target is Control focusedTarget && HintProxyFabric.IsFocused(focusedTarget);
                }
            }
            else if (Target is Control target)
            {
                isEmpty = HintProxyFabric.IsEmpty(target);
                isFocused = HideOnFocus && HintProxyFabric.IsFocused(target);
            }
            else
            {
                isEmpty = true;
                isFocused = false;
            }

            IsContentNullOrEmpty = isEmpty;

            var shouldShow = hasHint && isEmpty && !isFocused;
            IsHintVisible = shouldShow;

            if (!_isTemplateApplied)
                return;

            var activeProxyVisible = true;
            if (ActiveProxy is IHintProxy activeProxy)
            {
                try
                {
                    activeProxyVisible = activeProxy.IsVisible;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a hint proxy threw from IsVisible: {ex}");
                }
            }

            if (useTransitions &&
                (DesignerProperties.GetIsInDesignMode(this) ||
                 !IsVisible ||
                 !activeProxyVisible))
            {
                useTransitions = false;
            }

            if (_lastVisualStateVisible == shouldShow)
                return;

            _lastVisualStateVisible = shouldShow;
            VisualStateManager.GoToState(
                this,
                shouldShow ? HintVisibleStateName : HintHiddenStateName,
                useTransitions);
        }

        private static bool HasHintContent(object? value) => value switch
        {
            null => false,
            string text => text.Length > 0,
            _ => true
        };
    }
}