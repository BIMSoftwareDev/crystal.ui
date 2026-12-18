namespace Crystal.UI.Controls
{
    /// <summary>
    /// Immutable item of the <see cref="SnackbarMessageQueue"/> notification queue.
    /// </summary>
    public sealed class SnackbarMessageQueueItem : IEquatable<SnackbarMessageQueueItem>
    {
        public SnackbarMessageQueueItem(
            object content,
            TimeSpan duration,
            SnackbarKind kind = SnackbarKind.Default,
            object? title = null,
            object? actionContent = null,
            Action<object?>? actionHandler = null,
            object? actionArgument = null,
            bool isPromoted = false,
            bool alwaysShow = false,
            SnackbarAppearance? appearance = null,
            SnackbarPlacement? placement = null,
            SnackbarSlideDirection? slideDirection = null,
            SnackbarActionButtonPlacementMode? actionPlacement = null,
            bool? isClosable = null,
            bool? showIcon = null,
            PackIconKind? iconKind = null,
            bool fadeBackground = false)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));

            if (actionContent is null ^ actionHandler is null)
            {
                throw new ArgumentException(
                    "ActionContent and ActionHandler must both be provided or both be null.",
                    actionContent is null ? nameof(actionContent) : nameof(actionHandler));
            }

            Duration = duration;
            Kind = kind;
            Title = title;
            ActionContent = actionContent;
            ActionHandler = actionHandler;
            ActionArgument = actionArgument;
            IsPromoted = isPromoted;
            AlwaysShow = alwaysShow;
            Appearance = appearance;
            Placement = placement;
            SlideDirection = slideDirection;
            ActionPlacement = actionPlacement;
            IsClosable = isClosable;
            ShowIcon = showIcon;
            IconKind = iconKind;
            FadeBackground = fadeBackground;
        }

        public object Content { get; }

        public object? Title { get; }

        public TimeSpan Duration { get; }

        public SnackbarKind Kind { get; }

        public SnackbarAppearance? Appearance { get; }

        public SnackbarPlacement? Placement { get; }

        public SnackbarSlideDirection? SlideDirection { get; }

        public object? ActionContent { get; }

        public Action<object?>? ActionHandler { get; }

        public object? ActionArgument { get; }

        public SnackbarActionButtonPlacementMode? ActionPlacement { get; }

        public bool IsPromoted { get; }

        public bool AlwaysShow { get; }

        public bool? IsClosable { get; }

        public bool? ShowIcon { get; }

        public PackIconKind? IconKind { get; }

        public bool FadeBackground { get; }

        public bool IsPersistent =>
            Kind == SnackbarKind.Persistent ||
            Duration == Timeout.InfiniteTimeSpan ||
            Duration == TimeSpan.MaxValue ||
            Duration < TimeSpan.Zero;

        public bool IsDuplicate(SnackbarMessageQueueItem other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other));

            if (AlwaysShow || other.AlwaysShow)
                return false;

            return Equals(other);
        }

        public bool Equals(SnackbarMessageQueueItem? other)
        {
            if (ReferenceEquals(this, other))
                return true;
            if (other is null)
                return false;

            return Kind == other.Kind &&
                   EqualityComparer<object?>.Default.Equals(Title, other.Title) &&
                   EqualityComparer<object>.Default.Equals(Content, other.Content) &&
                   EqualityComparer<object?>.Default.Equals(ActionContent, other.ActionContent);
        }

        public override bool Equals(object? obj) => Equals(obj as SnackbarMessageQueueItem);

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = (int)Kind;
                hash = (hash * 397) ^ (Title?.GetHashCode() ?? 0);
                hash = (hash * 397) ^ Content.GetHashCode();
                hash = (hash * 397) ^ (ActionContent?.GetHashCode() ?? 0);
                return hash;
            }
        }
    }
}