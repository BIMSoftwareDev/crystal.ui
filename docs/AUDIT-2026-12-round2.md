# Audit round 2 — Crystal.UI fork — by role, with a follow-up plan

Date: 2026-12-19. Subject: the fork `https://github.com/BIMSoftwareDev/crystal.ui`, branch `develop`, commit `c6ffefa`.
Baseline: [AUDIT-2026-12.md](AUDIT-2026-12.md) — round 1 of 2026-12-17 on upstream `Crystal.UI` 1.0.0 (`db199fa`).
Method: reading the source and markup, scripted checks (`tools/contrast_audit.py`, `tools/trim_icons.py --check`,
`tools/gen_tokens_doc.py --check`, inventory greps), `git log`, the CI history (runs 50315511583 … 50400413300).

## 0. Summary

**Verdict:** the plan of round 1 (P0–P3) is closed. The repository now has the "trust layer":
tests and visual baselines, CI on both target frameworks, an API snapshot, localization, accessibility checks,
100 % XML docs with `CS1591` as a build error, an English-only guard, a Revit plugin template and a showcase.
There are **no P0 findings**. What is left is hardening and the long tail of maintenance (P1–P3 below).

| Axis | Round 1 | Now | Why |
| --- | ---: | ---: | --- |
| Design system (tokens, theme parity) | 8/10 | 9/10 | palette 286 = 286, schemes 207 = 207, 63 metrics, 0 raw colors outside the palette (was 1); contrast audit 84 pairs AA in CI; `docs/TOKENS.md` generated with a `--check` step |
| Component coverage | 7/10 | 8/10 | 117 control files, 1018 DPs, 58 converters, 1540 icons, window/dialog/snackbar infrastructure, demo with 33 XAML views |
| Architecture and code quality | 6/10 | 8/10 | all god classes split into `partial` parts; `Nullable` clean; 100 % XML docs; analyzers on; longest hand-written file 600 lines (Banner.cs) |
| Tests and QA | 1/10 | 6/10 | 43 test cases (36 methods + theory rows), API snapshot (279 types), 4 visual baselines, control smoke test, focus/icon-name guards, Cyrillic guard; still shallow behavioral coverage, net48 untested at runtime |
| CI/CD and releases | 2/10 | 7/10 | `build-test` on windows-latest (net48 + net8.0-windows), 3 tool checks, tests, template smoke; `pack` on a `v*` tag → GitHub Release; gaps: tag-pinned actions, no Dependabot/CodeQL, no NuGet publish |
| Documentation and DX | 3/10 | 8/10 | README + 8 guides + generated COMPONENTS/TOKENS, NuGet readme, 100 % XML docs in the package; no docs site, docs are summary-only |
| Accessibility (a11y) | 5/10 | 7/10 | contrast script in CI, focus audit doc + tests, 19 `AutomationProperties.Name`, `FocusVisualStyle={x:Null}` down to 4 reviewed places; manual Windows pass (Accessibility Insights, screen reader, high contrast) still outstanding |
| Localization | 3/10 | 7/10 | `Strings.resx` (ru neutral) + `Strings.en.resx`, `CrystalStrings`, key-parity and culture tests; only ru/en, no `NeutralResourcesLanguage`, demo not localized |
| Licenses and compliance | 4/10 | 8/10 | real copyright in `LICENSE.txt`, `NOTICE.md` (Lucide ISC, Inter/Comfortaa/Geist Mono OFL 1.1); no `SECURITY.md`, no package signing/provenance |
| Suitability for Revit | 8/10 | 8/10 | net48 + net8.0-windows, zero dependencies, `dotnet new` template + DockablePane guide + sample windows; runtime validation in Revit itself still manual |
| Bus factor / maintenance | 2/10 | 4/10 | 53 commits, mostly one author (42) + upstream history; CONTRIBUTING, CODE_OF_CONDUCT, issue/PR templates, PR #3 to upstream open; still no second maintainer |

