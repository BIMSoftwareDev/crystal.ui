using System.Windows;
using Crystal.UI.Controls;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashDetailWindow : CrystalWindow
{
    public ClashDetailWindow()
    {
        InitializeComponent();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
