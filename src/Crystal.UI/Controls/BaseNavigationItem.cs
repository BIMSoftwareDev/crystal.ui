using System.ComponentModel;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Base implementation of a navigation item: selection state, the selection callback and change notification.
    /// </summary>
    public abstract class BaseNavigationItem : INavigationItem
    {
        /// <summary>
        /// Whether the item can be selected by the user.
        /// </summary>
        public virtual bool IsSelectable { get; set; } = true;

        /// <summary>
        /// Whether the item is currently selected.
        /// </summary>
        public virtual bool IsSelected
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(IsSelected));
            }
        } = false;

        /// <summary>
        /// Callback raised when the item is selected; it lets the owning navigation control react to the click.
        /// </summary>
        public virtual NavigationItemSelectedCallback? NavigationItemSelectedCallback
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(NavigationItemSelectedCallback));
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <c>PropertyChanged</c> event.
        /// </summary>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(propertyName))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}