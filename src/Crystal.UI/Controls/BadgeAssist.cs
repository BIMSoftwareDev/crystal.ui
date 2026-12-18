using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class BadgeAssist
    {
        private static readonly DependencyProperty HostStateProperty =
            DependencyProperty.RegisterAttached(
                "HostState",
                typeof(BadgeAdornerHost),
                typeof(BadgeAssist),
                new PropertyMetadata(null));

        #region Attached Properties

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.RegisterAttached(
                "Value",
                typeof(object),
                typeof(BadgeAssist),
                new PropertyMetadata(null, OnAssistPropertyChanged));

        public static object? GetValue(DependencyObject element) => Validate(element).GetValue(ValueProperty);

        public static void SetValue(DependencyObject element, object? value) => Validate(element).SetValue(ValueProperty, value);

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.RegisterAttached(
                "MaxValue",
                typeof(int),
                typeof(BadgeAssist),
                new PropertyMetadata(99, OnAssistPropertyChanged));

        public static int GetMaxValue(DependencyObject element) => (int)Validate(element).GetValue(MaxValueProperty);

        public static void SetMaxValue(DependencyObject element, int value) => Validate(element).SetValue(MaxValueProperty, value);

        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.RegisterAttached(
                "ShowZero",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(false, OnAssistPropertyChanged));

        public static bool GetShowZero(DependencyObject element) => (bool)Validate(element).GetValue(ShowZeroProperty);

        public static void SetShowZero(DependencyObject element, bool value) => Validate(element).SetValue(ShowZeroProperty, value);

        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.RegisterAttached(
                "IsDot",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(false, OnAssistPropertyChanged));

        public static bool GetIsDot(DependencyObject element) => (bool)Validate(element).GetValue(IsDotProperty);

        public static void SetIsDot(DependencyObject element, bool value) => Validate(element).SetValue(IsDotProperty, value);

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalBadgeVariant),
                typeof(BadgeAssist),
                new PropertyMetadata(CrystalBadgeVariant.Destructive, OnAssistPropertyChanged));

        public static CrystalBadgeVariant GetVariant(DependencyObject element) => (CrystalBadgeVariant)Validate(element).GetValue(VariantProperty);

        public static void SetVariant(DependencyObject element, CrystalBadgeVariant value) => Validate(element).SetValue(VariantProperty, value);

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(BadgePlacementMode),
                typeof(BadgeAssist),
                new PropertyMetadata(BadgePlacementMode.TopRight, OnAssistPropertyChanged));

        public static BadgePlacementMode GetPlacement(DependencyObject element) => (BadgePlacementMode)Validate(element).GetValue(PlacementProperty);

        public static void SetPlacement(DependencyObject element, BadgePlacementMode value) => Validate(element).SetValue(PlacementProperty, value);

        public static readonly DependencyProperty OffsetProperty =
            DependencyProperty.RegisterAttached(
                "Offset",
                typeof(Point),
                typeof(BadgeAssist),
                new PropertyMetadata(default(Point), OnAssistPropertyChanged));

        public static Point GetOffset(DependencyObject element) => (Point)Validate(element).GetValue(OffsetProperty);

        public static void SetOffset(DependencyObject element, Point value) => Validate(element).SetValue(OffsetProperty, value);

        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.RegisterAttached(
                "ShowCutout",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(false, OnAssistPropertyChanged));

        public static bool GetShowCutout(DependencyObject element) => (bool)Validate(element).GetValue(ShowCutoutProperty);

        public static void SetShowCutout(DependencyObject element, bool value) => Validate(element).SetValue(ShowCutoutProperty, value);

        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.RegisterAttached(
                "AnimateOnChange",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(true, OnAssistPropertyChanged));

        public static bool GetAnimateOnChange(DependencyObject element) => (bool)Validate(element).GetValue(AnimateOnChangeProperty);

        public static void SetAnimateOnChange(DependencyObject element, bool value) => Validate(element).SetValue(AnimateOnChangeProperty, value);

        public static readonly DependencyProperty BadgeBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "BadgeBackground",
                typeof(Brush),
                typeof(BadgeAssist),
                new PropertyMetadata(null, OnAssistPropertyChanged));

        public static Brush? GetBadgeBackground(DependencyObject element) => (Brush?)Validate(element).GetValue(BadgeBackgroundProperty);

        public static void SetBadgeBackground(DependencyObject element, Brush? value) => Validate(element).SetValue(BadgeBackgroundProperty, value);

        public static readonly DependencyProperty BadgeForegroundProperty =
            DependencyProperty.RegisterAttached(
                "BadgeForeground",
                typeof(Brush),
                typeof(BadgeAssist),
                new PropertyMetadata(null, OnAssistPropertyChanged));

        public static Brush? GetBadgeForeground(DependencyObject element) => (Brush?)Validate(element).GetValue(BadgeForegroundProperty);

        public static void SetBadgeForeground(DependencyObject element, Brush? value) => Validate(element).SetValue(BadgeForegroundProperty, value);

        #endregion Attached Properties

        private static DependencyObject Validate(DependencyObject element)
            => element ?? throw new ArgumentNullException(nameof(element));

        private static void OnAssistPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement element)
                return;

            var host = (BadgeAdornerHost?)element.GetValue(HostStateProperty);
            if (host is null)
            {
                // Do not create infrastructure if the badge has not been activated by a value or a dot yet
                if (GetValue(element) is null && !GetIsDot(element))
                    return;

                host = new BadgeAdornerHost(element);
                element.SetValue(HostStateProperty, host);
            }

            host.Sync();
        }

        private sealed class BadgeAdornerHost
        {
            private readonly FrameworkElement _target;
            private BadgeAdorner? _adorner;
            private AdornerLayer? _layer;

            public BadgeAdornerHost(FrameworkElement target)
            {
                _target = target;
                _target.Loaded += OnTargetLoaded;
                _target.Unloaded += OnTargetUnloaded;
                _target.IsVisibleChanged += OnTargetIsVisibleChanged;
            }

            public void Sync()
            {
                var shouldExist = GetValue(_target) is not null || GetIsDot(_target);

                if (!shouldExist)
                {
                    if (_adorner is not null)
                        _adorner.UpdateFromTarget();
                    DetachAdorner();
                    return;
                }

                if (_target.IsLoaded && _target.IsVisible)
                    EnsureAdorner();

                _adorner?.UpdateFromTarget();
            }

            private void OnTargetLoaded(object sender, RoutedEventArgs e)
            {
                if ((GetValue(_target) is not null || GetIsDot(_target)) && _target.IsVisible)
                {
                    EnsureAdorner();
                    _adorner?.UpdateFromTarget();
                }
            }

            private void OnTargetUnloaded(object sender, RoutedEventArgs e) => DetachAdorner();

            private void OnTargetIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
            {
                if ((bool)e.NewValue && _target.IsLoaded && (GetValue(_target) is not null || GetIsDot(_target)))
                {
                    EnsureAdorner();
                    _adorner?.UpdateFromTarget();
                }
                else
                {
                    DetachAdorner();
                }
            }

            private void EnsureAdorner()
            {
                if (_adorner is not null)
                    return;

                var layer = AdornerLayer.GetAdornerLayer(_target);
                if (layer is null)
                    return;

                _layer = layer;
                _adorner = new BadgeAdorner(_target);
                _layer.Add(_adorner);
            }

            private void DetachAdorner()
            {
                if (_adorner is not null && _layer is not null)
                    _layer.Remove(_adorner);

                _adorner?.DisposeVisual();
                _adorner = null;
                _layer = null;
            }
        }

        private sealed class BadgeAdorner : Adorner
        {
            private readonly Badge _badge;
            private BadgePlacementMode _placement = BadgePlacementMode.TopRight;
            private Point _offset;

            public BadgeAdorner(FrameworkElement adornedElement) : base(adornedElement)
            {
                IsHitTestVisible = false;
                UseLayoutRounding = true;
                SnapsToDevicePixels = true;

                _badge = new Badge
                {
                    IsHitTestVisible = false,
                    Focusable = false,
                    IsTabStop = false
                };

                AddVisualChild(_badge);
                UpdateFromTarget();
            }

            protected override int VisualChildrenCount => 1;

            protected override Visual GetVisualChild(int index)
                => index == 0 ? _badge : throw new ArgumentOutOfRangeException(nameof(index));

            public void UpdateFromTarget()
            {
                var target = AdornedElement;

                _badge.MaxValue = GetMaxValue(target);
                _badge.ShowZero = GetShowZero(target);
                _badge.IsDot = GetIsDot(target);
                _badge.Variant = GetVariant(target);
                _badge.ShowCutout = GetShowCutout(target);
                _badge.AnimateOnChange = GetAnimateOnChange(target);
                _badge.Value = BadgeAssist.GetValue(target);

                ApplyOptionalBrush(Control.BackgroundProperty, GetBadgeBackground(target));
                ApplyOptionalBrush(Control.ForegroundProperty, GetBadgeForeground(target));

                var nextPlacement = GetPlacement(target);
                var nextOffset = GetOffset(target);
                if (_placement != nextPlacement || _offset != nextOffset)
                {
                    _placement = nextPlacement;
                    _offset = nextOffset;
                    InvalidateArrange();
                }
            }

            public void DisposeVisual() => RemoveVisualChild(_badge);

            private void ApplyOptionalBrush(DependencyProperty property, Brush? brush)
            {
                if (brush is not null)
                    _badge.SetValue(property, brush);
                else
                    _badge.ClearValue(property);
            }

            protected override Size MeasureOverride(Size constraint)
            {
                _badge.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                return AdornedElement.RenderSize;
            }

            protected override Size ArrangeOverride(Size finalSize)
            {
                var badgeSize = _badge.DesiredSize;
                var pos = BadgePlacementHelper.CalculatePosition(finalSize, badgeSize, _placement, _offset);
                _badge.Arrange(new Rect(pos, badgeSize));
                return finalSize;
            }
        }
    }
}