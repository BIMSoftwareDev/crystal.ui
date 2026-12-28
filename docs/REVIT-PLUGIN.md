# Crystal.UI in Revit plugins

A practical guide: how to reference the library from a Revit plugin (2024/2025/2026/2027), where the theme
lives, how to follow the Revit theme, how to show long-running operations and remember window
positions. A ready-made scaffold is the `dotnet new crystal-revit-plugin` template, shipped as the
`BIMSoftwareDev.Crystal.UI.Templates` NuGet template package (the sources are in `templates/crystal-revit-plugin`).

## 1. Template

```powershell
# until the template package is published, install from a source checkout (or pack it first):
# dotnet pack templates\Crystal.UI.Templates.csproj -c Release -o artifacts
# dotnet new install .\artifacts\BIMSoftwareDev.Crystal.UI.Templates.<version>.nupkg
dotnet new install .\templates\crystal-revit-plugin
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck

# Revit 2024 instead of the .NET 10 default:
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck --revit2024

# Revit 2027 — the Revit API on .NET 10 (net10.0-windows, Nice3point.Revit.Api.* 2027.4.0):
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck --revit2027

# a Revit 2025.5 / 2026.5 point release on .NET 10 (same 2025/2026 API packages, net10.0-windows):
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck --net10
```

> **The template package is not on nuget.org yet** either: `dotnet new install BIMSoftwareDev.Crystal.UI.Templates`
> answers "package not found" until the fork publishes it. Install the template from the sources
> (`dotnet new install .\templates\crystal-revit-plugin`), from the `.nupkg` of the latest GitHub Release, or from
> the built package (`dotnet new install .\artifacts\BIMSoftwareDev.Crystal.UI.Templates.<version>.nupkg`).

**Prerequisites (round-13 F13-CON-06).** Windows (x64) plus the .NET SDK matching the variant:
the default / `--net10` / `--revit2027` variants target `net10.0-windows` with `LangVersion` 13,
so they need the **.NET 10 SDK**; `--net8` and `--revit2024` carry `LangVersion` 12.0 (round-19 F19-CON-04), so the
**.NET 8 SDK** compiler suffices for them;
`--revit2024` (`net48`) additionally needs the **.NET Framework 4.8 Developer Pack** targeting
pack installed. The repository `global.json` SDK pin does not travel into a generated project \u2014
install the SDK above on the build machine. CI runners mask all three gaps (current SDK and
targeting pack preinstalled), so a first-build failure on a clean machine is almost always
one of these.

