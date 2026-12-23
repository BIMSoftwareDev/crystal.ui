# Audit round 5 — Crystal.UI fork — by role, with a follow-up plan

Date: 2026-12-19. Subject: the fork `https://github.com/BIMSoftwareDev/crystal.ui`, branch `develop`,
commit `4bdfd42` (115 commits); the released `v1.2.0` is the annotated tag on `9a71c04` = `origin/main`.
Baselines: [AUDIT-2026-12.md](AUDIT-2026-12.md) (round 1), [AUDIT-2026-12-round2.md](AUDIT-2026-12-round2.md)
(round 2), [AUDIT-2026-12-round4.md](AUDIT-2026-12-round4.md) (round 4 — closed, released as 1.2.0).
Method: seven read-only role auditors worked in parallel on the checkout at `4bdfd42` with the previous
audits as context; the compiler re-checked the P0 and P1 claims against the sources and git history before
they entered this register (see §1). No file of the repository was changed during the audit.

What is new since round 4: the release 1.2.0 (tag `v1.2.0` = `main`), the docs index and the 12-README
documentation list, the CodeQL workflow, and the `net10.0-windows` target (`dc23e51`, `4bdfd42`) with the
template flags `--revit2027` / `--net10`, the SDK 10 pin and the visual goldens kept on net8.0-windows.


Update 2026-12-20: the open upstream PR #4 was withdrawn by the fork (closed with a comment); there are
no open upstream PRs at the moment. The slice branches `pr/1-foundations … pr/7-round4` and `upstream-pr`
stay in the fork for a later, much smaller proposal — the F5-UP findings remain valid for that moment.

## 0. Summary

**Verdict.** Round 4 is closed and 1.2.0 shipped properly: the release notes come from the CHANGELOG,
the tag is annotated and guarded, attestations exist, `main` = tag, both target frameworks are tested, and
the High Contrast theme, the motion tokens, the template-as-NuGet-package and the docs index are in. The
net10 addition is mechanically clean — three `lib/` folders, no per-TFM `#if` in the library, the API
snapshot untouched, 315 behaviour tests green on the new target.

The audit finds **one P0** (it is outside the library: the upstream PR that is actually open carries fork
identity and Russian text), and its P1s cluster in three places:

1. the High Contrast theme is never rendered by a test and has three defects — `Input` is mapped to the
   window colour (TextFields lose their border), `Hover`/`Selected` are painted `Highlight` while the text
   on them stays `WindowText`, the Underlined tab indicator references a palette brush that scheme does not
   define — plus the focus ring's composited contrast is 2.16:1 (Light) / 1.88:1 (Dark), under the 3:1 the
   audit itself enforces;
2. the 1.2.0 package on the feed and the tree disagree: `<Version>` is still the published 1.2.0 while
   `[Unreleased]` carries the net10 asset, so the template's new `--revit2027` / `--net10` variants (which
   pin 1.2.0) silently fall back to the net8 asset; and the package id is 404 on nuget.org while the
   README's first instruction is `dotnet add package BIMSoftwareDev.Crystal.UI`;
3. the docs left behind by the net10 commit: the build instructions still demand "SDK 9.0.200+" while
   `global.json` pins 10.0.100 (the first `dotnet build` fails on a machine set up as the README says),
   `docs/REVIT-PLUGIN.md` says `CopyLocalLockFileAssemblies` "stays false" while the template sets it
   `true`, and the generated `.addin` points at the Revit 2025 plugin folder for every variant.

| Axis (auditor) | Round 4 | Now | Why |
| --- | ---: | ---: | --- |
| Architecture / code quality (architect) | 8/10 | 8/10 | net10 plumbing clean (3 lib folders, no per-TFM `#if` in the library, snapshot untouched); but `global.json` contradicts the build docs, `<Version>` is the already-published 1.2.0, the golden guard is a duplicated switch |
| Design system + accessibility (designer) | 6/10 | 7/10 | round-4 designer items closed; High Contrast exists but is text-parsed only and has 3 defects; focus ring effective 2.16/1.88:1, excluded from the audit; Dark hover/pressed text under AA |
| QA / tests | 6/10 | 7/10 | trx gate + coverage floor, 43 goldens, perf doc, pin template test; but the gate is best-of-three (net10/net48 sit at 48 % under a 50 % floor), nothing asserts test counts, net10 has no page goldens, net10 perf budget 1.5× headroom with no baseline |
| CI / release / security (devops) | 6/10 | 7/10 | 1.2.0 released end to end (annotated tag, attestation ×3, notes from CHANGELOG, rulesets, guards); publish never ran + id 404, "tag on main" is prose only, max-of-three coverage gate |
| Docs / DX / OSS | 7/10 | 7/10 | index + 12-README parity + generators green; SDK pin and `CopyLocalLockFileAssemblies` statements contradict the code, two-TFM enumerations remain, `COMPONENTS.md` is generated yet hand-edited |
| Consumer — Revit plugin dev + performance | 5.5/10 | 7/10 | four template variants build 0/0, asset selection right, one shared theme; released 1.2.0 lacks the net10 asset, `.addin` names `Addins\2025` always, `--net10` is speculative, per-window budget 25× the baseline |
| Upstream PR readiness | 4/10 | 4/10 | 7-slice stack is real and `upstream-pr` tip is clean; the open PR #4 head is fork-branded (Russian, `BIMSoftwareDev.Crystal.UI`, 1.0.1) and was never built by CI (P0); `upstream-pr` is 103 files behind `develop` |

