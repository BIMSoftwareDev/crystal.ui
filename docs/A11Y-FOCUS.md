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
`DialogHost`, `DrawerHost`, `CrystalWindowCommands`, `DialogHosts`, `Divider`, `PackIcon` work.

Scope of the literal-name guard: `Screen_reader_names_come_from_CrystalStrings_not_literals` covers the
library theme dictionaries only (`src/Crystal.UI/Themes`) — no library theme name is a typed literal: names are `{x:Static loc:CrystalStrings.*}` or a
control's own localized/consumer property (`{TemplateBinding CloseButtonToolTip}` on the
Actionbar close button, `{Binding Label}` on navigation items, the PopupBox toggle name
set in code). The demo application (`src/Crystal.UI.Demo`) and the Revit sample
(`samples/CrystalClashRevitDemo`) are English-only showcase apps: their `AutomationProperties.Name`
literals are hardcoded English, outside the guard's scope and not localized; a consumer who needs a
localized host renames those controls in their own application. (Round-19 F19-A11Y-05.)

## Who draws the focus

| Control | Mechanism |
| :--- | :--- |
| `Button` (`Primary`, `Outline`, `Secondary`, `Ghost`, `Link`, `Success`) | `Crystal.FocusVisual` adorner (+ `.Compact` for Xs/Sm/IconXs/IconSm), `Destructive` — `.Destructive(.Compact)` |
| `Banner` close button | inherits `Crystal.Button` → `Crystal.FocusVisual` (`IconXs` ⇒ `.Compact`) — was hidden, fixed |
| `CheckBox`, `SwitchCheckBox`, `SwitchCheckBox.GH` | `PART_FocusRing` in the template (`BorderBrush` = `Crystal.Brush.FocusRing`, `Destructive` on error) |
| `ComboBox` | `PART_FocusRing` in `ComboBox.Template`, triggered by `IsKeyboardFocusWithin` + `ComboBoxAssist.ShowFocusRing` (the DataGrid variant has the ring switched off) |
| `ComboBoxItem` | `IsHighlighted` highlight + `Crystal.ComboBoxItem.FocusVisualStyle` adorner (keyboard navigation in lists) |
| `MenuItem` | `IsHighlighted` highlight (keyboard navigation in menus) |
| `RadioButton`, `CardRadioButton` | `PART_FocusRing` in the template |
| `TreeViewItem` | `PART_FocusRing` in the template |
| `Slider` | `PART_FocusRing` in the template, triggered by `IsKeyboardFocused` |
| `ToggleButton` | `PART_FocusRing` in the template, triggered by `IsKeyboardFocused` |
| `ListBox` item template | `PART_FocusRing` in the item template, triggered by `IsKeyboardFocused` |
| `ListBox` (container) | `Crystal.ListBox.FocusVisualStyle` adorner |
| `TextBox` | `IsKeyboardFocused`: `SurfaceBorder.BorderBrush` = `TextBoxAssist.FocusedBorderBrush`; with `ShowFocusRing` — `PART_FocusRing`; the `Success`/`Warning`/`Destructive` states change the ring color |
| `PasswordBox` | like `TextBox` (`IsKeyboardFocusWithin`, `PART_FocusRing`, validation states) |
| `DataGrid` cell (`DataGridCell`) | `IsKeyboardFocused`: `PART_CellBorder.BorderBrush` = `DataGridAssist.SelectedCellBorderBrush` |
| `GridSplitter` | `IsKeyboardFocused`: `PART_Track.Background` = `Crystal.Brush.FocusRing`; in the preview layer — a `FocusRing` ring |
| `Expander` header | `Crystal.Expander.Header.FocusVisual` |
| `Tag` | `Crystal.Tag.FocusVisual` (the radius comes from `Tag.FocusRingCornerRadius` via an Adorner) |
| `ListViewItem` | `Crystal.ListViewItem.FocusVisual` |
| `GridViewColumnHeader` | `Crystal.GridViewColumnHeader.FocusVisualStyle` adorner |
| `TabItem` | `Crystal.TabItem.FocusVisual` |
| `Snackbar` action / close button | `Crystal.Snackbar.FocusVisual` |
| `ScrollBar` (and its repeat-button and thumb parts), `Badge`, `Divider`, `PackIcon`, `ProgressBar`, `ProgressControl`, `DrawerHost`, `DialogHost`, `CrystalWindowCommands`, `DialogHosts` | not in the tab order (`IsTabStop`/`Focusable` = False) — they need no focus |
| Internal parts (`ComboBox.InnerTextBox`, `ComboBox.DropDownToggle`, `PasswordBox.InnerRevealTextBox`, `Tag.CloseButton`) | `Focusable`/`IsTabStop` = False — the owner draws the ring (ComboBox, PasswordBox, Tag) |