The generated project references the library by its pinned NuGet version (`BIMSoftwareDev.Crystal.UI`);
CI checks that the version in `templates/crystal-revit-plugin/CrystalRevitPlugin.csproj` equals the
`<Version>` of `src/Crystal.UI/Crystal.UI.csproj`, so a release must bump both. Bumping the pin
alone never updates the copied template sources in your project \u2014 see
[Upgrading a generated plugin](#upgrading-a-generated-plugin) below.

`BIMSoftwareDev.Crystal.UI` is not on nuget.org yet either: download `BIMSoftwareDev.Crystal.UI.<version>.nupkg`
from the latest GitHub Release and drop it into the generated `LocalFeed/` folder next to the project
(the shipped `nuget.config` already lists that source), or build with `-p:CrystalUIProject=...`
pointing at a local Crystal.UI project.

The template creates: `PluginApplication` (IExternalApplication), `ClashPaneProvider` + `ClashPaneView`
(DockablePane), `RevitThemeSync` (theme ↔ Revit), `ClashPaneViewModel` + `ClashScanService`
(a long-running operation), `ClashResultsWindow` (a CrystalWindow with a grid window), `WindowPlacement`
(window position), the `.addin` manifest.

The default project targets .NET 10 Revit hosts (`net10.0-windows`, `Nice3point.Revit.Api.*` 2025.4.60
packages) — the 2025.5 / 2026.5 point releases run on .NET 10, so the default plugin binary
loads there. Revit 2027 runs on .NET 10 as well, but its supported build is the
`--revit2027` variant (`net10.0-windows`, `Nice3point.Revit.Api.*` 2027.4.0 — the Revit
API is .NET 10 there): the default compiles against the 2025.4.60 API surface, so this
guide does not claim it as the Revit 2027 build (round-18 F18-CON-01). The `--revit2027` build is build-checked in CI but not executed in a Revit host — its runtime paths are the consumer's Revit 2027 smoke test (round-19 F19-CON-02). `--net8` keeps the same
2025.4.60 API packages and targets `net8.0-windows` — a plugin for a Revit 2025 / 2026 host that
runs on .NET 8 (`--net10` states the default target explicitly); `--revit2024` generates the
Revit 2024 variant (`net48`, `Nice3point.Revit.Api.*` 2024.3.60). Flag precedence:
`--revit2027` > `--revit2024` > `--net8` > `--net10`. There is no `2025.5` / `2026.5` API
package on nuget.org yet, so the default and `--net10` variants compile against the `2025.4.60`
API surface. A plugin targets the runtime of its host: a `net8.0-windows` plugin binary does not
run inside a .NET 10 Revit, and vice versa — pick the variant that matches the host.

The library itself ships `net48`, `net8.0-windows` and `net10.0-windows` assets; NuGet picks the one that
matches the plugin's target framework, so the same `BIMSoftwareDev.Crystal.UI` package serves all of them.
The template variants all build in CI (default, `--net10`, `--net8`, `--revit2027` and `--revit2024` are generated and built by the smoke steps); the test suite runs on net48, net8.0-windows and net10.0-windows, and the pure template logic also runs on Linux (net8.0). The generated net48 plugin is build-checked but not executed in CI — its runtime paths are the consumer's Revit 2024 smoke test (round-15 F15-CON-06).

Crystal.UI is referenced either as the `BIMSoftwareDev.Crystal.UI` package from the corporate feed, or
as a `ProjectReference` to the sources via `-p:CrystalUIProject=...`.
The generated `nuget.config` deliberately has no `<clear />`, so a corporate feed configured once in
`%APPDATA%\\NuGet\\NuGet.Config` (or by IT policy) stays available to generated plugins; the template only
adds nuget.org and the local feed on top.

### Locked-down (offline) environments

On a locked-down network the shipped `nuget.config` can fail restore against an unreachable
nuget.org source (NU1301). Workable offline variant: keep the user-level corporate feed (no
`<clear />`), remove the nuget.org `<add>` from the generated project's `nuget.config`, and
point a folder feed at copies of the same packages (`BIMSoftwareDev.Crystal.UI` and the
`Nice3point.Revit.Api.*` packages for your variant):

```xml
<configuration>
  <packageSources>
    <!-- the corporate feed from user config stays reachable: no <clear /> -->
    <add key="LocalFeed" value="LocalFeed" />
  </packageSources>
</configuration>
```

Copy the `.nupkg` files into `LocalFeed/` (from a connected machine or your internal feed),
add `<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>` to the generated csproj
(the template does not set it), restore once (this generates `packages.lock.json`), commit the
lock file, and restore with `--locked-mode` afterwards. A pin change regenerates the lock on
the next plain restore.

**Template stub:** the generated `ClashScanService` returns five simulated pairs (prefixed
with your set names), ignores the tolerance and never reads the Revit model; the pane labels
completed results as simulated. Replace it with a real collect in the handler's phase 1 plus
pure computation in phase 2 before demoing results to anyone. Failures are traced to
`%LOCALAPPDATA%\<PluginAssemblyName>\clash-search.log` when logging started; the failure
message names the file.

## 2. A theme without a WPF Application

In an ordinary WPF application the theme goes into `App.xaml` (`Application.Resources`), and WPF turns on
implicit-style lookup by itself (`Application.HasImplicitStylesInResources` →
`FrameworkElement.ShouldLookupImplicitStyles`). A Revit plugin is not a WPF application:
`Application.Current == null`, and without the flag WPF takes `ThemeStyle` from `Themes/Generic.xaml`,
where `OverridesDefaultStyle` is not allowed, and the control fails during initialization.

The fix is to put a `CrystalTheme` into the resources of the control or window itself. Create one theme
per plugin, not one per window: constructing a `CrystalTheme` parses the tokens, the palette and the
control styles (tens of milliseconds on the UI thread on every leg — see [PERF.md](PERF.md) for the recorded numbers), so the DockablePane and every window should merge the same instance:

```csharp
internal static class UiTheme
{
    private static CrystalTheme? _shared;

    // new CrystalTheme(variant) also calls ThemeManager.SetTheme(variant); RevitThemeSync keeps
    // ThemeManager in line with the Revit UI theme, so the first use picks up Light, Dark or High Contrast.
    public static CrystalTheme Shared => _shared ??= new CrystalTheme(ThemeManager.Theme);

    internal static IntPtr MainWindowHandle { get; set; }
}
```

```csharp
internal ClashPaneView(
    Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? externalSearchRaiser,
    Action<ClashPaneViewModel>? pendingRemover,
    string? searchLogPath)
{
    _externalSearchRaiser = externalSearchRaiser;
    _pendingRemover = pendingRemover;
    _searchLogPath = searchLogPath;
    _viewModel = new ClashPaneViewModel(externalSearchRaiser, pendingRemover, searchLogPath);
    // Merged before the XAML is parsed, so StaticResource lookups inside InitializeComponent find it.
    Resources.MergedDictionaries.Add(UiTheme.Shared);
    InitializeComponent();
    DataContext = _viewModel;
    Loaded += OnLoaded;    // re-arms a fresh ViewModel after hide/show (see the template)
    Unloaded += OnUnloaded;
}
```

(The fields above are the view's injected delegates, passed by `ClashPaneProvider` from
`PluginApplication` — section 4. The parameterless constructor delegates nulls and exists only
for design-time/test hosting; the production path is this injected constructor.)

A `CrystalWindow` window is dressed the same way — `Resources.MergedDictionaries.Add(UiTheme.Shared);`
before `InitializeComponent()`. (Writing `<crystal:CrystalTheme />` directly in XAML also works, but each
such element is a separate full theme load.)

The WPF mechanics: the `FrameworkElement.Resources` setter calls `ResourceDictionary.AddOwner(this)`
→ with `HasImplicitStyles` it sets `ShouldLookupImplicitStyles = true` on that element,
then `TreeWalkHelper.InvalidateOnResourcesChange` walks the whole subtree.
`CrystalTheme` merges `Themes/Crystal.Defaults.xaml`, which holds the implicit styles (`x:Type` keys),
so the flag is set.

### Large windows on Revit 2024 (net48): the layered-window opt-out

A `CrystalWindow` is a layered window (`WindowStyle=None` + `AllowsTransparency=True` in the `Crystal.Window`
style) to get the rounded corners and the custom header. On net48 a layered window renders without the
hardware path, which is visible on a large DataGrid (the clash results window is 960×640). For such a
window the style can be overridden to a plain, non-layered window:

```xml
<crystal:CrystalWindow Style="{StaticResource Crystal.Window.Square}">
```

`Crystal.Window.Square` keeps the custom header (WindowChrome) without `AllowsTransparency`; the header stays
themed and the pin toggle keeps working — you only lose the rounded window corners and the window shadow.

## 3. Syncing the theme with Revit

Revit 2024+ exposes the UI theme: `UIThemeManager.CurrentTheme` (`UITheme.Light` / `UITheme.Dark`),
the events `UIControlledApplication.ThemeChanged` and `UIApplication.ThemeChanged`. Windows High Contrast
wins over the Revit theme: `SystemParameters.HighContrast` selects `CrystalThemeVariant.HighContrast`.
(`ThemeManager.GetSystemTheme()` sees only Windows and cannot answer for the Revit theme, so the
sync reads `UIThemeManager.CurrentTheme` itself.)

```csharp
internal static class RevitThemeSync
{
    // Attach is idempotent: a repeated Attach without Detach must not double-subscribe.
    private static bool _attached;

    public static void Attach(UIControlledApplication application)
    {
        if (_attached)
        {
            return;
        }

        _attached = true;
        ApplyFromRevit();
        application.ThemeChanged += OnThemeChanged;
        System.Windows.SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
    }

    public static void Detach(UIControlledApplication application)
    {
        if (!_attached)
        {
            return;
        }

        _attached = false;
        application.ThemeChanged -= OnThemeChanged;
        System.Windows.SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;
    }

    private static void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
    {
        // CanvasTheme changes only the drawing-area background — panes and windows are not affected.
        if (e.ThemeChangedType == ThemeType.UITheme)
            ApplyFromRevit();
    }

    private static void OnSystemParametersChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not null
            && e.PropertyName.IndexOf("HighContrast", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            ApplyFromRevit();
        }
    }

    private static void ApplyFromRevit()
    {
        var variant = System.Windows.SystemParameters.HighContrast
            ? CrystalThemeVariant.HighContrast
            : UIThemeManager.CurrentTheme == UITheme.Dark
                ? CrystalThemeVariant.Dark
                : CrystalThemeVariant.Light;

        if (ThemeManager.Theme != variant)
            ThemeManager.SetTheme(variant);
    }
}
```

`ThemeManager.SetTheme` (namespace `Crystal.UI.Theming`) updates every live `CrystalTheme`
(weak references) — the pane and open windows recolor without a restart.
`ThemeChangedEventArgs` lives in `Autodesk.Revit.UI.Events`, `ThemeType`/`UITheme` in `Autodesk.Revit.UI`.

## 4. DockablePane

```csharp
public sealed class ClashPaneProvider : IDockablePaneProvider
{
    private readonly Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? _externalSearchRaiser;
    private readonly Action<ClashPaneViewModel>? _pendingRemover;
    private readonly string? _searchLogPath;

    internal ClashPaneProvider(
        Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? externalSearchRaiser,
        Action<ClashPaneViewModel>? pendingRemover,
        string? searchLogPath)
    {
        _externalSearchRaiser = externalSearchRaiser;
        _pendingRemover = pendingRemover;
        _searchLogPath = searchLogPath;
    }

    public void SetupDockablePane(DockablePaneProviderData data)
    {
        data.FrameworkElement = new ClashPaneView(_externalSearchRaiser, _pendingRemover, _searchLogPath);
        data.InitialState = new DockablePaneState
        {
            DockPosition = DockPosition.Right,
            MinimumWidth = 360,
            MinimumHeight = 480,
        };
        data.VisibleByDefault = true;
    }
}
```

Registration — in `IExternalApplication.OnStartup(UIControlledApplication)`, after the search
handler is created and its event forced alive:

```csharp
application.RegisterDockablePane(
    PaneIds.ClashPane,
    ClashPaneTitle,
    new ClashPaneProvider(
        (vm, input) => searchHandler.TryRaiseFor(vm, input),
        searchHandler.RemovePending,
        searchLogPath));
```

The delegates and the log path are constructor-injected: the parameterless provider/view
constructors delegate nulls and are design-time/test conveniences only — a pane built through
them runs searches on the direct path, outside the ExternalEvent/API context the template
exists to provide.

`DockablePaneId` is `new DockablePaneId(guid)`; the GUID is generated once (the template generates it).
Showing the pane from a command: `commandData.Application.GetDockablePane(PaneIds.ClashPane)`
→ `if (!pane.IsShown()) pane.Show();` (`IsShown` is a method, not a property). Revit calls `SetupDockablePane`
on the UI thread at the first show.

On unload the pane tears down dead-first (`ClashPaneViewModel.Teardown`); on the next show it
re-arms a fresh ViewModel that inherits the previous sets, tolerance, status and results
(`RestoreStateFrom`) instead of resetting to defaults.

## 5. A long-running operation: Snackbar + progress

`CrystalWindow.ShowSnackbar(...)` is available on a window only; inside a `UserControl` (a pane) there is
`controls:Snackbar`, to which the ViewModel's `SnackbarMessageQueue` is handed:

```csharp
public SnackbarMessageQueue MessageQueue { get; } = new(TimeSpan.FromSeconds(4));

MessageQueue.Enqueue("Checking the model…", SnackbarKind.Loading);   // stays until DismissCurrent
...
MessageQueue.DismissCurrent();
var completeStatus = $"Clash search complete: {found!.Count.ToString(CultureInfo.CurrentCulture)} {(found.Count == 1 ? "clash" : "clashes")}";
MessageQueue.Enqueue(completeStatus + " (simulated results).", SnackbarKind.Success);
```

`SnackbarKind.Loading` is indefinite (`Duration = Infinite`), so it is closed by hand
(`DismissCurrent()`), and the `catch` block uses `SnackbarKind.Error` / `Warning`.
Keep the pure computation (no Revit API calls) inside the service you await: offload it with
`Task.Run` there — and only for pure computation on snapshots you already read: the awaited service owns the thread switch and reports through
`IProgress<double>` marshaled back to the UI thread), while the ViewModel awaits the service
directly. Cancellation flows through a `CancellationTokenSource` and a "Cancel" button. Never `Task.Run` a Revit API call or a UI-object touch: those stay on the Revit UI thread (API calls only inside an `ExternalEvent` handler, next subsection), whatever the thread pool makes tempting. Revit API work itself belongs in an `ExternalEvent` handler — next subsection.

