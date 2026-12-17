using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Декоратор дочернего поддерева <see cref="TreeViewItem"/>:
    /// обеспечивает плавное раскрытие/сворачивание сверху вниз и автоматически уходит в прямой транзит
    /// при включённой виртуализации (<see cref="VirtualizingPanel.IsVirtualizingProperty"/>).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class TreeItemsCollapseDecorator : Decorator
    {
        private static readonly CubicEase _easeOut = CreateFrozenEase();

        private bool _hasLoadedOnce;
        private bool _isAnimating;
        private int _animationVersion;
        private TreeViewItem? _hookedOwner;
        private bool _suppressNextAnimation;

        public TreeItemsCollapseDecorator()
        {
            Visibility = Visibility.Collapsed;
            Opacity = 0.0;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(
                nameof(IsExpanded),
                typeof(bool),
                typeof(TreeItemsCollapseDecorator),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox, OnIsExpandedChanged));

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(TreeItemsCollapseDecorator),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty _progressProperty =
            DependencyProperty.Register(
                "Progress",
                typeof(double),
                typeof(TreeItemsCollapseDecorator),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

        private double Progress
        {
            get => (double)GetValue(_progressProperty);
            set => SetValue(_progressProperty, value);
        }

        private static CubicEase CreateFrozenEase()
        {
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            ease.Freeze();
            return ease;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            AttachOwner();

            if (!_hasLoadedOnce)
            {
                _hasLoadedOnce = true;
                ApplyInstantState(IsExpanded);
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DetachOwner();
            if (_isAnimating)
                ApplyInstantState(IsExpanded);
        }

        private void AttachOwner()
        {
            var owner = TemplatedParent as TreeViewItem;
            if (ReferenceEquals(_hookedOwner, owner))
                return;

            DetachOwner();
            if (owner is not null)
            {
                _hookedOwner = owner;
                _hookedOwner.DataContextChanged += OnOwnerDataContextChanged;
            }
        }

        private void DetachOwner()
        {
            if (_hookedOwner is not null)
            {
                _hookedOwner.DataContextChanged -= OnOwnerDataContextChanged;
                _hookedOwner = null;
            }
        }

        private void OnOwnerDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // При переиспользовании контейнера не проигрываем анимацию смены состояния данных
            _suppressNextAnimation = true;
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Loaded,
                new Action(() => _suppressNextAnimation = false));
        }

        private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TreeItemsCollapseDecorator decorator)
                decorator.TransitionTo((bool)e.NewValue);
        }

        private void TransitionTo(bool expand)
        {
            var canAnimate = ShouldAnimate();
            _suppressNextAnimation = false;

            if (!canAnimate)
            {
                ApplyInstantState(expand);
                return;
            }

            var version = ++_animationVersion;
            _isAnimating = true;
            ClipToBounds = true;

            if (expand)
            {
                var start = Visibility == Visibility.Visible ? Progress : 0.0;
                Visibility = Visibility.Visible;

                var progressAnim = new DoubleAnimation(start, 1.0, TimeSpan.FromMilliseconds(160))
                {
                    EasingFunction = _easeOut
                };
                var opacityAnim = new DoubleAnimation(start, 1.0, TimeSpan.FromMilliseconds(140));

                progressAnim.Completed += (_, _) =>
                {
                    if (_animationVersion != version)
                        return;

                    ApplyInstantState(true);
                };

                BeginAnimation(_progressProperty, progressAnim);
                BeginAnimation(OpacityProperty, opacityAnim);
            }
            else
            {
                var start = Visibility == Visibility.Visible ? Progress : 1.0;

                var progressAnim = new DoubleAnimation(start, 0.0, TimeSpan.FromMilliseconds(140))
                {
                    EasingFunction = _easeOut
                };
                var opacityAnim = new DoubleAnimation(Opacity, 0.0, TimeSpan.FromMilliseconds(110));

                progressAnim.Completed += (_, _) =>
                {
                    if (_animationVersion != version)
                        return;

                    ApplyInstantState(false);
                };

                BeginAnimation(_progressProperty, progressAnim);
                BeginAnimation(OpacityProperty, opacityAnim);
            }
        }

        private void ApplyInstantState(bool expanded)
        {
            ++_animationVersion;
            _isAnimating = false;
            ClipToBounds = false;

            BeginAnimation(_progressProperty, null);
            BeginAnimation(OpacityProperty, null);

            if (expanded)
            {
                Progress = 1.0;
                Opacity = 1.0;
                Visibility = Visibility.Visible;
            }
            else
            {
                Progress = 0.0;
                Opacity = 0.0;
                Visibility = Visibility.Collapsed;
            }
        }

        private bool ShouldAnimate()
        {
            if (!_hasLoadedOnce ||
                _suppressNextAnimation ||
                !IsLoaded ||
                !IsAnimationEnabled ||
                !SystemParameters.ClientAreaAnimation ||
                PresentationSource.FromVisual(this) is null)
            {
                return false;
            }

            if (TemplatedParent is { } tp && VirtualizingPanel.GetIsVirtualizing(tp))
                return false;

            var ownerTree = TreeViewAssist.FindAncestorTreeView(this);
            if (ownerTree is not null && VirtualizingPanel.GetIsVirtualizing(ownerTree))
                return false;

            return true;
        }

        protected override Size MeasureOverride(Size constraint)
        {
            var child = Child;
            if (child is null)
                return default;

            child.Measure(constraint);
            var desired = child.DesiredSize;

            if (!_isAnimating)
                return desired;

            var p = Math.Max(0.0, Math.Min(1.0, Progress));
            return new Size(desired.Width, desired.Height * p);
        }

        protected override Size ArrangeOverride(Size arrangeSize)
        {
            var child = Child;
            if (child is null)
                return arrangeSize;

            var childHeight = _isAnimating
                ? Math.Max(arrangeSize.Height, child.DesiredSize.Height)
                : arrangeSize.Height;

            child.Arrange(new Rect(0.0, 0.0, arrangeSize.Width, childHeight));
            return arrangeSize;
        }
    }
}
