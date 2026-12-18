using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// DockablePane provider: Revit calls <see cref="SetupDockablePane"/> once,
/// when the user first opens the pane.
/// </summary>
public sealed class ClashPaneProvider : IDockablePaneProvider
{
    public void SetupDockablePane(DockablePaneProviderData data)
    {
        data.FrameworkElement = new ClashPaneView();
        data.InitialState = new DockablePaneState
        {
            DockPosition = DockPosition.Right,
            MinimumWidth = 360,
            MinimumHeight = 480,
        };
        data.VisibleByDefault = true;
    }
}
