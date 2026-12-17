using System.ComponentModel;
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
    public enum PopupBoxPlacementMode
    {
        BottomAndAlignLeftEdges,
        BottomAndAlignRightEdges,
        BottomAndAlignCentres,
        TopAndAlignLeftEdges,
        TopAndAlignRightEdges,
        TopAndAlignCentres,
        LeftAndAlignTopEdges,
        LeftAndAlignBottomEdges,
        LeftAndAlignMiddles,
        RightAndAlignTopEdges,
        RightAndAlignBottomEdges,
        RightAndAlignMiddles,
    }

    public enum PopupBoxPopupMode
    {
        Click,
        MouseOver,
        MouseOverEager
    }

    [TemplatePart(Name = PopupPartName, Type = typeof(PopupEx))]
    [TemplatePart(Name = PopupContentControlPartName, Type = typeof(ContentControl))]
    [TemplatePart(Name = TogglePartName, Type = typeof(ToggleButton))]
    [TemplateVisualState(GroupName = "PopupStates", Name = PopupIsOpenStateName)]
    [TemplateVisualState(GroupName = "PopupStates", Name = PopupIsClosedStateName)]
    [ContentProperty(nameof(PopupContent))]
    public partial class PopupBox : ContentControl
    {
        public const string PopupPartName = "PART_Popup";
        public const string TogglePartName = "PART_Toggle";
        public const string PopupContentControlPartName = "PART_PopupContentControl";
        public const string PopupIsOpenStateName = "IsOpen";
        public const string PopupIsClosedStateName = "IsClosed";

        public static readonly RoutedCommand ClosePopupCommand = new(nameof(ClosePopupCommand), typeof(PopupBox));

        private static readonly SineEase _sharedSineEase = CreateFrozenSineEase();

        private PopupEx? _popup;
        private ContentControl? _popupContentControl;
        private ToggleButton? _toggleButton;
        private Point _popupPointFromLastRequest;
        private Point _lastRelativePosition;
        private bool _isLayoutUpdatedSubscribed;

        static PopupBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(typeof(PopupBox)));
            ToolTipService.IsEnabledProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(null, CoerceToolTipIsEnabled));

            CommandManager.RegisterClassCommandBinding(
                typeof(PopupBox),
                new CommandBinding(ClosePopupCommand, OnClosePopupCommandExecuted));

            EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
            EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown), true);
        }

        public PopupBox()
        {
            Unloaded += OnUnloaded;
        }


        public CustomPopupPlacementCallback PopupPlacementMethod => GetPopupPlacement;

        public override void OnApplyTemplate()
        {
            if (_toggleButton is not null)
                _toggleButton.PreviewMouseLeftButtonUp -= ToggleButtonOnPreviewMouseLeftButtonUp;

            if (_popup is not null)
                _popup.PreviewKeyDown -= PopupOnPreviewKeyDown;

            base.OnApplyTemplate();

            _popup = GetTemplateChild(PopupPartName) as PopupEx;
            _popupContentControl = GetTemplateChild(PopupContentControlPartName) as ContentControl;
            _toggleButton = GetTemplateChild(TogglePartName) as ToggleButton;

            if (_popup is not null)
            {
                _popup.CommandBindings.Clear();
                _popup.CommandBindings.Add(new CommandBinding(ClosePopupCommand, OnClosePopupCommandExecuted));
                _popup.PreviewKeyDown += PopupOnPreviewKeyDown;
            }

            if (_toggleButton is not null)
                _toggleButton.PreviewMouseLeftButtonUp += ToggleButtonOnPreviewMouseLeftButtonUp;

            VisualStateManager.GoToState(this, IsPopupOpen ? PopupIsOpenStateName : PopupIsClosedStateName, false);
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new PopupBoxAutomationPeer(this);

        public void Close()
        {
            if (IsPopupOpen)
                SetCurrentValue(IsPopupOpenProperty, false);
        }

        protected virtual void OnToggleCheckedContentClick()
            => RaiseEvent(new RoutedEventArgs(ToggleCheckedContentClickEvent, this));

        protected virtual void OnOpened()
            => RaiseEvent(new RoutedEventArgs(OpenedEvent, this));

        protected virtual void OnClosed()
            => RaiseEvent(new RoutedEventArgs(ClosedEvent, this));

        private static void OnIsPopupOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var popupBox = (PopupBox)d;
            var isOpen = (bool)e.NewValue;

            popupBox.CoerceValue(ToolTipService.IsEnabledProperty);
            popupBox.UpdateLayoutUpdatedSubscription();

            if (popupBox.PopupMode == PopupBoxPopupMode.Click)
            {
                if (isOpen)
                {
                    Mouse.Capture(popupBox, CaptureMode.SubTree);
                }
                else if (ReferenceEquals(Mouse.Captured, popupBox))
                {
                    Mouse.Capture(null);
                }
            }

            if (popupBox.IsUnfurlAnimationEnabled)
                popupBox.AnimateChildrenIn(!isOpen);

            if (isOpen)
                popupBox._popup?.RefreshPosition();

            VisualStateManager.GoToState(popupBox, isOpen ? PopupIsOpenStateName : PopupIsClosedStateName, true);

            if (UIElementAutomationPeer.FromElement(popupBox) is PopupBoxAutomationPeer peer)
                peer.RaiseExpandCollapseAutomationEvent(!isOpen, isOpen);

            if (isOpen)
                popupBox.OnOpened();
            else
                popupBox.OnClosed();
        }

        private static void OnPlacementPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PopupBox)d)._popup?.RefreshPosition();

        private static void OnPopupModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PopupBox)d).UpdateLayoutUpdatedSubscription();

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

    public class PopupBoxAutomationPeer(PopupBox owner) : FrameworkElementAutomationPeer(owner), IExpandCollapseProvider
    {
        private PopupBox PopupBoxOwner => (PopupBox)Owner;

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.MenuItem;

        protected override string GetClassNameCore() => nameof(PopupBox);

        public override object? GetPattern(PatternInterface patternInterface)
            => patternInterface == PatternInterface.ExpandCollapse ? this : base.GetPattern(patternInterface);

        public ExpandCollapseState ExpandCollapseState
            => PopupBoxOwner.IsPopupOpen ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;

        public void Expand()
        {
            if (!IsEnabled())
                throw new ElementNotEnabledException();

            PopupBoxOwner.SetCurrentValue(PopupBox.IsPopupOpenProperty, true);
        }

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
