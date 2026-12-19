# Keyboard focus in Crystal.UI

P1.5 audit: how controls show keyboard focus, where rings are intentionally absent, and what
is covered by a test. WPF has two ways to show focus, and Crystal.UI uses both:

1. **The `FocusVisualStyle` adorner** — a separate layer over the control (a `Style` with a
   `Control.Template`), switched on automatically by `IsKeyboardFocused`. In the library that is
   `Crystal.FocusVisual` (a 3 px frame, `Margin="-3"`, `BorderBrush = Crystal.Brush.FocusRing`,
   radius `Crystal.Radius.Button.Ring`), the compact `Crystal.FocusVisual.Compact`
   (`Crystal.Radius.Button.Ring.Compact`, engaged by the `ButtonAssist.IsCompact` trigger for the
   `Xs`/`Sm`/`IconXs`/`IconSm` sizes) and the destructive `Crystal.FocusVisual.Destructive(.Compact)`
   (`Crystal.Brush.FocusRing.Destructive`). All defined in `Themes/Button.xaml`.
2. **`PART_FocusRing` inside the `ControlTemplate`** — a named frame shown by an
   `IsKeyboardFocused` / `IsKeyboardFocusWithin` trigger (or `ComboBoxAssist.ShowFocusRing` /
   `TextBoxAssist.ShowFocusRing`), and for input fields also a `BorderBrush` change driven by the
   validation state (`Success`/`Warning`/`Destructive`).

`FocusVisualStyle="{x:Null}"` does not "turn off" focus by itself — the style stays
`Focusable`/`IsTabStop`, and the template draws the focus. That is how `CheckBox` (and `SwitchCheckBox`),
`ComboBox`, `RadioButton`/`CardRadioButton`, `TreeViewItem`, `TextBox`, `PasswordBox`,
`GridSplitter`, `DataGridCell`, `ComboBoxItem`/`MenuItem` (`IsHighlighted` highlight),
`DialogHost`, `DrawerHost`, `CrystalWindowCommands`, `DialogHosts`, `Divider`, `PackIcon`,
`ProgressBar`/`ProgressControl` work.

## Who draws the focus

| Control | Mechanism |
| :--- | :--- |
| `Button` (`Primary`, `Outline`, `Secondary`, `Ghost`, `Link`, `Success`) | `Crystal.FocusVisual` adorner (+ `.Compact` for Xs/Sm/IconXs/IconSm), `Destructive` — `.Destructive(.Compact)` |
| `Banner` close button | inherits `Crystal.Button` → `Crystal.FocusVisual` (`IconXs` ⇒ `.Compact`) — was hidden, fixed |
| `CheckBox`, `SwitchCheckBox`, `SwitchCheckBox.GH` | `PART_FocusRing` in the template (`BorderBrush` = `Crystal.Brush.FocusRing`, `Destructive` on error) |
| `ComboBox` | `PART_FocusRing` in `ComboBox.Template`, triggered by `IsKeyboardFocusWithin` + `ComboBoxAssist.ShowFocusRing` (the DataGrid variant has the ring switched off) |
| `ComboBoxItem`, `MenuItem` | `IsHighlighted` highlight (keyboard navigation in menus/lists) |
| `RadioButton`, `CardRadioButton` | `PART_FocusRing` in the template |
| `TreeViewItem` | `PART_FocusRing` in the template |
| `TextBox` | `IsKeyboardFocused`: `SurfaceBorder.BorderBrush` = `TextBoxAssist.FocusedBorderBrush`; with `ShowFocusRing` — `PART_FocusRing`; the `Success`/`Warning`/`Destructive` states change the ring color |
| `PasswordBox` | like `TextBox` (`IsKeyboardFocusWithin`, `PART_FocusRing`, validation states) |
| `DataGrid` cell (`DataGridCell`) | `IsKeyboardFocused`: `PART_CellBorder.BorderBrush` = `DataGridAssist.SelectedCellBorderBrush` |
| `GridSplitter` | `IsKeyboardFocused`: `PART_Track.Background` = `Crystal.Brush.FocusRing`; in the preview layer — a `FocusRing` ring |
| `Expander` header | `Crystal.Expander.Header.FocusVisual` |
| `Tag` | `Crystal.Tag.FocusVisual` (the radius comes from `Tag.FocusRingCornerRadius` via an Adorner) |
| `ListViewItem` | `Crystal.ListViewItem.FocusVisual` |
| `TabItem` | `Crystal.TabItem.FocusVisual` |
| `Snackbar` action / close button | `Crystal.Snackbar.FocusVisual` |
| `Badge`, `Divider`, `PackIcon`, `ProgressBar`, `ProgressControl`, `DrawerHost`, `DialogHost`, `CrystalWindowCommands`, `DialogHosts` | not in the tab order (`IsTabStop`/`Focusable` = False) — they need no focus |
| Internal parts (`ComboBox.InnerTextBox`, `ComboBox.DropDownToggle`, `PasswordBox.InnerRevealTextBox`, `Tag.CloseButton`) | `Focusable`/`IsTabStop` = False — the owner draws the ring (ComboBox, PasswordBox, Tag) |

## Audit and protection

- **Found and fixed:** `Crystal.Banner.CloseButton` — `BasedOn Crystal.Button.Ghost`,
  `Focusable=True`, `IsTabStop=True`, but it locally had `FocusVisualStyle={x:Null}` — the focus
  adorner was lost and the banner close button was invisible to a keyboard user. The setter is removed:
  `Crystal.FocusVisual` is inherited (for `IconXs` — `.Compact`).