```xml
<controls:Snackbar MessageQueue="{Binding MessageQueue}"
                   Placement="BottomCenter"
                   Margin="12" />
```

### Calling the Revit API from a modeless window

A DockablePane and a modeless window live outside an API event: their handlers run on the Revit UI
thread, but **not** in an API context — `FilteredElementCollector`, transactions and every other Revit
API call throw there, and `Task.Run` makes it worse (wrong thread, no context). The way in is
`ExternalEvent`: a handler created once with `ExternalEvent.Create(handler)`, raised with `Raise()`,
and executed by Revit on the UI thread inside an API context. The template ships one
(`ClashSearchHandler.cs`); its shape:

```csharp
internal sealed class ClashSearchHandler : IExternalEventHandler
{
    private sealed class PendingRaise(ClashPaneViewModel viewModel, ClashScanInput input)
    {
        internal ClashPaneViewModel ViewModel { get; } = viewModel;
        internal ClashScanInput Input { get; } = input;
    }

    // Enqueue->Raise stays atomic under the queue lock (slice 12-A): a denied raise rolls
    // back only its own entry, and FIFO hands the accepted raise to the caller that queued
    // it — never to a later ViewModel. The validated click-time input rides with the entry;
    // Execute never re-reads live ViewModel fields.
    private readonly RaiseQueue<PendingRaise, ClashPaneViewModel> _pending = new(raise => raise.ViewModel);
    private readonly Dispatcher _dispatcher;

    internal ClashSearchHandler()
    {
        // Captured on the creating thread — PluginApplication.OnStartup (the Revit UI
        // thread) calls InitializeSearchHandler() before any use. A dispatcher-less
        // thread is a programming error, never "already on the UI thread".
        _dispatcher = Dispatcher.FromThread(Thread.CurrentThread)
            ?? throw new InvalidOperationException("ClashSearchHandler must be created on the Revit UI thread (Dispatcher.FromThread returned null); create it from PluginApplication.OnStartup.");
    }
    private ExternalEvent? _event;

    private readonly object _eventLock = new();

    private bool _disposed; // Volatile.Read/Write only - a volatile modifier adds CS0420 on the by-ref call (F17-CON-07)

    public ExternalEvent Event
    {
        get
        {
            if (Volatile.Read(ref _disposed))
            {
                throw new InvalidOperationException("ClashSearchHandler is disposed (the plugin stopped); its ExternalEvent no longer exists.");
            }

            lock (_eventLock)
            {
                // Re-check inside the lock: DisposeEvent may have won the race between
                // the outer check and the lock acquisition.
                if (Volatile.Read(ref _disposed))
                {
                    throw new InvalidOperationException("ClashSearchHandler is disposed (the plugin stopped); its ExternalEvent no longer exists.");
                }

                return _event ??= ExternalEvent.Create(this);
            }
        }
    }

    internal void DisposeEvent()
    {
        Volatile.Write(ref _disposed, true);
        ExternalEvent? created;
        lock (_eventLock)
        {
            created = _event;
            _event = null;
        }

        created?.Dispose();   // the template wraps this in try/catch + Trace
    }

    public string GetName() => "Crystal.UI clash search";

    internal RaiseOutcome TryRaiseFor(ClashPaneViewModel viewModel, ClashScanInput input)
    {
        var raise = new PendingRaise(viewModel, input);

        // Add + Raise are atomic under the queue lock (round-12 F12-CON-05): a concurrent
        // raise can no longer interleave between the add and the Raise() call, so the raise
        // Revit accepts always corresponds to the entry at the head of the FIFO. A denied or
        // faulted raise rolls back exactly its own entry inside the same lock acquisition.
        try
        {
            return _pending.AddAndRaise(raise, () => Event.Raise() == ExternalEventRequest.Accepted)
                ? RaiseOutcome.Accepted
                : RaiseOutcome.Denied;
        }
        catch (Exception ex)
        {
            var outcome = RaiseFailureClassifier.Classify(ex);
            if (outcome == RaiseOutcome.Unavailable)
            {
                Trace.TraceWarning($"The clash search handler is not available: {ex.Message}");
            }
            else
            {
                Trace.TraceError(ex.ToString());
            }

            return outcome;
        }
    }

    // + RemovePending(viewModel) / ClearPending() for pane teardown — see the template.
}

```

