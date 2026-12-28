namespace Crystal.UI.Controls
{
    /// <summary>
    /// Immutable item of the <see cref="SnackbarMessageQueue"/> notification queue.
    /// </summary>
    public sealed class SnackbarMessageQueueItem : IEquatable<SnackbarMessageQueueItem>
    {
        /// <summary>
        /// Initializes a new instance of the <c>SnackbarMessageQueueItem</c> class with the content and the appearance overrides of one notification.
        /// </summary>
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

            // Round-20 F20-CMP-05: the queue constructor has always demanded a
            // positive duration (or Timeout.InfiniteTimeSpan); a negative per-message
            // duration silently became "persistent" and blocked the queue head.
            if (duration <= TimeSpan.Zero && duration != Timeout.InfiniteTimeSpan)
                throw new ArgumentOutOfRangeException(nameof(duration), "Message duration must be positive or Timeout.InfiniteTimeSpan.");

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

        /// <summary>
        /// Content of the notification: a text or any element shown in it.
        /// </summary>
        public object Content { get; }

        /// <summary>
        /// Optional title shown above the content.
        /// </summary>
        public object? Title { get; }

        /// <summary>
        /// How long the notification stays on screen; <c>Infinite</c> or a negative value keeps it until it is closed.
        /// </summary>
        public TimeSpan Duration { get; }

        /// <summary>
        /// Semantic kind of the notification, which sets its accent color and icon.
        /// </summary>
        public SnackbarKind Kind { get; }

        /// <summary>
        /// Appearance override of the notification; <c>null</c> keeps the appearance of the snackbar.
        /// </summary>
        public SnackbarAppearance? Appearance { get; }

        /// <summary>
        /// Placement override of the notification; <c>null</c> keeps the placement of the snackbar.
        /// </summary>
        public SnackbarPlacement? Placement { get; }

        /// <summary>
        /// Slide direction override of the notification; <c>null</c> keeps the direction of the snackbar.
        /// </summary>
        public SnackbarSlideDirection? SlideDirection { get; }

        /// <summary>
        /// Content of the action button of the notification, or <c>null</c> when there is no action.
        /// </summary>
        public object? ActionContent { get; }

        /// <summary>
        /// Handler invoked when the action button is pressed; it receives <c>ActionArgument</c>.
        /// </summary>
        public Action<object?>? ActionHandler { get; }

        /// <summary>
        /// Argument passed to <c>ActionHandler</c>.
        /// </summary>
        public object? ActionArgument { get; }

        /// <summary>
        /// Placement override of the action button; <c>null</c> keeps the placement of the snackbar.
        /// </summary>
        public SnackbarActionButtonPlacementMode? ActionPlacement { get; }

        /// <summary>
        /// Whether the notification is promoted to the front of the queue, as error notifications are by default.
        /// </summary>
        public bool IsPromoted { get; }

        /// <summary>
        /// Whether the notification is shown even when it duplicates the message that is currently on screen.
        /// </summary>
        public bool AlwaysShow { get; }

        /// <summary>
        /// Closable override of the notification; <c>null</c> keeps the value of the snackbar.
        /// </summary>
        public bool? IsClosable { get; }

        /// <summary>
        /// Show-icon override of the notification; <c>null</c> keeps the value of the snackbar.
        /// </summary>
        public bool? ShowIcon { get; }

        /// <summary>
        /// Icon override of the notification; <c>null</c> keeps the icon of the kind.
        /// </summary>
        public PackIconKind? IconKind { get; }

        /// <summary>
        /// Whether the background of the notification fades out towards its trailing edge.
        /// </summary>
        public bool FadeBackground { get; }

        /// <summary>
        /// Whether the notification stays until it is closed, either by kind or by an infinite duration.
        /// </summary>
        public bool IsPersistent =>
            Kind == SnackbarKind.Persistent ||
            Duration == Timeout.InfiniteTimeSpan ||
            Duration == TimeSpan.MaxValue;

        /// <summary>
        /// Whether this notification duplicates the other one: same content, action and indicators, and one of them is not required to be shown.
        /// </summary>
        /// <param name="other">The other notification to compare with.</param>
        public bool IsDuplicate(SnackbarMessageQueueItem other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other));

            if (AlwaysShow || other.AlwaysShow)
                return false;

            return Equals(other);
        }

        /// <summary>
        /// Whether this notification has the same content, action and indicators as the other one.
        /// </summary>
        /// <param name="other">The other notification to compare with.</param>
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

        /// <summary>
        /// Whether this notification is equal to the given object, compared as notifications.
        /// </summary>
        /// <param name="obj">The object to compare with.</param>
        public override bool Equals(object? obj) => Equals(obj as SnackbarMessageQueueItem);

        /// <summary>
        /// Hash code of the notification, derived from its content, action and indicators.
        /// </summary>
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