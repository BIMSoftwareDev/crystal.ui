# CrystalRevitPlugin — шаблон Revit-плагина на Crystal.UI

`dotnet new crystal-revit-plugin` создаёт каркас Revit-плагина (Revit 2025, .NET 8):

- `PluginApplication` — `IExternalApplication`: регистрирует DockablePane и кнопку ленты;
- `ClashPaneProvider` + `ClashPaneView` — DockablePane с содержимым на Crystal.UI
  (тема в `UserControl.Resources`, т.к. в Revit нет WPF `Application`);
- `RevitThemeSync` — подписка на `UIControlledApplication.ThemeChanged`,
  тема Crystal.UI (Light/Dark) следует за `UIThemeManager.CurrentTheme`;
- `ClashPaneViewModel` + `ClashScanService` — долгая операция: `SnackbarMessageQueue`
  (`Loading` → `Success` / `Error`), `ProgressBar`, отмена через `CancellationToken`;
- `ClashResultsWindow` — немодальное окно `CrystalWindow` с `DataGrid`;
- `WindowPlacement` — сохранение позиции/размеров окон в
  `%LOCALAPPDATA%\CrystalRevitPlugin\window-state.json`.

## Создание проекта

```powershell
dotnet new install .\templates\crystal-revit-plugin
dotnet new crystal-revit-plugin -n ClashCheck -o C:\src\ClashCheck
```

Имя проекта (`-n`) подставляется в имена файлов, namespace и `.addin`-манифест.
GUID панели (DockablePaneId) и ClientId манифеста генерируются шаблоном.

## Сборка

```powershell
# пакет из корпоративного фида
dotnet build C:\src\ClashCheck\ClashCheck.csproj

# либо напрямую на исходники форка
dotnet build C:\src\ClashCheck\ClashCheck.csproj ^
  -p:CrystalUIProject=C:\src\Crystal.UI-fork\src\Crystal.UI\Crystal.UI.csproj
```

Пакеты Revit API — reference-only (`Nice3point.Revit.Api.RevitAPI`, `Nice3point.Revit.Api.RevitAPIUI`),
в вывод они не копируются.

## Установка в Revit

1. Собрать проект (`Release`, `x64`).
2. Скопировать `bin\Release\CrystalRevitPlugin.dll`, `Crystal.UI.dll` и `.addin`-манифест в
   `%APPDATA%\Autodesk\Revit\Addins\2025\` (по пути, указанному в `<Assembly>`).
3. Запустить Revit: в ленте вкладка «Crystal.UI» → «Поиск коллизий», панель откроется справа.

## Подробнее

См. `docs/REVIT-PLUGIN.md` в репозитории библиотеки: почему тема подключается
в `UserControl.Resources`, как синхронизируется тема с Revit, какой рецепт для долгих
операций и как хранить положение окна.
