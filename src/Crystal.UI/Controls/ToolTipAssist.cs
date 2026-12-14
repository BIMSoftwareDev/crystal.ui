using Crystal.UI.Theming;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Визуальный вариант всплывающей подсказки.
    /// </summary>
    public enum ToolTipVariant
    {
        /// <summary>
        /// Определяется автоматически (наследуется с PlacementTarget, иначе Compact).
        /// </summary>
        Auto = 0,

        /// <summary>
        /// Компактная контрастная (инверсная) плашка.
        /// </summary>
        Compact = 1,

        /// <summary>
        /// Расширенная карточка на токенах Popover для заголовков и длинных описаний.
        /// </summary>
        Rich = 2
    }

    /// <summary>
    /// Предпочтительная сторона появления подсказки относительно целевого контрола.
    /// </summary>
    public enum ToolTipPlacement
    {
        Auto = 0,
        Top = 1,
        Bottom = 2,
        Left = 3,
        Right = 4
    }

    /// <summary>
    /// Выравнивание подсказки вдоль грани целевого контрола.
    /// </summary>
    public enum ToolTipAlignment
    {
        Auto = 0,
        Center = 1,
        Start = 2,
        End = 3
    }

    public static class ToolTipAssist
    {
        public const double DefaultSideOffset = 6.0;
        private const double _shadowBleed = 16.0;
        private const double _slideDistance = 6.0;
        private const double _initialScale = 0.95;

        private const int _gwlExstyle = -20;
        private const int _wsExTransparent = 0x00000020;

        private static readonly TimeSpan _fallbackOpenDuration = TimeSpan.FromMilliseconds(200);
        private static readonly TimeSpan _fallbackCloseDuration = TimeSpan.FromMilliseconds(150);

        private static readonly CubicEase _easeOut = CreateEase(EasingMode.EaseOut);
        private static readonly CubicEase _easeIn = CreateEase(EasingMode.EaseIn);

        private static readonly RoutedEventHandler _openedHandler = OnToolTipOpened;
        private static readonly RoutedEventHandler _closedHandler = OnToolTipClosed;

        private static bool _serviceDefaultsApplied;

        public static readonly Thickness ShadowBleedMargin = new(_shadowBleed);

        private static readonly DependencyProperty _activeToolTipProperty =
            DependencyProperty.RegisterAttached(
                "ActiveToolTip",
                typeof(WeakReference<ToolTip>),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        private static readonly DependencyProperty _isClosingAnimatingProperty =
            DependencyProperty.RegisterAttached(
                "IsClosingAnimating",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false));

        private static readonly DependencyProperty _closingVersionProperty =
            DependencyProperty.RegisterAttached(
                "ClosingVersion",
                typeof(int),
                typeof(ToolTipAssist),
                new PropertyMetadata(0));

        static ToolTipAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(FrameworkElement),
                ToolTipService.ToolTipOpeningEvent,
                new ToolTipEventHandler(OnOwnerToolTipOpening),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(FrameworkContentElement),
                ToolTipService.ToolTipOpeningEvent,
                new ToolTipEventHandler(OnOwnerToolTipOpening),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(FrameworkElement),
                ToolTipService.ToolTipClosingEvent,
                new ToolTipEventHandler(OnOwnerToolTipClosing),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(FrameworkContentElement),
                ToolTipService.ToolTipClosingEvent,
                new ToolTipEventHandler(OnOwnerToolTipClosing),
                handledEventsToo: true);
        }

        private static CubicEase CreateEase(EasingMode mode)
        {
            var ease = new CubicEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }

        #region Global ToolTipService Defaults

        public static void ApplyDefaultServiceTimings(
            int initialShowDelay = 250,
            int betweenShowDelay = 100,
            int showDuration = 12000,
            bool showOnDisabled = true)
        {
            if (_serviceDefaultsApplied)
                return;

            _serviceDefaultsApplied = true;

            TryOverrideMetadata(ToolTipService.InitialShowDelayProperty, initialShowDelay);
            TryOverrideMetadata(ToolTipService.BetweenShowDelayProperty, betweenShowDelay);
            TryOverrideMetadata(ToolTipService.ShowDurationProperty, showDuration);
            TryOverrideMetadata(ToolTipService.ShowOnDisabledProperty, showOnDisabled);
        }

        private static void TryOverrideMetadata(DependencyProperty property, object defaultValue)
        {
            TryOverrideForType(property, typeof(FrameworkElement), defaultValue);
            TryOverrideForType(property, typeof(FrameworkContentElement), defaultValue);
        }

        private static void TryOverrideForType(DependencyProperty property, Type targetType, object defaultValue)
        {
            try
            {
                property.OverrideMetadata(targetType, new FrameworkPropertyMetadata(defaultValue));
            }
            catch (ArgumentException)
            {
                // Метаданные для данного типа уже были переопределены хост-приложением или сторонней библиотекой.
            }
        }

        #endregion Global ToolTipService Defaults

        #region Variant

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ToolTipVariant),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipVariant.Auto));

        public static void SetVariant(DependencyObject element, ToolTipVariant value)
            => element.SetValue(VariantProperty, value);

        public static ToolTipVariant GetVariant(DependencyObject element)
            => (ToolTipVariant)element.GetValue(VariantProperty);

        #endregion Variant

        #region Header, Shortcut & Icon

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.RegisterAttached(
                "Header",
                typeof(object),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetHeader(DependencyObject element, object? value)
            => element.SetValue(HeaderProperty, value);

        public static object? GetHeader(DependencyObject element)
            => element.GetValue(HeaderProperty);

        public static readonly DependencyProperty ShortcutProperty =
            DependencyProperty.RegisterAttached(
                "Shortcut",
                typeof(string),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetShortcut(DependencyObject element, string? value)
            => element.SetValue(ShortcutProperty, value);

        public static string? GetShortcut(DependencyObject element)
            => (string?)element.GetValue(ShortcutProperty);

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetIcon(DependencyObject element, object? value)
            => element.SetValue(IconProperty, value);

        public static object? GetIcon(DependencyObject element)
            => element.GetValue(IconProperty);

        #endregion Header, Shortcut & Icon

        #region Placement, Alignment & SideOffset

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(ToolTipPlacement),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipPlacement.Auto));

        public static void SetPlacement(DependencyObject element, ToolTipPlacement value)
            => element.SetValue(PlacementProperty, value);

        public static ToolTipPlacement GetPlacement(DependencyObject element)
            => (ToolTipPlacement)element.GetValue(PlacementProperty);

        public static readonly DependencyProperty AlignmentProperty =
            DependencyProperty.RegisterAttached(
                "Alignment",
                typeof(ToolTipAlignment),
                typeof(ToolTipAssist),
                new PropertyMetadata(ToolTipAlignment.Auto));

        public static void SetAlignment(DependencyObject element, ToolTipAlignment value)
            => element.SetValue(AlignmentProperty, value);

        public static ToolTipAlignment GetAlignment(DependencyObject element)
            => (ToolTipAlignment)element.GetValue(AlignmentProperty);

        public static readonly DependencyProperty SideOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SideOffset",
                typeof(double),
                typeof(ToolTipAssist),
                new PropertyMetadata(double.NaN));

        [TypeConverter(typeof(LengthConverter))]
        public static void SetSideOffset(DependencyObject element, double value)
            => element.SetValue(SideOffsetProperty, value);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetSideOffset(DependencyObject element)
            => (double)element.GetValue(SideOffsetProperty);

        #endregion Placement, Alignment & SideOffset

        #region Appearance & Behavior

        public static readonly DependencyProperty MaxWidthProperty =
            DependencyProperty.RegisterAttached(
                "MaxWidth",
                typeof(double),
                typeof(ToolTipAssist),
                new PropertyMetadata(double.NaN));

        [TypeConverter(typeof(LengthConverter))]
        public static void SetMaxWidth(DependencyObject element, double value)
            => element.SetValue(MaxWidthProperty, value);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetMaxWidth(DependencyObject element)
            => (double)element.GetValue(MaxWidthProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ToolTipAssist),
                new PropertyMetadata(default(CornerRadius)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        public static readonly DependencyProperty ShadowEffectProperty =
            DependencyProperty.RegisterAttached(
                "ShadowEffect",
                typeof(Effect),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        public static void SetShadowEffect(DependencyObject element, Effect? value)
            => element.SetValue(ShadowEffectProperty, value);

        public static Effect? GetShadowEffect(DependencyObject element)
            => (Effect?)element.GetValue(ShadowEffectProperty);

        public static readonly DependencyProperty ShowShadowProperty =
            DependencyProperty.RegisterAttached(
                "ShowShadow",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(true));

        public static void SetShowShadow(DependencyObject element, bool value)
            => element.SetValue(ShowShadowProperty, value);

        public static bool GetShowShadow(DependencyObject element)
            => (bool)element.GetValue(ShowShadowProperty);

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsAnimationEnabled",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(true));

        public static void SetIsAnimationEnabled(DependencyObject element, bool value)
            => element.SetValue(IsAnimationEnabledProperty, value);

        public static bool GetIsAnimationEnabled(DependencyObject element)
            => (bool)element.GetValue(IsAnimationEnabledProperty);

        public static readonly DependencyProperty IsInteractiveProperty =
            DependencyProperty.RegisterAttached(
                "IsInteractive",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false));

        public static void SetIsInteractive(DependencyObject element, bool value)
            => element.SetValue(IsInteractiveProperty, value);

        public static bool GetIsInteractive(DependencyObject element)
            => (bool)element.GetValue(IsInteractiveProperty);

        #endregion Appearance & Behavior

        #region Internal Theme Sub-Tokens (Template Infrastructure)

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
            => element.SetValue(DescriptionForegroundProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetDescriptionForeground(DependencyObject element)
            => (Brush?)element.GetValue(DescriptionForegroundProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "KbdBackground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdBackground(DependencyObject element, Brush? value)
            => element.SetValue(KbdBackgroundProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdBackground(DependencyObject element)
            => (Brush?)element.GetValue(KbdBackgroundProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "KbdBorderBrush",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdBorderBrush(DependencyObject element, Brush? value)
            => element.SetValue(KbdBorderBrushProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdBorderBrush(DependencyObject element)
            => (Brush?)element.GetValue(KbdBorderBrushProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty KbdForegroundProperty =
            DependencyProperty.RegisterAttached(
                "KbdForeground",
                typeof(Brush),
                typeof(ToolTipAssist),
                new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetKbdForeground(DependencyObject element, Brush? value)
            => element.SetValue(KbdForegroundProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Brush? GetKbdForeground(DependencyObject element)
            => (Brush?)element.GetValue(KbdForegroundProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty IsManagedProperty =
            DependencyProperty.RegisterAttached(
                "IsManaged",
                typeof(bool),
                typeof(ToolTipAssist),
                new PropertyMetadata(false, OnIsManagedChanged));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetIsManaged(DependencyObject element, bool value)
            => element.SetValue(IsManagedProperty, value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool GetIsManaged(DependencyObject element)
            => (bool)element.GetValue(IsManagedProperty);

        #endregion Internal Theme Sub-Tokens (Template Infrastructure)

        #region Placement & Animation Lifecycle

        private static void OnIsManagedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ToolTip toolTip)
                return;

            toolTip.Opened -= _openedHandler;
            toolTip.Closed -= _closedHandler;

            if ((bool)e.NewValue)
            {
                if (toolTip.ReadLocalValue(ToolTip.CustomPopupPlacementCallbackProperty) == DependencyProperty.UnsetValue)
                {
                    toolTip.SetCurrentValue(
                        ToolTip.CustomPopupPlacementCallbackProperty,
                        CreatePlacementCallback(toolTip));
                }

                toolTip.Opened += _openedHandler;
                toolTip.Closed += _closedHandler;
            }
        }

        private static CustomPopupPlacementCallback CreatePlacementCallback(ToolTip toolTip)
        {
            var weakToolTip = new WeakReference<ToolTip>(toolTip);
            return (popupSize, targetSize, _) =>
                weakToolTip.TryGetTarget(out var current)
                    ? CalculatePlacement(current, popupSize, targetSize)
                    : [];
        }

        private static CustomPopupPlacement[] CalculatePlacement(
            ToolTip toolTip,
            Size popupSize,
            Size targetSize)
        {
            var dpi = GetEffectiveDpi(toolTip);
            var bleedX = _shadowBleed * dpi.DpiScaleX;
            var bleedY = _shadowBleed * dpi.DpiScaleY;

            var side = ResolvePlacement(toolTip);
            var align = ResolveAlignment(toolTip);
            var sideOffset = ResolveSideOffset(toolTip);

            var offsetX = sideOffset * dpi.DpiScaleX;
            var offsetY = sideOffset * dpi.DpiScaleY;

            var alignedX = align switch
            {
                ToolTipAlignment.Start => -bleedX,
                ToolTipAlignment.End => targetSize.Width - popupSize.Width + bleedX,
                _ => (targetSize.Width - popupSize.Width) * 0.5
            };

            var alignedY = align switch
            {
                ToolTipAlignment.Start => -bleedY,
                ToolTipAlignment.End => targetSize.Height - popupSize.Height + bleedY,
                _ => (targetSize.Height - popupSize.Height) * 0.5
            };

            var topY = -popupSize.Height + bleedY - offsetY;
            var bottomY = targetSize.Height - bleedY + offsetY;
            var leftX = -popupSize.Width + bleedX - offsetX;
            var rightX = targetSize.Width - bleedX + offsetX;

            var top = new CustomPopupPlacement(new Point(alignedX, topY), PopupPrimaryAxis.Horizontal);
            var bottom = new CustomPopupPlacement(new Point(alignedX, bottomY), PopupPrimaryAxis.Horizontal);
            var left = new CustomPopupPlacement(new Point(leftX, alignedY), PopupPrimaryAxis.Vertical);
            var right = new CustomPopupPlacement(new Point(rightX, alignedY), PopupPrimaryAxis.Vertical);

            return side switch
            {
                ToolTipPlacement.Bottom => [bottom, top],
                ToolTipPlacement.Left => [left, right],
                ToolTipPlacement.Right => [right, left],
                _ => [top, bottom]
            };
        }

        private static void OnOwnerToolTipOpening(object sender, ToolTipEventArgs e)
        {
            if (sender is not DependencyObject owner)
                return;

            // Если предыдущий экземпляр ToolTip для этого элемента ещё доигрывает анимацию закрытия —
            // отменяем закрытие и переиспользуем или принудительно закрываем старый.
            if (owner.GetValue(_activeToolTipProperty) is WeakReference<ToolTip> weakOld &&
                weakOld.TryGetTarget(out var activeToolTip))
            {
                var nextVersion = (int)owner.GetValue(_closingVersionProperty) + 1;
                owner.SetValue(_closingVersionProperty, nextVersion);

                var currentContent = ToolTipService.GetToolTip(owner);
                if (ReferenceEquals(currentContent, activeToolTip))
                {
                    if ((bool)activeToolTip.GetValue(_isClosingAnimatingProperty))
                    {
                        activeToolTip.SetValue(_isClosingAnimatingProperty, false);
                        if (activeToolTip.IsOpen)
                        {
                            // Уже открыт (закрытие было перехвачено) — просто запускаем анимацию открытия заново
                            PlayOpenAnimation(activeToolTip);
                            e.Handled = true;
                            return;
                        }
                    }
                }
                else if (activeToolTip.IsOpen)
                {
                    // Для краткой записи (ToolTip="String") PopupControlService создает новый экземпляр ToolTip,
                    // поэтому старый экземпляр нужно немедленно закрыть.
                    activeToolTip.SetValue(_isClosingAnimatingProperty, false);
                    activeToolTip.SetCurrentValue(ToolTip.IsOpenProperty, false);
                }
            }
        }

        private static void OnToolTipOpened(object sender, RoutedEventArgs e)
        {
            if (sender is not ToolTip toolTip)
                return;

            toolTip.SetValue(_isClosingAnimatingProperty, false);

            if (toolTip.PlacementTarget is DependencyObject owner)
            {
                var nextVersion = (int)owner.GetValue(_closingVersionProperty) + 1;
                owner.SetValue(_closingVersionProperty, nextVersion);
                owner.SetValue(_activeToolTipProperty, new WeakReference<ToolTip>(toolTip));
            }

            SetPopupClickThrough(toolTip, clickThrough: !ResolveIsInteractive(toolTip));
            PlayOpenAnimation(toolTip);
        }

        private static void PlayOpenAnimation(ToolTip toolTip)
        {
            if (toolTip.Template is null)
                return;

            // Гарантируем, что визуальное дерево шаблона создано до поиска PART_AnimatedRoot
            toolTip.ApplyTemplate();

            if (toolTip.Template.FindName("PART_AnimatedRoot", toolTip) is not FrameworkElement animatedRoot)
                return;

            var scale = toolTip.Template.FindName("PART_ScaleTransform", toolTip) as ScaleTransform;
            var translate = toolTip.Template.FindName("PART_TranslateTransform", toolTip) as TranslateTransform;

            var duration = ResolveOpenAnimationDuration(toolTip);
            if (!ResolveIsAnimationEnabled(toolTip) || duration <= TimeSpan.Zero)
            {
                ClearAnimations(animatedRoot, scale, translate);
                return;
            }

            var actualSide = ResolveActualSide(toolTip);
            var (origin, startX, startY) = GetSlideVector(actualSide);

            animatedRoot.RenderTransformOrigin = origin;

            var animDuration = new Duration(duration);

            // Сбрасываем предыдущие анимации и фиксируем стартовое состояние перед запуском
            animatedRoot.BeginAnimation(UIElement.OpacityProperty, null);
            animatedRoot.Opacity = 0.0;

            var opacityAnim = new DoubleAnimation(0.0, 1.0, animDuration)
            {
                EasingFunction = _easeOut,
                FillBehavior = FillBehavior.HoldEnd
            };
            animatedRoot.BeginAnimation(UIElement.OpacityProperty, opacityAnim);

            if (scale is not null && !scale.IsFrozen)
            {
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                scale.ScaleX = _initialScale;
                scale.ScaleY = _initialScale;

                var scaleAnim = new DoubleAnimation(_initialScale, 1.0, animDuration)
                {
                    EasingFunction = _easeOut,
                    FillBehavior = FillBehavior.HoldEnd
                };
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }

            if (translate is not null && !translate.IsFrozen)
            {
                translate.BeginAnimation(TranslateTransform.XProperty, null);
                translate.BeginAnimation(TranslateTransform.YProperty, null);
                translate.X = startX;
                translate.Y = startY;

                if (Math.Abs(startX) > double.Epsilon)
                {
                    var moveX = new DoubleAnimation(startX, 0.0, animDuration)
                    {
                        EasingFunction = _easeOut,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.XProperty, moveX);
                }
                else if (Math.Abs(startY) > double.Epsilon)
                {
                    var moveY = new DoubleAnimation(startY, 0.0, animDuration)
                    {
                        EasingFunction = _easeOut,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.YProperty, moveY);
                }
            }
        }

        private static void OnOwnerToolTipClosing(object sender, ToolTipEventArgs e)
        {
            if (e.Handled || sender is not DependencyObject owner)
                return;

            var toolTip = ToolTipService.GetToolTip(owner) as ToolTip;
            if (toolTip is null &&
                owner.GetValue(_activeToolTipProperty) is WeakReference<ToolTip> weakRef)
            {
                weakRef.TryGetTarget(out toolTip);
            }

            if (toolTip is null || !GetIsManaged(toolTip) || !toolTip.IsOpen || toolTip.Template is null)
                return;

            // Если уже в процессе закрытия — не перезапускаем
            if ((bool)toolTip.GetValue(_isClosingAnimatingProperty))
            {
                e.Handled = true;
                return;
            }

            var duration = ResolveCloseAnimationDuration(toolTip);
            if (!ResolveIsAnimationEnabled(toolTip) || duration <= TimeSpan.Zero)
                return;

            toolTip.ApplyTemplate();

            if (toolTip.Template.FindName("PART_AnimatedRoot", toolTip) is not FrameworkElement animatedRoot)
                return;

            var scale = toolTip.Template.FindName("PART_ScaleTransform", toolTip) as ScaleTransform;
            var translate = toolTip.Template.FindName("PART_TranslateTransform", toolTip) as TranslateTransform;

            // Перехватываем мгновенное закрытие PopupControlService, чтобы проиграть анимацию исчезновения
            e.Handled = true;
            toolTip.SetValue(_isClosingAnimatingProperty, true);

            var version = (int)owner.GetValue(_closingVersionProperty) + 1;
            owner.SetValue(_closingVersionProperty, version);

            var actualSide = ResolveActualSide(toolTip);
            var (origin, endX, endY) = GetSlideVector(actualSide);
            animatedRoot.RenderTransformOrigin = origin;

            var animDuration = new Duration(duration);

            var opacityAnim = new DoubleAnimation(animatedRoot.Opacity, 0.0, animDuration)
            {
                EasingFunction = _easeIn,
                FillBehavior = FillBehavior.HoldEnd
            };

            opacityAnim.Completed += (_, _) =>
            {
                if ((int)owner.GetValue(_closingVersionProperty) != version)
                    return;

                if (!(bool)toolTip.GetValue(_isClosingAnimatingProperty))
                    return;

                toolTip.SetValue(_isClosingAnimatingProperty, false);
                toolTip.SetCurrentValue(ToolTip.IsOpenProperty, false);
            };

            animatedRoot.BeginAnimation(UIElement.OpacityProperty, opacityAnim);

            if (scale is not null && !scale.IsFrozen)
            {
                var scaleXAnim = new DoubleAnimation(scale.ScaleX, _initialScale, animDuration)
                {
                    EasingFunction = _easeIn,
                    FillBehavior = FillBehavior.HoldEnd
                };
                var scaleYAnim = new DoubleAnimation(scale.ScaleY, _initialScale, animDuration)
                {
                    EasingFunction = _easeIn,
                    FillBehavior = FillBehavior.HoldEnd
                };
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleXAnim);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleYAnim);
            }

            if (translate is not null && !translate.IsFrozen)
            {
                if (Math.Abs(endX) > double.Epsilon)
                {
                    var moveX = new DoubleAnimation(translate.X, endX, animDuration)
                    {
                        EasingFunction = _easeIn,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.XProperty, moveX);
                }
                else if (Math.Abs(endY) > double.Epsilon)
                {
                    var moveY = new DoubleAnimation(translate.Y, endY, animDuration)
                    {
                        EasingFunction = _easeIn,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.YProperty, moveY);
                }
            }
        }

        private static void OnToolTipClosed(object sender, RoutedEventArgs e)
        {
            if (sender is not ToolTip toolTip)
                return;

            toolTip.SetValue(_isClosingAnimatingProperty, false);

            if (toolTip.Template is null)
                return;

            if (toolTip.Template.FindName("PART_AnimatedRoot", toolTip) is FrameworkElement animatedRoot)
            {
                var scale = toolTip.Template.FindName("PART_ScaleTransform", toolTip) as ScaleTransform;
                var translate = toolTip.Template.FindName("PART_TranslateTransform", toolTip) as TranslateTransform;
                ClearAnimations(animatedRoot, scale, translate);
            }
        }

        private static (Point Origin, double OffsetX, double OffsetY) GetSlideVector(ToolTipPlacement actualSide)
        {
            return actualSide switch
            {
                ToolTipPlacement.Bottom => (new Point(0.5, 0.0), 0.0, -_slideDistance),
                ToolTipPlacement.Left => (new Point(1.0, 0.5), _slideDistance, 0.0),
                ToolTipPlacement.Right => (new Point(0.0, 0.5), -_slideDistance, 0.0),
                _ => (new Point(0.5, 1.0), 0.0, _slideDistance)
            };
        }

        private static void ClearAnimations(
            FrameworkElement animatedRoot,
            ScaleTransform? scale,
            TranslateTransform? translate)
        {
            animatedRoot.BeginAnimation(UIElement.OpacityProperty, null);
            animatedRoot.Opacity = 1.0;

            if (scale is not null && !scale.IsFrozen)
            {
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                scale.ScaleX = 1.0;
                scale.ScaleY = 1.0;
            }

            if (translate is not null && !translate.IsFrozen)
            {
                translate.BeginAnimation(TranslateTransform.XProperty, null);
                translate.BeginAnimation(TranslateTransform.YProperty, null);
                translate.X = 0.0;
                translate.Y = 0.0;
            }
        }

        #endregion Placement & Animation Lifecycle

        #region Property Resolution & Helpers

        private static ToolTipPlacement ResolvePlacement(ToolTip toolTip)
        {
            var local = GetPlacement(toolTip);
            if (local != ToolTipPlacement.Auto)
                return local;

            if (toolTip.PlacementTarget is DependencyObject target)
            {
                var fromTarget = GetPlacement(target);
                if (fromTarget != ToolTipPlacement.Auto)
                    return fromTarget;
            }

            return ToolTipPlacement.Top;
        }

        private static ToolTipAlignment ResolveAlignment(ToolTip toolTip)
        {
            var local = GetAlignment(toolTip);
            if (local != ToolTipAlignment.Auto)
                return local;

            if (toolTip.PlacementTarget is DependencyObject target)
            {
                var fromTarget = GetAlignment(target);
                if (fromTarget != ToolTipAlignment.Auto)
                    return fromTarget;
            }

            return ToolTipAlignment.Center;
        }

        private static double ResolveSideOffset(ToolTip toolTip)
        {
            var local = GetSideOffset(toolTip);
            if (!double.IsNaN(local) && !double.IsInfinity(local))
                return local;

            if (toolTip.PlacementTarget is DependencyObject target)
            {
                var fromTarget = GetSideOffset(target);
                if (!double.IsNaN(fromTarget) && !double.IsInfinity(fromTarget))
                    return fromTarget;
            }

            return DefaultSideOffset;
        }

        private static bool ResolveIsAnimationEnabled(ToolTip toolTip)
        {
            if (!GetIsAnimationEnabled(toolTip))
                return false;

            return toolTip.PlacementTarget is not DependencyObject target || GetIsAnimationEnabled(target);
        }

        private static bool ResolveIsInteractive(ToolTip toolTip)
        {
            if (GetIsInteractive(toolTip))
                return true;

            return toolTip.PlacementTarget is DependencyObject target && GetIsInteractive(target);
        }

        private static TimeSpan ResolveOpenAnimationDuration(ToolTip toolTip)
        {
            var resolved = TryResolveThemeDuration(toolTip);
            return resolved > TimeSpan.Zero ? resolved : _fallbackOpenDuration;
        }

        private static TimeSpan ResolveCloseAnimationDuration(ToolTip toolTip)
        {
            var resolved = TryResolveThemeDuration(toolTip);
            if (resolved > TimeSpan.Zero)
            {
                // Анимация закрытия по гайдлайнам shadcn / Material всегда чуть быстрее открытия (~70%)
                return TimeSpan.FromMilliseconds(Math.Max(60.0, resolved.TotalMilliseconds * 0.7));
            }

            return _fallbackCloseDuration;
        }

        private static TimeSpan TryResolveThemeDuration(ToolTip toolTip)
        {
            var resource = toolTip.TryFindResource(CrystalThemeKeys.Motion.Fast);
            return resource switch
            {
                Duration { HasTimeSpan: true } duration => duration.TimeSpan,
                TimeSpan timeSpan => timeSpan,
                _ => TimeSpan.Zero
            };
        }

        private static ToolTipPlacement ResolveActualSide(ToolTip toolTip)
        {
            var preferred = toolTip.Placement switch
            {
                PlacementMode.Bottom => ToolTipPlacement.Bottom,
                PlacementMode.Left => ToolTipPlacement.Left,
                PlacementMode.Right => ToolTipPlacement.Right,
                PlacementMode.Top => ToolTipPlacement.Top,
                _ => ResolvePlacement(toolTip)
            };

            if (toolTip.PlacementTarget is not UIElement target || !target.IsVisible)
                return preferred;

            if (PresentationSource.FromVisual(toolTip) is null || PresentationSource.FromVisual(target) is null)
                return preferred;

            try
            {
                var toolTipCenter = toolTip.PointToScreen(new Point(toolTip.ActualWidth * 0.5, toolTip.ActualHeight * 0.5));
                var targetCenter = target.PointToScreen(new Point(target.RenderSize.Width * 0.5, target.RenderSize.Height * 0.5));

                if (preferred is ToolTipPlacement.Left or ToolTipPlacement.Right)
                    return toolTipCenter.X >= targetCenter.X ? ToolTipPlacement.Right : ToolTipPlacement.Left;

                return toolTipCenter.Y >= targetCenter.Y ? ToolTipPlacement.Bottom : ToolTipPlacement.Top;
            }
            catch (InvalidOperationException)
            {
                return preferred;
            }
        }

        private static DpiScale GetEffectiveDpi(ToolTip toolTip)
        {
            if (toolTip.PlacementTarget is Visual targetVisual)
                return VisualTreeHelper.GetDpi(targetVisual);

            return VisualTreeHelper.GetDpi(toolTip);
        }

        private static void SetPopupClickThrough(ToolTip toolTip, bool clickThrough)
        {
            if (PresentationSource.FromVisual(toolTip) is not HwndSource hwndSource || hwndSource.IsDisposed)
                return;

            var hwnd = hwndSource.Handle;
            if (hwnd == IntPtr.Zero)
                return;

            var exStyle = GetWindowLong(hwnd, _gwlExstyle);
            var nextStyle = clickThrough
                ? (exStyle | _wsExTransparent)
                : (exStyle & ~_wsExTransparent);

            if (nextStyle != exStyle)
                _ = SetWindowLong(hwnd, _gwlExstyle, nextStyle);
        }

        [DllImport("user32.dll", EntryPoint = "GetWindowLong", SetLastError = false)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = false)]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        #endregion Property Resolution & Helpers
    }

    /// <summary>
    /// Разрешает прикреплённое значение (Header, Shortcut, Icon) с самого ToolTip либо с его PlacementTarget.
    /// Пустые и пробельные строки нормализуются в null для корректного скрытия секций в шаблоне.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class ToolTipObjectResolverConverter : IMultiValueConverter
    {
        public static ToolTipObjectResolverConverter Instance { get; } = new();

        private ToolTipObjectResolverConverter()
        { }

        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            for (var i = 0; i < values.Length; i++)
            {
                var candidate = Normalize(values[i]);
                if (candidate is not null)
                    return candidate;
            }

            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();

        private static object? Normalize(object? value)
        {
            if (value is null || ReferenceEquals(value, DependencyProperty.UnsetValue))
                return null;

            if (value is string text)
                return string.IsNullOrWhiteSpace(text) ? null : text;

            return value;
        }
    }

    /// <summary>
    /// Вычисляет эффективный MaxWidth с приоритетом: ToolTipAssist.MaxWidth (на ToolTip) ->
    /// ToolTipAssist.MaxWidth (на PlacementTarget) -> ToolTip.MaxWidth.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class ToolTipMaxWidthResolverConverter : IMultiValueConverter
    {
        public static ToolTipMaxWidthResolverConverter Instance { get; } = new();

        private ToolTipMaxWidthResolverConverter()
        { }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            for (var i = 0; i < values.Length; i++)
            {
                if (values[i] is double width && !double.IsNaN(width) && width > 0.0)
                    return width;
            }

            return double.PositiveInfinity;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}