# Audit round 20 — 2026-12-28 (base `1017c43`, post-1.40.1)

Thirteen-role read-only audit at `develop` HEAD `1017c43` (the slice 19-D
ship-log commit), after the 1.40.1 release. All thirteen role papers were
delegated (ARCH, DSGN, CMP, A11Y, QA, PERF, I18N, UXW, DOCS, CON, PM, OPS, UP)
and are kept at `/tmp/audit20/F20-<ROLE>.md`. All round-19 slices (19-A to
19-D) are shipped (1.38.0, 1.39.0, 1.40.0, 1.40.1). The UP paper re-probed
nuget.org live: both fork ids still 404, upstream `Crystal.UI` 1.0.0 live with
provenance commit `8d1bbec` (not the pinned base — F20-UP-02); fork divergence
is 563 commits ahead of `db199fa`, 0 behind. Round-19 closures were re-verified
by every role; residuals re-filed as F20-QA-03 (partial F19-QA-05), F20-QA-07
(partial F19-QA-01/06), F20-QA-10 (partial F19-QA-03), F20-A11Y-03 (the unfixed
half of F19-A11Y-03) and F20-A11Y-06 (carries F19-A11Y-02 unchanged). No P0
findings; three P1s, one consumer-facing today (F20-CMP-01, TreeView cascade
command replay) and two detection-layer (F20-QA-01 coverage floors masking
per-class collapse, F20-QA-02 goldens gating pixel count only).

## 1. Scores (round 19 → round 20)

| Role | Round 19 | Round 20 | Delta |
| --- | ---: | ---: | ---: |
| ARCH | 7 | 7 | 0 |
| DSGN | 7 | 8 | +1 |
| CMP | 6 | 7 | +1 |
| A11Y | 7 | 7 | 0 |
| QA | 7 | 6 | -1 |
| PERF | 7 | 7 | 0 |
| I18N | 7 | 8 | +1 |
| UXW | 7 | 7 | 0 |
| DOCS | 7 | 8 | +1 |
| CON | 6 | 7 | +1 |
| PM | 6 | 7 | +1 |
| OPS | 8 | 7 | -1 |
| UP | 8 | 7 | -1 |
| Sum / average | 90 / 6.92 | 93 / 7.15 | +3 |

## 2. Totals

91 findings: P0 0 · P1 3 · P2 32 · P3 56. Per-role counts below are the new
F20 findings; cross-role duplicates are counted once per paper (F20-CON-03 and
F20-DOCS-02 are one template LangVersion edge; F20-CMP-04 and F20-A11Y-03 are
one DrawerHost focus defect; F20-CON-05 and F20-QA-07 share the DP-metadata
snapshot blindness; F20-CON-04 and F20-PM-06 are one MIGRATION overstatement;
F20-QA-09 and F20-PERF-08 overlap on the dropped worst-of-reps assertion;
F20-PM-01 and F20-OPS-02 are the checklist and workflow faces of the duplicated
gate pins). Carried tails re-verified still-open live in the role papers
(F20-OPS-03 real-secret publish path, F20-A11Y-06 manual Windows pass).

## 3. Findings by role

### ARCH (7/10) — 0 P1 · 4 P2 · 4 P3

Closures: the 19-A lifecycle mechanisms (rollback repair, unload gates,
generation-cancelled retries, transactional theme init) are present and pinned;
the findings below are the residual windows those fixes did not cover.

- F20-ARCH-01 (P2) NavigationRail icon-change deferred retry bypasses the unload generation guard: the Icon branch queues a Background-priority BeginInvoke with no generation capture (`src/Crystal.UI/Controls/NavigationRail.cs:281-306`), unlike the guarded toggle-realization retry (`:192-205`).
- F20-ARCH-02 (P2) TreeView pending-selection Background retries act and re-hook after unload: `TryApplyPendingSelection` checks only the applying flag and a non-null target (`src/Crystal.UI/Controls/TreeViewAssist.cs:848-856, 904-906, 938-940`).
- F20-ARCH-03 (P2) CrystalTheme retryable initialization can strand a registered theme without its scheme; the same flag-before-work pattern sits in IncludeControls (`src/Crystal.UI/Theming/CrystalTheme.cs:197-219, 251-271`).
- F20-ARCH-04 (P2) HighContrast palette synthesis is frozen per CrystalTheme instance and never refreshes: per-instance `_themeCache` (`CrystalTheme.cs:32`), cache hit skips `EnsurePaletteBrushes` entirely (`:254-267`).
- F20-ARCH-05 (P3) SmartHint proxy subscribe/unsubscribe are not isolated per event accessor: one try wraps all four `+=` (`src/Crystal.UI/Controls/SmartHint.cs:397-413`) and all four `-=` (`:415-428`).
- F20-ARCH-06 (P3) Invalid CrystalThemeVariant values are accepted and grow process-lifetime caches without bound: no `Enum.IsDefined` validation in SetTheme (`src/Crystal.UI/Theming/ThemeManager.cs:265`).
- F20-ARCH-07 (P3) SharedResourceDictionary failed Source switch rollback loses the previous merged position: the catch path re-adds at the end (`src/Crystal.UI/Theming/SharedResourceDictionary.cs:83-145`).
- F20-ARCH-08 (P3) TreeItemsCollapseDecorator deferred suppression reset carries no generation: flag plus unconditional Loaded-priority reset (`src/Crystal.UI/Controls/TreeItemsCollapseDecorator.cs:24, 126-133`).

### DSGN (8/10) — 0 P1 · 1 P2 · 3 P3

Closures: token parity (517), the pinned CornerRadius literal inventory, the
HC scheme SystemColors discipline and the documented palette synthesis all
re-verified.

- F20-DSGN-01 (P2) Keyframe KeyTime/BeginTime timelines bypass Motion tokens and reduced-motion, including for newly created controls; the sole BeginTime literal is unpinned: `src/Crystal.UI/Themes/Expander.xaml:36, 37, 54, 64` plus further KeyTime sites.
- F20-DSGN-02 (P3) Light/Dark parity is pinned at key level only; resolved-value equality is unpinned and undocumented (`tests/Crystal.UI.Tests/ThemeTokenParityTests.cs:47-54, 184-190`).
- F20-DSGN-03 (P3) The `docs/A11Y-FOCUS.md` High-Contrast mapping table has edge inaccuracies (e.g. every `*.Border` to WindowFrame, with `Crystal.Brush.Border.Muted` the GrayText exception at `Themes/Schemes/HighContrast.xaml:63`); the synthesis description itself is accurate.
- F20-DSGN-04 (P3) C# DP-default literals bypass the radius/motion scales and sit outside every pinned literal inventory, which scan XAML only (`tests/Crystal.UI.LogicTests/CornerRadiusLiteralTests.cs:24-32`).

