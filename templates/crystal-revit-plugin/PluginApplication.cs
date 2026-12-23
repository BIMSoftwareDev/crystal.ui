using Autodesk.Revit.UI;
using Crystal.UI.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// The plugin entry point. Registers the DockablePane and syncs the theme
/// Crystal.UI with the Revit UI theme.
/// </summary>
public sealed class PluginApplication : IExternalApplication
{
    public const string ClashPaneTitle = "Clash search";

    /// <summary>The clash-search <see cref="ExternalEvent"/> handler, created once and kept alive.</summary>
    internal static readonly ClashSearchHandler SearchHandler = new();

    public Result OnStartup(UIControlledApplication application)
    {
        // Revit has no Application.Current, so a modal Crystal dialog cannot resolve an owner window:
        // the Revit main window handle plays that role (centres dialogs over Revit).
        CrystalDialogs.DefaultOwnerHandle = application.MainWindowHandle;
        UiTheme.MainWindowHandle = application.MainWindowHandle;
        _ = SearchHandler.Event;
        ClashPaneViewModel.ExternalSearchRaiser = viewModel =>
        {
            SearchHandler.ViewModel = viewModel;
            return SearchHandler.Event.Raise() == ExternalEventRequest.Accepted;
        };

        RevitThemeSync.Attach(application);

        application.RegisterDockablePane(
            PaneIds.ClashPane,
            ClashPaneTitle,
            new ClashPaneProvider());

        CreateRibbon(application);

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        RevitThemeSync.Detach(application);
        return Result.Succeeded;
    }

    private static void CreateRibbon(UIControlledApplication application)
    {
        try
        {
            var panel = application.CreateRibbonPanel("Crystal.UI");

            var button = new PushButtonData(
                "ShowClashPane",
                "Clash\nsearch",
                typeof(PluginApplication).Assembly.Location,
                typeof(ShowClashPaneCommand).FullName)
            {
                ToolTip = "Open the clash search pane",
            };

            panel.AddItem(button);
        }
        catch (Exception)
        {
            // The ribbon panel may have been created by another plugin of the package — the DockablePane is already registered.
        }
    }
}
