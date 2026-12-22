using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Crystal.UI.Theming;

namespace CrystalRevitPlugin;

/// <summary>
/// Keeps the Crystal.UI theme in line with the Revit UI theme
/// (<see cref="UIThemeManager.CurrentTheme"/>).
/// </summary>
internal static class RevitThemeSync
{
    public static void Attach(UIControlledApplication application)
    {
        ApplyFromRevit();
        application.ThemeChanged += OnThemeChanged;
    }

    public static void Detach(UIControlledApplication application)
    {
        application.ThemeChanged -= OnThemeChanged;
    }

    private static void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
    {
        // CanvasTheme changes only the drawing-area background — panes and windows are not affected.
        if (e.ThemeChangedType == ThemeType.UITheme)
            ApplyFromRevit();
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
