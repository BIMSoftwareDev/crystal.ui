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

        private bool _isSelected;

        /// <summary>
        /// Whether the item is currently selected. Setting this directly is reconciled by the
        /// owning navigation host into its selection (round-11 CMP-04).
        /// </summary>
        public virtual bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;

                OnPropertyChanged(nameof(IsSelected));
            }
        }

        private NavigationItemSelectedCallback? _navigationItemSelectedCallback;

        /// <summary>
        /// Callback raised when the item is selected; it lets the owning navigation control react to the click.
        /// </summary>
        public virtual NavigationItemSelectedCallback? NavigationItemSelectedCallback
        {
            get => _navigationItemSelectedCallback;
            set
            {
                _navigationItemSelectedCallback = value;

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
        /// <param name="propertyName">The name of the property that changed.</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(propertyName))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}