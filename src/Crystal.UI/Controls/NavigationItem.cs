using System.Windows;

namespace Crystal.UI.Controls
{
    public class NavigationItem : BaseNavigationItem
    {
        public object? Icon
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(Icon));
            }
        }

        public DataTemplate? IconTemplate
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(IconTemplate));
            }
        }

        public string? Label
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(Label));
            }
        }
    }
}