BCL controls without a Crystal style (unstyled framework controls used as-is) are unsupported-by-theme:
they keep the platform look and are not covered by the focus/contrast guards above (round-15 F15-A11Y-07).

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
  `ThemeResourceReferenceTests`. `tools/contrast_audit.py` audits the text pairs at 4.5:1 (WCAG AA) — including `Link` on Background, Card, Popover, Muted, Background.Inset and Sidebar — the
  non-text pairs (56 pairs in `UI_PAIRS`, `tools/contrast_audit.py`: control borders (`Input`,
  `Border.Control`), rings and focus rings on their surfaces — Background, Card, Popover, Muted,
  Sidebar and Background.Inset — including the `FocusRing.Success`/`Warning`/`Destructive`
  variants on Popover/Muted/Sidebar/Background.Inset, `Input`/`Border.Control` on
  Muted/Background.Inset/Sidebar, the
  scrollbar thumb, the banner icons and the tab indicators) at 3:1 (WCAG 1.4.11), and the
  state pairs: the text on a translucent hover / pressed overlay is composited over its base
  surface (`Primary.Foreground` on `Primary.Hover` over `Primary`, `Foreground` on `Hover` over
  `Card`, …). `Secondary` as a host surface for input borders and links is out of scope:
  Dark `Input` on `Secondary` measures 2.81:1 and Dark `Link` on `Secondary` 4.45:1, below the
  3:1 / 4.5:1 thresholds, so no pair is pinned for `Secondary` and the Dark `Input`/`Link`
  tokens are deliberately not lightened for it (round-22 F22-A11Y-02). The `FocusRing*` brushes
  are opaque; historically, at `Opacity=0.5` (no current site carries that opacity) the ring
  measured 2.16:1 in Light and 1.88:1 in Dark, below the 3:1 the audit enforces.

## Screen reader name (`AutomationProperties.Name`)

Icon-only buttons with no text content have no name for a screen reader unless
`AutomationProperties.Name` is set (WPF does not take `ToolTip` automatically). Names that are set:

| Button | `AutomationProperties.Name` |
| :--- | :--- |
| `Actionbar` close (`PART_CloseButton`) | `{TemplateBinding CloseButtonToolTip}` (`Actionbar.CloseButtonToolTip`) |
| `TextBox` clear (`PART_ClearButton`) | `CrystalStrings.ControlClear` (`Control.Clear`) |
| `ComboBox` clear / search clear | `CrystalStrings.ControlClear` / `CrystalStrings.ComboBoxClearSearch` |
| `PasswordBox` clear / reveal / hide | `CrystalStrings.ControlClear` / `CrystalStrings.PasswordBoxShowPassword` / `CrystalStrings.PasswordBoxHidePassword` |
| `Snackbar` close (`PART_CloseButton`) | `CrystalStrings.SnackbarCloseCommand` (`Snackbar.CloseCommand`) |
| `TabItem` close (`PART_CloseButton`) | `CrystalStrings.TabCloseTab` (`Tab.CloseTab`) |
| `TabControl` scroll back / scroll forward / add | `TabScrollBackward` / `TabScrollForward` / `TabNewTab` |
| `CrystalWindow` pin / minimize / maximize / restore / close | `WindowPinName` / `WindowMinimize` / `WindowMaximize` / `WindowRestore` / `WindowClose` |
| `Banner` close (in the `Crystal.Banner.CloseButton` style) | `CrystalStrings.BannerClose` (`Banner.Close`) |
| `Tag` close (in the `Crystal.Tag.CloseButton` style) | `CrystalStrings.TagRemove` (`Tag.Remove`) |
| `DialogHost` close / copy details | `CrystalStrings.DialogClose` / `CrystalStrings.DialogCopyText` (`Dialog.CopyText`) |
| `ComboBox` search box | `CrystalStrings.ComboBoxSearchTextBox` (`ComboBox.SearchTextBox`) |
| `DataGrid` select-all checkbox | `CrystalStrings.DataGridSelectAll` (`DataGrid.SelectAll`) |
| `PopupBox` toggle (no text) | `CrystalStrings.PopupBoxMoreActions` (`PopupBox.MoreActions`), set in code |

