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

    private static ClashSearchHandler? _searchHandler;

    /// <summary>The clash-search <see cref="ExternalEvent"/> handler, created once on the Revit
    /// UI thread by <see cref="InitializeSearchHandler"/> (called from startup, before any use)
    /// and kept alive for the session. Reading it before initialization is a programming error:
    /// the handler captures the creating thread's <c>Dispatcher</c>, so a lazily created handler
    /// on a background thread would marshal aborts to the wrong (or no) dispatcher.</summary>
    internal static ClashSearchHandler SearchHandler => _searchHandler
        ?? throw new InvalidOperationException("SearchHandler is not initialized; call InitializeSearchHandler from OnStartup (Revit UI thread) first.");

    /// <summary>Creates the handler on the calling thread, which must be the Revit UI thread
    /// (startup). Idempotent: later calls keep the first handler.</summary>
    internal static void InitializeSearchHandler() => _searchHandler ??= new ClashSearchHandler();

    private static TraceListener? _traceListener;

    // Trace.AutoFlush as found at registration, restored on stop (round-14 F14-CON-04):
    // setting it is process-global and must not outlive the plugin in the host process.
    private static bool? _priorTraceAutoFlush;

    public Result OnStartup(UIControlledApplication application)
    {
        // Revit has no Application.Current, so a modal Crystal dialog cannot resolve an owner window:
        // the Revit main window handle plays that role (centres dialogs over Revit).
        CrystalDialogs.DefaultOwnerHandle = application.MainWindowHandle;
        UiTheme.MainWindowHandle = application.MainWindowHandle;
        RegisterTraceListener();
        InitializeSearchHandler();
        _ = SearchHandler.Event;
        // Per-instance wiring (round-12 F12-ARCH-04): the hook runs from each ViewModel's
        // constructor and captures this pane's delegates as instance state, so the pane
        // code-behind (compiled Revit-less in TemplateHost) never references this type.
        // Capture the handler instance (round-14 F14-CON-05): the delegates must not
        // re-read the static SearchHandler getter per raise — after the plugin stops
        // that getter throws "not initialized", which the ViewModel would otherwise fold
        // into the misleading "Revit is busy" outcome. A disposed handler fails loudly.
        var searchHandler = SearchHandler;
        ClashPaneViewModel.SearchWiring = viewModel =>
        {
            viewModel.ExternalSearchRaiser = (vm, input) => searchHandler.TryRaiseFor(vm, input);
            viewModel.PendingRemover = vm => searchHandler.RemovePending(vm);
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
        _searchHandler?.ClearPending();
        _searchHandler?.DisposeEvent();
        _searchHandler = null; // reset so a restarted session creates a fresh handler (F12-CON-10)
        ClashPaneViewModel.SearchWiring = null;
        // Stop promising log details nobody writes any more (round-14 F14-CON-04), and
        // give the host process its Trace.AutoFlush back.
        ClashPaneViewModel.SearchLogPath = null;
        if (_traceListener is not null)
        {
            Trace.Listeners.Remove(_traceListener);
            _traceListener.Dispose();
            _traceListener = null;
        }

        if (_priorTraceAutoFlush is { } priorAutoFlush)
        {
            Trace.AutoFlush = priorAutoFlush;
            _priorTraceAutoFlush = null;
        }

        return Result.Succeeded;
    }

    private static void RegisterTraceListener()
    {
        if (_traceListener is not null)
        {
            return;
        }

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

            // Bounded log (round-12 F12-CON-09): roll an oversized file aside at startup
            // instead of appending forever.
            var existing = new FileInfo(logPath);
            if (existing.Exists && existing.Length > 10_000_000)
            {
                var rolled = logPath + ".old";
                if (File.Exists(rolled))
                {
                    File.Delete(rolled);
                }

                File.Move(logPath, rolled);
            }

            var writer = new StreamWriter(logPath, append: true) { AutoFlush = true };
            _traceListener = new TextWriterTraceListener(writer) { Name = "Crystal.UI.ClashSearchLog" };
            Trace.Listeners.Add(_traceListener);
            _priorTraceAutoFlush = Trace.AutoFlush;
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
