using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Crystal.UI.Theming;

namespace CrystalRevitPlugin;

/// <summary>
/// Держит тему Crystal.UI в соответствии с темой интерфейса Revit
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
        // CanvasTheme меняет только фон области черчения — на панели и окна он не влияет.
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