**Severity totals:** 68 findings — P0 1, P1 13, P2 28, P3 26.

The five that matter most:
1. **F5-UP-01 (P0)** — the branch of the open upstream PR #4 is fork-branded and Russian; the clean tree
   exists only on `upstream-pr`.
2. **F5-DS-01 / F5-DS-02 / F5-DS-04 (P1)** — the High Contrast field border and state fills, and the focus
   ring, fail the 3:1 the library audits everywhere else.
3. **F5-CON-01 / F5-ARCH-02 (P1/P2)** — the released 1.2.0 has no `net10.0-windows` asset while the tree
   says the package ships it and the new template flags pin 1.2.0.
4. **F5-DOC-01 / F5-DOC-02 / F5-CON-05 (P1/P1/P2)** — the build instructions and the plugin guide
   contradict `global.json` and the template.
5. **F5-OPS-01 (P1)** — the package id is 404 on nuget.org, the publish step has never executed, and its
   skip path is green.

## 1. Inventory (facts at `4bdfd42`)

- Commits: **115** on `develop`; annotated tag `v1.2.0` → `9a71c04` = `origin/main`; `v1.1.0` → `4e36489`.
  Branches: `develop`, `main`, `pr/1-foundations … pr/7-round4` (87 commits over upstream `main`),
  `upstream-pr` (= `pr/7-round4`, `5468daf`). Open PRs: none in the fork; upstream: `andreev777/Crystal.UI#4`
  (head `pr/1-foundations`, 20 commits, 218 files, +31 394 −21 360, `mergeable: clean`, no checks).
- `src/Crystal.UI`: **613 `.cs` / 79 `.xaml`**; public API snapshot 5 807 lines; 1540 icons (2.92 MB);
  21 resx (31 keys); three schemes (Light / Dark / HighContrast, 209 `Crystal.Brush.*` keys each).
- Target frameworks: `net48;net8.0-windows;net10.0-windows` (net10 added in `dc23e51`, two commits after
  the 1.2.0 tag); the test project the same three. `global.json` → SDK 10.0.100 (`rollForward: latestFeature`).
- Tests (CI run `50529322419`, green): net8.0-windows 358/358, net10.0-windows 315/315, net48 315/315;
  line coverage 54.7 % (net8, 10 785/19 728), 48.0 % (net10 and net48, 9 356/19 485); the gate holds the
  best of the three against a 50 % floor. 50 PNG baselines; the 43 net8-only cases are the page goldens
  (behind `#if NET8_0`), because WPF on .NET 10 rasterizes text differently (run `50528814194`).
- Template `crystal-revit-plugin`: default (net8, Nice3point 2025.4.60), `--revit2024` (net48, 2024.3.60),
  `--revit2027` (net10, 2027.4.0), `--net10` (net10, 2025.4.60). CI builds all four via ProjectReference
  and 25/24/27 via the package path.
- CI: `.github/workflows/ci.yml` (build-test + pack) and `codeql.yml`; SDK 8.0.x + 10.0.x; guard tools
  `contrast_audit.py`, `gen_tokens_doc.py --check`, `gen_nuget_readme.py --check`, `trim_icons.py --check`,
  `bump_version.py --check`; triggers `push main, develop, upstream-pr`, `tags v*`, `pull_request main, develop`.
- Release `v1.2.0`: GitHub Release with `BIMSoftwareDev.Crystal.UI.1.2.0.nupkg` (4.23 MB; `lib/net48` +
  `lib/net8.0-windows7.0`), `.snupkg`, `BIMSoftwareDev.Crystal.UI.Templates.1.2.0.nupkg`; **not on
  nuget.org** (flat-container 404).
- Spot checks the compiler ran on the P0/P1 claims (all confirmed): `HighContrast.xaml:12,61` Background =
  Input = WindowColor, `:125-126` Hover/Selected = Highlight; `Light.xaml:75` / `Dark.xaml:75` FocusRing
  `Opacity="0.5"`; `Tab.xaml:341` `Crystal.Brush.Palette.Coral.3`, no palette in HighContrast;
  README/CONTRIBUTING "9.0.200+" in 12 READMEs + CONTRIBUTING against `global.json` 10.0.100;
  `REVIT-PLUGIN.md:221` "stays `false`" vs template csproj `true`; `CrystalRevitPlugin.addin:7` and
  template README:55 hardcode `Addins\2025`; `git show v1.2.0:...csproj` → `net48;net8.0-windows`;
  `origin/pr/1-foundations` csproj → `PackageId BIMSoftwareDev.Crystal.UI`, `Version 1.0.1`,
  README Russian fork blockquote; CI triggers and the `refs/heads/upstream-pr`-only identity guard;
  `git diff --name-only origin/upstream-pr origin/develop` → 103 files.

## 2. Round 4 — closure status

Round 4 closed its P0/P1/P2 plan (released in 1.2.0); the auditors verified the closure item by item:

- architect: F4-AR-01 … F4-AR-05 **closed** (localized defaults, pin state, automation names, strong
  subscription, Window tokens).
