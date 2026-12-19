# Changelog

The format is [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), versions follow [SemVer](https://semver.org/).

## [Unreleased]

### Breaking
- The default UI language is **English** (it was Russian in 1.1.0): the neutral resource is
  `Resources/Strings.resx`, Russian moved to the satellite `Resources/Strings.ru.resx`, and the assembly
  declares `[assembly: NeutralResourcesLanguage("en")]`. An application that wants Russian sets
  `CultureInfo.CurrentUICulture` to `ru-RU` (see `docs/LOCALIZATION.md`); a culture
  without a satellite now gets English instead of Russian. The public API is unchanged — the next release
  is **1.2.0** (`docs/SEMVER.md` records the deliberate exception).

### Changed
- Accessibility: the 16 screen-reader names (`AutomationProperties.Name`) that were English literals in
  the theme XAML are now localized — \`Control.Clear\`, \`ComboBox.ClearSearch\`, \`Dialog.CopyDetails\`,
  \`PasswordBox.ShowPassword\`, \`Snackbar.Dismiss\`, \`Tab.CloseTab\`, \`Tab.ScrollBackward\`,
  \`Tab.ScrollForward\`, \`Tab.NewTab\`, \`Window.Minimize\`, \`Window.Maximize\`, \`Window.Restore\`,
  \`Window.Close\`, \`Tag.Remove\` (plus \`Dialog.Close\` for the dialog and banner close buttons), 14 new keys in
  all 21 languages and 14 new \`CrystalStrings\` properties; the new test
  \`AccessibilityFocusTests.Screen_reader_names_come_from_CrystalStrings_not_literals\` fails on any literal
  name left in a theme file.
- Contrast (WCAG 1.4.11, 3:1 for non-text): `Crystal.Brush.Input` raised in both themes (Light
  `Neutral.7`, Dark `Neutral.8`), new `Crystal.Brush.Border.Control` used by the Outline button frame, and
  new `Crystal.Brush.Link` (Light `Blue.5`, Dark `Blue.4`) used by `Crystal.Button.Link` — it was
  4.08:1 in Dark. `tools/contrast_audit.py` now also audits the non-text pairs at 3:1.

### Added
- Tests: behaviour tests for `DialogHost` (defaults, `IsOpen`), `DrawerHost` (open/toggle/close-all
  bookkeeping), `DataGridAssist` and `TreeViewAssist` attached properties and `SideNavigation`
  (`ControlBehaviourTests`); CI gained a "Test gates" step that reads the trx counters into the job
  summary, fails on any skipped / failed / timed-out test and keeps the best of the coverage files above a 50 %
  line-coverage floor (measured: 54.4 % on net8, 47.6 % on net48).
- `CrystalWindow.ShowPinButton` — a pin toggle in the window header, **on by default** (`ShowPinButton="False"`
  hides it), bound to `Window.Topmost`: a pinned window stays above all other windows. When checked the toggle
  turns primary-colored and its icon switches from `Pin` to `PinOff`; the tooltip switches between
  "Keep the window on top" and "Stop keeping the window on top" (`CrystalStrings.WindowPinToolTip`,
  `CrystalStrings.WindowUnpinToolTip` — `Window.PinToolTip` / `Window.UnpinToolTip` in all 21 languages).
  The toggle is the one focusable caption button (Tab reaches it, Space toggles); a plain `Topmost="True"` also
  works without it.
- `ThemeManager.Subscribe(Action<CrystalThemeChangedEventArgs>)` — a theme-change subscription held weakly
  (a forgotten unsubscribe does not keep a window or pane alive); returns an `IDisposable` token; three tests
  and the API snapshot entry.
- `Microsoft.VisualStudio.Threading.Analyzers` with `VSTHRD100` (avoid `async void`) as a build error; the two
  existing event/command handlers carry a justified `#pragma warning disable VSTHRD100`; the other threading
  rules are `NoWarn`-ed (they target JoinableTaskFactory users).
- Two more visual scenes with baselines: "inputs" (TextBox, PasswordBox, switch, CheckBox, ComboBox, buttons)
  and "content" (Card, TabControl, ListView, ProgressBar), Light and Dark (`tests/Crystal.UI.Tests/VisualBaselines/`).
- `python tools/trim_icons.py --subset Name1,Name2 [--out FILE]` — a trimmed `Icons.json` with only the named
  icons for a size-sensitive private build; `docs/REVIT-PLUGIN.md` notes it in "Packaging the plugin".
- `.github/CODEOWNERS` (default owner).
- Translated READMEs: `README.ru.md`, `README.zh-Hans.md`, `README.zh-Hant.md`, `README.de.md`, `README.fr.md`,
  `README.es.md`, `README.it.md`, `README.ja.md`, `README.ko.md`, `README.pl.md` and `README.pt-BR.md` with a
  language switcher on every README
  (`ReadmeLocalizationTests` keeps the section structure in sync with `README.md`; `EnglishOnlyTests` allows
  `README.ru.md` as the second Russian file after `Strings.ru.resx`).
- Twenty UI languages besides English: the satellites `Resources/Strings.ru.resx`, `Strings.de.resx`,
  `Strings.fr.resx`, `Strings.it.resx`, `Strings.es.resx`, `Strings.pt.resx` (Portugal), `Strings.pt-BR.resx`
  (Brazil), `Strings.pl.resx`, `Strings.cs.resx`, `Strings.hu.resx`, `Strings.nl.resx`, `Strings.tr.resx`,
  `Strings.sv.resx`, `Strings.da.resx`, `Strings.nb.resx`, `Strings.fi.resx`, `Strings.ja.resx`, `Strings.ko.resx`,
  `Strings.zh-Hans.resx`, `Strings.zh-Hant.resx` (the full set of the 17 localized strings each); the culture
  switch is covered by `Satellite_culture_switches_the_strings`, the Brazil/Portugal difference by
  `Brazilian_portuguese_overrides_generic_portuguese`, the key parity of every satellite by
  `Every_satellite_declares_the_same_keys_as_the_neutral_resource`.
- Visual goldens for the 30 pages of the demo application (`tests/Crystal.UI.Tests/VisualBaselines/views/`,
  light theme) — a regression inside a single page is caught, not only in the three scenes; the demo app is
  net8.0-windows, so these cases run on that target framework only.
- `TypeInitializerTests` — the static constructor of every public type is run, and `Every_demo_view_has_a_scene`
  — a new demo page without a golden fails the test run.

### Changed
- The demo application screenshots in the READMEs (`docs/1.png`..`docs/6.png`) are now English renders of the
  demo pages (Home, Button, Card, Input, TreeView, Snackbar — the same images as the visual baselines), one
  set for every language.
- The default UI language is now **English**: the neutral resource is `Resources/Strings.resx` (English),
  Russian is the satellite `Resources/Strings.ru.resx`, and the assembly declares
  `[assembly: NeutralResourcesLanguage("en")]`. A culture without a satellite now gets English strings;
  an application that wants Russian sets `CultureInfo.CurrentUICulture` to `ru-RU` (see `docs/LOCALIZATION.md`).
- The visual regression test is now `Scene_matches_baseline(scene, variant, dpi)` over the three scenes
  (8 cases: showcase 4 + inputs 2 + content 2).
- Tests run without a shadow-copy AppDomain on .NET Framework (`xunit.runner.json`: `appDomain: denied`,
  `parallelizeTestCollections: false`) — the net48 test host no longer hangs after the last test.

### Fixed
- `DataGridAssist` threw `TypeInitializationException` when its static constructor ran: after the class was
  split into partial files, dependency-property registrations in `DataGridAssist.Chrome.cs` and
  `DataGridAssist.Columns.cs` read the boxed `_trueBox`/`_falseBox` fields before `DataGridAssist.cs`
  initialized them (boxed bool defaults are now literals).

## [1.0.0] — 2025-12-15 (upstream andreev777)

The first public Crystal.UI release: the design system (Palette → Schemes → Metrics, `CrystalTheme`,
`BaseRadius`), 219 public types, `CrystalWindow` with `DialogHost`/`Snackbar`/`Banner`, 59 converters,
1540 Lucide icons, the demo application.
