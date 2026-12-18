using System.Windows.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// The DockablePane content. Revit creates this control on the UI thread the first time the pane is shown.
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
