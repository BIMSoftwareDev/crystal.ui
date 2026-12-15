using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Позиция заголовка относительно линии <see cref="Divider"/>.
    /// </summary>
    public enum DividerHeaderPlacement
    {
        /// <summary>По центру в разрыве линии.</summary>
        Center,

        /// <summary>Слева в разрыве линии (для Vertical — сверху).</summary>
        Left,

        /// <summary>Справа в разрыве линии (для Vertical — снизу).</summary>
        Right,

        /// <summary>Слева под линией (по умолчанию).</summary>
        LeftBottom,

        /// <summary>По центру под линией.</summary>
        CenterBottom,

        /// <summary>Справа под линией.</summary>
        RightBottom,

        /// <summary>Слева над линией (заголовок секции).</summary>
        LeftTop,

        /// <summary>По центру над линией.</summary>
        CenterTop,

        /// <summary>Справа над линией.</summary>
        RightTop
    }

    /// <summary>
    /// Стиль начертания линии <see cref="Divider"/>.
    /// </summary>
    public enum DividerLineStyle
    {
        Solid,
        Dashed,
        Dotted
    }

    /// <summary>
    /// Универсальный горизонтальный или вертикальный разделитель с поддержкой заголовка, иконки и вариантов начертания.
    /// </summary>
    [ContentProperty(nameof(Header))]
    [TemplatePart(Name = PrimaryLinePartName, Type = typeof(DividerLine))]
    [TemplatePart(Name = SecondaryLinePartName, Type = typeof(DividerLine))]
    public class Divider : Control
    {
        public const string PrimaryLinePartName = "PART_PrimaryLine";
        public const string SecondaryLinePartName = "PART_SecondaryLine";

        static Divider()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Divider),
                new FrameworkPropertyMetadata(typeof(Divider)));
        }

        #region Header & Templates

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(object),
                typeof(Divider),
                new FrameworkPropertyMetadata(null, OnHeaderChanged));

        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplate),
                typeof(DataTemplate),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public DataTemplate? HeaderTemplate
        {
            get => (DataTemplate?)GetValue(HeaderTemplateProperty);
            set => SetValue(HeaderTemplateProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public DataTemplateSelector? HeaderTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(HeaderTemplateSelectorProperty);
            set => SetValue(HeaderTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty HeaderStringFormatProperty =
            DependencyProperty.Register(
                nameof(HeaderStringFormat),
                typeof(string),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public string? HeaderStringFormat
        {
            get => (string?)GetValue(HeaderStringFormatProperty);
            set => SetValue(HeaderStringFormatProperty, value);
        }

        public static readonly DependencyProperty HeaderPlacementProperty =
            DependencyProperty.Register(
                nameof(HeaderPlacement),
                typeof(DividerHeaderPlacement),
                typeof(Divider),
                new FrameworkPropertyMetadata(DividerHeaderPlacement.LeftBottom));

        public DividerHeaderPlacement HeaderPlacement
        {
            get => (DividerHeaderPlacement)GetValue(HeaderPlacementProperty);
            set => SetValue(HeaderPlacementProperty, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderContentPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeaderContent),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderContentProperty =
            _hasHeaderContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasHeaderContent => (bool)GetValue(HasHeaderContentProperty);

        private static readonly DependencyPropertyKey _hasHeaderPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeader),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderProperty =
            _hasHeaderPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasHeader => (bool)GetValue(HasHeaderProperty);

        private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Divider divider)
                divider.UpdateHeaderStates();
        }

        private void UpdateHeaderStates()
        {
            var header = Header;
            var hasContent = header is not null && (header is not string text || text.Length > 0);
            SetValue(_hasHeaderContentPropertyKey, BooleanBoxes.Box(hasContent));
            SetValue(_hasHeaderPropertyKey, BooleanBoxes.Box(hasContent || HasIcon));
        }

        #endregion Header & Templates

        #region Orientation & Line Geometry

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(Divider),
                new FrameworkPropertyMetadata(Orientation.Horizontal));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty LineStyleProperty =
            DependencyProperty.Register(
                nameof(LineStyle),
                typeof(DividerLineStyle),
                typeof(Divider),
                new FrameworkPropertyMetadata(DividerLineStyle.Solid));

        public DividerLineStyle LineStyle
        {
            get => (DividerLineStyle)GetValue(LineStyleProperty);
            set => SetValue(LineStyleProperty, value);
        }

        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(
                nameof(LineThickness),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(1.0),
                IsValidNonNegativeDouble);

        public double LineThickness
        {
            get => (double)GetValue(LineThicknessProperty);
            set => SetValue(LineThicknessProperty, value);
        }

        /// <summary>
        /// Внутренний отступ самой линии разделителя (например, <c>48,0,0,0</c> для списков с иконками/аватарами).
        /// </summary>
        public static readonly DependencyProperty InsetProperty =
            DependencyProperty.Register(
                nameof(Inset),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        public Thickness Inset
        {
            get => (Thickness)GetValue(InsetProperty);
            set => SetValue(InsetProperty, value);
        }

        /// <summary>
        /// Зазор между линией и блоком заголовка.
        /// </summary>
        public static readonly DependencyProperty HeaderGapProperty =
            DependencyProperty.Register(
                nameof(HeaderGap),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(8.0),
                IsValidNonNegativeDouble);

        public double HeaderGap
        {
            get => (double)GetValue(HeaderGapProperty);
            set => SetValue(HeaderGapProperty, value);
        }

        /// <summary>
        /// Длина короткого бокового сегмента линии со стороны прижатия заголовка для режимов <see cref="DividerHeaderPlacement.Left"/> и <see cref="DividerHeaderPlacement.Right"/>.
        /// Значение <c>0</c> скрывает боковой сегмент.
        /// </summary>
        public static readonly DependencyProperty EdgeLineLengthProperty =
            DependencyProperty.Register(
                nameof(EdgeLineLength),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(0.0),
                IsValidNonNegativeDouble);

        public double EdgeLineLength
        {
            get => (double)GetValue(EdgeLineLengthProperty);
            set => SetValue(EdgeLineLengthProperty, value);
        }

        #endregion Orientation & Line Geometry

        #region Icon & Header Container Chrome

        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.Register(
                nameof(HasIcon),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnHasIconChanged));

        public bool HasIcon
        {
            get => (bool)GetValue(HasIconProperty);
            set => SetValue(HasIconProperty, BooleanBoxes.Box(value));
        }

        private static void OnHasIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Divider divider)
                divider.UpdateHeaderStates();
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(
                nameof(Icon),
                typeof(PackIconKind),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(PackIconKind), OnIconChanged));

        public PackIconKind Icon
        {
            get => (PackIconKind)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasIconProperty, BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(
                nameof(IconSize),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(14.0),
                IsValidNonNegativeDouble);

        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.Register(
                nameof(HeaderBackground),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(Brushes.Transparent));

        public Brush? HeaderBackground
        {
            get => (Brush?)GetValue(HeaderBackgroundProperty);
            set => SetValue(HeaderBackgroundProperty, value);
        }

        public static readonly DependencyProperty HeaderBorderBrushProperty =
            DependencyProperty.Register(
                nameof(HeaderBorderBrush),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(Brushes.Transparent));

        public Brush? HeaderBorderBrush
        {
            get => (Brush?)GetValue(HeaderBorderBrushProperty);
            set => SetValue(HeaderBorderBrushProperty, value);
        }

        public static readonly DependencyProperty HeaderBorderThicknessProperty =
            DependencyProperty.Register(
                nameof(HeaderBorderThickness),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        public Thickness HeaderBorderThickness
        {
            get => (Thickness)GetValue(HeaderBorderThicknessProperty);
            set => SetValue(HeaderBorderThicknessProperty, value);
        }

        public static readonly DependencyProperty HeaderCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(HeaderCornerRadius),
                typeof(CornerRadius),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(CornerRadius)));

        public CornerRadius HeaderCornerRadius
        {
            get => (CornerRadius)GetValue(HeaderCornerRadiusProperty);
            set => SetValue(HeaderCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.Register(
                nameof(HeaderPadding),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        public Thickness HeaderPadding
        {
            get => (Thickness)GetValue(HeaderPaddingProperty);
            set => SetValue(HeaderPaddingProperty, value);
        }

        #endregion Icon & Header Container Chrome

        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        protected override AutomationPeer OnCreateAutomationPeer()
            => new DividerAutomationPeer(this);
    }

    /// <summary>
    /// UI Automation Peer для <see cref="Divider"/> (роль <see cref="AutomationControlType.Separator"/>).
    /// </summary>
    public sealed class DividerAutomationPeer : FrameworkElementAutomationPeer
    {
        public DividerAutomationPeer(Divider owner) : base(owner)
        {
        }

        private Divider DividerOwner => (Divider)Owner;

        protected override string GetClassNameCore() => nameof(Divider);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Separator;

        protected override bool IsContentElementCore() => DividerOwner.HasHeader;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return DividerOwner.Header?.ToString() ?? string.Empty;
        }
    }

    /// <summary>
    /// Легковесный примитив отрисовки линии разделителя с выравниванием по физическим пикселям монитора.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DividerLine : FrameworkElement
    {
        private static readonly DashStyle _dashedStyle = CreateFrozenDashStyle([4.0, 3.0]);
        private static readonly DashStyle _dottedStyle = CreateFrozenDashStyle([0.0, 2.5]);

        private Pen? _cachedPen;
        private Brush? _cachedBrush;
        private double _cachedThickness;
        private DividerLineStyle _cachedStyle;

        public DividerLine()
        {
            IsHitTestVisible = false;
            Focusable = false;
        }

        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(
                nameof(Stroke),
                typeof(Brush),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush? Stroke
        {
            get => (Brush?)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(
                nameof(LineThickness),
                typeof(double),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(
                    1.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double LineThickness
        {
            get => (double)GetValue(LineThicknessProperty);
            set => SetValue(LineThicknessProperty, value);
        }

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(
                    Orientation.Horizontal,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty LineStyleProperty =
            DependencyProperty.Register(
                nameof(LineStyle),
                typeof(DividerLineStyle),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(
                    DividerLineStyle.Solid,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public DividerLineStyle LineStyle
        {
            get => (DividerLineStyle)GetValue(LineStyleProperty);
            set => SetValue(LineStyleProperty, value);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            var t = LineThickness;
            if (double.IsNaN(t) || double.IsInfinity(t) || t < 0.0)
                t = 0.0;

            return Orientation == Orientation.Horizontal
                ? new Size(0.0, t)
                : new Size(t, 0.0);
        }

        protected override void OnRender(DrawingContext dc)
        {
            if (RenderSize.Width <= 0.0 || RenderSize.Height <= 0.0)
                return;

            var brush = Stroke;
            var thickness = LineThickness;
            if (brush is null || thickness <= 0.0 || double.IsNaN(thickness) || double.IsInfinity(thickness))
                return;

            var dpi = VisualTreeHelper.GetDpi(this);
            var dpiX = dpi.DpiScaleX > 0.0 ? dpi.DpiScaleX : 1.0;
            var dpiY = dpi.DpiScaleY > 0.0 ? dpi.DpiScaleY : 1.0;
            var lineStyle = LineStyle;

            if (Orientation == Orientation.Horizontal)
            {
                var snappedHeight = Math.Max(1.0, Math.Round(thickness * dpiY)) / dpiY;
                var y0 = Math.Round(((RenderSize.Height - snappedHeight) * 0.5) * dpiY) / dpiY;
                var y1 = y0 + snappedHeight;
                var width = RenderSize.Width;

                var guidelines = new GuidelineSet();
                guidelines.GuidelinesY.Add(y0);
                guidelines.GuidelinesY.Add(y1);
                dc.PushGuidelineSet(guidelines);

                if (lineStyle == DividerLineStyle.Solid)
                {
                    dc.DrawRectangle(brush, null, new Rect(0.0, y0, width, snappedHeight));
                }
                else
                {
                    var pen = GetOrCreateDashedPen(brush, snappedHeight, lineStyle);
                    var yCenter = y0 + (snappedHeight * 0.5);
                    var capInset = lineStyle == DividerLineStyle.Dotted ? snappedHeight * 0.5 : 0.0;
                    if (width - capInset > capInset)
                        dc.DrawLine(pen, new Point(capInset, yCenter), new Point(width - capInset, yCenter));
                }

                dc.Pop();
            }
            else
            {
                var snappedWidth = Math.Max(1.0, Math.Round(thickness * dpiX)) / dpiX;
                var x0 = Math.Round(((RenderSize.Width - snappedWidth) * 0.5) * dpiX) / dpiX;
                var x1 = x0 + snappedWidth;
                var height = RenderSize.Height;

                var guidelines = new GuidelineSet();
                guidelines.GuidelinesX.Add(x0);
                guidelines.GuidelinesX.Add(x1);
                dc.PushGuidelineSet(guidelines);

                if (lineStyle == DividerLineStyle.Solid)
                {
                    dc.DrawRectangle(brush, null, new Rect(x0, 0.0, snappedWidth, height));
                }
                else
                {
                    var pen = GetOrCreateDashedPen(brush, snappedWidth, lineStyle);
                    var xCenter = x0 + (snappedWidth * 0.5);
                    var capInset = lineStyle == DividerLineStyle.Dotted ? snappedWidth * 0.5 : 0.0;
                    if (height - capInset > capInset)
                        dc.DrawLine(pen, new Point(xCenter, capInset), new Point(xCenter, height - capInset));
                }

                dc.Pop();
            }
        }

        private Pen GetOrCreateDashedPen(Brush brush, double thickness, DividerLineStyle style)
        {
            if (_cachedPen is not null &&
                ReferenceEquals(_cachedBrush, brush) &&
                _cachedStyle == style &&
                Math.Abs(_cachedThickness - thickness) < 0.0005)
            {
                return _cachedPen;
            }

            var isDotted = style == DividerLineStyle.Dotted;
            var pen = new Pen(brush, thickness)
            {
                DashStyle = isDotted ? _dottedStyle : _dashedStyle,
                DashCap = isDotted ? PenLineCap.Round : PenLineCap.Flat,
                StartLineCap = isDotted ? PenLineCap.Round : PenLineCap.Flat,
                EndLineCap = isDotted ? PenLineCap.Round : PenLineCap.Flat
            };

            if (brush.IsFrozen && pen.CanFreeze)
                pen.Freeze();

            _cachedBrush = brush;
            _cachedThickness = thickness;
            _cachedStyle = style;
            _cachedPen = pen;
            return pen;
        }

        private static DashStyle CreateFrozenDashStyle(double[] dashes)
        {
            var dashStyle = new DashStyle(dashes, 0.0);
            dashStyle.Freeze();
            return dashStyle;
        }
    }

    /// <summary>
    /// Специализированная однопроходная панель компоновки <see cref="Divider"/> без накладных расходов вложенных Grid.
    /// Ожидает 3 дочерних элемента: [0] PrimaryLine, [1] SecondaryLine, [2] HeaderHost.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DividerPanel : Panel
    {
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    Orientation.Horizontal,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty HeaderPlacementProperty =
            DependencyProperty.Register(
                nameof(HeaderPlacement),
                typeof(DividerHeaderPlacement),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    DividerHeaderPlacement.LeftBottom,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public DividerHeaderPlacement HeaderPlacement
        {
            get => (DividerHeaderPlacement)GetValue(HeaderPlacementProperty);
            set => SetValue(HeaderPlacementProperty, value);
        }

        public static readonly DependencyProperty HeaderGapProperty =
            DependencyProperty.Register(
                nameof(HeaderGap),
                typeof(double),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    8.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public double HeaderGap
        {
            get => (double)GetValue(HeaderGapProperty);
            set => SetValue(HeaderGapProperty, value);
        }

        public static readonly DependencyProperty EdgeLineLengthProperty =
            DependencyProperty.Register(
                nameof(EdgeLineLength),
                typeof(double),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    0.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public double EdgeLineLength
        {
            get => (double)GetValue(EdgeLineLengthProperty);
            set => SetValue(EdgeLineLengthProperty, value);
        }

        public static readonly DependencyProperty InsetProperty =
            DependencyProperty.Register(
                nameof(Inset),
                typeof(Thickness),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    default(Thickness),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public Thickness Inset
        {
            get => (Thickness)GetValue(InsetProperty);
            set => SetValue(InsetProperty, value);
        }

        public static readonly DependencyProperty HasHeaderProperty =
            DependencyProperty.Register(
                nameof(HasHeader),
                typeof(bool),
                typeof(DividerPanel),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public bool HasHeader
        {
            get => (bool)GetValue(HasHeaderProperty);
            set => SetValue(HasHeaderProperty, BooleanBoxes.Box(value));
        }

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

            // Быстрый путь: чистая одиночная линия без заголовка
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

            // Одиночная линия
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
                    // Режимы над линией (*Top) и под линией (*Bottom)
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
                // Вертикальный режим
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