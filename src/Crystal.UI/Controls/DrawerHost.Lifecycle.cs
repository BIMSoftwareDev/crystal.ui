using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Host of the four overlay drawers of a window: template wiring, focus handling and keyboard input.</summary>
    public partial class DrawerHost : ContentControl
    {
        #region Template lifecycle and input handling

        /// <summary>
        /// Wires the drawer, shadow, surface and cover template parts, then updates the open modes, the Z indexes
        /// and the visual state of every drawer.
        /// </summary>
        public override void OnApplyTemplate()
        {
            if (_templateContentCoverElement is not null)
            {
                _templateContentCoverElement.MouseLeftButtonDown -= OnContentCoverMouseLeftButtonDown;
                _templateContentCoverElement.MouseLeftButtonUp -= OnContentCoverMouseLeftButtonUp;
                _templateContentCoverElement.MouseLeave -= OnContentCoverMouseLeave;
            }

            WireDrawer(_leftDrawerElement, unwire: true);
            WireDrawer(_topDrawerElement, unwire: true);
            WireDrawer(_rightDrawerElement, unwire: true);
            WireDrawer(_bottomDrawerElement, unwire: true);

            Array.Clear(_lastMeasuredAxisSizes, 0, _lastMeasuredAxisSizes.Length);
            Array.Clear(_isDrawerAnimating, 0, _isDrawerAnimating.Length);

            base.OnApplyTemplate();

            _templateContentCoverElement = GetTemplateChild(TemplateContentCoverPartName) as FrameworkElement;
            if (_templateContentCoverElement is not null)
            {
                _templateContentCoverElement.MouseLeftButtonDown += OnContentCoverMouseLeftButtonDown;
                _templateContentCoverElement.MouseLeftButtonUp += OnContentCoverMouseLeftButtonUp;
                _templateContentCoverElement.MouseLeave += OnContentCoverMouseLeave;
            }

            _mainContentElement = GetTemplateChild(TemplateMainContentPartName) as FrameworkElement;

            _leftDrawerElement = WireDrawer(GetTemplateChild(TemplateLeftDrawerPartName) as FrameworkElement, unwire: false);
            _topDrawerElement = WireDrawer(GetTemplateChild(TemplateTopDrawerPartName) as FrameworkElement, unwire: false);
            _rightDrawerElement = WireDrawer(GetTemplateChild(TemplateRightDrawerPartName) as FrameworkElement, unwire: false);
            _bottomDrawerElement = WireDrawer(GetTemplateChild(TemplateBottomDrawerPartName) as FrameworkElement, unwire: false);

            _leftDrawerShadowElement = GetTemplateChild(TemplateLeftDrawerShadowPartName) as FrameworkElement;
            _topDrawerShadowElement = GetTemplateChild(TemplateTopDrawerShadowPartName) as FrameworkElement;
            _rightDrawerShadowElement = GetTemplateChild(TemplateRightDrawerShadowPartName) as FrameworkElement;
            _bottomDrawerShadowElement = GetTemplateChild(TemplateBottomDrawerShadowPartName) as FrameworkElement;

            _leftDrawerSurfaceElement = GetTemplateChild(TemplateLeftDrawerSurfacePartName) as UIElement;
            _topDrawerSurfaceElement = GetTemplateChild(TemplateTopDrawerSurfacePartName) as UIElement;
            _rightDrawerSurfaceElement = GetTemplateChild(TemplateRightDrawerSurfacePartName) as UIElement;
            _bottomDrawerSurfaceElement = GetTemplateChild(TemplateBottomDrawerSurfacePartName) as UIElement;

            _leftDrawerTransform = EnsureTranslateTransform(_leftDrawerElement);
            _topDrawerTransform = EnsureTranslateTransform(_topDrawerElement);
            _rightDrawerTransform = EnsureTranslateTransform(_rightDrawerElement);
            _bottomDrawerTransform = EnsureTranslateTransform(_bottomDrawerElement);

            UpdateActualOpenModes();
            RefreshZIndexes();
            SyncAllDrawersImmediate();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (IsAnyModalDrawerOpen && TryGetTopmostOpenDrawer(modalOnly: true, out var topModal))
                FocusDrawerContainerAndFirstElement(topModal);
        }

        /// <summary>Closes the topmost modal drawer when the user presses Escape and <c>CloseOnEscape</c> is set.</summary>
        /// <param name="e">The event data of the key press.</param>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled || e.Key != Key.Escape || !CloseOnEscape)
                return;

            // Round-21 F21-CMP-02: a held Escape repeats key-downs; without the
            // guard each repeat tick closes another stacked modal drawer.
            if (e.IsRepeat)
            {
                e.Handled = true;
                return;
            }

            // Close the topmost open Modal panel (bubbling guarantees that the ones opened inside a ComboBox/Popup close first)
            if (TryGetTopmostOpenDrawer(modalOnly: true, out var topModalDock))
            {
                SetDrawerOpen(topModalDock, false);
                e.Handled = true;
            }
        }

        private FrameworkElement? WireDrawer(FrameworkElement? drawerElement, bool unwire)
        {
            if (drawerElement is null)
                return null;

            if (unwire)
            {
                drawerElement.GotFocus -= OnDrawerElementGotFocus;
                drawerElement.PreviewMouseDown -= OnDrawerElementPreviewMouseDown;
                drawerElement.SizeChanged -= OnDrawerElementSizeChanged;
                return drawerElement;
            }

            drawerElement.GotFocus += OnDrawerElementGotFocus;
            drawerElement.PreviewMouseDown += OnDrawerElementPreviewMouseDown;
            drawerElement.SizeChanged += OnDrawerElementSizeChanged;
            return drawerElement;
        }

        private void OnDrawerElementSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!TryGetDockFromElement(sender, out var dock))
                return;

            var axisSize = dock is Dock.Left or Dock.Right ? e.NewSize.Width : e.NewSize.Height;
            var dockIndex = (int)dock;

            if (Math.Abs(axisSize - _lastMeasuredAxisSizes[dockIndex]) < 0.01d)
                return;

            _lastMeasuredAxisSizes[dockIndex] = axisSize;

            // Park the closed panel off-screen on the first layout pass and on resize of the window/content
            if (!IsDrawerOpen(dock) && !_isDrawerAnimating[dockIndex])
                ParkDrawerClosedImmediate(dock, axisSize);
        }

        private bool TryGetDockFromElement(object sender, out Dock dock)
        {
            if (ReferenceEquals(sender, _leftDrawerElement))
            {
                dock = Dock.Left;
                return true;
            }

            if (ReferenceEquals(sender, _topDrawerElement))
            {
                dock = Dock.Top;
                return true;
            }

            if (ReferenceEquals(sender, _rightDrawerElement))
            {
                dock = Dock.Right;
                return true;
            }

            if (ReferenceEquals(sender, _bottomDrawerElement))
            {
                dock = Dock.Bottom;
                return true;
            }

            dock = default;
            return false;
        }

        private static TranslateTransform? EnsureTranslateTransform(FrameworkElement? element)
        {
            if (element is null)
                return null;

            if (element.RenderTransform is TranslateTransform existing && !existing.IsFrozen)
                return existing;

            var transform = new TranslateTransform();
            // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
            element.RenderTransform = transform;
            return transform;
        }

        private void OnDrawerElementPreviewMouseDown(object sender, MouseButtonEventArgs e) => ReactToFocus(sender);

        private void OnDrawerElementGotFocus(object sender, RoutedEventArgs e) => ReactToFocus(sender);

        private void ReactToFocus(object sender)
        {
            if (TryGetDockFromElement(sender, out var dock))
                BringDrawerToFront(dock);
        }

        private void OnContentCoverMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isCoverMouseDown = true;
            e.Handled = true;
        }

        private void OnContentCoverMouseLeave(object sender, MouseEventArgs e)
        {
            _isCoverMouseDown = false;
        }

        private void OnContentCoverMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isCoverMouseDown)
                return;

            _isCoverMouseDown = false;
            e.Handled = true;

            try
            {
                _lockZIndexes = true;

                if (IsLeftDrawerOpen && LeftDrawerCloseOnClickAway && ActualLeftDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsLeftDrawerOpenProperty, false);

                if (IsRightDrawerOpen && RightDrawerCloseOnClickAway && ActualRightDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsRightDrawerOpenProperty, false);

                if (IsTopDrawerOpen && TopDrawerCloseOnClickAway && ActualTopDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsTopDrawerOpenProperty, false);

                if (IsBottomDrawerOpen && BottomDrawerCloseOnClickAway && ActualBottomDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsBottomDrawerOpenProperty, false);
            }
            finally
            {
                _lockZIndexes = false;
            }
        }

        #endregion Template lifecycle and input handling
    }
}