## 1. Inventory (facts at `c6ffefa`)

### Code

- `src/Crystal.UI`: **311 `.cs`, 49 437 lines; 78 `.xaml`, 17 942 lines** (≈67 k lines). (Round 1: 185 / 40 400; 42 / 17 622.)
- Public API: **279 public types**, **1018 `DependencyProperty`** (was 1017), 58 converter files, 1540 icons in `Icons.json`
  (**2.92 MB**, was 7.17 MB), Inter / Comfortaa / Geist Mono embedded fonts.
- Test code: `tests/Crystal.UI.Tests` — 19 files, 1560 lines, 43 test cases (36 methods + theory rows), 4 PNG baselines.
- Demo: `src/Crystal.UI.Demo` — 53 `.cs`, 33 `.xaml` (Prism, ShowMeTheXAML — demo-only).
- Samples: `samples/CrystalClashRevitDemo` — 6 `.cs`, 5 `.xaml` in the solution; screenshots re-rendered in English.
- Template: `templates/crystal-revit-plugin` — 10 `.cs`, 2 `.xaml`; CI smoke test (`dotnet new` + build).
- Tools: 4 Python scripts (`contrast_audit`, `trim_icons`, `gen_tokens_doc`, `gen_components_doc`).

### Largest files (after decomposition)

- C#: `PackIconKind.cs` 1549 (generated), `CrystalThemeKeys.cs` 831 (341 theme keys + enums), `Banner.cs` 600,
  `Tag.Properties.cs` 546, `SideNavigation.cs` 524, `SnackbarMessage.cs` 504, `SmartHint.cs` 481, `Actionbar.cs` 472,
  `DataGridAssist.cs` 450, `DrawerHost.Animation.cs` 447. Round 1 had 8 files of 1000–2000 lines — none left.
- XAML: `ComboBox.Template.xaml` 632 (budget 650), `Tag.xaml` 522, `TextBox.Template.xaml` 430,
  `Expander.Header.xaml` 413, `PasswordBox.Template.xaml` 409, `DrawerHost.xaml` 404, `TreeView.Item.xaml` 402.

### Tokens and themes

- Palette: Light 286 = Dark 286; schemes: Light 207 = Dark 207; metrics 63; `DynamicResource` 1405 / `StaticResource` 808.
- Raw colors outside palette/schemes/tokens: **0** (test `Themes_do_not_contain_hardcoded_hex_colors_outside_palette_schemes_and_tokens`).
- Contrast: 84 text/background pairs, every pair passes WCAG AA 4.5:1 (CI step).
- Token glossary `docs/TOKENS.md`: 459 lines, `--check` clean; component index `docs/COMPONENTS.md`: 215 lines, 124 sections.

### Engineering

- Nullable annotations: 0 warnings; `GenerateDocumentationFile=true`, `CS1591` is a build error
  (`<WarningsAsErrors>$(WarningsAsErrors);CS1591</WarningsAsErrors>`), `PackIconKind` exempt via `#pragma`.
- XML docs: ~4250 `<summary>` blocks in 300 files — 100 % of public/protected declarations, enum members and interface members.
- Tests cover: token parity (4), resource resolvability + raw colors (2), converters (4 theory cases), `ThemeManager`/`BaseRadius` (6),
  public API snapshot (1), localization (5), visual regression (4 cases), control smoke (1), icons (3) + startup budgets (2),
  theme dictionary structure (4), accessibility focus + icon automation names (2), English-only guard (1).
- CI: `.github/workflows/ci.yml` — `build-test` (windows-latest: contrast, icons, tokens, restore/build net48+net8.0-windows,
  test, artifact upload, template smoke) and `pack` on `v*` (pack + GitHub Release, `contents: write`).
  Actions used by tag: `actions/checkout@v4`, `actions/setup-dotnet@v4`, `actions/upload-artifact@v4`, `softprops/action-gh-release@v2`.
