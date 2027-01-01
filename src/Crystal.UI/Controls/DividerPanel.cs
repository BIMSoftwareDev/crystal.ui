using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Specialized single-pass layout panel for <see cref="Divider"/> with no nested Grid overhead.
    /// Expects 3 child elements: [0] PrimaryLine, [1] SecondaryLine, [2] HeaderHost.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DividerPanel : Panel
    {
        /// <summary>Identifies the <c>Orientation</c> dependency property.</summary>
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    Orientation.Horizontal,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>Gets or sets the direction of the divider: <c>Horizontal</c> draws a rule across, <c>Vertical</c> a rule down.</summary>
        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        /// <summary>Identifies the <c>HeaderPlacement</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderPlacementProperty =
            DependencyProperty.Register(
                nameof(HeaderPlacement),
                typeof(DividerHeaderPlacement),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    DividerHeaderPlacement.LeftBottom,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>Gets or sets where the header sits on the line; <c>LeftBottom</c> by default.</summary>
        public DividerHeaderPlacement HeaderPlacement
        {
            get => (DividerHeaderPlacement)GetValue(HeaderPlacementProperty);
            set => SetValue(HeaderPlacementProperty, value);
        }

        // Round-25 F25-CMP-01: the presenter geometry feeds measure/render paths that
        // only clamp with Math.Max (which propagates NaN); non-finite or negative
        // sizes reject at set time instead of reaching layout.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        // Round-26 F26-CMP-03: Inset components feed measure/arrange through
        // Math.Max(0, ...) clamps that propagate NaN; non-finite components reject
        // at set time. Negatives stay allowed - consumers already clamp them.
        private static bool IsValidThickness(object value)
        {
            var t = (Thickness)value;
            return double.IsFinite(t.Left) && double.IsFinite(t.Top)
                   && double.IsFinite(t.Right) && double.IsFinite(t.Bottom);
        }
        /// <summary>Identifies the <c>HeaderGap</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderGapProperty =
            DependencyProperty.Register(
                nameof(HeaderGap),
                typeof(double),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    8.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the free space, in device-independent pixels, between the header and the line; 8 by default.</summary>
        public double HeaderGap
        {
            get => (double)GetValue(HeaderGapProperty);
            set => SetValue(HeaderGapProperty, value);
        }

        /// <summary>Identifies the <c>EdgeLineLength</c> dependency property.</summary>
        public static readonly DependencyProperty EdgeLineLengthProperty =
            DependencyProperty.Register(
                nameof(EdgeLineLength),
                typeof(double),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    0.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the length of the line segment kept between the header and the edge of the divider; 0 by default.</summary>
        public double EdgeLineLength
        {
            get => (double)GetValue(EdgeLineLengthProperty);
            set => SetValue(EdgeLineLengthProperty, value);
        }

        /// <summary>Identifies the <c>Inset</c> dependency property.</summary>
        public static readonly DependencyProperty InsetProperty =
            DependencyProperty.Register(
                nameof(Inset),
                typeof(Thickness),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    default(Thickness),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange),
                IsValidThickness);

        /// <summary>Gets or sets the margin kept free around the line inside the panel.</summary>
        public Thickness Inset
        {
            get => (Thickness)GetValue(InsetProperty);
            set => SetValue(InsetProperty, value);
        }

        /// <summary>Identifies the <c>HasHeader</c> dependency property.</summary>
        public static readonly DependencyProperty HasHeaderProperty =
            DependencyProperty.Register(
                nameof(HasHeader),
                typeof(bool),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>Gets or sets a value indicating whether the panel lays out a header alongside the line; <c>false</c> by default.</summary>
        public bool HasHeader
        {
            get => (bool)GetValue(HasHeaderProperty);
            set => SetValue(HasHeaderProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Measures the primary line, the secondary line and the header host and returns the size the divider asks for
        /// with the current orientation and header placement.
        /// </summary>
        /// <param name="availableSize">The available size that the parent can give to this element.</param>
        protected override Size MeasureOverride(Size availableSize)
        {
            var children = InternalChildren;
            var primaryLine = children.Count > 0 ? children[0] : null;
            var secondaryLine = children.Count > 1 ? children[1] : null;
            var headerHost = children.Count > 2 ? children[2] : null;

            var inset = Inset;
            var insetLr = Math.Max(0.0, inset.Left) + Math.Max(0.0, inset.Right);
            var insetTb = Math.Max(0.0, inset.Top) + Math.Max(0.0, inset.Bottom);
            var availTrackW = SubtractConstraint(availableSize.Width, insetLr);
            var availTrackH = SubtractConstraint(availableSize.Height, insetTb);

            // Fast path: a plain single line without a header
            if (!HasHeader || headerHost is null)
            {
                primaryLine?.Measure(new Size(availTrackW, availTrackH));
                secondaryLine?.Measure(default);
                headerHost?.Measure(default);

                var lineDesired = primaryLine?.DesiredSize ?? default;
                return new Size(lineDesired.Width + insetLr, lineDesired.Height + insetTb);
            }

            var gap = Math.Max(0.0, HeaderGap);
            var stub = Math.Max(0.0, EdgeLineLength);
            var placement = HeaderPlacement;

            if (Orientation == Orientation.Horizontal)
            {
                if (IsHorizontalInline(placement))
                {
                    headerHost.Measure(new Size(availTrackW, availableSize.Height));
                    var headerSize = headerHost.DesiredSize;

                    primaryLine?.Measure(new Size(availTrackW, availableSize.Height));
                    secondaryLine?.Measure(new Size(availTrackW, availableSize.Height));

                    var lineH = (primaryLine?.DesiredSize.Height ?? 0.0) + insetTb;
                    var desiredH = Math.Max(headerSize.Height, lineH);

                    var desiredW = placement == DividerHeaderPlacement.Center
                        ? headerSize.Width + (2.0 * gap) + insetLr
                        : headerSize.Width + gap + (stub > 0.0 ? stub + gap : 0.0) + insetLr;

                    return new Size(desiredW, desiredH);
                }
                else
                {
                    headerHost.Measure(availableSize);
                    var headerSize = headerHost.DesiredSize;

                    primaryLine?.Measure(new Size(availTrackW, availableSize.Height));
                    secondaryLine?.Measure(default);

                    var lineW = (primaryLine?.DesiredSize.Width ?? 0.0) + insetLr;
                    var lineH = (primaryLine?.DesiredSize.Height ?? 0.0) + insetTb;

                    return new Size(
                        Math.Max(headerSize.Width, lineW),
                        lineH + gap + headerSize.Height);
                }
            }
            else
            {
                headerHost.Measure(new Size(availableSize.Width, availTrackH));
                var headerSize = headerHost.DesiredSize;

                primaryLine?.Measure(new Size(availableSize.Width, availTrackH));
                secondaryLine?.Measure(new Size(availableSize.Width, availTrackH));

                var lineW = (primaryLine?.DesiredSize.Width ?? 0.0) + insetLr;
                var desiredW = Math.Max(headerSize.Width, lineW);

                var useStub = (placement == DividerHeaderPlacement.Left || placement == DividerHeaderPlacement.Right) && stub > 0.0;
                var desiredH = placement == DividerHeaderPlacement.Center
                    ? headerSize.Height + (2.0 * gap) + insetTb
                    : headerSize.Height + gap + (useStub ? stub + gap : 0.0) + insetTb;

                return new Size(desiredW, desiredH);
            }
        }

        /// <summary>
        /// Arranges the primary and secondary line segments and the header host for the final size, according to the
        /// orientation and the header placement.
        /// </summary>
        /// <param name="finalSize">The final size the control has been given.</param>
        protected override Size ArrangeOverride(Size finalSize)
        {
            var children = InternalChildren;
            var primaryLine = children.Count > 0 ? children[0] : null;
            var secondaryLine = children.Count > 1 ? children[1] : null;
            var headerHost = children.Count > 2 ? children[2] : null;

            var inset = Inset;
            var insetLeft = Math.Max(0.0, inset.Left);
            var insetRight = Math.Max(0.0, inset.Right);
            var insetTop = Math.Max(0.0, inset.Top);
            var insetBottom = Math.Max(0.0, inset.Bottom);

            var trackW = Math.Max(0.0, finalSize.Width - insetLeft - insetRight);
            var trackH = Math.Max(0.0, finalSize.Height - insetTop - insetBottom);

            // Single line
            if (!HasHeader || headerHost is null)
            {
                primaryLine?.Arrange(new Rect(insetLeft, insetTop, trackW, trackH));
                secondaryLine?.Arrange(default);
                headerHost?.Arrange(default);
                return finalSize;
            }

            var gap = Math.Max(0.0, HeaderGap);
            var stub = Math.Max(0.0, EdgeLineLength);
            var placement = HeaderPlacement;

            if (Orientation == Orientation.Horizontal)
            {
                if (IsHorizontalInline(placement))
                {
                    var headerW = Math.Min(headerHost.DesiredSize.Width, trackW);
                    var headerH = Math.Min(headerHost.DesiredSize.Height, finalSize.Height);
                    var headerY = Math.Max(0.0, (finalSize.Height - headerH) * 0.5);

                    switch (placement)
                    {
                        case DividerHeaderPlacement.Center:
                            {
                                var sideW = Math.Max(0.0, (trackW - headerW - (2.0 * gap)) * 0.5);
                                var headerX = insetLeft + Math.Max(0.0, (trackW - headerW) * 0.5);

                                primaryLine?.Arrange(new Rect(insetLeft, insetTop, sideW, trackH));
                                headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                                secondaryLine?.Arrange(new Rect(insetLeft + trackW - sideW, insetTop, sideW, trackH));
                                break;
                            }

                        case DividerHeaderPlacement.Left:
                            {
                                if (stub > 0.0)
                                {
                                    var stubW = Math.Min(stub, Math.Max(0.0, trackW - headerW - gap));
                                    var headerX = insetLeft + (stubW > 0.0 ? stubW + gap : 0.0);
                                    var rightX = headerX + headerW + gap;
                                    var rightW = Math.Max(0.0, (insetLeft + trackW) - rightX);

                                    primaryLine?.Arrange(new Rect(insetLeft, insetTop, stubW, trackH));
                                    headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                                    secondaryLine?.Arrange(new Rect(rightX, insetTop, rightW, trackH));
                                }
                                else
                                {
                                    var headerX = insetLeft;
                                    var rightX = headerX + headerW + gap;
                                    var rightW = Math.Max(0.0, (insetLeft + trackW) - rightX);

                                    headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                                    primaryLine?.Arrange(new Rect(rightX, insetTop, rightW, trackH));
                                    secondaryLine?.Arrange(default);
                                }
                                break;
                            }

                        default: // DividerHeaderPlacement.Right
                            {
                                if (stub > 0.0)
                                {
                                    var stubW = Math.Min(stub, Math.Max(0.0, trackW - headerW - gap));
                                    var stubX = insetLeft + trackW - stubW;
                                    var headerX = Math.Max(insetLeft, stubX - (stubW > 0.0 ? gap : 0.0) - headerW);
                                    var leftW = Math.Max(0.0, headerX - gap - insetLeft);

                                    primaryLine?.Arrange(new Rect(insetLeft, insetTop, leftW, trackH));
                                    headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                                    secondaryLine?.Arrange(new Rect(stubX, insetTop, stubW, trackH));
                                }
                                else
                                {
                                    var headerX = Math.Max(insetLeft, insetLeft + trackW - headerW);
                                    var leftW = Math.Max(0.0, headerX - gap - insetLeft);

                                    primaryLine?.Arrange(new Rect(insetLeft, insetTop, leftW, trackH));
                                    headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                                    secondaryLine?.Arrange(default);
                                }
                                break;
                            }
                    }
                }
                else
                {
                    // Modes above the line (*Top) and below the line (*Bottom)
                    secondaryLine?.Arrange(default);

                    var rawLineH = primaryLine?.DesiredSize.Height ?? 1.0;
                    var headerW = Math.Min(headerHost.DesiredSize.Width, finalSize.Width);
                    var headerH = headerHost.DesiredSize.Height;
                    var headerX = GetHorizontalHeaderX(placement, finalSize.Width, headerW);

                    if (IsTopPlacement(placement))
                    {
                        var clampedHeaderH = Math.Min(headerH, finalSize.Height);
                        headerHost.Arrange(new Rect(headerX, 0.0, headerW, clampedHeaderH));

                        var lineY = clampedHeaderH + gap + insetTop;
                        primaryLine?.Arrange(new Rect(insetLeft, lineY, trackW, rawLineH));
                    }
                    else
                    {
                        primaryLine?.Arrange(new Rect(insetLeft, insetTop, trackW, rawLineH));

                        var headerY = insetTop + rawLineH + insetBottom + gap;
                        var remainingH = Math.Max(0.0, finalSize.Height - headerY);
                        headerHost.Arrange(new Rect(headerX, headerY, headerW, Math.Min(headerH, remainingH)));
                    }
                }
            }
            else
            {
                // Vertical mode
                var headerW = Math.Min(headerHost.DesiredSize.Width, finalSize.Width);
                var headerH = Math.Min(headerHost.DesiredSize.Height, trackH);
                var headerX = Math.Max(0.0, (finalSize.Width - headerW) * 0.5);

                if (placement == DividerHeaderPlacement.Center)
                {
                    var sideH = Math.Max(0.0, (trackH - headerH - (2.0 * gap)) * 0.5);
                    var headerY = insetTop + Math.Max(0.0, (trackH - headerH) * 0.5);

                    primaryLine?.Arrange(new Rect(insetLeft, insetTop, trackW, sideH));
                    headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                    secondaryLine?.Arrange(new Rect(insetLeft, insetTop + trackH - sideH, trackW, sideH));
                }
                else if (placement == DividerHeaderPlacement.Left || IsTopPlacement(placement))
                {
                    if (placement == DividerHeaderPlacement.Left && stub > 0.0)
                    {
                        var stubH = Math.Min(stub, Math.Max(0.0, trackH - headerH - gap));
                        var headerY = insetTop + (stubH > 0.0 ? stubH + gap : 0.0);
                        var bottomY = headerY + headerH + gap;
                        var bottomH = Math.Max(0.0, (insetTop + trackH) - bottomY);

                        primaryLine?.Arrange(new Rect(insetLeft, insetTop, trackW, stubH));
                        headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                        secondaryLine?.Arrange(new Rect(insetLeft, bottomY, trackW, bottomH));
                    }
                    else
                    {
                        var headerY = insetTop;
                        var bottomY = headerY + headerH + gap;
                        var bottomH = Math.Max(0.0, (insetTop + trackH) - bottomY);

                        headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                        primaryLine?.Arrange(new Rect(insetLeft, bottomY, trackW, bottomH));
                        secondaryLine?.Arrange(default);
                    }
                }
                else
                {
                    if (placement == DividerHeaderPlacement.Right && stub > 0.0)
                    {
                        var stubH = Math.Min(stub, Math.Max(0.0, trackH - headerH - gap));
                        var stubY = insetTop + trackH - stubH;
                        var headerY = Math.Max(insetTop, stubY - (stubH > 0.0 ? gap : 0.0) - headerH);
                        var topH = Math.Max(0.0, headerY - gap - insetTop);

                        primaryLine?.Arrange(new Rect(insetLeft, insetTop, trackW, topH));
                        headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                        secondaryLine?.Arrange(new Rect(insetLeft, stubY, trackW, stubH));
                    }
                    else
                    {
                        var headerY = Math.Max(insetTop, insetTop + trackH - headerH);
                        var topH = Math.Max(0.0, headerY - gap - insetTop);

                        primaryLine?.Arrange(new Rect(insetLeft, insetTop, trackW, topH));
                        headerHost.Arrange(new Rect(headerX, headerY, headerW, headerH));
                        secondaryLine?.Arrange(default);
                    }
                }
            }

            return finalSize;
        }

        private static bool IsHorizontalInline(DividerHeaderPlacement placement)
            => placement is DividerHeaderPlacement.Center or DividerHeaderPlacement.Left or DividerHeaderPlacement.Right;

        private static bool IsTopPlacement(DividerHeaderPlacement placement)
            => placement is DividerHeaderPlacement.LeftTop or DividerHeaderPlacement.CenterTop or DividerHeaderPlacement.RightTop;

        private static double GetHorizontalHeaderX(DividerHeaderPlacement placement, double totalWidth, double headerWidth)
            => placement switch
            {
                DividerHeaderPlacement.CenterBottom or DividerHeaderPlacement.CenterTop
                    => Math.Max(0.0, (totalWidth - headerWidth) * 0.5),
                DividerHeaderPlacement.RightBottom or DividerHeaderPlacement.RightTop
                    => Math.Max(0.0, totalWidth - headerWidth),
                _ => 0.0
            };

        private static double SubtractConstraint(double available, double inset)
            => double.IsInfinity(available) ? double.PositiveInfinity : Math.Max(0.0, available - inset);
    }
}
