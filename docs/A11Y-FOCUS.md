# Клавиатурный фокус в Crystal.UI

Аудит P1.5: как контролы показывают фокус с клавиатуры, где колец нет намеренно и что
закрыто тестом. В WPF есть два способа показать фокус, и Crystal.UI использует оба:

1. **Адорнер `FocusVisualStyle`** — отдельный слой поверх контрола (`Style` с
   `Control.Template`), включается автоматически при `IsKeyboardFocused`. В библиотеке это
   `Crystal.FocusVisual` (рамка 3 px, `Margin="-3"`, `BorderBrush = Crystal.Brush.FocusRing`,
   радиус `Crystal.Radius.Button.Ring`), компактный `Crystal.FocusVisual.Compact`
   (`Crystal.Radius.Button.Ring.Compact`, включается триггером `ButtonAssist.IsCompact` для
   размеров `Xs`/`Sm`/`IconXs`/`IconSm`) и деструктивные `Crystal.FocusVisual.Destructive(.Compact)`
   (`Crystal.Brush.FocusRing.Destructive`). Определены в `Themes/Button.xaml`.
2. **`PART_FocusRing` внутри `ControlTemplate`** — именованная рамка, которая показывается
   триггером `IsKeyboardFocused` / `IsKeyboardFocusWithin` (или `ComboBoxAssist.ShowFocusRing` /
   `TextBoxAssist.ShowFocusRing`), а у полей ввода — ещё и смена `BorderBrush` по состоянию
   валидации (`Success`/`Warning`/`Destructive`).

`FocusVisualStyle="{x:Null}"` при этом не «выключает» фокус сам по себе — стиль остаётся
`Focusable`/`IsTabStop`, а фокус рисует шаблон. Так сделано у `CheckBox` (и `SwitchCheckBox`),
`ComboBox`, `RadioButton`/`CardRadioButton`, `TreeViewItem`, `TextBox`, `PasswordBox`,
`GridSplitter`, `DataGridCell`, `ComboBoxItem`/`MenuItem` (подсветка `IsHighlighted`),
`DialogHost`, `DrawerHost`, `CrystalWindowCommands`, `DialogHosts`, `Divider`, `PackIcon`,
`ProgressBar`/`ProgressControl`.

## Кто рисует фокус

| Контрол | Механизм |
| :--- | :--- |
| `Button` (`Primary`, `Outline`, `Secondary`, `Ghost`, `Link`, `Success`) | адорнер `Crystal.FocusVisual` (+ `.Compact` для Xs/Sm/IconXs/IconSm), `Destructive` — `.Destructive(.Compact)` |
| `Banner` close button | наследует `Crystal.Button` → `Crystal.FocusVisual` (`IconXs` ⇒ `.Compact`) — было скрыто, исправлено |
| `CheckBox`, `SwitchCheckBox`, `SwitchCheckBox.GH` | `PART_FocusRing` в шаблоне (`BorderBrush` = `Crystal.Brush.FocusRing`, при ошибке — `Destructive`) |
| `ComboBox` | `PART_FocusRing` в `ComboBox.Template`, триггер `IsKeyboardFocusWithin` + `ComboBoxAssist.ShowFocusRing` (у варианта для DataGrid кольцо выключено) |
| `ComboBoxItem`, `MenuItem` | подсветка `IsHighlighted` (клавиатурная навигация меню/списка) |
| `RadioButton`, `CardRadioButton` | `PART_FocusRing` в шаблоне |
| `TreeViewItem` | `PART_FocusRing` в шаблоне |
| `TextBox` | `IsKeyboardFocused`: `SurfaceBorder.BorderBrush` = `TextBoxAssist.FocusedBorderBrush`; при `ShowFocusRing` — `PART_FocusRing`; состояния `Success`/`Warning`/`Destructive` меняют цвет кольца |
| `PasswordBox` | как `TextBox` (`IsKeyboardFocusWithin`, `PART_FocusRing`, состояния валидации) |
| `DataGrid` ячейка (`DataGridCell`) | `IsKeyboardFocused`: `PART_CellBorder.BorderBrush` = `DataGridAssist.SelectedCellBorderBrush` |
| `GridSplitter` | `IsKeyboardFocused`: `PART_Track.Background` = `Crystal.Brush.FocusRing`; в preview-слое — кольцо `FocusRing` |
| `Expander` header | `Crystal.Expander.Header.FocusVisual` |
| `Tag` | `Crystal.Tag.FocusVisual` (радиус берётся из `Tag.FocusRingCornerRadius` через Adorner) |
| `ListViewItem` | `Crystal.ListViewItem.FocusVisual` |
| `TabItem` | `Crystal.TabItem.FocusVisual` |
| `Snackbar` action / close button | `Crystal.Snackbar.FocusVisual` |
| `Badge`, `Divider`, `PackIcon`, `ProgressBar`, `ProgressControl`, `DrawerHost`, `DialogHost`, `CrystalWindowCommands`, `DialogHosts` | не в tab-порядке (`IsTabStop`/`Focusable` = False) — фокус им не нужен |
| Внутренние части (`ComboBox.InnerTextBox`, `ComboBox.DropDownToggle`, `PasswordBox.InnerRevealTextBox`, `Tag.CloseButton`) | `Focusable`/`IsTabStop` = False — кольцо рисует владелец (ComboBox, PasswordBox, Tag) |

