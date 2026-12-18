using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// Идентификаторы DockablePane. GUID сгенерирован шаблоном; не меняйте его
/// после релиза — Revit хранит по нему позицию панели между запусками.
/// </summary>
public static class PaneIds
{
    public static readonly Guid ClashPaneGuid = new("00000000-0000-0000-0000-000000000000");

    public static readonly DockablePaneId ClashPane = new(ClashPaneGuid);
}