Created once in `PluginApplication.OnStartup`: the instance handler is created there first via `InitializeSearchHandler()` (the Revit UI thread — the handler captures its `Dispatcher`), then `SearchHandler.Event` is forced so the event stays alive for the session.
From the pane, the button only registers itself and raises. The ViewModel marks itself busy **before**
raising, so a second click cannot queue a concurrent search, and clears busy when Revit denies the
raise; the direct run happens only when there is no Revit at all (`ExternalSearchRaiser is null` —
tests, design time):

```csharp
if (IsBusy)
{
    Status = "A clash search is already running.";
    MessageQueue.Enqueue("A clash search is already running — wait for it to finish or cancel it first.", SnackbarKind.Warning);
    return;
}

if (!TryValidateInput())
{
    return;
}

if (ExternalSearchRaiser is { } raiser)
{
    // Snapshot the validated input at click time, not when the handler eventually
    // runs: edits made while the raise sits in the Revit queue must not change (or
    // silently un-validate) the search the user asked for (round-12 F12-CON-02).
    ClashScanInput input;
    try
    {
        input = CaptureInput();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Trace.TraceError(ex.ToString());
        Status = "Clash search failed — no results were updated.";
        MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
        return;
    }

    _cancelRequested = false;

    // Busy from the moment of the raise: the handler runs later, and a second click
    // in between must not queue a second concurrent search.
    IsBusy = true;
    RaiseOutcome outcome;
    try
    {
        outcome = raiser(this, input);
    }
    catch (Exception ex)
    {
        outcome = RaiseFailureClassifier.Classify(ex);
        System.Diagnostics.Trace.TraceWarning($"The clash search raise faulted ({outcome}): {ex.Message}");
    }

    if (outcome != RaiseOutcome.Accepted)
    {
        IsBusy = false;
        if (outcome == RaiseOutcome.Unavailable)
        {
            Status = "The clash search handler is not available (the plugin may have stopped).";
            MessageQueue.Enqueue("The clash search handler is not available (the plugin may have stopped). Restart the plugin in Revit, then run the search again.", SnackbarKind.Error);
        }
        else if (outcome == RaiseOutcome.Faulted)
        {
            Status = "Clash search failed — no results were updated.";
            MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
        }
        else
        {
            // Denied (an event is already pending): say so instead of running outside
            // the API context on a direct fallback.
            Status = "Revit is busy right now.";
            MessageQueue.Enqueue("Revit is busy right now \u2014 try the search again in a moment.", SnackbarKind.Warning);
        }
    }

    return;
}
await ExecuteSearchAsync(CaptureInput()); // outside Revit only (tests, design time)
```