- Git: 53 commits; authors `BIMSoftwareDev` 42, `a.k.andreev` 8, `Alex` 3. No tags on the fork yet.
- Documentation: `README.md` 14.4 KB, `README-nuget-eng.md` 10.8 KB, guides: `TOKENS`, `COMPONENTS`, `COMPANY-THEME`,
  `REVIT-PLUGIN`, `SEMVER`, `MIGRATION`, `A11Y-FOCUS`, `AUDIT-2026-12` (+ this round 2), `CHANGELOG` (Unreleased + 1.0.1 + 1.0.0).

## 2. By role

### 2.1 Architect / lead WPF developer

**Good:** zero runtime dependencies; `net48` + `net8.0-windows`; three-layer tokens and `BaseRadius` live scaling;
weak references and caches in `ThemeManager`/`PackIconDataFactory`; virtualization in `DataGrid`;
`partial` decomposition of all god classes; XML docs enforced by the compiler; public API pinned by a snapshot test (279 types, 5505 members);
`Nullable` clean; no `TODO`/`FIXME` markers.
**Risks:** `<LangVersion>latest</LangVersion>` in `Directory.Build.props` and `Crystal.UI.csproj` — the accepted C# version
moves with the SDK; behavioral tests are thin for the stateful code (`SnackbarMessageQueue`, `DialogHost` state machine,
`ComboBoxAssist.Search`, `DataGridAssist`); tests only run on net8.0-windows (`net48` is compiled, never executed);
two `async void` handlers exist (both wrapped in try/catch) with no analyzer forbidding new ones;
`ThemeManager.ThemeChanged` is a static event (documented: unsubscribe).
**What to do:** pin `LangVersion` (e.g. `13.0`); multi-target the test project for `net48`; add tests for the queue and dialog state machines;
optional `Microsoft.VisualStudio.Threading.Analyzers` (VSTHRD100) to ban `async void`.

### 2.2 Designer / design-system owner

**Good:** palette/scheme parity ideal (286/207 keys 1:1); contrast measured for 84 pairs and enforced in CI;
`Crystal.Brush.Destructive.Text` and `Overlay` tokens landed; brand override guide (`COMPANY-THEME.md`);
token glossary generated from the theme; 1540 Lucide icons; component index from the demo (124 sections);
dark theme is a first-class scenario and the README showcase demonstrates both.
**Risks:** no per-component page with states/sizes (states are only inside the demo application);
no "do / don't" examples for combining components (Card/Tag/Badge); icon set size is a weight/consistency choice
(1540 Lucide icons at 2.92 MB embedded); no documented motion/animation spec beyond metric tokens.
**What to do:** a states/sizes matrix in the demo or docs; a Do/Don't gallery from the composites; document the motion tokens
(`Crystal.Duration.*` / easing) in `TOKENS.md` (generator already lists them).

### 2.3 QA / test engineer

**Good:** 43 cases in 12 test classes; 4 visual baselines (Light/Dark × 100/150 % DPI, pixel tolerance);
offscreen render smoke of every public control; API snapshot test with an `.actual.txt` artifact; theme dictionary structure tests
(line budget 650, every source resolves, every part merged, every StaticResource reachable);
accessibility focus guard + icon button names guard; English-only guard; `trx` + baselines uploaded as artifacts.
**Risks:** 43 cases for ~58 k library lines is **shallow behavioral coverage** — `SnackbarMessageQueue`, `DialogHost`,
`DrawerHost` animations, `ComboBoxAssist.Search`, `DataGridAssist` logic have no unit tests; no coverage collection/report in CI;
visual baselines cover one code-built scene, not the 33 demo views or the sample/template windows; `net48` is not executed in tests;
performance tests are budget-only (5000 ms) and their numbers stay in test output; no tests for the demo app.
**What to do:** coverage collection (`--collect:"XPlat Code Coverage"`) + artifact/gate; add unit tests for queue/dialog/search logic;
add demo-view goldens; run the test project on `net48` too; tighten the startup budget after measuring (e.g. 10× the observed value).