- designer: F4-DS-01 … F4-DS-07 **closed**; the residue is the A11Y-FOCUS doc claim → F5-DS-09.
- qa: F4-QA-01, F4-QA-03 … F4-QA-07 **closed**; F4-QA-02 **partly** (behaviour tests now cover 5 controls).
- devops: F4-OP-01, F4-OP-04 … F4-OP-08 **closed**; F4-OP-02 / F4-OP-03 **partly** (main = tag by hand;
  the NuGet publish still never ran) → F5-OPS-01, F5-OPS-02.
- docs: F4-DX-01 … F4-DX-05, F4-DX-07 **closed**; F4-DX-06 (`[Russian]` label) and F4-DX-08 (PR checklist)
  **still open**; F4-CS-04 **partly** (the pins moved to 1.1.0 and are stale again).
- consumer: F4-CS-01, F4-CS-02, F4-CS-03, F4-PE-01, F4-PE-02, F4-PE-04 **closed**; F4-PE-03 **partly**
  (the per-window budget is 25× the baseline) → F5-CON-08.
- upstream: F4-UP-01, F4-UP-02, F4-UP-03, F4-UP-05 **closed on `upstream-pr`**, but the open PR #4 head
  carries them → F5-UP-01/F5-UP-02; F4-UP-04 and F4-UP-06 **partly**; F4-UP-07 **still open** on `upstream-pr`.

## 3. Findings register

### 3.1 Architecture / code quality (architect) — 8/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-ARCH-01 | P2 | `global.json` pins SDK 10.0.100 while the build docs promise SDK 8 / 9.0.200+ (also F5-DOC-01) | `global.json:3-4`; `README.md:267,275,278` + 11 translations + `CONTRIBUTING.md:15,24`; a 9-only root fails with "A compatible .NET SDK was not found". Fix: say .NET SDK 10.0.100+ (`global.json`), 3 targets, regenerate the NuGet readme |
| F5-ARCH-02 | P2 | `<Version>` is still the tagged 1.2.0 while `[Unreleased]` carries a MINOR; `bump_version.py --check` cannot tell | csproj:23 `<Version>1.2.0</Version>`, `git describe` → `v1.2.0-3-g4bdfd42`, `bump_version.py --check` exit 0 with a non-empty `[Unreleased]`; a new TFM asset is Added → 1.3.0 per `SEMVER.md`. Fix: `bump_version.py 1.3.0` before the next tag; extend `check()` to fail when `[Unreleased]` is non-empty and the version section is already dated |
| F5-ARCH-03 | P3 | The golden guard is the exact-TFM symbol `#if NET8_0` duplicated against a csproj string condition; the CI comment is stale | 4 `Visual/*.cs` files `#if NET8_0`; tests csproj:34-48 three `== 'net8.0-windows'` ItemGroups; `ci.yml:141` still says "net8 and net10 exercise the demo views too". Fix: one `<DefineConstants>` switch (`CRYSTAL_GOLDENS`), fix the comment |
| F5-ARCH-04 | P3 | Moving the threading analyzers into `Directory.Build.props` made the solution build warn (VSTHRD001 in `StaRunner.cs:17`) | `Directory.Build.props:16` + `dotnet build Crystal.UI.slnx` → 2 warnings (net48, net8; net10 in a single-TFM build). Fix: `NoWarn VSTHRD001` in the tests csproj or a justified pragma |
| F5-ARCH-05 | P3 | Template metadata still advertises two variants; the new flags are not mutually exclusive; `--net10` is never built from the package | `templates/Crystal.UI.Templates.csproj:14` Description; csproj `#if (revit2024)` first → `--revit2024 --net10` yields net48; `ci.yml:245` loop `@('25','24','27')` has no `'10'`. Fix: extend the Description, document exclusivity, add `'net10'` to the loop |
| F5-ARCH-06 | P3 | Dead code in the test helper | `Visual/DemoViewScene.cs:65-68` `BaselinesDir`/`BaselinePath` have no caller. Fix: delete or use |

