# Audit round 6 — Crystal.UI fork — the design system and the library, by role, with a follow-up plan

Date: 2026-12-23. Subject: the fork `https://github.com/BIMSoftwareDev/crystal.ui`, branch `develop`,
commit `3d12b50` = the annotated tag `v1.3.2` = `origin/main`. Baselines:
[AUDIT-2026-12.md](AUDIT-2026-12.md) (round 1), [AUDIT-2026-12-round2.md](AUDIT-2026-12-round2.md)
(round 2), [AUDIT-2026-12-round4.md](AUDIT-2026-12-round4.md) (round 4), [AUDIT-2026-12-round5.md](AUDIT-2026-12-round5.md)
(round 5 — closed except `F5-OPS-01`).
Method: thirteen read-only role auditors worked in parallel on the checkout at `3d12b50` with the previous
audits as context. Seven roles continue round 5 (architect, designer, QA, devops, docs, consumer, upstream);
six are new for a design-system audit (component engineer, accessibility engineer, content designer,
localization engineer, performance engineer, product manager). Five auditors hit the run's usage limit and
were resumed in their own conversations. No file of the repository was changed during the audit.

What is new since round 5: the releases 1.3.0, 1.3.1 and 1.3.2 (annotated tags on `main`, each with a
GitHub Release and three assets — the library nupkg, the snupkg and the templates nupkg), the `net10.0-windows`
asset released, the pack-job check that `lib/` carries the three target frameworks the template can emit,
`bump_version.py --check` refusing pending notes over a dated section, `BaselineInventoryTests`, the
framework-invariant public API snapshot (5809 lines: sealed/abstract, base type and interfaces, dependency
property defaults, `[Obsolete]`, default parameter values), the preview CSS and the seven re-rendered
images, the branch cleanup (only `develop` and `main`), issues enabled, and the round-5 leftovers closed
(`F5-QA-05`, `F5-DS-08`, `F5-ARCH-02`, `F5-CON-01`, `F5-CON-10`).

## 0. Summary

**Verdict.** The library is well built and honest about what it does; what a design-system audit finds is
the seam between the mechanisms and the truth: the gates that look automatic are partly hollow (the focus
guard matches the attribute form only, the icon-only guard is a hand list, the High Contrast theme is never
instantiated by a test), the accessibility layer has three visible holes in High Contrast and the focus
ring, the token layer has scales that nothing uses (`Crystal.Spacing.*`, the radius scale, half the motion
timings) and keys that do not resolve, and the two places that decide whether the product is usable at
all — the generated `.addin` and the nuget.org publication — are broken or open.

No P0. **145 findings: P0 0, P1 19, P2 71, P3 55** across 13 roles.