### 2.4 DevOps / release engineer

**Good:** CI works on both target frameworks and on `windows-latest`; concurrency group with cancel-in-progress;
`pack` job gated by `refs/tags/v*` with `permissions: contents: write`; version resolved from the tag;
`snupkg` symbols + SourceLink; deterministic build + `ContinuousIntegrationBuild` under CI; template smoke test (installs the `dotnet new`
template, generates a project and builds it against the library sources); `workflow_dispatch` added for branch runs;
artifact upload with `if: always()`.
**Risks:** actions are pinned by mutable major tags (supply-chain risk); no Dependabot for actions/NuGet; no CodeQL or
`dotnet list package --vulnerable --include-transitive` step; no NuGet publish step (the package only rides on the GitHub Release
assets) and no package signing/provenance; no NuGet cache in CI; fork has no git tag yet so `pack` never ran
(`CHANGELOG` `[Unreleased]` holds a release worth of changes → next version is **1.1.0**, not 1.0.1).
**What to do:** pin actions by SHA + Dependabot; add `SECURITY.md` and a vulnerability scan step; decide the NuGet publishing path
(trusted publishing / API key secret); tag `v1.1.0` after the CHANGELOG is trimmed; add `actions/setup-dotnet` cache.

### 2.5 Technical writer / DX

**Good:** README updated with showcase (4 ClashCheck windows + 3 composites), code samples and docs index;
8 guides + generated glossary and components; XML docs in the package so IntelliSense shows summaries (all 279 public types documented);
`README-nuget-eng.md`; template README; `MIGRATION.md`, `SEMVER.md`, `REVIT-PLUGIN.md`, `COMPANY-THEME.md`, `A11Y-FOCUS.md`;
the repository is English-only (a guard test enforces it), which removes the mixed-language drift of round 1.
**Risks:** XML docs are `<summary>` only — no `<param>`/`<returns>`/`<remarks>` and no `<see cref>` cross-links;
no published documentation site (DocFX/mkdocs); `docs/AUDIT-2026-12.md` (round 1) keeps its 2026-12-17 numbers — it is now a historical baseline
(this file is the current audit); the changelog `[Unreleased]` section is 229 lines long and needs an editor pass before release.
**What to do:** add `<param>`/`<remarks>` to the main public methods and turn `CS1573`/`CS1574` into errors; a docs site is optional,
the generated markdown already reads well; link this round-2 audit from the README docs list and annotate the round-1 file as the baseline.

### 2.6 OSS maintainer / community

**Good:** CONTRIBUTING, CODE_OF_CONDUCT (Contributor Covenant 2.1), issue forms (bug/feature), PR template; CHANGELOG (Keep a Changelog);
MIT with real copyright holders; NOTICE for third-party assets; fork/upstream relationship documented;
PR #3 open against upstream `andreev777/Crystal.UI` (43 commits, mergeable).
**Risks:** still effectively one maintainer on the fork (53 commits: 42 by `BIMSoftwareDev`); no SECURITY.md / CODEOWNERS;
upstream PR has no review yet — the fork and upstream will diverge if it is not merged; no release/tag on the fork.
**What to do:** add `SECURITY.md` and `CODEOWNERS`; decide the upstream policy (merge PR, or declare the fork independent);
cut `v1.1.0` and publish the fork's changelog; keep PR #3 rebased.

### 2.7 Accessibility specialist