### 3.2 Design system + accessibility (designer) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-DS-01 | P1 | High Contrast: the input boundary is drawn in the window colour, so text fields have no visible border | `HighContrast.xaml:12` Background = `:61` Input = `SystemColors.WindowColor`; `TextBox.xaml:14-15` BorderBrush = Input; `CheckBox.Switch.xaml:14`, `CheckBox.Primitives.xaml:20`. Fix: map `Input` (and `Border.Control`) to `WindowFrameColor`; add a symbolic HC check to `contrast_audit.py` |
| F5-DS-02 | P1 | High Contrast: hover/selected fills are `Highlight` while the text on them stays `WindowText` | `HighContrast.xaml:125-126` Hover/Selected = HighlightColor; `:33` Secondary.Foreground = WindowText; `ListView.Item.xaml:166-179`, `TreeView.Item.xaml:274-276`, `Button.xaml:284,296`. Fix: state foreground tokens (`HighlightText`) or outline-only states in HC; add the pairs to the audit |
| F5-DS-03 | P2 | High Contrast: the Underlined tab indicator uses `Crystal.Brush.Palette.Coral.3`, which that scheme does not generate | `Tab.xaml:341`; `HighContrast.xaml` has no `MergedDictionaries` and no `Crystal.Palette.*` → brush null. Fix: add the palette key in HC or a semantic `Crystal.Brush.Tab.Indicator`; parity test for palette references |
| F5-DS-04 | P1 | The focus ring's effective contrast is 2.16:1 (Light) / 1.88:1 (Dark) — below the 3:1 the audit enforces — and is excluded from the audit | `Light.xaml:75` / `Dark.xaml:75` `Opacity="0.5"`; composited over Background `#84B4EC`/`#FFFFFF` = 2.16:1 and `#164081`/`#0D1117` = 1.88:1; `contrast_audit.py:72-74`. Fix: opaque ring, composited pair in the audit, fail under 3:1 |
| F5-DS-05 | P2 | Dark: text on a Primary/Destructive button drops below AA in hover/pressed, which the audit never checks | `Dark.xaml:22-24` Primary.Hover → #307FF1, text #FFFFFF = 3.87:1; Pressed → #4C98F5 = 2.95:1; Destructive 3.87 / 3.04:1; `TEXT_PAIRS` only resting pairs. Fix: flip the overlay direction in Dark or raise the base; add composited state pairs |
| F5-DS-06 | P2 | net10 has no page-level visual coverage: 43 of the 51 visual assertions are compiled out with `#if NET8_0` | net8 358 tests vs net10 315; the only net10 visual check is the 8 scene cases. Fix: per-TFM baselines or a TFM tolerance for the 30 light views; at least log how many golden assertions ran per TFM |
| F5-DS-07 | P2 | The High Contrast scheme is never instantiated or rendered by any test; three HC defects are invisible to CI | `grep HighContrast tests/` → only text-parity assertions; no `CrystalTheme(HighContrast)` render. Fix: a structural HC test (every referenced `Crystal.Brush.*` exists; Input != Background; Selected/foreground pairing) |
| F5-DS-08 | P3 | Samples screenshots, docs composites and the preview CSS still show the pre-1.2.0 border colour | `samples/.../screenshots/01-search.png` 44 784 px of `#D1D9E0`, 0 px `#818B98`; composites likewise; `samples/.../preview/style.css:11,24`. Fix: re-capture from HEAD; update `--border` |
| F5-DS-09 | P2 | `docs/A11Y-FOCUS.md` credits automated tests with coverage that does not exist | `A11Y-FOCUS.md:119-121` claims tab order and focus rings are machine-checked; `AccessibilityFocusTests` has only a static XAML rule and the name tests. Fix: reword, move both to the manual checklist |
| F5-DS-10 | P3 | 9 of the 209 keys are dead tokens defined in all three schemes and referenced nowhere | `Banner.Done.Inverted.Icon`, eight `Tag.*.Filled.Border`. Fix: use them or delete them from the schemes and the docs |
| F5-DS-11 | P3 | `tools/gen_components_doc.py` rewrites `docs/COMPONENTS.md` on any run (no `--check`) and is not in CI | running it "in check mode" rewrote the file and deleted the hand-written pin bullet. Fix: add `--check`, add a CI step, move the pin text into a `DemoSection` |

Note (not a finding): `ThemeManager.GetSystemTheme()` returns HighContrast or Light, never Dark; and a
running High Contrast scheme switch needs `SystemParameters.StaticPropertyChanged` to rebuild the HC
dictionary (`ThemeManager.SetTheme` is a no-op when the theme is already High Contrast).

### 3.3 QA / tests (qa) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-QA-01 | P2 | Nothing asserts the 43 net8-only golden cases still exist; the gate is count-blind | `ci.yml:132-139` checks failed/notExecuted/timeout/aborted only; the `#if NET8_0` guard around whole files; trx totals 358 vs 315. Fix: assert expected totals per trx (or a net8-only test that reflects over the compiled golden cases) |
| F5-QA-02 | P2 | The coverage gate is "best of three": net10 and net48 sit at 48.0 % under a 50 % floor and are never gated | `ci.yml:143-155` `$best` max; net10/net48 48.0 % (9 356/19 485) pass. Fix: per-TFM floors, fail when a TFM has no cobertura file |
| F5-QA-03 | P2 | net10 had 11 golden failures and the resolution removed all page-level visual coverage from that TFM | run `50528814194` 11 failed on net10 (0.2–0.5 % pixels, max channel deviation 243); `4bdfd42` `#if NET8_0` → net10 = 315 tests, 0 page goldens. Fix: net10 baselines/tolerance or at least a dimension check |
| F5-QA-04 | P2 | net10 startup budgets have no recorded baseline, only 1.5× headroom, and the measurement swings 6–13× between runs | run `50529322419` net10: theme 526 ms (budget 1000), window ~261 ms (budget 400); net8 41 ms / ~10 ms; earlier run net10 89 ms / ~19 ms. Fix: net10 column in `docs/PERF.md`; warm-up or min-of-3; budgets from the measured cold value |
| F5-QA-05 | P3 | The public API snapshot misses DP defaults, `sealed`/`abstract`, property/field attributes, base type/interfaces, default parameter values | `PublicApiSnapshotTests.cs:77-83,105-122,143-158`; `Arc` is `sealed` in source, "class" in the snapshot; `ShowPinButtonProperty` default `true` not recorded; `[Obsolete]` on properties would be lost. Fix: extend the snapshot format |
| F5-QA-06 | P3 | `tools/gen_components_doc.py` has no `--check`, is not in CI, and running it deletes the hand-written pin entry | same as F5-DS-11/F5-DOC-05 |
| F5-QA-07 | P3 | `contrast_audit.py` audits 69 of 207 keys from a hand-maintained pair list and ends with a blanket "every text pair passes" | load the script: 69 audited, 138 unaudited (Border, Banner.*, all Hover/Pressed, FocusRing*). Fix: derive pairs from the theme or fail on an unaudited foreground/background key; reword the closing line |
| F5-QA-08 | P3 | No guard for orphan baselines | no test enumerates the 50 PNGs; stale PNGs stay in the repo. Fix: a test that compares the files on disk with the expected names |

