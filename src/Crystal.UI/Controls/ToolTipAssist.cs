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
    /// Visual variant of the tooltip.
    /// </summary>
    public enum ToolTipVariant
    {
        /// <summary>
        /// Determined automatically (inherited from PlacementTarget, otherwise Compact).
        /// </summary>
        Auto = 0,

        /// <summary>
        /// Compact contrasting (inverted) plate.
        /// </summary>
        Compact = 1,

        /// <summary>
        /// Extended card on Popover tokens for headers and long descriptions.
        /// </summary>
        Rich = 2
    }

    /// <summary>
    /// Preferred side of the tooltip relative to the target control.
    /// </summary>
    public enum ToolTipPlacement
    {
        /// <summary>Chosen automatically: the placement of the target of the tooltip, otherwise <c>Top</c>.</summary>
        Auto = 0,
        /// <summary>Above the target control.</summary>
        Top = 1,
        /// <summary>Below the target control.</summary>
        Bottom = 2,
        /// <summary>To the left of the target control.</summary>
        Left = 3,
        /// <summary>To the right of the target control.</summary>
        Right = 4
    }

    /// <summary>
    /// Alignment of the hint along the edge of the target control.
    /// </summary>
    public enum ToolTipAlignment
    {
        /// <summary>Chosen automatically: the alignment of the target of the tooltip, otherwise <c>Center</c>.</summary>
        Auto = 0,
        /// <summary>Centered along the edge of the target control.</summary>
        Center = 1,
        /// <summary>Aligned to the leading edge of the target control.</summary>
        Start = 2,
        /// <summary>Aligned to the trailing edge of the target control.</summary>
        End = 3
    }

    /// <summary>Attached properties and lifecycle of the library tooltip: placement, alignment, variant, side offset and the open and close animation.</summary>
    public static partial class ToolTipAssist
    {
        /// <summary>Gap between the tooltip and its target, in device-independent pixels, used when no side offset is set.</summary>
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

        /// <summary>Margin that reserves room for the blur of the tooltip shadow around the popup.</summary>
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
    /// Resolves the attached value (Header, Shortcut, Icon) from the ToolTip itself or from its PlacementTarget.
    /// Empty and whitespace-only strings are normalized to null so sections hide correctly in the template.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class ToolTipObjectResolverConverter : IMultiValueConverter
    {
        /// <summary>Shared instance of the converter for use from XAML.</summary>
        public static ToolTipObjectResolverConverter Instance { get; } = new();

        private ToolTipObjectResolverConverter()
        { }

        /// <summary>Returns the first bound value that is not empty, turning blank strings into <c>null</c>.</summary>
        /// <param name="values">The values produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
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

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetTypes">The types to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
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
    /// Computes the effective MaxWidth with this priority: ToolTipAssist.MaxWidth (on ToolTip) ->
    /// ToolTipAssist.MaxWidth (on PlacementTarget) -> ToolTip.MaxWidth.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class ToolTipMaxWidthResolverConverter : IMultiValueConverter
    {
        /// <summary>Shared instance of the converter for use from XAML.</summary>
        public static ToolTipMaxWidthResolverConverter Instance { get; } = new();

        private ToolTipMaxWidthResolverConverter()
        { }

        /// <summary>Returns the first positive bound width, or positive infinity when no width is set.</summary>
        /// <param name="values">The values produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            for (var i = 0; i < values.Length; i++)
            {
                if (values[i] is double width && !double.IsNaN(width) && width > 0.0)
                    return width;
            }

            return double.PositiveInfinity;
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetTypes">The types to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