**Good:** contrast is scripted and gating (84 pairs, AA); focus audit documented in `docs/A11Y-FOCUS.md`;
tests guard that no tabbable style hides the focus adorner without drawing its own ring and that 30 icon-only buttons have
`AutomationProperties.Name`; 19 `AutomationProperties.Name` in theme XAML; `FocusVisualStyle={x:Null}` only in 4 reviewed places;
localized strings feed screen readers through `CrystalStrings` (`DialogClose`, `DialogCopied`, Actionbar/ComboBox/DataGrid captions).
**Risks:** no automated test of tab order / keyboard traversal; screen reader names cover icon buttons only — verification of the
full control set needs Accessibility Insights on Windows; high-contrast (`SystemParameters.HighContrast`) behaviour is untested;
no RTL check; the "keyboard only" pass over the demo views was never run.
**What to do:** a Windows checklist run (Accessibility Insights, Narrator pass, keyboard-only sweep of the demo, high-contrast mode);
add a smoke test for tab-order existence on composite controls; record the results in `docs/A11Y-FOCUS.md`.

### 2.8 Lawyer / compliance

**Good:** MIT `LICENSE.txt` with `© 2026 andreev777 (Crystal.UI)` + `© 2026 BIMSoftwareDev and Crystal.UI contributors`;
`NOTICE.md` lists Lucide (ISC) and Inter / Comfortaa / Geist Mono (OFL 1.1) with links to the license texts;
`README-nuget-eng.md`; package metadata consistent (`BIMSoftwareDev.Crystal.UI`, Authors `andreev777; BIMSoftwareDev`,
RepositoryUrl = fork); no GPL/AGPL dependencies; the demo-only dependencies (Prism, ShowMeTheXAML, AvalonEdit) are MIT/Apache-class.
**Risks:** no `SECURITY.md` (vulnerability reporting policy); no package signing or provenance attestation;
GitHub Actions used by tag, not by SHA; no explicit statement of the third-party NuGet licenses for demo/template packages
(`Nice3point.Revit.Api.*` is referenced by the template only with `PrivateAssets="all"` — fine).
**What to do:** add `SECURITY.md`, pin actions by SHA, consider `nuget` signing / `actions/attest-build-provenance` for releases.

### 2.9 Consumer — a Revit plugin developer

**Good:** `dotnet new crystal-revit-plugin` template that builds in CI; DockablePane host, theme sync with `UIThemeManager`
(`ThemeType.UITheme`), long-operation recipe (Snackbar Loading → Success/Error, ProgressBar, CancellationToken),
modeless `CrystalWindow` with `DataGrid`, window placement persistence to `%LOCALAPPDATA%`;
`REVIT-PLUGIN.md` builds the theme into `UserControl.Resources` because a Revit plugin has no WPF `Application`;
`samples/CrystalClashRevitDemo` shows four realistic clash-detection windows; `net48` covers Revit ≤ 2024 and `net8.0-windows` Revit 2025+.
**Risks:** the template project targets Revit 2025 by default (`net8.0-windows`, `Nice3point.Revit.Api.*` 2025.4.60);
Revit 2024 requires editing `TargetFramework`/package versions (documented but manual); the library never talks to the real
Revit API — plugin-specific glue is only compile-checked via the smoke build; a 2.9 MB `Icons.json` + ~1 MB fonts are embedded
in the plugin folder; no guidance on plugin packaging (folder layout, `.addin`, signing).
**What to do:** a second template parameter for Revit 2024 (or a `-TargetFramework` switch); a "package a plugin" section in
`REVIT-PLUGIN.md`; mention the embedded size and how to trim icons if needed.

### 2.10 End user — a construction engineer

**Good:** professional density (13 px type, 32 px rows), keyboard-focus rings, WCAG AA contrast, English and Russian UI;
dark theme for long modelling sessions; dialog/snackbar/banner wording comes from resources; showcase screenshots show English UI.
**Risks:** UI language depends on `CultureInfo.CurrentUICulture` only (no in-app language switch helper);
only ru/en; there is no visible guidance on what the destructive/red buttons do (only colour semantics);
no per-locale screenshots for Russian (docs images are English).
**What to do:** document how to force a language (`CultureInfo.CurrentUICulture = ...`) and expose a small switch recipe ();
optionally add Russian screenshots to the showcase.