## Аудит и защита

- **Найдено и исправлено:** `Crystal.Banner.CloseButton` — `BasedOn Crystal.Button.Ghost`,
  `Focusable=True`, `IsTabStop=True`, но локально стоял `FocusVisualStyle={x:Null}` — адорнер
  фокуса потерян, кнопка закрытия баннера была недостижима взглядом с клавиатуры. Сеттер убран:
  наследуется `Crystal.FocusVisual` (у `IconXs` — `.Compact`).
- **Тест** `tests/Crystal.UI.Tests/AccessibilityFocusTests.cs` —
  `No_tabbable_style_hides_the_focus_visual_without_own_focus_ring`: стиль не может одновременно
  скрывать адорнер (`FocusVisualStyle={x:Null}`), оставаться в tab-порядке
  (`Focusable`/`IsTabStop` = True) и не рисовать `PART_FocusRing` / триггер
  `IsKeyboardFocused`/`IsKeyboardFocusWithin`.
- Проверка наличия токенов `Crystal.Brush.FocusRing*` и их контраста — в общем
  `tools/contrast_audit.py` (WCAG AA) и `ThemeTokenParityTests`.

## Имя для скринридера (`AutomationProperties.Name`)

У иконочных кнопок без текстового контента нет имени для скринридера, если не задать
`AutomationProperties.Name` (WPF не берёт `ToolTip` автоматически). Задано:

| Кнопка | `AutomationProperties.Name` |
| :--- | :--- |
| `Actionbar` close (`PART_CloseButton`) | `{TemplateBinding CloseButtonToolTip}` (локализованный тултип) |
| `TextBox` clear (`PART_ClearButton`) | `Clear` |
| `ComboBox` clear / search clear | `Clear` / `Clear search` |
| `PasswordBox` clear / reveal | `Clear` / `Show password` |
| `Snackbar` close (`PART_CloseButton`) | `Dismiss` |
| `TabItem` close (`PART_CloseButton`) | `Close tab` |
| `TabControl` scroll back / scroll forward / add | `Scroll tabs backward` / `Scroll tabs forward` / `New tab` |
| `CrystalWindow` minimize / maximize / restore / close | `Minimize` / `Maximize` / `Restore` / `Close window` |
| `Banner` close (в стиле `Crystal.Banner.CloseButton`) | `Close` |
| `Tag` close (в стиле `Crystal.Tag.CloseButton`) | `Remove` |
| `DialogHost` close / copy details | `Close` / `Copy details` |

Тест `AccessibilityFocusTests.Icon_only_buttons_have_automation_name` проверяет, что у
перечисленных `PART_*`-кнопок имя задано в разметке. Строки — английские литералы
(как и у уже существовавших имён); если нужна локализация имён — их можно перевести на
`CrystalStrings` тем же приёмом, что и `Dialog.Close`/`Dialog.Copied`.
