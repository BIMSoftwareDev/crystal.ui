using System.ComponentModel;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Base implementation of a navigation item: selection state, the selection callback and change notification.
    /// </summary>
    public abstract class BaseNavigationItem : INavigationItem
    {
        private bool _isSelectable = true;

        /// <summary>
        /// Whether the item can be selected by the user. Changes notify the template
        /// (the toggle's <c>IsEnabled</c> binds this): toggling it at runtime enables or
        /// disables the item immediately (round-12 F12-CMP-05).
        /// </summary>
        public virtual bool IsSelectable
        {
            get => _isSelectable;
            set
            {
                if (_isSelectable == value)
                {
                    return;
                }

                _isSelectable = value;
                OnPropertyChanged(nameof(IsSelectable));
            }
        }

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
                if (_isSelected == value)
                {
                    return;
                }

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
                if (EqualityComparer<NavigationItemSelectedCallback>.Default.Equals(_navigationItemSelectedCallback, value))
                {
                    return;
                }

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