### CMP (7/10) — 1 P1 · 4 P2 · 6 P3

Closures: the 19-A behaviours (decorative-by-default peers, SpinDuration
finite validation, PopupBox capture reconcile, per-tree cascade guard,
DialogHost focus fallback) verified in code; the P1 below is the deferred
half of the cascade the guard does not cover.

- F20-CMP-01 (P1) TreeView deferred cascade replays check commands per descendant when containers realise: the deferred application re-posts per-item check executions instead of collapsing to the realized set (`src/Crystal.UI/Controls/TreeViewAssist.CheckBoxes.cs:188-210`).
- F20-CMP-02 (P2) PopupBox opens via DP while disabled; peer Expand/Collapse then throw and Escape/F4 disagree (`src/Crystal.UI/Controls/PopupBox.cs:533-572`).
- F20-CMP-03 (P2) Tag executes its click on every Space/Enter key-repeat — a hold-to-toggle storm (`src/Crystal.UI/Controls/Tag.Input.cs:218, 228`).
- F20-CMP-04 (P2) DrawerHost focus restore races disable/hide of the opener and has no fallback (`src/Crystal.UI/Controls/DrawerHost.State.cs:244-262`) — the same defect as F20-A11Y-03.
- F20-CMP-05 (P2) Negative per-message snackbar duration silently becomes persistent, while the queue constructor throws for the same input class (`src/Crystal.UI/Controls/SnackbarMessageQueueItem.cs:145-149`).
- F20-CMP-06 (P3) Badge `MaxValue` 0/negative silently disables the cap — an undocumented sentinel (`src/Crystal.UI/Controls/Badge.cs:162`).
- F20-CMP-07 (P3) Remaining finite-validation gaps: attached `UniformCornerRadius` (five sites), the converter, and `ContentMaxHeight`.
- F20-CMP-08 (P3) ComboBox clear-search command lacks the enabled/readonly gating the clear command has.
- F20-CMP-09 (P3) `RelayCommand.Execute` bypasses `CanExecute`; there is no way to raise requery except global input.
- F20-CMP-10 (P3) DialogHost focus-in can be dropped on a visibility race; unsubscribe targets the wrong part in partless templates.
- F20-CMP-11 (P3) TreeView pending-cascade `StatusChanged` handler is anonymous and never unsubscribed.

### A11Y (7/10) — 0 P1 · 2 P2 · 4 P3

Closures: the Themes-only literal-name guard, decorative-by-default peers and
the honest manual-pass scoping re-verified; demo/sample literals remain out of
scope by the recorded 19-D decision and are not re-filed.

- F20-A11Y-01 (P2) Banner Polite live region has no announcement cycle and no manual-pass coverage, unlike the ComboBox/Snackbar/DataGrid EmptyText patterns.
- F20-A11Y-02 (P2) The screen-reader name table in `docs/A11Y-FOCUS.md` is stale and incomplete; "every library automation name binds CrystalStrings" is stronger than the Themes-only guard proves.
- F20-A11Y-03 (P3) DrawerHost focus restore is the un-fixed half of F19-A11Y-03: no Focusable check, no host fallback — the same defect as F20-CMP-04.
- F20-A11Y-04 (P3) Reduced motion: the spinning PackIcon sits outside the documented exception, and the ProgressIndeterminate exception has no test pin.
- F20-A11Y-05 (P3) Contrast prose in `docs/A11Y-FOCUS.md` understates the non-text audit (34 pairs) it describes.
- F20-A11Y-06 (P3, carryover of F19-A11Y-02) Manual Windows pass still pending; the log scope sentence names only two of the unverified manual items.

### QA (6/10) — 2 P1 · 5 P2 · 4 P3

Closures: golden inventory pins, name-list currency and the LogicTests
explicit-list guard re-verified; the two P1s are the detection layer's own
blind spots.

- F20-QA-01 (P1) Aggregate coverage floors still mask per-class collapse above zero hits: the gate parses only root `line-rate`/`branch-rate`; per-package/per-class rates are unfloored (`ci.yml:520-553`).
- F20-QA-02 (P1) Golden comparison gates pixel count only: delta magnitude and sub-threshold drift are ungated (`VisualTestHost.cs:31, 34`; `VisualBaseline.cs:100`).
- F20-QA-03 (P2) Net10 visual coverage is scenes-only; 42 page/sample/template goldens stay net8-only (`CRYSTAL_GOLDENS` defined for net8.0-windows only) — partial F19-QA-05.
- F20-QA-04 (P2) CrystalWindow chrome and all interactive states are never rendered, despite the SampleWindowGoldenTests claim that chrome is scene-covered.
- F20-QA-05 (P2) Theme/DPI/size golden matrix is narrow outside showcase: 150 DPI showcase-only, HighContrast at 96 only, Dark demo views 6 of 30.
- F20-QA-06 (P2) The LogicCore coverage floor enumerates a fixed five-class tuple; a new pure helper escapes it (`ci.yml:238`).
- F20-QA-07 (P2) Public API snapshot still blind to DP metadata flags and most member attributes (`PublicApiSnapshotTests.cs:555-563`) — partial F19-QA-01/06; same root as F20-CON-05.
- F20-QA-08 (P3) TreeView height-drift search can absorb a genuine small vertical re-layout (`VisualBaseline.cs:23`, CompareFor drift path).
- F20-QA-09 (P3) Perf budgets assert best-of-3 and a net48 retained-bytes proxy with different semantics — overlaps F20-PERF-08.
- F20-QA-10 (P3) Pump-helper inventory is name/pattern-based; local frame pumps survive outside StaRunner — partial F19-QA-03.
- F20-QA-11 (P3) Snapshot leg actuals are copied per leg but never gated or cross-checked.

### PERF (7/10) — 0 P1 · 3 P2 · 5 P3

Closures: recorded headrooms recomputed from the paper's spot-checks match
PERF.md; the currency gate fires correctly on measurement-input changes.

