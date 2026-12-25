using System.Windows;
using Crystal.UI.Controls;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashRulesWindow : CrystalWindow
{
    public ClashRulesWindow()
    {
        InitializeComponent();
    }
    private void OnCancelClick(object sender, RoutedEventArgs e) => Close();

}
