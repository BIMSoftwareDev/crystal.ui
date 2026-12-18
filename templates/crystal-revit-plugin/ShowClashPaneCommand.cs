using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// Ribbon command: show the clash search pane.
/// </summary>
[Transaction(TransactionMode.ReadOnly)]
public sealed class ShowClashPaneCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        var pane = commandData.Application.GetDockablePane(PaneIds.ClashPane);
        if (pane == null)
        {
            message = "The “Clash search” pane is not registered. Restart Revit.";
            return Result.Failed;
        }

        if (!pane.IsShown())
            pane.Show();

        return Result.Succeeded;
    }
}