| Axis (auditor) | Round 5 | Now | Why |
| --- | ---: | ---: | --- |
| Architecture / code quality (architect) | 8/10 | 7/10 | token and scheme parity is clean (211 keys in all three schemes, 0 hex literals outside the tokens, no removed API 1.2.0 → 1.3.2); the XAML namespace does not map `Crystal.UI.Controls` (the README quick start does not compile), 4 of 295 `CrystalThemeKeys` constants and 33 motion literals in code-behind break the "tokens everywhere" claim |
| Design system (designer) | 7/10 | 7/10 | three schemes with identical key sets, generated `TOKENS.md` green; the radius scale and `Crystal.Spacing.*` are documented scales nobody uses, 10 of 68 metrics are dead, the Warning banner icon is 2.92:1 |
| Component engineer (new) | — | 6/10 | focus ring never shown on CheckBox/Switch, `SnackbarMessage.Title` never rendered, Tag hover/pressed never shown, `ButtonAssist.IconForeground`/`TextMargin` ignored, `Slider`/`ListBox`/`DatePicker`/`Calendar`/`RichTextBox` unstyled |
| Accessibility (new) | — | 6/10 | High Contrast header/row text on `Highlight`, a local `Foreground` beating `State.Foreground` (Dark Actionbar close pressed 2.94:1), no live region for Snackbar/Banner, `contrast_audit.py` audits 13 hand-listed pairs and no High Contrast at all, reduced motion ignores `ClientAreaAnimation` in 64 places, targets under 24×24 |
| QA / regression protection | 7/10 | 6/10 | the round-5 gates work (367/318/318, per-TFM coverage floors, 50 baselines, snapshot 5809 lines); three guards are hollow (focus attr-only, icon hand list, static-resource keys `Crystal.*` only), High Contrast and the dialog window are never instantiated, `protected` members are outside the snapshot |
| Performance engineer (new) | — | 5/10 | theme budget 34×/73× the recorded value, the 50 ms floor cancels the relative window budget on net8/net48, the net10 column in `PERF.md` contradicts its own assertion, one measurement on a noisy runner, no control/virtualization/memory benchmarks, a second theme is built inside Revit |
| Localization / i18n (new) | — | 8/10 | 21 resx × 31 keys with full parity and placeholder checks, 27 `x:Static` bindings; `LOCALIZATION.md` is stale in five places, `{0:0}%` ignores `PercentPositivePattern`, one Japanese string is wrong, no placeholder parity test |
| Content design / UX writing (new) | — | 6/10 | library strings are clean and localized; the demo teaches installing the upstream package and links the upstream repo, four labels for one dialog button, "Show password" never becomes "Hide password", "Example button" tooltips, no empty state on the template's results list |
| Docs / DX | 7/10 | 7/10 | generators and indexes honest (5/5 `--check`, 0 broken links, 12 READMEs in sync); `RELEASE.md` contradicts the 1.3.0 CI, the quick-start commands do not run from the root, `REVIT-PLUGIN.md` carries pre-round-5 numbers, `MIGRATION.md` stops at 1.2.0 |
| Consumer — Revit plugin developer | 7/10 | 6/10 | all four template variants build in CI and the packages are in the release; the generated `.addin` does not load (`%APPDATA%`), the async recipe contradicts the Revit API (no `ExternalEvent`/`Idling`), the template's `RelayCommand` has an empty `CanExecuteChanged`, `ClashResultsWindow` is dead code, no Revit 2026 manifest |
| Product manager (new) | — | 6/10 | strong, honestly documented engineering; no package on nuget.org (the name is upstream's), no roadmap/known issues, no positioning or competitor comparison, the nupkg carries no LICENSE/NOTICE, release notes are an audit register |
| DevOps / release / supply chain | 7/10 | 6/10 | provenance attestations exist, all actions are SHA-pinned, the version/tag/CHANGELOG gates work; the "release is complete" gate is open via `ALLOW_UNPUBLISHED_RELEASE=true`, no ruleset on branches/tags, Dependabot alerts off, releases mutable, no SBOM, `vv1.3.2` passes the tag parser |
| Upstream / open-source maintainer | 4/10 | 6/10 | community files, tags, releases and fork attribution are in order (the round-5 upstream PR stack is gone); the upstream policy is unwritten and `RELEASE.md` points at the deleted `upstream-pr` branch, the private security advisory channel is off, bus factor 1 |

**Severity totals:** 145 findings — P0 0, P1 19, P2 71, P3 55.

The nineteen P1s:

1. **F6-CON-01 / F6-CON-02** — the generated `.addin` uses `%APPDATA%` (Revit does not expand variables) and a
   folder the guide does not create, and the async recipe does the Revit API work in `Task.Run` without
   `ExternalEvent`/`Idling`.
2. **F6-A11Y-01 / F6-A11Y-02 / F6-A11Y-03** — High Contrast still paints `WindowText` on `Highlight` for grid
   and list headers; a local `Foreground` beats the `State.Foreground` trigger (Dark Actionbar close pressed
   2.94:1); Snackbar and Banner are not announced by a screen reader.
3. **F6-CMP-01 / F6-CMP-02** — the focus ring is never visible on `CheckBox`/`SwitchCheckBox`,
   `SnackbarMessage.Title` is never shown.
4. **F6-QA-01 / F6-QA-02** — the focus guard matches the attribute form only (1 block of 242; 24 use a
   `Setter`, including a tabbable `GridSplitter`), and the icon-only guard is a hand list that misses the
   dialog close button.
5. **F6-PERF-01 / F6-PERF-02 / F6-PERF-03** — the theme budget is 34×/73× the recorded value, the 50 ms floor
   cancels the relative window budget, and the published net10 column would fail its own assertion.
6. **F6-OPS-01 / F6-UP-01 / F6-UP-02 / F6-PM-01** — the release-complete gate is open while nuget.org is 404
   and the name is upstream's; the upstream policy is unwritten and points at a deleted branch; the private
   vulnerability reporting channel is disabled.
7. **F6-ARCH-01 / F6-DOCS-01 / F6-UXW-01** — the XAML namespace does not map `Crystal.UI.Controls` (the
   quick-start `<crystal:CrystalWindow>` does not compile), `docs/RELEASE.md` contradicts the 1.3.0 CI, and
   the demo installs the upstream package and links the upstream repository.

## 1. Inventory (facts at `3d12b50`)

- 706 files, 414 `.cs`, 119 `.xaml`, 21 `.resx` (21 UI languages, English default), 36 `.md` (12 READMEs,
  15 guides), 3 workflows (CI, CodeQL, Publish manual), 2 branches (`develop`, `main`), 5 annotated release
  tags `v1.1.0` … `v1.3.2`, one inherited lightweight tag `Latest`; 131 commits ahead of `upstream/main`
  (`db199fa`, ancestor).
- Tests: 367 on net8.0-windows, 318 on net10.0-windows and net48; 50 golden baselines; the public API
  snapshot has 5809 lines; coverage floors 50 / 45 / 45 %.
- Tokens: 211 `Crystal.Brush.*` keys and 286 palette colours in each of Light, Dark, HighContrast; 68
  metrics; 37 radius constants; 4 shadows; 4 motion tokens.

## 2. Round 5 — closure status

Round 5 is closed except `F5-OPS-01` (no `NUGET_API_KEY` secret; the packages are GitHub Release assets).
The round-6 auditors found no regression of a closed round-5 finding; the items below are new defects or
incomplete fixes (noted as such where relevant: `F6-A11Y-01` is an incomplete `F5-DS-02`, `F6-OPS-08` a
partial `F5-OPS-08`, `F6-UXW-02` a leftover of `F5-DOC-03`, `F6-UXW-07` a leftover of `F5-CON-02`,
`F6-UP-06` a leftover of `F5-DOC-03`).

## 3. Findings register

### 3.1 Architecture / code quality (architect) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-ARCH-01 | P1 | The XAML namespace `http://schemas.crystalui.dev/xaml` maps only the empty `Crystal.UI` namespace: `Crystal.UI.Controls`, the converters and the localization are not mapped, so `<crystal:CrystalWindow>` from the README quick start does not compile | 241 files in `Controls`, the `XmlnsDefinition` attributes in `src/Crystal.UI/Properties`; add the missing mapping and a compile-time smoke |
| F6-ARCH-02 | P2 | 4 of 295 `CrystalThemeKeys` constants point at keys that do not exist (`Badge.MinHeight`, `Brush.Skeleton`, `FontFamily.Brand`, `Motion.Shimmer`); `Motion` has no `Instant`/`Long` | `CrystalThemeKeys.cs`; fix or delete, add a test that resolves every constant |
| F6-ARCH-03 | P2 | Public `SideNavigation`, `NavigationRail`, `ListSortDirectionIndicator`, `Snackbars` set `DefaultStyleKey` to themselves but none of the 72 theme dictionaries has a style or template for them; `PART_NavigationItemsControl` does not exist in XAML | `src/Crystal.UI/Controls/Navigation/*`; add the templates or drop the promise |
| F6-ARCH-04 | P2 | Motion tokens bypassed from code-behind: 33 `TimeSpan.From*` literals in 16 control files (220/150, 300/250/40, 200 …); the guard scans only `*.xaml` | `src/Crystal.UI/Controls/**/*.cs`; use the tokens, extend the guard to `.cs` |
| F6-ARCH-05 | P2 | `PaletteBrush` / `DisplayPaletteBrush` in High Contrast produce `Crystal.Brush.Palette.*` keys the HC scheme does not define (0 `Crystal.Palette.*` keys) | `Themes/HighContrast.xaml`; map to `SystemColors` or fail loudly |
| F6-ARCH-06 | P2 | `CrystalTheme.Theme` is a static proxy around `ThemeManager`: the constructor calls `ThemeManager.SetTheme` (a global side effect from a constructor) | `Theming/CrystalTheme.cs`; remove the proxy or make it pure |
| F6-ARCH-07 | P3 | 39 public types are mentioned nowhere (31 of 59 converters and others); file-name typos; `Crystal.UI.Internal.ClearText` sits in the API snapshot despite `SEMVER.md` | make internal or document; fix the names |
| F6-ARCH-08 | P3 | Duplicate `x:Key`s in the merged theme tree: `BooleanToVisibilityConverter` in 9 files, `TextVisibilityConverter` in 2 | one shared resource dictionary |
| F6-ARCH-09 | P3 | `SharedResourceDictionary`: a static `DependencyObject` probe with a `[ThreadStatic]` cache and no eviction | `Theming/SharedResourceDictionary.cs` |
| F6-ARCH-10 | P3 | Stale XML docs: `IncludeControls` promises `Themes/Controls.xaml` (the file is `Themes/Crystal.Defaults.xaml`), a double `<summary>` on `PaletteBrushes` | fix the texts |

### 3.2 Design system (designer) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-DSGN-01 | P2 | Light: the Warning banner icon `#BF8700` on `#FFF8C5` is 2.92:1 (< 3:1) and is not in `contrast_audit.py` | `Palette.Light.xaml` + `Banner.xaml`; darken the icon, add the pair |
| F6-DSGN-02 | P2 | High Contrast: `Logo.xaml` references 18 `Crystal.Palette.*` keys the HC scheme does not define; the HC gate checks only `Crystal.Brush.*` | `Logo.xaml`, `ThemeTokenParityTests`; define or re-point, widen the gate |
| F6-DSGN-03 | P2 | `Button.xaml:196` references the non-existent key `ToolTipInitialShowDelay` (the reference test skips non-`Crystal.` keys) | fix the key, widen the reference test |
| F6-DSGN-04 | P2 | The radius scale (37 constants, 74 uses) is missing from `docs/TOKENS.md` although `Crystal.Radius.*` is a claimed layer | `gen_tokens_doc.py`; list it |
| F6-DSGN-05 | P2 | 10 of 68 metrics are dead; values duplicated in C# diverged: `InitialShowDelay` 150 (token) vs 250 (`ToolTipAssist`) | delete the dead, use the token |
| F6-DSGN-06 | P2 | `Crystal.Spacing.*` has 0 references in the themes against 167 literal `Margin`/`Padding` | map the spacing, or delete the scale |
| F6-DSGN-07 | P3 | 19 literal `CornerRadius` (+6 in settle) bypass the `BaseRadius` scale | `Themes/*.xaml` |
| F6-DSGN-08 | P3 | A designer note leaked into the generated `TOKENS.md` (the `index.css` "check with the designer" line) | remove the note from the source; regenerate |
| F6-DSGN-09 | P3 | Motion: durations are tokens, easing is 60 inline overrides, 2 one-off keys outside `Metrics.xaml` | ease tokens |
| F6-DSGN-10 | P3 | Typography: 4 scale sizes, 98 literal `FontSize` in the demo (9.5 / 14 / 16 / 30 outside the scale), 12 literal `FontWeight` | add the sizes, use them |
| F6-DSGN-11 | P3 | The semantic layer mixes taxonomies — role (`Tag.Success` / `Warning` / …) and hue (`Tag.Orange` / `Pink` / `Coral`, 21 keys) | keep roles only |
| F6-DSGN-12 | P3 | The shadow colour ignores the theme: one `Crystal.Shadow.Color` `#000000` for Light, Dark and HC (Δ ≤ 2/255 in Dark; the shadow is applied in HC) | per-scheme shadows, none in HC |

### 3.3 Components (component engineer) — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-CMP-01 | P1 | `CheckBox`, `SwitchCheckBox`, `SwitchCheckBox.GH`: `PART_FocusRing` is always `Collapsed` and `FocusVisualStyle=Null` — keyboard focus is invisible (unlike `RadioButton`/`TreeViewItem`); `A11Y-FOCUS.md` and `AccessibilityFocusTests` mislead | `Themes/CheckBox*.xaml`; add the `IsKeyboardFocused` trigger |
| F6-CMP-02 | P1 | `SnackbarMessage.Title` is never shown: `PART_TitlePresenter` is fixed `Collapsed`, no setter turns it `Visible` | `Themes/Snackbar.xaml` |
| F6-CMP-03 | P2 | `Tag`: `PART_HoverLayer` / `PART_PressedLayer` are fixed `Collapsed` — hover and pressed of a clickable tag never show (`IsPressed` exists, no triggers) | `Themes/Tag.xaml` |
| F6-CMP-04 | P2 | `ButtonAssist.IconForeground` (used by Outline, `Button.xaml:283`) and `TextMargin` are not read by the Button template — icons bind to `Foreground` | `Themes/Button.xaml` |
| F6-CMP-05 | P2 | README promises "styles for every stock WPF control", but `Slider`, `ListBox`/`ListBoxItem`, `DatePicker`, `Calendar`, `RichTextBox` and a global `ToggleButton` (inside `Actionbar` only) are unstyled | style them or narrow the promise |
| F6-CMP-06 | P3 | Focus ring thickness 1.5 is hard-coded in `CheckBox`/`RadioButton`/`RadioButton.Card` against the token `Crystal.FocusRing.Thickness=2` | use the token |
| F6-CMP-07 | P3 | `CheckBox`/`RadioButton` keep `Cursor=Hand` when disabled (Button resets to Arrow) and have no hover state at all | triggers |
| F6-CMP-08 | P3 | Duplicate keys: `BooleanToVisibilityConverter` (9 dictionaries), `TextVisibilityConverter` (2) | one dictionary |
| F6-CMP-09 | P3 | `TextBox.Template`: exact duplicate `MultiTrigger` (`IsKeyboardFocused`+`ShowFocusRing`) at lines 358-365 and 390-396 | delete one |
| F6-CMP-10 | P3 | `CheckBox.Switch.xaml` vs `SwitchGH.xaml`: 81 % common lines (256/284) | one base style |

### 3.4 Accessibility (accessibility engineer) — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-A11Y-01 | P1 | High Contrast: DataGrid / ListView column headers and `RowHeader` paint `WindowText` on `Highlight` on hover/selected — an incomplete `F5-DS-02` | `Themes/DataGrid*.xaml`, `Themes/ListView*.xaml` |
| F6-A11Y-02 | P1 | A local `Foreground` on Ghost/MenuButton buttons beats the `State.Foreground` trigger: Dark Actionbar close pressed 2.94:1; HC window/dialog buttons `WindowText` on `Highlight` | `Window.xaml`, `Actionbar.xaml` |
| F6-A11Y-03 | P1 | Snackbar and Banner are not announced by a screen reader: no `AutomationPeer`, 0 `LiveSetting` | add a peer with `AutomationLiveSetting.Polite` |
| F6-A11Y-04 | P2 | `contrast_audit.py`: `STATE_PAIRS` is a hand list of 13 pairs without `State.Foreground`, HC is not audited at all, yet it prints "every state pair passes AA" (really fails: Dark Link/Selected 3.75, Muted/Selected 4.31 and others) | derive the pairs, audit HC, fix the wording |
| F6-A11Y-05 | P2 | `AccessibilityFocusTests` looks only for the attribute form `FocusVisualStyle="{x:Null}"` (4 uses, `DrawerHost`) and misses 35 styles with a `Setter` — same root as `F6-QA-01` | parse the XAML or inspect the built styles |
| F6-A11Y-06 | P2 | Reduced motion: 63 `BeginStoryboard` in 25 theme files ignore `SystemParameters.ClientAreaAnimation` (checked in 3 C# places only) | one shared switch or a trigger in the templates |
| F6-A11Y-07 | P2 | Keyboard: the password reveal and the icon clear/close buttons are `Focusable`/`IsTabStop=False`; 0 `KeyBinding`/`KeyGesture` in the library; no keyboard way to reveal a password | make them focusable, add gestures |
| F6-A11Y-08 | P2 | WCAG 2.2 AA 2.5.8: targets 14–20 px (Tag close 14, TextBox/ComboBox/PasswordBox clear 16, Tab close 18, reveal 20) under the 24×24 minimum | enlarge the hit area |
| F6-A11Y-09 | P3 | `docs/A11Y-FOCUS.md` disagrees with the code: 209 keys instead of 211; the claimed automatic coverage of the focus rule and reduced motion does not exist | fix the doc |

### 3.5 QA / regression protection — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-QA-01 | P1 | The focus guard matches only `FocusVisualStyle="{x:Null}"` (1 block of 242) while the theme hides focus with a `Setter` (24 blocks, including the tabbable `GridSplitter.xaml:105`) — a hollow guard | inspect the built styles instead of the text |
| F6-QA-02 | P1 | The icon-only guard is a hand list of 18 pairs plus a 30-line window; the dialog close button `Window.Dialog.xaml:121` has no `AutomationProperties.Name` (0 in the file) and is not in the list | derive the buttons from the templates |
| F6-QA-03 | P2 | The 50 ms floor in `Window_creation_fits_budget` cancels the relative budget: theme 21 / 69 / 23 ms → theme/2 = 10 / 34 / 11 < 50; window ~5 ms; budget 10× — a theme rebuild (21 ms) passes on net8 | drop the floor or scale it |
| F6-QA-04 | P2 | `docs/PERF.md:14-16` (run 51091254141, before the warm-up `10d1258`) records net10 204 / 209 ms — under the current rule `max(50, theme/2) = 102` such a run would fail; the current trx says 32 / 5 | re-measure and restate the rule |
| F6-QA-05 | P2 | The High Contrast theme is instantiated by no test (every `new CrystalTheme` is Light or Dark) and `ThemeManager.GetSystemTheme()` is never called | add the HC cases |
| F6-QA-06 | P2 | `Window.Dialog.xaml` (330 lines, `Crystal.Dialog` / `Crystal.ErrorDialog`) is never applied or rendered: `ControlSmokeTests:42` skips `Window`, `ApplyTemplate()` exists for `CrystalWindow` only | smoke the dialog templates |
| F6-QA-07 | P2 | The API snapshot uses `BindingFlags.Public` only (`PublicApiSnapshotTests.cs:85`): 0 `protected` lines against 26 `protected virtual/abstract` extension points | include the protected surface |
| F6-QA-08 | P2 | Golden tolerance 0.002 allows up to 4851 px on `views/colors.png` (1160×2091) and 4345 on input; a ±2 px height drift compares the top only | compare the size, tighten the tolerance |
| F6-QA-09 | P3 | Coverage floors 50 / 45 / 45 against measured 54.7 / 48.0 / 48.0 with no ratchet: dropping 3 points (~584 lines) passes | ratchet to measured − 1 |
| F6-QA-10 | P3 | `Every_static_resource…reachable` checks only `Crystal.*` keys; 35 references to 4 local keys (`BooleanToVisibilityConverter` ×30 and others) are out of scope | widen the scan |
| F6-QA-11 | P3 | High Contrast structural tests: hard 7+4+3 keys against 72 `HighlightColor` lines; `SystemColors` names compared as strings, not colours | compare the colours |
| F6-QA-12 | P3 | `Theme_creation_fits_budget` — one measurement, no warm-up and no min-of-N (round 5 saw 526 ms on net10 against a 1000 ms budget) | warm up, take the minimum |

### 3.6 Performance (performance engineer) — 5/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-PERF-01 | P1 | The theme build budget 1000 / 1600 ms is 34× (net8) and 73× (net48) the recorded 29 / 22 ms: a 10× theme regression passes | set the budget from the recorded value plus a margin |
| F6-PERF-02 | P1 | The 50 ms floor makes "window < half the theme build" dead on net8/net48; on net48 a window that rebuilt the theme (22+5 ms) passes | remove the floor, measure the theme in the same run (done) and use the measured half |
| F6-PERF-03 | P1 | The net10 column of `PERF.md` is incompatible with the assertion: a 209 ms/window run against the 102 ms budget (theme 204/2) | re-record, or lower the budget rule to the recorded spread |
| F6-PERF-04 | P2 | One `Stopwatch` measurement on a noisy runner (spread 16–41 / 19–261 ms); net8 has only 1.2× margin to the 50 ms floor | min-of-3 with a warm-up |
| F6-PERF-05 | P2 | The theme measurement depends on test order: the `[ThreadStatic]` `SharedResourceDictionary` cache serves 27.5 % of the XAML (21 of 73 dictionaries, 312 496 of 1 136 421 B) for free, with no reset | clear the cache in the test |
| F6-PERF-06 | P2 | "Window cost" is `ApplyTemplate()` only: no `Show`, no measure/arrange, no render; the net48 layered window is never measured | include Show/Arrange |
| F6-PERF-07 | P2 | Virtualization is pinned by no test (`grep Virtualiz` in tests → 0); no data set bigger than 10 rows exists; grouping sets `CanContentScroll=False` and disables it | add a large-list test and a grouping test |
| F6-PERF-08 | P2 | Memory is never measured; the icon index is 5 788 124 B UTF-16 (2 894 062 chars) for the lifetime of the Revit process | measure, and document the cost |
| F6-PERF-09 | P2 | In Revit (`Application.Current == null`) the first dialog builds a second full theme (`CrystalThemeFallback.cs:22`) against the "one theme per process" rule | reuse ThemeManager's theme |
| F6-PERF-10 | P2 | The numbers are recorded under `--collect:"XPlat Code Coverage"` (`ci.yml:111/120/129`) and `startup-perf-*.md` is appended with `AppendAllText` and collected by `Get-ChildItem tests -Recurse` | measure without the collector, write one file per TFM |
| F6-PERF-11 | P3 | `PackIconDataFactory.Search` is not measured: 1540 `Enum.ToString()` per query plus the index via reflection on the first call | cache |
| F6-PERF-12 | P3 | Not covered: the geometry of the first icons (`GetOrCreateGeometry` in a DP callback), `ThemeManager.SetTheme`, the cost of the controls; the icon test calls `CreateIcons()` past the `Lazy` | measure |

### 3.7 Localization / i18n — 8/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-I18N-01 | P2 | `docs/LOCALIZATION.md:138-144`: "the a11y names are still English literals" is stale — all 16 are localized in 21 resx, 27 `x:Static` in the themes, guarded by `AccessibilityFocusTests` | fix the doc |
| F6-I18N-02 | P2 | `docs/LOCALIZATION.md:107-108`: "`CrystalTheme` reads the strings when it builds" — 0 calls to `CrystalStrings` in `Theming/`, all `x:Static` are inside `ControlTemplate` | fix the doc |
| F6-I18N-03 | P2 | `ProgressControl.cs:414-415` formats `{0:0}%` with `CurrentCulture`: a literal `%` after the number ignores `PercentPositivePattern`/`PercentSymbol` (tr-TR `%50` becomes `50 %`); no tests | use `ToString("P0")` or the pattern |
| F6-I18N-04 | P3 | `Strings.ja.resx:145-146`: `Window.Restore` is the word for "Undo" instead of "restore size" | fix the Japanese string |
| F6-I18N-05 | P3 | `LocalizationTests` does not compare `{n}` placeholders of the satellites with the neutral resource (0 mismatches today) nor untranslated copies | add the test |
| F6-I18N-06 | P3 | No test that `ControlTemplate` strings (`{x:Static}`) follow a culture switch (`LocalizedDefaultsTests` covers default values only) | add the test |
| F6-I18N-07 | P3 | XML doc `CrystalStrings.cs:6-10` says "Russian is supplied by the …ru.resx satellite" — there are 20 satellites and the text goes into the NuGet XML doc | fix the wording |
| F6-I18N-08 | P3 | The documented `zh-CN` / `zh-TW` aliases (`LOCALIZATION.md:22-23`) are not in the `[InlineData]` (only `zh-Hans` / `zh-Hant` tested) | add them |
| F6-I18N-09 | P3 | `LOCALIZATION.md:114` teaches formatting with `CurrentUICulture` while the library formats with `CurrentCulture` (`Actionbar.cs:207-208`, `ProgressControl.cs:415`) | align |
| F6-I18N-10 | P3 | `ci.yml:297`: the package smoke checks only `ru\Crystal.UI.resources.dll` of 20 satellites; the nupkg `lib/` check covers TFM folders only | check the satellites too |
| F6-I18N-11 | P3 | `LOCALIZATION.md:132-134` names a test that does not exist and the "Adding another language" checklist is incomplete | fix |
| F6-I18N-12 | P3 | 8 UI languages (cs, hu, nl, tr, sv, da, nb, fi) have no README and nowhere says that 12 of 21 have one | state it |

### 3.8 Content design / UX writing — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-UXW-01 | P1 | The demo teaches installing the upstream package (`dotnet add package Crystal.UI`, `HomeView.xaml.cs:10,66`, `HomeView.xaml:220`) and links the upstream repository (`:196,565,567`), while `README.md:23,79` names `BIMSoftwareDev.Crystal.UI` / `BIMSoftwareDev/crystal.ui` | fix the demo |
| F6-UXW-02 | P2 | "two target frameworks" in the demo badge and 13 READMEs, badges without .NET 10 (a leftover of the closed `F5-DOC-03`) | three TFMs |
| F6-UXW-03 | P2 | The dialog button has four labels: Accept / Confirm / OK / No — `DialogHostControl.cs:179` gives "Confirm", `DialogHostControlOptions.cs:33` "Accept", the XML comment "OK" | one string |
| F6-UXW-04 | P2 | The show-password button is forever "Show password": the name is static (`PasswordBox.Template.xaml:180`), only the icon changes; there is no "Hide password" key | add the key and the toggle |
| F6-UXW-05 | P2 | The demo header has three different buttons with the placeholder tooltip "Example button" (`MainWindow.xaml:21,31,37`); the entire demo has 0 `AutomationProperties` | real tooltips and names |
| F6-UXW-06 | P2 | One operation is called "Clash search" / "Check" / "Check results" / "Clashes" (template + sample) | one term |
| F6-UXW-07 | P2 | "Revit 2025.5 / 2026.5" stated as fact in the template README and `template.json`; "experimental" only in `docs/REVIT-PLUGIN.md:45` (a leftover of `F5-CON-02`) | say what is documented |
| F6-UXW-08 | P3 | Duplicate key `Dialog.CopyText` / `Dialog.CopyText.ToolTip`: 20 languages coincide, ru differs in aspect (imperfective vs perfective) | one key |
| F6-UXW-09 | P3 | The icon copy button has the tooltip "Copy text" but the screen-reader name "Copy details" (`DialogHost.Control.xaml:141-142`) | one name |
| F6-UXW-10 | P3 | The English sample groups digits with a space ("1 842", "18 420") and uses three date formats at once | one format |
| F6-UXW-11 | P3 | "Crystal XAML ToolKit" vs "Crystal UI XAML ToolKit"; "Previous slide"/"Next slide" against "Go to the home page" | one voice |
| F6-UXW-12 | P3 | The template's results `ListView` has no empty state although DataGrid and ComboBox have a localized one | add it |

### 3.9 Docs / DX — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-DOCS-01 | P1 | `docs/RELEASE.md` contradicts the CI of 1.3.0: the tag before the `main` fast-forward, "warning + skip" instead of failing without `ALLOW_UNPUBLISHED_RELEASE`, no `publish.yml`, a stale step name | rewrite the procedure to match `ci.yml` |
| F6-DOCS-02 | P2 | The quick start in all 13 READMEs: `cd Crystal.UI` and `dotnet run --project Crystal.UI.Demo` (the project is in `src/Crystal.UI.Demo`) do not work from the root | fix the paths |
| F6-DOCS-03 | P2 | 12 READMEs: "two-level colour system (Light & Dark)" and two TFMs; High Contrast (the third scheme) and net10 are not mentioned | three schemes, three TFMs |
| F6-DOCS-04 | P2 | `REVIT-PLUGIN.md:66` says "290 ms net8 / 529 ms net48" against `PERF.md:15` 29 / 204 / 22 ms | one set of numbers |
| F6-DOCS-05 | P2 | `A11Y-FOCUS.md`: 209 keys instead of 211; the table says `Input` → `Window`, really `WindowFrameColor` (`HighContrast.xaml:61`) | fix |
| F6-DOCS-06 | P2 | `MIGRATION.md`: build for net48+net8 only, a "→ 1.1.0" checklist, no 1.2 → 1.3.x section, pins 1.3.0 while the version is 1.3.2 | update to 1.3.x |
| F6-DOCS-07 | P2 | The sample README requires ".NET 8 SDK" while `global.json` pins 10.0.100 | fix |
| F6-DOCS-08 | P3 | `LOCALIZATION.md:143` claims English literals for the a11y names; all 20 are `x:Static CrystalStrings` / `TemplateBinding` | fix |
| F6-DOCS-09 | P3 | The template README says "(Light/Dark)" while `RevitThemeSync.cs:33-34` picks HighContrast too | fix |
| F6-DOCS-10 | P3 | Public `SideNavigation`, `NavigationRail`, `ResizableTextBox` have no example and no line in `COMPONENTS.md` | add a demo page or make internal |
| F6-DOCS-11 | P3 | No docs site (F-17 is still open since round 2) | decide: DocFX or drop |

### 3.10 Consumer — Revit plugin developer — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-CON-01 | P1 | The generated `.addin` has `<Assembly>` with `%APPDATA%` (Revit does not expand variables) and a path to a sub-folder the guide does not create → the plugin does not load | `CrystalRevitPlugin*.addin`; write the absolute path or document the folder |
| F6-CON-02 | P1 | `REVIT-PLUGIN.md` §5 and `ClashScanService.cs:6` tell to do the Revit API work in `Task.Run`; `ExternalEvent`/`Idling` are never mentioned in the repository | the `ExternalEvent` recipe |
| F6-CON-03 | P2 | The template's local `RelayCommand` has an empty `CanExecuteChanged`: "Cancel" never enables, "Check" is never blocked; the library already has a working `RelayCommand` | use the library one |
| F6-CON-04 | P2 | The README copies 3 files; for `--revit2024` `System.Text.Json.dll` with its dependencies is needed too (`ci.yml:297-298`); the localization satellites are not mentioned | list the files |
| F6-CON-05 | P2 | The first build of a generated project: no package on nuget.org, the template README and csproj point at a "corporate feed" whose address is nowhere and there is no `nuget.config`; the template README lacks the "not on nuget.org yet" note | document the local feed |
| F6-CON-06 | P2 | Nobody creates or shows `ClashResultsWindow` (dead code, `WindowPlacement` never runs); no recipe for a modeless window owned by Revit | wire it or delete it |
| F6-CON-07 | P2 | No manifest for Revit 2026 (the default promises "2025 / 2026" while the `.addin` lands in `Addins\2025`; `--net10` "2026.5" too) | a 2026 variant or a 2025 note |
| F6-CON-08 | P2 | `REVIT-PLUGIN.md:66` (290/529 ms) contradicts `PERF.md:15` (~29/~204/~22 ms) by an order of magnitude | one set of numbers |
| F6-CON-09 | P3 | High Contrast refreshes only on `Revit.ThemeChanged` (no `SystemParameters.StaticPropertyChanged`); "GetSystemTheme() answers the same" is wrong for Dark | subscribe to both |
| F6-CON-10 | P3 | `README.md:56` promises the tab "Crystal.UI" while `CreateRibbonPanel("Crystal.UI")` creates a panel on the Add-Ins tab | fix the text |
| F6-CON-11 | P3 | The `--revit2027` priority over `--revit2024`/`--net10` (`template.json:46`) is not implemented: the csproj and `sources.modifiers` check `revit2024` first | order the conditions |
| F6-CON-12 | P3 | `REVIT-PLUGIN.md:245` says "unregister the pane in the exit handler" — Revit has no such API | fix the text |

### 3.11 Product manager — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-PM-01 | P1 | No package on nuget.org (404) while the name `Crystal.UI` is upstream's 1.0.0; the published id `BIMSoftwareDev.Crystal.UI` does not exist | add the secret, publish with `Publish (manual)`, or rename the product |
| F6-PM-02 | P2 | No roadmap and no known issues: 0 milestones, the open items live only inside audits | a ROADMAP or an issues list |
| F6-PM-03 | P2 | The SemVer policy is narrower than the contract: since 1.3.1 the snapshot pins dependency property defaults, `sealed`, base type and interfaces — `SEMVER.md` does not say so | state it |
| F6-PM-04 | P2 | The fork's positioning is not on the shop window: no net10 in About/badges and no High Contrast / languages / Revit template in Key features (README and the NuGet readme) | lead with them |
| F6-PM-05 | P2 | No "why a fork" and no comparison with MaterialDesignInXaml (16.3k★), WPF-UI (9.8k), MahApps (9.8k), ModernWpf (5k) | a short comparison table |
| F6-PM-06 | P2 | The nupkg has no LICENSE/NOTICE/OFL/ISC although OFL fonts and ISC icons are baked into the DLL | pack the notices |
| F6-PM-07 | P2 | 0★ / 0 forks / 0 issues / 0 health metrics; the repository description is upstream's, topics empty | fill About, topics, a short description |
| F6-PM-08 | P2 | The release notes are the audit register: the `v1.3.0` body has 44 `F5-…` links and no consumer summary | add a human summary on top |
| F6-PM-09 | P2 | `MIGRATION.md` frozen at 1.2.0: pin 1.3.0, "net48 and net8.0-windows", the 1.0 → 1.1.0 checklist, no 1.2.0 → 1.3.x section | update |
| F6-PM-10 | P3 | 3 `[Obsolete]` members without "Removal in 2.0" and without a CHANGELOG `Deprecated` section contrary to `SEMVER.md` | follow the policy |
| F6-PM-11 | P3 | CHANGELOG 1.0.1 (2026-12-17) has no tag or release; a ghost local tag `Latest` on the upstream initial commit | release or drop it |
| F6-PM-12 | P3 | No support policy or cadence: 5 releases in 4.9 days, two MINORs in one day, "older releases: no" | state the cadence |

### 3.12 DevOps / release / supply chain — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-OPS-01 | P1 | The "release is complete" gate is open via the repository variable `ALLOW_UNPUBLISHED_RELEASE=true`: 5 releases are green while nuget.org answers 404 | turn the variable off when the secret exists; fail loudly otherwise |
| F6-OPS-02 | P2 | Branches and tags are not protected: no required checks or PR rule, tag creation `v*` unrestricted, a direct push to `main` passes | a ruleset for `main`, `develop` and tags |
| F6-OPS-03 | P2 | Dependabot alerts and security updates are off (403) and Dependabot has opened no PR | enable them |
| F6-OPS-04 | P2 | Releases are mutable (`immutable-releases` false); `publish.yml` pushes to nuget.org without checking the attestation, hash or version | verify before pushing |
| F6-OPS-05 | P2 | No SBOM in the release and no package signing | `dotnet CycloneDX`/`sbom`, signed packages |
| F6-OPS-06 | P2 | No `packages.lock.json` / `RestoreLockedMode`; the NuGet cache is keyed by csproj | lock files |
| F6-OPS-07 | P2 | `allowed_actions=all`, `sha_pinning_required=false`, and the pack job gives `write` + OIDC to the third-party `softprops/action-gh-release` | restrict the actions, move the OIDC to `gh release` |
| F6-OPS-08 | P3 | CodeQL: checkout without `persist-credentials: false` (a partial regression of `F5-OPS-08`), PRs to `develop` are not scanned, push runs are cancelled | fix |
| F6-OPS-09 | P3 | `docs/RELEASE.md` disagrees with the code (`::warning::` + skip vs `::error::` + exit 1) and the variable is not documented | fix the doc |
| F6-OPS-10 | P3 | The tag version is parsed with `TrimStart('v')` without `^\d+\.\d+\.\d+$` — the tag `vv1.3.2` passes every check | a regex |

### 3.13 Upstream / open-source maintainer — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F6-UP-01 | P1 | The upstream policy is not written; `RELEASE.md:60` refers to the deleted branch `upstream-pr` (origin has only `develop` and `main`; PR #3 and #4 closed unmerged; 131 ahead, 0 behind) | a short UPSTREAM.md or a paragraph, drop the dead branch reference |
| F6-UP-02 | P1 | `SECURITY.md` points to `/security/advisories/new`, but private vulnerability reporting is disabled on both repositories and there is no other channel | enable the channel or name the e-mail |
| F6-UP-03 | P2 | The contribution rules are prose only: the `main` ruleset has deletion and non-fast-forward only, `develop` is unprotected, 0 PRs in history, CODEOWNERS does nothing without a review requirement | a ruleset with required checks |
| F6-UP-04 | P2 | If upstream wakes up it is a manual merge: 266 of its 327 files changed (81 %), 645 files, +68909 −31244; no baseline or sync procedure anywhere | document the sync (an upstream baseline tag) |
| F6-UP-05 | P2 | Bus factor 1: all 131 commits are `BIMSoftwareDev` (two e-mail cases), no second maintainer, 142/142 commits unsigned, the Code of Conduct channel is "GitHub issues" | a second maintainer, signing |
| F6-UP-06 | P2 | Templates are stale: no `ISSUE_TEMPLATE/config.yml`, the bug report placeholder says 1.3.0 at 1.3.2, the PR template:7 still says "net48 + net8.0-windows" (a leftover of `F5-DOC-03`), `bump_version.py` does not check the templates | update |
| F6-UP-07 | P3 | The inherited lightweight tag `Latest` points at the upstream initial commit `a6ff86f8` (local only; one `git push --tags` from publication) | delete it |
| F6-UP-08 | P3 | The GitHub description and topics are verbatim upstream; homepage empty; topics [] | fill them |
| F6-UP-09 | P3 | The release body loses the version heading and the date (the CHANGELOG slice starts at `$start+1`, 563 chars for 1.3.2) and has no compare link | fix the extractor |
| F6-UP-10 | P3 | 13 non-English commit subjects and 11 non-conventional ones against the repository's own `CONTRIBUTING:72` rule; no lint | adopt the rule or drop it |
| F6-UP-11 | P3 | `SECURITY.md:5` names `develop` as the release branch while all 5 releases have `target_commitish` = `main` | fix the text |

## 4. Follow-up plan (slices)

**Slice 6-A — accessibility and component truth.** The High Contrast text on `Highlight` (F6-A11Y-01), the
local `Foreground` beating `State.Foreground` (F6-A11Y-02), the screen-reader live region (F6-A11Y-03), the
focus ring of the check boxes and the switch (F6-CMP-01), `SnackbarMessage.Title` (F6-CMP-02), the Tag
layers (F6-CMP-03), `ButtonAssist.IconForeground`/`TextMargin` (F6-CMP-04), the contrast audit coverage
(F6-A11Y-04), the focus and icon guards (F6-QA-01, F6-QA-02, F6-A11Y-05), reduced motion (F6-A11Y-06),
the keyboard reach of the reveal/clear buttons (F6-A11Y-07), the 24×24 targets (F6-A11Y-08), the High
Contrast test coverage (F6-QA-05, F6-QA-11), the dialog templates smoke (F6-QA-06), the warning banner icon
(F6-DSGN-01), the High Contrast logo keys (F6-DSGN-02), the tooltip key (F6-DSGN-03).

**Slice 6-B — the public surface and the tokens.** The XAML namespace map (F6-ARCH-01), the stale
`CrystalThemeKeys` constants (F6-ARCH-02), the public types without styles (F6-ARCH-03, F6-CMP-05), the
motion literals (F6-ARCH-04, F6-DSGN-09), the High Contrast palette brushes (F6-ARCH-05), the `CrystalTheme.Theme`
proxy (F6-ARCH-06), the unused public types and duplicate keys (F6-ARCH-07, F6-ARCH-08, F6-CMP-08), the
shared dictionary (F6-ARCH-09), the doc comments (F6-ARCH-10), the token scales that nobody uses
(F6-DSGN-04 … F6-DSGN-07, F6-DSGN-10, F6-DSGN-11, F6-DSGN-12), the leaked note in `TOKENS.md`
(F6-DSGN-08), the duplicate switch templates (F6-CMP-09, F6-CMP-10), the interactive states of the check
boxes (F6-CMP-06, F6-CMP-07), the public types without examples (F6-DOCS-10), the `[Obsolete]` policy
(F6-PM-10).

**Slice 6-C — documentation, content and localization truth.** `RELEASE.md` (F6-DOCS-01, F6-OPS-09), the
quick start (F6-DOCS-02), the three schemes and three TFMs in the READMEs (F6-DOCS-03, F6-UXW-02, F6-UP-06),
the performance numbers in `REVIT-PLUGIN.md` (F6-DOCS-04, F6-CON-08), `A11Y-FOCUS.md` (F6-DOCS-05,
F6-A11Y-09), `MIGRATION.md` (F6-DOCS-06, F6-PM-09), the sample SDK (F6-DOCS-07), `LOCALIZATION.md`
(F6-DOCS-08, F6-I18N-01, F6-I18N-02, F6-I18N-09, F6-I18N-11, F6-I18N-12), the template README (F6-DOCS-09,
F6-UXW-07), the docs site decision (F6-DOCS-11), the percent format (F6-I18N-03), the Japanese string
(F6-I18N-04), the i18n tests (F6-I18N-05, F6-I18N-06, F6-I18N-08, F6-I18N-10), the XML doc
(F6-I18N-07), the content of the demo and the templates (F6-UXW-01, F6-UXW-03 … F6-UXW-12), the template
guide (F6-CON-05, F6-CON-09 … F6-CON-12).

**Slice 6-D — release, performance, product and upstream.** The release-complete gate and supply chain
(F6-OPS-01 … F6-OPS-10), the performance budgets and benchmarks (F6-PERF-01 … F6-PERF-12, F6-QA-03,
F6-QA-04, F6-QA-12), the golden and coverage gates (F6-QA-07, F6-QA-08, F6-QA-09, F6-QA-10), the template
defects (F6-CON-01, F6-CON-02, F6-CON-03, F6-CON-04, F6-CON-06, F6-CON-07), the product items
(F6-PM-01 … F6-PM-08, F6-PM-11, F6-PM-12), the community and upstream items (F6-UP-01 … F6-UP-11).

## 5. Progress

- Entry state, 2026-12-23: nothing of round 6 is closed yet. This report is the register at `3d12b50`
  (v1.3.2); the audits ran read-only and changed no file of the repository.
- Slice 6-A, 2026-12-23: closed. High Contrast header/state text (F6-A11Y-01, F6-A11Y-02), live regions and
  the snackbar title (F6-A11Y-03, F6-CMP-02), the contrast audit coverage (F6-A11Y-04), the focus and icon
  guards (F6-A11Y-05 = F6-QA-01, F6-QA-02), reduced motion via the zeroed finite duration tokens (F6-A11Y-06),
  keyboard-reachable 24×24 icon buttons (F6-A11Y-07, F6-A11Y-08), the A11Y-FOCUS corrections (F6-A11Y-09),
  the check box focus ring with `CheckBoxAssist.IsFocusVisible` (F6-CMP-01), the tag layers (F6-CMP-03),
  `ButtonAssist.IconForeground`/`TextMargin` (F6-CMP-04), the ring thickness token and the hover/disabled
  cursor (F6-CMP-06, F6-CMP-07), the warning banner icon (F6-DSGN-01), the High Contrast logo palette
  (F6-DSGN-02), the tooltip key (F6-DSGN-03), the High Contrast instantiation and colour tests (F6-QA-05,
  F6-QA-11) and the dialog smoke test (F6-QA-06).  Released as 1.3.4.
- Slice 6-B, 2026-12-23: closed with two noted exceptions. Closed: the XAML namespace mapping
  (F6-ARCH-01, with a parse smoke test), the four dead `CrystalThemeKeys` constants plus a resolve-everything
  guard (F6-ARCH-02; `Motion.Instant`/`Long` already landed in 6-A), runtime motion-duration lookups
  (F6-ARCH-04; the remaining literals are dependency-property defaults and fallbacks, now aligned to token
  values), High Contrast palette-brush generation (F6-ARCH-05), the documented global theme proxy
  (F6-ARCH-06), the internal `ClearText` and the snapshot filters (F6-ARCH-07, with the unused converters
  obsoleted and two file-name typos fixed), the single converter dictionary (F6-ARCH-08 = F6-CMP-08), the
  design-time probe per call (F6-ARCH-09), the stale XML docs (F6-ARCH-10), templates for `SideNavigation`,
  `NavigationRail`, `ListSortDirectionIndicator` and `Snackbars` (F6-ARCH-03), the radius scale in
  `TOKENS.md` (F6-DSGN-04), the wired delay/height metrics and the aligned tool-tip default (F6-DSGN-05),
  spacing/corner-radius token conversion where values match (F6-DSGN-06, F6-DSGN-07), the designer-note
  removal (F6-DSGN-08), shared easing tokens (F6-DSGN-09), typography tokens in the demo (F6-DSGN-10),
  per-theme elevation shadows (F6-DSGN-12), `Slider`/`ListBox`/`ToggleButton` styles with the README
  promise narrowed for `DatePicker`/`Calendar`/`RichTextBox` (F6-CMP-05), the duplicate text-box trigger
  (F6-CMP-09), demo sections for the navigation controls and `ResizableTextBox` (F6-DOCS-10) and the
  obsolete messages (F6-PM-10). Exceptions: F6-DSGN-11 (hue tag keys) is accepted as an intentional
  feature, and F6-CMP-10 (the duplicated switch templates) is left as is. Released as 1.3.5.
- Slice 6-C, 2026-12-23: closed (UXW-05 partly). Closed: RELEASE.md rewritten to match ci.yml
  (F6-DOCS-01, F6-OPS-09), the quick start in all 13 READMEs (F6-DOCS-02), three schemes and three TFMs
  in the READMEs with the net10 badge (F6-DOCS-03, F6-UXW-02), the REVIT-PLUGIN performance numbers aligned
  to PERF.md (F6-DOCS-04, F6-CON-08), A11Y-FOCUS at 212 keys (F6-DOCS-05, F6-A11Y-09), MIGRATION to 1.3.x
  (F6-DOCS-06, F6-PM-09), the sample SDK (F6-DOCS-07), the template README schemes (F6-DOCS-09), the docs
  site decision recorded in docs/README.md — markdown in the repo, no DocFX (F6-DOCS-11), LOCALIZATION.md
  truth (F6-DOCS-08, F6-I18N-01, F6-I18N-02, F6-I18N-09, F6-I18N-11, F6-I18N-12), the percent format via P0
  (F6-I18N-03), the Japanese Window.Restore (F6-I18N-04), the i18n guard tests — placeholders, untranslated
  copies, template-string culture switch, zh-CN/zh-TW aliases (F6-I18N-05, F6-I18N-06, F6-I18N-08), the
  CrystalStrings doc wording (F6-I18N-07), the CI satellite smoke over all 20 cultures (F6-I18N-10), the
  demo on the fork package and repository (F6-UXW-01), the unified dialog accept and copy-text labels with
  the redundant keys removed (F6-UXW-03, F6-UXW-08, F6-UXW-09), the show/hide password name (F6-UXW-04),
  real header and carousel names/tooltips (F6-UXW-05, partly: a demo-wide automation pass remains with
  demo users), one "Clash search" term (F6-UXW-06), the experimental NET10 wording (F6-UXW-07), en-US digit
  grouping in the sample (F6-UXW-10; its dates were already single-format ISO), one carousel voice
  (F6-UXW-11), the template results empty state (F6-UXW-12), the local-feed template guide (F6-CON-05),
  the High Contrast subscription (F6-CON-09), the ribbon panel text (F6-CON-10), the implemented
  revit2027 precedence (F6-CON-11), the pane text (F6-CON-12) and the GitHub templates (F6-UP-06).
  Released as 1.3.6.
- Slice 6-D, 2026-12-23: closed with two external blockers (OPS-01 needs the NUGET_API_KEY secret;
  PM-11's 1.0.1 ghost release is historical). Closed: the SBOM in every release and the license pack
  (F6-OPS-05, F6-PM-06), lock files with locked-mode restores (F6-OPS-06), the gh-CLI release and the
  publish verification (F6-OPS-04, F6-OPS-07), CodeQL credentials/PR branches/cancellation (F6-OPS-08),
  the strict tag regex (F6-OPS-10), rulesets and Dependabot/security settings via the API (F6-OPS-02,
  F6-OPS-03, F6-UP-02, F6-UP-03), the min-of-three budgets without the floor and the cache-cleared theme
  measurement (F6-PERF-01…F6-PERF-04, F6-QA-03, F6-QA-04, F6-QA-12), the fallback theme reuse (F6-PERF-09),
  the virtualization smoke test (F6-PERF-07), the icon memory assert (F6-PERF-08), the search cache
  (F6-PERF-11), the protected snapshot surface (F6-QA-07), the tighter tolerance (F6-QA-08), the coverage
  ratchet (F6-QA-09) and the widened static-resource scan (F6-QA-10), the template defects (F6-CON-01,
  F6-CON-02, F6-CON-03, F6-CON-04, F6-CON-06, F6-CON-07), the snapshot contract in SEMVER.md (F6-PM-03),
  the why-a-fork section (F6-PM-04, F6-PM-05, root README), the human release summary (F6-PM-08), the
  roadmap/support cadence (F6-PM-02, F6-PM-12), the local `Latest` tag deleted and the
  `upstream-v1.0.0` baseline (F6-PM-11, F6-UP-04, F6-UP-07), the repo description/topics (F6-UP-08),
  the release-body heading and compare link (F6-UP-09), the commit rule aligned (F6-UP-10), the
  SECURITY branch fix (F6-UP-11) and UPSTREAM.md (F6-UP-01). Left open by design: package signing
  (needs a certificate), F6-PERF-06's real Show/render timing and F6-PERF-12's wider coverage (recorded
  in docs/PERF.md / ROADMAP.md), F6-UP-05's second maintainer (a person, not a commit). Released as 1.3.7.