Standalone `PackIcon` / `PackIconContainer` glyphs are decorative by default: without an explicit automation name their peers report no name and do not enter the control tree in any culture (round-19 F19-A11Y-01 — the pre-1.38.0 English `PackIconKind` identifier fallback is gone). Set an explicit name to make a standalone glyph informative. Every icon-only button in the library templates sets its localized `CrystalStrings` name explicitly except the cases the scope sentence above names: navigation items bind the consumer text (`{Binding Label}`, localized by the consumer), the PopupBox toggle name is set in code, and the Actionbar name is localized by a default coercion rather than a template literal, so library chrome is unaffected.

The test `AccessibilityFocusTests.Icon_only_buttons_have_automation_name` checks that each of the
listed `PART_*` buttons has a name in the markup, and
`Screen_reader_names_come_from_CrystalStrings_not_literals` fails on any name typed as a literal in a
theme file: names in markup are `{x:Static loc:CrystalStrings.*}` (built from `AutomationProperties.Name`, not only `ToolTip`), `{TemplateBinding CloseButtonToolTip}` on the Actionbar close button, or the consumer-bound `{Binding Label}` on navigation items; outside markup, the PopupBox toggle name is set in code (`CrystalStrings.PopupBoxMoreActions`, test-pinned) and the Actionbar name is localized by its default coercion, not by a template literal.

### Helper text as the assistive description (`AutomationProperties.HelpText`)

String helper text on the input assists becomes the focused element's
`AutomationProperties.HelpText` description: `TextBoxAssist.HelperText` on `TextBox` and
`PasswordBox` and `ComboBoxAssist.HelperText` on `ComboBox` pass through
`HelperTextToHelpTextConverter`, which forwards only non-whitespace strings. Element
helper content (an icon or a link) shows visually but yields no description, and a
whitespace-only string counts as no helper text on both paths: the `CheckBox` and
`RadioButton` string assists already treated whitespace as absent, and the input
templates collapse a whitespace-only helper row the same way (round-27 F27-CMP-03,
F27-A11Y-03). The three check/radio setters bind the string assists directly (no
converter, no DP coerce callback): each assist DP registers a changed callback that
stores `null` for a whitespace-only string (`CheckBoxAssist.Content.cs`,
`RadioButtonAssist.Content.cs`; round-28 F28-A11Y-02), so a whitespace-only helper
carries no description on either path, code-set or bound (pinned both ways,
round-29 F29-A11Y-01). The converter route and a coerce callback were both tried for
these setters and reverted in round 28 because they flagged PATCH theme-key value
changes; the templates stayed unchanged on purpose.

## Windows High Contrast

`CrystalThemeVariant.HighContrast` is the third theme variant: `Themes/Schemes/HighContrast.xaml` maps every
`Crystal.Brush.*` of the Light and Dark schemes (223 brush keys per scheme = 212 semantic + 11 palette, out of 228 scheme keys in total — the other five are `Crystal.Shadow.Color` and the four `Crystal.Shadow.*` effects; the same set in all three schemes — `ThemeTokenParityTests` checks it) to a
`SystemColors` entry, so the UI follows the Windows High Contrast scheme the user picked:

| Brushes | SystemColors |
| :--- | :--- |
| surfaces (`Background`, `Card`, `Popover`, `Muted`, `Secondary`, `ToolTip`, the `*.Subtle` fills, …) | `Window` |
| text (`Foreground`, `*.Foreground`, the text of outlined/subtle tags, the inverted banner icons) | `WindowText` |
| fills, states, icons, dots, focus rings (`Primary`, `Accent`, `Success`, `Destructive`, `Hover`, `Selected`, `FocusRing*`, `Banner.*.Icon`, `Tag.*.Dot`, `Chart.1`) | `Highlight` |
| text on a fill (`Primary.Foreground`, `*.Filled.Foreground`, `Tag.*.Filled.Foreground`, …) | `HighlightText` |
| links and accent text (`Link`, `Chart.2`, `Destructive.Text`, `Actionbar.Destructive.Foreground`) | `HotTrack` |
| muted text (`Muted.Foreground`, `Pale.Foreground`, `Banner.Description`, `Border.Muted`, scroll bar thumb, `Chart.4`) | `GrayText` |
| borders (`Input`, `Border`, `Border.Primary`, `Border.Control`, every `*.Border` except `Border.Muted` below) | `WindowFrame` |
| skeleton placeholder (`Skeleton`) | `Control` |

