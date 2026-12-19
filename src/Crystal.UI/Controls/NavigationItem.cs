using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>Navigation item with an icon and a label, shown in a navigation view.</summary>
    public class NavigationItem : BaseNavigationItem
    {
        private object? _icon;

        /// <summary>Icon shown for the item: a pack icon, an image or any other content.</summary>
        public object? Icon
        {
            get => _icon;
            set
            {
                _icon = value;

                OnPropertyChanged(nameof(Icon));
            }
        }

        private DataTemplate? _iconTemplate;

        /// <summary>Template used to render the <c>Icon</c> value.</summary>
        public DataTemplate? IconTemplate
        {
            get => _iconTemplate;
            set
            {
                _iconTemplate = value;

                OnPropertyChanged(nameof(IconTemplate));
            }
        }

        private string? _label;

        /// <summary>Text shown next to the icon of the item.</summary>
        public string? Label
        {
            get => _label;
            set
            {
                _label = value;

                OnPropertyChanged(nameof(Label));
            }
        }
    }
}