- **Test** `tests/Crystal.UI.Tests/AccessibilityFocusTests.cs` —
  `No_tabbable_style_hides_the_focus_visual_without_own_focus_ring`: a style may not at the same time
  hide the adorner (`FocusVisualStyle={x:Null}`), stay in the tab order
  (`Focusable`/`IsTabStop` = True) and draw neither `PART_FocusRing` nor an
  `IsKeyboardFocused`/`IsKeyboardFocusWithin` trigger.
- The presence of the `Crystal.Brush.FocusRing*` tokens is checked by `ThemeTokenParityTests` and
  `ThemeResourceReferenceTests`. `tools/contrast_audit.py` audits the opaque tokens: the text pairs at
  4.5:1 (WCAG AA) and the non-text pairs — `Input`, `Border.Control`, `Ring` on `Background`/`Card` — at
  3:1 (WCAG 1.4.11). The `FocusRing*` brushes carry `Opacity=0.5`, so the script does not compute them.

## Screen reader name (`AutomationProperties.Name`)

Icon-only buttons with no text content have no name for a screen reader unless
`AutomationProperties.Name` is set (WPF does not take `ToolTip` automatically). Names that are set:

| Button | `AutomationProperties.Name` |
| :--- | :--- |
| `Actionbar` close (`PART_CloseButton`) | `{TemplateBinding CloseButtonToolTip}` (`Actionbar.CloseButtonToolTip`) |
| `TextBox` clear (`PART_ClearButton`) | `CrystalStrings.ControlClear` (`Control.Clear`) |
| `ComboBox` clear / search clear | `CrystalStrings.ControlClear` / `CrystalStrings.ComboBoxClearSearch` |
| `PasswordBox` clear / reveal | `CrystalStrings.ControlClear` / `CrystalStrings.PasswordBoxShowPassword` |
| `Snackbar` close (`PART_CloseButton`) | `CrystalStrings.SnackbarDismiss` (`Snackbar.Dismiss`) |
| `TabItem` close (`PART_CloseButton`) | `CrystalStrings.TabCloseTab` (`Tab.CloseTab`) |
| `TabControl` scroll back / scroll forward / add | `TabScrollBackward` / `TabScrollForward` / `TabNewTab` |
| `CrystalWindow` pin / minimize / maximize / restore / close | `WindowPinToolTip` / `WindowMinimize` / `WindowMaximize` / `WindowRestore` / `WindowClose` |
| `Banner` close (in the `Crystal.Banner.CloseButton` style) | `CrystalStrings.DialogClose` (`Dialog.Close`) |
| `Tag` close (in the `Crystal.Tag.CloseButton` style) | `CrystalStrings.TagRemove` (`Tag.Remove`) |
| `DialogHost` close / copy details | `CrystalStrings.DialogClose` / `CrystalStrings.DialogCopyDetails` |

The test `AccessibilityFocusTests.Icon_only_buttons_have_automation_name` checks that each of the
listed `PART_*` buttons has a name in the markup, and
`Screen_reader_names_come_from_CrystalStrings_not_literals` fails on any name typed as a literal in a
theme file: every name is `{x:Static loc:CrystalStrings.*}` (built from `AutomationProperties.Name`,
not only `ToolTip`) or a control's own localized property (`{TemplateBinding CloseButtonToolTip}`).

## Windows High Contrast

`CrystalThemeVariant.HighContrast` is the third theme variant: `Themes/Schemes/HighContrast.xaml` maps every
`Crystal.Brush.*` of the Light/Dark schemes (209 keys, the same set — `ThemeTokenParityTests` checks it) to a
`SystemColors` entry, so the UI follows the Windows High Contrast scheme the user picked:

| Brushes | SystemColors |
| :--- | :--- |
| surfaces (`Background`, `Card`, `Popover`, `Muted`, `Secondary`, `Input`, `ToolTip`, the `*.Subtle` fills, …) | `Window` |
| text (`Foreground`, `*.Foreground`, the text of outlined/subtle tags, the inverted banner icons) | `WindowText` |
| fills, states, icons, dots, focus rings (`Primary`, `Accent`, `Success`, `Destructive`, `Hover`, `Selected`, `FocusRing*`, `Banner.*.Icon`, `Tag.*.Dot`, `Chart.1`) | `Highlight` |
| text on a fill (`Primary.Foreground`, `*.Filled.Foreground`, `Tag.*.Filled.Foreground`, …) | `HighlightText` |
| links and accent text (`Link`, `HotTrack`, `Destructive.Text`, `Actionbar.Destructive.Foreground`) | `HotTrack` |
| muted text (`Muted.Foreground`, `Pale.Foreground`, `Banner.Description`, `Border.Muted`, scroll bar thumb, `Chart.4`) | `GrayText` |
| borders (`Border`, `Border.Primary`, `Border.Control`, every `*.Border`) | `WindowFrame` |

`Crystal.Brush.Overlay` stays black at 50% opacity. To follow the Windows setting on startup:

```csharp
ThemeManager.SetTheme(ThemeManager.GetSystemTheme());   // HighContrast while SystemParameters.HighContrast else Light
```

The scheme is static: the brushes are read when the theme dictionary is created, so a High Contrast switch made
while the application runs needs `ThemeManager.SetTheme(ThemeManager.GetSystemTheme())` again (the
`SystemParameters.StaticPropertyChanged` event is the place to listen). `docs/TOKENS.md` and
`tools/contrast_audit.py` describe the Light and Dark hex values; the High Contrast scheme has no hex values of
its own (`High_contrast_scheme_uses_only_system_colors`).
