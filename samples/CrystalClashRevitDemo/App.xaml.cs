using System.Globalization;
using System.Windows;

namespace CrystalClashRevitDemo;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Round-20 F20-I18N-02: the sample is English-only by recorded decision, so
        // the UI culture is pinned before the startup window is created (the same
        // recipe docs/LOCALIZATION.md gives consumers).
        var enUs = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentUICulture = enUs;
        CultureInfo.CurrentCulture = enUs;
        CultureInfo.CurrentUICulture = enUs;
        base.OnStartup(e);
    }
}