### 3.4 CI / release / security (devops) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-OPS-01 | P1 | The package id does not exist on nuget.org, the publish path has never run, and the README's first instruction cannot work | flat-container and search → 404 / 0 hits; `README.md:72` `dotnet add package BIMSoftwareDev.Crystal.UI`; run `50524784112` pack log: `NUGET_API_KEY is not set` → step success; the push lines never executed. Fix: key + id reservation, make the missing-key path non-green for a `v*` tag (opt-out variable), a `workflow_dispatch` publish-only job, honest README while the id is dark |
| F5-OPS-02 | P2 | "The tag must be on main" is prose only, and the release object is created after the push, so a push failure suppresses the release | no `merge-base --is-ancestor` in the guard (`ci.yml:299-324`); `NuGet publish` (356-368) precedes `GitHub Release` (370-375) in the same job. Fix: add the guard; release before publish, publish `continue-on-error`, final fail step |
| F5-OPS-03 | P2 | The coverage gate is the maximum over three TFMs, two of which are below its floor; the comment is stale | same as F5-QA-02; `ci.yml:141-142` |
| F5-OPS-04 | P2 | Release and security docs were not updated for the net10 target; the template package Description is wrong | `docs/RELEASE.md:14-15` "both target frameworks"; `SECURITY.md:22` "net48 / net8.0-windows"; `templates/Crystal.UI.Templates.csproj:14` Description; bug form placeholder |
| F5-OPS-05 | P3 | Neither CI job has `timeout-minutes` | `ci.yml:24-28, 267-272`; the runner default is 6 h; `codeql.yml:20` has 60. Fix: 45 / 30 |
| F5-OPS-06 | P3 | `github.ref_name` is interpolated into PowerShell; the peeled-tag check accepts any tag sharing the prefix | `ci.yml:296,302,318,322-323,339-340`; `git ls-remote --tags origin "refs/tags/$name*"` matches `v1.2.0-rc1` etc. Fix: pass through `env:`, exact-match the peeled ref |
| F5-OPS-07 | P3 | Repo hygiene: eight leftover branches, a dead issue-template folder (issues disabled), local `main` lags | branches `pr/1..pr/7`, `upstream-pr`; `has_issues=false` with `.github/ISSUE_TEMPLATE/*` shipped; local `main` = `db199fa`. Fix: delete merged/closed branches, enable issues or drop the templates, `git branch -f main origin/main` |
| F5-OPS-08 | P3 | The threading analyzer moved to `Directory.Build.props` and fell out of Dependabot's view; checkouts keep the token | `Directory.Build.props:16`; dependabot.yml has no `/`; three `actions/checkout` without `persist-credentials: false`. Fix: dependabot entry or central package management; `persist-credentials: false` |

### 3.5 Docs / DX / OSS (docs) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-DOC-01 | P1 | "Build the repository from source" names the wrong SDK after the 10.0.100 pin | README:267,275,278 (12 READMEs + NuGet readme), CONTRIBUTING:15; `global.json` 10.0.100. Fix: ".NET SDK 10.0.100+ (`global.json`); .NET 8 SDK only for the net8 target", keep code blocks identical, regenerate |
| F5-DOC-02 | P1 | `docs/REVIT-PLUGIN.md` says `CopyLocalLockFileAssemblies` stays `false`; the template sets `true` | `REVIT-PLUGIN.md:221` vs `CrystalRevitPlugin.csproj:35`; following §7 recreates round-4's F4-CS-01. Fix: rewrite the bullet |
| F5-DOC-03 | P2 | Two-TFM enumerations remain in five other places | `CONTRIBUTING.md:24`, `RELEASE.md:15`, `SECURITY.md:21-23`, `.github/ISSUE_TEMPLATE/bug_report.yml:13,20`, `README.md:44` + badges. Fix: one pass to three TFMs |
| F5-DOC-04 | P2 | `README.md` says "two projects" and lists three; every translation says three | `README.md:46-49` vs `README.ru.md:46` etc.; `README-nuget-eng.md:44` carries "two". Fix: "three projects" + regenerate |
| F5-DOC-05 | P2 | `docs/COMPONENTS.md` is generated, was hand-edited, and its generator has no guard, is not in CI or the index | header lines 3-4; `gen_components_doc.py` has no `--check`; running it removes the pin bullet. Fix: `DemoSection` in `WindowView.xaml`, `--check`, CI step, index row |
| F5-DOC-06 | P2 | Install instructions present two unpublished packages as ordinary NuGet installs | README:69-72 (`dotnet add package BIMSoftwareDev.Crystal.UI`) and `REVIT-PLUGIN.md:11` (`dotnet new install BIMSoftwareDev.Crystal.UI.Templates`); both 404; the feed is named only in `REVIT-PLUGIN.md:46`. Fix: a "Getting the package" sentence in the 12 READMEs + the template block |
| F5-DOC-07 | P2 | `docs/PERF.md` budget ratios and "runs the same tests" are wrong for net10 / the per-window budget | PERF.md:21-23 "about 3×" vs 400/16 = 25× (net8), theme 3.4×, icons 4.1×; line 4-5 "same tests". Fix: restate the ratios and "same behaviour tests" |
| F5-DOC-08 | P3 | Plugin folder size estimate contradicts the measured assembly | `REVIT-PLUGIN.md:223-225` "~4 MB" vs `Crystal.UI.dll` 5 568 000 B, built folder 5.6 / 6.6 MB. Fix: ~6 MB |
| F5-DOC-09 | P3 | Released CHANGELOG sections break the Keep a Changelog shape (duplicate subsections) | CHANGELOG 1.2.0 has two `### Changed`, 1.1.0 two `### Fixed`. Fix: merge by type in the next release |
| F5-DOC-10 | P3 | Escaped backticks in the published 1.2.0 notes | CHANGELOG 1.2.0 ~14 `\`X\`` names; the GitHub release body is that section verbatim. Fix: replace with plain backticks; add a checklist line |
| F5-DOC-11 | P3 | `README-nuget-eng.md` links point at `develop`, not the release | `tools/gen_nuget_readme.py:21-22`; the badge in the same file is `?branch=main`. Fix: generate against `main` (or the tag) |
| F5-DOC-12 | P3 | The docs index and the README Documentation list disagree on membership and wording; the tooling list is incomplete | `docs/README.md` 13 rows vs `README.md` 12 bullets; one-liners differ; `bump_version.py` not named in `RELEASE.md`; `gen_components_doc.py` missing. Fix: align both lists |

