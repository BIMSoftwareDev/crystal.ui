# Crystal.UI в Revit-плагинах

Практический гайд: как подключить библиотеку в плагине Revit (2024/2025), где живёт тема,
как следовать за темой Revit, как показывать долгие операции и запоминать положение окон.
Готовый каркас — шаблон `dotnet new crystal-revit-plugin` (папка `templates/crystal-revit-plugin`).

## 1. Шаблон

```powershell
dotnet new install .\templates\crystal-revit-plugin
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck
```

Шаблон создаёт: `PluginApplication` (IExternalApplication), `ClashPaneProvider` + `ClashPaneView`
(DockablePane), `RevitThemeSync` (тема ↔ Revit), `ClashPaneViewModel` + `ClashScanService`
(долгая операция), `ClashResultsWindow` (CrystalWindow c окном-таблицей), `WindowPlacement`
(позиция окна), `.addin`-манифест.

Проект по умолчанию: Revit 2025 (`net8.0-windows`, пакеты `Nice3point.Revit.Api.*` 2025.4.60).
Для Revit 2024 поменяйте `<TargetFramework>net48</TargetFramework>` и версию пакетов на `2024.3.60`.

Crystal.UI подключается либо пакетом `BIMSoftwareDev.Crystal.UI` из корпоративного фида, либо
`ProjectReference` на исходники через `-p:CrystalUIProject=...`.

## 2. Тема без WPF Application

В обычном WPF-приложении тема кладётся в `App.xaml` (`Application.Resources`), и WPF сам
включает поиск implicit-стилей (`Application.HasImplicitStylesInResources` →
`FrameworkElement.ShouldLookupImplicitStyles`). Плагин Revit — не WPF-приложение:
`Application.Current == null`, а без флага WPF берёт `ThemeStyle` из `Themes/Generic.xaml`,
где `OverridesDefaultStyle` запрещён, и контрол падает при инициализации.

Решение — положить `<crystal:CrystalTheme />` в ресурсы самого контрола/окна:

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

Механика WPF: `FrameworkElement.Resources` setter вызывает `ResourceDictionary.AddOwner(this)`
→ при `HasImplicitStyles` ставит `ShouldLookupImplicitStyles = true` этому элементу,
дальше `TreeWalkHelper.InvalidateOnResourcesChange` — по всему поддереву.
`CrystalTheme` сливает `Themes/Crystal.Defaults.xaml`, где есть implicit-стили (`x:Type`-ключи),
поэтому флаг взводится.

Окно `CrystalWindow` оформляется так же — `CrystalTheme` в `<controls:CrystalWindow.Resources>`.

## 3. Синхронизация темы с Revit

Revit 2024+ отдаёт тему интерфейса: `UIThemeManager.CurrentTheme` (`UITheme.Light` / `UITheme.Dark`),
события `UIControlledApplication.ThemeChanged` и `UIApplication.ThemeChanged`.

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
        // CanvasTheme меняет только фон области черчения — интерфейс живёт по UITheme.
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

`ThemeManager.SetTheme` (namespace `Crystal.UI.Theming`) обновляет все живые `CrystalTheme`
(слабые ссылки) — панель и открытые окна перекрашиваются без перезапуска.
`ThemeChangedEventArgs` лежит в `Autodesk.Revit.UI.Events`, `ThemeType`/`UITheme` — в `Autodesk.Revit.UI`.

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

Регистрация — в `IExternalApplication.OnStartup(UIControlledApplication)`:

```csharp
application.RegisterDockablePane(PaneIds.ClashPane, "Поиск коллизий", new ClashPaneProvider());
```

`DockablePaneId` — `new DockablePaneId(guid)`; GUID задаётся один раз (шаблон его генерирует).
Показать панель из команды: `commandData.Application.GetDockablePane(PaneIds.ClashPane)`
→ `if (!pane.IsShown()) pane.Show();` (`IsShown` — метод, не свойство). `SetupDockablePane` Revit вызывает на UI-потоке при первом показе.

## 5. Долгая операция: Snackbar + прогресс

`CrystalWindow.ShowSnackbar(...)` доступен только окну; внутри `UserControl` (панель) есть
`controls:Snackbar`, которому дают `SnackbarMessageQueue` из ViewModel:

```csharp
public SnackbarMessageQueue MessageQueue { get; } = new(TimeSpan.FromSeconds(4));

MessageQueue.Enqueue("Проверка модели…", SnackbarKind.Loading);   // держится до DismissCurrent
...
MessageQueue.DismissCurrent();
MessageQueue.Enqueue($"Проверка завершена: {found.Count} коллизий", SnackbarKind.Success);
```

`SnackbarKind.Loading` — бессрочный (`Duration = Infinite`), поэтому его закрывают вручную
(`DismissCurrent()`), а в `catch` ставят `SnackbarKind.Error` / `Warning`.
Тяжёлую часть — в `Task.Run` + `IProgress<double>` для `ProgressBar` (менять значение — на UI-потоке),
отмена — `CancellationTokenSource` и кнопка «Отмена».

```xml
<controls:Snackbar MessageQueue="{Binding MessageQueue}"
                   Placement="BottomCenter"
                   Margin="12" />
```

## 6. Положение окна между запусками

`WindowPlacement.For("ClashResultsWindow")` пишет json в
`%LOCALAPPDATA%\CrystalRevitPlugin\window-state.json`:

```csharp
var placement = WindowPlacement.For("ClashResultsWindow");
placement.Restore(this);   // до Show — проверяет, что окно не за пределами экрана
placement.Track(this);     // на Closing — Left/Top/Width/Height (+ Maximized, через RestoreBounds)
```

Работает и с `CrystalWindow`, и с обычным `System.Windows.Window`.
