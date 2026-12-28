using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that anchor a badge to any framework element; the badge is drawn in the adorner layer above the element.</summary>
    public static class BadgeAssist
    {
        private static readonly DependencyProperty HostStateProperty =
            DependencyProperty.RegisterAttached(
                "HostState",
                typeof(BadgeAdornerHost),
                typeof(BadgeAssist),
                new PropertyMetadata(null));

        #region Attached Properties

        /// <summary>Identifies the <c>Value</c> attached property.</summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.RegisterAttached(
                "Value",
                typeof(object),
                typeof(BadgeAssist),
                new PropertyMetadata(null, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>Value</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetValue(DependencyObject element) => Validate(element).GetValue(ValueProperty);

        /// <summary>Sets the value of the <c>Value</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetValue(DependencyObject element, object? value) => Validate(element).SetValue(ValueProperty, value);

        // Round-20 F20-CMP-06: literal cap semantics, see Badged.MaxValue.
        private static bool IsValidMaxValue(object value) => value is int maxValue && maxValue >= 0;

        /// <summary>Identifies the <c>MaxValue</c> attached property.</summary>
        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.RegisterAttached(
                "MaxValue",
                typeof(int),
                typeof(BadgeAssist),
                new PropertyMetadata(99, OnAssistPropertyChanged),
                IsValidMaxValue);

        /// <summary>Gets the value of the <c>MaxValue</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static int GetMaxValue(DependencyObject element) => (int)Validate(element).GetValue(MaxValueProperty);

        /// <summary>Sets the value of the <c>MaxValue</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetMaxValue(DependencyObject element, int value) => Validate(element).SetValue(MaxValueProperty, value);

        /// <summary>Identifies the <c>ShowZero</c> attached property.</summary>
        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.RegisterAttached(
                "ShowZero",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(false, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>ShowZero</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowZero(DependencyObject element) => (bool)Validate(element).GetValue(ShowZeroProperty);

        /// <summary>Sets the value of the <c>ShowZero</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowZero(DependencyObject element, bool value) => Validate(element).SetValue(ShowZeroProperty, value);

        /// <summary>Identifies the <c>IsDot</c> attached property.</summary>
        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.RegisterAttached(
                "IsDot",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(false, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>IsDot</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsDot(DependencyObject element) => (bool)Validate(element).GetValue(IsDotProperty);

        /// <summary>Sets the value of the <c>IsDot</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsDot(DependencyObject element, bool value) => Validate(element).SetValue(IsDotProperty, value);

        /// <summary>Identifies the <c>Variant</c> attached property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalBadgeVariant),
                typeof(BadgeAssist),
                new PropertyMetadata(CrystalBadgeVariant.Destructive, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>Variant</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalBadgeVariant GetVariant(DependencyObject element) => (CrystalBadgeVariant)Validate(element).GetValue(VariantProperty);

        /// <summary>Sets the value of the <c>Variant</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, CrystalBadgeVariant value) => Validate(element).SetValue(VariantProperty, value);

        /// <summary>Identifies the <c>Placement</c> attached property.</summary>
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(BadgePlacementMode),
                typeof(BadgeAssist),
                new PropertyMetadata(BadgePlacementMode.TopRight, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>Placement</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static BadgePlacementMode GetPlacement(DependencyObject element) => (BadgePlacementMode)Validate(element).GetValue(PlacementProperty);

        /// <summary>Sets the value of the <c>Placement</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetPlacement(DependencyObject element, BadgePlacementMode value) => Validate(element).SetValue(PlacementProperty, value);

        /// <summary>Identifies the <c>Offset</c> attached property.</summary>
        public static readonly DependencyProperty OffsetProperty =
            DependencyProperty.RegisterAttached(
                "Offset",
                typeof(Point),
                typeof(BadgeAssist),
                new PropertyMetadata(default(Point), OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>Offset</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Point GetOffset(DependencyObject element) => (Point)Validate(element).GetValue(OffsetProperty);

        /// <summary>Sets the value of the <c>Offset</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetOffset(DependencyObject element, Point value) => Validate(element).SetValue(OffsetProperty, value);

        /// <summary>Identifies the <c>ShowCutout</c> attached property.</summary>
        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.RegisterAttached(
                "ShowCutout",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(false, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>ShowCutout</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowCutout(DependencyObject element) => (bool)Validate(element).GetValue(ShowCutoutProperty);

        /// <summary>Sets the value of the <c>ShowCutout</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowCutout(DependencyObject element, bool value) => Validate(element).SetValue(ShowCutoutProperty, value);

        /// <summary>Identifies the <c>AnimateOnChange</c> attached property.</summary>
        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.RegisterAttached(
                "AnimateOnChange",
                typeof(bool),
                typeof(BadgeAssist),
                new PropertyMetadata(true, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>AnimateOnChange</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetAnimateOnChange(DependencyObject element) => (bool)Validate(element).GetValue(AnimateOnChangeProperty);

        /// <summary>Sets the value of the <c>AnimateOnChange</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAnimateOnChange(DependencyObject element, bool value) => Validate(element).SetValue(AnimateOnChangeProperty, value);

        /// <summary>Identifies the <c>BadgeBackground</c> attached property.</summary>
        public static readonly DependencyProperty BadgeBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "BadgeBackground",
                typeof(Brush),
                typeof(BadgeAssist),
                new PropertyMetadata(null, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>BadgeBackground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetBadgeBackground(DependencyObject element) => (Brush?)Validate(element).GetValue(BadgeBackgroundProperty);

        /// <summary>Sets the value of the <c>BadgeBackground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetBadgeBackground(DependencyObject element, Brush? value) => Validate(element).SetValue(BadgeBackgroundProperty, value);

        /// <summary>Identifies the <c>BadgeForeground</c> attached property.</summary>
        public static readonly DependencyProperty BadgeForegroundProperty =
            DependencyProperty.RegisterAttached(
                "BadgeForeground",
                typeof(Brush),
                typeof(BadgeAssist),
                new PropertyMetadata(null, OnAssistPropertyChanged));

        /// <summary>Gets the value of the <c>BadgeForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetBadgeForeground(DependencyObject element) => (Brush?)Validate(element).GetValue(BadgeForegroundProperty);

        /// <summary>Sets the value of the <c>BadgeForeground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

            /// <summary>Keeps the badge adorner of one framework element in sync with its attached property values.</summary>
            /// <param name="target">The framework element whose badge adorner is kept in sync.</param>
            public BadgeAdornerHost(FrameworkElement target)
            {
                _target = target;
                _target.Loaded += OnTargetLoaded;
                _target.Unloaded += OnTargetUnloaded;
                _target.IsVisibleChanged += OnTargetIsVisibleChanged;
            }

            /// <summary>Creates, updates or removes the badge adorner so that it matches the current attached property values of the target element.</summary>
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

            /// <summary>An adorner that hosts the <c>Badge</c> shown for a target element and positions it according to the placement and offset properties.</summary>
            /// <param name="adornedElement">The element the adorner is attached to.</param>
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

            /// <summary>Gets the number of visual child elements: the single hosted badge.</summary>
            protected override int VisualChildrenCount => 1;

            /// <summary>Returns the badge hosted by this adorner.</summary>
            /// <param name="index">The zero-based index of the visual child.</param>
            protected override Visual GetVisualChild(int index)
                => index == 0 ? _badge : throw new ArgumentOutOfRangeException(nameof(index));

            /// <summary>Copies the attached property values of the target element onto the badge and re-arranges it when its placement or offset changed.</summary>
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

            /// <summary>Removes the hosted badge from the visual tree when the adorner is detached.</summary>
            public void DisposeVisual() => RemoveVisualChild(_badge);

            private void ApplyOptionalBrush(DependencyProperty property, Brush? brush)
            {
                if (brush is not null)
                    _badge.SetValue(property, brush);
                else
                    _badge.ClearValue(property);
            }

            /// <summary>Measures the badge the adorner hosts.</summary>
            /// <param name="constraint">The available size that the parent can give to this adorner.</param>
            protected override Size MeasureOverride(Size constraint)
            {
                _badge.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                return AdornedElement.RenderSize;
            }

            /// <summary>Places the badge over the target element at the position computed from the placement and offset.</summary>
            /// <param name="finalSize">The final size the adorner has been given.</param>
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