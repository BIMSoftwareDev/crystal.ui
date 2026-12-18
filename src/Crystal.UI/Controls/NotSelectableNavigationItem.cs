namespace Crystal.UI.Controls
{
    /// <summary>
    /// Navigation item that is shown in a navigation list but can never be selected, for example a section header.
    /// </summary>
    public abstract class NotSelectableNavigationItem : BaseNavigationItem
    {
        /// <summary>
        /// Gets <c>false</c>. The setter does nothing, because the item is never selectable.
        /// </summary>
        public override bool IsSelectable
        {
            get => false;
            set { }
        }

        /// <summary>
        /// Gets <c>false</c>. The setter does nothing, because the item is never selected.
        /// </summary>
        public override bool IsSelected
        {
            get => false;
            set { }
        }

        /// <summary>
        /// Gets <c>null</c>. The setter does nothing, because the item is never selected.
        /// </summary>
        public override NavigationItemSelectedCallback? NavigationItemSelectedCallback
        {
            get => null;
            set { }
        }
    }
}