### 2.11 Security reviewer

**Good:** library has **zero** package dependencies; test project uses only Microsoft.NET.Test.Sdk/xunit; SourceLink is a
build-only dependency; no network calls, no file system writes in the library (the template writes `%LOCALAPPDATA%` window state);
no `Process.Start`/`Assembly.Load` on external paths; input parsing limited to `Icons.json` at build time.
**Risks:** Actions pinned by tag; no vulnerability scan in CI; no `SECURITY.md`; no dependency locking; release job has
`contents: write` on a tag push (normal, but the tag is mutable on the remote); nuget package not signed.
**What to do:** SHA-pin actions, add `dotnet list package --vulnerable` + Dependabot, `SECURITY.md`, protect release tags.

### 2.12 Performance engineer

**Good:** startup budget tests (`Icons.json` parse, theme creation ≤ 5000 ms), icon trimming (−59 %, 7.17 → 2.92 MB) with a CI
`--check`, frozen geometries + `Lazy` search index in `PackIconDataFactory`, virtualization on the DataGrid, `DynamicResource`
for live theme switches; `ThemeDictionaryStructureTests` keeps each theme file ≤ 650 lines.
**Risks:** 5000 ms budgets only catch an order-of-magnitude regression — earlier measurements (icon parse ~250–400 ms,
theme creation ~50–150 ms on a desktop) are not recorded or emitted to the CI summary; no allocation/startup benchmark;
`Icons.json` embedded for every plugin; visual regression renders a full scene at 2 DPI scales but no memory check.
**What to do:** print the measured milliseconds into the job summary (`$GITHUB_STEP_SUMMARY`), tighten budgets once measured,
record the baseline in `docs/`; consider an optional "icons subset" build property for size-sensitive plugins.

### 2.13 Upstream maintainer / code reviewer of PR #3

**Good:** PR #3 brings 43 commits that are clean and reviewable: tests, CI, docs, a11y, localization, decomposition, XML docs,
English-only tree; identity restored for upstream (`PackageId Crystal.UI`, `Authors andreev777`, upstream URLs, fork-only docs removed).
**Risks:** the PR is large (43 commits, 300+ files with the XML-doc pass) — reviewers need guidance: which commits are mechanical
(XML docs, English translation) vs behavioral (a11y fixes, `DialogCopied`, `OnCopyTextClick` async);
`docs/AUDIT-2026-12.md` / `MIGRATION.md` exist only on the fork branch.
**What to do:** split the PR into stacked PRs if the maintainer wants smaller review units (1: tests+CI, 2: a11y+i18n, 3: docs/English,
4: XML docs), or ask for a review guide in the PR body.

## 3. What round 1's plan delivered (closed)

