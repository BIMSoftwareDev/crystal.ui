namespace Crystal.UI.Controls
{
    /// <summary>Behavior of a drawer of the <c>DrawerHost</c> while it is open.</summary>
    public enum DrawerHostOpenMode
    {
        /// <summary>Default mode, which is the same as <c>Modal</c>.</summary>
        Default = 0,
        /// <summary>Blocks the content next to the drawer with a dimming overlay until the drawer closes.</summary>
        Modal = Default,
        /// <summary>Leaves the content next to the drawer interactive while the drawer is open.</summary>
        Standard = 1
    }
}
