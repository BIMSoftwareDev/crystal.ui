using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = HintPresenterPartName, Type = typeof(ContentPresenter))]
    [TemplateVisualState(GroupName = ContentStatesGroupName, Name = HintVisibleStateName)]
    [TemplateVisualState(GroupName = ContentStatesGroupName, Name = HintHiddenStateName)]
    public class SmartHint : Control
    {
        public const string HintPresenterPartName = "PART_HintPresenter";
        public const string ContentStatesGroupName = "ContentStates";
        public const string HintVisibleStateName = "HintVisible";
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

        public SmartHint()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region Target & HintProxy

        /// <summary>
        /// Целевой контрол ввода (<see cref="TextBox"/>, <see cref="PasswordBox"/>, <see cref="ComboBox"/> и др.).
        /// Автоматически создаёт и освобождает <see cref="IHintProxy"/> через <see cref="HintProxyFabric"/>.
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.Register(
                nameof(Target),
                typeof(Control),
                typeof(SmartHint),
                new PropertyMetadata(null, OnTargetChanged));

        public Control? Target
        {
            get => (Control?)GetValue(TargetProperty);
            set => SetValue(TargetProperty, value);
        }

        /// <summary>
        /// Явный прокси для нестандартных сценариев. Если задан, имеет приоритет над <see cref="Target"/>.
        /// </summary>
        public static readonly DependencyProperty HintProxyProperty =
            DependencyProperty.Register(
                nameof(HintProxy),
                typeof(IHintProxy),
                typeof(SmartHint),
                new PropertyMetadata(null, OnHintProxyChanged));

        public IHintProxy? HintProxy
        {
            get => (IHintProxy?)GetValue(HintProxyProperty);
            set => SetValue(HintProxyProperty, value);
        }

        #endregion Target & HintProxy

        #region Hint Presentation

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.Register(
                nameof(Hint),
                typeof(object),
                typeof(SmartHint),
                new PropertyMetadata(null, OnHintChanged));

        public object? Hint
        {
            get => GetValue(HintProperty);
            set => SetValue(HintProperty, value);
        }

        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.Register(
                nameof(HintTemplate),
                typeof(DataTemplate),
                typeof(SmartHint),
                new PropertyMetadata(null));

        public DataTemplate? HintTemplate
        {
            get => (DataTemplate?)GetValue(HintTemplateProperty);
            set => SetValue(HintTemplateProperty, value);
        }

        public static readonly DependencyProperty HintStringFormatProperty =
            DependencyProperty.Register(
                nameof(HintStringFormat),
                typeof(string),
                typeof(SmartHint),
                new PropertyMetadata(null));

        public string? HintStringFormat
        {
            get => (string?)GetValue(HintStringFormatProperty);
            set => SetValue(HintStringFormatProperty, value);
        }

        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.Register(
                nameof(HintOpacity),
                typeof(double),
                typeof(SmartHint),
                new PropertyMetadata(1.0));

        public double HintOpacity
        {
            get => (double)GetValue(HintOpacityProperty);
            set => SetValue(HintOpacityProperty, value);
        }

        public static readonly DependencyProperty HideOnFocusProperty =
            DependencyProperty.Register(
                nameof(HideOnFocus),
                typeof(bool),
                typeof(SmartHint),
                new PropertyMetadata(false, OnHideOnFocusChanged));

        public bool HideOnFocus
        {
            get => (bool)GetValue(HideOnFocusProperty);
            set => SetValue(HideOnFocusProperty, value);
        }

        public static readonly DependencyProperty TextAlignmentProperty =
            DependencyProperty.Register(
                nameof(TextAlignment),
                typeof(TextAlignment),
                typeof(SmartHint),
                new PropertyMetadata(TextAlignment.Left));

        public TextAlignment TextAlignment
        {
            get => (TextAlignment)GetValue(TextAlignmentProperty);
            set => SetValue(TextAlignmentProperty, value);
        }

        public static readonly DependencyProperty TextWrappingProperty =
            DependencyProperty.Register(
                nameof(TextWrapping),
                typeof(TextWrapping),
                typeof(SmartHint),
                new PropertyMetadata(TextWrapping.NoWrap));

        public TextWrapping TextWrapping
        {
            get => (TextWrapping)GetValue(TextWrappingProperty);
            set => SetValue(TextWrappingProperty, value);
        }

        public static readonly DependencyProperty TextTrimmingProperty =
            DependencyProperty.Register(
                nameof(TextTrimming),
                typeof(TextTrimming),
                typeof(SmartHint),
                new PropertyMetadata(TextTrimming.None));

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

        public static readonly DependencyProperty HasHintProperty = HasHintPropertyKey.DependencyProperty;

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

        public static readonly DependencyProperty IsContentNullOrEmptyProperty = IsContentNullOrEmptyPropertyKey.DependencyProperty;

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

        public static readonly DependencyProperty IsHintVisibleProperty = IsHintVisiblePropertyKey.DependencyProperty;

        public bool IsHintVisible
        {
            get => (bool)GetValue(IsHintVisibleProperty);
            private set => SetValue(IsHintVisiblePropertyKey, value);
        }

        #endregion Read-Only State Properties

        private IHintProxy? ActiveProxy => HintProxy ?? _autoProxy;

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
                oldProxy.Dispose();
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
            _autoProxy.Dispose();
            _autoProxy = null;
        }

        private void SubscribeProxy(IHintProxy proxy)
        {
            UnsubscribeProxy(proxy);
            proxy.ContentChanged += OnProxyContentChanged;
            proxy.IsVisibleChanged += OnProxyIsVisibleChanged;
            proxy.Loaded += OnProxyLoaded;
            proxy.FocusedChanged += OnProxyFocusedChanged;
        }

        private void UnsubscribeProxy(IHintProxy proxy)
        {
            proxy.ContentChanged -= OnProxyContentChanged;
            proxy.IsVisibleChanged -= OnProxyIsVisibleChanged;
            proxy.Loaded -= OnProxyLoaded;
            proxy.FocusedChanged -= OnProxyFocusedChanged;
        }

        protected virtual void OnProxyContentChanged(object? sender, EventArgs e)
            => UpdateState(useTransitions: IsLoaded);

        protected virtual void OnProxyFocusedChanged(object? sender, EventArgs e)
        {
            if (HideOnFocus)
            {
                UpdateState(useTransitions: IsLoaded);
            }
        }

        protected virtual void OnProxyLoaded(object? sender, EventArgs e)
            => UpdateState(useTransitions: false);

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
                isEmpty = proxy.IsEmpty();
                isFocused = HideOnFocus && proxy.IsFocused();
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

            if (useTransitions &&
                (DesignerProperties.GetIsInDesignMode(this) ||
                 !IsVisible ||
                 ActiveProxy is { IsVisible: false }))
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