**The two-phase pattern.** The handler never commits a transaction around fire-and-forget async
work — the continuation runs after the commit, off the Revit UI thread, where Revit API calls throw.
Phase 1 (in the handler, synchronous, API context) collects an immutable snapshot: reads
(`FilteredElementCollector`, element properties) need no transaction, and a collecting step that
writes scopes its own transaction inside phase 1. Phase 2 computes asynchronously on the snapshot
and touches no Revit API. If phase 2 produces model writes, raise the event again and apply them in
phase 3, whose handler opens its own transaction around the synchronous mutation. An `ExternalEvent`
does **not** start a transaction for you (that belongs to `IExternalCommand`); writes without
`Transaction.Start()` throw "no active transaction". Pure computation between API calls may go to
`Task.Run` (on the immutable snapshots read in phase 1); every API call stays on the Revit
UI thread inside an event handler, and `Task.Run` must never call the Revit API or touch
UI objects — a background thread has no API context and no dispatcher affinity.
Ownership: set a modeless window's `Owner` to the Revit main window handle so it stays above Revit
and closes with it — the template keeps the handle from `OnStartup`
(`UiTheme.MainWindowHandle`) and sets it when the results window is created:

```csharp
new System.Windows.Interop.WindowInteropHelper(window).Owner = UiTheme.MainWindowHandle;
window.Show();
```