- F20-PERF-01 (P2) net48 retained-memory probes are vacuous for theme and Cards: `MeasuredRetainedMb` GCs around a discarded construction (`StartupPerformanceTests.cs:157-168`).
- F20-PERF-02 (P2) Allocation probes are single-sample, process-wide, and demonstrably volatile: one warm call per probe (`StartupPerformanceTests.cs:139-148`).
- F20-PERF-03 (P2) Round-19 scenarios have budgets but no recorded baseline in PERF.md (full icon set 5000 ms, icon-search first call 1000 ms, TreeView cascade 750 ms).
- F20-PERF-04 (P3) Armed absent TreeView selection still enumerates realized containers on every layout pass — residual of F19-PERF-01 (`TreeViewAssist.cs:823-841`).
- F20-PERF-05 (P3) PERF re-recording depends on an ephemeral, hard-coded `/tmp` script (previous run id and coverage sentences baked in as literals).
- F20-PERF-06 (P3) The currency-gate input list misses projects compiled into the measured legs and the root `nuget.config` (`tools/bump_version.py:1099-1122`).
- F20-PERF-07 (P3) Cold paths real users hit first are excluded by warmup design: the first-ever HighContrast apply is warmed untimed (`StartupPerformanceTests.cs:193-210`).
- F20-PERF-08 (P3) Pumped theme-switch worst-of-reps is recorded in the summary but asserted nowhere and dropped at re-record — overlaps F20-QA-09.

### I18N (8/10) — 0 P1 · 0 P2 · 2 P3

Closures: key parity across all cultures, placeholder counts, CrystalStrings
coverage and the README structural pins all re-verified clean; no regional
variant split is proposed (owner decision stands).

- F20-I18N-01 (P3) `SnackbarDismiss`/`Snackbar.Dismiss` is a dead localized string (present and translated in all 21 resx; property at `CrystalStrings.cs:131-132`), and A11Y-FOCUS claims the template uses it while the template uses `SnackbarCloseCommand`.
- F20-I18N-02 (P3) Demo and samples never pin an English culture or `Language`, so their English-only scope mixes with the OS culture at runtime.

### UXW (7/10) — 0 P1 · 3 P2 · 7 P3

Closures: the 19-C demo wiring (Refresh/Documentation/GitHub name, TreeView
trailing actions) and the sample selected-row header verified; the remaining
items are dead ends and contradictions the wiring sweep did not reach.

- F20-UXW-01 (P2) Sample results chrome contradicts the grid it sits above: "47" in the header versus 7 rows, denominator flipping 47↔7 (`samples/CrystalClashRevitDemo/Windows/ClashResultsWindow.xaml:45`).
- F20-UXW-02 (P2) Sample clash detail follows the selected row only in its header; body, schematic and status stay on the first pair (`Windows/ClashDetailWindow.xaml.cs:12-34`).
- F20-UXW-03 (P2) Labelled demo action buttons do nothing — Actionbar Approve/Download/Hand over/Delete and Banner Refresh/Details (`src/Crystal.UI.Demo/Views/ActionbarView.xaml:102-119`).
- F20-UXW-04 (P3) MenuView gesture badges are display-only (Ctrl+N/O/S); no shortcut works anywhere in the demo.
- F20-UXW-05 (P3) Demo Refresh does not refresh: the cached page is re-selected and only scrolled home (`MainWindow.xaml.cs:28-35`).
- F20-UXW-06 (P3) Demo shell forgets theme and page on restart; no culture switcher exists (`ViewModels/MainWindowViewModel.cs:78-86`).
- F20-UXW-07 (P3) External-link/copy actions fail inconsistently across the demo: crash risk, silent swallow, no feedback.
- F20-UXW-08 (P3) Sample search forms accept edits that are silently discarded or ignored (`Windows/ClashSearchWindow.xaml:88-211`).
- F20-UXW-09 (P3) Template severity colouring is stringly-typed with a destructive default (`templates/crystal-revit-plugin/ClashPaneView.xaml` Tag style).
- F20-UXW-10 (P3) Template validation says "Select" for sets that can only be typed, duplicated as twin literals (`ClashPaneViewModel.cs` TryValidateInput).

### DOCS (8/10) — 0 P1 · 1 P2 · 2 P3

Closures: generator currency (--check modes), the docs index, MIGRATION vs
CHANGELOG cross-references and relative-link spot-checks re-verified.

- F20-DOCS-01 (P2) README says the repository "contains three projects"; the solution has seven plus the template package (`README.md:71-74`).
- F20-DOCS-02 (P3) Template LangVersion precedence edge contradicts the Revit guide (`docs/REVIT-PLUGIN.md:33-34, 66-67`) — the same defect as F20-CON-03.
- F20-DOCS-03 (P3) The en-US spelling convention is applied unevenly across the English docs.

### CON (7/10) — 0 P1 · 2 P2 · 3 P3

Closures: the 1.40.1 PATCH truly changed no public signature (snapshot diff
verified); 2.0-REMOVALS.md matches the [Obsolete] attributes in code.

- F20-CON-01 (P2) The bump classifier strips `[dp:]`/`[attr:]` segments before membership math, so callback/ContentProperty retargets are level-invisible (`tools/bump_version.py:144, 147-159`).
- F20-CON-02 (P2) An interface inheriting a new interface passes the classifier as a pure addition — a binary-break hole (`tools/bump_version.py:288-295, 316-323`).
- F20-CON-03 (P3) Template LangVersion block ignores `!revit2027`: combined flags emit a shape contradicting the documented precedence (`templates/crystal-revit-plugin/CrystalRevitPlugin.csproj:27` vs `:51`) — the same defect as F20-DOCS-02.
- F20-CON-04 (P3) 1.40.1's "no behaviour change" migration claim overstates the shipped once-per-process TraceWarning (`docs/MIGRATION.md:72` vs `CHANGELOG.md` Added) — the same defect as F20-PM-06.
- F20-CON-05 (P3) `FrameworkPropertyMetadataOptions` (148 src sites) are pinned nowhere; SEMVER.md carries no caveat — same root as F20-QA-07.

### PM (7/10) — 0 P1 · 3 P2 · 4 P3

Closures: checklist execution against the 1.40.0/1.40.1 git history, the
hotfix rewrite's newest-train rule and the F19-PM-01/02 worked examples all
re-verified; the stamp gate was not re-filed (the 19-D re-decision stands).

