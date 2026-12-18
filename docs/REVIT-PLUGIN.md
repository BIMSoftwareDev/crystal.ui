# Crystal.UI in Revit plugins

A practical guide: how to reference the library from a Revit plugin (2024/2025), where the theme
lives, how to follow the Revit theme, how to show long-running operations and remember window
positions. A ready-made scaffold is the `dotnet new crystal-revit-plugin` template
(the `templates/crystal-revit-plugin` folder).

## 1. Template

```powershell
dotnet new install .\templates\crystal-revit-plugin
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck
```

The template creates: `PluginApplication` (IExternalApplication), `ClashPaneProvider` + `ClashPaneView`
(DockablePane), `RevitThemeSync` (theme ↔ Revit), `ClashPaneViewModel` + `ClashScanService`
(a long-running operation), `ClashResultsWindow` (a CrystalWindow with a grid window), `WindowPlacement`
(window position), the `.addin` manifest.

The default project targets Revit 2025 (`net8.0-windows`, `Nice3point.Revit.Api.*` 2025.4.60 packages).
For Revit 2024 change `<TargetFramework>net48</TargetFramework>` and the package version to `2024.3.60`.

Crystal.UI is referenced either as the `BIMSoftwareDev.Crystal.UI` package from the corporate feed, or
as a `ProjectReference` to the sources via `-p:CrystalUIProject=...`.

## 2. A theme without a WPF Application

In an ordinary WPF application the theme goes into `App.xaml` (`Application.Resources`), and WPF turns on
implicit-style lookup by itself (`Application.HasImplicitStylesInResources` →
`FrameworkElement.ShouldLookupImplicitStyles`). A Revit plugin is not a WPF application:
`Application.Current == null`, and without the flag WPF takes `ThemeStyle` from `Themes/Generic.xaml`,
where `OverridesDefaultStyle` is not allowed, and the control fails during initialization.

The fix is to put `<crystal:CrystalTheme />` into the resources of the control or window itself:

```xml
<UserControl x:Class="ClashCheck.ClashPaneView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:crystal="http://schemas.crystalui.dev/xaml">

    <UserControl.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <crystal:CrystalTheme />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </UserControl.Resources>
    ...
</UserControl>
```

The WPF mechanics: the `FrameworkElement.Resources` setter calls `ResourceDictionary.AddOwner(this)`
→ with `HasImplicitStyles` it sets `ShouldLookupImplicitStyles = true` on that element,
then `TreeWalkHelper.InvalidateOnResourcesChange` walks the whole subtree.
`CrystalTheme` merges `Themes/Crystal.Defaults.xaml`, which holds the implicit styles (`x:Type` keys),
so the flag is set.

A `CrystalWindow` window is dressed the same way — `CrystalTheme` in `<controls:CrystalWindow.Resources>`.

## 3. Syncing the theme with Revit

Revit 2024+ exposes the UI theme: `UIThemeManager.CurrentTheme` (`UITheme.Light` / `UITheme.Dark`),
the events `UIControlledApplication.ThemeChanged` and `UIApplication.ThemeChanged`.

```csharp
internal static class RevitThemeSync
{
    public static void Attach(UIControlledApplication application)
    {
        ApplyFromRevit();
        application.ThemeChanged += OnThemeChanged;
    }

    public static void Detach(UIControlledApplication application)
        => application.ThemeChanged -= OnThemeChanged;

    private static void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
    {
        // CanvasTheme only changes the background of the drawing area — the UI follows UITheme.
        if (e.ThemeChangedType == ThemeType.UITheme)
            ApplyFromRevit();
    }

    private static void ApplyFromRevit()
    {
        var variant = UIThemeManager.CurrentTheme == UITheme.Dark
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
```

Registration — in `IExternalApplication.OnStartup(UIControlledApplication)`:

```csharp
application.RegisterDockablePane(PaneIds.ClashPane, "Clash detection", new ClashPaneProvider());
```

`DockablePaneId` is `new DockablePaneId(guid)`; the GUID is generated once (the template generates it).
Showing the pane from a command: `commandData.Application.GetDockablePane(PaneIds.ClashPane)`
→ `if (!pane.IsShown()) pane.Show();` (`IsShown` is a method, not a property). Revit calls `SetupDockablePane`
on the UI thread at the first show.

## 5. A long-running operation: Snackbar + progress

`CrystalWindow.ShowSnackbar(...)` is available on a window only; inside a `UserControl` (a pane) there is
`controls:Snackbar`, to which the ViewModel's `SnackbarMessageQueue` is handed:

```csharp
public SnackbarMessageQueue MessageQueue { get; } = new(TimeSpan.FromSeconds(4));

MessageQueue.Enqueue("Checking the model…", SnackbarKind.Loading);   // stays until DismissCurrent
...
MessageQueue.DismissCurrent();
MessageQueue.Enqueue($"Check completed: {found.Count} clashes", SnackbarKind.Success);
```

`SnackbarKind.Loading` is indefinite (`Duration = Infinite`), so it is closed by hand
(`DismissCurrent()`), and the `catch` block uses `SnackbarKind.Error` / `Warning`.
Keep the heavy part in `Task.Run` + `IProgress<double>` for the `ProgressBar` (update the value on
the UI thread), and cancellation via a `CancellationTokenSource` and a "Cancel" button.

```xml
<controls:Snackbar MessageQueue="{Binding MessageQueue}"
                   Placement="BottomCenter"
                   Margin="12" />
```

## 6. Window position between runs

`WindowPlacement.For("ClashResultsWindow")` writes json to
`%LOCALAPPDATA%\CrystalRevitPlugin\window-state.json`:

```csharp
var placement = WindowPlacement.For("ClashResultsWindow");
placement.Restore(this);   // before Show — verifies the window is not off screen
placement.Track(this);     // on Closing — Left/Top/Width/Height (+ Maximized, via RestoreBounds)
```

It works with `CrystalWindow` and with a plain `System.Windows.Window`.