### 3.6 Consumer — Revit plugin developer + performance (consumer) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-CON-01 | P1 | The released 1.2.0 package has no `net10.0-windows` asset, yet `--revit2027` / `--net10` pin 1.2.0 and silently fall back to the net8 asset | `git show v1.2.0:...csproj` → `net48;net8.0-windows`; the develop pack carries the same 1.2.0 with three lib folders; building `--revit2027` against the released 1.2.0 → `lib/net8.0-windows7.0/Crystal.UI.dll`. Fix: bump to 1.3.0, never re-pack a published version with different `lib/`; CI: nupkg `lib/` set == TFMs the template can emit |
| F5-CON-02 | P2 | `--net10` ("Revit 2025.5 / 2026.5 host on .NET 10") is speculative, and the doc sentence explaining it is factually wrong | NuGet: 2025 latest 2025.4.60 (net8), 2026 latest 2026.4.10 (net8), 2027.4.0 (net10) — no 2025.5/2026.5 package; `REVIT-PLUGIN.md:38-40` says a net10 plugin cannot use net8 reference assemblies, yet it builds. Fix: mark `--net10` experimental or drop it; correct the sentence |
| F5-CON-03 | P1 | The generated `.addin` manifest and README hardcode `%APPDATA%\Autodesk\Revit\Addins\2025\` for every variant | `CrystalRevitPlugin.addin:7`, template README:55; no revit-year symbol in `template.json`. Fix: a computed `revitYear` symbol (2024/2027/2025, `--revitYear` for `--net10`) |
| F5-CON-04 | P2 | How a consumer obtains the packages is not stated; both documented install commands 404 | same as F5-DOC-06 (404 both ids). Fix: a "Getting the package" note with the feed / local install path |
| F5-CON-05 | P2 | `docs/REVIT-PLUGIN.md` §7 tells the developer to keep `CopyLocalLockFileAssemblies` false — the opposite of the template | same as F5-DOC-02 |
| F5-CON-06 | P2 | No High Contrast recipe for Revit: `RevitThemeSync` maps Light/Dark only, `REVIT-PLUGIN.md` never mentions HighContrast | `RevitThemeSync.cs` (`Dark`/`Light`), `ThemeManager.GetSystemTheme` unused there. Fix: check `SystemParameters.HighContrast` first; document in §3 |
| F5-CON-07 | P2 | The template's own 960×640 results window stays layered on net48, the case the docs call out for `Crystal.Window.Square` | `ClashResultsWindow.xaml:7` `Crystal.Window` 960×640; no `Square` under `templates/`; `REVIT-PLUGIN.md` §2. Fix: use `Crystal.Window.Square` in the net48 variant (or with a comment) |
| F5-CON-08 | P2 | Per-window budget is 25× the recorded net8 cost, so a per-window theme rebuild would pass | `StartupPerformanceTests.cs:31` `WindowBudgetMs = 400` vs ~16 ms net8; a 290 ms theme per window would measure ~306 ms < 400. Fix: per-framework budget or `perWindow < themeElapsed / 3` |
| F5-CON-09 | P3 | net10 has no recorded performance number; `docs/PERF.md` says it "uses the same net8 budgets" with no measurement | PERF.md table has two columns; `StartupPerformanceTests` runs on net10 in CI. Fix: add the net10 column from the job summary |
| F5-CON-10 | P3 | Stale pins: `docs/MIGRATION.md:19` and `samples/CrystalClashRevitDemo/README.md:49` still pin 1.1.0 | grep `Version="1.1.0"`. Fix: 1.2.0 / the next version in the same pass |
| F5-CON-11 | P3 | The CI package-path smoke does not exercise `--net10` and packs the checkout under the last released version | `ci.yml:245` `@('25','24','27')`; `dotnet pack` at HEAD as 1.2.0. Fix: add `'10'`; a release-time check of the tag's nupkg `lib/` folders |
| F5-CON-12 | P3 | `docs/REVIT-PLUGIN.md:225` "plan for ~4 MB per plugin folder" understates the built output | built folder 5.6 MB (net8) / 6.6 MB (net48). Fix: ~6 MB net8 / ~7 MB net48 |

### 3.7 Upstream PR readiness (upstream) — 4/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F5-UP-01 | P0 | The open upstream PR #4 head branch (`pr/1-foundations`) is fork-branded and Russian | `origin/pr/1-foundations`: PackageId `BIMSoftwareDev.Crystal.UI`, `Version 1.0.1`, README Russian fork blockquote, `docs/AUDIT-2026-12.md`, `NOTICE.md`; `gh pr checks 4` → no checks. Fix: rebuild the stack with the upstream-identity, English baseline as the base of slice 1; preflight grep == 0 hits |
| F5-UP-02 | P1 | Intermediate slices keep fork identity and fork version numbers; the fix exists only in slice 7 | `pr/1..3` PackageId/1.0.1; `pr/4..6` Version 1.1.0 + fork SECURITY URL; `pr/7` 1.0.0. Fix: squash the normalisation into the root slice, re-cut all slices |
| F5-UP-03 | P1 | No slice branch has ever been built by CI; PR #4 has zero checks | CI triggers `main, develop, upstream-pr` only (`ci.yml:3-9`); no run for any `pr/*`. Fix: add `pr/**` to the push triggers; require green per slice SHA |
| F5-UP-04 | P1 | The fork-identity guard is keyed to `refs/heads/upstream-pr`, so it never guards the PR branches | `ci.yml:35` `if: github.ref == 'refs/heads/upstream-pr'`. Fix: run the grep on every push/pull_request; exclude only the guard's own lines |
| F5-UP-05 | P1 | Upstream-facing CHANGELOG/SEMVER assert fork release numbers and link a nonexistent doc | `origin/upstream-pr:CHANGELOG.md:7-13`, `docs/SEMVER.md:27-33` ("1.2.0", `docs/MIGRATION.md` not in that tree). Fix: non-versioned wording; let the maintainer pick the version |
| F5-UP-06 | P1 | `upstream-pr` is 103 files behind `develop`: round-4 closure and net10 have no upstream slice and no plan | `git diff --name-only origin/upstream-pr origin/develop` → 103; `upstream-pr` csproj is two-TFM. Fix: slices 8 (round-4 closure) and 9 (net10) on top of a clean slice 7 |
| F5-UP-07 | P2 | net10 as-is is an opinionated dependency bump for an upstream without `global.json` or CI | upstream `main` has no global.json; `upstream-pr` has 9.0.200; develop 10.0.100; fork release infra (nuget push, codeql, bump_version) does not belong upstream. Fix: net10 as its own small PR; no hard SDK floor; keep release automation out of upstream slices |
| F5-UP-08 | P2 | `upstream-pr` still documents a `develop` branch upstream does not have | `origin/upstream-pr:docs/RELEASE.md:14,36,42`; `ci.yml:4-7` triggers. Fix: `main`-only wording; drop `develop` from upstream triggers |
| F5-UP-09 | P2 | Slice 1 is still a 53k-line review unit and mixes the partial-class refactor with docs/infra | PR #4: 20 commits, 218 files, +31 394 −21 360. Fix: a small first slice (CI + tests + snapshot); the refactor as its own mechanical PR; docs/governance out of upstream slices |
| F5-UP-10 | P3 | The stack strategy lives only in the PR body and assumes sequential merges; no in-repo doc, no per-slice preflight | PR #4 body; `docs/RELEASE.md:55-57` still says `upstream-pr`; stale audit text. Fix: `docs/UPSTREAM-PR.md` on develop; update RELEASE.md; reword two commit subjects |
| F5-UP-11 | P3 | Minor upstream-pr hygiene remnants (LICENSE BOM, nullable note, commit-subject identity) | `origin/upstream-pr:LICENSE.txt` has a BOM; no CHANGELOG line for the nullable cleanup. Fix: byte-identical LICENSE apart from the copyright line; one `### Fixed` line |

## 4. Follow-up plan (slices)

**Slice 5-A — accessibility truth (the P1s of the designer).** F5-DS-01 (HC `Input` boundary), F5-DS-02
(HC state foregrounds), F5-DS-04 (opaque focus ring) + F5-DS-03 (HC tab indicator), F5-DS-07 (a structural
High Contrast test), F5-DS-05 (Dark hover/pressed), F5-DS-09 (A11Y-FOCUS wording), F5-DS-10 (dead tokens),
F5-DS-11 / F5-DOC-05 / F5-QA-06 (`gen_components_doc.py --check`, pin text → `DemoSection`), F5-QA-07
(contrast audit coverage), F5-DS-08 (re-capture screenshots).

**Slice 5-B — docs that tell the truth after the net10 move.** F5-DOC-01 (= F5-ARCH-01), F5-DOC-02
(= F5-CON-05), F5-DOC-03, F5-DOC-04, F5-DOC-06 (= F5-CON-04), F5-DOC-07, F5-DOC-08, F5-DOC-12, F5-CON-02
(`--net10` claim), F5-CON-03 (`.addin` year), F5-CON-06 (HC recipe for Revit), F5-CON-07 (the template's
net48 window), F5-CON-09, F5-CON-10, F5-CON-12, F5-OPS-04, F5-ARCH-05, F5-ARCH-06.

**Slice 5-C — release integrity and the gates.** F5-ARCH-02 / F5-CON-01 (bump to 1.3.0; the net10 asset
ships only in the next version — 1.2.0 is not re-cut), F5-OPS-01 (nuget.org id, non-green skip path, a
publish-only dispatch), F5-OPS-02 (tag-on-main guard; release before publish), F5-OPS-03 (= F5-QA-02,
per-TFM coverage floors), F5-QA-01 (test totals), F5-QA-04 / F5-CON-08 (per-TFM budgets, net10 baseline,
warm-up), F5-CON-11 (package-path smoke for `--net10`), F5-ARCH-03 (`CRYSTAL_GOLDENS`), F5-ARCH-04
(VSTHRD001), F5-OPS-05 … F5-OPS-08, F5-QA-03 (net10 visual coverage), F5-QA-05, F5-QA-08, F5-DOC-09 …
F5-DOC-11.

**Slice 5-D — upstream.** F5-UP-01 (P0) first: rebuild the slice stack on the identity-clean base, add
`pr/**` to CI and widen the identity guard (F5-UP-03, F5-UP-04), re-cut slices (F5-UP-02), then the
content fixes (F5-UP-05 … F5-UP-11).

## 5. Progress

- Slice 5-A, 2026-12-22. Closed: F5-DS-01, F5-DS-02 (the High Contrast state text on the rows, the buttons,
  the menus, the combo box, the tab item, the tab strip buttons and the expander headers),
  F5-DS-03, F5-DS-04, F5-DS-05, F5-DS-07 (three structural High Contrast tests), F5-DS-09 —
  commits `4148121`, `8d5bb66`, `7d7c6b0` and the one that adds this note.
- **Correction to F5-DS-10**: eight of the nine "dead" tokens are built dynamically by
  `PackIconContainerSurface.cs:321` (`Crystal.Brush.Tag.{token}.Filled.Border`), so only
  `Banner.Done.Inverted.Icon` is unused today; it stays for the `Banner.*.Inverted.Icon` symmetry (the
  Snackbar has no Done kind).
- Closed since: F5-DS-11 / F5-QA-06 / F5-DOC-05 — `gen_components_doc.py --check` with a CI step, the pin
  toggle entry back as a `DemoSection` of `WindowView.xaml`, the tool named in `docs/README.md`.
- Still open in 5-A: F5-DS-08 (re-capture the sample screenshots and the composites), the Snackbar close
  button state colours (the Inverted/Filled triggers set their own foreground).
- 5-B: F5-DOC-01 … F5-DOC-08, F5-CON-05, F5-ARCH-06 closed (`fd82ee5`); F5-CON-03, F5-CON-06, F5-CON-07,
  F5-ARCH-05 and the `--net10` package-path smoke closed (`F5-CON-11` partly). Still open: F5-DOC-06 /
  F5-CON-04 (the "getting the package" note), F5-CON-09 (net10 perf numbers), F5-DOC-12 (index wording),
  F5-DS-08 (screenshots).
- 5-C: F5-QA-01, F5-QA-02, F5-OPS-02, F5-OPS-03, F5-OPS-05, F5-OPS-06, F5-OPS-08, F5-ARCH-03, F5-ARCH-04 and
  the `Publish (manual)` workflow, F5-CON-08 / F5-QA-04 (per-run relative window budget, warm-up) and
  F5-CON-09 (net10 numbers in `docs/PERF.md`), F5-QA-03 (the 8 scene goldens run on all three targets —
  checked in the net10 / net48 trx — and `docs/PERF.md` says so), F5-QA-08 (`BaselineInventoryTests`),
  F5-DOC-09 / F5-DOC-10 (CHANGELOG subsections merged, escaped backticks removed, checklist line) and
  F5-DOC-11 (NuGet readme links at `main`), F5-DOC-06 / F5-CON-04 (the getting-the-package note in the 12
  READMEs and `docs/REVIT-PLUGIN.md`) and F5-DOC-12 (one wording for the documentation lists, audit rounds 1
  and 2 in the README list, `bump_version.py` in `docs/RELEASE.md`) and F5-OPS-07 (the `pr/*` branches deleted
  — every one was an ancestor of `upstream-pr`, which stays as the archive; GitHub issues enabled so the
  issue templates and the bug-report form are reachable; local `main` fast-forwarded to `origin/main`) closed;
  F5-ARCH-02 / F5-CON-01 (the 1.3.0 bump, the pack-job check that `lib/` carries the three TFMs the template
  can emit, and the release) and F5-CON-10 (stale version pins) closed; F5-QA-05 (the wider public API
  snapshot) closed in 1.3.1 and F5-DS-08 (the preview CSS, the four sample screenshots and the three
  composites re-rendered) closed in 1.3.2; still open: F5-OPS-01 (needs the `NUGET_API_KEY` secret).
- 5-B, 5-C and 5-D: not started.

