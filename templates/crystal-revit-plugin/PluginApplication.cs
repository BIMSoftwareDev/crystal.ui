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

    // Instance state (round-16 F16-ARCH-07): the handler, its log path and the trace
    // listener live on the application instance Revit creates, not in process-global
    // statics - a first caller on a background thread can no longer win the slot, and
    // OnShutdown clears every handle this session set.
    private ClashSearchHandler? _searchHandler;

    /// <summary>The clash-search <see cref="ExternalEvent"/> handler, created once on the Revit
    /// UI thread by <see cref="InitializeSearchHandler"/> (called from startup, before any use)
    /// and kept alive for the session. Reading it before initialization is a programming error:
    /// the handler captures the creating thread's <c>Dispatcher</c>, so a lazily created handler
    /// on a background thread would marshal aborts to the wrong (or no) dispatcher.</summary>
    internal ClashSearchHandler SearchHandler => _searchHandler
        ?? throw new InvalidOperationException("SearchHandler is not initialized; call InitializeSearchHandler from OnStartup (Revit UI thread) first.");

    /// <summary>Creates the handler on the calling thread, which must be the Revit UI thread
    /// (startup). Idempotent: later calls keep the first handler. The dispatcher assertion
    /// fails fast instead of letting the first caller win on a background thread
    /// (round-16 F16-ARCH-07).</summary>
    internal void InitializeSearchHandler()
    {
        if (System.Windows.Threading.Dispatcher.FromThread(System.Threading.Thread.CurrentThread) is null)
        {
            throw new InvalidOperationException("ClashSearchHandler must be created on the Revit UI thread (no dispatcher on the calling thread); create it from PluginApplication.OnStartup.");
        }

        _searchHandler ??= new ClashSearchHandler();
    }

    private TraceListener? _traceListener;

    private string? _traceLogPath;

    // Trace.AutoFlush as found at registration, restored on stop (round-14 F14-CON-04):
    // setting it is process-global and must not outlive the plugin in the host process.
    private bool? _priorTraceAutoFlush;

    public Result OnStartup(UIControlledApplication application)
    {
        // Revit has no Application.Current, so a modal Crystal dialog cannot resolve an owner window:
        // the Revit main window handle plays that role (centres dialogs over Revit).
        CrystalDialogs.DefaultOwnerHandle = application.MainWindowHandle;
        UiTheme.MainWindowHandle = application.MainWindowHandle;
        var searchLogPath = RegisterTraceListener();
        InitializeSearchHandler();
        _ = SearchHandler.Event;
        var searchHandler = SearchHandler;

        RevitThemeSync.Attach(application);

        application.RegisterDockablePane(
            PaneIds.ClashPane,
            ClashPaneTitle,
            new ClashPaneProvider(
                (vm, input) => searchHandler.TryRaiseFor(vm, input),
                searchHandler.RemovePending,
                searchLogPath));

        CreateRibbon(application);

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        RevitThemeSync.Detach(application);
        _searchHandler?.ClearPending();
        _searchHandler?.DisposeEvent();
        _searchHandler = null; // reset so a restarted session creates a fresh handler (F12-CON-10)
        // Give the host process its Trace.AutoFlush back (round-14 F14-CON-04).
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

        // Clear every other session handle (round-16 F16-ARCH-07): stale owner HWNDs and
        // the log path must not survive the plugin in the host process.
        _traceLogPath = null;
        CrystalDialogs.DefaultOwnerHandle = IntPtr.Zero;
        UiTheme.MainWindowHandle = IntPtr.Zero;

        return Result.Succeeded;
    }

    private string? RegisterTraceListener()
    {
        if (_traceListener is not null)
        {
            return _traceLogPath;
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

            // Only now may the failure sentences promise log details (and name the file):
            // the path travels to each ViewModel by constructor injection (F15-ARCH-03).
            _traceLogPath = logPath;
            return logPath;
        }
        catch (Exception ex)
        {
            // Logging must never break plugin startup. The log path stays null, so the
            // failure sentences do not promise details that were never written.
            Trace.TraceWarning($"Registering the clash search trace log failed: {ex.Message}");
        }

        return _traceLogPath;
    }

    private static void CreateRibbon(UIControlledApplication application)
    {
        try
        {
            // Shared tab, per-plugin panel/button identity (round-15 F15-CON-04):
            // several template-based plugins in one Revit session must not collide
            // on one button id (which would silently show the first plugin's pane).
            var pluginName = typeof(PluginApplication).Assembly.GetName().Name ?? "Crystal.UI";
            var panel = application.CreateRibbonPanel("Crystal.UI", pluginName);

            var button = new PushButtonData(
                pluginName + ".ShowClashPane",
                "Clash\nsearch",
                typeof(PluginApplication).Assembly.Location,
                typeof(ShowClashPaneCommand).FullName)
            {
                ToolTip = "Open the clash search pane",
            };

            panel.AddItem(button);
        }
        catch (Exception ex)
        {
            Trace.TraceWarning($"Creating the clash ribbon failed: {ex.Message}");
        }
    }
}
