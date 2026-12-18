using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// Провайдер DockablePane: Revit вызывает <see cref="SetupDockablePane"/> один раз,
/// когда пользователь впервые открывает панель.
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