- F20-PM-01 (P2) The release checklist harvest still omits both ci.yml LogicTests numeric pins (Linux python and Windows pwsh) from its pin-location list (`docs/RELEASE.md:58`) — the omission that failed the 1.40.0 release commit.
- F20-PM-02 (P2) Gate re-decision triggers (#25 / 2027-06-28) are inert in the checker: the waiver gate fires on count/expiry only (`docs/RELEASE.md:203-210`).
- F20-PM-03 (P2) Hotfix path topology contradicts checklist step 8 and leaves release-commit propagation unspecified (`docs/RELEASE.md:225-233` vs step 8).
- F20-PM-04 (P3) The publish-or-pause paragraph is frozen at train #20 and contradicts stamps #21/#22 and its own fact line (20).
- F20-PM-05 (P3) Labelling rationale records for 1.39.0/1.40.0 teach detector-based labelling, contrary to the forward consumer-observable rule.
- F20-PM-06 (P3) MIGRATION bullets for 1.40.0/1.40.1 overstate "no XAML/behaviour change" against their own CHANGELOGs — the same defect as F20-CON-04.
- F20-PM-07 (P3) The published-stamp probe checks only the library package, re-probes all history every run, and rejects tag-run publishes (`tools/bump_version.py:843`).

### OPS (7/10) — 0 P1 · 3 P2 · 6 P3

Closures: SHA pinning, digest-aware upload, exact-set assertions and the
gen-locks flow re-verified; the real-secret publish path stays carried open
(F20-OPS-03), because only a real `NUGET_API_KEY` can close it.

- F20-OPS-01 (P2) The pwsh-parse job masks a failing release-verifier test behind the bindings test: one pwsh step runs both suites with no exit-code check between (`ci.yml:804-808`).
- F20-OPS-02 (P2) Gate totals are duplicated literals in two shells (pwsh `ci.yml:119`, python `ci.yml:216`; per-TFM table `ci.yml:388-392`) — drift already failed a release once; the workflow face of F20-PM-01.
- F20-OPS-03 (P2, carried) Real-secret publish path still unexercised end to end: the push steps (`ci.yml:1577-1601`, publish.yml) have never run with a real key.
- F20-OPS-04 (P3) Dependabot coverage of the Directory.Build.props analyzer pin still unverified; LogicCore has no entry.
- F20-OPS-05 (P3) setup-dotnet cache key still excludes nuget.config on branch jobs (F19-OPS-04 fixed the pack jobs only).
- F20-OPS-06 (P3) Python and runner images float; no setup-python/setup-node anywhere — tool gates run on image python.
- F20-OPS-07 (P3) Startup-perf artifacts can vanish without failing CI: leg collectors swallow absence and the summary step does not require them.
- F20-OPS-08 (P3) CI concurrency group is shared across event types on the same ref (`ci.yml:11-14`); CodeQL fixed this shape in round 15, CI did not.
- F20-OPS-09 (P3) Vulnerability scan signals on one exact English output phrase (`ci.yml:143-168`); `dotnet list` exits 0 either way.

### UP (7/10) — 0 P1 · 1 P2 · 6 P3

Closures: attribution texts, the collision disclosure, the Latest anomaly and
the licence-completion basis (all 19-D) re-verified; nuget.org re-probed live
by the role paper (both fork ids 404, upstream 1.0.0 present).

- F20-UP-01 (P2) SBOM licence/copyright nodes are hard-coded and ungated: `$libraryLicences = MIT, ISC, OFL-1.1` literal in the workflow (`ci.yml:1031`) instead of deriving from the packed metadata.
- F20-UP-02 (P3) Upstream NuGet 1.0.0 provenance commit `8d1bbec` is not the pinned base `db199fa` and was never recorded (nuspec repository commit attribute).
- F20-UP-03 (P3) "11 commits behind" overstates the Latest→db199fa distance by one: `git rev-list --count a6ff86f..db199fa` = 10 (`docs/UPSTREAM.md:21-22`).
- F20-UP-04 (P3) Licence-completion "recorded" dates disagree: 2026-12-27 in `docs/UPSTREAM.md:18` vs 2026-12-28 in `NOTICE.md` for the same basis.
- F20-UP-05 (P3) NOTICE Lucide provenance omits that the fork file is a coordinate-rounded derivative of the vendored snapshot.
- F20-UP-06 (P3) Templates package credits the upstream author for a fork-created package (`templates/Crystal.UI.Templates.csproj:13`); upstream has no `templates/` tree.
- F20-UP-07 (P3) Sync instructions: the baseline-tag move has no post-push verification step (`docs/UPSTREAM.md:38-41`).

## 4. Proposed slices

- 20-A tentative MINOR (controls behaviour and lifecycle): CMP-01 (P1 TreeView cascade replay), CMP-02, CMP-03, CMP-05, CMP-06..11, ARCH-01, ARCH-02, ARCH-08, PERF-04. Command-execution and focus/selection changes are consumer-observable (F19-PM-01 worked examples), hence MINOR.
- 20-B tentative MINOR (theming engine residuals): ARCH-03, ARCH-04, ARCH-05, ARCH-06, ARCH-07, CMP-04 + A11Y-03 (one DrawerHost focus defect, two papers), DSGN-01 (keyframe timelines vs Motion tokens/reduced-motion — behaviour change, judge at slice), DSGN-04.
- 20-C tentative PATCH (detection layer): QA-01 (P1 per-class coverage floors), QA-02 (P1 golden delta magnitude), QA-03, QA-04, QA-05, QA-06, QA-07 + CON-05 (DP metadata snapshot blindness, one root), QA-08, QA-10, QA-11.
- 20-D tentative PATCH (release tooling and classifier): CON-01 ([dp:]/[attr:] blindness), CON-02 (interface-inheritance hole), PM-01 (checklist pin locations), PM-02 (checker-side re-decision triggers), PM-04, PM-07, OPS-02 (single-source gate totals).
- 20-E tentative PATCH (demo/sample/template truthfulness): UXW-01..10, DOCS-01 (projects count), DOCS-02 + CON-03 (LangVersion precedence — judge the generated-shape change at slice), I18N-02.
- 20-F tentative MINOR (live regions and dead strings): A11Y-01 (Banner announcement cycle — observable, hence MINOR), A11Y-02, A11Y-04, A11Y-05, I18N-01 (dead `SnackbarDismiss` — judge the public key's removal route at slice).
- 20-G tentative PATCH (perf measurement integrity): PERF-01, PERF-02, PERF-03, PERF-05 (in-repo recorder), PERF-06, PERF-07, PERF-08 + QA-09 (worst-of-reps assertion).
- 20-H tentative PATCH (supply chain, upstream records, doc corrections): UP-01..07, OPS-01, OPS-04, OPS-05, OPS-06, OPS-07, OPS-08, OPS-09, PM-03, PM-05, CON-04 + PM-06 (MIGRATION wording), DSGN-02, DSGN-03, DOCS-03.
- Carried outside the slices: OPS-03 (real-secret publish — owner action; closes on first publish) and A11Y-06/F19-A11Y-02 (manual Windows pass — human-owned; the log row stays pending until run).

## 5. Ship log

(empty — slice ship entries land here.)
- **20-A shipped as 1.41.0 (MINOR)** — closes F20-CMP-01..03, F20-CMP-05..11, F20-ARCH-01, F20-ARCH-02, F20-ARCH-08 and F20-PERF-04. Behaviour: the TreeView deferred cascade no longer replays `CheckCommand` per descendant when containers generate (the originating tick still executes it once), governed by the same per-tree cascade guard; the pending-cascade StatusChanged handler is now named, stored per parent and unsubscribed when the pending state clears (F20-CMP-01/11). PopupBox refuses to open while disabled and closes when disabled while open (F20-CMP-02); Tag ignores Space/Enter key-repeat and Ctrl-modified activation (F20-CMP-03); snackbar message durations are validated like the queue constructor and `ActivateDuration`/`DeactivateDuration` reject negatives (F20-CMP-05); Badge `MaxValue` is a literal cap validated >= 0 on Badged, BadgeAssist and Badge (zero caps at "0+") (F20-CMP-06); `ButtonAssist.UniformCornerRadius` and `SnackbarMessage.ContentMaxHeight` reject non-finite/negative values and `DoubleToCornerRadiusConverter` sanitizes non-finite results to zero (F20-CMP-07; evidence correction: the DataGridAssist, ExpanderAssist, GroupBoxAssist and ListViewAssist registrations already carried validators, ButtonAssist was the unguarded site); the ComboBox clear-search command mirrors the clear command's enabled/readonly gating (F20-CMP-08); `RelayCommand.Execute` honors `CanExecute` for direct callers and new `RaiseCanExecuteChanged()` raises the global requery (F20-CMP-09, snapshot line placed per generator order at harvest). Lifecycle: queued pending-selection retries capture loaded-at-queue state so a retry queued while loaded cannot act or re-hook after unload, while never-loaded measure-only hosts keep their retries (F20-ARCH-02; the first-cut plain `IsLoaded` guard broke five existing deep-selection tests in CI and was corrected in the harvest commit); NavigationRail's icon-change retry captures the unload generation (F20-ARCH-01); an armed absent TreeView selection caches its exhausted signature at exhaust time instead of recounting realized containers per layout pass (F20-PERF-04); TreeItemsCollapseDecorator suppression resets are generation-guarded (F20-ARCH-08). DialogHost's focus-in retry stays armed across a visibility toggle of the popup target and unsubscribes the actually-subscribed target on close (F20-CMP-10). Journey: slice `73d48d9` (CI 52296793746: harvest failures plus the ARCH-02 guard overreach, a reflection-target miss and two test-harness races in the new tests) -> harvest+fixes `d2aad26` (52297884015: all test legs green, PERF-stale gates only; snapshot actual applied, inventory 195->192 dropping BadgeAssist/Badged/RelayCommand, totals/lists 742/690/667) -> PERF re-record `4e376e8` from run 52297884015 @ `d2aad26` (script `/tmp/perf_rerecord20a.py`; CI 52298533162 failed only the expected PATCH-vs-MINOR classifier line for RaiseCanExecuteChanged) -> release `e77d95e` (52299336691 FULL green attempt 1) -> tag run 52299868910 FULL green attempt 1: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.41.0, Nice3point x6). PERF re-recorded from run 52297884015 @ `d2aad26`: coverage 63.0/61.1/61.4; headrooms icons 2.5, theme 2.4, window 7.1, cards-create 4.3, cards-resize 2.4, theme-switch 1.3, geometry 11.4, show 6.8, treeview 9.6; allocs icons 2.8, theme 1.3/1.2, cards 6.7, switch 6.0. Tag `v1.41.0` points at `e77d95e` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved). Stamp #23 + `Waiver for 1.41.0` until 1.42.0; classifier fixture advanced to 1.42.0/#24. Gate totals now 742/690/667, LogicTests 73, checker 63, snapshot-only inventory 192. New tests: 21 facts.
- **20-B shipped as 1.41.1 (PATCH)** — closes F20-ARCH-03..07, F20-CMP-04 + F20-A11Y-03 (one DrawerHost focus defect, two papers), F20-DSGN-01 (documented-exemption variant) and F20-DSGN-04. Theming: a retrying CrystalTheme initialization reinserts a cleared cached scheme at the scheme position on same-instance reapply and resets the published (variant, scheme) pair after the merged clear, so the theme can no longer be stranded without its scheme; the IncludeControls setter rolls the flag back when the controls load throws (F20-ARCH-03). HighContrast palette synthesis refreshes on cache hits: regenerated brushes replace only entries whose frozen colour changed with the OS scheme, mutated in place, unchanged entries keep their instances (F20-ARCH-04). ThemeManager.SetTheme rejects undefined CrystalThemeVariant values with ArgumentOutOfRangeException at entry, covering the Theme setter and the CrystalTheme constructor (F20-ARCH-06; the net48 build needs the two-argument Enum.IsDefined overload). SmartHint proxy subscribe/unsubscribe isolate each event accessor through one try/trace helper (F20-ARCH-05). A failed SharedResourceDictionary Source switch restores the previous merged copy at its captured index instead of appending it last (F20-ARCH-07). Focus: new internal FocusRestoreHelper carries the shared visible/enabled/focusable predicate plus host fallback; DialogHost delegates to it and DrawerHost revalidates at dispatch time through it, falling back to the host when the opener was disabled, hidden or removed meanwhile (F20-CMP-04/F20-A11Y-03). Design: the sole BeginTime literal (Expander collapse delay) is pinned exactly, keyframe timelines are documented exempt from Motion tokens and reduced-motion zeroing in docs/A11Y-FOCUS.md (F20-DSGN-01; converting the storyboards to token-driven animations remains a deliberate future rework), and C# literal DP defaults are pinned by exact file=value inventories in LogicTests (14 CornerRadius defaults, 3 motion defaults, DrawerHost static durations 300/250/40) (F20-DSGN-04). Journey: slice `3370d40` (CI 52302907770: net8 leg failed only the snapshot-only inventory 192->189 computed, totals and LogicTests pins stale, PERF-stale, fixture PERF) -> harvest `956a2c5` (52303637201: all test legs and LogicTests green, PERF-stale and fixture only; totals 750/698/675, LogicTests 76 both pins, inventory drops DrawerHostOpenMode/CrystalPaletteColor/PaletteBrushes) -> PERF `28acc1e` from run 52303637201 @ `956a2c5` (script `/tmp/perf_rerecord20b.py`; CI 52304353375 failed --check on the pending Unreleased notes at a non-release HEAD and the net48 coverage-floor drift 56.5 vs recorded 61.8) -> release `d2cd10c` (net48 floor ratcheted to 57.0 in PERF.md and ci.yml folded in; bump consumed the Unreleased entry; --check green with CRYSTAL_VERIFY_PERF_RUN=1; CI 52305162082 FULL green attempt 1) -> tag run 52305751385 FULL green attempt 1: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.41.1, Nice3point x6). PERF re-recorded from run 52303637201 @ `956a2c5`: coverage 63.4/61.4/61.8; headrooms icons 2.4, theme 2.0, window 5.3, cards-create 4.2, cards-resize 2.3, theme-switch 2.4, geometry 9.6, show 6.6, treeview 8.4; allocs icons 2.8, theme 1.3/1.3, cards 6.7, switch 6.0. Tag `v1.41.1` points at `d2cd10c` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved). PATCH: no stamp; classifier fixture stays 1.42.0/#24. Gate totals now 750/698/675, LogicTests 76, checker 63, snapshot-only inventory 189. New tests: 11 facts (CrystalTheme retry/HC-refresh 2, SetTheme validation 2, SharedResourceDictionary rollback position 1, SmartHint accessor isolation 1, DrawerHost focus fallback 1, BeginTime pin 1, C# literal inventories 3).
- **20-C shipped as 1.41.2 (PATCH)** — closes F20-QA-01..08, F20-QA-10, F20-QA-11 and F20-CON-05 (F20-QA-04 partial by design, hover/pressed documented unrendered; F20-QA-07 closed for DP flags, other member attributes remain the documented residual). Detection: the Test gates floor every class with >=50 lines and any hits at 10% line coverage (pinned 'low' exceptions: ComboBoxAssist, ToolTipAssist, PopupBox) and fail on stale zero-hit or low-coverage allowlist entries instead of tolerating them (F20-QA-01); golden comparison adds delta-magnitude gates on the winning alignment (mean deviation cap 0.5, high-delta >64 fraction cap 0.001; calibrated from CI actuals: worst observed mean 0.083 on net48 scenes, worst high-delta fraction 0.00072 on net8 views) (F20-QA-02); height-drift allowances are priced per case at 10px for the TreeView pages including their net10 copies, 0 elsewhere, replacing the global 16px bound, with the size gate using the same per-case allowance (F20-QA-08); the LogicTests branch floor derives its class set from LogicCore csproj Compile links plus top-level declarations and coverage-present nested names, so a new pure helper cannot escape it (F20-QA-06); leg snapshot actuals are cross-checked for agreement whenever at least two are present, and correctly skip on green legs that write none (F20-QA-11). Visual coverage: CRYSTAL_GOLDENS now also defines net10.0-windows with Demo/Sample/Nice3point references widened (the single-TFM net8 demo/sample assemblies bind via nearest-TFM), harvesting net10 baseline copies for all 42 page/sample/template goldens (F20-QA-03); CrystalWindow chrome goldens cover the pin toggle in both states plus a focused button (hover/pressed deliberately unrendered and documented in the test, no supported offscreen forcing path) (F20-QA-04); scenes gain inputs/content at 150% DPI and disabled/error in HighContrast, every demo view renders in Dark (was 6 of 30), and one narrow-width (480px) demo render joins them (F20-QA-05). Contracts and hygiene: FrameworkPropertyMetadataOptions (168 occurrences) are pinned by a new source inventory test (comment-stripped scan, Register-name extraction with field-name fallback) with the snapshot exclusion caveat documented in docs/SEMVER.md (F20-CON-05); nine surviving local pump helpers are routed through StaRunner and the inventory now bans void Pump/DispatcherFrame/PushFrame outside StaRunner, the measured startup probes keeping their single-frame pump as the documented exception (F20-QA-10). Journey: slice `2e614bf` (CI 52308816643: locked-restore NU1004 because locally regenerated lock files on Linux carry Microsoft.NETFramework.ReferenceAssemblies in the net48 sections that the Windows graph lacks) -> force-evaluate lock regen `4d69e55` (52309213532: same NU1004) -> surgical lock fix `e27edd2` removing those entries (52309770031: legs run, missing-golden failures as designed, DP inventory green) -> harvest `8e2ebdb` (110 new baselines copied from CI actuals, existing 72 skipped; totals 793/793/685 from TRX counters) -> inventory fix `a571755` (52310503102: net10 folder enumerates top-level scenes only) -> allowlist harvest `24a35a2` (52311186738: all legs green, gates red on net10 zero-hit drift from Demo-on-net10 coverage; 52312140500: gates green, one Theme_switch budget flake on net8 at 83.1ms vs 80ms) -> PERF `a22a228` from run 52312140500 @ `24a35a2` (script `/tmp/perf_rerecord20c.py`; CI 52312962632: net10 coverage floor drifted 8 points under the new 65.0 recording and 12 net8 CrystalRevitPlugin zero-hit entries went stale) -> release `e0fb095` (net10 floor ratcheted 57.0->60.5 in PERF.md and ci.yml folded in; --check green with CRYSTAL_VERIFY_PERF_RUN=1; CI 52313733972: only Test gates red, stale ModalScope on net8/net10) -> `c195ac7` (52314527060: ModalScope flipped back to zero-hit, proving run-to-run coverage oscillation) -> `4e28028` excluding ModalScope from the zero-hit inventory (CI 52315399869 FULL green; tag attempt 1 at this commit, run 52316952903 failed Test gates on the same oscillation for CrystalRevitPlugin template classes and published nothing - verified no GitHub Release existed) -> `2194de0` excluding CrystalRevitPlugin.* likewise (tag deleted and recreated at this commit before any successful publication; tag run 52317821168 FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.41.2, Nice3point x6)). PERF re-recorded from run 52312140500 @ `24a35a2`: coverage 63.3/65.0/61.7; headrooms icons 2.3, theme 2.4, window 5.2, cards-create 4.0, cards-resize 2.7, theme-switch 1.2, geometry 10.4, show 7.7, treeview 9.2; allocs icons 2.8, theme 1.2/1.2, cards 6.7, switch 5.0. Tag `v1.41.2` points at `2194de0` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; the failed first attempt at `4e28028` published nothing and was replaced pre-publication, the published tag itself was not moved). PATCH: no stamp; classifier fixture stays 1.42.0/#24. Gate totals now 793/793/685, LogicTests 76, checker 63, snapshot-only inventory 189, coverage floors 60.0/60.5/57.0. New test cases by TRX totals: net8 +43, net10 +95, net48 +10.
- **20-D shipped as 1.41.3 (PATCH)** — closes F20-CON-01, F20-CON-02, F20-PM-01, F20-PM-02, F20-PM-04, F20-PM-07 and F20-OPS-02. Classifier: changed [dp:]/[attr:] segment payloads on existing members and types (coerce/change-callback and ContentProperty/TypeConverter retargets) are now reported as additions instead of being stripped before all membership math, so the PATCH gate sees them, while mere segment appearance/disappearance stays the silent round-19 transition (F20-CON-01); an interface gaining a dotted implements token is breaking like a member addition, class interface gains stay pure additions (F20-CON-02). Totals single-sourced: both LogicTests gates derive the expected total from the pinned list (the pwsh and python numeric literals are gone; the now-redundant pinned-count checks were removed with them, the counters and names comparisons remain), the Test gates per-TFM literals (793/793/685) are asserted against the pinned list lengths by `bump_version.py --check`, and the workflow shell-block pins (42 pwsh / 11 shell) are asserted against live extractor counts over `.github/workflows/*.yml` (F20-OPS-02); the RELEASE.md checklist steps 6-7 now name both derivation sites, the checker assertions and the grep confirmation (F20-PM-01). Governance enforcement: from consecutive re-forgiven #25 or 2027-06-28, a re-forgiven stamp additionally requires a dated Trigger review line validated like a waiver (real non-future date, next-MINOR or within-366-days expiry, not lapsed), trigger predicate unit-pinned (F20-PM-02; operative at the trigger, inert at #23 / 2026-12-28). The publish-or-pause paragraph is refreshed to the shipped fact (#13 1.31.0 through #23 1.41.0 under waivers; 6 retro + 17 contemporaneous; fact 23) and `--check` now asserts the fact number equals the counted re-forgiven stamps (F20-PM-04). Published-stamp probe: both package ids (library and Templates) must be live on nuget.org, only the current train re-probes (historical stamps were probed at their release), and a CI tag run with a successful pack-publish job counts as evidence beside a manual Publish run; the predicate keeps the legacy int-status form (F20-PM-07). Journey: slice `269c360` (CI 52320844222 FULL green attempt 1; local classifier suite 69 tests OK incl. dp-retarget, attr-retarget, interface-inherits, trigger-helper, gate-totals and E2E wrong-pin cases; the E2E fixture now copies the working-tree ci.yml and recounts the fact line when it injects its fake #24 stamp, so pre-commit local runs match CI) -> release `fb411a9` (bump plus CHANGELOG/MIGRATION/release notes only; `--check` green with CRYSTAL_VERIFY_PERF_RUN=1; CI 52321676831 FULL green) -> tag `v1.41.3` attempt 1 at `fb411a9` (tag run 52322310713 FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.41.3, Nice3point x6)). PERF recording stands (run 52312140500 @ `24a35a2`): no re-record demanded, the currency guard stayed green through the slice and release commits because the touched ci.yml LogicTests gate lines are not measurement inputs. Tag `v1.41.3` points at `fb411a9` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved). PATCH: no stamp; classifier fixture stays 1.42.0/#24. Gate totals unchanged: 793/793/685, LogicTests 76 (now derived in both gates), snapshot-only inventory 189, coverage floors 60.0/60.5/57.0, classifier suite 69 tests.
- **20-E shipped as 1.41.4 (PATCH)** — closes F20-UXW-01..10, F20-DOCS-01, F20-DOCS-02, F20-CON-03 and F20-I18N-02. Sample truthfulness: summary cards, footer counts and export tooltips compute from the same rows the grid shows (Total 7 / Critical 3 / Minor 4 / Resolved 1 on the canned set; the fictional 47/12/35/8 chrome and the 47-vs-7 denominator flip are gone), the clash detail body follows the selected row (schematic caption and depth, intersection line, pair-card Category/Level/Element rows, status combo index, history-found line; the illustrative sleeve comment shows only for C-012, other rows state that no comment is recorded) and the search Run applies the level combo and name filter into a pre-filtered results window with a matching run caption while Scope/clearance/min-depth and the five rule checkboxes are disabled as demo dressing and the detail/rules forms carry demo-only not-saved hints (F20-UXW-01/02/08; the results constructor gains optional rows/caption parameters plus the explicit parameterless constructor the golden inventory gate requires). Demo actions act: Actionbar Approve/Download/Hand over/Delete run through the existing ExecuteActionCommand (Approve/Delete also clear the selection) with LastActionStatus finally bound visibly inside the sample grid, Banner Refresh/Details update the SDK banner content, every enabled menu item echoes through a status line and the advertised Ctrl shortcuts (N/O/S/C/X/V/Z/Y/B/K/comma) are real KeyBindings to the same echo, with context-menu-only gestures left as display text by design (F20-UXW-03/04). Shell honesty: Refresh evicts the DemoItem content cache so the page really recreates (navigation without refresh keeps cached state), theme + selected page persist to LocalApplicationData settings.json with fail-safe load/save, and Documentation/GitHub/copy actions share guarded try/catch paths with window-snackbar feedback (no unhandled Process.Start crash, no silent swallow, no feedback-less clipboard writes) (F20-UXW-05/06/07). Template: the LangVersion condition is now ((net8 || revit2024) && !revit2027) so combined flags emit net10 + LangVersion 13 as documented, with a combined --revit2027 --net8 generation assert added to the template smoke step (F20-CON-03/F20-DOCS-02); unknown severities render Neutral (Critical destructive / Minor warning triggers kept) with the Critical/Minor contract stated on ClashScanService and in the generated README (F20-UXW-09); validation messages say Enter and each branch feeds one local string to both Status and the queue (F20-UXW-10). Culture: demo and sample pin en-US thread cultures at startup before any window creation and carry Language=en-US on their roots, so the recorded English-only scope no longer mixes with the OS culture in library chrome or number formatting (F20-I18N-02). Docs: the README intro now reads three product projects plus tests and template package in all twelve language copies, with README-nuget-eng.md regenerated (never hand-edited) (F20-DOCS-01). Journey: slice `23122fc` (CI 52325286492: golden-only failures as designed, 6 per net8/net10 leg) -> harvest `b1dc52b` (10 baselines from CI actuals: sample results/search/detail + Menu light/dark on net8 and net10; totals unchanged 793/793) -> follow-up `440ba53` (CI 52326127603 sole failure Every_sample_window_has_a_golden: GetConstructor(Type.EmptyTypes) does not count the new optional-parameter ClashResultsWindow constructor, fixed with an explicit parameterless delegating constructor; CI 52326939208 FULL green) -> release `519239e` (bump plus CHANGELOG/MIGRATION/release notes only; --check green with CRYSTAL_VERIFY_PERF_RUN=1; CI 52327738127 FULL green) -> tag `v1.41.4` attempt 1 at `519239e` (tag run 52328516934 FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.41.4, Nice3point x6); the same-SHA main push run 52328517379 also completed green with pack jobs skipped by branch-event design). PERF recording stands (run 52312140500 @ `24a35a2`): no re-record demanded, currency guard green at slice, fix and release commits. Tag `v1.41.4` points at `519239e` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved). PATCH: no stamp; classifier fixture stays 1.42.0/#24. Gate totals unchanged: 793/793/685, LogicTests 76, classifier suite 69 tests, snapshot-only inventory 189, coverage floors 60.0/60.5/57.0.
- **20-F shipped as 1.41.5 (PATCH)** — closes F20-A11Y-01, F20-A11Y-02, F20-A11Y-04, F20-A11Y-05 and F20-I18N-01 (F20-A11Y-03 closed in 20-B; F20-A11Y-06 remains the human-owned manual pass). Banner announcements: opening a Banner cycles string Header/Content through empty on a Background tick via SetCurrentValue (mirroring SnackbarMessage.CycleTextForAnnouncement, including the string-only caveat for element content), pinned by two realized-window facts (plain cycle plus binding preservation; the tests start closed because Banner.IsOpen defaults to true, so a bare set-to-true would never fire the changed callback). Reduced motion: RefreshMotionDurations gained an internal bool overload so the token split is testable; a new fact pins the five finite tokens at zero duration while ProgressIndeterminate keeps its dictionary value, and the PackIcon spin (consumer SpinDuration, no motion token) is documented in A11Y-FOCUS step 5 as the second keeps-moving exception. A11Y-FOCUS truthfulness: the Snackbar close row now names SnackbarCloseCommand, the DialogHost copy row names DialogCopyText, the literal-guard scope sentence states the consumer-binding exceptions (Actionbar tooltip, navigation Label, code-set PopupBox toggle), the omitted DataGridSelectAll/ComboBoxSearchTextBox/PasswordBoxHidePassword/PopupBoxMoreActions names are listed, step 1 gains the Banner announcement item and the log scope names Banner, the manual intro attributes contrast coverage to the CI python audit, and the contrast prose counts all 34 UI_PAIRS non-text pairs instead of listing a subset. Dead string: CrystalStrings.SnackbarDismiss is marked obsolete pointing at SnackbarCloseCommand (the resx key stays for parity; removal in 2.0), the snapshot obsolete line sits at its generated sorted position, the 2.0 removals inventory is regenerated (82 to 83 entries), and CHANGELOG carries a Deprecated subsection naming SnackbarDismiss in bare-name form with removal version 2.0.0 (the checker word-boundary matching does not see a dotted-only mention). Journey: slice `2cae2b3` (CI 52331000130: snapshot obsolete format, inventory 188 vs 189, Banner cycle and PERF currency failures) -> fixes `ca261e2` (snapshot line, Motion inventory drop 189 to 188, harvest 796/796/688) -> fixes2 `e8e2510` (Banner tests start closed; snapshot line moved to sorted position; CI 52333690760 tests green, Test gates totals literals stale) -> harvest `5101d77` (ci.yml literals 796/796/688; CI 52334535977 tests and gates green, Build and classifier PERF-stale) -> PERF `79d96a1` (re-record from run 52334535977 @ `5101d77`, coverage 64.9/64.9/61.7; CI 52335368814 tests green, Build blocked on Unreleased migration plus Deprecated naming) -> release `cd19957` (bump plus Deprecated/MIGRATION/release notes and regenerated inventory; --check green with CRYSTAL_VERIFY_PERF_RUN=1 after the bare-name bullet fix; CI 52336465683 only the classifier fixture gate literal stale) -> release fix `611dfa4` (fixture literal 793 to 796, probe value 792 to 795; local classifier suite 69 OK; CI 52337405791 FULL green) -> tag `v1.41.5` attempt 1 at `611dfa4` (tag run 52338124404 FULL green: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.41.5, Nice3point x6); the same-SHA main push run 52338118503 triggered alongside). PERF recording now run 52334535977 @ `5101d77` (headrooms icons 2.5, theme 2.0, window 4.7, cards-create 3.9, cards-resize 2.4, theme-switch 1.5, geometry 11.4, show 6.2, treeview 7.9; allocs 2.8/1.2/1.2/6.7/5.0). Tag `v1.41.5` points at `611dfa4` (annotated; verified `git cat-file -t` = tag and peeled ref = HEAD before pushing; not moved). PATCH: no stamp; classifier fixture stays 1.42.0/#24. Gate totals now: 796/796/688, LogicTests 76, classifier suite 69 tests, snapshot-only inventory 188, coverage floors 60.0/60.5/57.0.