`Crystal.Brush.Overlay` stays black at 50% opacity. To follow the Windows setting on startup:

```csharp
ThemeManager.SetTheme(ThemeManager.GetSystemTheme());   // HighContrast while SystemParameters.HighContrast else Light
```

The scheme is static: the brushes are read when the theme dictionary is created, so a High Contrast switch made
while the application runs needs `ThemeManager.SetTheme(ThemeManager.GetSystemTheme())` again (the
`SystemParameters.StaticPropertyChanged` event is the place to listen). `docs/TOKENS.md` and
`tools/contrast_audit.py` describe the Light and Dark hex values; the High Contrast scheme has essentially no hex values of
its own — the two `#000000` exemptions are `Crystal.Brush.Overlay` and `Crystal.Shadow.Color` (`High_contrast_scheme_uses_only_system_colors`). This check is structural: it pins SystemColors-only membership plus the Window, WindowText, Highlight and HighlightText mappings,
not legibility in any real user scheme — muted text deliberately follows
`GrayText`. Legibility in the user's own contrast theme stays a manual-pass item (step 3 below).

Palette synthesis in High Contrast: the HC scheme defines no `Crystal.Palette.*` colors, so
`EnsurePaletteBrushes` synthesizes every `Crystal.Brush.Palette.*` brush from system colors when an
HC theme is built — `Neutral` shades 6 and above map to `WindowText`, `Neutral` shades below 6 to
`GrayText`, and every other hue and shade collapses to `Highlight` (`HighContrastPaletteColor`).
Distinct palette hues therefore disappear in HC by design; a consumer who needs distinguishable hues
in HC defines their own brushes on top of the HC scheme. The synthesis traces once per process
(`Trace.TraceWarning`) when it first engages, so a silent collapse is discoverable at runtime.
(Round-19 F19-DSGN-03.)

## Manual pass on Windows (checklist)

