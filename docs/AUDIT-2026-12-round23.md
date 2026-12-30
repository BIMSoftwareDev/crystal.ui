# Audit round 23 — 2026-12-30 (base `6660b86`, post-2.2.3)

Thirteen-role read-only audit at `develop` HEAD `6660b86` (the round-22
ship-log commit), after round 22 shipped end to end (2.2.0 MINOR under stamp
#29, then PATCHes 2.2.1, 2.2.2, 2.2.3): single `net10.0-windows` asset, one CI
leg, goldens 25 scene + 85 non-scene, upstream byte-static at `db199fa`. All
thirteen role papers were delegated (ARCH, DSGN, CMP, A11Y, QA, PERF, I18N,
UXW, DOCS, CON, PM, OPS, UP) and are kept at `/tmp/audit23/F23-<ROLE>.md`.
Round-22 closures were re-verified by every role at HEAD against code, not
against the journal; residuals are re-filed below as F23 findings rather than
silently dropped. Fork divergence at base: 758 commits ahead of `db199fa`,
0 behind (upstream zero drift re-proved live by ls-remote; see F23-UP).
Carried tails re-verified still-open: first nuget.org publish (both fork ids
still 404; `NUGET_API_KEY` still absent; stamp #29 consumed by 2.2.0) and the
manual Windows accessibility pass (still human-owned and unrun; its
machine-side scope remains the 14-item checklist in `docs/A11Y-FOCUS.md`).

Base inventory at `6660b86` (commands, this audit): `src` 474 files,
`tests` 200, `docs` 136; code/doc lines (cs+xaml+md+py) src 89,577, tests
24,522, docs 10,170; extensions cs 428, xaml 123, md 126 (src/tests/docs/
tools/samples/templates partition), py 15, resx 21, csproj 9; root
`README*.md` 13 files. Committed gates at base: net10 tests 822,
LogicTests 92, classifier suite 97 tests, verifier suite 14 tests,
snapshot-only inventory 158, exported universe 251, theme consts 488,
coverage floor 63.0, PERF recording run 52723468699 @ `4569593`
(coverage 67.06).

One P1, in release governance rather than runtime behaviour: F23-PM-01 (the
2026-12-29 supersession that let round 22 ship its MINOR trains is exhausted
with round 22 complete; by its own terms the PATCH-only pause resumes at
2.3.0, yet `tools/bump_version.py --check` enforces neither the pause nor the
decision-not-deferral content rule, so the next MINOR could ship on form
alone). No P0 findings. The main agent personally re-verified this P1 and the
P2 set in §2 by direct code reading before consolidation; every consolidated
finding carries file:line evidence from its role paper.

## 1. Scores (round 22 → round 23)

| Role | Round 22 | Round 23 | Delta |
| --- | ---: | ---: | ---: |
| ARCH | 7 | 7 | 0 |
| DSGN | 7 | 7 | 0 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 7 | 7 | 0 |
| PERF | 6 | 7 | +1 |
| I18N | 7 | 8 | +1 |
| UXW | 8 | 7 | -1 |
| DOCS | 6 | 7 | +1 |
| CON | 6 | 7 | +1 |
| PM | 6 | 7 | +1 |
| OPS | 7 | 8 | +1 |
| UP | 7 | 8 | +1 |
| Sum / average | 89 / 6.85 | 95 / 7.31 | +6 |

## 2. Totals

54 canonical findings: P0 0 · P1 1 · P2 10 · P3 43. The thirteen papers file
66 findings raw (P1 1 · P2 12 · P3 53); cross-role duplicates are glued into
one canonical finding here, counted once under its primary role with
cross-references from the duplicate chairs: F23-PERF-01 into F23-QA-01 (the
SetTheme tail/budget defect); F23-UXW-03 into F23-QA-02 (shell settings-file
state); F23-QA-03 into F23-PM-02 (the 2.3.0 flaky cliff); F23-ARCH-07 into
F23-UXW-02 (drawer filter selection); F23-UP-01 and F23-I18N-02 into
F23-DOCS-01 (localized README platform claims); F23-PM-03 into F23-DOCS-02
(CONTRIBUTING pre-2.0 world); F23-QA-07 and F23-PM-05 into F23-DOCS-03
(RELEASE.md plural-leg prose); F23-DOCS-04 and F23-PM-04 into F23-UP-02
(stale divergence counts); F23-OPS-04 into F23-CON-03 (unpinned SBOM/verifier
literals). Per-role counts in §3 are the as-filed paper counts. Committed
gates at base: totals 822, LogicTests 92 (derived in both gates), classifier
suite 97 tests, verifier suite 14 tests, snapshot-only inventory 158,
exported universe 251, theme consts 488, coverage floor 63.0, PERF recording
run 52723468699 @ `4569593` (coverage 67.06, quoted 67.1), resx 21 files.
Errata on the round-22 journal carried into this round: F23-UP-03 (the §5
22-I entry's deleted count 40 is wrong; recount gives 50).

## 3. Findings by role

### ARCH (7/10) — 0 P1 · 1 P2 · 6 P3

- **F23-ARCH-01 (P2)** — `check()` remains a 921-line god function; the 22-H extraction moved only the living-doc phase (`tools/bump_version.py` 2,148 lines; `def check()` :1159 to `def bump()` :2080, main-agent re-verified). The stamp contract, snapshot classification consumption, theme diffs, PERF verification and removals-inventory logic still communicate through local `ok` flags inside the one span. Recommendation: continue incremental phase extraction (stamps, then PERF) with the classifier suite as characterization tests, no behaviour change. Slice 23-H.
- **F23-ARCH-02 (P3)** — Lambda-body residual is deliberate and documented (`docs/SEMVER.md:23`), but has no revisit trigger tied to the pinned-SDK change that defines its risk. Recommendation: record an explicit revisit trigger (global.json SDK bump review re-opens the body-pin cost/benefit). Slice 23-H (docs).
- **F23-ARCH-03 (P3)** — Step-gate fixtures do not pin the probed paths: `_breaking_step_problem` cases for `kind=None` (irregular step), a MAJOR carrying theme-only removals, and a MINOR carrying a theme-key value change are untested, and changed theme values have no naming gate analogous to removed keys. Recommendation: extend `test_breaking_step_gate` fixtures; decide explicitly whether changed values need naming. Slice 23-G.
- **F23-ARCH-04 (P3)** — Test project is bounded but remains a god-project (library + demo + sample + TemplateHost in one assembly); the hard-coded `$(NuGetPackageRoot).../ref/net8.0-windows7.0/` layout assumption survives the `RevitApiVersion` pin (now a single property in the Tests csproj). Recommendation: record the split-or-accept decision with a review date, or execute the split as its own harvest-heavy slice; parameterize or comment the ref-path layout assumption. Slice 23-H (decision; split only on explicit go).
- **F23-ARCH-05 (P3)** — The 45 behavioural snapshot-only types are triaged by kind in `docs/EXECUTED-COVERAGE.md` but still rest on a blanket indirect-coverage claim with no per-type exercising-test pointer. Recommendation: add behaviour smoke name-references gradually (each addition is a pinned-list harvest) or name the exercising golden/demo test per behavioural type in the triage list. Slice 23-H.
- **F23-ARCH-06 (P3)** — SideNavigation's synthesized-name mechanism (22-F) duplicates NavigationRail's (retry loop, applied-names table, descendant finders) despite NavigationRail inheriting from SideNavigation (`src/Crystal.UI/Controls/NavigationRail.cs:17`); the two copies can drift (see also F23-A11Y-03, filed on the SideNavigation copy). Recommendation: hoist the mechanism into the base class with rail-specific naming only. Slice 23-F (internal refactor; snapshot must stay unchanged).
- F23-ARCH-07 (P3) — merged into F23-UXW-02 (§3 UXW): the demo catalogue filter view indexes selection against the unfiltered collection.

### DSGN (7/10) — 0 P1 · 0 P2 · 2 P3

- **F23-DSGN-01 (P3)** — Highlight (77 keys) and HighlightText (24 keys) HC rows still have no exact-key pin (101 keys together), while `docs/A11Y-FOCUS.md` claims the Highlight/HighlightText mappings are pinned; only subset/membership assertions exist in `ThemeTokenParityTests.cs`. Recommendation (XS, tests-only): add `Group("Highlight")` and `Group("HighlightText")` exact sets mirroring the Window/WindowText assertion landed in 22-H. Slice 23-G.
- **F23-DSGN-02 (P3)** — Derived pacing constants escape the motion census (PopupBox 20 ms stagger and +200 ms end offset, DrawerHost 0.25 remaining-ratio floor ×4, ToolTipAssist 0.7 close-scale factor), and the `Metrics.xaml` discipline comment overstates PopupBox behaviour: PopupBox uses `GetReducedAware` (zero-check only), not `Get` (token-wins). Recommendation: extend the census with the three derived patterns as classified entries and correct the Metrics comment. Slice 23-G.

### CMP (8/10) — 0 P1 · 0 P2 · 4 P3

- **F23-CMP-01 (P3)** — `RadioButtonAssist.IndicatorSize`/`DotSize` bind to Width/Height without set-time validators (registrations at `src/Crystal.UI/Controls/RadioButtonAssist.Indicator.cs:16-21`) — the CheckBox family the 22-E validator sweep missed; negative/NaN sets collapse silently instead of rejecting at set time like their siblings. Recommendation: add the same NonNegative/LengthOrAuto validators with the documented-behaviour citation the PATCH gate requires. Slice 23-F (classifier may force MINOR for the new DP segments — see §4).
- **F23-CMP-02 (P3)** — `ScrollBarAssist.ThumbMinLength` is a public attached DP (registration `src/Crystal.UI/Controls/ScrollBarAssist.cs:109-114`, default 24) that nothing consumes: setting it changes nothing observable. Recommendation: either bind it to the thumb's MinHeight in the template or mark it `[Obsolete]` with a removal version and name it under `### Deprecated`. Slice 23-F.
- **F23-CMP-03 (P3)** — Announcement/empty-state queued restores write dependency properties after unload with no generation token or loaded guard (`Banner.CycleTextForAnnouncement` queues a Background restore; the same shape repeats in the empty-state restore paths) — the narrow residue class of F21-ARCH-07/08 in sibling controls. Recommendation: capture a generation/loaded check in the queued restore like the fixed sites. Slice 23-F.
- **F23-CMP-04 (P3)** — `ScrollBarThumbThicknessConverter` lets Infinity/NaN progress fall through to the thumb Width/Height binding (the DPs it reads at `ScrollBarAssist.cs:50-55` carry no validators), so a non-finite set can poison thumb layout instead of clamping. Recommendation: clamp non-finite inputs in the converter (and/or validate the source DPs with F23-CMP-01). Slice 23-F.

### A11Y (7/10) — 0 P1 · 0 P2 · 4 P3

- **F23-A11Y-01 (P3)** — The reduced-motion step and checklist item 13 in `docs/A11Y-FOCUS.md` state the opposite of the PackIcon spin code: the doc says a spinning PackIcon keeps moving, while the library code stops the spin under reduced motion. Recommendation: correct the doc sentences to the code behaviour (code is right; this is a doc-truth fix ahead of the human manual pass). Slice 23-F (docs hunk).
- **F23-A11Y-02 (P3)** — The Link pairs added in 22-F are gated in `tools/contrast_audit.py` as non-text (3:1), not as text (4.5:1): text-`Link` pairs exist only for Background/Card surfaces, so a future Link regression on Popover/Muted/Background.Inset/Sidebar would pass the audit while failing AA text contrast. Recommendation: gate Link as text on the surfaces where it renders link text (or record per-surface text/non-text use explicitly in the audit table). Slice 23-F (audit-tool change; if it surfaces real failures, token fixes may force MINOR — see §4).
- **F23-A11Y-03 (P3)** — The synthesized-name retry bound (25, `SideNavigation.cs:50`, `NavigationRail.cs:37`) is defeated by the per-item reset: in a mixed realized/unrealized pass the bounded retry re-arms forever at Background priority (SideNavigation port from 22-F; NavigationRail pre-existing). Recommendation: bound the retry per pass/cohort instead of per item, or stop re-arming when no item changed state. Slice 23-F.
- **F23-A11Y-04 (P3)** — `DividerAutomationPeer` names an element header by its CLR type name when no explicit header is set, announcing a type name to screen readers instead of a role-appropriate empty/localized name. Recommendation: return an empty or panel-appropriate name for the unnamed case. Slice 23-F.

### QA (7/10) — 0 P1 · 2 P2 · 7 P3

- **F23-QA-01 (P2)** — SetTheme flake budget/reps still not landed (F22-QA-02 carried): sub-budget unchanged at `StartupPerformanceTests.cs:81` (`ThemeSwitchSetThemeBudgetMs = 80`), 3 timed reps (`i < 4` loop, timed when `i > 0`), and it fired again on the 22-H tag attempt (Light->Dark 81.0 ms, tag run 52725617786, sole failure, cleared by empty-commit rerun `d5325af`). Cross-ref F23-PERF-01: the emitted per-rep values reach only the ephemeral artifact and are never transcribed, so the published record cannot see the tail that decides the budget. Recommendation (M): raise timed reps 3→5 (keep the discarded settle rep), set the sub-budget from the recorded distribution (~100 ms), and transcribe the reps through the recorder/bump sync so PERF.md shows the tail. Slice 23-B (PERF re-record after landing).
- **F23-QA-02 (P2)** — The shell golden reads and writes the real demo settings file: `DemoShellGoldenTests` applies its variant theme *before* constructing `MainWindowViewModel` (`VisualTestHost.UseTheme(variant)` then `new MainWindowViewModel(services)`), so a saved dark theme or saved page index on any non-fresh machine overrides the test's variant and Home-page assumption; the 22-H first-run-open drawer and the pre-Show close added a second settings-dependent path (cross-ref F23-UXW-03). Recommendation (S–M): isolate the settings path for shell tests (temp LocalAppData seam), re-apply the variant and force `SelectedItem = DemoItems[0]` after construction, and assert the selected item. Slice 23-C.
- F23-QA-03 (P3) — merged into F23-PM-02 (§3 PM): the flaky expiry bulk cliff at 2.3.0 and the gates parser not checking shape/expiry.
- **F23-QA-04 (P3)** — `tools/harvest_ci.py` covers names + snapshot only; the actual 22-H harvest still needed manual golden/docs/PERF steps and three follow-up commits (docs/1.png parity sync, drawer determinism, Light re-baseline). Recommendation (M): extend the tool in slices (`--copy-goldens` from `actual-goldens` to `VisualBaselines` incl. the docs-parity copies, fail when `--write-names` has no Logic TRX, nonzero exit on pin diff). Slice 23-C.
- **F23-QA-05 (P3)** — `StaRunner.RunWithTimeout` landed in 22-G but has zero adoption (349 unbounded `Run(` sites remain), and its own timeout test parks the shared STA thread for 2 s. Recommendation (M): adopt at the golden-harness choke points first via a shared `RunVisual(action)` helper defaulting to a 30 s timeout, keeping bare `Run(` for the rest. Slice 23-C.
- **F23-QA-06 (P3)** — The theme-restore inventory (`VisualThemeRestoreInventoryTests`) checks for `finally` and `SetTheme(initial)` anywhere in the file, not a restore *inside* a finally block, so a decoy finally passes. Recommendation (S): brace-tracked finally-block containment over the existing comment/string stripper. Slice 23-C.
- F23-QA-07 (P3) — merged into F23-DOCS-03 (§3 DOCS): RELEASE.md plural-leg prose in six places.
- **F23-QA-08 (P3)** — The shell test leaks a demo `Generic.xaml` merged dictionary into the shared STA `Application` on every invocation (`DemoShellGoldenTests` adds it with no existence check and no removal), so test order can leak demo resources into later facts on the same STA thread. Recommendation (XS): add once behind a Source-match guard or remove in the existing finally next to `SetTheme(initial)`. Slice 23-C.
- **F23-QA-09 (P3)** — Dead net8 `low`-leg example (`low<TAB>net8<TAB>class` comment and the three-field leg branch in the Test gates step) and stale multi-leg floor-history comments remain in `ci.yml` after the single-leg collapse. Recommendation (XS): retitle the example to net10, compress the floor history to the current 63.0 ratchet line, delete or explicitly keep the leg-column branch as the net10 form. Slice 23-C (ci.yml comments/parser).

### PERF (7/10) — 0 P1 · 2 P2 · 4 P3

- F23-PERF-01 (P2) — merged into F23-QA-01 (§3 QA): SetTheme reps are emitted to the ephemeral artifact but never transcribed, so the published record still cannot see the tail the 80 ms sub-budget keeps failing on (81.2 ms in 22-F, 81.0 ms on the 22-H tag attempt run 52725617786).
- **F23-PERF-02 (P2)** — Fresh-process cold-start probe still absent (F22-PERF-05 core carried): every headline number in `docs/PERF.md:3` remains a warm-process minimum ("a fresh-process first window … is not measured yet"), and no `Process.Start` exists in `StartupPerformanceTests.cs` — the Revit first-window cost (first icons + first theme + first show) is still unmeasured. Recommendation: add the spawned-process probe as its own CI step design + calibration slice (the 22-C recorded residual), keeping the warm minima as the regression budgets. Slice 23-C.
- **F23-PERF-03 (P3)** — The 144-DPI segment is the one recorder segment with no count assert in either the recorder or the bump gate: a duplicate segment there would compound silently where the spread/warm/first-ever segments are count-asserted. Recommendation: add the 144-DPI segment to both count-assert sets. Slice 23-B.
- **F23-PERF-04 (P3)** — Coverage floor margin is 4.1 points (recorded 67.06 vs floor 63.0) against the 5-point guard: 0.9 pt of slack before a forced floor ratchet at the next re-record, separate from the 4.1 pts of headroom before breach. Recommendation: decide the ratchet rule explicitly at the next re-record (ratchet to recording−5 rounded, or accept the guard forcing it) instead of discovering it mid-harvest. Slice 23-B (decision recorded with the re-record).
- **F23-PERF-05 (P3)** — Sub-millisecond timings still print at 1 dp: a "3750.0×" headroom is a rounding artefact carrying four significant figures of false precision (allocations got 2 dp in 22-C; timings did not). Recommendation: format sub-1 ms values at 2 dp like allocations. Slice 23-B.
- **F23-PERF-06 (P3)** — Large-shape reps use asymmetric methodologies in one breath: the switch rep times SetTheme-only (93.8 ms in the 22-H recording, already over the 80 ms sub-budget) while the show rep includes layout+render (193.1 ms), single reps each, with no scope labels in `docs/PERF.md`. Recommendation: label the scopes in the table segment text (already partially done in 22-C) and take minima of 3 for the large-shape reps or mark them single-shot explicitly. Slice 23-B.

### I18N (8/10) — 0 P1 · 0 P2 · 2 P3

- **F23-I18N-01 (P3)** — The publish verifier (`tools/verify_release_assets.py`) still checks only the lib folder, not the 20 satellite entries the library package carries: a dropped satellite assembly would pass the publish gate. Recommendation: assert the satellite entry set next to the lib-TFM assert, with a dropped-satellite fixture case. Slice 23-G.
- F23-I18N-02 (P3) — merged into F23-DOCS-01 (§3 DOCS): localized READMEs lack the English headline target sentence and the token pin does not cover it.

### UXW (7/10) — 0 P1 · 2 P2 · 6 P3

- **F23-UXW-01 (P2)** — Sample preview tail still teaches the invented 47-clash universe: `samples/CrystalClashRevitDemo/preview/02-results.html:19-20,56` ("exports the 47 rows", "Showing 7 of 47") and the `screenshots.html` caption, against the computed 7-clash universe the live windows use; the 22-B pin catches the old phrasings it knew, not these or the index page. Recommendation (S): fix the three phrasings to the 7-row truth, rewrite the caption from the computed universe, regenerate the four screenshot PNGs, and extend the truthfulness pin to the preview tail + index page. Slice 23-D (golden/screenshot harvest).
- **F23-UXW-02 (P2)** — Drawer filter: the Home row is blank and unfilterable, and filtered selection semantics are inconsistent by construction. Evidence: `CreatePage<HomeView>("Home")` passes no title (`MainWindowViewModel.cs:30`), `DemoItem.Title` is that null (`Models/DemoItem.cs:20`), the drawer renders `DisplayMemberPath="Title"` (blank Home row), and the filter predicate (`MainWindowViewModel.cs:38`) filters null-title items out on any non-empty filter text; the ListView also binds both `SelectedIndex` (against the unfiltered collection, F23-ARCH-07) and `SelectedItem`, so filtering desynchronizes the two. Recommendation (M): give Home a title (or fall back to `Name`), drop the `SelectedIndex` binding keeping `SelectedItem` only (the VM already derives the underlying index). Slice 23-D (shell/Home golden harvest).
- F23-UXW-03 (P3) — merged into F23-QA-02 (§3 QA): first-run detection races the constructor's own settings writes.
- **F23-UXW-04 (P3)** — Home "Browse all components" button silently no-ops outside the MainWindow shell: the handler is a two-link visual-tree chain (`Window.GetWindow(this) is MainWindow` + `FindName("MenuToggleButton")`) with no fallback or feedback (`HomeView.xaml.cs` handler from 22-H). Recommendation (XS–S): drive the drawer from the view model (routed command or DataContext cast) with visible feedback when unavailable. Slice 23-D.
- **F23-UXW-05 (P3)** — Menu demo: "Exit" still displays `Alt+F4` and Edit's delete item displays `Del` (`MenuView.xaml:67-68,89-90`) with no demo keyboard binding and outside the in-code display-gesture exemption that covers the context-menu items — the same dead-advertisement shape F22-UXW-05 removed for Ctrl+E/Ctrl+Y. Recommendation (XS): bind Del to the same echo as its click, and drop or annotate the Alt+F4 text as an OS gesture. Slice 23-D.
- **F23-UXW-06 (P3)** — XamlDisplay copy feedback permanently overwrites the owner's ToolTip (failure sets it, success nulls it, neither saves/restores the original — `XamlDisplayEx.cs` feedback helpers from 22-G/H), and the routed-string success path remains silent. Recommendation (S): save the owner's ToolTip in the existing attached-property slot and restore it on reset/unload; raise the same copied feedback on routed-string success. Slice 23-D.
- **F23-UXW-07 (P3)** — The screenshot-parity guard (`ReadmeScreenshotParityTests`) hardcodes its six `(docs/N.png, baseline)` mappings instead of enumerating `docs/*.png` and README image tags, so a seventh screenshot can land unguarded (the list is complete at HEAD — this is a guard-shape finding, exercised in 22-H when `docs/1.png` drifted). Recommendation (XS): additionally assert the numeric `docs/*.png` set and the README `<img>` set both equal the pairs' Doc set. Slice 23-D.
- **F23-UXW-08 (P3)** — Home hero copies the currently-unpublished NuGet install command (`dotnet add package BIMSoftwareDev.Crystal.UI`) with no caveat on the page, while README/UPSTREAM carry the not-on-nuget.org warning. Recommendation (XS): add one caption line under the hero buttons (delete it in the same commit that flips the README warning at first publish). Slice 23-D.

### DOCS (7/10) — 0 P1 · 2 P2 · 4 P3

- **F23-DOCS-01 (P2)** — Localized READMEs' About paragraph (and every screenshot alt) still claims the retired platforms in present tense in all 11 satellites (e.g. `README.de.md:61` "sowohl auf dem klassischen .NET Framework 4.8 als auch auf .NET 8 und .NET 10 ausgelegt"; likewise ru/ja and the rest) — the 22-B headline sweep fixed the English headline/badges and the requirements sections, not the satellites' About paragraphs or alts. Cross-refs: F23-UP-01 (same sentences from the upstream chair), F23-I18N-02 (satellites also lack the English headline target sentence entirely, and the README token pin does not cover that sentence). Recommendation (S): rewrite the About paragraph + alts in all 11 satellites to the single-net10 truth (through the existing README-sync path), add the missing headline target sentence, regenerate the NuGet README, extend the pin to cover About/headline in satellites. Slice 23-E.
- **F23-DOCS-02 (P2)** — `CONTRIBUTING.md` still instructs the retired three-target build ("the same SDK builds all three targets", `:15`) and a failing demo command (`-f net8.0-windows`, `:21`), plus slice-commit CHANGELOG-note instructions from the pre-gate era. Cross-ref F23-PM-03 (same file from the governance chair). Recommendation (S): rewrite the build/run sections to the single-net10 truth and the current release cycle. Slice 23-E.
- **F23-DOCS-03 (P3)** — RELEASE.md harvest prose still speaks multi-leg in the harvest/coverage paths (`docs/RELEASE.md:89-90` "each artifact's `coverage-<leg>.xml`"-style plural-leg wording, six places per F23-QA-07; cross-refs F23-QA-07, F23-PM-05 — the F22-QA-03 remainder, now narrowed to wording). Recommendation (XS): one singular-leg wording pass over the harvest section. Slice 23-E.
- F23-DOCS-04 (P3) — merged into F23-UP-02 (§3 UP): the printed divergence count is already stale at HEAD.
- **F23-DOCS-05 (P3)** — `SECURITY.md:25` reporting line still asks for the target framework as "`net48` / `net8.0-windows` / …" against the supported surface (2.x is net10.0-windows only; pre-2.0 TFMs belong only to final-1.x reports). Recommendation (S): qualify the line (`net10.0-windows`; pre-2.0 TFMs only for final-1.x reports until 2027-03-29). Slice 23-E.
- **F23-DOCS-06 (P3)** — The UK-spelling gate misses the plural: `templates/crystal-revit-plugin/README.md:87` "Two behaviours are deliberate" passes `tools/bump_version.py` because the regex covers singular stems only and the template README is outside the gate's file set. Recommendation (S): fix the plural to "behaviors", widen the regex to the plural stem, and include the template README in the gated set. Slice 23-E.

### CON (7/10) — 0 P1 · 0 P2 · 4 P3

- **F23-CON-01 (P3)** — Present-tense `plain-net8.0`/`net48` comments survive in LogicTests/LogicCore, TemplatePane, StartupPerformance, RepoPaths and shipped XAML — the 22-H sweep (F22-CON-03) fixed every site it named but missed this second cluster (executable truth is plain/single net10.0 for both logic projects). Recommendation (S): one comment-only sweep commit. Slice 23-G.
- **F23-CON-02 (P3)** — The `windows-latest` floating alias still names the CI runners in PERF/test comments (9 hits in tests/docs/PERF) while every workflow pins `windows-2025`. Recommendation (S): replace with `windows-2025` at those sites (the PERF recording-provenance sentence may keep one deliberate gloss). Slice 23-G.
- **F23-CON-03 (P3)** — The fixed SBOM diagnostics (`ci.yml:1396,1398`, corrected in 22-H) and the verifier's OPS-09 `dependsOn` asserts have no offline mutation pin: `tools/test_workflow_bindings.py` contains no SBOM-message substring assert, and no fixture drops a `dependsOn` edge. Cross-ref F23-OPS-04 (same gap from the OPS chair). Recommendation (S): two mutation cases mirroring the dropped-Nice3point case plus one substring pin per SBOM message. Slice 23-G.
- **F23-CON-04 (P3)** — `harvest_ci.find_snapshot_actual`'s generic fallback (first sorted `PublicApi.snapshot.actual-*.txt`) contradicts its own net10-only contract and is untested in the sole-stale-leg case. Recommendation (S): delete the fallback (net10 actual only, plus a sole-`actual-net8` → None test) or document and pin the ergonomic fallback explicitly. Slice 23-G (with 23-C harvest tooling if bundled).

### PM (7/10) — 1 P1 · 2 P2 · 3 P3

- **F23-PM-01 (P1)** — The round-22 supersession scope is exhausted: the 2026-12-29 owner instruction covered completing round 22, and `docs/RELEASE.md:259` itself records that "the pause otherwise stands: no further MINOR train ships until the first publish or a fresh dated owner decision". Round 22 is complete (2.2.0 = train #29 consumed), so by the record's own terms the PATCH-only pause resumes at 2.3.0 — but `tools/bump_version.py --check` enforces neither the pause (no pause logic exists; grep finds only the counter/fact messages) nor the decision-not-deferral content rule ("a trigger-review line records a decision, not a deferral", RELEASE.md:257), so train #30 could ship on stamp form alone exactly as #13–#27 did. Main-agent re-verified: stamp-30 fixture exists in `tools/test_bump_version.py:814`, no pause enforcement in the checker. Recommendation: before any 2.3.0 train, either land the first publish (resets the count) or record a fresh dated owner decision for 2.3.0 in RELEASE.md, and mechanize what is mechanizable (pause-aware MINOR refusal without a dated decision line for the train; decision-content shape beyond boilerplate phrases). Slice 23-A (decision is human-owned — see §4 human items).
- **F23-PM-02 (P2)** — All 23 flaky allowlist rows expire at 2.3.0 (`.github/coverage-allowlist.txt:31-53`), but the RELEASE.md checklist never mentions the renewal decision: at the next MINOR, `--check` fails per row unless every row is deliberately renewed (staggered or evidence-dated), and the gates parser itself never checks shape/expiry (cross-ref F23-QA-03). Recommendation (S): record the renewal decision in the RELEASE checklist now (per-class-group stagger or observing-run-id dating), renew deliberately at the 2.3.0 train, and make the gates parser require the 3-field shape. Slice 23-A (decision) with the parser half in 23-C.
- F23-PM-03 (P2) — merged into F23-DOCS-02 (§3 DOCS): CONTRIBUTING.md pre-2.0 instructions.
- F23-PM-04 (P3) — merged into F23-UP-02 (§3 UP): first-publish record provenance stale (recheck date and 755 count).
- F23-PM-05 (P3) — merged into F23-DOCS-03 (§3 DOCS): RELEASE.md multi-leg prose remains.
- **F23-PM-06 (P3)** — The new record gates (analyzer phrase, PATCH-justification citation, summary format) are phrase-exact and current-train-only, so a paraphrased PATCH justification bypass remains formally open (none observed in 22-G/H/I trains). Recommendation: keep phrase-exactness deliberate but extend the justification check to require the documented-behaviour citation in any PATCH section carrying set-time-rejection/throw wording regardless of phrasing. Slice 23-A (checker wording) or 23-H.

### OPS (8/10) — 0 P1 · 1 P2 · 4 P3

- **F23-OPS-01 (P2)** — Carryover: the first real nuget.org publish still has never been exercised (re-forgiveness #29, stamp line `docs/RELEASE.md:225`); both package ids still answer 404 on the flat-container (live probe 2026-12-30), and the forgiven arm is unchanged and fail-closed (missing key records `reason=missing-key`, manual path repaired in 22-A/22-H but never run against the registry). Owner-held, unchanged in substance since round 21. Recommendation: create the scoped key, unset `ALLOW_UNPUBLISHED_RELEASE` the same day, dispatch Publish for the newest release, confirm liveness probes, land the `published` stamp. Human item H1 (§4), rides slice 23-A's governance decision.
- **F23-OPS-02 (P3)** — The verifier's lib pin is unconditional (`tools/verify_release_assets.py:118` asserts exactly `['net10.0-windows7.0']` for every version), so the documented pre-2.0 manual-publish floor (>= v1.3.7 in `publish.yml`) now fails verification by construction; the success fixture even labels itself `VERSION = '1.35.0'` while building the single-leg shape. Recommendation (S): make the pin version-aware (`<2.0.0` triple, `>=2.0.0` single) or raise the floor honestly to >= v2.0.0 in both comments and relabel the fixture. Slice 23-G.
- **F23-OPS-03 (P3)** — The snapshot-actuals guard block (`ci.yml:622-634`, the 22-G replacement for the deleted cross-check) is still unreachable in the run shape that produces an actual: it fails closed on >=1 suffixed actual, but `gates` needs `[test]` with no `if: always()` (F22-OPS-05 residual in new form). Recommendation (S): delete the block keeping a two-line single-leg-truth comment, or add `if: always()` only with a broader always-run gates design. Slice 23-G.
- F23-OPS-04 (P3) — merged into F23-CON-03 (§3 CON): bindings tests leave SBOM/verifier message literals and dependsOn attenuation unpinned.
- **F23-OPS-05 (P3)** — Tested legs float the SDK (`dotnet-version: 10.0.x` in build/test/smoke/logic) while shipped legs pin via `global-json-file` (`global.json` 10.0.100/latestFeature): evidence/provenance SDK divergence inside the 10.0 band. Recommendation (S): switch the tested legs to `global-json-file` (keeping cache where present) or record the floating choice per site in the acceptance-comment style. Slice 23-G.

### UP (8/10) — 0 P1 · 0 P2 · 3 P3

- F23-UP-01 (P3) — merged into F23-DOCS-01 (§3 DOCS): satellite README About paragraphs still advertise .NET Framework 4.8 / .NET 8 present-tense (residual of F22-UP-02).
- **F23-UP-02 (P3)** — The printed divergence in `docs/UPSTREAM.md:10-11,25` (755 commits / 931 files / +119,117/-33,603 at the 22-I recount anchor `4791c1b`) is already stale at HEAD `6660b86` by +3 commits / +1 file / +26 lines (measured 758 / 932 / +119,143), and the doc prints no anchor sha in-file, so the next maintainer cannot tell staleness from error. Cross-refs F23-DOCS-04, F23-PM-04 (the same count and the first-publish recheck date from the docs/governance chairs). Recommendation (S): reprint the counts with the anchor sha in the same sentence ("counted at `<sha>`") and align the disclosure-bullet date with the file's own Last-checked line. Slice 23-E.
- **F23-UP-03 (P3)** — Record nits: the round-22 journal §5 22-I entry states the recount's deleted count as 40; two recount methods at the same anchor give 50 (`git diff --name-status` census and `--diff-filter=D`) — corrected here as errata (see §2), the shipped journal text is not rewritten. The first-publish disclosure bullet's inner recheck date also lags the file's own Last-checked date by two days. Recommendation: fold both into the F23-UP-02 documentation pass. Slice 23-E.

## 4. Slice plan for round 23

Version levels are per `tools/bump_version.py` classification against the
previous tag plus `docs/SEMVER.md`: additions (public API, theme keys/values)
force MINOR, removals force MAJOR, everything below is expected PATCH unless
noted. No MAJOR is expected or planned in round 23 (no removals; the
F23-CMP-02 obsolete-then-remove path is a future-MAJOR decision, not this
round's). Any slice whose classifier run demands MINOR must ride the 2.3.0
MINOR train, which itself is gated on slice 23-A's governance decision (and
the flaky renewal, F23-PM-02) landing first.

- **23-A Governance for the next MINOR (PATCH, docs/tools)** — F23-PM-01 (P1), F23-PM-02 (decision half), F23-PM-06: record the 2.3.0 publish-or-pause decision mechanism in `docs/RELEASE.md` (the round-22 supersession is exhausted; a fresh dated owner decision or the first publish must precede any MINOR train), mechanize what the checker can (MINOR without a dated decision line for its train fails; decision-content shape beyond boilerplate), and record the flaky-renewal decision procedure (stagger by class group or observing-run-id dating) before the 2.3.0 cliff. Human dependency H3 below.
- **23-B PERF tail visibility + SetTheme budget (PATCH, tests/tools/docs)** — F23-QA-01/F23-PERF-01 (canonical), F23-PERF-03, F23-PERF-04, F23-PERF-05, F23-PERF-06: timed reps 3→5 keeping the settle rep, sub-budget recalibrated from the recorded distribution, per-rep transcription through recorder + bump sync (incl. the 144-DPI segment count assert), sub-ms 2-dp formatting, large-shape scope labels/minima, and the floor-margin decision recorded at re-record. Dependency: PERF re-record from a green-Test run after landing; no golden harvest expected.
- **23-C QA machinery hardening (PATCH, tests/tools/ci)** — F23-QA-02 (canonical, incl. F23-UXW-03 settings-race facet), F23-QA-04, F23-QA-05, F23-QA-06, F23-QA-08, F23-QA-09, F23-PM-02 (gates-parser half): shell settings isolation + post-construction variant/selection forcing with asserts, `Generic.xaml` leak guard/removal, `RunWithTimeout` adoption at visual-harness choke points, brace-tracked finally inventory, harvest tool golden-copy/fail-closed extensions, gates parser 3-field shape + dead net8 leg cleanup. Dependencies: pinned-total harvest if facts are added/renamed; land before 23-E golden work so shell harvests run settings-isolated.
- **23-D Fresh-process cold-start probe (PATCH, tests/ci/tools)** — F23-PERF-02: spawned-process first-icons + first-theme + first-show measurement as its own CI step design with calibration, recorder segment (count-asserted from day one, per F23-PERF-03's lesson), PERF.md caveat updated to the measured scope. Dependency: PERF re-record after landing; budget design is the long pole (new step, not a recalibration).
- **23-E Demo and sample truth (PATCH, demo/docs)** — F23-UXW-01, F23-UXW-02 (canonical, incl. F23-ARCH-07), F23-UXW-04, F23-UXW-05, F23-UXW-06, F23-UXW-07, F23-UXW-08: 47-clash preview tail corrected to the computed 7 with screenshots regenerated and the pin extended; Home title/filter/selection semantics fixed; Browse-button VM-driven drawer with feedback; Del binding + Alt+F4 annotation; ToolTip save/restore; screenshot-parity enumeration; Home NuGet caveat caption. Dependencies: golden harvest (Home/shell/sample previews) + `docs/1.png` parity sync; land after 23-C.
- **23-F Docs present-tense completion (PATCH, docs)** — F23-DOCS-01 (canonical, incl. F23-UP-01, F23-I18N-02), F23-DOCS-02 (canonical, incl. F23-PM-03), F23-DOCS-03 (canonical, incl. F23-QA-07, F23-PM-05), F23-DOCS-05, F23-DOCS-06, F23-UP-02 (canonical, incl. F23-DOCS-04, F23-PM-04), F23-UP-03: satellite About/alts/headline sweep through the README-sync path + NuGet README regeneration, CONTRIBUTING rewrite, RELEASE.md singular-leg pass, SECURITY.md TFM line, UK-plural gate widening, UPSTREAM.md recount with anchor sha printed in-file and disclosure dates aligned.
- **23-G Library small guards (PATCH expected — classifier-verified per item, demo/library)** — F23-CMP-01, F23-CMP-02, F23-CMP-03, F23-CMP-04, F23-A11Y-01 (doc hunk), F23-A11Y-02, F23-A11Y-03, F23-A11Y-04, F23-ARCH-06: RadioButtonAssist validators (documented-behaviour citation per the PM-03 gate), ThumbMinLength consume-or-obsolete decision, announcement-restore unload guards, converter non-finite clamp, Link text gating in the contrast audit, synthesized-name retry bound fix, Divider peer naming, SideNavigation/NavigationRail mechanism dedupe. Version risk: new `[dp:]` validate segments or an `[Obsolete]` transition trip the labeling gate to MINOR — any such item rides the 2.3.0 train after 23-A instead of shipping PATCH; token changes from F23-A11Y-02 findings would likewise force MINOR. Dependencies: snapshot/golden harvest if segments move; PERF re-record (library sources change).
- **23-H Pins and consistency (PATCH, tests/tools/ci)** — F23-DSGN-01, F23-DSGN-02, F23-ARCH-03, F23-CON-01, F23-CON-02, F23-CON-03 (canonical, incl. F23-OPS-04), F23-CON-04, F23-I18N-01, F23-OPS-02, F23-OPS-03, F23-OPS-05: Highlight/HighlightText exact groups, derived-pacing census patterns + Metrics correction, step-gate fixture paths and theme-value naming decision, plain-net10/windows-2025 comment sweeps, SBOM/verifier mutation pins, harvest fallback decision, verifier satellite + version-aware lib-pin decisions (bundle the F23-OPS-02/F23-I18N-01 verifier choices together), unreachable snapshot-block removal, SDK pinning alignment or recorded floating acceptance per leg.
- **23-I Architecture consolidation (PATCH, docs/tools/tests; deferrable)** — F23-ARCH-01, F23-ARCH-02, F23-ARCH-04 (decision), F23-ARCH-05: further `check()` phase extractions behind the classifier suite, lambda-pin revisit trigger tied to SDK bumps, the god-project split-or-accept decision record (executing the split is a separate harvest-heavy slice on explicit go), and gradual behavioural smoke name-references for the 45 triaged types (each batch is a pinned-total harvest).

Human-owned items (not slices):

- **H1 — First nuget.org publish** (F23-OPS-01): provision scoped `NUGET_API_KEY`, unset `ALLOW_UNPUBLISHED_RELEASE` the same day, dispatch Publish for the newest release, confirm liveness probes, land the `published` stamp (resets the re-forgiveness counter and satisfies slice 23-A's alternative path).
- **H2 — Manual Windows accessibility pass** (F23-A11Y-01 doc correction lands in 23-G): run the 14-item checklist in `docs/A11Y-FOCUS.md` steps 1–6 on real Windows and record the log row; code-side scope is already the checklist.
- **H3 — Fresh dated owner decision for the 2.3.0 train** (F23-PM-01): publish (H1) or a dated superseding decision recorded in `docs/RELEASE.md` before any MINOR ships; slice 23-A mechanizes the form, the decision itself is the owner's.

## 5. Ship log

- **23-A Governance for the next MINOR** — shipped 2026-12-30 as PATCH 2.2.4: slice `67e39d3` (dated pause-decision gate `_pause_decision_ok` + wiring for re-forgiven MINOR trains from 2.3.0, classifier fixture decision line, suite 97 -> 98, F23-PM-01; flaky-renewal staging in RELEASE.md step 3, F23-PM-02 decision half; PATCH justification stems throw/reject/set-time, F23-PM-06), Release `7f92326`, tag `v2.2.4` at `7f92326` (tag run 52780823215 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); slice CI 52779474786 and release CI 52780119760 FULL green. The decision itself remains the owner's at train time (H3): this slice records and enforces the dated artifact, not its outcome.
- **23-B PERF tail visibility + SetTheme budget** — shipped 2026-12-30 as PATCH 2.2.5: slice `d1b0dcf` (timed reps 3 -> 5 keeping the settle rep, SetTheme sub-budget 80 -> 100 ms from the observed 81-85 ms firing distribution, F23-QA-01; recorder transcribes all SetTheme and pumped reps into PERF.md with count asserts in recorder and bump gate, F23-PERF-01; 144-DPI segment count-asserted, F23-PERF-03; sub-millisecond timings at 2 dp, F23-PERF-05; large-shape switch/show min-of-3 with scope labels, F23-PERF-06; classifier suite stays 98), PERF re-record `ca8d0ab` from slice CI run 52783479524 (coverage 67.06 raw / 67.1 quoted; floor ratcheted 63.0 -> 64.0 % in ci.yml and PERF.md together, F23-PERF-04), Release `cd75fb5`, tag `v2.2.5` at `cd75fb5` (tag run 52786122255 FULL, exactly 4 assets, SBOM spot-checked); slice CI 52783479524 (Test green, Build red on currency/counts before the re-record), PERF CI 52784466253 and release CI 52785431552 FULL green.
- **23-C QA machinery hardening** — shipped 2026-12-30 as PATCH 2.2.6: slice `2cb847e` + fix `3fafd0e` (shell settings isolation via internal temp-path seam, post-construction variant re-apply + unconditional Home force with assert, VM ThemeChanged detach on unload, F23-QA-02; Generic.xaml taken back out after shell facts, F23-QA-08 (fix moves its add after the re-apply because UseTheme clears merged dictionaries and HomeView needs XamlDisplay.Font.Mono); RunVisual 30-second timeout at the visual choke points + 300 ms/50 ms self-test, F23-QA-05; brace-tracked finally theme-restore inventory with synthetic negatives, LogicTests 92 -> 95, F23-QA-06; harvest `--copy-goldens` + README parity sync, fail-closed `--write-names` without a Logic TRX, exit 2 on pin diffs in check mode, net10-only snapshot finder, F23-QA-04 (tests 8 -> 12); gates exact allowlist row shapes + compressed floor history, F23-QA-09/F23-PM-02 parser half), PERF re-record `7537786` from run 52789315894 at `3fafd0e` (coverage 67.06 raw / 67.1 quoted, floor stays 64.0 %, recorder counts-sentence regex fix), Release `8545d3b`, tag `v2.2.6` at `8545d3b` (tag run 52791774757 FULL, exactly 4 assets, SBOM spot-checked); slice CI 52788657723 (both shell facts XamlParseException, 820/822), fix CI 52789315894 (Test green, Build red on currency), PERF CI 52790111680 and release CI 52791076703 FULL green.
- **23-D Fresh-process cold-start probe** — shipped 2026-12-30 as PATCH 2.2.7: slice `f9f8329` + lock `b59bb44` + fix `6d2837b` (new Crystal.UI.FreshProbe scenario exe timing first icons + first theme build + first show in a cold spawned process, FreshProcessProbeTests report-only smoke bounds with startup-perf fresh-process summary; recorder segment + bump count + double-apply fixture count-asserted from day one; PERF.md warm-process caveat updated to the measured scope; net10 tests 822 -> 823 pin + ci literal + gate-total test literal; fix times the cold CrystalTheme build instead of SetTheme(Light) which measured 2.5 ms in run 52794334118 and hid the build in the total), PERF re-record `834f70b` from run 52795111180 at `6d2837b` (fresh icons 236.4 ms, theme 554.0 ms, show 450.5 ms, total 1298.8 ms; coverage 67.09 raw / 67.1 quoted, floor stays 64.0 %), Release `fbc1f90`, tag `v2.2.7` at `fbc1f90` (tag run 52797458170 FULL, exactly 4 assets, SBOM spot-checked); slice CI 52794334118 and fix CI 52795111180 (Test green, Build/parse red before the re-record), PERF CI 52795836303 and release CI 52796780440 FULL green.
- **23-E Demo and sample truth** — pending
- **23-F Docs present-tense completion** — pending
- **23-G Library small guards** — pending
- **23-H Pins and consistency** — pending
- **23-I Architecture consolidation** — pending
