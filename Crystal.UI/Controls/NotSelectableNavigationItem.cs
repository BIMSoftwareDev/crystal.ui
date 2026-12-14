namespace Crystal.UI.Controls
{
    public abstract class NotSelectableNavigationItem : BaseNavigationItem
    {
        public override bool IsSelectable
        {
            get => false;
            set { }
        }

        public override bool IsSelected
        {
            get => false;
            set { }
        }

        public override NavigationItemSelectedCallback? NavigationItemSelectedCallback
        {
            get => null;
            set { }
        }
    }
}