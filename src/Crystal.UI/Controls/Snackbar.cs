using System.ComponentModel;
using System.Diagnostics;
using System;
using Crystal.UI.Localization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Toast notification control that shows one message of a <c>SnackbarMessageQueue</c>, with an optional
    /// status icon, action button and close button.
    /// </summary>
    [ContentProperty(nameof(Message))]
    [TemplatePart(Name = ToastHostPartName, Type = typeof(FrameworkElement))]
    public partial class Snackbar : Control
    {
        /// <summary>Name of the template part that hosts the animated toast surface.</summary>
        public const string ToastHostPartName = "PART_ToastHost";

        private const double _defaultSlideOffset = 36.0;
        private const double _horizontalMultiplier = 1.45;
        private const double _centerSlideFactor = 0.6;

        private static readonly CubicEase _defaultSlideEnterEase = CreateFrozenCubicEase(EasingMode.EaseOut);
        private static readonly SineEase _defaultSlideExitEase = CreateFrozenSineEase(EasingMode.EaseIn);
        private static readonly SineEase _defaultOpacityEase = CreateFrozenSineEase(EasingMode.EaseInOut);

        /// <summary>The routed command that closes the snackbar, running its close command when one is set. Its text is read from <see cref="CrystalStrings"/> at first use: set the culture before touching the command.</summary>
        public static readonly RoutedUICommand CloseCommand =
            new(CrystalStrings.SnackbarCloseCommand, nameof(CloseCommand), typeof(Snackbar));

        private FrameworkElement? _toastHost;
        private TranslateTransform? _slideTransform;
        private ScaleTransform? _scaleTransform;
        private SnackbarMessage? _deactivatingMessage;
        private Action? _messageQueueCleanup;
        private int _animationGeneration;
        private bool _isDeactivating;

        static Snackbar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Snackbar),
                new FrameworkPropertyMetadata(typeof(Snackbar)));

            CommandManager.RegisterClassCommandBinding(
                typeof(Snackbar),
                new CommandBinding(CloseCommand, OnCloseCommandExecuted, OnCloseCommandCanExecute));
        }

        /// <summary>Initializes a new instance of the <c>Snackbar</c> class.</summary>
        public Snackbar()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            IsVisibleChanged += OnIsVisibleChanged;
        }


        /// <summary>
        /// Applies the template, takes the toast host part and gives it the slide and scale transforms
        /// used by the enter and exit animations.
        /// </summary>
        public override void OnApplyTemplate()
        {
            ++_animationGeneration;
            _isDeactivating = false;
            base.OnApplyTemplate();

            _toastHost = GetTemplateChild(ToastHostPartName) as FrameworkElement;

            if (_toastHost is not null)
            {
                _scaleTransform = new ScaleTransform(1.0, 1.0);
                _slideTransform = new TranslateTransform(0.0, 0.0);

                var group = new TransformGroup();
                group.Children.Add(_scaleTransform);
                group.Children.Add(_slideTransform);

                _toastHost.RenderTransformOrigin = new Point(0.5, 0.5);
                // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
                _toastHost.RenderTransform = group;

                if (IsActive)
                {
                    var designMode = DesignerProperties.GetIsInDesignMode(this);
                    ApplyVisualState(active: true, animate: !designMode);
                }
                else
                {
                    ApplyVisualState(active: false, animate: false);
                }
            }
            else
            {
                _scaleTransform = null;
                _slideTransform = null;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (MessageQueue is { } queue)
            {
                AttachToQueue(queue);
                queue.NotifySnackbarStateChanged();
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            ++_animationGeneration;
            _isDeactivating = false;
            DetachFromQueue();
        }

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
                MessageQueue?.NotifySnackbarStateChanged();
        }

        private void AttachToQueue(SnackbarMessageQueue queue)
        {
            if (_messageQueueCleanup is not null)
                return;

            _messageQueueCleanup = queue.Pair(this);
        }

        private void DetachFromQueue()
        {
            _messageQueueCleanup?.Invoke();
            _messageQueueCleanup = null;
        }

        private static void OnCloseCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is not Snackbar snackbar)
            {
                e.CanExecute = false;
                return;
            }

            if (snackbar.CloseButtonCommand is { } cmd)
            {
                try
                {
                    e.CanExecute = cmd.CanExecute(snackbar.CloseButtonCommandParameter);
                }
                catch (Exception ex)
                {
                    // A throwing CanExecute yields false instead of escaping the query
                    // into CommandManager requery (round-18 F18-CMP-01).
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a snackbar close-button command CanExecute threw: {ex}");
                    e.CanExecute = false;
                }
                return;
            }

            e.CanExecute = snackbar.IsActive;
        }

        private static void OnCloseCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not Snackbar snackbar)
                return;

            if (snackbar.CloseButtonCommand is { } cmd)
            {
                // Refusal keeps the snackbar shown (round-15 F15-CMP-12, aligned with
                // Banner/Tag): a close command that cannot execute vetoes the close.
                // A throwing CanExecute is traced and treated as a refusal (round-18
                // F18-CMP-01): dismissal must not escape the executed handler.
                bool canExecute;
                try
                {
                    canExecute = cmd.CanExecute(snackbar.CloseButtonCommandParameter);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a snackbar close-button command CanExecute threw: {ex}");
                    return;
                }

                if (!canExecute)
                    return;

                try
                {
                    cmd.Execute(snackbar.CloseButtonCommandParameter);
                }
                catch (Exception ex)
                {
                    // A throwing close-button command is traced and dismissal still
                    // falls through (round-16 F16-CMP-01, F15-CMP-12 contract).
                    Trace.TraceError($"Crystal.UI: a snackbar close-button command threw: {ex}");
                }
                // Executing the close-button command no longer owns dismissal: fall
                // through so the snackbar actually closes, as its CloseCommand
                // documentation promises (F15-CMP-12).
            }

            if (snackbar.MessageQueue is { } queue && queue.IsShowingOn(snackbar))
            {
                queue.DismissCurrent();
            }
            else
            {
                snackbar.SetCurrentValue(IsActiveProperty, false);
            }
        }

        private static void OnIsActivePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var snackbar = (Snackbar)d;
            var oldValue = (bool)e.OldValue;
            var newValue = (bool)e.NewValue;

            var designMode = DesignerProperties.GetIsInDesignMode(snackbar);
            snackbar.ApplyVisualState(newValue, animate: !designMode);
            if (newValue && snackbar.Message is SnackbarMessage snackbarMessage)
            {
                // Live-region re-announce (round-15 F15-A11Y-02): the Collapsed-to-Visible
                // flip alone is not reliably announced, so cycle the text like the
                // ComboBox/DataGrid empty states do.
                snackbarMessage.CycleTextForAnnouncement();
            }
            try
            {
                snackbar.RaiseEvent(new RoutedPropertyChangedEventArgs<bool>(oldValue, newValue, IsActiveChangedEvent));
            }
            catch (Exception ex)
            {
                // Fault isolation (round-17 F17-CMP-03): a throwing IsActiveChanged
                // handler must not escape the DP callback.
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a Snackbar IsActiveChanged handler threw: {ex}");
            }
        }

    }
}