A modal dialog needs an owner too: Revit has no `Application.Current`, so set `CrystalDialogs.DefaultOwnerHandle = application.MainWindowHandle;` in `OnStartup` (cleared in `OnShutdown`; the template keeps it in `PluginApplication`) — without it a modal `CrystalDialog` opens ownerless and can hide behind the Revit window instead of centring over it.

**Dialogs from the pane.** The pane hosts a `DialogHost` (`Identifier="ClashSearch"` in the
template's `ClashPaneView.xaml`), so pane code can await the async dialogs on the Revit UI thread:

```csharp
await DialogHost.Show(new TextBlock { Text = "No clashes found." }, "ClashSearch");
```

A modal dialog and an `ExternalEvent` handler must never mix: never show a dialog from inside
`Execute` (the handler runs inside Revit's modal API loop). Show dialogs from pane/window code,
and raise events from there.

`Idling` is the lighter alternative for periodic polls ("do a little work when Revit is idle"); for a
user-triggered operation, `ExternalEvent` is the recipe.

### Busy state, observed launches and the dispatcher hop

While a search runs, the pane inputs are disabled (`ClashPaneViewModel.CanEditInputs`, bound in
`ClashPaneView.xaml`); the busy flag is released on every completion path, including a pane
closed without a dispatcher. Launches go through the observed helper (`RunScanObservedAsync` in
`ClashPaneViewModel.cs`): a faulted launch is reported through the same status/snackbar outcomes
instead of vanishing as an unobserved task exception. Phase-2 completion and faults marshal back
through the view model's own dispatcher (`_uiDispatcher`, captured in the `ClashPaneViewModel`
constructor), never through an ambient `Application.Current` lookup, so a modeless pane without
a WPF Application still updates its ViewModel on the right thread; the handler's
construction-time dispatcher serves only `AbortOnUiThreadAsync`.

## 6. Window position between runs

`WindowPlacement.For("ClashResultsWindow")` writes json to
`%LOCALAPPDATA%\<ProjectName>\window-state.json`:

```csharp
var placement = WindowPlacement.For("ClashResultsWindow");
placement.Restore(this);   // before Show — verifies the window is not off screen
placement.Track(this);     // on Closing — Left/Top/Width/Height (+ Maximized, via RestoreBounds)
```

It works with `CrystalWindow` and with a plain `System.Windows.Window`.

## 7. Packaging the plugin

A Revit plugin is a folder, not a single executable: the add-in DLL, `Crystal.UI.dll`, the satellite
resources and, when used, the icon and font resources go together.

- The `.addin` manifest (`<Name>.addin`) lists `<Assembly>` pointing at the DLL; copy it into
  `%APPDATA%\Autodesk\Revit\Addins\<year>\` (or the machine-wide `%PROGRAMDATA%` folder).
- `CopyLocalLockFileAssemblies` is `true` in the template: the Revit API packages are reference-only
  (`PrivateAssets="all"`) and are never copied, while `Crystal.UI.dll` and its satellite resources are copied
  next to the add-in — so they are deployed with the plugin folder.
- The Crystal.UI package brings `Crystal.UI.dll` (English is the neutral resource), the embedded
  `Icons.json` (~2.9 MB) and fonts (~1 MB); each of the 20 satellite languages adds a ~6 KB folder under
  `ru/`, `de/`, … — `Crystal.UI.dll` alone is ~5.6 MB; plan for ~6 MB per plugin folder.
- If that is too heavy, build a private copy of the library with a smaller icon set:
  `python tools/trim_icons.py --subset Search,X,AlertTriangle --out Icons.subset.json` writes a trimmed `Icons.json`
  with only the named icons, then
  `dotnet pack src/Crystal.UI/Crystal.UI.csproj -p:CrystalUI_IconsJson=<path to Icons.subset.json>` embeds that
  file instead of the full set (`CrystalUI_IconsJson` is the MSBuild property; the shared repository keeps the
  full set — the CI `--check` expects it). Icons outside the subset stay in `PackIconKind` but render nothing.
- Register the DockablePane with a stable GUID (the template generates one) and keep it across versions;
  Revit has no API to unregister a pane — there is
  no exit-handler unregistration; the registration lives and dies with the plugin deployment.
- The window positions live in `%LOCALAPPDATA%\<ProjectName>\window-state.json` (the template);
  the folder is per user and needs no admin rights.

## Upgrading a generated plugin

The template ships as **copied source files** in the generated project. Bumping the
`BIMSoftwareDev.Crystal.UI` package pin therefore updates only the library \u2014 it never
replaces the copied ViewModel, handler, pane view or results window in an already-generated
project. A project generated at 1.19.x still contains the pre-1.20 template defects
(duplicate-raise abort, live-field snapshot taken when the handler eventually runs,
cancel-after-compute resurrection, off-thread fault paths) until its sources are ported;
"nothing to migrate" in a release note means the *library API* needs no migration, not that
the copied template updated itself.

Port procedure (each release's template changes are mechanical diffs; the 1.20 shape is
spelled out in step 3, later fixes are named there and in the release notes):

1. Regenerate your **effective variant** from the current template into a scratch
   folder, reusing the **same `-n` project name** as your existing project (the template
   replaces the source name throughout, so a different name floods the diff with
   namespace noise; regenerated GUIDs always differ — that is expected diff noise, and
   step 2 keeps your own pane GUID and manifest `ClientId`):
   `dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck-next --net8`
   (adjust the flag to your variant). Read the effective variant from your existing
   project's csproj (`TargetFramework` / `RevitApiVersion`) and choose the flag that
   reproduces it — do **not** assume "same flags" means "no flags": the no-flag default
   flipped from `net8.0-windows` to `net10.0-windows` in 1.19.0, so a pre-1.19 project
   generated with no flags needs `--net8` now to stay a Revit 2025/2026 (.NET 8) plugin.
2. Diff the template files against your project. The files that carry template behavior are
   `ClashPaneViewModel.cs`, `ClashPaneView.xaml` / `.xaml.cs`,
   `ClashResultsWindow.xaml` / `.xaml.cs`, `ClashPaneProvider.cs`,
   `ShowClashPaneCommand.cs`, `PaneIds.cs`, `ClashSearchHandler.cs`,
   `PendingRaiseQueue.cs`, `RaiseOutcome.cs`, `PluginApplication.cs`,
   `ClashScanService.cs`, `ToleranceValidation.cs`, `ClashCsvExport.cs`,
   `NetFrameworkShims.cs` (net48 variant only — it does not exist in net8/net10
   outputs), `RevitThemeSync.cs`, `UiTheme.cs`, `WindowPlacement.cs`, the `*.addin`
   manifests, the generated `README.md` (which carries the current prerequisites)
   and the csproj.
   Keep your own edits: the pane GUID and manifest `ClientId`, the `.addin` assembly name,
   your `LocalFeed`/`nuget.config` wiring and your real collect/compute code in
   `ClashScanService` (and its phase-1 home in the handler for real plugins).
3. Port deliberately. For 1.20 the recipe is: `PendingRaise` carries the validated
   click-time `ClashScanInput`; the handler enqueues and raises atomically
   (`RaiseQueue.AddAndRaise(entry, () => Event.Raise() == ExternalEventRequest.Accepted)`);
   phase 2 is single-flight (`Interlocked` gate, duplicates ignored); the pane's
   `Teardown()` runs dead-first on unload, and `PluginApplication` wires each ViewModel
   through constructor-injected delegates (`ClashPaneProvider` → `ClashPaneView` →
   `ClashPaneViewModel`: the search raiser, the pending-remover and the search log path;
   the parameterless constructors delegate nulls and are design-time/test conveniences
   only). Later template fixes follow the same diff-and-port shapes; the CHANGELOG and
   MIGRATION name the seams each version touches — notably 1.28 (the handler's disposed
   double-check in the `Event` getter plus `DisposeEvent`), 1.29 (token/text updates),
   1.31.0 (`TryRaiseFor` returns `RaiseOutcome`; handler statics became constructor
   injection — port `PluginApplication.cs`, `ClashPaneProvider.cs`,
   `ClashPaneView.xaml.cs` and the ViewModel wiring together), and 1.34.0 (the search
   handler became a per-plugin instance built by `PluginApplication.InitializeSearchHandler`
   in `PluginApplication.cs`; `ClashPaneViewModel` gained the optional
   `ClashScanService? service = null` constructor parameter and the first-sentence Status
   strings — and note the library behavior a ported plugin now hits: `CrystalTheme` setters
   and `ThemeManager.SetTheme` throw when called off the owning dispatcher).
4. Rebuild, then smoke the result in Revit: open/hide/show the pane, run a search, cancel
   one, resolve the ExternalEvent queue, and check the theme follows Revit.

## Localizing the template

The shipped template's own pane/window text is English-only by documented decision (round-12
F12-I18N-01, reaffirmed 2026-12-27 for 1.34.0 — the localization scaffold stays deferred until
the first localized consumer or 2.0): the library underneath localizes fully, but the template
sentences ship as literals so the generated plugin builds with zero extra setup. To ship a
localized plugin:

1. Extract the template sentences into your own resources: add `Strings.resx` (and a satellite
   such as `Strings.de.resx`) to the generated project, expose them through a resx designer class
   (`Strings.ClashSearch`, ...), bind XAML with `{x:Static}` against that class, and route
   ViewModel sentences through a `ResourceManager` helper keyed by `CurrentUICulture`:

   ```csharp
   private static readonly ResourceManager Strings =
       new("YourPlugin.Strings", typeof(ClashPaneViewModel).Assembly);

   private static string L(string key) => Strings.GetString(key, CultureInfo.CurrentUICulture) ?? key;
   ```

2. Keep the tolerance box invariant (round-12 F12-I18N-02): it parses and displays with
   `CultureInfo.InvariantCulture` by design, so a search never silently runs with a different
   tolerance than the one shown. If your users type comma decimals, accept both separators
   explicitly at the parse site and reformat the displayed value — never parse with the ambient
   culture and hope. Set names are captured trimmed and Unicode-normalized (FormC) and
matched exactly on that normalized form (round-15 F15-CON-10).
3. Select plural forms per culture: the shipped completion sentence uses the binary English
   `clash`/`clashes` rule. Russian/Polish/Arabic need the CLDR category (one/few/many/other) —
   e.g. for Russian, `count % 10 == 1 && count % 100 != 11` is "one", `count % 10` in 2..4 with
   `count % 100` outside 12..14 is "few", everything else is "many"; give each form its own
   resource key and select by that rule in your `L` caller.

The progress percentage in the pane status is already culture-correct (`P0` formatting, so
tr-TR renders `%42`); no localization work is needed there.
