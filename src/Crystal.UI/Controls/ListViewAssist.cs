using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class ListViewAssist
    {
        private static readonly object _trueBox = true;
        private static readonly object _falseBox = false;

        #region CornerRadius & UniformCornerRadius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(
                    default(CornerRadius),
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnCornerRadiusChanged));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Числовой радиус скругления контейнера ListView (синхронизирует CornerRadius).
        /// </summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "UniformCornerRadius",
                typeof(double),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(
                    0.0,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnUniformCornerRadiusChanged),
                IsValidNonNegativeDouble);

        public static double GetUniformCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(UniformCornerRadiusProperty);
        }

        public static void SetUniformCornerRadius(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(UniformCornerRadiusProperty, value);
        }

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(CornerRadiusProperty, new CornerRadius((double)e.NewValue));

        private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ListView lv)
                return;

            var cr = (CornerRadius)e.NewValue;
            var hasRadius = cr.TopLeft > 0.0 || cr.TopRight > 0.0 || cr.BottomRight > 0.0 || cr.BottomLeft > 0.0;

            lv.Loaded -= OnListViewLoaded;
            lv.SizeChanged -= OnListViewSizeChanged;

            if (!hasRadius)
            {
                if (lv.Template?.FindName("PART_ClipBorder", lv) is Border existingBorder)
                {
                    existingBorder.SizeChanged -= OnClipBorderSizeChanged;
                    existingBorder.Clip = null;
                }
                return;
            }

            lv.Loaded += OnListViewLoaded;

            if (!TryAttachClipBorder(lv))
            {
                lv.SizeChanged += OnListViewSizeChanged;
            }
        }

        private static void OnListViewLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is ListView lv && TryAttachClipBorder(lv))
            {
                lv.SizeChanged -= OnListViewSizeChanged;
            }
        }

        private static void OnListViewSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is ListView lv && TryAttachClipBorder(lv))
            {
                lv.SizeChanged -= OnListViewSizeChanged;
            }
        }

        private static bool TryAttachClipBorder(ListView lv)
        {
            if (lv.Template?.FindName("PART_ClipBorder", lv) is not Border clipBorder)
                return false;

            clipBorder.SizeChanged -= OnClipBorderSizeChanged;
            clipBorder.SizeChanged += OnClipBorderSizeChanged;
            UpdateContentClip(lv, clipBorder);
            return true;
        }

        private static void OnClipBorderSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is Border clipBorder && clipBorder.TemplatedParent is ListView lv)
            {
                UpdateContentClip(lv, clipBorder);
            }
        }

        private static void UpdateContentClip(ListView lv, Border clipBorder)
        {
            var cr = GetCornerRadius(lv);
            var radius = Math.Max(
                Math.Max(cr.TopLeft, cr.TopRight),
                Math.Max(cr.BottomRight, cr.BottomLeft));

            if (radius <= 0.0)
            {
                clipBorder.Clip = null;
                return;
            }

            var width = Math.Max(0.0, clipBorder.ActualWidth);
            var height = Math.Max(0.0, clipBorder.ActualHeight);

            if (width <= 0.0 || height <= 0.0)
            {
                clipBorder.Clip = Geometry.Empty;
                return;
            }

            var border = lv.BorderThickness;
            var horizontalInset = Math.Max(0.0, (border.Left + border.Right) * 0.25);
            var verticalInset = Math.Max(0.0, (border.Top + border.Bottom) * 0.25);

            var radiusX = Math.Max(0.0, radius - horizontalInset);
            var radiusY = Math.Max(0.0, radius - verticalInset);

            var clip = new RectangleGeometry(new Rect(0.0, 0.0, width, height), radiusX, radiusY);
            clip.Freeze();

            clipBorder.Clip = clip;
        }

        #endregion CornerRadius & UniformCornerRadius

        #region ListViewItemPadding & ListViewItemMargin

        public static readonly DependencyProperty ListViewItemPaddingProperty =
            DependencyProperty.RegisterAttached(
                "ListViewItemPadding",
                typeof(Thickness),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(
                    new Thickness(12, 6, 12, 6),
                    FrameworkPropertyMetadataOptions.Inherits));

        public static Thickness GetListViewItemPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(ListViewItemPaddingProperty);
        }

        public static void SetListViewItemPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ListViewItemPaddingProperty, value);
        }

        public static readonly DependencyProperty ListViewItemMarginProperty =
            DependencyProperty.RegisterAttached(
                "ListViewItemMargin",
                typeof(Thickness),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(
                    new Thickness(0, 1, 0, 1),
                    FrameworkPropertyMetadataOptions.Inherits));

        public static Thickness GetListViewItemMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(ListViewItemMarginProperty);
        }

        public static void SetListViewItemMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ListViewItemMarginProperty, value);
        }

        #endregion ListViewItemPadding & ListViewItemMargin

        #region HeaderRowBackground

        public static readonly DependencyProperty HeaderRowBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderRowBackground",
                typeof(Brush),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetHeaderRowBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderRowBackgroundProperty);
        }

        public static void SetHeaderRowBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderRowBackgroundProperty, value);
        }

        #endregion HeaderRowBackground

        #region ShowHover & ShowSelected

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(_trueBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, value ? _trueBox : _falseBox);
        }

        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(_trueBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, value ? _trueBox : _falseBox);
        }

        #endregion ShowHover & ShowSelected

        #region Selection Indicator (List-level)

        /// <summary>
        /// Включает отображение бокового индикатора у выбранного элемента и резервирует выравнивающий отступ.
        /// </summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(_falseBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Кисть индикатора выбора по умолчанию для всего списка (может быть переопределена на уровне отдельного ListViewItem через ListViewItemAssist.SelectionIndicatorBrush).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(ListViewAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        #endregion Selection Indicator (List-level)

        #region SyncHeaderScroll (GridView Horizontal Scroll Synchronization)

        public static readonly DependencyProperty SyncHeaderScrollProperty =
            DependencyProperty.RegisterAttached(
                "SyncHeaderScroll",
                typeof(bool),
                typeof(ListViewAssist),
                new PropertyMetadata(_falseBox, OnSyncHeaderScrollChanged));

        public static bool GetSyncHeaderScroll(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(SyncHeaderScrollProperty);
        }

        public static void SetSyncHeaderScroll(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SyncHeaderScrollProperty, value ? _trueBox : _falseBox);
        }

        private static void OnSyncHeaderScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ScrollViewer scrollViewer)
                return;

            if ((bool)e.NewValue)
                scrollViewer.ScrollChanged += OnListViewScrollChanged;
            else
                scrollViewer.ScrollChanged -= OnListViewScrollChanged;
        }

        private static void OnListViewScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (e.HorizontalChange == 0.0 && e.ViewportWidthChange == 0.0)
                return;

            if (sender is ScrollViewer sv &&
                sv.TemplatedParent is ListView lv &&
                lv.View is not null &&
                lv.Template?.FindName("PART_HeaderTranslate", lv) is TranslateTransform transform)
            {
                transform.X = -sv.HorizontalOffset;
            }
        }

        #endregion SyncHeaderScroll (GridView Horizontal Scroll Synchronization)

        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }
    }
}