| Round 1 item | State | Evidence |
| --- | --- | --- |
| P0.1 LICENSE + NOTICE | done | `LICENSE.txt`, `NOTICE.md` |
| P0.2 `.editorconfig`, `Directory.Build.props` | done | nullable on, deterministic, CI build |
| P0.3 GitHub Actions build/test/pack | done | `.github/workflows/ci.yml` (runs 50400122564, 50400413300) |
| P0.4 test project (parity, refs, converters, ThemeManager, BaseRadius) | done | 43 cases, 12 classes |
| P0.5 `GenerateDocumentationFile`, SourceLink, snupkg | done | csproj, `CS1591` as error |
| P0.6 spot fixes (`Thread.Sleep`, `async void`, static field, `#000000`) | done | `Task.Delay`, try/catch, `Overlay` token |
| P0.7 fork package metadata | done | `PackageId BIMSoftwareDev.Crystal.UI` |
| P0.8 CHANGELOG, CONTRIBUTING, issue/PR templates | done | files present |
| P1.1 API snapshot + SemVer | done | `PublicApi.snapshot.txt`, `docs/SEMVER.md` |
| P1.2 visual regression + control smoke | done | 4 baselines, `ControlSmokeTests` |
| P1.3 god-class decomposition | done | all `*.Properties/*.Template/*.Parts` partials |
| P1.4 localization resx ru/en | done | `Strings.resx`, `Strings.en.resx`, `CrystalStrings` |
| P1.5 contrast script + focus audit | done | `tools/contrast_audit.py`, `docs/A11Y-FOCUS.md` |
| P1.6 docs: components, company theme, migration, tokens | done | `docs/*.md`, generators with `--check` |
| P1.7 Brand override example | done | `docs/COMPANY-THEME.md` |
| P2.1 `dotnet new` Revit template + DockablePane | done | `templates/crystal-revit-plugin`, CI smoke |
| P2.2 long-operation recipe | done | template `ClashScanService`, `docs/REVIT-PLUGIN.md` |
| P2.3 plugin composites | done | demo views + `docs/composites/*.png` |
| P2.4 theme sync with Revit, window persistence | done | template `RevitThemeSync`, `WindowPlacement` |
| P2.5 performance trimming + startup measurement | done | `tools/trim_icons.py`, `StartupPerformanceTests` |
| Shared focus / a11y names / i18n gaps | done | 77cf98b, 13cf6ed, 8f1ec28 |
| English-only repository | done | `bbeca8c`, `EnglishOnlyTests` |
| XML docs 100 % | done | `ea4d049`, `c6ffefa` |

## 4. Findings register (round 2)

Severity: P1 — do in the next sprint; P2 — next 1–2 months; P3 — nice to have / when touching the area.

| ID | Role | Finding | Severity |
| --- | --- | --- | --- |
| F-01 | QA | Tests run only on net8.0-windows; the net48 assembly is built but never executed | P1 |
| F-02 | QA | Behavioral coverage is shallow (43 cases / ~58 k lines); no coverage collection in CI | P1 |
| F-03 | DevOps/Security | Actions pinned by tag (not SHA); no Dependabot, CodeQL or vulnerability scan; no `SECURITY.md` | P1 |
| F-04 | Architect | `LangVersion latest` in `Directory.Build.props` and the csproj — not pinned to a concrete C# version | P1 |
| F-05 | Writer | XML docs are `<summary>` only — no `<param>`/`<returns>`/`<remarks>`; `CS1573`/`CS1574` not enforced | P2 |
| F-06 | Localization | `[assembly: NeutralResourcesLanguage("ru")]` missing although the neutral resx is Russian | P2 |
| F-07 | DevOps | No NuGet publish path (package only attached to GitHub Release); no package signing/provenance | P2 |
| F-08 | Designer/QA | Visual baselines cover a single code-built scene, not the 33 demo views or sample/template windows | P2 |
| F-09 | A11y | Manual Windows audit (Accessibility Insights, Narrator, keyboard-only demo sweep, high contrast) not done | P2 |
| F-10 | DevOps | Fork has no tag yet: `pack` job never ran; `[Unreleased]` is release-sized → version should be 1.1.0 | P2 |
| F-11 | Writer | Round-1 `docs/AUDIT-2026-12.md` has stale numbers and is not marked as baseline; README does not list round 2 | P2 |
| F-12 | Perf | Startup budgets are 5000 ms and timings are not reported in the CI summary; measured baseline not recorded | P2 |
| F-13 | Revit consumer | Template defaults to Revit 2025; Revit 2024 needs manual csproj edits; no plugin packaging section | P2 |
| F-14 | End user | UI language follows `CurrentUICulture` only; no documented/ready language-switch recipe; only ru/en | P2 |
| F-15 | Security | Optionally ban new `async void` via analyzer (VSTHRD100); current two are try/catch-wrapped | P3 |
| F-16 | Architect | Analyzer severity mostly suggestions; consider `AnalysisLevel latest-recommended` + warnings-as-errors baseline | P3 |
| F-17 | DWX | No documentation site (DocFX/mkdocs); generated markdown is the current source of truth | P3 |
| F-18 | Localization | Demo and samples are hard-coded English (by design); `LocalizationTests` uses `\uXXXX` escapes (maintainability note) | P3 |
| F-19 | Perf | `Icons.json` (2.9 MB) + fonts embedded in every plugin; consider an optional icon-subset build property | P3 |
| F-20 | Maintainer | No CODEOWNERS; bus factor still ~1; PR #3 to upstream awaiting review (43 commits is a big review) | P3 |
| F-21 | Architect | `ThemeManager.ThemeChanged` static event — subscribers must unsubscribe (documented); consider a weak-event helper | P3 |
| F-22 | DevOps | No NuGet package cache in CI (`setup-dotnet cache` / `restore --locked`) — build minutes | P3 |
| F-23 | Revit consumer | Library never touches the real Revit API; only the template smoke-build covers the glue | P3 |

