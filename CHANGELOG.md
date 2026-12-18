# Changelog

Формат — [Keep a Changelog](https://keepachangelog.com/ru/1.1.0/), версии — [SemVer](https://semver.org/lang/ru/).

## [Unreleased]

### Добавлено
- `tools/contrast_audit.py` — WCAG-аудит пар «текст на фоне» для токенов Light/Dark (шаг в CI, порог AA 4.5:1).
- `docs/TOKENS.md` — глоссарий токенов (все 207 кистей `Crystal.Brush.*` с hex для Light и Dark,
  метрики `Metrics.xaml`, тени `Shadows.xaml`), генерируется `tools/gen_tokens_doc.py`;
  шаг `--check` в CI проверяет, что документ не устарел после правки темы.
- `docs/MIGRATION.md` — гайд миграции: с upstream `Crystal.UI` 1.0.0 (пакет `BIMSoftwareDev.Crystal.UI`,
  что изменилось по поведению: `Overlay`, `Destructive.Text`, `Logo`, локализация, nullable-аннотации)
  и с собственных стилей; чеклист обновления внутри компании.
- `Crystal.Brush.Destructive.Text` — текстовый/иконочный деструктивный цвет для тёмной темы
  (Light: Red.5, Dark: Red.3). Текстовые использования `Crystal.Brush.Destructive` в темах
  переключены на него (CheckBox, ComboBox, Menu, PasswordBox, RadioButton, TextBox, Window).
- `templates/crystal-revit-plugin` — шаблон `dotnet new crystal-revit-plugin` для Revit-плагина (Revit 2025, .NET 8):
  - `PluginApplication` (`IExternalApplication`): регистрация DockablePane и кнопки ленты;
  - `ClashPaneProvider` + `ClashPaneView`: DockablePane на Crystal.UI, тема в `UserControl.Resources`
    (в Revit нет WPF `Application`, `Application.Current == null`);
  - `RevitThemeSync`: подписка на `UIControlledApplication.ThemeChanged` (фильтр `ThemeType.UITheme`),
    Light/Dark из `UIThemeManager.CurrentTheme` → `ThemeManager.SetTheme`;
  - `ClashPaneViewModel` + `ClashScanService`: рецепт долгой операции через `SnackbarMessageQueue`
    (`SnackbarKind.Loading` → `Success` / `Error`), `ProgressBar`, `CancellationToken`;
  - `ClashResultsWindow`: немодальное окно `CrystalWindow` с `DataGrid`;
  - `WindowPlacement`: сохранение позиции и размеров окна в `%LOCALAPPDATA%\<плагин>\window-state.json`;
  - `.addin`-манифест; GUID панели и ClientId генерируются шаблоном.
- `docs/REVIT-PLUGIN.md` — гайд «Crystal.UI в Revit-плагинах»: хостинг темы без Application,
  синхронизация темы с Revit, DockablePane, Snackbar для долгих операций, запоминание окна.
- CI: шаг «Template smoke» — `dotnet new install` + `dotnet new crystal-revit-plugin -n ClashCheck`
  + сборка сгенерированного проекта (через `-p:CrystalUIProject=...`).
- `samples/CrystalClashRevitDemo` — демо-окна вымышленного Revit-плагина поиска коллизий
  (ClashSearchWindow, ClashResultsWindow, ClashDetailWindow, ClashRulesWindow) на Crystal.UI:
  XAML-окна, демо-данные, HTML-превью и скриншоты (`screenshots/01-search.png` … `04-rules-dark.png`).
  Проект добавлен в решение (`samples/`) и ссылается на `src/Crystal.UI` через ProjectReference —
  CI собирает его вместе с остальным решением.
- Демо-композиты для плагинов (демо-приложение, `src/Crystal.UI.Demo/Views`):
  - `ModelBrowser` — браузер модели: дерево категорий с каскадными чекбоксами и счётчиками, поиск, сводка отбора
    (Card + TextBox + TreeView + Tag);
  - `RulesEditor` — редактор правил проверки: тумблеры включения, тег серьёзности, добавление/удаление правил
    (Card + ListView + CheckBox Switch + Tag + Button);
  - `ElementCard` — карточка элемента: шапка с именем и типом, теги/бейджи, параметры, действия в подвале
    (Card + Tag + Badge + Button).
  Собраны только из существующих контролов — новых публичных типов нет; `docs/COMPONENTS.md` перегенерирован.
- Витрина в README — раздел «Витрина»: 4 окна ClashCheck (`samples/CrystalClashRevitDemo/screenshots/*.png`)
  и 3 композита (`docs/composites/{model-browser,rules-editor,element-card}.png`, HTML-превью —
  `docs/preview/composites/*.html`). CSS-токены превью синхронизированы с темой форка
  (`--pale` = `Pale.Foreground`: #656C76 Light / #9198A1 Dark после контрастных правок), скриншоты перерендерены.
- Производительность: `tools/trim_icons.py` — координаты `Icons.json` округляются до 1 знака
  (7.17 → 2.92 МБ, −59%), шаг `--check` в CI; `IconDataTests` (все `PackIconKind` имеют path data и
  разбираются в `Geometry`) и `StartupPerformanceTests` (бюджет разбора иконок и создания темы).
- `docs/COMPANY-THEME.md` — гайд по переопределению бренда через семантические кисти.
- `docs/SEMVER.md` — политика версионирования и публичного API.
- `docs/COMPONENTS.md` (генерируется `tools/gen_components_doc.py`) — индекс 121 раздела демо по компонентам.
- `PublicApiSnapshotTests` + `tests/Crystal.UI.Tests/PublicApi.snapshot.txt` — снимок публичного API (279 типов),
  падает при любом расхождении контракта; при расхождении пишет `PublicApi.snapshot.actual.txt` для артефакта CI.
- Локализация `ru`/`en`: `Resources/Strings.resx` (нейтральный — русский) + `Strings.en.resx`,
  публичный класс `Crystal.UI.Localization.CrystalStrings`; на него переведены подписи диалогов,
  Actionbar, ComboBox, DataGrid, ProgressControl и XAML-строки `Копировать текст` (Window, DialogHost).
  Язык — по `CultureInfo.CurrentUICulture`; `LocalizationTests` следят за паритетом ключей.
- Визуальная регрессия (offscreen, без окон и экрана):
  - `tests/Crystal.UI.Tests/Visual/VisualTestHost.cs` — рендер `FrameworkElement` в `RenderTargetBitmap`,
    PNG-кодирование/декодирование и пиксельное сравнение с допуском на антиалиасинг;
  - `tests/Crystal.UI.Tests/Visual/VisualScene.cs` — фиксированная сцена контролов (кнопки всех вариантов,
    CheckBox/RadioButton, TextBox с Label/Hint, ComboBox, Badge, Tag, PackIcon, ProgressBar, Expander);
  - `VisualRegressionTests` — 4 эталона `VisualBaselines/showcase-{light,dark}-{100,150}.png`
    (Light/Dark × 100%/150% DPI); при расхождении пишет `*.actual.png` для артефакта CI;
  - `ControlSmokeTests` — каждый публичный контрол из `Crystal.UI.Controls` создаётся, применяет
    шаблон, измеряется/раскладывается и рендерится offscreen без исключений (страховка тем/шаблонов);
  - CI выкладывает `tests/Crystal.UI.Tests/VisualBaselines` артефактом `test-results`.

### Изменено
- Декомпозиция god-class'ов на partial-файлы (без изменения публичного API и поведения):
  - `DrawerHost`: `DrawerHost.cs` (ядро 916) + `DrawerHost.Drawers.cs` (свойства Top/Left/Right/Bottom, 529)
    + `DrawerHost.Animation.cs` (движок анимаций, 534);
  - `DialogHost`: `DialogHost.cs` (ядро 529) + `DialogHost.Properties.cs` (DP + RestoreFocus, 371)
    + `DialogHost.StaticApi.cs` (Static Show/Close API, 240) + `DialogHost.Input.cs` (Input & Commands, 167);
  - `ComboBoxAssist`: 1780 → `ComboBoxAssist.cs` (206) + `.Properties.cs` (603) + `.Search.cs` (456) + `.Handlers.cs` (578);
  - `DataGridAssist`: 1317 → `DataGridAssist.cs` (428) + `.Columns.cs` (368) + `.Properties.cs` (277) + `.Chrome.cs` (301);
  - `ExpanderAssist`: 1258 → `ExpanderAssist.cs` (60) + `.Properties.cs` (504) + `.Header.cs` (499) + `.Motion.cs` (231);
  - `PopupBox`: 1127 → `PopupBox.cs` (270, включая `PopupBoxAutomationPeer`) + `.Properties.cs` (333)
    + `.Input.cs` (131) + `.Placement.cs` (318) + `.Capture.cs` (159);
  - `TreeViewAssist`: 1096 → `TreeViewAssist.cs` (399) + `.Properties.cs` (342) + `.CheckBoxes.cs` (203) + `.Handlers.cs` (200);
  - `Tag`: 1067 → `Tag.cs` (193, включая `TagAutomationPeer`) + `.Properties.cs` (399) + `.Interactive.cs` (326) + `.Input.cs` (203);
  - `ToolTipAssist`: 1061 → `ToolTipAssist.cs` (207) + `.Properties.cs` (332) + `.Lifecycle.cs` (403) + `.Resolution.cs` (182);
  - `Divider`: 1041 → `Divider.cs` (190) + `.Properties.cs` (243) + `DividerAutomationPeer.cs` (38)
    + `DividerLine.cs` (207) + `DividerPanel.cs` (408);
  - `TabAssist`: 1003 → `TabAssist.cs` (173) + `.Properties.cs` (341) + `.Closing.cs` (191)
    + `.Header.cs` (134) + `.Pipeline.cs` (232);
  - `Snackbar`: 848 → `Snackbar.cs` (454) + `.Properties.cs` (104) + `.Appearance.cs` (234) + `.Animation.cs` (96);
  - `ResizeGripAssist`: 803 → `ResizeGripAssist.cs` (102) + `.Properties.cs` (284) + `.Mouse.cs` (321) + `.Helpers.cs` (138);
  - `TextBoxAssist`: 764 → `TextBoxAssist.cs` (65) + `.Properties.cs` (230) + `.Chrome.cs` (219) + `.Behavior.cs` (177)
    + `TextBoxAssistConverters.cs` (118, пять singleton-конвертеров);
  - `Actionbar`: 744 → `Actionbar.cs` (448) + `.Properties.cs` (302) + `ActionbarAutomationPeer.cs` (21);
  - `TreeViewItemAssist`: 742 → `TreeViewItemAssist.cs` (14) + `.Properties.cs` (209) + `.CheckBox.cs` (100)
    + `.Icons.cs` (207) + `.Content.cs` (129) + `.Counter.cs` (138);
  - `PackIconContainer`: 731 → `PackIconContainer.cs` (114) + `.Properties.cs` (189)
    + `PackIconContainerAutomationPeer.cs` (31) + `PackIconContainerSurface.cs` (423);
  - `TabItemAssist`: 676 → `TabItemAssist.cs` (12) + `.Properties.cs` (109) + `.Indicator.cs` (137) + `.Icons.cs` (159)
    + `.Content.cs` (94) + `.Counter.cs` (137) + `.Closing.cs` (90);
  - `ScrollViewerAssist`: 673 → `ScrollViewerAssist.cs` (67) + `.Properties.cs` (93) + `.Indicators.cs` (140)
    + `.HorizontalScroll.cs` (262) + `.Overscroll.cs` (154);
  - `GroupBoxAssist`: 565 → `GroupBoxAssist.cs` (12) + `.Properties.cs` (58) + `.Header.cs` (132) + `.Icon.cs` (114)
    + `.Description.cs` (122) + `.Action.cs` (147) + `.Validation.cs` (41);
  - `DrawerHost` (остаток ядра): 916 → `DrawerHost.cs` (130) + `.Properties.cs` (113) + `.Events.cs` (97)
    + `.Lifecycle.cs` (222) + `.State.cs` (312) + `.Commands.cs` (102);
  - `DialogHost` (остаток ядра): 529 → `DialogHost.cs` (88) + `.Events.cs` (158) + `.Lifecycle.cs` (308);
  - `DialogHostControlBase`: 565 → `DialogHostControlBase.cs` (93) + `.Properties.cs` (194) + `.Commands.cs` (173)
    + `.Template.cs` (146);
  - `Badge`: 495 → `Badge.cs` (222) + `.Properties.cs` (97) + `.Appearance.cs` (94) + `.Animation.cs` (55) + `.State.cs` (76);
  - `TabPrimitives`: 533 → `TabPrimitives.cs` (273, `CrystalTabStripPanel`) + `TabStripScrollViewer.cs` (269);
  - `TreeViewPrimitives`: 514 → `TreeViewPrimitives.cs` (253, `TreeViewIndentPresenter`) + `TreeItemsCollapseDecorator.cs` (270);
  - `SnackbarMessageQueue`: 536 → `SnackbarMessageQueue.cs` (235) + `.Processing.cs` (310, цикл обработки очереди);
  - `RadioButtonAssist`: 487 → `RadioButtonAssist.cs` (62) + `.Properties.cs` (107) + `.Indicator.cs` (114)
    + `.Content.cs` (114) + `.Validation.cs` (137, включая internal-конвертеры);
  - `PasswordBoxAssist`: 484 → `PasswordBoxAssist.cs` (63) + `.Properties.cs` (104) + `.Sync.cs` (203)
    + `.Commands.cs` (151, включая Helpers);
  - `PackIcon`: 484 → `PackIcon.cs` (51) + `.Properties.cs` (204) + `.Spin.cs` (92) + `.Template.cs` (152)
    + `PackIconAutomationPeer.cs` (33);
  - `ComboBoxAssist.Properties.cs` (603) → `ComboBoxAssist.Chrome.cs` (106) + `.Header.cs` (146)
    + `.Addons.cs` (172) + `.States.cs` (231), исходный файл удалён;
  - `DrawerHost.Drawers.cs` (529) → `DrawerHost.Drawer.Top.cs` / `.Left.cs` / `.Right.cs` / `.Bottom.cs` (по 141),
    исходный файл удалён;
  - `ExpanderAssist.Properties.cs` (504) → `.Properties.cs` (73) + `ExpanderAssist.Surface.cs` (284)
    + `ExpanderAssist.Indicator.cs` (168);
  - `ExpanderAssist.Header.cs` (499) → `.Header.cs` (194) + `ExpanderAssist.Description.cs` (157)
    + `ExpanderAssist.HeaderAction.cs` (108) + `ExpanderAssist.HeaderDivider.cs` (71);
  - `CheckBoxAssist`: 471 → `CheckBoxAssist.cs` (28) + `.Properties.cs` (211) + `.Content.cs` (112)
    + `.Validation.cs` (150, включая internal-конвертеры);
  - `CrystalWindows`: 479 → `CrystalWindows.cs` (15) + `.Dialogs.cs` (123) + `.Error.cs` (88) + `.Hosting.cs` (294);
  - `CrystalWindow.Properties.cs`: 460 → `.Properties.cs` (93) + `CrystalWindow.Header.cs` (131)
    + `CrystalWindow.Overlays.cs` (66) + `CrystalWindow.Banner.cs` (185) + `CrystalWindow.Version.cs` (27);
  - `Snackbar` (остаток): 454 → `Snackbar.cs` (179) + `Snackbar.VisualState.cs` (290);
  - `ComboBoxAssist.Handlers.cs`: 578 → `.Handlers.cs` (257) + `ComboBoxAssist.Keyboard.cs` (278)
    + `ComboBoxAssist.HandlerHelpers.cs` (81);
  - `ComboBoxAssist.Search.cs`: 456 → `.Search.cs` (249) + `ComboBoxAssist.Search.Filtering.cs` (226);
  - `DrawerHost.Animation.cs`: 534 → `.Animation.cs` (446) + `DrawerHost.Animation.Helpers.cs` (100).
- Декомпозиция крупных XAML-словарей темы (`src/Crystal.UI/Themes`) на части с сохранением всех
  `x:Key`, имён стилей и порядка объявления; каждая часть — самостоятельный `ResourceDictionary`
  с `MergedDictionaries` на словари, чьи ключи она использует через `{StaticResource}`:
  - `Expander.xaml` 1138 → `Expander.xaml` (348) + `Expander.Header.xaml` (616) + `Expander.ToggleButton.xaml` (191);
  - `Tab.xaml` 1119 → `Tab.xaml` (357) + `Tab.Item.xaml` (512) + `Tab.Parts.xaml` (274);
  - `DataGrid.xaml` 1060 → `DataGrid.xaml` (253) + `DataGrid.Headers.xaml` (259)
    + `DataGrid.Cells.xaml` (370) + `DataGrid.ScrollViewer.xaml` (209);
  - `ComboBox.xaml` 934 → `ComboBox.xaml` (139) + `ComboBox.Parts.xaml` (187) + `ComboBox.Template.xaml` (631);
  - `CheckBox.xaml` 934 → `CheckBox.xaml` (13, агрегатор) + `CheckBox.Primitives.xaml` (326)
    + `CheckBox.Switch.xaml` (283) + `CheckBox.SwitchGH.xaml` (348);
  - `Tag.xaml` 834 → `Tag.xaml` (523) + `Tag.Parts.xaml` (121) + `Tag.Template.xaml` (203);
  - `Snackbar.xaml` 723 → `Snackbar.xaml` (243) + `Snackbar.Parts.xaml` (262) + `Snackbar.Message.xaml` (243);
  - `TextBox.xaml` 622 → `TextBox.xaml` (126) + `TextBox.Parts.xaml` (89) + `TextBox.Template.xaml` (430);
  - `Window.xaml` 703 → `Window.xaml` (388) + `Window.Dialog.xaml` (331, `Crystal.Dialog` / `Crystal.ErrorDialog`).
  Публичный API, имена входных файлов (`Crystal.Defaults.xaml` / `Generic.xaml`) и визуал не меняются.
- Декомпозиция XAML темы, вторая волна (файлы 400–615 строк → части, те же `x:Key`, порядок и визуал):
  - `DialogHost.xaml` 610 → `DialogHost.xaml` (325) + `DialogHost.Parts.xaml` (23)
    + `DialogHost.Control.xaml` (284);
  - `PasswordBox.xaml` 604 → `PasswordBox.xaml` (103) + `PasswordBox.Parts.xaml` (108)
    + `PasswordBox.Template.xaml` (407);
  - `TreeView.xaml` 592 → `TreeView.xaml` (112) + `TreeView.Parts.xaml` (99) + `TreeView.Item.xaml` (402);
  - `Menu.xaml` 585 → `Menu.xaml` (141) + `Menu.Parts.xaml` (40) + `Menu.TopLevel.xaml` (159)
    + `Menu.Submenu.xaml` (270);
  - `RadioButton.xaml` 517 → `RadioButton.xaml` (275) + `RadioButton.Card.xaml` (248);
  - `ListView.xaml` 410 → `ListView.xaml` (127) + `ListView.Columns.xaml` (104) + `ListView.Item.xaml` (191);
  - `ProgressBar.xaml` 420 → `ProgressBar.xaml` (142) + `ProgressBar.Parts.xaml` (40)
    + `ProgressBar.Linear.xaml` (163) + `ProgressBar.Circular.xaml` (99);
  - `Tab.Item.xaml` 511 → `Tab.Item.xaml` (135) + `Tab.Item.Template.xaml` (387);
  - `Expander.Header.xaml` 615 → `Expander.Header.xaml` (413) + `Expander.Header.Vertical.xaml` (211).
  Самый крупный словарь темы теперь `ComboBox.Template.xaml` (631), остальные — ниже 530.
- `ThemeDictionaryStructureTests`: бюджет размера словаря темы (≤ 700 строк), проверка что все
  `Source` в `MergedDictionaries` существуют, и что каждый файл темы кем-то подключён.

### Исправлено
- Контраст токенов (WCAG AA 4.5:1):
  - `Crystal.Brush.Pale.Foreground`: Light Neutral.7 → Neutral.8 (3.45 → 5.30), Dark Neutral.8 → Neutral.9 (3.57 → 6.50);
  - Light `Crystal.Brush.Warning.Foreground` → Neutral.0 (на `Warning`: 3.25 → 4.87);
  - Light `Crystal.Brush.Banner.Warning.Filled.Foreground` → Neutral.13 (3.14 → 5.03);
  - тёмная тема: деструктивный текст через `Destructive.Text` (4.11 → 7.51).
- `Logo`: в стиль по умолчанию добавлен `IconTemplate` = встроенный `CrystalLogoIcon`.
  Без него `ContentPresenter` шаблона отдавал сам контрол себе в контент и падал
  `ArgumentException: Must disconnect specified child from current parent Visual`
  (раньше работало только если `IconTemplate` задавали явно, как в демо).
- Визуальные тесты хостят тему как реальное приложение: `StaRunner` создаёт одно `Application`
  на STA-потоке, `VisualTestHost.UseTheme` кладёт `CrystalTheme` в `Application.Current.Resources`.
  Без `Application` WPF не включает поиск implicit-стилей (`ShouldLookupImplicitStyles`),
  неявный `Tag`-стиль не применяется, и рендер падает на `ThemeStyle` из `Themes/Generic.xaml`.
  `ThemeManagerTests` теперь тоже на STA-потоке (`ThemeManager.VerifyAccess` проверяет диспетчер).
- Nullable-предупреждения компилятора (29 уникальных строк в 14 файлах: CS8602/CS8603/CS8604/CS8612/
  CS8618/CS8622/CS8625/CS8765/CS8767) устранены в `Crystal.UI` и демо-приложении:
  - `RelayCommand` приведён к `ICommand` в nullable-контексте (`Execute`/`CanExecute` принимают `object?`,
    событие `EventHandler?`, действия `Action<object?>`);
  - `WillSelectNavigationItemEventArgs`, делегат `WillSelectNavigationItemCallbackAsync` и свойство
    `WillSelectNavigationItemCallbackAsync` допускают `null` (первый выбор, нет текущего элемента);
  - `ShadowConverter.Convert(Elevation)` возвращает `DropShadowEffect?`; в `ShadowOpacityMaskConverter`
    удалена всегда-истинная проверка `is var` — при отсутствии тени конвертер возвращает `null`
    вместо `NullReferenceException`;
  - `SnackbarMessageTypeConverter` и `BooleanAndConverter`/`BooleanOrConverter` приведены к сигнатурам
    базовых классов/интерфейсов (`ITypeDescriptorContext?`, `CultureInfo?`, `object? parameter`);
  - `BooleanBoxes.Box(bool?)` возвращает `object?`, `NavigationRail` не падает на `null`-элементе списка;
  - в демо `ColorsViewModel`/`TabViewModel` не-nullable `init`-свойства получили значения по умолчанию.
- `Themes/SmartHint.xaml` подключён в `Crystal.Defaults.xaml`: словарь был сиротой (не подключён
  ни в Defaults, ни в Generic), `SmartHint` не получал шаблон и подсказка-плейсхолдер в
  `TextBox`/`ComboBox`/`PasswordBox` не отображалась.
- `PopupBox.xaml` мержит `Tokens/Metrics.xaml`: `{StaticResource Crystal.Motion.Normal}` внутри
  `ControlTemplate` не разрешался из собственного словаря (ошибка загрузки шаблона).
- `CrystalStrings.DialogClose` (`Dialog.Close`: «Закрыть» / «Close») вместо захардкоженной
  русской строки в `Crystal.ErrorDialog` (`Window.Dialog.xaml`).
- `ThemeDictionaryStructureTests`: добавлена проверка, что каждый `{StaticResource Crystal.*}`
  разрешается из своего словаря и его `MergedDictionaries`; allowlist `SmartHint.xaml` убран.
  Бюджет одного словаря темы поджат с 700 до 650 строк (самый крупный — `ComboBox.Template.xaml`, 631).
- `CrystalDialogBase.OnCopyTextClick`: `async void`-обработчик обёрнут в `try/catch` с `Trace.TraceError`
  (как в `SideNavigation`) — исключение при копировании больше не уронит процесс.
- Клавиатурный фокус: `Crystal.Banner.CloseButton` (`Focusable`/`IsTabStop` = True) больше не
  скрывает адорнер фокуса (`FocusVisualStyle={x:Null}` убран) — наследуется `Crystal.FocusVisual`
  от `Crystal.Button` (у `IconXs` — `.Compact`). Аудит фокуса — `docs/A11Y-FOCUS.md`, тест —
  `AccessibilityFocusTests.No_tabbable_style_hides_the_focus_visual_without_own_focus_ring`.
- Локализация: последняя зашитая кириллица в XAML — «Скопировано» на кнопке копирования
  `Crystal.Dialog` — переведена на `CrystalStrings.DialogCopied` (`Dialog.Copied`, ru/en);
  снимок `PublicApi.snapshot.txt` обновлён (+1 свойство `CrystalStrings`).
- Добавлен `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1).
- Доступность: `AutomationProperties.Name` у иконочных кнопок — clear в `TextBox`/`ComboBox`/`PasswordBox`,
  reveal пароля, закрытие `Snackbar`/`TabItem`/`Actionbar`, прокрутка и добавление вкладок
  `TabControl`, кнопки управления окном (`CrystalWindow`); у `Actionbar` имя берётся из
  локализованного `CloseButtonToolTip`. Тест —
  `AccessibilityFocusTests.Icon_only_buttons_have_automation_name`, раздел в `docs/A11Y-FOCUS.md`.

## [1.0.1] — 2026-12-17 — форк BIMSoftwareDev

Первый релиз форка. База — upstream Crystal.UI 1.0.0 (коммит db199fa).

### Добавлено
- Тестовый проект `tests/Crystal.UI.Tests` (xUnit, net8.0-windows): паритет ключей Light/Dark
  (palette и schemes), разрешимость всех ссылок `{DynamicResource/StaticResource Crystal.*}`,
  запрет сырых hex-цветов вне Palette/Schemes/Tokens, тесты конвертеров, `ThemeManager` и `BaseRadius`.
- CI на GitHub Actions: сборка `net48` + `net8.0-windows` на Windows, тесты, упаковка по тегу `v*`
  с GitHub Release и `.snupkg`.
- `NOTICE.md` — атрибуция Lucide (ISC) и шрифтов Inter / Comfortaa / Geist Mono (OFL 1.1).
- `.editorconfig`, `Directory.Build.props` (`Deterministic`, `ContinuousIntegrationBuild` в CI).
- `CHANGELOG.md`, `CONTRIBUTING.md`, шаблоны issue и pull request.
- XML-документация в NuGet-пакете (`GenerateDocumentationFile`), SourceLink, символы (`snupkg`).

### Изменено
- Пакет форка: `PackageId` → `BIMSoftwareDev.Crystal.UI`, `Authors` → `andreev777; BIMSoftwareDev`,
  `Company` → `BIMSoftwareDev`, `RepositoryUrl`/`PackageProjectUrl` → форк, `Version` → 1.0.1.
- `GeneratePackageOnBuild` выключен: пакет собирается только явным `dotnet pack` (или в CI по тегу).
- `LICENSE.txt`: заполнен копирайт (`[year] [fullname]` → реальные правообладатели).
- `DialogHost`: оверлей переведён с зашитого `#000000` на токен `Crystal.Brush.Overlay`
  (`OverlayOpacity` в стиле — 1.0, прозрачность уже зашита в кисть; в Light визуал прежний,
  в Dark — как у `DrawerHost`).

### Исправлено
- `CrystalDialogBase`: ретрай буфера обмена больше не блокирует UI-поток `Thread.Sleep(20)` →
  `await Task.Delay(20)` (обработчик `OnCopyTextClick` стал async).
- `SideNavigation`: `async void`-обработчик команды обёрнут в try/catch (исключение пишется в `Trace`,
  а не роняет процесс).

## [1.0.0] — 2025-12-15 (upstream andreev777)

Первый публичный релиз Crystal.UI: дизайн-система (Palette → Schemes → Metrics, `CrystalTheme`,
`BaseRadius`), 219 публичных типов, `CrystalWindow` с `DialogHost`/`Snackbar`/`Banner`, 59 конвертеров,
1540 иконок Lucide, демо-приложение.