The automated coverage includes the contrast pairs (text, non-text and the composited state pairs, computed by `tools/contrast_audit.py` in CI rather than by the C# suite) and the
screen-reader names of the icon-only buttons, the names that come from the resource strings, and the rule
that a tabbable style cannot hide its focus visual. The tab order of the header and the dialogs and the
rendered focus ring are checked by hand — that is what this pass is for. What the tests cannot judge is how
the UI is actually used by a person through the assistive technology of Windows. Run this pass on a Windows 10/11 machine before a
release that touches the chrome, the dialogs, the inputs or a theme:

1. **Narrator** (`Win+Ctrl+Enter`), with the demo application open:
   - the window header reads the pin, minimize, maximize and close buttons with their names and states
     (`ToggleButton` of the pin reads its on/off state);
   - a dialog reads its title, the message, the accept / reject / cancel buttons and the close button
     in that order, and the focus lands on the accept button;
   - the `ComboBox` reads the search box and the "no results" state, the clear buttons read "Clear";
   - a `DataGrid` with the empty state reads the EmptyText; a `Snackbar` reads its message and its Dismiss
     button;
   - navigation: activating a `SideNavigation` / `NavigationRail` item reads as selected (the
     toggle state and the selection agree); when the host cancels a selection
     (`WillSelectNavigationItemCallbackAsync` returns `false`) the toggle re-reads as unselected;
    - the window pin button reads as "Pin window" in both states, with its on/off toggle state
      carrying the pinned state (its tooltip reads "Keep on top" while unpinned and "Remove from
      top" while pinned); after a runtime culture switch the untouched pin keeps the old
     language until the next toggle or template re-apply (accepted freeze — see
     `docs/LOCALIZATION.md`), so record the re-read on toggle, not on the switch itself;
   - the `PopupBox` toggle reads its visible text when it has one, and its localized name after
     the popup reopens in a new culture;
   - the `ComboBox` "no results" state and the `DataGrid` empty text cycle their live-region
     text across a dispatcher tick as they appear (round-13 F13-A11Y-02), so the empty and
     restored values are separate announcements; verify both with a screen reader in this pass.
      The `Snackbar` message now cycles its text through empty on activation (round-15 F15-A11Y-02,
      the ComboBox pattern) instead of relying on the reveal flip alone, but confirm its announcement
      by ear here and record the outcome — until this pass records it, treat Snackbar announcement as
      unverified, not guaranteed. The `Banner` message cycles its string header/content through empty on
      open, and once on its first Loaded when it starts open, the same way (round-20
      F20-A11Y-01, round-21 F21-A11Y-03); confirm its announcement by ear here too — until
      this pass records it, treat Banner announcement as unverified, not guaranteed. The
      `TextBox`, `PasswordBox` and `ComboBox` validation error text cycles through empty on
      the `PART_ValidationError` Polite live region when an error appears or changes
      (round-21 F21-A11Y-01); confirm a validation announcement by ear here too. Element
      (non-string) `Banner` header/content and `SnackbarMessage` title/content do not cycle
      and rely on the visibility flip alone.
   - no element is read twice and no decorative icon is read at all.
2. **Keyboard only** (no mouse): reach every command of the header, the drawer, the dialog buttons, the
   `ComboBox` popup, the `DataGrid` and the `Snackbar` dismiss; Escape closes a dialog, Enter confirms it,
   Space toggles the pin and the check boxes; the focus ring is always visible on the focused element.
3. **Windows High Contrast** (Settings → Accessibility → Contrast themes, "High Contrast Black" and
   "High Contrast White", then "Night sky"): start the demo with `ThemeManager.SetTheme(ThemeManager.GetSystemTheme())`,
   repeat steps 1–2, check that no text disappears on a same-colored fill (the "text on a fill" keys map to
   `HighlightText`, the muted text to `GrayText`) and that the focus ring stays visible.
4. **Text scaling**: 200% (Settings → Accessibility → Text size) and WPF DPI 150%/200% — the header, the
   dialog buttons and the `ComboBox` dropdown hold their content, nothing clips.
5. **Reduced motion**: Settings → Accessibility → Visual effects → Animation effects off (and a
   `SystemParameters.ClientAreaAnimation == false` check) — while the setting is off, the theme zeroes the
   finite `Crystal.Motion.*` duration tokens, so transitions complete instantly; the indeterminate progress
   animation keeps its duration, because a progress indicator that does not move tells the user nothing. The runtime switch reaches
   storyboards created after it (templates are not re-applied retroactively): running animations finish
   at their original duration — only `DialogHost`/`DrawerHost` storyboards pick the new durations up
   live via `DynamicResource` (round-15 F15-A11Y-04). An application reacting to the OS animation setting at runtime must therefore
   re-create its controls (rebuild the visual tree or re-apply the theme) for already-created controls
   to pick the change up (round-19 F19-DSGN-02). Keyframe timelines (`KeyTime`/`BeginTime` in the
   Expander, Badge, DialogHost and indeterminate-progress templates) are exempt from the zeroing:
   they do not resolve `Crystal.Motion.*` tokens, so a control created after the runtime toggle still
   runs those short keyframe fades (round-20 F20-DSGN-01). The timeline literals are pinned exactly
   by `DirectionalMarginTokenCompletenessTests`; converting them to token-driven animations would be
   a deliberate future rework, not an oversight.
   A spinning `PackIcon` is not an exception: its spin is consumer-enabled
   (`Spin`/`SpinDuration`), but while the motion tokens are zeroed it never starts, and a
   mid-session OS toggle stops a running spin live via `ReducedMotionRefreshed` (round-20
   F20-A11Y-04, code round-10 F10-A11Y-07). Under reduced motion a spinner PackIcon stands
   still; do not stop it redundantly in consumer code.
6. **Screen reader off, high zoom**: 200% browser zoom is not applicable to WPF; the Windows Magnifier
   (`Win++`) follows the focused element.

Record one row per run in the manual-pass log below (date, Windows build, theme, runner name); the
automated part of the checklist is `AccessibilityFocusTests` and `tools/contrast_audit.py`.

### Manual-pass log

Until a row exists, the manual claims in this document — Narrator announcement of the `Snackbar`, `Banner` and validation messages (step 1), keyboard reach and the rendered focus ring (step 2), legibility in a real user High Contrast scheme (step 3), text scaling and DPI clipping (step 4), reduced-motion runtime behavior (step 5) and Magnifier focus following (step 6) — remain scoped to automated verification and are unverified by hand (round-19 F19-A11Y-02, round-21 F21-A11Y-02).

| Date | Windows build | Theme | Runner | Result |
| :--- | :--- | :--- | :--- | :--- |
| — | not yet run (2026-12-28) | — | — | pending: steps 1–6 on a Windows machine against the demo (human-owned) |

### Manual-pass checklist (round-22 F22-A11Y-01)

The steps above are defined by the following concrete items (demo app, Windows 10/11).
Record per item: pass/fail + what Narrator actually said.

**Step 1 — Narrator (announcements by ear; the score-capping items)**

1. Validation: submit an invalid TextBox, PasswordBox and ComboBox in the demo; each
   error text is announced once on appear and once on change to a different message;
   clearing the error is silent; with `ShowValidationError=false` nothing is announced.
   (Closes the ear-check for F21-A11Y-01.)
2. Banner: a banner open at first display (demo `BannerView`, default-open) announces
   its string header/content; a banner toggled closed–open announces again; a banner
   with element (non-string) header announces or is recorded as the known flip-only
   limitation.
3. Snackbar: two queued messages announce separately, in order, including the second
   message (queue re-activation cycle); dismiss button named.
4. Window chrome: Tab/Narrator order pin — minimize — maximize/restore — close;
   pin reads "Pin window" (EN resx `Window.PinName`) with toggle on/off, tooltip
   "Keep on top"/"Remove from top" follows state; repeat in Russian after a runtime
   culture switch and confirm the name re-reads after the next toggle (documented
   freeze), recording both readings.
5. ComboBox no-results and DataGrid empty state: both the empty and the restored text
   announce as separate messages (cycle verified by ear, not just by the automation
   facts).
6. Navigation: SideNavigation and NavigationRail item selection reads
   selected/unselected agreeing with the visual toggle; host-cancelled selection
   re-reads unselected; **record what a label-less SideNavigation item reads as**
   (F22-A11Y-03 — expected since round-22: the synthesized positional name,
   "Navigation item N of M" in English, the same localized string NavigationRail uses).
7. Dialog: title, message, accept/reject/cancel, close read in order with initial
   focus on accept; Tag close and TabItem close read their localized names; no
   decorative `PackIcon` is read anywhere; nothing is read twice.

8. Helper text description: focus a demo field with string helper text (TextBox,
   PasswordBox, ComboBox) and record that the helper reads as the field's
   description; the Input demo's 'Element helper' field (`TextBox_HelperElement`,
   HelperText set as element content) records no description; its 'Whitespace
   helper' field (`TextBox_HelperWhitespace`, whitespace-only HelperText) records
   neither a description nor a visible row (round-28 F28-A11Y-03; both fields
   pinned by `Sample_readme_names_the_real_controls`, round-29 F29-A11Y-02).

**Step 2 — Keyboard only**

9. Tab order through header (incl. pin Space-toggle), drawer, dialog buttons,
   ComboBox popup, DataGrid, Snackbar dismiss, Tag/Tab close buttons; focus ring
   visibly rendered on every stop (not just style-set).
10. **Slider: Tab into and through the Slider — confirm exactly one stop (the
   Slider) and that no invisible stop exists on the track parts** (F22-A11Y-04);
   arrows/PageUp adjust value.
11. Escape closes dialog/drawer/popup; Enter confirms dialog; Space toggles pin and
    checkboxes; DrawerHost/DialogHost return focus to a still-visible element after
    close (focus-restore helper behavior).

**Step 3 — High Contrast (Black, White, Night sky)**

12. Start demo via `ThemeManager.SetTheme(ThemeManager.GetSystemTheme())`; repeat
    items 1–2 spot checks: no text on same-color fill (HighlightText keys), muted
    text (`GrayText`) still legible at body size, focus ring visible on
    Background/Card surfaces, charts/palette collapse acceptable and the one-time
    `TraceWarning` palette-synthesis note observed in output. Record per-scheme
    results separately — GrayText legibility is the known manual-only risk.

**Step 4 — Text scaling / DPI**

13. OS text size 200% and WPF DPI 150%/200%: header buttons, dialog buttons, ComboBox
    dropdown, validation error text all unclipped; error presenter wrapping does not
    overlap the input.

**Step 5 — Reduced motion**

14. With OS animations off: token-driven transitions instant; toggle the setting
    mid-session and record that already-created controls keep original durations
    except DialogHost/DrawerHost storyboards; a spinner PackIcon does not spin while
    reduced motion is on (stopped live on toggle); indeterminate progress keeps moving. (This step was
    unnamed in the unverified scope sentence before round-22 F22-A11Y-01.)

**Step 6 — Magnifier**

15. `Win++` at 200%+: lens/cursor follows focus through header tab order, dialog
    open/close focus moves, and validation-error appearance does not strand the lens.

Log one row per run (date, Windows build, theme incl. HC scheme, runner, per-item
pass/fail) in the manual-pass log above; until a row exists the manual claims in
this document remain unverified by hand.

