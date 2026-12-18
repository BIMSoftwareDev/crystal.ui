using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// Точка входа плагина. Регистрирует DockablePane и синхронизирует тему
/// Crystal.UI с темой интерфейса Revit.
/// </summary>
public sealed class PluginApplication : IExternalApplication
{
    public const string ClashPaneTitle = "Поиск коллизий";

    public Result OnStartup(UIControlledApplication application)
    {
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
        return Result.Succeeded;
    }

    private static void CreateRibbon(UIControlledApplication application)
    {
        try
        {
            var panel = application.CreateRibbonPanel("Crystal.UI");

            var button = new PushButtonData(
                "ShowClashPane",
                "Поиск\nколлизий",
                typeof(PluginApplication).Assembly.Location,
                typeof(ShowClashPaneCommand).FullName)
            {
                ToolTip = "Открыть панель поиска коллизий",
            };

            panel.AddItem(button);
        }
        catch (Exception)
        {
            // Панель ленты могла быть создана другим плагином пакета — панель DockablePane уже зарегистрирована.
        }
    }
}
