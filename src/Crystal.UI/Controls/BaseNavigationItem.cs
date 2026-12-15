using System.ComponentModel;

namespace Crystal.UI.Controls
{
    public abstract class BaseNavigationItem : INavigationItem
    {
        public virtual bool IsSelectable { get; set; } = true;

        public virtual bool IsSelected
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(IsSelected));
            }
        } = false;

        public virtual NavigationItemSelectedCallback? NavigationItemSelectedCallback
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(NavigationItemSelectedCallback));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(propertyName))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}