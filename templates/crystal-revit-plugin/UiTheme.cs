using Crystal.UI.Theming;

namespace CrystalRevitPlugin;

/// <summary>
/// The one <see cref="CrystalTheme"/> of the add-in: building a theme parses the tokens, the palette and
/// the control styles (hundreds of milliseconds on the UI thread), so the DockablePane and every window
/// merge this same instance into their own resources instead of creating a theme each.
/// Revit has no <c>System.Windows.Application</c> (<c>Application.Current</c> is null), so the theme
/// lives per view; <see cref="RevitThemeSync"/> keeps its Light/Dark variant in line with the Revit UI
/// theme through <see cref="ThemeManager"/>.
/// </summary>
internal static class UiTheme
{
    /// <summary>The Revit main window handle, captured by PluginApplication at startup:
    /// modeless windows set it as Owner so they stay above Revit.</summary>
    internal static IntPtr MainWindowHandle { get; set; }

    private static CrystalTheme? _shared;

    /// <summary>Gets the shared theme; created on first use, on the UI thread.</summary>
    public static CrystalTheme Shared => _shared ??= new CrystalTheme(ThemeManager.Theme);
}
