using System.Windows.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// Содержимое DockablePane. Revit создаёт этот контрол на UI-потоке при первом показе панели.
/// </summary>
public partial class ClashPaneView : UserControl
{
    private readonly ClashPaneViewModel _viewModel = new();

    public ClashPaneView()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }
}
