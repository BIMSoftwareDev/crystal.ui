using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Crystal.UI.Localization;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Action bar that shows a compact row of items, an optional selection counter and a close button. It can be dismissed by the user or by the <c>DismissActionbarCommand</c> command.
    /// </summary>
    [TemplatePart(Name = RootPartName, Type = typeof(UIElement))]
    public partial class Actionbar : ItemsControl
    {
        /// <summary>
        /// Name of the template part that is the root element of the action bar.
        /// </summary>
        public const string RootPartName = "PART_Root";
        /// <summary>
        /// Corner radius used when all four corners of the action bar are rounded to the same value.
        /// </summary>
        public const double DefaultUniformCornerRadius = 8.4;

        private const double _slideOffsetPixels = 16.0;
        private static readonly TimeSpan _openDuration = TimeSpan.FromMilliseconds(220);
        private static readonly TimeSpan _closeDuration = TimeSpan.FromMilliseconds(150);

        /// <summary>
        /// Command that dismisses (closes) the action bar.
        /// </summary>
        public static readonly RoutedCommand DismissActionbarCommand = new(nameof(DismissActionbarCommand), typeof(Actionbar));

        private static readonly CubicEase _easeOut = CreateFrozenEase(EasingMode.EaseOut);
        private static readonly CubicEase _easeIn = CreateFrozenEase(EasingMode.EaseIn);

        private UIElement? _rootElement;
        private TranslateTransform? _slideTransform;
        private Window? _hostWindow;
        private int _animationVersion;
        private bool _suppressTemplateStateSync;
        private bool _isClosingAnimationRunning;
        private bool _statusUpdatePending;

        static Actionbar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(typeof(Actionbar)));

            FocusableProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(false));

            IsTabStopProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(false));

            KeyboardNavigation.TabNavigationProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(KeyboardNavigationMode.Once));

            KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(KeyboardNavigationMode.Cycle));

            CommandManager.RegisterClassCommandBinding(
                typeof(Actionbar),
                new CommandBinding(DismissActionbarCommand, OnDismissCommandExecuted, OnCanExecuteDismissCommand));
        }

        /// <summary>
        /// Initializes a new instance of the <c>Actionbar</c> class.
        /// </summary>
        public Actionbar()
        {
            CoerceValue(SelectionStringFormatProperty);
            CoerceValue(CloseButtonToolTipProperty);

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        /// <summary>
        /// Applies the control template: locates the root part, hookups the slide transform and syncs the open visual state.
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _rootElement = GetTemplateChild(RootPartName) as UIElement;
            if (_rootElement is not null)
            {
                _slideTransform = new TranslateTransform(0d, 0d);
                // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
                _rootElement.RenderTransform = _slideTransform;
                _rootElement.RenderTransformOrigin = new Point(0.5, 0.5);
            }

            UpdateStatusState();

            if (!_suppressTemplateStateSync)
            {
                ApplyOpenVisualState(IsOpen, animate: false);
            }
        }

        /// <summary>
        /// Dismisses the action bar: executes <c>CloseCommand</c> when it can, raises <c>DismissedEvent</c> and sets <c>IsOpen</c> to <c>false</c> unless the value is bound in one way.
        /// </summary>
        public void Dismiss()
        {
            // Fault isolation (round-17 F17-CMP-03, completing round-16 F16-CMP-01):
            // a throwing close command or Dismissed handler is traced and the dismissal
            // still completes (IsOpen becomes false) instead of escaping Dismiss().
            if (CloseCommand is { } command)
            {
                try
                {
                    if (command.CanExecute(CloseCommandParameter))
                    {
                        command.Execute(CloseCommandParameter);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: an Actionbar close command threw: {ex}");
                }
            }

            try
            {
                RaiseEvent(new RoutedEventArgs(DismissedEvent, this));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: an Actionbar Dismissed handler threw: {ex}");
            }

            if (!IsOpen)
                return;

            var binding = BindingOperations.GetBinding(this, IsOpenProperty);
            if (CloseCommand is null || binding is null || binding.Mode is BindingMode.TwoWay or BindingMode.Default)
                SetCurrentValue(IsOpenProperty, false);
        }

        /// <summary>
        /// Creates the automation peer that exposes the action bar to UI automation.
        /// </summary>
        protected override AutomationPeer OnCreateAutomationPeer() => new ActionbarAutomationPeer(this);

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var bar = (Actionbar)d;
            var isOpen = (bool)e.NewValue;

            bar.UpdateWindowKeySubscription();
            bar.ApplyOpenVisualState(isOpen, animate: bar.IsLoaded);
            try
            {
                bar.RaiseEvent(new RoutedEventArgs(isOpen ? OpenedEvent : ClosedEvent, bar));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: an Actionbar Opened/Closed handler threw: {ex}");
            }
        }

        private static void OnIsAnimationEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Actionbar bar && !(bool)e.NewValue && bar.IsLoaded)
            {
                bar.ApplyOpenVisualState(bar.IsOpen, animate: false);
            }
        }

        private static void OnCloseOnEscapeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((Actionbar)d).UpdateWindowKeySubscription();

        private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var bar = (Actionbar)d;

            if (e.OldValue is not null)
                bar.RemoveLogicalChild(e.OldValue);

            if (e.NewValue is not null && (e.NewValue is not DependencyObject depObj || LogicalTreeHelper.GetParent(depObj) is null))
                bar.AddLogicalChild(e.NewValue);

            bar.HasHeader = e.NewValue is not null;
            bar.UpdateStatusState();
        }

        private static void OnStatusPropertiesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((Actionbar)d).OnStatusInputsChanged();

        private void OnStatusInputsChanged()
        {
            // When SelectionCount = 0 and IsOpen = false are reset at the same time in the ViewModel
            // defer clearing the counter until DataBind, so the panel does not shrink before closing.
            if (IsLoaded && IsOpen && SelectionCount <= 0 && !string.IsNullOrEmpty(FormattedSelectionText))
            {
                if (!_statusUpdatePending)
                {
                    _statusUpdatePending = true;
                    var statusVersion = _animationVersion;
                    Dispatcher.BeginInvoke(
                        DispatcherPriority.DataBind,
                        new Action(() =>
                        {
                            _statusUpdatePending = false;

                            // Round-21 F21-ARCH-07: a visual-state change (open/close
                            // animation version bump) since queueing supersedes this
                            // deferred clear; running it would reopen stale status.
                            if (statusVersion != _animationVersion)
                            {
                                return;
                            }

                            UpdateStatusState();
                        }));
                }

                return;
            }

            UpdateStatusState();
        }

        private void UpdateStatusState()
        {
            if (_isClosingAnimationRunning && SelectionCount <= 0 && !HasHeader)
                return;

            string? formattedText = null;
            if (SelectionCount > 0)
            {
                var format = SelectionStringFormat;
                formattedText = string.IsNullOrWhiteSpace(format)
                    ? SelectionCount.ToString(CultureInfo.CurrentCulture)
                    : FormatSelectionText(format);
            }

            FormattedSelectionText = formattedText;
            HasSelectionText = !HasHeader && !string.IsNullOrEmpty(formattedText);
            HasStatusSection = ShowCloseButton || HasHeader || HasSelectionText;
        }

        // Round-21 F21-I18N-05: a malformed consumer SelectionStringFormat must not throw out of
        // every selection-count change (mirrors ProgressControl.FormatPercentage, round-12
        // F12-CMP-15): trace once per distinct bad format and fall back to the localized default.
        private string FormatSelectionText(string format)
        {
            try
            {
                return string.Format(CultureInfo.CurrentCulture, format, SelectionCount);
            }
            catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException)
            {
                if (!string.Equals(_badSelectionFormat, format, StringComparison.Ordinal))
                {
                    _badSelectionFormat = format;
                    System.Diagnostics.Trace.TraceWarning($"Crystal.UI: SelectionStringFormat '{format}' is invalid ({ex.Message}); falling back to the localized selection format.");
                }

                return string.Format(CultureInfo.CurrentCulture, CrystalStrings.ActionbarSelectionFormat, SelectionCount);
            }
        }

        private string? _badSelectionFormat;

        private void ApplyOpenVisualState(bool isOpen, bool animate)
        {
            var version = ++_animationVersion;
            _isClosingAnimationRunning = false;
            SetCurrentValue(IsHitTestVisibleProperty, isOpen);

            var shouldAnimate = animate && IsAnimationEnabled;
            var hiddenOffsetY = VerticalAlignment == VerticalAlignment.Top ? -_slideOffsetPixels : _slideOffsetPixels;

            if (!isOpen)
            {
                if (!shouldAnimate || Visibility != Visibility.Visible || _rootElement is null || _slideTransform is null || _rootElement.Opacity <= 0.001)
                {
                    if (_rootElement is not null && _slideTransform is not null)
                    {
                        _rootElement.BeginAnimation(OpacityProperty, null);
                        _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                        _rootElement.Opacity = 0d;
                        _slideTransform.Y = hiddenOffsetY;
                        _rootElement.Visibility = Visibility.Collapsed;
                    }

                    SetCurrentValue(VisibilityProperty, Visibility.Collapsed);
                    UpdateStatusState();
                    return;
                }

                _isClosingAnimationRunning = true;

                var closeDuration = MotionDurations.GetDuration(this, CrystalThemeKeys.Motion.Fast, _closeDuration);
                var opacityCloseAnim = new DoubleAnimation(0d, closeDuration) { EasingFunction = _easeIn };
                var slideCloseAnim = new DoubleAnimation(hiddenOffsetY, closeDuration) { EasingFunction = _easeIn };

                opacityCloseAnim.Completed += (_, _) =>
                {
                    if (_animationVersion != version || IsOpen)
                        return;

                    _isClosingAnimationRunning = false;

                    if (_rootElement is not null && _slideTransform is not null)
                    {
                        _rootElement.BeginAnimation(OpacityProperty, null);
                        _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                        _rootElement.Opacity = 0d;
                        _slideTransform.Y = hiddenOffsetY;
                        _rootElement.Visibility = Visibility.Collapsed;
                    }

                    SetCurrentValue(VisibilityProperty, Visibility.Collapsed);
                    UpdateStatusState();
                };

                _rootElement.BeginAnimation(OpacityProperty, opacityCloseAnim, HandoffBehavior.SnapshotAndReplace);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, slideCloseAnim, HandoffBehavior.SnapshotAndReplace);
                return;
            }

            UpdateStatusState();

            var wasCollapsed = Visibility != Visibility.Visible;
            if (wasCollapsed)
            {
                SetCurrentValue(VisibilityProperty, Visibility.Visible);
            }

            if (_rootElement is null || _slideTransform is null)
            {
                _suppressTemplateStateSync = true;
                try
                {
                    ApplyTemplate();
                }
                finally
                {
                    _suppressTemplateStateSync = false;
                }
            }

            if (_rootElement is null || _slideTransform is null)
                return;

            if (!shouldAnimate)
            {
                _rootElement.BeginAnimation(OpacityProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _rootElement.Visibility = Visibility.Visible;
                _rootElement.Opacity = 1d;
                _slideTransform.Y = 0d;
                return;
            }

            var startFromHidden = wasCollapsed || _rootElement.Visibility != Visibility.Visible;
            _rootElement.Visibility = Visibility.Visible;

            if (startFromHidden)
            {
                _rootElement.BeginAnimation(OpacityProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _rootElement.Opacity = 0d;
                _slideTransform.Y = hiddenOffsetY;

                Dispatcher.BeginInvoke(
                    DispatcherPriority.Loaded,
                    new Action(() =>
                    {
                        if (_animationVersion != version || !IsOpen || _rootElement is null || _slideTransform is null)
                            return;

                        StartOpenAnimation(version, fromOpacity: 0d, fromY: hiddenOffsetY);
                    }));
            }
            else
            {
                StartOpenAnimation(version, fromOpacity: null, fromY: null);
            }
        }

        private void StartOpenAnimation(int version, double? fromOpacity, double? fromY)
        {
            if (_rootElement is null || _slideTransform is null)
                return;

            var openDuration = MotionDurations.GetDuration(this, CrystalThemeKeys.Motion.Normal, _openDuration);
            var opacityOpenAnim = new DoubleAnimation(1d, openDuration) { EasingFunction = _easeOut };
            var slideOpenAnim = new DoubleAnimation(0d, openDuration) { EasingFunction = _easeOut };

            if (fromOpacity.HasValue)
                opacityOpenAnim.From = fromOpacity.Value;

            if (fromY.HasValue)
                slideOpenAnim.From = fromY.Value;

            opacityOpenAnim.Completed += (_, _) =>
            {
                if (_animationVersion != version || !IsOpen || _rootElement is null || _slideTransform is null)
                    return;

                _rootElement.BeginAnimation(OpacityProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _rootElement.Opacity = 1d;
                _slideTransform.Y = 0d;
            };

            _rootElement.BeginAnimation(OpacityProperty, opacityOpenAnim, HandoffBehavior.SnapshotAndReplace);
            _slideTransform.BeginAnimation(TranslateTransform.YProperty, slideOpenAnim, HandoffBehavior.SnapshotAndReplace);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
            => UpdateWindowKeySubscription();

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            // Round-22 F22-ARCH-08: bump the animation version so a queued
            // DataBind status tick exits on its version check instead of writing
            // status state on the detached bar.
            _animationVersion++;
            // Round-21 F21-ARCH-07: a DataBind-deferred status update queued before
            // unload must not leave the pending flag latched across the unload.
            _statusUpdatePending = false;
            DetachWindowKeySubscription();

            if (!IsOpen && _isClosingAnimationRunning)
            {
                ApplyOpenVisualState(false, animate: false);
            }
        }

        private void UpdateWindowKeySubscription()
        {
            DetachWindowKeySubscription();

            if (!IsLoaded || !IsOpen || !CloseOnEscape)
                return;

            _hostWindow = Window.GetWindow(this);
            if (_hostWindow is not null)
                _hostWindow.KeyDown += HostWindowOnKeyDown;
        }

        private void DetachWindowKeySubscription()
        {
            if (_hostWindow is not null)
            {
                _hostWindow.KeyDown -= HostWindowOnKeyDown;
                _hostWindow = null;
            }
        }

        private void HostWindowOnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled || e.Key != Key.Escape || !IsOpen || !IsEnabled || !IsVisible)
                return;

            if (_hostWindow is CrystalWindow { IsModalActive: true })
                return;

            if (IsFocusInPopupOrEditingCell())
                return;

            Dismiss();
            e.Handled = true;
        }

        private bool IsFocusInPopupOrEditingCell()
        {
            if (Keyboard.FocusedElement is not DependencyObject focused)
                return false;

            var focusedVisual = focused as Visual ?? FindVisualAncestor(focused);
            if (focusedVisual is not null && _hostWindow is not null)
            {
                var focusedSource = PresentationSource.FromVisual(focusedVisual);
                var windowSource = PresentationSource.FromVisual(_hostWindow);

                if (focusedSource is not null && windowSource is not null && !ReferenceEquals(focusedSource, windowSource))
                    return true;
            }

            for (DependencyObject? current = focusedVisual; current is not null; current = VisualTreeHelper.GetParent(current))
            {
                if (current is DataGridCell { IsEditing: true })
                    return true;
            }

            return false;
        }

        private static Visual? FindVisualAncestor(DependencyObject element)
        {
            var current = element;
            while (current is not null and not Visual)
            {
                current = LogicalTreeHelper.GetParent(current);
            }

            return current as Visual;
        }

        private static void OnCanExecuteDismissCommand(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is Actionbar { CloseCommand: { } cmd } bar)
            {
                try
                {
                    e.CanExecute = cmd.CanExecute(bar.CloseCommandParameter);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: an Actionbar close command CanExecute threw: {ex}");
                    e.CanExecute = false;
                }
            }
            else
                e.CanExecute = true;
        }

        private static void OnDismissCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is Actionbar bar)
            {
                bar.Dismiss();
                e.Handled = true;
            }
        }

        private static bool IsValidCornerRadius(object value)
            => value is double d and >= 0d && !double.IsPositiveInfinity(d);

        private static CubicEase CreateFrozenEase(EasingMode mode)
        {
            var ease = new CubicEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }
    }

}