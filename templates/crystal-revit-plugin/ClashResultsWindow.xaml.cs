using System.Windows;
using Crystal.UI.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// Немодальное окно с результатами. Показывает два приёма:
/// запоминание положения окна (WindowPlacement) и Snackbar на CrystalWindow.
/// </summary>
public partial class ClashResultsWindow : CrystalWindow
{
    private readonly WindowPlacement _placement = WindowPlacement.For("ClashResultsWindow");

    public ClashResultsWindow()
    {
        InitializeComponent();

        _placement.Restore(this);
        _placement.Track(this);
    }

    public void ShowResults(IEnumerable<ClashResult> results)
    {
        ResultsGrid.ItemsSource = results;
    }

    private void OnExportClick(object sender, RoutedEventArgs e)
    {
        // В реальном плагине здесь выгрузка в Excel/HTML.
        ShowSnackbar("Отчёт сохранён: clashes.xlsx", SnackbarKind.Success);
    }

    private void OnRescanClick(object sender, RoutedEventArgs e)
    {
        ShowSnackbar("Повторный запуск проверки…", SnackbarKind.Loading);
    }
}
