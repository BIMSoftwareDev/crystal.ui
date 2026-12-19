# Audit round 4 — Crystal.UI fork — by role, with a follow-up plan

Date: 2026-12-19. Subject: the fork `https://github.com/BIMSoftwareDev/crystal.ui`, branch `develop`,
commit `170f69d` (83 commits).
Baselines: [AUDIT-2026-12.md](AUDIT-2026-12.md) (round 1, upstream 1.0.0) and
[AUDIT-2026-12-round2.md](AUDIT-2026-12-round2.md) (round 2, `c6ffefa`).
Method: seven read-only role auditors worked in parallel on the checkout at `170f69d`, each with its own brief
and the previous audits as context; every claim below was re-checked against the sources or git history
before it entered this register. No file was changed during the audit.

## 0. Summary

**Verdict.** Round 3 closed its whole plan, and the "trust layer" holds: both target frameworks are tested,
the API snapshot guards the surface, 30 demo-page goldens plus 8 scene goldens catch visual regressions,
21 UI languages and 12 READMEs exist, the release 1.1.0 was cut with provenance, and the new header pin
toggle is in. The audit finds **no architectural collapse and no P0 in the library code itself**, but it does
find four things that would bite a real user or an upstream reviewer right now:

1. the pin toggle we just shipped renders the same in both states (a local `Foreground` on the template
   element outranks the `IsChecked` style trigger) and is mouse-only;
2. the Revit template, taken the default (package) way, produces a plugin folder without `Crystal.UI.dll`
   (`CopyLocalLockFileAssemblies=false`) — CI never noticed because its smoke build always passes
   `-p:CrystalUIProject`;
3. on the `upstream-pr` branch the fork identity still leaks in three places (`SECURITY.md`, the template's
   `README.md`/`.csproj`);
4. the English-by-default switch is a breaking change shipped under a MINOR bump, with no `BREAKING` entry —
   while the PR's own `docs/SEMVER.md` forbids breaking changes in `1.x`.

| Axis (auditor) | Round 2 | Now | Why |
| --- | ---: | ---: | --- |
| Architecture / code quality (architect) | 8/10 | 8/10 | no P0; but localized defaults are frozen at type-init (`static readonly … = CrystalStrings.X`, `{x:Static}`) so the promised runtime language switch does not reach new dialogs; `ThemeManager.Subscribe` weak-by-default is a footgun for inline lambdas |
| Design system + accessibility (designer) | 9/10 (design) / 7/10 (a11y) | 6/10 | pin checked state dead; WCAG 1.4.11 (3:1) blind spot — `Input` border 1.43:1 / 1.92:1, `Link` in Dark 4.08:1; 16 hard-coded English screen-reader names; no High Contrast theme; RTL undocumented |
| QA / tests | 6/10 | 6/10 | 330 / 299 cases, 38 goldens, net48 executed; but behaviour tests cover only 2 controls, coverage is collected without a gate, `Skip` passes, `CrystalWindowHeaderTests` does not touch the template |
| CI / release / security | 7/10 | 6/10 | SHA pins, Dependabot, provenance, vulnerability step all good; release process is not: no release on `main`, NuGet publish never ran and looks green, template pins 1.0.1, no tag↔csproj↔CHANGELOG guard |
| Docs / DX / OSS | 8/10 | 7/10 | accurate guides, but README (all 12) still installs upstream `Crystal.UI`, `README-nuget-eng.md` (the NuGet page) is stale upstream copy, `ShowPinButton` is documented only in CHANGELOG, 12-README sync is unguarded |
| Consumer — Revit plugin dev + performance | 8/10 | 5.5/10 | default template package path ships no `Crystal.UI.dll` (P0) and net48 no `System.Text.Json`; one `CrystalTheme` per window/pane (~290/529 ms each); every window is layered (`AllowsTransparency=True`); modal dialogs have no owner in Revit |
| Upstream PR #3 readiness | 4/10 (round 2, 43 commits) | 4/10 (78 commits) | fork leftovers on the branch; breaking default under MINOR; pre-filled `[1.0.1]`/`[1.1.0]`; 78 commits / 606 files is not one reviewable unit; 14 of 78 commit subjects are Russian |

