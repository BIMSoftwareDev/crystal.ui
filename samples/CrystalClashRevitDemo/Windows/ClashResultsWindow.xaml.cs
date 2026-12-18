using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Crystal.UI.Controls;
using CrystalClashRevitDemo.Models;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashResultsWindow : CrystalWindow
{
    public ClashResultsWindow()
    {
        InitializeComponent();
        ResultsGrid.ItemsSource = DemoClashData.Rows;
        ResultsGrid.SelectedIndex = 0;
    }

    private void OnRowDoubleClick(object sender, MouseButtonEventArgs e)
        => OpenDetail();

    private void OnOpenDetailClick(object sender, RoutedEventArgs e)
        => OpenDetail();

    private void OnNewCheckClick(object sender, RoutedEventArgs e)
        => Close();

    private void OpenDetail()
    {
        // В реальном плагине карточка открывается по выбранной паре (ElementId из SelectedItem).
        _ = ResultsGrid.SelectedItem as ClashRow;
        new ClashDetailWindow { Owner = this }.ShowDialog();
    }
}
