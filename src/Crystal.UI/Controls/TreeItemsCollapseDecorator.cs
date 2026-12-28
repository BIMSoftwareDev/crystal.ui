using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Decorator for the child subtree of a <see cref="TreeViewItem"/>:
    /// provides a smooth top-down expand/collapse and automatically switches to a direct transition
    /// with virtualization enabled (<see cref="VirtualizingPanel.IsVirtualizingProperty"/>).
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
        private int _suppressionGeneration;

        /// <summary>Initializes a new instance of the <c>TreeItemsCollapseDecorator</c> class in the collapsed state and subscribes it to the lifetime events of the visual tree.</summary>
        public TreeItemsCollapseDecorator()
        {
            Visibility = Visibility.Collapsed;
            Opacity = 0.0;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        /// <summary>Identifies the <c>IsExpanded</c> dependency property.</summary>
        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(
                nameof(IsExpanded),
                typeof(bool),
                typeof(TreeItemsCollapseDecorator),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox, OnIsExpandedChanged));

        /// <summary>Gets or sets a value indicating whether the decorated subtree is expanded; changing it starts the expand or collapse transition.</summary>
        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsAnimationEnabled</c> dependency property.</summary>
        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(TreeItemsCollapseDecorator),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the subtree is shown and hidden with an animation; enabled by default.</summary>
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
            // Round-20 F20-ARCH-08: invalidate suppression resets queued by this attach.
            _suppressionGeneration++;

            if (_hookedOwner is not null)
            {
                _hookedOwner.DataContextChanged -= OnOwnerDataContextChanged;
                _hookedOwner = null;
            }
        }

        private void OnOwnerDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // Do not play the data change animation when a container is recycled
            _suppressNextAnimation = true;
            var generation = ++_suppressionGeneration;
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Loaded,
                new Action(() =>
                {
                    // Round-20 F20-ARCH-08: only the latest recycle's reset may clear
                    // the flag; an earlier queued reset must not disarm a later one.
                    if (generation == _suppressionGeneration)
                    {
                        _suppressNextAnimation = false;
                    }
                }));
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

                var progressAnim = new DoubleAnimation(start, 1.0, MotionDurations.Get(this, CrystalThemeKeys.Motion.Normal, TimeSpan.FromMilliseconds(160)))
                {
                    EasingFunction = _easeOut
                };
                var opacityAnim = new DoubleAnimation(start, 1.0, MotionDurations.Get(this, CrystalThemeKeys.Motion.Normal, TimeSpan.FromMilliseconds(140)));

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

                var progressAnim = new DoubleAnimation(start, 0.0, MotionDurations.Get(this, CrystalThemeKeys.Motion.Normal, TimeSpan.FromMilliseconds(140)))
                {
                    EasingFunction = _easeOut
                };
                var opacityAnim = new DoubleAnimation(Opacity, 0.0, MotionDurations.Get(this, CrystalThemeKeys.Motion.Fast, TimeSpan.FromMilliseconds(110)));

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

        /// <summary>Measures the decorated child scaled by the progress of the expand or collapse transition.</summary>
        /// <param name="constraint">The size the decorator may occupy.</param>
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

        /// <summary>Places the decorated child in the space offered to the decorator during the transition.</summary>
        /// <param name="arrangeSize">The final size given to the decorator.</param>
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
