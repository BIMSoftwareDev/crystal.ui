using System.Diagnostics;
using System.IO;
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

    private static TraceListener? _traceListener;

    public Result OnStartup(UIControlledApplication application)
    {
        // Revit has no Application.Current, so a modal Crystal dialog cannot resolve an owner window:
        // the Revit main window handle plays that role (centres dialogs over Revit).
        CrystalDialogs.DefaultOwnerHandle = application.MainWindowHandle;
        UiTheme.MainWindowHandle = application.MainWindowHandle;
        RegisterTraceListener();
        _ = SearchHandler.Event;
        ClashPaneViewModel.ExternalSearchRaiser = viewModel => SearchHandler.TryRaiseFor(viewModel);
        ClashPaneViewModel.PendingRemover = viewModel => SearchHandler.RemovePending(viewModel);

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
        SearchHandler.ClearPending();
        ClashPaneViewModel.ExternalSearchRaiser = null;
        ClashPaneViewModel.PendingRemover = null;
        if (_traceListener is not null)
        {
            Trace.Listeners.Remove(_traceListener);
            _traceListener.Dispose();
            _traceListener = null;
        }

        return Result.Succeeded;
    }

    private static void RegisterTraceListener()
    {
        // Template failures write to Trace; the Revit journal shows Trace output only when a
        // listener is registered, so mirror it into a per-user log file the error sentences name.
        // The folder is this plugin's own assembly name (per generated project), so several
        // template-based plugins in one Revit session never fight over one shared file.
        try
        {
            var pluginName = typeof(PluginApplication).Assembly.GetName().Name ?? "Crystal.UI";
            var directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), pluginName);
            Directory.CreateDirectory(directory);
            var logPath = Path.Combine(directory, "clash-search.log");
            var writer = new StreamWriter(logPath, append: true) { AutoFlush = true };
            _traceListener = new TextWriterTraceListener(writer) { Name = "Crystal.UI.ClashSearchLog" };
            Trace.Listeners.Add(_traceListener);
            Trace.AutoFlush = true;

            // Only now may the failure sentences promise log details (and name the file).
            ClashPaneViewModel.SearchLogPath = logPath;
        }
        catch (Exception)
        {
            // Logging must never break plugin startup. SearchLogPath stays null, so the
            // failure sentences do not promise details that were never written.
        }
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
