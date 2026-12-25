using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Crystal.UI.Theming;

namespace CrystalRevitPlugin;

/// <summary>
/// Keeps the Crystal.UI theme in line with the Revit UI theme
/// (<see cref="UIThemeManager.CurrentTheme"/>) and with the Windows High Contrast setting,
/// which can change without a Revit theme change.
/// </summary>
internal static class RevitThemeSync
{
    // Attach is idempotent (round-14 F14-CON-04): a repeated Attach without Detach must
    // not double-subscribe either event.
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