**Severity totals:** 48 findings — P0 4, P1 21, P2 16, P3 7 (see the register in §4).

## 1. Inventory (facts at `170f69d`)

- Commits: **83** on `develop` since the fork; tag `v1.1.0` on `4e36489`; branches `main` (upstream 1.0.0,
  72 commits behind `develop`), `develop`, `upstream-pr` (78 commits, PR #3, open).
- `src/Crystal.UI`: **483 `.cs` / 55 492 lines; 78 `.xaml` / 17 968 lines**.
  Public API: **279 types, 1019 `DependencyProperty`**; 1540 icons in `Icons.json` (2.92 MB); Inter,
  Comfortaa and Geist Mono embedded.
- Largest files: `PackIconKind.cs` 1549 (generated), `CrystalThemeKeys.cs` 839, `Banner.cs` 600,
  `Tag.Properties.cs` 547, `SideNavigation.cs` 528, `SnackbarMessage.cs` 507, `SmartHint.cs` 489;
  XAML: `ComboBox.Template.xaml` 632, `Tag.xaml` 522, `TextBox.Template.xaml` 430, `Window.xaml` 418.
- Tests: `tests/Crystal.UI.Tests` — 22 test classes / 39 `.cs` / 2810 lines; **330 cases on net8.0-windows,
  299 on net48** (run `50490512430`); 8 scene baselines + 30 demo-page baselines; API snapshot 279 types.
- Demo: 157 `.cs`, 33 `.xaml` views. Samples: 4 clash windows. Template: `crystal-revit-plugin` with
  `--revit2024` switch (both variants build 0 warnings / 0 errors).
- Localization: 21 resx (English neutral + 20 satellites), **17 keys** each; 12 READMEs (209 KB total).
- Docs: 12 `.md` under `docs/` (after this file), 1783 lines; generators `contrast_audit.py`,
  `trim_icons.py --check`, `gen_tokens_doc.py --check`, `gen_components_doc.py`.
- CI: `build-test` on windows-latest (5 SHA-pinned actions, Dependabot, vulnerability scan, coverage,
  per-TFM tests with blame-hang, template smoke ×2 paths), `pack` on `v*` (provenance, NuGet gated on
  `NUGET_API_KEY` which is not set, GitHub Release); `upstream-pr` is outside the push triggers.
- Startup (CI summary): theme 290 ms / icons 145 ms (net8); theme 529 ms / icons 121 ms (net48).

## 2. By role

### 2.1 Architect / lead WPF developer — 8/10

The architecture is disciplined for a library of this size: partial-class decomposition is consistent, DP
registration follows one convention (`BooleanBoxes`, read-only keys, callbacks only where needed), the
token/palette/scheme layers are pinned by tests, static state is weak or documented; no leak, no P0, no
cross-thread violation beyond the documented "UI thread only" contract. The deductions are DP-model
mistakes the tests cannot see: (a) localized defaults are resolved once — `static readonly` fields feeding
`PropertyMetadata` and `{x:Static}` in cached theme dictionaries — so a culture change after a type is
initialised does not reach new dialogs, ComboBoxes or DataGrids, contradicting `docs/LOCALIZATION.md`;
(b) the pin toggle's checked state loses to a local value in the template. Minor: 16 hard-coded English
screen-reader names, `ThemeManager.Subscribe` weak-by-default is a silent footgun for inline lambdas, and
`Window.xaml` bypasses the metric/radius tokens (`HeaderHeight=53`, `Margin 16,0,9,0`, `CornerRadius=4`,
logo 24).

### 2.2 Designer / design-system owner + accessibility — 6/10

Tokens are healthy: Light = Dark for schemes (207 = 207), 42 text pairs pass AA in both themes and the
audit is green. But the audit only knows 4.5:1 text pairs: non-text contrast is not covered at all and the
control/input borders are 1.43:1 (Light) and 1.92:1 (Dark) against WCAG 1.4.11's 3:1; the `Link` button in
Dark is 4.08:1 and the pair is missing from the list; `docs/A11Y-FOCUS.md` claims the focus-ring contrast
is checked by the script — it is not. The new pin button ships a dead checked state (verified: local
`Foreground` at `Window.xaml:250` outranks the style trigger at `Window.xaml:106`) and is unreachable by
keyboard (all caption buttons are `Focusable=False` / `IsTabStop=False`, no `RoutedCommand`, no key
gesture). No High Contrast theme; 73 hard-coded animation durations against 4 `Crystal.Motion.*` tokens
used in two files; RTL unsupported and undocumented.

### 2.3 QA / test engineer — 6/10

Round-2 items F-01 (net48 never executed) and F-08 (one visual scene) are closed: tests multi-target
`net48;net8.0-windows`, 30 demo-page goldens exist, `SnackbarMessageQueue` (16) and `ComboBoxAssist.Search`
(7) have behaviour tests, timings go to the job summary. F-02 is half-closed: ~25 large public controls
(DialogHost, TreeView, DrawerHost, DataGridAssist, Tag, Badge, CrystalDialog …) have no behaviour tests —
of 330 cases, 279 are `TypeInitializerTests` and 38 are goldens. CI collects coverage but never reads it,
never reports the test count and does not fail on a skipped test. Goldens are light-theme 96 DPI only;
height derives from `DesiredSize` so a 1-px shift fails as a size mismatch; `.gitignore` does not cover
`views/*.actual.png`, and the "baseline missing → copy `.actual.png`" recipe is documented only in a code
comment. `StartupPerformanceTests` holds a flat 2000 ms budget with no recorded baseline and writes its
summary into `RepoPaths.Root`. `CrystalWindowHeaderTests` asserts the DP only — it passes if the
`PinButton` block is deleted.

### 2.4 DevOps / release + security — 6/10

CI and the 1.1.0 artefacts are in good shape (5 SHA-pinned actions that match their v4 tags, Dependabot,
`SECURITY.md`, provenance attestation, a vulnerability step that throws, both TFMs tested, template
smoke); the nuspec has id/version/MIT/icon/readme/repository. The release *process* is not: the published
release sits on history that is not on the default branch (`main` is upstream 1.0.0, 72 commits behind;
the fork has no `main` merge since the fork), `SECURITY.md` claims fixes come on `main`; NuGet publish has
never run (404 on nuget.org) and the "no key" branch is green, and it would push the `.nupkg` only — the
`.snupkg` is never pushed; the template pins `BIMSoftwareDev.Crystal.UI 1.0.1`, a version that exists
nowhere; nothing checks tag → csproj → CHANGELOG, the bump is prose; the GitHub Release body is the
auto-generated "Full Changelog" link instead of the curated CHANGELOG section; the `v1.1.0` tag is
lightweight and the `concurrency` group cancels in-progress runs on tags too; the `[Unreleased]` section
is curated (57 lines, 12 bullets), the released 1.1.0 section has a duplicated `### Fixed` heading.

### 2.5 Technical writer / DX + OSS maintainer — 7/10

Docs are accurate for the most part: the audit chain is linked from the README, `LOCALIZATION.md` matches
the repo (21 resx, 11 READMEs), `[Unreleased]` is editor-grade, the 12 READMEs have identical code blocks
and link sets. Two conversion-facing defects: the fork's README quick start installs the **upstream**
package id (`dotnet add package Crystal.UI`, README.md:70) and clones the upstream repo (README.md:266),
in all 12 files; and `README-nuget-eng.md` — the file the NuGet package page shows — is stale upstream copy
with zero mentions of the fork, the localization or the pin button. `ShowPinButton` is documented only in
CHANGELOG; the README "Repository structure" tree is stale (no `src/`, `tests/`, `templates/`, `tools/`,
"two projects" for three); the 12 hand-maintained READMEs (209 KB) are guarded only by heading equality
and mutual links, so prose/API drift is invisible; the language switcher labels Russian as `[Russian]` in
10 translations while `README.ru.md` uses native names.

### 2.6 Consumer — Revit plugin developer — 5/10 (see also 2.11)

The scaffold is substantial and `--revit2024` works (both variants build 0 warnings / 0 errors), and the
pin toggle is genuinely opt-in. But the path a plugin developer actually takes first,
`dotnet new crystal-revit-plugin` with the default package reference, builds a folder that contains
neither `Crystal.UI.dll` nor (on `--revit2024`) `System.Text.Json.dll`, because the template csproj sets
`CopyLocalLockFileAssemblies=false` and the Revit API refs are already `PrivateAssets="all"`; CI never sees
it because the smoke build always passes `-p:CrystalUIProject`. A modal dialog opened from a plugin has no
owner handle (`Application.Current` is null in Revit; `CrystalDialogs.DefaultOwnerHandle` is never set and
undocumented; the template does not set it). Stale 1.0.1 pins in `docs/MIGRATION.md` and the sample README;
`docs/REVIT-PLUGIN.md` mentions a `Strings.en` satellite that no longer exists.

### 2.7 Accessibility (folded into 2.2; see F4-DS-02…06)

WCAG 1.4.11 blind spot, `Link` in Dark 4.08:1, 16 hard-coded English names, no High Contrast theme, RTL
undocumented.

### 2.8 Performance engineer — 6/10

A single `CrystalTheme` costs 290 ms (net8) / 529 ms (net48) on the UI thread and the template declares
`<crystal:CrystalTheme />` in two places (the pane and the results window) — one fresh theme per
window/pane; `docs/REVIT-PLUGIN.md` has no shared-instance recipe. Every `CrystalWindow` is a layered
window (`WindowStyle=None` + `AllowsTransparency=True`), which loses the hardware path for large grid
windows on net48, with no documented opt-out. Budget 2000 ms against 290–529 ms observed, no recorded
baseline, and the budget measures a warm in-process theme — not a cold JIT or a per-window cost.
`Icons.json` is 2.92 MB (53 % of the 5.54 MB assembly) plus 1.18 MB of fonts; `trim_icons.py --subset`
exists but needs a source-tree replacement (no MSBuild property) and the library's own `IconDataTests`
fail on a subset.

### 2.9 Upstream maintainer — PR #3 — 4/10

Package identity on `upstream-pr` is correct and the branch fast-forwards from `upstream/main` with an
additive API (279 types in the snapshot, no removed type). But: two literal fork leftovers
(`SECURITY.md:17` advisories URL `BIMSoftwareDev`, `C:\src\Crystal.UI-fork\...` in the template README and
csproj, `docs/RELEASE.md:15` referencing absent audit files); the English-default break under a MINOR bump
with no `### Breaking`; pre-filled `[1.1.0]` and a `[1.0.1]` that upstream never published; 78 commits /
606 files / +63 101 −31 094 cannot be reviewed in one piece (proposed stack of six: build/CI/tests ~18,
refactor 9, English + XML docs ~5, localization 8, behaviour/features ~15, docs + README ~28); 14 of 78
commit subjects are Russian and four `docs(upstream-pr): …` fix-ups are not squashed; 21 languages and 12
READMEs are a product decision (suggest `en` + `ru` first, the other 19 satellites after agreement);
`LICENSE.txt` copyright was rewritten; `docs/RELEASE.md` and the CI triggers mention a `develop` branch
upstream does not have.

## 3. What changed since round 2 (closed or moved)

| Round-2 item | State at `170f69d` |
| --- | --- |
| F-01 tests on net48 | closed — per-TFM steps, 299 cases |
| F-03 SHA pins, Dependabot, CodeQL/scan, SECURITY.md | closed (CodeQL map/secret scanning not added — accepted) |
| F-04 LangVersion pinned | closed — `13.0` |
| F-05 XML docs `<param>`/`<returns>`, CS1573/1574 | closed — 0 warnings |
| F-06 NeutralResourcesLanguage | closed — `en` (see F4-OP-01: the flip itself is breaking) |
| F-07 provenance + NuGet path | half — provenance yes; publish never ran (F4-OP-03) |
| F-08 visual goldens breadth | closed for demo pages; dark/samples/template still open (F4-QA-04) |
| F-09 manual Windows a11y pass | **still open** (not re-audited here) |
| F-10 release 1.1.0 | closed — tag `v1.1.0`, Release run `50462749457` |
| F-11 docs cleanup | closed — round chain linked |
| F-12 perf reporting | half — summary yes, baseline no (F4-PE-03) |
| F-13 Revit 2024 template switch | closed — `--revit2024` builds clean |
| F-14 language switch recipe | closed in docs; the mechanism is broken for cached defaults (F4-AR-01) |
| F-15/F-16 analyzers | closed — VSTHRD100 as error |
| F-17 docs site | open (accepted, deferred) |
| F-19 icon subset | half — `--subset` needs a source-tree copy (F4-PE-04) |
| F-20 CODEOWNERS, bus factor | CODEOWNERS yes; bus factor still 1 |
| F-21 weak theme event | closed — `ThemeManager.Subscribe` (see F4-AR-04) |
| F-22 CI cache | closed — `setup-dotnet cache: true` (pack job uncached, F4-OP-08) |
| New since round 2 | 20 satellites + 12 READMEs, English default, 30 demo goldens, `TypeInitializerTests`, net48 host fix, `DataGridAssist` static-init fix, English screenshots, `ShowPinButton` |

## 4. Findings register (round 4)

Severity: **P0** — broken for a user today or blocking a merge; **P1** — next sprint; **P2** — next 1–2
months; **P3** — nice to have / when touching the area.

| ID | Role | Finding | Sev |
| --- | --- | --- | --- |
| F4-DS-01 (= AR-02) | Designer | Pin toggle's checked state renders identically to unchecked: local `Foreground` on the ToggleButton outranks the `IsChecked` style trigger; `Crystal.Button.Template` has no checked visuals; `AutomationProperties.Name` is static | P0 |
| F4-CS-01 | Consumer | Template built the default (package) way has no `Crystal.UI.dll` — `CopyLocalLockFileAssemblies=false`; masked because CI smoke always passes `-p:CrystalUIProject` | P0 |
| F4-UP-01 | Upstream | Fork leftovers on `upstream-pr`: `SECURITY.md:17` advisories URL, `C:\src\Crystal.UI-fork\...` in template README:37 and csproj:41, `docs/RELEASE.md:15` references absent audit files | P0 |
| F4-UP-02 (= OP-01) | Upstream | English-default switch is breaking, shipped under MINOR, no `### Breaking`, contradicts the PR's own `docs/SEMVER.md`; CHANGELOG's 1.1.0 also says "15 localized strings" vs 17 | P0 |
| F4-CS-02 | Consumer | net48 (`--revit2024`) template runs without `System.Text.Json.dll` — its window-state JSON throws in Revit 2024 | P1 |
| F4-CS-03 | Consumer | Modal dialog in Revit has no owner handle (`Application.Current` null; `DefaultOwnerHandle` never set/documented) | P1 |
| F4-PE-01 | Perf | One full `CrystalTheme` per window/pane (~290/529 ms each); template declares two | P1 |
| F4-PE-02 | Perf | Every `CrystalWindow` is a layered window (`AllowsTransparency=True`) — no documented opt-out for large windows on net48 | P1 |
| F4-AR-01 | Architect | Localized defaults frozen at type-init (`static readonly … = CrystalStrings.X`, `{x:Static}` in cached dictionaries) — runtime language switch does not reach new dialogs/ComboBox/DataGrid, docs promise it | P1 |
| F4-DS-02 | Designer | Non-text contrast (WCAG 1.4.11, 3:1) not audited; `Input` border 1.43:1 Light / 1.92:1 Dark; `A11Y-FOCUS.md` wrongly claims it is | P1 |
| F4-DS-03 | Designer | Pin toggle has no keyboard path (all caption buttons non-focusable, no command/key gesture) | P1 |
| F4-DS-04 (= AR-03) | Designer | 16 hard-coded English `AutomationProperties.Name` in theme XAML (caption buttons, ComboBox, DialogHost, PasswordBox, Tab, Tag, TextBox, Snackbar) | P1 |
| F4-DS-05 | Designer | `Crystal.Button.Link` in Dark 4.08:1 (Blue.5 on Background), pair absent from the audit; needs a link token | P1 |
| F4-QA-01 | QA | `CrystalWindowHeaderTests` tests the DP only — never the template, the binding, the tooltip or the automation name | P1 |
| F4-QA-02 | QA | Behaviour tests cover 2 controls; ~25 large public controls have none (of 330 cases 279 are static-ctor smoke, 38 goldens) | P1 |
| F4-QA-03 | QA | No coverage threshold, no test-count report, a skipped test passes CI | P1 |
| F4-OP-02 | DevOps | Release is not on the default branch (`main` 72 commits behind, `v1.1.0` not an ancestor); `SECURITY.md` says otherwise | P1 |
| F4-OP-03 | DevOps | NuGet publish never ran (404), "no key" branch is green; pushes `.nupkg` only, `.snupkg` never; attestation covers `.nupkg` only | P1 |
| F4-OP-04 | DevOps | Template pins a non-existent package version `BIMSoftwareDev.Crystal.UI 1.0.1`; the PackageReference path is never built; template not packed as a NuGet template | P1 |
| F4-DX-01 | Writer | All 12 READMEs install `dotnet add package Crystal.UI` and clone the upstream repo | P1 |
| F4-DX-02 | Writer | `README-nuget-eng.md` (the NuGet package page) is stale upstream copy: 0 mentions of the fork, localization, pin | P1 |
| F4-OP-05 | DevOps | No tag → csproj → CHANGELOG guard; bump is manual prose | P2 |
| F4-OP-06 | DevOps | GitHub Release body is the auto-generated "Full Changelog" link, curated CHANGELOG section discarded | P2 |
| F4-OP-07 | DevOps | No tag/branch ruleset; `v1.1.0` is a lightweight tag; `concurrency cancel-in-progress` applies to tags | P2 |
| F4-QA-04 | QA | Demo goldens are light theme 96 DPI only; dark theme, sample and template windows unguarded | P2 |
| F4-QA-05 | QA | Golden workflow sharp edges: `.gitignore` misses `views/*.actual.png`, recipe only in a code comment, 1-px height change = hard fail | P2 |
| F4-QA-06 | QA | Startup budget 2000 ms flat, no recorded baseline, summary written into the source tree | P2 |
| F4-DS-06 | Designer | No Windows High Contrast theme; the gap is not documented | P2 |
| F4-DS-07 | Designer | 73 hard-coded animation durations vs 4 `Crystal.Motion.*` tokens used in 2 files | P2 |
| F4-DX-03 | Writer | `ShowPinButton` documented only in CHANGELOG — no demo section → not in `docs/COMPONENTS.md`; README components table does not mention pin or 21 languages | P2 |
| F4-DX-04 | Writer | README "Repository structure" stale (no `src/`, `tests/`, `templates/`, `tools/`, "two projects" for three); template never mentioned | P2 |
| F4-DX-05 | Writer | 12-README sync cost (~209 KB) with a guard that cannot catch prose drift; no README rule in CONTRIBUTING | P2 |
| F4-CS-04 | Consumer | Stale 1.0.1 pins in `docs/MIGRATION.md:19` and sample README:49; no upgrade note for the English-default flip; `REVIT-PLUGIN.md` mentions a `Strings.en` satellite that no longer exists | P2 |
| F4-PE-03 | Perf | Startup budgets loose (3.8×–13.8×); measures a warm in-process theme, not cold JIT or per-window cost | P2 |
| F4-PE-04 | Perf | Icon subset needs a source-tree replacement (`trim_icons.py`), no MSBuild property; library's `IconDataTests` fail on a subset | P2 |
| F4-UP-03 | Upstream | PR pre-fills the maintainer's releases (`[1.1.0]`, `[1.0.1]`, `<Version>1.1.0</Version>`) | P1 |
| F4-UP-04 | Upstream | Not a reviewable unit: 78 commits / 606 files / +63 101 −31 094; six-PR stack proposed (see 2.9) | P1 |
| F4-UP-05 | Upstream | 14 of 78 commit subjects Russian; four `docs(upstream-pr): …` fix-ups not squashed | P1 |
| F4-UP-06 | Upstream | 21 languages + 12 READMEs are a product decision; suggest `en` + `ru` in the PR, the rest after agreement | P1 |
| F4-UP-07 | Upstream | `docs/RELEASE.md` and CI triggers mention a `develop` branch upstream does not have | P2 |
| F4-UP-08 | Upstream | `LICENSE.txt` rewritten with copyright and BOM; Threading.Analyzers bundled; nullable changes unmentioned in CHANGELOG | P2 |
| F4-AR-04 | Architect | `ThemeManager.Subscribe` weak-by-default kills inline lambdas; test passes only because no GC runs | P3 |
| F4-AR-05 | Architect | `Window.xaml` bypasses tokens (`HeaderHeight=53`, `Margin 16,0,9,0`, `CornerRadius=4`, logo 24) | P3 |
| F4-QA-07 | QA | `AccessibilityFocusTests._iconButtons` did not add `PinButton` | P3 |
| F4-DS-08 | Designer | RTL unsupported and undocumented | P3 |
| F4-DX-06 | Writer | Language switcher labels the Russian link `[Russian]` in 10 translations (native name only in `README.ru.md`) | P3 |
| F4-DX-07 | Writer | No docs index / docs site; round-1 audit not in the README docs list | P3 |
| F4-DX-08 | Writer | Bus factor 1; PR checklist has no "translations updated" line | P3 |

## 5. Plan for round 5

### P0 — fix now (one small commit each)

1. **Pin toggle state** (F4-DS-01, F4-DS-03). Move the default `Foreground` from the `PinButton` element into
   `Crystal.Style.Window.PinButton` so the `IsChecked` trigger paints; give the checked state a visible
   accent (icon `Pin`/`PinOff` or a filled ghost background); switch `AutomationProperties.Name` via the
   same trigger; make the toggle keyboard-reachable (a `RoutedCommand` + `KeyBinding`, or `IsTabStop=True`
   for this one caption button with a focus ring). Add a template-level test: `ApplyTemplate()`,
   `FindName("PinButton")`, `IsChecked` → `Topmost`, tooltip and name for both states.
2. **Revit template default path** (F4-CS-01, F4-CS-02). Drop `CopyLocalLockFileAssemblies=false` (or set it
   true); add a CI smoke build of the generated project *without* `-p:CrystalUIProject` that asserts
   `bin/Release` has `Crystal.UI.dll`, a satellite `ru/Crystal.UI.resources.dll`, and — on `--revit2024` —
   `System.Text.Json.dll`. While there, bump the pin and the `docs/MIGRATION.md`/sample README pins,
   materialise the `CrystalTheme` once per process in the template and document the shared-instance recipe
   (F4-PE-01, F4-CS-04), and set `CrystalDialogs.DefaultOwnerHandle = application.MainWindowHandle` in the
   plugin's `OnStartup` (F4-CS-03).
3. **`upstream-pr` fork leftovers** (F4-UP-01). Fix `SECURITY.md:17`, the two `C:\src\Crystal.UI-fork`
   paths, the `docs/RELEASE.md:15` line; add a guard grep for `BIMSoftwareDev|Crystal\.UI-fork|AUDIT-2026`
   to the branch's CI.
4. **Breaking marker + release numbering** (F4-UP-02, F4-OP-01). Add a `### Breaking` block to
   `[Unreleased]` for the English-default flip (migration already in `docs/MIGRATION.md`), fix the "15
   strings" count, and record the deliberate exception in `docs/SEMVER.md`; on `upstream-pr` strip the
   pre-filled `[1.0.1]`/`[1.1.0]` sections and revert `<Version>` (F4-UP-03).

### P1 — next sprint

5. **Contrast blind spot** (F4-DS-02, F4-DS-05). Add a `UI_PAIRS` ~3.0 list to `tools/contrast_audit.py`
   (Input/Border/FocusRing/Ring/Link); raise `Crystal.Brush.Input` to a ≥3:1 neutral; add
   `Crystal.Brush.Link` (Blue.5 Light / Blue.4 Dark) for `Crystal.Button.Link`; correct the false sentence
   in `docs/A11Y-FOCUS.md`.
6. **Localize the 16 screen-reader names** (F4-DS-04): add the keys to `Strings.resx` + 20 satellites and
   `CrystalStrings`, bind them, and extend the guard test to fail on any `AutomationProperties.Name="…"`
   literal left in `Themes/*.xaml`.
7. **Frozen localized defaults** (F4-AR-01): register the defaults as `null` and resolve at use time (or
   coerce), replace `{x:Static}` captions with a DP resolved per read; add a test that changes
   `CurrentUICulture` after the types are initialised and asserts a fresh dialog/ComboBox/DataGrid caption.
8. **QA gates** (F4-QA-01, F4-QA-02, F4-QA-03): pin-toggle template test; behaviour tests for DialogHost,
   DrawerHost, DataGridAssist, TreeViewAssist.CheckBoxes, SideNavigation; a pwsh step that reads the trx
   counters into the job summary and fails on `skipped > 0`, plus a coverage fail-under matched to the
   measured line coverage.
9. **Release process** (F4-OP-02…06): merge `develop` into `main` (or move the tag) so the release is on the
   default branch; make the publish real — `dotnet nuget push artifacts/*.nupkg artifacts/*.snupkg`, a
   warning annotation when the key is absent, attest `artifacts/*`; a pack-job guard on tag ↔ csproj ↔
   CHANGELOG; release body from the CHANGELOG section; a `tools/bump_version.py`; the template's pin and
   template packaging as its own NuGet item.
10. **README/npm-grade accuracy** (F4-DX-01, F4-DX-02): `BIMSoftwareDev.Crystal.UI` + fork clone URL in all
    12 READMEs; regenerate `README-nuget-eng.md` from `README.md` and add a guard that it names the fork
    package; fix the "Repository structure" tree and mention `dotnet new crystal-revit-plugin` (F4-DX-04);
    document `ShowPinButton` (demo section → `docs/COMPONENTS.md`) and the 21 languages (F4-DX-03).
11. **PR #3 restructure** (F4-UP-04, F4-UP-05, F4-UP-06): split into the six stacked PRs; reword the 14
    Russian subjects and squash the `docs(upstream-pr)` fix-ups; keep `en` + `ru` in the main PR and move
    the 19 other satellites + 11 READMEs to a follow-up; replace `develop` with `main` in the upstream copy
    of `RELEASE.md`/CI (F4-UP-07).
12. **Perf documentation** (F4-PE-02, F4-PE-03, F4-PE-04, F4-QA-06): `docs/PERF.md` with the dated CI
    baseline and per-TFM budgets; a documented `AllowsTransparency=False` opt-out for large net48 windows;
    an `<CrystalUI_IconsJson>` MSBuild property with the full-set tests skipped when overridden.

### P2 — next 1–2 months

- Golden coverage: dark-theme demo goldens for a subset, sample/template window goldens; `.gitignore` for
  `views/*.actual.png`; a "Visual goldens" section in CONTRIBUTING; allow a ±2 px height drift (F4-QA-04,
  F4-QA-05).
- High Contrast theme from `SystemColors`; motion tokens enforced; RTL paragraph in `LOCALIZATION.md`
  (F4-DS-06, F4-DS-07, F4-DS-08).
- Repo hygiene: `upstream-pr` in CI triggers, artifact retention, dependabot `/templates`, pack-job cache
  (F4-OP-08); tag/branch rulesets, annotated tags (F4-OP-07).
- README sync guard: compare fenced code blocks and link targets in `ReadmeLocalizationTests`; a README
  paragraph in CONTRIBUTING and the PR checklist (F4-DX-05, F4-DX-08); a native Russian label in switchers if
  the English-only allowlist is extended to the switcher line, or leave as documented convention
  (F4-DX-06).
- `README-nuget-eng.md` stays regenerated by a generator; round-1 audit as a README docs list entry
  (F4-DX-07).
- `ThemeManager.Subscribe`: strong-by-default with an explicit weak variant or a GC-stress test (F4-AR-04);
  `Window.xaml` literals → tokens (F4-AR-05); `PinButton` in `AccessibilityFocusTests._iconButtons`
  (F4-QA-07).
- `LICENSE.txt` restored to the upstream placeholder with contributors, analyzers split out, nullable
  changes noted (F4-UP-08).

### P3 — when touching the area

- Docs site (DocFX/mkdocs) — still deferred (F-17).
- Manual Windows accessibility pass (F-09) — still not done.
- A second code owner / maintainer; the PR checklist "translations updated" line.
- CodeQL / secret scanning on the fork (was accepted as not needed in round 2 — revisit if the fork
  becomes public-facing).

### What not to do

- No new controls for the count, no port to other frameworks, no dependency in the core library.
- Do not relax the guards (English-only, `CS1591`, contrast, icon trim, token glossary, snapshot) to make a
  change green.
- Do not add more languages, READMEs or themes before the P0s above are fixed; 21 languages already carry
  maintenance weight, and the audit shows the documentation drift it causes.
- Do not merge PR #3 as one unit; do not push the English-default flip under a MINOR without a BREAKING
  note.