## 5. Plan for round 3

### P1 — next sprint

1. **Tests: behavior and net48** (F-01, F-02). Multi-target `Crystal.UI.Tests` (`net48;net8.0-windows`); add unit tests for
   `SnackbarMessageQueue` (queue/dedup/dismiss order), `DialogHost` state machine, `ComboBoxAssist.Search` filtering,
   `DataGridAssist` visibility/column logic; add `--collect:"XPlat Code Coverage"` + artifact in CI.
2. **Supply chain** (F-03). SHA-pin the four actions, add `.github/dependabot.yml` (github-actions + nuget),
   add `SECURITY.md`, add a `dotnet list package --vulnerable --include-transitive` CI step.
3. **Pin `LangVersion`** (F-04) to the version currently used and update it deliberately.

### P2 — next 1–2 months

4. **XML docs depth** (F-05): `<param>`/`<remarks>` on the main public methods, `<see cref>` where safe; make `CS1573`/`CS1574` errors.
5. **Localization polish** (F-06, F-14): `NeutralResourcesLanguage("ru")` attribute; a "language switch" recipe in README/docs.
6. **Release 1.1.0** (F-10): edit `[Unreleased]`, bump `Version`, tag `v1.1.0`, let the `pack` job publish the release; decide the NuGet feed path (F-07) and optionally add provenance attestation.
7. **Visual regression breadth** (F-08): add goldens for a handful of demo views in both themes; keep the scene baseline.
8. **Manual accessibility pass** (F-09): Accessibility Insights + Narrator + keyboard-only sweep on Windows; high-contrast theme check; write results into `docs/A11Y-FOCUS.md`.
9. **Performance reporting** (F-12): print measured timings to the CI job summary; tighten budgets to ~10× observed.
10. **Docs cleanup** (F-11): mark `AUDIT-2026-12.md` as round-1 baseline, link round 2 from README, archive stale numbers.
11. **Revit 2024 template switch** (F-13): a template parameter or documented `-p:` switch; plugin packaging section.

### P3 — when touching the area

- Analyzer hardening (F-15, F-16): `VSTHRD100`, `AnalysisLevel latest-recommended`, treat new warnings as errors in new code.
- `CODEOWNERS`, review guide for PR #3 / stacked PRs (F-20).
- Weak-event helper for `ThemeManager.ThemeChanged` (F-21).
- CI NuGet cache (F-22).
- Icon subset build property for size-sensitive plugins (F-19).
- Optional docs site (F-17).

### What not to do

- No new controls for the sake of the count; no Avalonia/MAUI port; no heavy dependencies in the core library;
- no breaking changes in `1.x` (the API snapshot test enforces it);
- don't relax the guards (English-only, CS1591, contrast, icon trim, token glossary) to make a change green.
