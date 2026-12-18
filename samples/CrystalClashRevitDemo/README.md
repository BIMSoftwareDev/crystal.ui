# ClashCheck — демо-окна плагина поиска коллизий в Revit на Crystal.UI

Пример интерфейса вымышленного Revit-плагина проверки коллизий (clash detection),
собранный на WPF-библиотеке **Crystal.UI** из этого репозитория (форк
https://github.com/BIMSoftwareDev/crystal.ui). Сам плагин не написан — только окна
и демонстрационные данные, чтобы посмотреть визуал.

Проект ссылается на исходники библиотеки: `..\..\src\Crystal.UI\Crystal.UI.csproj`.

## Окна

| Файл | Что показывает | Компоненты Crystal.UI |
| --- | --- | --- |
| `Windows/ClashSearchWindow.xaml` | Поиск коллизий: область, наборы A/B, допуски, правила | `CrystalWindow`, `Card` (+Footer), `Tag`, кнопки Primary/Secondary/Outline/Link, `ButtonAssist` (иконки, размер Lg) |
| `Windows/ClashResultsWindow.xaml` | Результаты: сводка 47 / 12 критичных / 23 / 8 решено, таблица пар | `DataGrid` + `DataGridAssist` (Label/Description/ToolbarContent/FooterContent), `Tag` в колонке статуса, карточки статистики |
| `Windows/ClashDetailWindow.xaml` | Карточка коллизии C-012: стена × труба Ø110, точка пересечения, решение | `Card`, `Tag` (Destructive/Warning), иконки Eye/Focus/History/Check |
| `Windows/ClashRulesWindow.xaml` | Правила проверки, игнорирования, история запусков (вкладки) | `TabControl`, `Tag`, иконки Plus/Trash2/Download |

Данные для таблиц — `Models/DemoClashData.cs` (те же строки, что на скриншотах).

## Скриншоты (`screenshots/`)

- `01-search.png` — поиск коллизий
- `02-results.png` — результаты проверки
- `03-detail.png` — карточка коллизии C-012
- `04-rules-dark.png` — правила проверки в тёмной теме

Скриншоты отрендерены из HTML-превью в `preview/` — в песочнице на Linux WPF запустить
нельзя. Превью повторяют тему Crystal.UI один в один: токены взяты из
`Themes/Palette/Palette.Light.xaml` / `Palette.Dark.xaml` и `Themes/Schemes/*.xaml`
репозитория (фон `#FFFFFF`/`#0D1117`, карточка `#FFFFFF`/`#151B23`, граница `#D1D9E0`, primary `#0969DA`/`#1F6FEB`
и т.д.), шрифты — те же Inter / Comfortaa / Geist Mono, что зашиты в саму библиотеку.
XAML-окна в этом проекте — поставляемый код: на Windows они дают те же окна.

## Запуск на Windows

Нужны .NET 8 SDK и Windows. Проект ссылается на `src/Crystal.UI` этого репозитория:

```powershell
dotnet run --project samples/CrystalClashRevitDemo/CrystalClashRevitDemo.csproj
```

Стартовое окно — поиск; кнопка «Запустить проверку» открывает результаты,
двойной клик по строке таблицы — карточку коллизии, шестерёнка/«Изменить правила» — правила.

Если библиотека взята пакетом, замените ProjectReference на:

```xml
<PackageReference Include="BIMSoftwareDev.Crystal.UI" Version="1.0.1" />
```

## Тёмная тема

В `App.xaml` тема задаётся одной строкой (`CrystalTheme`):

```xml
<crystal:CrystalTheme Theme="Dark" IncludeControls="False" />
```

Переключите `Light` на `Dark` — все четыре окна перекрасятся в палитру
`Palette.Dark.xaml` (как на скриншоте 04), разметку менять не нужно.
