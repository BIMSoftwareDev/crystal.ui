using System.ComponentModel;

namespace Crystal.UI.Controls
{
    public interface INavigationItem : INotifyPropertyChanged
    {
        bool IsSelectable { get; set; }
        bool IsSelected { get; set; }
        NavigationItemSelectedCallback? NavigationItemSelectedCallback { get; set; }
    }

    public delegate object NavigationItemSelectedCallback(INavigationItem navigationItem);
}