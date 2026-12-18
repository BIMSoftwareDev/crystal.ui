namespace Crystal.UI.Controls
{
    /// <summary>
    /// Semantic kind of the toast notification.
    /// </summary>
    public enum SnackbarKind
    {
        /// <summary>Neutral notification without a status accent.</summary>
        Default = 0,

        /// <summary>Informational message (blue accent).</summary>
        Info = 1,

        /// <summary>Successful action (green accent).</summary>
        Success = 2,

        /// <summary>Warning (amber/yellow accent).</summary>
        Warning = 3,

        /// <summary>Error (red accent, promoted to the front of the queue by default).</summary>
        Error = 4,

        /// <summary>Background operation with an animated loading indicator (not closed by a timer by default).</summary>
        Loading = 5,

        /// <summary>Notification that stays on screen until closed manually.</summary>
        Persistent = 6
    }

    /// <summary>
    /// Visual style of the <see cref="Snackbar"/> surface.
    /// </summary>
    public enum SnackbarAppearance
    {
        /// <summary>Popover card with a thin border and a colored status icon (shadcn/ui style).</summary>
        Surface = 0,

        /// <summary>Contrasting inverted surface (dark in the Light theme, light in the Dark theme).</summary>
        Inverted = 1,

        /// <summary>Soft tinted background in the status color.</summary>
        Subtle = 2,

        /// <summary>Saturated accent fill in the status color.</summary>
        Filled = 3
    }

    /// <summary>
    /// Placement position of the <see cref="Snackbar"/> inside the container.
    /// </summary>
    public enum SnackbarPlacement
    {
        /// <summary>Bottom-center edge of the container.</summary>
        BottomCenter = 0,
        /// <summary>Bottom-right corner of the container.</summary>
        BottomRight = 1,
        /// <summary>Bottom-left corner of the container.</summary>
        BottomLeft = 2,
        /// <summary>Top-center edge of the container.</summary>
        TopCenter = 3,
        /// <summary>Top-right corner of the container.</summary>
        TopRight = 4,
        /// <summary>Top-left corner of the container.</summary>
        TopLeft = 5,
        /// <summary>Center of the container.</summary>
        Center = 6
    }

    /// <summary>
    /// Slide and hide axis of the <see cref="Snackbar"/>.
    /// </summary>
    public enum SnackbarSlideDirection
    {
        /// <summary>
        /// Automatically from the nearest edge: TopCenter — from above, BottomCenter — from below,
        /// *Right — on the right, *Left — on the left, Center — soft scaling with a shift.
        /// </summary>
        Auto = 0,

        /// <summary>Always vertically (top positions go top-down, bottom ones bottom-up).</summary>
        Vertical = 1,

        /// <summary>Always horizontally (left positions on the left, the rest on the right).</summary>
        Horizontal = 2
    }

    /// <summary>
    /// Placement mode of the action button inside the message.
    /// </summary>
    public enum SnackbarActionButtonPlacementMode
    {
        /// <summary>Automatic: on one line for short messages and on a separate line for long ones.</summary>
        Auto = 0,

        /// <summary>Always on one line to the right of the text.</summary>
        Inline = 1,

        /// <summary>Always on a separate bottom line.</summary>
        SeparateLine = 2
    }
}