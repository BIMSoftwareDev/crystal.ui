# Миграция на Crystal.UI (форк BIMSoftwareDev)

Гайд для проекта, который уже использовал upstream
[andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) 1.0.0
(пакет `Crystal.UI`), либо переходит с собственных стилей на Crystal.UI.

## 1. Переход с upstream `Crystal.UI` 1.0.0

Пространство имён (`Crystal.UI.*`), XAML-схема (`http://schemas.crystalui.dev/xaml`)
и ключи ресурсов (`Crystal.Brush.*`, `Crystal.Radius.*`, `Crystal.Spacing.*`) в форке
**не менялись** — правки XAML не требуются.

1. Замените пакет в `csproj`:

```xml
<!-- было -->
<PackageReference Include="Crystal.UI" Version="1.0.0" />
<!-- стало -->
<PackageReference Include="BIMSoftwareDev.Crystal.UI" Version="1.0.1" />
```

2. Если проект использует библиотеку из исходников (например, Revit-плагин рядом
   с репозиторием), ссылайтесь на проект и не пакуйте библиотеку:

```xml
<ProjectReference Include="..\Crystal.UI\src\Crystal.UI\Crystal.UI.csproj" />
```

3. `App.xaml` с `<crystal:CrystalTheme Theme="Light" BaseRadius="6" />` оставьте
   как есть — состав `CrystalTheme` и свойства те же. Для Revit (нет WPF `Application`)
   положите `CrystalTheme` в `UserControl.Resources` / `Window.Resources` —
   рецепт в [REVIT-PLUGIN.md](REVIT-PLUGIN.md).

4. Прогоните `dotnet build` и **проверьте предупреждения**: форк включил
   `<Nullable>enable</Nullable>` и поправил аннотации (см. раздел 2).

### Что изменилось по поведению

| Область | Что изменилось в форке |
| --- | --- |
| `Crystal.Brush.Overlay` / `DialogHost` | Оверлей диалога берёт цвет из токена `Crystal.Brush.Overlay`, а не из зашитого `#000000`. В Light визуал прежний, в Dark — как у `DrawerHost`. Если ваш стиль задаёт `OverlayOpacity` — уменьшите его до `1`, прозрачность уже в кисти. |
| `Crystal.Brush.Destructive.Text` | Новый токен для деструктивного текста/иконок на поверхности (CheckBox, ComboBox, Menu, PasswordBox, RadioButton, TextBox, Window). При переопределении бренда задайте его в теме и в палитре. |
| `Logo` | В стиле по умолчанию `IconTemplate` = встроенный `CrystalLogoIcon`; раньше `Logo` без явного `IconTemplate` падал при загрузке. Если у вас есть свой `IconTemplate` — он приоритетнее. |
| Локализация | Тексты диалогов, Actionbar, ComboBox, DataGrid, ProgressControl берутся из `Crystal.UI.Localization.CrystalStrings` (нейтральный ресурс — русский, `Strings.en.resx` — английский, по `CultureInfo.CurrentUICulture`). Если вы меняли эти тексты отражением или переопределением control template — переопределяйте `CultureInfo` или шаблон, как раньше. |
| `Nullable`-аннотации | Публичные члены получили более точные `?`: `RelayCommand` принимает `object?` в `Execute`/`CanExecute`, `ShadowConverter.Convert(Elevation)` возвращает `DropShadowEffect?`, `WillSelectNavigationItemEventArgs.CurrentNavigationItem`/`NavigationItemToSelect`, `WillSelectNavigationItemCallbackAsync` и одноимённое свойство допускают `null`. Код с `#nullable enable` может получить новые предупреждения — это подсказка, а не поломка. |
| `ShadowOpacityMaskConverter` | При отсутствии тени возвращает `null` (раньше возможен `NullReferenceException`). |
| Пакет | `PackageId` — `BIMSoftwareDev.Crystal.UI`, `GeneratePackageOnBuild` выключен: `dotnet pack` нужно вызывать явно. |

Ломающих изменений API в 1.x нет; публичный API проверяется снимком
`tests/Crystal.UI.Tests/PublicApi.snapshot.txt` и политикой [SEMVER.md](SEMVER.md).

## 2. Переход с собственных стилей / с MaterialDesignInXaml

1. Установите пакет и подключите `CrystalTheme` в `App.xaml` (см. [README.md](../README.md),
   «Быстрый старт»). Удалите старые `ResourceDictionary` с собственной палитрой
   или перенесите бренд в [CompanyTheme.xaml](COMPANY-THEME.md).
2. Для стандартных контролов хватит неявных стилей из `IncludeControls="True"`:
   `Button`, `TextBox`, `ComboBox`, `CheckBox`, `RadioButton`, `DataGrid`, `TabControl`,
   `TreeView` и т.д. присоединённые свойства — `ButtonAssist`, `TextBoxAssist`,
   `ComboBoxAssist`, `TreeViewAssist`, `TabAssist` (по аналогии с `materialDesign:*`).
3. Свои шаблоны переводите на семантические кисти `Crystal.Brush.*` и метрики
   `Crystal.Radius.*` / `Crystal.Spacing.*` через `{DynamicResource ...}`:
   полный список — в [TOKENS.md](TOKENS.md), состав демо-разделов — в [COMPONENTS.md](COMPONENTS.md).
4. Проверьте контраст бренда: `python tools/contrast_audit.py` (WCAG AA 4.5:1).

## 3. Что сделать перед обновлением внутри компании

- [ ] Заменить `PackageReference` на `BIMSoftwareDev.Crystal.UI` и зафиксировать версию.
- [ ] Прогнать `dotnet build` (net48 и net8.0-windows) и `dotnet test` своих проектов.
- [ ] Проверить тёмную тему: оверлеи, деструктивный текст (`Destructive.Text`), `Destructive`-кнопки.
- [ ] Если переопределяли кисти через `CompanyTheme` — дополнить его новыми токенами
      (`Destructive.Text`, `Overlay`) и прогнать `tools/contrast_audit.py`.
- [ ] Записать в свой CHANGELOG строку «Crystal.UI 1.0.0 → BIMSoftwareDev.Crystal.UI 1.0.1».
