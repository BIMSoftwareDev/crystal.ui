# Audit round 21 — 2026-12-28 (base `e1dc941`, post-1.41.7)

Thirteen-role read-only audit at `develop` HEAD `e1dc941` (the 20-H ship-log
commit), after the 1.41.7 release. All thirteen role papers were delegated
(ARCH, DSGN, CMP, A11Y, QA, PERF, I18N, UXW, DOCS, CON, PM, OPS, UP) and are
kept at `/tmp/audit21/F21-<ROLE>.md`. All round-20 slices (20-A to 20-H) are
shipped (1.41.0 MINOR with stamp #23, then 1.41.1 to 1.41.7 PATCHes), and the
round-20 closures were re-verified by every role: no closure regressed in
substance (the two partial residuals are F21-PERF-02, where the 20-G retained
probes still degenerate for Icons/theme-switch on net48, and the xor half of
F20-CON-01 left silent by design, re-filed as F21-CON-02). Fork divergence is
615 commits ahead of `db199fa`, 0 behind (author census: 615/615
BIMSoftwareDev unsigned on `db199fa..HEAD`). Carried tails re-verified
still-open: F21-OPS-07 (the OPS-03 first real publish; `NUGET_API_KEY` still
absent, fork ids still unpublished) and F21-A11Y-02 (the manual Windows
accessibility pass, human-owned). No P0 findings; two P1s, both in the
measurement/process layer rather than consumer behaviour: F21-PERF-01 (the
PERF recorder never consumes the existing report-only segment, so PERF.md
now carries two contradictory value triples and every re-record compounds
the stale one) and F21-PM-01 (the PATCH-only train shipped two
consumer-observable changes, 1.41.1's SetTheme throw and 1.41.4's template
precedence, without the documented-behavior justification SEMVER.md
requires).

## 1. Scores (round 20 → round 21)

| Role | Round 20 | Round 21 | Delta |
| --- | ---: | ---: | ---: |
| ARCH | 7 | 7 | 0 |
| DSGN | 8 | 7 | -1 |
| CMP | 7 | 7 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 6 | 7 | +1 |
| PERF | 7 | 6 | -1 |
| I18N | 8 | 8 | 0 |
| UXW | 7 | 8 | +1 |
| DOCS | 8 | 7 | -1 |
| CON | 7 | 6 | -1 |
| PM | 7 | 6 | -1 |
| OPS | 7 | 8 | +1 |
| UP | 7 | 7 | 0 |
| Sum / average | 93 / 7.15 | 91 / 7.00 | -2 |

## 2. Totals

91 findings: P0 0 · P1 2 · P2 31 · P3 58. Per-role counts below are the new
F21 findings; cross-role duplicates are counted once per paper (F21-QA-04
and F21-OPS-01 are the two faces of `_gate_totals_problems` passing
vacuously when its regexes stop matching; F21-QA-10 and F21-OPS-05 are the
same unreachable snapshot leg cross-check; F21-PERF-01 and F21-DOCS-02 are
the recorder regex and its PERF.md symptom; F21-CMP-06 and F21-DSGN-02 are
the validator and literal-pin faces of the same four `UniformCornerRadius`
DPs; F21-OPS-06 and F21-UP-03 are the SBOM first-party licence residuals;
F21-QA-11 and F21-DSGN-04 are the same resolved-parity boundary;
F21-ARCH-05 and F21-A11Y-03 both sit on the Banner announcement path).
Committed gates at base: totals 797/797/689, LogicTests 76 (derived in both
gates), classifier suite 69 tests, snapshot-only inventory 188, 2.0 removals
83, coverage floors 60.0/60.5/57.0, PERF recording run 52350771236 @
`67a3670` (coverage 63.2/65.0/61.7). Resx parity re-counted exact: 21 files
× 38 keys, zero missing/extra/placeholder drift.

## 3. Findings by role

### ARCH (7/10) — 0 P1 · 3 P2 · 4 P3

Closures: the 20-A/20-B lifecycle mechanisms (generation-guarded retries,
transactional theme init, palette refresh, FocusRestoreHelper) are present
and pinned; the findings below are the residual windows those fixes did not
cover.

- F21-ARCH-01 (P2) DialogHost close-restore can steal focus from a dialog reopened by a DialogClosed handler: handlers dispatch first, restore queues afterwards (`DialogHost.Lifecycle.cs:218-228`).
- F21-ARCH-02 (P2) TreeView pending-selection synchronous entries re-hook external sources while unloaded; the round-20 guard covers only the two queued Background retries (`TreeViewAssist.cs:908-922, 964-978`).
- F21-ARCH-03 (P2) SideNavigation selection pump applies the selection after the awaited WillSelect without unload revalidation (`SideNavigation.cs:900`).
- F21-ARCH-04 (P3) DrawerHost animation tokens are not advanced on unload, so completion can raise Opened/Closed on a detached host (`DrawerHost.Animation.cs:77, 171`).
- F21-ARCH-05 (P3) Banner/Snackbar announcement restore writes the captured (possibly stale) text back (`Banner.cs:626-661`, restore at `:647`).
- F21-ARCH-06 (P3) `DialogHost.ShowInternalAsync` has no terminal path when an open host is permanently unloaded; window-close is covered, tree-removal is not (`DialogHost.StaticApi.cs:415, 444`).
- F21-ARCH-07 (P3) Actionbar DataBind-deferred status update has no generation, and `OnUnloaded` does not reset its pending flag (`Actionbar.cs:210-219`, flag at `:49`).

### DSGN (7/10) — 0 P1 · 3 P2 · 3 P3

Closures: all four round-20 items re-verified (the keyframe exemption, the
18-key resolved set replicated exactly, the HC table corrections, the C#
inventories within their regex scope); the findings are the populations
outside those scopes.

- F21-DSGN-01 (P2) C# motion literals outside the pinned inventories: static fields, fallbacks, and a field-indirected DP default escape `CSharpLiteralDefaultsTests` (`tests/Crystal.UI.LogicTests/CSharpLiteralDefaultsTests.cs:28, 36`).
- F21-DSGN-02 (P2) `UniformCornerRadius` (double) DP defaults sit outside the radius pin, and one is off-scale: the pin sees only `new CornerRadius(<numeric>)` (`CSharpLiteralDefaultsTests.cs:28`) — the same four DPs as F21-CMP-06.
- F21-DSGN-03 (P2) CornerRadius literals in demo/sample/template are outside every inventory (78 literal attributes censused); the shipped template teaches literal 8 (`CornerRadiusLiteralTests.cs:21` scans `src/Crystal.UI/Themes` only).
- F21-DSGN-04 (P3) Resolved-value parity stops at `SolidColorBrush`; the scheme shadow entries are never resolved-compared (`ThemeTokenParityTests.cs:257` iterates solid brushes only; shadows at `Schemes/Light.xaml:283-314`).
- F21-DSGN-05 (P3) The HighContrast mapping table in `docs/A11Y-FOCUS.md:115-124` is pinned only for its Highlight/HighlightText rows; the other six rows are unguarded prose.
- F21-DSGN-06 (P3) Themes Margin/Padding literals: only literals equal to a token value are forbidden; novel values are unpinned (`DirectionalMarginTokenCompletenessTests.cs:228-315`).

### CMP (7/10) — 0 P1 · 4 P2 · 5 P3

Closures: the 20-A behaviours (cascade collapsing, PopupBox disable-close,
Tag key-repeat on Space/Enter, finite validators on the audited assists)
verified in code; the findings are the same defect classes on the paths the
fixes did not reach.

- F21-CMP-01 (P2) PopupBox F4 / Alt+Arrow toggles on every key repeat: no repeat check anywhere in the file (`PopupBox.Input.cs:28-47`), unlike the round-20 Tag fix.
- F21-CMP-02 (P2) Escape/Delete held-key repeats are unguarded in the modal hosts and Tag close keys (`DrawerHost.Lifecycle.cs:81-96`, `DialogHost.Input.cs:27-36`, `CrystalDialogBase.cs:152-164`, `Tag.Input.cs:240-247`).
- F21-CMP-03 (P2) `TagAutomationPeer` advertises Button but exposes no Invoke pattern: it overrides only class name, control type and name (`Tag.cs:199-232`); AT users cannot activate an interactive Tag.
- F21-CMP-04 (P2) `ShadowAssist.ShadowAnimationDuration` accepts negative values and feeds them unguarded into `new Duration(...)` (`ShadowAssist.cs:132-134`, consumer `:73-82`).
- F21-CMP-05 (P3) DrawerHost/ProgressBar durations silently convert negative/Automatic to instant/disabled (`DrawerHost.Properties.cs:40-54`, `DrawerHost.Animation.Helpers.cs:93-94`).
- F21-CMP-06 (P3) Four `UniformCornerRadius` DPs still lack the finite/non-negative validator (`CrystalWindow.Properties.cs:19-25`, `CrystalDialogBase.Properties.cs:20-26`, `DialogHost.Properties.cs:97-103`, `DialogHostControlBase.Properties.cs:17-23`).
- F21-CMP-07 (P3) Icon-size DPs bind straight to Width/Height without validators (`ButtonAssist.cs:127, 195` consumed at `Themes/Button.xaml:124-125`, plus ComboBoxAssist/TextBoxAssist/Banner/TabItemAssist sites).
- F21-CMP-08 (P3) Remaining layout-bound numeric DPs accept values consumers reject or misinterpret, e.g. Snackbar `MinToastWidth`/`MaxToastWidth` never reconciled (`Snackbar.Appearance.cs:139, 158`).
- F21-CMP-09 (P3) DrawerHost focus-in still uses bare `Focus()`/`MoveFocus()` without the helper's revalidation (`DrawerHost.State.cs:195-220`), the unfixed entry half of the 20-B restore fix.

### A11Y (7/10) — 0 P1 · 1 P2 · 4 P3

Closures: F20-A11Y-01/02/04/05 and the DrawerHost half of F20-A11Y-03
re-verified in code; F20-A11Y-06 carries over below.

- F21-A11Y-01 (P2) Validation-error text appears by visibility flip only: `PART_ValidationError` in TextBox/PasswordBox/ComboBox has no live region, so AT users are not told a field became invalid.
- F21-A11Y-02 (P3, carryover of F20-A11Y-06) Manual Windows pass still pending (`docs/A11Y-FOCUS.md:227` log row `not yet run`); the scope sentence (`:219-222`) still under-enumerates the hand-checked items.
- F21-A11Y-03 (P3, residual of F20-A11Y-01) Default-open Banner never cycles because `IsOpen` defaults true (`Banner.cs:421-428`, cycle at `:667-674`); the manual step overstates "on open" and omits the string-only caveat.
- F21-A11Y-04 (P3, residual of F20-A11Y-02) The screen-reader-name summary paragraph is still absolute where the scope sentence above it is honest (`docs/A11Y-FOCUS.md:101, 106-110`).
- F21-A11Y-05 (P3) The non-text contrast audit covers Input/Ring borders on only two/four surfaces while the doc claims coverage "on their surfaces" (`tools/contrast_audit.py:105-142`).

### QA (7/10) — 0 P1 · 3 P2 · 8 P3

Closures: no round-20 closure regressed (per-class floor, delta gates,
net10 baselines, inventories all present); the findings are the detection
layer's remaining vacuous/corner paths.

- F21-QA-01 (P2) The per-class coverage floor exempts small classes (<50 lines) and all compiler-generated (`<`) classes, so whole classes can sit at zero under the aggregate floors (`ci.yml` per-class floor at `:535`).
- F21-QA-02 (P2) TreeView drift winner selection is biased by compared area and ignores mean/high-delta: the winner is picked by absolute diff then maxDelta, delta gates applied only afterwards (`VisualBaseline.cs:225-254`).
- F21-QA-03 (P2) Template golden derivation can silently drop a load-failing view that merely mentions RevitAPI (`Visual/TemplateViewGoldenTests.cs:47-61, 97-124`).
- F21-QA-04 (P3) The harvest guard `_gate_totals_problems` silently skips checks whose regex stops matching (`tools/bump_version.py:502, 511-517`) — the same face as F21-OPS-01.
- F21-QA-05 (P3) Golden matrix residuals: HC/dark/narrow/150-dpi pockets remain outside showcase, and net48 still shares the net8 baselines (`DemoViewGoldenTests.cs:18-52, 86`).
- F21-QA-06 (P3) The DP metadata-options inventory only sees literal `FrameworkPropertyMetadataOptions.X` spellings (`DpMetadataOptionsInventoryTests.cs:37-58`).
- F21-QA-07 (P3) The snapshot-only (188) inventory credits references from `#if`-disabled code and the TemplateHost corpus, and its collision-group collapse is a designed-in trap (`NameReferencedCoverageInventoryTests.cs:86-93, 145-152`).
- F21-QA-08 (P3) Several enumeration guards pass vacuously on zero matching files (`PumpHelperInventoryTests.cs:19, 45`; `DocsIndexTests.cs:20-28`).
- F21-QA-09 (P3) Flaky-exclusion breadth: the `CrystalRevitPlugin.*` wildcard auto-covers future template classes without a per-class pin (`ci.yml:534`), and the global `low` list cannot express per-leg exceptions.
- F21-QA-10 (P3) The snapshot leg-actuals cross-check silently skips when fewer than 2 legs produced an actual (`ci.yml:609-615`) — the same face as F21-OPS-05.
- F21-QA-11 (P3) The resolved-parity fact covers only scheme-file `SolidColorBrush` elements (Light vs Dark); HC resolved parity and code-created brushes are unpinned (`ThemeTokenParityTests.cs:225-271`) — the same boundary as F21-DSGN-04.

### PERF (6/10) — 1 P1 · 4 P2 · 2 P3

Closures: the 20-G retained-probe pattern, min-of-3 allocation probes, the
in-repo recorder and the pin-only currency exemption are all present; the
P1 is in the recorder's segment handling, and F21-PERF-02 is a partial
residual of F20-PERF-01.

- F21-PERF-01 (P1) The recorder never consumes the existing first-ever/cache-hit segment: `docs/PERF.md:5` now carries two contradictory triples (current `41.0/45.2/43.0 ms … 14.4/26.1/32.5 ms` plus the stale 20-G `109.2/51.0/59.5 ms … 15.9/12.4/40.2 ms` from run 52341756808 @ `b14a9d7`), and every re-record compounds it.
- F21-PERF-02 (P2) Net48 retained probes still degenerate for Icons (reassignment cancels the retention) and theme-switch (no new retention) (`StartupPerformanceTests.cs:277-294`, switch probe has no retained holder).
- F21-PERF-03 (P2) The Cards allocation probe measures warm shadow masks: it never clears `ShadowOpacityMaskConverter` and resizes to identical sizes per rep, so min-of-3 selects the cache-hit reps (`StartupPerformanceTests.cs:573-586` vs `:520`).
- F21-PERF-04 (P2) A failed or over-budget CI run can be transcribed as the new baseline: the recorder asserts only alloc > 0 (`tools/perf_rerecord.py:152-175`), the bump gate's gh probe checks only id+sha (`tools/bump_version.py:1294, 1308`), and the headroom gate is consistency-only.
- F21-PERF-05 (P2) SetTheme-only minima and allocation spreads are emitted by the tests but never transcribed (`StartupPerformanceTests.cs:751`, `AllocText :174-176`; recorder discards the spread capture), so the known thin spot stays invisible in the record.
- F21-PERF-06 (P3) "Every measurement is the minimum of three" is false for the full icon set (single-shot after `ClearGeometryCache()`, `StartupPerformanceTests.cs:1122-1132`), and the cascade headline overstates per-rep work (61 of 610 nodes touched per rep).
- F21-PERF-07 (P3) Unmeasured hot paths: warm `PackIcon.Search` (linear scan at `PackIconDataFactory.cs:243-263` covered only cold), HighContrast allocation, and large-tree switch/show shapes have no probes.

### I18N (8/10) — 0 P1 · 1 P2 · 4 P3

Closures: resx parity re-counted exact (21 files × 38 keys = 798 entries,
zero missing/extra/empty/placeholder drift; `CrystalStrings` 41 properties
= 38 key-backed + 3 aliases; README-nuget `--check` passes). The findings
are agreement/bijection/contract gaps, not parity breaks.

- F21-I18N-01 (P2) `Actionbar.SelectionFormat` cannot agree in number: the single template `Selected: {0}` is formatted for every count ≥ 1 (`Actionbar.cs:239`), and 8 satellites (es/it/pt/pt-BR/tr/da/nb/sv) render plural forms for a count of 1.
- F21-I18N-02 (P3) The "set both cultures" contract is invisible from the `CrystalStrings` facade summary: strings follow `CurrentUICulture` while numbers/search folding follow `CurrentCulture`, split across call sites.
- F21-I18N-03 (P3) No test asserts the resx-key ↔ `Get("…")` bijection, and one caption-guard allowlist entry (`ToggleAutomationName`) is dormant.
- F21-I18N-04 (P3) Zero translator `<comment>` elements in all 21 resx files (0/38 keys); the `DialogAccept` summary says "OK" while the value is "Accept", already drifting.
- F21-I18N-05 (P3) Consumer-supplied `Actionbar.SelectionStringFormat` is formatted unguarded (`Actionbar.cs:239`), asymmetric with ProgressControl's guarded fallback.

### UXW (8/10) — 0 P1 · 3 P2 · 7 P3

Closures: the 20-E wiring (computed counts, row-following detail body,
wired search Run, Actionbar/Banner/Menu actions, template severity Tag)
verified; the findings are the static universes and chrome the slice left
around the wired core (the deliberately disabled Scope/checkbox set and
demo-only hints are recorded decisions, not re-filed).

- F21-UXW-01 (P2) The sample "47 clashes" universe still contradicts the computed 7-row results: the search banner claims 47/12/35 (`ClashSearchWindow.xaml:72-73`) over the same 7 canned rows.
- F21-UXW-02 (P2) Results chrome/delta do not follow the filter (static `1,842 pairs checked` at `ClashResultsWindow.xaml:46`, unset `ResolvedSubText`), and "Open card" on an empty filter opens the default C-012 card.
- F21-UXW-03 (P2) The template search clears previous pane results at start (`ClashPaneViewModel.cs:543`) while the cancel/fail status claims "no results were updated" (`:606, 615`).
- F21-UXW-04 (P3) Demo ModelBrowser search box filters nothing (`SearchText` setter only stores, `ModelBrowserViewModel.cs:76-79`); Reset leaves checks in place while the summary resets.
- F21-UXW-05 (P3) Demo Menu keyboard shortcuts echo wrong, nonexistent, or disabled actions (Cut/Paste/Retry/Bold bound at `MenuView.xaml.cs:25-29` with no such items; Ctrl+B advertised for "Side panel").
- F21-UXW-06 (P3) PackIcon/Colors external and clipboard actions remain unguarded (`PackIconViewModel.cs:13`, `ColorsViewModel.cs:78`) — F20-UXW-07 holdouts against the guarded Home/MainWindow pattern.
- F21-UXW-07 (P3) The rules window General tab asks for behaviour the next run will apply, with enabled controls and no demo-only hint on that tab (`ClashRulesWindow.xaml:23, 41-45`).
- F21-UXW-08 (P3) Clash detail still mixes per-row data with static assignee/due/history/schematic (`ClashDetailWindow.xaml:56-62, 100, 143-149`), and status edits never reach the header tag.
- F21-UXW-09 (P3) The template README prerequisite states LangVersion 13.0 / .NET 9 SDK for variants that generate 12.0 (`templates/crystal-revit-plugin/README.md:44` vs `CrystalRevitPlugin.csproj:27-30`).
- F21-UXW-10 (P3) The template pane frames the stub as a real model search until completion; the simulated labelling starts only at the end (`ClashPaneView.xaml:23`, `ClashScanService.cs:15, 46-49`).

### DOCS (7/10) — 0 P1 · 2 P2 · 1 P3

Closures: F20-DOCS-01/02, the MIGRATION/SEMVER errata, all 12 README pins,
the readme generator checks, and every growth number (totals 797/797/689,
LogicTests 76, inventory 188, removals 83, floors 60.0/60.5/57.0, 21
cultures, docs index, 739 relative links with 0 broken) re-verified.

- F21-DOCS-01 (P2) The PERF golden topology prose is stale: "8 scene / 42 net8-only" (`docs/PERF.md:3`) contradicts the baseline tree (21 scene cases; 70 non-scene goldens per set with net10 mirrors).
- F21-DOCS-02 (P2) The PERF recording line carries two contradictory value triples (`docs/PERF.md:5`) and the recorder regex preserves the stale one forever — the symptom face of F21-PERF-01.
- F21-DOCS-03 (P3) The en-US sweep misses the `licence` noun in `NOTICE.md:25, 41-42` and the newest MIGRATION bullet (`docs/MIGRATION.md:72`, added after the sweep).

### CON (6/10) — 0 P1 · 3 P2 · 6 P3

Closures: every round-20 closure re-verifies exactly (CON-01 retarget
detection, CON-02 interface-inherits, the 168-entry DP inventory exact
against src, the obsolete counts 83 = 83 = 83 across src/snapshot/
inventory, stamp #23/waiver/trigger intact, classifier suite 69 tests OK,
2.0-removals check exit 0). The score drop is deeper-audit knowledge: the
residual payload holes are the same class previously rated P2.

- F21-CON-01 (P2) Obsolete payload changes on already-obsolete members/types are classifier-invisible: flipping `error:true` is a compile break the gate waves through (`_strip_obsolete` at `tools/bump_version.py:157-167`; the generator renders the flag at `PublicApiSnapshotTests.cs:466-470`).
- F21-CON-02 (P2) `[dp:]`/`[attr:]` segment appearance/disappearance on an existing member/type is still level-invisible — the xor half of F20-CON-01 (`tools/bump_version.py:149-156, 301-306, 326-330`).
- F21-CON-03 (P2) The snapshot generator's attribute whitelist misses live `[TemplatePart]` (50 sites) / `[TemplateVisualState]` (19) at type level and member-level `[TypeConverter]` (18), so the snapshot test itself is blind (`PublicApiSnapshotTests.cs:597-623`).
- F21-CON-04 (P3) Header tokenization discards punctuation: generic array-rank and nesting changes in base/implements/where are classifier-invisible (`tools/bump_version.py:204-231`).
- F21-CON-05 (P3) The DP callback segment pins the method name only: same-name retargets across types and lambda-body swaps are invisible (28 live lambda sites), and `ValidateValueCallback` is pinned nowhere (`PublicApiSnapshotTests.cs:555-578`).
- F21-CON-06 (P3) Classifier extraction fragility: the segment regex stops at the first `]` and `_member_name` misnames indexers (`tools/bump_version.py:142-146, 191-202`) — the false-positive direction.
- F21-CON-07 (P3) Dead-XAML-token errata conditions (a) unreferenced and (d) release-notes fail-fast are unenforced, and (b)'s key-naming in CHANGELOG bullets is not required by the gate (`docs/SEMVER.md:66-71`).
- F21-CON-08 (P3) Conservative false positives: unsealing, visibility widening, and generic-parameter rename are all classifier-breaking, so safe loosenings need a MAJOR in 1.x (`tools/bump_version.py:283-285, 341-342`).
- F21-CON-09 (P3) The generator's `GenericConstraints` collapses `struct` vs `struct, new()` and never renders `allows ref struct` (latent; 0 live where-clauses) (`PublicApiSnapshotTests.cs:355-375`).

### PM (6/10) — 1 P1 · 2 P2 · 4 P3

Closures: F20-PM-01/02/03/04/05/06/07 all hold (`--check` green at
`e1dc941`, every 1.41.0–1.41.7 CHANGELOG tag bullet matches its peeled
tag); the key absence is recorded as the owner-held carryover (F21-OPS-07),
not a PM finding.

- F21-PM-01 (P1) PATCH-train drift repeats: 1.41.1's SetTheme throw and 1.41.4's template precedence/severity shipped consumer-observable changes under PATCH with no documented-behavior justification (`docs/SEMVER.md:42-44, 55-58`).
- F21-PM-02 (P2) Step 4 requires a green `--check` that cannot pass until step 5 creates the summary the check mandates (`docs/RELEASE.md:44-51`; `tools/bump_version.py:1044-1046`).
- F21-PM-03 (P2) The 1.42.0 publish-or-pause decision is not executable from step 3's parenthetical: the fact-line/range-prose edits and the publish branch's non-commit actions are nowhere in steps 1–10 (`docs/RELEASE.md:41, 205`; `tools/bump_version.py:949-955`).
- F21-PM-04 (P3) Historical `docs/releases/` summaries are complete today but not gated: `--check` verifies only the current version's summary (`tools/bump_version.py:1044-1046` vs the MIGRATION gate enumeration at `:780-830`).
- F21-PM-05 (P3) `docs/releases/` format drift: 1.41.6/1.41.7 use an H1 heading (and BOM variance) against the plain-paragraph 1.41.0–1.41.5, with no format rule in step 5.
- F21-PM-06 (P3) Duplicated release instructions have already drifted from the checklist and the workflow: the bump print (`tools/bump_version.py:1592`) vs steps 4–9, and "ubuntu-latest" prose (`docs/RELEASE.md:56`) vs the pinned `ubuntu-24.04` (`ci.yml:183, 910`).
- F21-PM-07 (P3) The analyzer-pin manual duty (`docs/RELEASE.md:32-37`) has no evidence location: pin 18.13.4 is verified currently latest, but "checked, current" is indistinguishable from "never checked".

### OPS (8/10) — 0 P1 · 1 P2 · 7 P3

Closures: the 20-D/20-H workflow fixes (derived totals with checker
asserts, Invoke-Checked pwsh-parse, runner pins, per-event concurrency,
fail-closed vulnerability wording, SBOM licence derivation) all re-verified
present; the P2 is the carried first-publish item.

- F21-OPS-01 (P3) `_gate_totals_problems` passes vacuously if its pin regexes stop matching (`tools/bump_version.py:502, 512-525`) — the same face as F21-QA-04.
- F21-OPS-02 (P3) The CodeQL workflow still runs on floating `*-latest` runner images (`codeql.yml:24, 64, 91`) while every other workflow pins its image.
- F21-OPS-03 (P3) The Python interpreter is image-provided everywhere with no `setup-python` pin (the OPS-06 residual, carried; no `setup-python` in any workflow).
- F21-OPS-04 (P3) The Linux Logic coverage gate parses an arbitrary first cobertura file by unsorted glob `[0]` (`ci.yml:241-244`), unlike the pwsh gates' duplicate-agreement rule.
- F21-OPS-05 (P3) The snapshot leg cross-check in Test gates is effectively unreachable/vacuous (`ci.yml:608-615`) — the same face as F21-QA-10.
- F21-OPS-06 (P3) The SBOM library licence expression is flattened lossily (compound expression split on whitespace/commas at `ci.yml:1129`), and the Templates licence is hard-coded MIT instead of derived (`ci.yml:1341`) — with F21-UP-03.
- F21-OPS-07 (P2) Carryover OPS-03: the first real nuget.org publish still has never been exercised (`NUGET_API_KEY` absent; the tag path records `reason=missing-key` and the manual path exits 1).
- F21-OPS-08 (P3) Artifact retention asymmetry: `release-assets` 7 days (`ci.yml:1511-1518`) vs test/lock artifacts 14 days, while the PERF recorder consumes the test artifacts.

### UP (7/10) — 0 P1 · 1 P2 · 3 P3

Closures: the 20-H upstream records (provenance commit, 10-commit distance,
licence dates, vendored-Icons statement, Templates Authors, ls-remote step)
re-verified against the tree; divergence re-counted locally at 615 ahead /
0 behind.

- F21-UP-01 (P2) Sync step-3 verification command cannot print the peeled sha it requires: run verbatim, `git ls-remote origin upstream-v1.0.0` prints the annotated tag object line, not the `^{}` peeled line the step demands (`docs/UPSTREAM.md:42`).
- F21-UP-02 (P3) Sync step 1 is branch-blind (only `upstream-v1.0.0..upstream/main` plus tags/releases/nuget checks; upstream's own work goes through branches like `release/1.0.0` and PRs), and the upstream remote is pushable by default (`docs/UPSTREAM.md:32-34`).
- F21-UP-03 (P3) SBOM first-party licence nodes still escape derivation/pinning: the Templates component hard-codes MIT (`ci.yml:1341`) — the residual of F20-UP-01, with F21-OPS-06.
- F21-UP-04 (P3) The maintainers bullet "all commits are by BIMSoftwareDev" is unscoped (`docs/UPSTREAM.md:50`): true for the 615 fork-authored commits, false for the full history (8 `a.k.andreev` + 3 `Alex` base commits).

## 4. Slice plan for round 21

- **21-A Component input/focus residuals (PATCH)** — F21-CMP-01, F21-CMP-02, F21-CMP-03, F21-CMP-09, F21-ARCH-01, F21-ARCH-02, F21-ARCH-03, F21-ARCH-06, F21-ARCH-07: key-repeat guards (PopupBox F4/Alt+Arrow, Escape/Delete in the modal hosts and Tag close), the Tag Invoke peer, DrawerHost focus-in revalidation, the DialogHost reopen focus-steal, TreeView synchronous-entry re-hook, SideNavigation WillSelect revalidation, the ShowInternalAsync tree-removal terminal path, and the Actionbar status generation. Consumer-facing behaviour first.
- **21-B Numeric validation honesty (PATCH)** — F21-CMP-04, F21-CMP-05, F21-CMP-06, F21-CMP-07, F21-CMP-08, F21-ARCH-04: ShadowAnimationDuration negative rejection, the DrawerHost/ProgressBar duration validators, the four UniformCornerRadius validators (coordinated with the F21-DSGN-02 pin in 21-C), icon-size and layout-bound numeric validators, and DrawerHost unload token advancement.
- **21-C Design literals & parity breadth (PATCH)** — F21-DSGN-01, F21-DSGN-03, F21-DSGN-04, F21-DSGN-05, F21-DSGN-06, F21-QA-11: widen the C# motion/radius inventories to the escaped populations, inventory (or tokenize) the demo/sample/template CornerRadius literals with the template's literal 8 fixed, extend resolved parity to scheme shadows and pin the remaining HC mapping rows, and pin novel Margin/Padding literal values. Harvests any new literals from CI actuals per the standard loop.
- **21-D Accessibility announcements (PATCH)** — F21-A11Y-01, F21-A11Y-03, F21-A11Y-04, F21-A11Y-05, F21-ARCH-05: live regions on the validation-error presenters, the Banner cycle for default-open construction (and the manual step's string-only caveat), the absolute name-summary prose, the contrast-audit surface claim, and the announcement restore writing current text. F21-A11Y-02 stays human-owned; the slice enumerates the log scope sentence only.
- **21-E Detection & measurement integrity (PATCH; carries P1 F21-PERF-01)** — F21-PERF-01 through F21-PERF-07, F21-QA-01 through F21-QA-10, F21-OPS-01, F21-OPS-04, F21-OPS-05: the recorder consumes/replaces the report-only segment instead of appending beside it, gains a run-conclusion check and a budget guard, transcribes SetTheme-only minima and alloc spreads, the net48 Icons/switch retained probes hold a truly retained graph, the Cards allocation probe clears shadow masks with per-rep-distinct sizes, the per-class floor covers small/generated classes, the TreeView drift winner uses the delta gates, template derivation fails loud on load-failing views, enumeration guards assert non-empty corpora, the flaky wildcard becomes per-class pins, and the two vacuous gates fail closed on missing matches.
- **21-F Demo/sample/template truthfulness residuals (PATCH)** — F21-UXW-01 through F21-UXW-10: one computed sample universe (the 47-clash banner goes), filter-following results chrome and no default-card open on an empty filter, the template cancel/fail status made honest about the cleared results, the ModelBrowser search wired or removed, the Menu shortcut echoes corrected, the PackIcon/Colors guards finished, the General-tab demo hint, per-row detail fields, the template README prerequisite corrected to the generated LangVersion, and simulated labelling from the start.
- **21-G Localization agreement & contract (PATCH)** — F21-I18N-01 through F21-I18N-05: plural-correct SelectionFormat rendering (or a count-form satellite set), the both-cultures contract documented on the facade, a resx-key ↔ Get bijection test with the dormant allowlist entry cleaned, translator comments on the four format keys, and the guarded consumer-format path.
- **21-H Contracts & classifier fidelity (CON-01/02 PATCH; generator pins ride the next MINOR harvest)** — F21-CON-01 through F21-CON-09: obsolete-payload (message + error flag) sensitivity, segment appearance/disappearance made level-visible, TemplatePart/TemplateVisualState/member-TypeConverter snapshot fidelity, header punctuation tokens, callback identity beyond the method name, extractor fragility fixes, the errata conditions enforced or rescoped, the conservative false positives rescoped in SEMVER, and the GenericConstraints rendering.
- **21-I Release, supply chain, upstream & docs process (PATCH; carries P1 F21-PM-01)** — F21-PM-01 through F21-PM-07, F21-OPS-02, F21-OPS-03, F21-OPS-06, F21-OPS-08, F21-UP-01 through F21-UP-04, F21-DOCS-01 through F21-DOCS-03: record the PATCH-train justification errata for 1.41.1/1.41.4 (per F21-PM-01) without editing published records, fix the step-4/step-5 ordering and make the 1.42.0 publish-or-pause decision executable in steps 1–10, gate historical release summaries and pin their format, de-duplicate drifted instructions, give the analyzer duty an evidence location, pin the CodeQL runners and the Python interpreter, correct the SBOM Templates licence derivation, align retention, fix the sync step-3 command and step-1 branch coverage, scope the maintainers bullet, and correct the PERF.md topology prose (coordinated with the 21-E segment fix) plus the `licence` noun spellings. F21-OPS-07 (the first real publish) remains owner-held on `NUGET_API_KEY` and is re-checked at the 1.42.0 train decision.

## 5. Ship log

- **21-A shipped as 1.42.0 (MINOR)** — closes F21-CMP-01, F21-CMP-02, F21-CMP-03, F21-CMP-09, F21-ARCH-01, F21-ARCH-02, F21-ARCH-03, F21-ARCH-06 and F21-ARCH-07. Held-key repeats are ignored on the PopupBox F4/Alt+Arrow toggle and on the Escape/Delete paths of DrawerHost, DialogHost, CrystalDialogBase and Tag, so a held key toggles once per press and a vetoed close is not re-fired at repeat rate; `TagAutomationPeer` implements `IInvokeProvider` (gated on interactive, visible and enabled, throwing `ElementNotEnabledException` when disabled) delegating to the Space/Enter click path via the new internal `RaiseClickFromAutomationPeer`; DrawerHost focus-in revalidates visible/enabled/focusable at dispatch through `FocusRestoreHelper` with host fallback; DialogHost close-restore is open-generation-guarded so a dialog reopened by a DialogClosed handler keeps focus; a permanently unloaded DialogHost cancels its pending async show at Input priority (a temporary detach that reloads keeps popup survival, and window-close completion through HandleClosed is preserved by the TCS identity check); TreeView pending selection gates synchronous entries on a per-hook WasLoaded flag (detached-after-unload entries neither re-hook external sources nor run frontier work, stay subscribed to the tree Loaded event only, and rejoin on reload; never-loaded measure-only hosts exempt); SideNavigation revalidates `_isUnloadedSuspended` after the awaited WillSelect callback before applying the selection; and the Actionbar deferred status update is `_animationVersion`-guarded with `_statusUpdatePending` reset on unload. Journey: slice `b224f51` (CI 52359672346 tests red on the new facts: detached-Tag KeyEventArgs null source, Actionbar synchronous-unload assert, drawer-root focus premise, SideNavigation direct-SelectedItem bypass and the TagAutomationPeer snapshot) -> fixes `62d1165` (window-hosted Tag facts, direct SideNavigation pump fact, disabled drawer-root part fact, synchronous Actionbar unload, harvested snapshot actual of 3 lines) -> fixes `2a3aa37` (direct Tag OnKeyDown invoke; a fresh KeyboardDevice cannot be constructed, the type is abstract) -> fixes `60fa7bf` (the Tag repeat fact counts Closing only, since Closed needs a command or a collapse to fire; CI 52362359222 tests green) -> harvest+PERF `3c4629b` (totals 809/809/701 from TRX, pinned names, ci.yml literals, fixture literal 809 + probe 808; PERF re-recorded from run 52362359222 @ `60fa7bf` via tools/perf_rerecord.py) -> floors `e3beada` (coverage floors ratcheted 60.0/60.5/57.0 to 62.0/61.5/58.5 because the 65.6 recording sat more than 5 points over the old net8 floor, which failed the classifier fixture E2E; PERF totals text corrected to 809/809/701; CI 52364100613 tests+gates+pwsh green, Build red only on the version check) -> release `4a33316` (bump 1.42.0 MINOR, stamp #24 + Waiver for 1.42.0 until 1.43.0 + fact 24, MIGRATION bullet, release notes, classifier fixture advanced to 1.43.0/#25 with an injected Trigger review line; --check green with CRYSTAL_VERIFY_PERF_RUN=1 because the Invoke additions are MINOR-level against the v1.41.6 baseline and cannot ship as PATCH; CI 52365060582 FULL green) -> tag attempt 1 at `4a33316` (tag run 52365949462 failed only net8 Theme_switch_fits_budget, SetTheme-only Light->Dark 82.7 ms against the 80 ms sub-budget; `gh release view` verified the release was not published) -> rerun `ee3b4f5` (empty isolated rerun commit per the budget-flake protocol; unpublished tag deleted and recreated at `ee3b4f5` before first publication under the documented exception; main ff) -> tag attempt 2 (tag run 52366783803 FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, derived library licences MIT/ISC/OFL-1.1 on component and metadata, Lucide `Copyright Lucide Contributors` ISC+MIT with Cole Bemis credit, Templates dependsOn 8 library-first at 1.42.0, Nice3point x6); the same-SHA main push run 52366775130 and develop run 52366769779 triggered alongside). Interim SetTheme-only sub-budget flakes were logged and rerun green by later commits without raising budgets (83.5 ms net8 in run 52361489968, 80.5 ms net10 in run 52363063024, 82.7 ms net8 at tag attempt 1). PERF recording now run 52362359222 @ `60fa7bf` (headrooms icons 3.3, theme 2.0, window 6.0, cards-create 3.9, cards-resize 2.4, theme-switch 2.3, geometry 10.9, show 6.2, treeview-settle 7.2, full-icon-set 51.8, icon-search 51.0, treeview-cascade 2500.0; allocs 2.8/1.3/1.3/7.1/12.0; coverage 65.6/65.6/62.7). Tag `v1.42.0` points at `ee3b4f5` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; attempt 1 at `4a33316` never published and was deleted/recreated pre-publication under the documented exception; not moved since). MINOR: stamp #24 + Waiver for 1.42.0 until 1.43.0 (NUGET_API_KEY still absent); classifier fixture advanced to 1.43.0/#25 (trigger review line required from that train, injected by the fixture). Gate totals now: 809/809/701, LogicTests 76, classifier suite 69 tests, snapshot-only inventory 188, coverage floors 62.0/61.5/58.5.
- **21-B shipped as 1.42.1 (PATCH)** — closes F21-CMP-04, F21-CMP-05, F21-CMP-06, F21-CMP-07, F21-CMP-08 and F21-ARCH-04. Negative durations are rejected at set time on `ShadowAssist.ShadowAnimationDuration` (new `IsValidDuration` TimeSpan validator), `DrawerHost.OpenDuration`/`CloseDuration` and `ProgressBarAssist.SmoothAnimationDuration` (Duration validators allowing Automatic and zero, rejecting negative TimeSpan values); the four remaining `UniformCornerRadius` surfaces (`CrystalWindow`, `CrystalDialogBase`, `DialogHost.DialogContentUniformCornerRadius`, `DialogHostControlBase`) carry the shared finite non-negative validator; the icon-size family (`ButtonAssist` leading/trailing, `ComboBoxAssist` leading/chevron/icon-size alias, `TextBoxAssist` leading/trailing, `Banner.IconSize`, `TabItemAssist.IconSize` via `TabAssist.IsValidLengthOrAuto`, `TreeViewItemAssist.IconSize`, `Tag.IconSize`) rejects negative/infinite at set time with NaN still meaning Auto; `Snackbar.MaxToastWidth`/`MinToastWidth`, `MenuAssist.MaxDropDownHeight` (finite non-negative; NaN-as-unlimited is refused and now stated in the property summary) and `DialogHost.OverlayOpacity` (finite 0..1) are validated, `TabStripScrollViewer.ScrollStep` must be positive finite and `Actionbar.SelectionCount` non-negative; and `DrawerHost` subscribes `Unloaded` in its constructor and advances all four animation tokens there, so completions captured before detach cannot raise `DrawerOpened`/`DrawerClosed` on a detached host (the Loaded-time immediate sync settles state on reload). Journey: slice `f19b201` (the gated local build needed three fix rounds: the named-argument `RegisterAttached` overload has no `validateCallback` parameter, so ShadowAssist uses the positional overload, and the TreeViewItemAssist helper first landed inside a doc comment; then `StaRunner.PumpUntil` required its `because` argument) -> CI 52369592329 (every leg failed only `Snapshot_only_public_types_match_the_checked_in_inventory`, computed 184 against pinned 188, because the new facts reference MenuAssist, ProgressBarAssist, ShadowAssist and TabStripScrollViewer; Build red only on PERF currency as expected pre-record) -> harvest `071fdd3` (totals 821/821/713 from TRX UnitTestResult names, pinned lists, ci.yml literals, fixture literal 821 + probe 820, snapshot-only expectation 188 to 184 with the four dropped names removed from the pinned section in docs/EXECUTED-COVERAGE.md; CI 52370492457 tests and gates green, Build red only on PERF currency) -> PERF `e0e6140` (re-record from run 52370492457 @ `071fdd3` via tools/perf_rerecord.py; coverage 65.8/65.8/63.0 sits within 5 points of the current floors 62.0/61.5/58.5, so no floors ratchet was needed) -> release `4982fc5` (bump 1.42.1 PATCH, MIGRATION bullet before the 1.42.0 line, docs/releases/1.42.1.md; --check green with CRYSTAL_VERIFY_PERF_RUN=1 because the classifier accepts the dp-segment validate-payload changes as the non-breaking additions the round-20 CON-01 design intends, so no new stamp is consumed and the #24 stamp rides until 1.43.0; CI 52372222958 FULL green) -> tag `v1.42.1` at `4982fc5` attempt 1 (true tag run 52372974221 by headBranch FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, derived library licences MIT/ISC/OFL-1.1, Lucide `Copyright Lucide Contributors` ISC+MIT with Cole Bemis credit, Templates dependsOn 8 library-first at 1.42.1, Nice3point x6); the same-SHA main push run 52372975502 triggered alongside). PERF recording now run 52370492457 @ `071fdd3` (headrooms icons 3.4, theme 3.6, window 9.3, cards-create 7.2, cards-resize 4.2, theme-switch 1.9, geometry 20.8, show 9.2, treeview-settle 13.7, full-icon-set 79.9, icon-search 142.9, treeview-cascade 3750.0; allocs 2.8/1.2/1.2/7.1/10.0; coverage 65.8/65.8/63.0). Tag `v1.42.1` points at `4982fc5` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved since). PATCH: no new stamp (the #24 stamp and Waiver for 1.42.0 ride until 1.43.0); classifier fixture unchanged at 1.43.0/#25. Gate totals now: 821/821/713, LogicTests 76, classifier suite 69 tests, snapshot-only inventory 184, coverage floors 62.0/61.5/58.5.
- **21-C shipped as 1.42.2 (PATCH)** — closes F21-DSGN-01, F21-DSGN-02, F21-DSGN-03, F21-DSGN-04, F21-DSGN-05, F21-DSGN-06 and F21-QA-11 (the QA half of the resolved-parity duplicate). `ToolTipAssist` duration resolution is now reduced-aware itself: `TryResolveThemeDuration` returns null only for an absent or Automatic Motion.Fast token (caller fallbacks 200/150 ms) and a present zeroed token resolves to zero, with the Lifecycle `GetReducedAware` wrap retained as defense in depth; reflection facts pin the Automatic-sentinel fallback (deterministic against ancestor tokens), zeroed and present-100ms behavior. `CSharpLiteralDefaultsTests` gains a classified whole-src motion census (22 numeric TimeSpan literals: DP defaults including the field-indirected ExpanderAssist default asserted by consumption site, token fallbacks, feedback timers, queue timers) and an exact double-typed `UniformCornerRadius` census (13 registrations; 12.0 optical exemptions, 8.4 consts coinciding with Crystal.Radius.Xl at base radius 6, documented NaN unset sentinels on Tag/ExpanderAssist, token-linked DefaultBaseRadius fields pinned by substring). The six sample `CornerRadius="8"` literals and the template `ListViewAssist.UniformCornerRadius="8"` now bind `{DynamicResource Crystal.Radius.Xl}` (the template via the CornerRadius-typed DP), the sample and template literal censuses are asserted empty, and the 71 demo literals are pinned as a conscious inventory in `CornerRadiusLiteralTests`. `ThemeTokenParityTests` gains the exact per-scheme shadow table (Light #000000 at 0.05/0.07/0.09/0.14, Dark #FFFFFF at 0.10/0.14/0.20/0.26, HighContrast all-zero opacity, shared blur/depth ladder), exact HighContrast key groups for the HotTrack (4), GrayText (11), WindowFrame (42) and Control (Skeleton) doc rows, a widened all-Themes resolved-brush parity fact (non-scheme brush population asserted empty, identical set still the pinned 18, HighContrast divergence asserted on those keys) and a code-created `SolidColorBrush` site census (4 sites in 3 files). `DirectionalMarginTokenCompletenessTests` pins the 65 novel-value Margin/Padding literals as the deliberate optical-nudge inventory alongside the existing token-equal guard. Journey: slice `3e97544` (the gated local build needed one fix round for a missing Controls using in the new ToolTip facts) -> CI 52376853672 (every leg failed only the new absent-token ToolTip fact, whose detached element still found a zeroed Fast token through ancestor resources, and the snapshot-only inventory at computed 183 against pinned 184 because the new facts reference ToolTipAssist; LogicTests gate red on the three new fact names; Build red only on PERF currency) -> fixes `5e392b3` (deterministic element-local Automatic sentinel fact, inventory 184 to 183 with a faithful comment/string-stripping recomputation isolating ToolTipAssist as the single drop, totals 829/829/721 and LogicTests names 76 to 79 harvested; CI 52377969650 tests and logic green, Test gates red on the renamed fact in the pinned lists and the newly covered ToolTipAssist zero-hit entries) -> gates fixes `8f007d3` (pinned names refreshed for the renamed fact) and `2b384f3` (ToolTipAssist zero-hit entries removed for all three legs while the still-used low exception is kept; CI 52378909502 tests, gates and logic green, Build red only on PERF currency) -> PERF `081b504` (re-record from run 52378909502 @ `2b384f3` via tools/perf_rerecord.py; coverage 64.2/66.0/63.1 sits within 5 points of the current floors 62.0/61.5/58.5, so no floors ratchet was needed) -> release `dea7a5f` (bump 1.42.2 PATCH, MIGRATION bullet before the 1.42.1 line, docs/releases/1.42.2.md; --check green with CRYSTAL_VERIFY_PERF_RUN=1 because no public API surface changed, so no new stamp is consumed and the #24 stamp rides until 1.43.0; CI 52380703843 FULL green) -> tag `v1.42.2` at `dea7a5f` attempt 1 (true tag run 52381436356 by headBranch FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, derived library licences MIT/ISC/OFL-1.1, Lucide `Copyright Lucide Contributors` ISC+MIT with Cole Bemis credit, Templates dependsOn 8 library-first at 1.42.2, Nice3point x6); the same-SHA main push run 52381436276 triggered alongside). PERF recording now run 52378909502 @ `2b384f3` (headrooms icons 3.4, theme 3.5, window 8.3, cards-create 3.0, cards-resize 2.3, theme-switch 1.6, geometry 19.2, show 6.6, treeview-settle 9.3, full-icon-set 83.6, icon-search 28.8, treeview-cascade 1071.4; allocs 2.8/1.3/1.3/7.1/10.0; coverage 64.2/66.0/63.1). Tag `v1.42.2` points at `dea7a5f` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved since). PATCH: no new stamp (the #24 stamp and Waiver for 1.42.0 ride until 1.43.0); classifier fixture unchanged at 1.43.0/#25. Gate totals now: 829/829/721, LogicTests 79, classifier suite 69 tests, snapshot-only inventory 183, coverage floors 62.0/61.5/58.5.
- **21-D shipped as 1.43.0 (MINOR)** — closes F21-A11Y-01, F21-A11Y-03, F21-A11Y-04, F21-A11Y-05 and F21-ARCH-05 (F21-A11Y-02 stays human-owned; its machine-side scope-sentence expansion shipped, the manual Windows pass itself did not). The classifier refused PATCH for this slice because the three template values Crystal.TextBox.Template, Crystal.PasswordBox.Template and Crystal.ComboBox.Template changed (the new LiveSetting), so the train shipped as MINOR with stamp #25, a Waiver for 1.43.0 and the first Trigger review line (the #25 trigger), and the classifier fixture advanced to 1.44.0/#26 at the release commit. `PART_ValidationError` in the TextBox, PasswordBox and ComboBox templates is now a Polite live region; the new internal `ValidationErrorAnnouncer` (registered once from the three assist static constructors) listens to the `Validation.Error` routed event plus a Loaded-with-error announce, defers to a Background tick, and cycles the bound first-error text through empty and back via the presenter's MultiBinding `UpdateTarget` (captured fallback only when still empty and still visible), staying silent while `ShowValidationError` hides the presenter. A default-open Banner now cycles once on its first Loaded (class-handler registration in the static Banner constructor, one-shot flag also set by open flips). Banner and SnackbarMessage announcement restores prefer the binding's fresh value (`UpdateTarget` first, captured string as fallback only when the current value is still empty) so a source update landing during the empty window is not overwritten with stale text. The non-text contrast audit gains Input and Border.Control on Popover plus Ring on Muted and Background.Inset (38 pairs; the new pairs pass at 3.45 and 4.88 against the 3:1 threshold), the docs/A11Y-FOCUS.md screen-reader-name summary now matches the guard scope sentence (consumer-bound navigation labels, the code-set PopupBox name, the coerced Actionbar name), and the manual-pass log scope sentence names the step 2, 4 and 6 hand checks. Journey: slice `d836bc4` (five gated local build fix rounds: the nonexistent ErrorsChanged routed event and delegate names replaced by the Validation.Error route, a missing Runtime.CompilerServices using for the first collection-subscription design, the read-only errors collection cast through INotifyCollectionChanged, the public MarkInvalid hunt ending in the IDataErrorInfo binding route after a metadata probe of PresentationFramework showed MarkInvalid is public but the collection is read-only, and the PasswordProperty-that-is-not-a-DP stand-in via Tag) -> CI 52384309707 (legs red only on the four new validation facts: Template.FindName does not search the dictionary-loaded template namescope, Assert.NotNull on the presenter) -> presenter pump fix `e478ebb` (CI 52385175030 same four) -> visual-tree walk fix `3fc68af` (CI 52385914618 same four; a GetChildrenCount spelling fix round in between) -> IDataErrorInfo fix `d4d0465` (CI 52386734913: TextBox/ComboBox bindings refused TwoWay to a read-only source property; PasswordBox timed out with the error present, visible and correct, because the Loaded-time collection subscription was registered after the first Loaded had already fired) -> OneWay plus forced UpdateTarget plus a diagnostic fact `0497ff7` (CI 52387519911: error present and visible, cycle still never observed) -> routed-event trigger `ec5bd05` plus INotifyPropertyChanged tracking (CI 52388567043: DependencyObject does not cast to INotifyPropertyChanged) -> descriptor tracking `7e1b1b7` (CI 52389282278 tests FULL green; Build red on the Unreleased notes and the PATCH classification, Test gates red on the stale totals and two newly covered HintProxyFabric zero-hit classes) -> harvest plus PERF `08531d0` (totals 836/836/728, lists plus seven Slice21AnnouncementTests facts per leg, ci.yml literals and fixture probe 836/835, PERF re-record from run 52389282278 @ `7e1b1b7` with coverage 64.6/66.3/63.3 (raw 64.57/66.34/63.35) against floors 62.0/61.5/58.5, drifts under 5 points so no ratchet; CI 52390052010 tests and logic green, Test gates red only on the stale HintProxyFabric/PasswordBoxHintProxy and HintProxyFabric/TextBoxHintProxy zero-hit entries) -> gates fix `c878d8c` (CI 52390942616 tests and gates green; Build red only on the expected pre-release --check problems) -> release `3a8498f` (bump 1.43.0 MINOR, RELEASE.md stamp #25 plus waiver plus trigger review plus fact 25, MIGRATION bullet before the 1.42.2 line, docs/releases/1.43.0.md, classifier fixture advanced to 1.44.0/#26, --check green with CRYSTAL_VERIFY_PERF_RUN=1; CI 52391863847 failed only the net8 SetTheme-only flake at 81.9 ms against the 80 ms sub-budget, all other legs and gates green) -> isolated rerun `9b00422` (empty commit, no code change, budgets untouched; CI 52392548506 FULL green) -> tag `v1.43.0` at `9b00422` attempt 1 (true tag run 52393182262 by headBranch FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, derived library licences MIT/ISC/OFL-1.1, Lucide `Copyright Lucide Contributors` ISC+MIT with Cole Bemis credit, Templates dependsOn 8 library-first at 1.43.0, Nice3point x6); the same-SHA main push run 52393182296 triggered alongside). PERF recording now run 52389282278 @ `7e1b1b7` (headrooms icons 3.5, theme 3.6, window 10.9, cards-create 4.2, cards-resize 2.8, theme-switch 4.5, geometry 12.5, show 7.9, treeview-settle 12.4, full-icon-set 32.7, icon-search 147.1, treeview-cascade 1875.0; allocs 2.8/1.3/1.3/7.1/30.0; coverage 64.6/66.3/63.3 (raw 64.57/66.34/63.35)). Tag `v1.43.0` points at `9b00422`, the isolated rerun commit on top of Release `3a8498f` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved since). MINOR: stamp #25 consumed (re-forgiven, with waiver and trigger review, until 1.44.0); classifier fixture advanced to 1.44.0/#26. Gate totals now: 836/836/728, LogicTests 79, classifier suite 69 tests, snapshot-only inventory 183, coverage floors 62.0/61.5/58.5.
