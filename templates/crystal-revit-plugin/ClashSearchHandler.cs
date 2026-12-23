using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// The ExternalEvent entry into the Revit API context for the clash search:
/// the handler runs on the Revit UI thread inside an API event, where
/// FilteredElementCollector and transactions are legal — a DockablePane handler
/// or a Task.Run continuation is not (docs/REVIT-PLUGIN.md, "Calling the Revit
/// API from a modeless window").
/// </summary>
internal sealed class ClashSearchHandler : IExternalEventHandler
{
    private ExternalEvent? _event;

    /// <summary>The pane ViewModel the search reports back to; set by the ViewModel before raising.</summary>
    public ClashPaneViewModel? ViewModel { get; set; }

    /// <summary>The event instance, created once and kept alive for the session.</summary>
    public ExternalEvent Event => _event ??= ExternalEvent.Create(this);

    public string GetName() => "Crystal.UI clash search";

    public void Execute(UIApplication application)
    {
        var document = application.ActiveUIDocument?.Document;
        if (document is null)
        {
            _ = ViewModel?.ExecuteSearchAsync();
            return;
        }

        // Writes need an explicit transaction: an ExternalEvent does not start one for you.
        using var transaction = new Transaction(document, "Clash search");
        transaction.Start();
        try
        {
            _ = ViewModel?.ExecuteSearchAsync();
            transaction.Commit();
        }
        catch
        {
            transaction.RollBack();
            throw;
        }
    }
}
