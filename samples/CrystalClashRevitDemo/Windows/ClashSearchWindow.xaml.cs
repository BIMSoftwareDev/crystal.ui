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
        // В реальном плагине здесь запускается clash-тест по наборам A/B.
        new ClashResultsWindow { Owner = this }.ShowDialog();
    }

    private void OnOpenRulesClick(object sender, RoutedEventArgs e)
    {
        new ClashRulesWindow { Owner = this }.ShowDialog();
    }
}
