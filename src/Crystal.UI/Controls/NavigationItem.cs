using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>Navigation item with an icon and a label, shown in a navigation view.</summary>
    public class NavigationItem : BaseNavigationItem
    {
        /// <summary>Icon shown for the item: a pack icon, an image or any other content.</summary>
        public object? Icon
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(Icon));
            }
        }

        /// <summary>Template used to render the <c>Icon</c> value.</summary>
        public DataTemplate? IconTemplate
        {
            get;
            set
            {
                field = value;

                OnPropertyChanged(nameof(IconTemplate));
            }
        }

        /// <summary>Text shown next to the icon of the item.</summary>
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