using System.Windows;
using Crystal.UI.Controls;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashSearchWindow : CrystalWindow
{
    public ClashSearchWindow()
    {
        InitializeComponent();
    }

    private void OnRunClick(object sender, RoutedEventArgs e)
    {
        // In a real plugin the clash test over sets A/B starts here.
        new ClashResultsWindow { Owner = this }.ShowDialog();
    }

    private void OnOpenRulesClick(object sender, RoutedEventArgs e)
    {
        new ClashRulesWindow { Owner = this }.ShowDialog();
    }
    private void OnCancelClick(object sender, RoutedEventArgs e) => Close();

}
