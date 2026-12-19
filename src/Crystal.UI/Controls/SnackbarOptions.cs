using System;
using System.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Parameters for showing a toast notification in the <see cref="SnackbarMessageQueue"/>.
    /// </summary>
    public sealed class SnackbarOptions
    {
        /// <summary>
        /// Initializes a new instance of the <c>SnackbarOptions</c> class with the given semantic kind.
        /// </summary>
        /// <param name="kind">The semantic kind of the notification.</param>
        public SnackbarOptions(SnackbarKind kind = SnackbarKind.Default)
        {
            Kind = kind;
            Promote = kind is SnackbarKind.Error or SnackbarKind.Persistent;

            if (kind is SnackbarKind.Persistent or SnackbarKind.Loading)
            {
                Duration = Timeout.InfiniteTimeSpan;
            }

            if (kind == SnackbarKind.Persistent)
            {
                IsClosable = true;
            }
        }

        /// <summary>Semantic kind of the notification.</summary>
        public SnackbarKind Kind { get; set; }

        /// <summary>Optional override of the visual mode (Surface / Inverted / Subtle / Filled).</summary>
        public SnackbarAppearance? Appearance { get; set; }

        /// <summary>Optional override of the appearance position for a specific message.</summary>
        public SnackbarPlacement? Placement { get; set; }

        /// <summary>Optional override of the slide axis for a specific message.</summary>
        public SnackbarSlideDirection? SlideDirection { get; set; }

        /// <summary>Optional notification title (top bold line in the shadcn ToastTitle style).</summary>
        public object? Title { get; set; }

        /// <summary>Content of the action button (for example, "Cancel" or "Details").</summary>
        public object? ActionContent { get; set; }

        /// <summary>Click handler of the action button.</summary>
        public Action<object?>? ActionHandler { get; set; }

        /// <summary>Argument passed to <see cref="ActionHandler"/>.</summary>
        public object? ActionArgument { get; set; }

        /// <summary>Optional override of the action button placement.</summary>
        public SnackbarActionButtonPlacementMode? ActionPlacement { get; set; }

        /// <summary>Put the message at the front of the queue, before normal messages.</summary>
        public bool Promote { get; set; }

        /// <summary>Always show the message, ignoring the duplicate filtering of the queue.</summary>
        public bool AlwaysShow { get; set; }

        /// <summary>Whether to show the close button (cross). If <see langword="null"/> — taken from <see cref="Snackbar.IsClosable"/>.</summary>
        public bool? IsClosable { get; set; }

        /// <summary>Whether to show the status icon. If <see langword="null"/> — enabled automatically for status kinds and when <see cref="IconKind"/> is set.</summary>
        public bool? ShowIcon { get; set; }

        /// <summary>Custom <see cref="PackIconKind"/> icon instead of the standard vector status icon.</summary>
        public PackIconKind? IconKind { get; set; }

        /// <summary>Dim and block the background behind the notification while it is shown.</summary>
        public bool FadeBackground { get; set; }

        /// <summary>
        /// Display duration. <see langword="null"/> — the default duration of the queue;
        /// <see cref="Timeout.InfiniteTimeSpan"/> or <see cref="TimeSpan.MaxValue"/> — until closed manually.
        /// </summary>
        public TimeSpan? Duration { get; set; }

        /// <summary>
        /// Sets the action of the notification: the button content and the handler that runs when it is pressed.
        /// </summary>
        /// <param name="actionContent">The content of the action button.</param>
        /// <param name="actionHandler">The handler that runs when the action button is pressed.</param>
        public SnackbarOptions WithAction(object actionContent, Action actionHandler)
        {
            if (actionContent is null)
                throw new ArgumentNullException(nameof(actionContent));

            if (actionHandler is null)
                throw new ArgumentNullException(nameof(actionHandler));

            ActionContent = actionContent;
            ActionHandler = _ => actionHandler();
            ActionArgument = null;
            return this;
        }

        /// <summary>
        /// Sets the action of the notification with a typed handler that receives the given argument.
        /// </summary>
        /// <param name="actionContent">The content of the action button.</param>
        /// <param name="actionHandler">The handler that runs with the given argument when the action button is pressed.</param>
        /// <param name="argument">The argument passed to the handler.</param>
        public SnackbarOptions WithAction<TArgument>(object actionContent, Action<TArgument?> actionHandler, TArgument? argument)
        {
            if (actionContent is null)
                throw new ArgumentNullException(nameof(actionContent));

            if (actionHandler is null)
                throw new ArgumentNullException(nameof(actionHandler));

            ActionContent = actionContent;
            ActionHandler = raw => actionHandler(raw is TArgument typed ? typed : default);
            ActionArgument = argument;
            return this;
        }
    }
}