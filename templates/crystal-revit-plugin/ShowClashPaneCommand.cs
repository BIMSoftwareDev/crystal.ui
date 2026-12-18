using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// Команда ленты: показать панель поиска коллизий.
/// </summary>
[Transaction(TransactionMode.ReadOnly)]
public sealed class ShowClashPaneCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        var pane = commandData.Application.GetDockablePane(PaneIds.ClashPane);
        if (pane == null)
        {
            message = "Панель «Поиск коллизий» не зарегистрирована. Перезапустите Revit.";
            return Result.Failed;
        }

        if (!pane.IsShown())
            pane.Show();

        return Result.Succeeded;
    }
}
