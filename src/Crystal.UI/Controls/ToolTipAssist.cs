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

    public static partial class ToolTipAssist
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
