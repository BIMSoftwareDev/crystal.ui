using System.ComponentModel;
using Crystal.UI.Localization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Placement of the popup of a <c>PopupBox</c> relative to its toggle.
    /// </summary>
    public enum PopupBoxPlacementMode
    {
        /// <summary>
        /// Below the toggle, with the left edges aligned.
        /// </summary>
        BottomAndAlignLeftEdges,
        /// <summary>
        /// Below the toggle, with the right edges aligned.
        /// </summary>
        BottomAndAlignRightEdges,
        /// <summary>
        /// Below the toggle, horizontally centered.
        /// </summary>
        BottomAndAlignCentres,
        /// <summary>
        /// Above the toggle, with the left edges aligned.
        /// </summary>
        TopAndAlignLeftEdges,
        /// <summary>
        /// Above the toggle, with the right edges aligned.
        /// </summary>
        TopAndAlignRightEdges,
        /// <summary>
        /// Above the toggle, horizontally centered.
        /// </summary>
        TopAndAlignCentres,
        /// <summary>
        /// To the left of the toggle, with the top edges aligned.
        /// </summary>
        LeftAndAlignTopEdges,
        /// <summary>
        /// To the left of the toggle, with the bottom edges aligned.
        /// </summary>
        LeftAndAlignBottomEdges,
        /// <summary>
        /// To the left of the toggle, vertically centered.
        /// </summary>
        LeftAndAlignMiddles,
        /// <summary>
        /// To the right of the toggle, with the top edges aligned.
        /// </summary>
        RightAndAlignTopEdges,
        /// <summary>
        /// To the right of the toggle, with the bottom edges aligned.
        /// </summary>
        RightAndAlignBottomEdges,
        /// <summary>
        /// To the right of the toggle, vertically centered.
        /// </summary>
        RightAndAlignMiddles,
    }

    /// <summary>
    /// How the popup of a <c>PopupBox</c> is opened and closed.
    /// </summary>
    public enum PopupBoxPopupMode
    {
        /// <summary>
        /// The popup opens and closes when the toggle is clicked; outside clicks close it too.
        /// </summary>
        Click,
        /// <summary>
        /// The popup opens when the pointer enters the control and closes when it leaves both the control and the popup.
        /// </summary>
        MouseOver,
        /// <summary>
        /// Like <c>MouseOver</c>, and the pointer leaving the control also closes the popup eagerly.
        /// </summary>
        MouseOverEager
    }

    /// <summary>
    /// Content control that shows its popup content anchored to a toggle button, in a click or mouse-over popup mode.
    /// </summary>
    [TemplatePart(Name = PopupPartName, Type = typeof(PopupEx))]
    [TemplatePart(Name = PopupContentControlPartName, Type = typeof(ContentControl))]
    [TemplatePart(Name = TogglePartName, Type = typeof(ToggleButton))]
    [TemplateVisualState(GroupName = "PopupStates", Name = PopupIsOpenStateName)]
    [TemplateVisualState(GroupName = "PopupStates", Name = PopupIsClosedStateName)]
    [ContentProperty(nameof(PopupContent))]
    public partial class PopupBox : ContentControl
    {
        /// <summary>
        /// Name of the template part of the popup.
        /// </summary>
        public const string PopupPartName = "PART_Popup";
        /// <summary>
        /// Name of the template part of the toggle button.
        /// </summary>
        public const string TogglePartName = "PART_Toggle";
        /// <summary>
        /// Name of the template part that hosts the popup content.
        /// </summary>
        public const string PopupContentControlPartName = "PART_PopupContentControl";
        /// <summary>
        /// Visual state of an open popup.
        /// </summary>
        public const string PopupIsOpenStateName = "IsOpen";
        /// <summary>
        /// Visual state of a closed popup.
        /// </summary>
        public const string PopupIsClosedStateName = "IsClosed";

        /// <summary>
        /// Routed command that closes the popup and restores focus to the element that opened it.
        /// </summary>
        public static readonly RoutedCommand ClosePopupCommand = new(nameof(ClosePopupCommand), typeof(PopupBox));

        private static readonly SineEase _sharedSineEase = CreateFrozenSineEase();

        private PopupEx? _popup;

        private bool _popupTransitionRaising;

        private bool _popupTransitionOpen;

        // True once the first template has been applied (round-17 F17-CMP-01): before
        // that, _popup is null merely because nothing was realized yet, so the no-part
        // gate must not revert a legitimate initial/bound open.
        private bool _templateApplied;

        /// <summary>Whether the popup can open: true while the part is present or not yet
        /// known to be missing (round-17 F17-CMP-01), false only when the assigned
        /// template is known to lack PART_Popup (round-15 F15-CMP-14) - without the
        /// part a programmatic open would report Expanded with no visual popup.</summary>
        internal bool HasPopupPart => !HasKnownMissingPart;

        // True when the currently assigned template is known to lack PART_Popup:
        // a template was applied and the part was absent (_templateApplied), or the
        // assigned style carries no template at all. A not-yet-realized control (no
        // style/template yet) is not known-missing, so an initial/bound open survives
        // until realization decides (round-17 F17-CMP-01/F17-CMP-04).
        private bool HasKnownMissingPart =>
            _popup is null && (_templateApplied || (Style is not null && Template is null));
        private ContentControl? _popupContentControl;
        private ToggleButton? _toggleButton;
        private bool _toggleNameAppliedByCode;
        private Point _popupPointFromLastRequest;
        private Point _lastRelativePosition;
        private bool _isLayoutUpdatedSubscribed;

        // Set while SyncPopupMouseCapture intentionally releases capture, so the
        // LostMouseCapture close path does not treat a mode switch as an
        // outside click (round-19 F19-CMP-03).
        private bool _isSyncingMouseCapture;

        static PopupBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(typeof(PopupBox)));
            TemplateProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(OnTemplateChanged));
            ToolTipService.IsEnabledProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(null, CoerceToolTipIsEnabled));
            IsEnabledProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(OnPopupBoxIsEnabledChanged));
            ContentProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(null, OnPopupBoxContentChanged));

            CommandManager.RegisterClassCommandBinding(
                typeof(PopupBox),
                new CommandBinding(ClosePopupCommand, OnClosePopupCommandExecuted));

            EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
            EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown), true);
        }

        /// <summary>
        /// Initializes a new instance of the <c>PopupBox</c> class and subscribes it to the unloaded event.
        /// </summary>
        public PopupBox()
        {
            Unloaded += OnUnloaded;
        }


        /// <summary>
        /// Gets the callback that places the popup relative to the toggle according to <c>PlacementMode</c>.
        /// </summary>
        public CustomPopupPlacementCallback PopupPlacementMethod => GetPopupPlacement;

        /// <summary>
        /// Applies the toggle automation name. Precedence (round-11 CMP-06/F11-A11Y-03):
        /// an explicit <see cref="ToggleAutomationName"/> wins; visible text content outranks
        /// the localized default (WCAG Label-in-Name: voice-control users must be able to target
        /// the button by what they see); a name supplied by the toggle style/template is
        /// respected; only a toggle that would otherwise be unnamed gets the localized default.
        /// Re-read on popup open so a runtime culture switch is picked up (F11-I18N-01), and on
        /// <see cref="ToggleContent"/>/<see cref="ToggleContentTemplate"/> changes so a runtime
        /// caption swap never leaves a stale name behind (round-14 F14-CMP-07).
        /// </summary>
        private void ApplyToggleAutomationName()
        {
            if (_toggleButton is null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(ToggleAutomationName))
            {
                AutomationProperties.SetName(_toggleButton, ToggleAutomationName);
                _toggleNameAppliedByCode = true;
                return;
            }

            if (HasVisibleToggleText())
            {
                if (_toggleNameAppliedByCode)
                {
                    _toggleButton.ClearValue(AutomationProperties.NameProperty);
                    _toggleNameAppliedByCode = false;
                }

                return;
            }

            if (!_toggleNameAppliedByCode &&
                !string.IsNullOrWhiteSpace(AutomationProperties.GetName(_toggleButton)))
            {
                return;
            }

            AutomationProperties.SetName(_toggleButton, CrystalStrings.PopupBoxMoreActions);
            _toggleNameAppliedByCode = true;
        }

        private void PopupOnOpened(object? sender, EventArgs e) => ApplyToggleAutomationName();

        private static void OnToggleAutomationNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => (d as PopupBox)?.ApplyToggleAutomationName();

        // ToggleContent/ToggleContentTemplate drive what the toggle actually shows
        // (round-14 F14-CMP-07): re-evaluate the name precedence immediately, and once more
        // at Background priority, when a TemplateBinding/template realization may lag the
        // property change by a pass.
        private static void OnToggleContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PopupBox popupBox)
            {
                popupBox.ApplyToggleAutomationName();
                popupBox.Dispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Background,
                    new Action(popupBox.ApplyToggleAutomationName));
            }
        }

        // Visible text outranks the localized default (Label-in-Name) for every toggle shape:
        // a string ToggleContent, a string toggle Content, or text realized by the content
        // template (a TextBlock in the toggle's visual tree) all count as visible text.
        private bool HasVisibleToggleText()
        {
            if (ToggleContent is string text && !string.IsNullOrWhiteSpace(text))
            {
                return true;
            }

            if (_toggleButton?.Content is string toggleText && !string.IsNullOrWhiteSpace(toggleText))
            {
                return true;
            }

            if (ToggleContent is TextBlock toggleBlock && !string.IsNullOrWhiteSpace(toggleBlock.Text))
            {
                return true;
            }

            if (_toggleButton?.Content is TextBlock contentBlock && !string.IsNullOrWhiteSpace(contentBlock.Text))
            {
                return true;
            }

            return _toggleButton is not null && HasVisibleText(_toggleButton);
        }

        // Resolved toggle name forwarded to the owner peer (round-16 F16-A11Y-03),
        // with the same precedence ApplyToggleAutomationName gives the toggle itself:
        // an explicit ToggleAutomationName wins, then visible toggle text, then the
        // toggle's own automation name (template-supplied or the localized default
        // applied by ApplyToggleAutomationName, re-read here so a culture switch is
        // picked up at query time). Null when there is no toggle to forward from.
        internal string? GetToggleAutomationNameForPeer()
        {
            if (_toggleButton is null)
            {
                return null;
            }

            ApplyToggleAutomationName();

            if (!string.IsNullOrWhiteSpace(ToggleAutomationName))
            {
                return ToggleAutomationName;
            }

            var toggleText = ExtractVisibleToggleText();
            if (!string.IsNullOrWhiteSpace(toggleText))
            {
                return toggleText;
            }

            var toggleName = AutomationProperties.GetName(_toggleButton);
            return string.IsNullOrWhiteSpace(toggleName) ? null : toggleName;
        }

        private string? ExtractVisibleToggleText()
        {
            if (ToggleContent is string text && !string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            if (_toggleButton?.Content is string toggleText && !string.IsNullOrWhiteSpace(toggleText))
            {
                return toggleText;
            }

            if (ToggleContent is TextBlock toggleBlock && !string.IsNullOrWhiteSpace(toggleBlock.Text))
            {
                return toggleBlock.Text;
            }

            if (_toggleButton?.Content is TextBlock contentBlock && !string.IsNullOrWhiteSpace(contentBlock.Text))
            {
                return contentBlock.Text;
            }

            return _toggleButton is null ? null : FindFirstTextBlockText(_toggleButton);
        }

        private static string? FindFirstTextBlockText(DependencyObject root)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock textBlock && !string.IsNullOrWhiteSpace(textBlock.Text))
                {
                    return textBlock.Text;
                }

                var nested = FindFirstTextBlockText(child);
                if (nested is not null)
                {
                    return nested;
                }
            }

            return null;
        }

        private static bool HasVisibleText(DependencyObject root)
        {
            if (root is TextBlock textBlock && !string.IsNullOrWhiteSpace(textBlock.Text))
            {
                return true;
            }

            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                if (HasVisibleText(VisualTreeHelper.GetChild(root, i)))
                {
                    return true;
                }
            }

            return false;
        }

        // Visible text content outranks the localized default name (Label-in-Name): a Content
        // change re-evaluates the precedence immediately instead of leaving the previous name
        // until the next popup open (round-12 F12-A11Y-08).
        private static void OnPopupBoxContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => (d as PopupBox)?.ApplyToggleAutomationName();

        private static void OnTemplateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PopupBox popupBox)
            {
                popupBox.OnTemplatePartChanged();
            }
        }

        private void OnTemplatePartChanged()
        {
            // The template was replaced (round-17 F17-CMP-04): on a partless style the
            // base implementation never invokes OnApplyTemplate, so drop the previous
            // template's parts here and revert a now-impossible open.
            if (Template is not null)
            {
                // Template swap (round-18 F18-CMP-05): the new template has not been
                // applied yet, so the previous template's parts are stale and this
                // awaiting-apply window must not be classified as a known-missing
                // part (which would revert a legitimate open or make Expand() throw).
                // Drop the stale parts; OnApplyTemplate re-establishes them and
                // applies any deferred open state.
                _templateApplied = false;
                ClearTemplateParts();
                return;
            }

            _templateApplied = true;
            ClearTemplateParts();

            if (IsPopupOpen)
            {
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: PopupBox template changed to a partless template while open; IsPopupOpen is reverted.");
                SetCurrentValue(IsPopupOpenProperty, false);
            }
        }

        private void ClearTemplateParts()
        {
            if (_toggleButton is not null)
            {
                _toggleButton.PreviewMouseLeftButtonUp -= ToggleButtonOnPreviewMouseLeftButtonUp;
                _toggleButton = null;
            }

            if (_popup is not null)
            {
                _popup.PreviewKeyDown -= PopupOnPreviewKeyDown;
                _popup.Opened -= PopupOnOpened;
                _popup = null;
            }

            _popupContentControl = null;
        }

        /// <summary>
        /// Binds the popup, its content control and the toggle button of the template, wires the close command into the popup and applies the open or closed visual state.
        /// </summary>
        public override void OnApplyTemplate()
        {
            if (_toggleButton is not null)
                _toggleButton.PreviewMouseLeftButtonUp -= ToggleButtonOnPreviewMouseLeftButtonUp;

            if (_popup is not null)
            {
                _popup.PreviewKeyDown -= PopupOnPreviewKeyDown;
                _popup.Opened -= PopupOnOpened;
            }

            base.OnApplyTemplate();

            _popup = GetTemplateChild(PopupPartName) as PopupEx;
            _templateApplied = true;
            _popupContentControl = GetTemplateChild(PopupContentControlPartName) as ContentControl;
            _toggleButton = GetTemplateChild(TogglePartName) as ToggleButton;
            _toggleNameAppliedByCode = false;
            ApplyToggleAutomationName();

            if (_popup is not null)
            {
                _popup.CommandBindings.Clear();
                _popup.CommandBindings.Add(new CommandBinding(ClosePopupCommand, OnClosePopupCommandExecuted));
                _popup.PreviewKeyDown += PopupOnPreviewKeyDown;
                _popup.Opened += PopupOnOpened;
            }

            if (_toggleButton is not null)
                _toggleButton.PreviewMouseLeftButtonUp += ToggleButtonOnPreviewMouseLeftButtonUp;

            if (_popup is null && IsPopupOpen)
            {
                // Applied template has no PART_Popup while open (round-17 F17-CMP-04):
                // revert like the DP gate, so state never reports Opened/Expanded with
                // no popup. The transition guard suppresses a phantom Closed when the
                // open was never raised.
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: PopupBox applied template has no PART_Popup part while open; IsPopupOpen is reverted.");
                SetCurrentValue(IsPopupOpenProperty, false);
            }

            VisualStateManager.GoToState(this, IsPopupOpen ? PopupIsOpenStateName : PopupIsClosedStateName, false);
        }

        /// <summary>
        /// Creates the automation peer that exposes this popup box to UI automation clients.
        /// </summary>
        protected override AutomationPeer OnCreateAutomationPeer() => new PopupBoxAutomationPeer(this);

        /// <summary>
        /// Closes the popup. Nothing happens when the popup is already closed.
        /// </summary>
        public void Close()
        {
            if (IsPopupOpen)
                SetCurrentValue(IsPopupOpenProperty, false);
        }

        /// <summary>
        /// Raises the <c>ToggleCheckedContentClick</c> event when the checked content of the toggle is clicked.
        /// </summary>
        protected virtual void OnToggleCheckedContentClick()
        {
            // Fault isolation (round-18 F18-CMP-02): a throwing handler is traced
            // and the toggle path still runs the command and closes the popup.
            try
            {
                RaiseEvent(new RoutedEventArgs(ToggleCheckedContentClickEvent, this));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a PopupBox ToggleCheckedContentClick handler threw: {ex}");
            }
        }

        /// <summary>
        /// Raises the <c>Opened</c> event after the popup has been opened.
        /// </summary>
        protected virtual void OnOpened()
            => RaiseEvent(new RoutedEventArgs(OpenedEvent, this));

        /// <summary>
        /// Raises the <c>Closed</c> event after the popup has been closed.
        /// </summary>
        protected virtual void OnClosed()
            => RaiseEvent(new RoutedEventArgs(ClosedEvent, this));

        private static void OnIsPopupOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var popupBox = (PopupBox)d;
            var isOpen = (bool)e.NewValue;

            if (isOpen && popupBox.HasKnownMissingPart)
            {
                // No PART_Popup part (round-16 F16-CMP-03): the DP path honors the same
                // gate the automation peer applies in Expand() — state must not report
                // Opened/Expanded for a popup that cannot exist. Reverting here runs
                // the callback again with false; the transition-state guard in
                // RaisePopupTransition keeps that from raising a phantom Closed.
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: PopupBox IsPopupOpen was set to true but the template has no PART_Popup part; the open is reverted.");
                popupBox.SetCurrentValue(IsPopupOpenProperty, false);
                return;
            }

            if (isOpen && !popupBox.IsEnabled)
            {
                // Round-20 F20-CMP-02: the DP path honors the same enabled gate as the
                // peer's Expand/Collapse. Opening while disabled would show interactive
                // content whose UIA Expand/Collapse then throw ElementNotEnabledException,
                // leaving an assistive-tech user unable to dismiss a visible popup.
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: PopupBox IsPopupOpen was set to true while the control is disabled; the open is reverted.");
                popupBox.SetCurrentValue(IsPopupOpenProperty, false);
                return;
            }

            popupBox.CoerceValue(ToolTipService.IsEnabledProperty);
            popupBox.UpdateLayoutUpdatedSubscription();

            popupBox.SyncPopupMouseCapture();

            if (popupBox.IsUnfurlAnimationEnabled)
                popupBox.AnimateChildrenIn(!isOpen);

            if (isOpen)
                popupBox._popup?.RefreshPosition();

            VisualStateManager.GoToState(popupBox, isOpen ? PopupIsOpenStateName : PopupIsClosedStateName, true);

            popupBox.RaisePopupTransition(isOpen);
        }

        private void RaisePopupTransition(bool isOpen)
        {
            if (_popupTransitionRaising)
            {
                // Nested transition: an Opened/Closed handler flipped IsPopupOpen while
                // this raise was in flight. The outer pass re-reads the current value
                // below and raises the settling transition after its own, so subscribers
                // observe Opened before Closed, never inverted (round-15 F15-CMP-14).
                return;
            }

            // Already in the requested state (round-16 F16-CMP-03): the no-part
            // revert above lands here with false/false and must not raise Closed.
            if (isOpen == _popupTransitionOpen)
            {
                return;
            }

            _popupTransitionOpen = isOpen;
            _popupTransitionRaising = true;
            try
            {
                if (UIElementAutomationPeer.FromElement(this) is PopupBoxAutomationPeer peer)
                    peer.RaiseExpandCollapseAutomationEvent(!isOpen, isOpen);

                if (isOpen)
                    OnOpened();
                else
                    OnClosed();
            }
            catch (Exception ex)
            {
                // Fault isolation (round-18 F18-CMP-02): a throwing Opened/Closed
                // handler (or the peer raise) is traced; the state already settled
                // above and the nested-transition re-read below still runs.
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a PopupBox open/close handler threw: {ex}");
            }
            finally
            {
                _popupTransitionRaising = false;
            }

            if (IsPopupOpen != isOpen)
                RaisePopupTransition(IsPopupOpen);
        }

        private static void OnPlacementPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PopupBox)d)._popup?.RefreshPosition();

        private static void OnPopupModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var popupBox = (PopupBox)d;
            popupBox.UpdateLayoutUpdatedSubscription();

            // Round-19 F19-CMP-03: a mode switch while open reconciles the
            // click-outside mouse capture with the new mode.
            popupBox.SyncPopupMouseCapture();
        }

        private void SyncPopupMouseCapture()
        {
            if (IsPopupOpen && PopupMode == PopupBoxPopupMode.Click)
            {
                if (!ReferenceEquals(Mouse.Captured, this))
                {
                    Mouse.Capture(this, CaptureMode.SubTree);
                }
            }
            else if (ReferenceEquals(Mouse.Captured, this))
            {
                _isSyncingMouseCapture = true;
                try
                {
                    Mouse.Capture(null);
                }
                finally
                {
                    // LostMouseCapture may be dispatched after this call returns
                    // (input staging), so clear the guard on Background instead
                    // of synchronously: Input-priority dispatch runs first.
                    Dispatcher.BeginInvoke(
                        System.Windows.Threading.DispatcherPriority.Background,
                        new Action(() => _isSyncingMouseCapture = false));
                }
            }
        }

        private static void OnClosePopupCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is PopupBox popupBox)
            {
                popupBox.CloseAndRestoreFocus();
                e.Handled = true;
            }
            else if (sender is PopupEx { TemplatedParent: PopupBox owner })
            {
                owner.CloseAndRestoreFocus();
                e.Handled = true;
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            SetLayoutUpdatedSubscription(false);
            if (ReferenceEquals(Mouse.Captured, this))
                Mouse.Capture(null);
        }

        private void UpdateLayoutUpdatedSubscription()
        {
            var shouldSubscribe = IsPopupOpen
                && IsLoaded
                && PopupMode is PopupBoxPopupMode.MouseOver or PopupBoxPopupMode.MouseOverEager;

            SetLayoutUpdatedSubscription(shouldSubscribe);
        }

        private void SetLayoutUpdatedSubscription(bool subscribe)
        {
            if (_isLayoutUpdatedSubscribed == subscribe)
                return;

            if (subscribe)
                LayoutUpdated += OnLayoutUpdated;
            else
                LayoutUpdated -= OnLayoutUpdated;

            _isLayoutUpdatedSubscribed = subscribe;
        }

        private void OnLayoutUpdated(object? sender, EventArgs e)
        {
            if (_popupContentControl is null || _popup is null || !IsPopupOpen)
                return;

            var relativePosition = _popupContentControl.TranslatePoint(default, this);
            if (relativePosition != _lastRelativePosition)
            {
                _popup.RefreshPosition();
                _lastRelativePosition = _popupContentControl.TranslatePoint(default, this);
            }
        }



    }

    /// <summary>
    /// Exposes a <c>PopupBox</c> to UI automation clients as a menu item that can be expanded and collapsed.
    /// </summary>
    public class PopupBoxAutomationPeer(PopupBox owner) : FrameworkElementAutomationPeer(owner), IExpandCollapseProvider
    {
        private PopupBox PopupBoxOwner => (PopupBox)Owner;

        /// <summary>
        /// Reports the automation control type of the popup box: <c>AutomationControlType.MenuItem</c>.
        /// </summary>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.MenuItem;

        /// <summary>
        /// Reports the class name of the popup box to automation clients.
        /// </summary>
        protected override string GetClassNameCore() => nameof(PopupBox);

        /// <summary>
        /// Reports the toggle button's resolved automation name (round-16 F16-A11Y-03), so the owner peer and its toggle never announce two different names for one action.
        /// </summary>
        protected override string GetNameCore()
        {
            var toggleName = PopupBoxOwner.GetToggleAutomationNameForPeer();
            return string.IsNullOrWhiteSpace(toggleName) ? base.GetNameCore() : toggleName;
        }

        /// <summary>
        /// Returns this peer for the expand-collapse pattern and defers every other pattern to the base implementation.
        /// </summary>
        /// <param name="patternInterface">The pattern interface that the automation client asks for.</param>
        public override object? GetPattern(PatternInterface patternInterface)
            => patternInterface == PatternInterface.ExpandCollapse ? this : base.GetPattern(patternInterface);

        /// <summary>
        /// Gets the expand-collapse state of the popup: <c>Expanded</c> while it is open and <c>Collapsed</c> otherwise.
        /// </summary>
        public ExpandCollapseState ExpandCollapseState
            => PopupBoxOwner.IsPopupOpen ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;

        /// <summary>
        /// Opens the popup. Throws <c>ElementNotEnabledException</c> when the popup box is disabled.
        /// </summary>
        public void Expand()
        {
            if (!IsEnabled())
                throw new ElementNotEnabledException();

            if (!PopupBoxOwner.HasPopupPart)
            {
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: PopupBox Expand() was called on a control whose template has no PART_Popup part; the popup cannot open.");
                throw new ElementNotAvailableException();
            }

            PopupBoxOwner.SetCurrentValue(PopupBox.IsPopupOpenProperty, true);
        }

        /// <summary>
        /// Closes the popup. Throws <c>ElementNotEnabledException</c> when the popup box is disabled.
        /// </summary>
        public void Collapse()
        {
            if (!IsEnabled())
                throw new ElementNotEnabledException();

            PopupBoxOwner.Close();
        }

        internal void RaiseExpandCollapseAutomationEvent(bool oldValue, bool newValue)
        {
            RaisePropertyChangedEvent(
                ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
                oldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed,
                newValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);
        }
    }
}
