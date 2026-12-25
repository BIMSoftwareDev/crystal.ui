# Crystal.UI — audit row 12

Full re-audit of the fork at `1e2796c` (post-1.19.0) by the same thirteen roles as rounds 6–11,
performed read-only against the working papers in the auditors' `/tmp/audit12/F12-<ROLE>.md`
(155 findings, counted from the reports' headings; per-role severity counts cross-checked
against heading totals). Round 11's slices 11-A…11-D shipped as 1.15.0–1.18.0 in between, and
the post-round testing pass (plain-net8.0 LogicTests track, net10 template default, template
ViewModel tests on the net10 leg, raised coverage floors, parallel CI) shipped on `develop`
after 1.19.0 and is included in audit scope.

## 0. Summary

Totals: **P0 0 · P1 17 · P2 64 · P3 74 = 155 findings**. Average score **6.54 → 6.77**
(85 → 88 points). No P0: the round-11 P0 (inverted finite check) is verified fixed and
test-covered, and CON recovered 3 → 6. The remaining P1s concentrate in five places: the
template's phase-2 concurrency paths (CON-01…04), the navigation funnel's unfinished edges
(CMP-01/02, A11Y-01/02), DialogHost cancellation semantics (CMP-03), measurement governance
after the CI parallelization (PERF-01/02, DOCS-01/02 — the PERF table and RELEASE checklist
still describe the sequential shape), and release governance (PM-01 forgiven-gate breach,
PM-02 the 1.18.0 dead-token removal in a MINOR). QA-01 (xUnit-truncated names in the per-name
gate) and UXW-01 (demo severity axis still Warning/Info) close out the P1 list.

| Role | Round 11 | Round 12 | Δ |
| --- | ---: | ---: | ---: |
| Architecture / code quality (ARCH) | 7 | 8 | +1 |
| Design system (DSGN) | 7 | 8 | +1 |
| Components (CMP) | 5 | 5 | +0 |
| Accessibility (A11Y) | 7 | 7 | +0 |
| QA / regression protection (QA) | 7 | 8 | +1 |
| Performance (PERF) | 6 | 5 | -1 |
| Localization / i18n (I18N) | 8 | 8 | +0 |
| Content design / UX writing (UXW) | 7 | 7 | +0 |
| Docs / DX (DOCS) | 7 | 6 | -1 |
| Consumer (Revit plugin dev) (CON) | 3 | 6 | +3 |
| Product manager (PM) | 5 | 5 | +0 |
| DevOps / release / supply chain (OPS) | 8 | 8 | +0 |
| Upstream / OSS maintainer (UP) | 8 | 7 | -1 |

P1 register (one line each; full text in §3):

- **F12-CMP-01** — NavigationRail never tracks items, so direct `IsSelected` writes are not reconciled
- **F12-CMP-02** — The async WillSelect latch only covers the toggle path; the command path still races (F11-CMP-02 residual)
- **F12-CMP-03** — DialogHost cancellation returns `null` instead of cancelling the Show task
- **F12-A11Y-01** — Rail name synthesis still misses documented icon shapes, produces meaningless/literal names, and permanently mutates `Label`
- **F12-A11Y-02** — Funnel serializes final outcomes but exposes a wrong Toggle state during the async veto, strands overwritten latched toggles, and the command path ...
- **F12-QA-01** — Pinned test names are xUnit-truncated display names: renames beyond the cut are invisible to the name gate
- **F12-PERF-01** — PERF table was recorded under the sequential CI shape; HEAD parallelized CI and never re-recorded
- **F12-PERF-02** — The PERF currency guard covers only library sources; the measurement system itself is unguarded, and the coverage paragraph is already stale
- **F12-UXW-01** — Demo clash-rules showcase still uses Warning/Info severities; the unified vocabulary is only unified in sample+template (new, demo scope)
- **F12-DOCS-01** — RELEASE.md steps 6–7 fetch from a dead artifact and cannot execute in written order after the CI parallelization
- **F12-DOCS-02** — PERF.md coverage paragraph conflates the pre-denominator recording run with the new floors; net10 headroom is overstated
- **F12-CON-01** — Duplicate phase-2 entry aborts the *running* search (reentrancy guard defeats itself)
- **F12-CON-02** — Queued snapshot is taken from live fields at handler Execute time; click-time validation is bypassed (TOCTOU)
- **F12-CON-03** — Cancel/teardown after compute finishes does not stop `Apply`: results window resurrects after pane close
- **F12-CON-04** — Fault paths in `ExecuteSearchAsync` still touch UI-bound state off-thread; dispatcher-null abort can be silent
- **F12-PM-01** — The forgiven-gate rolling rule was breached by its own next two releases; the train did not pause and nothing was published
- **F12-PM-02** — 1.18.0 removed six public theme keys and their `CrystalThemeKeys` constants in a MINOR, deleting aliases that promised "Removal in 2.0", with no Br...

## 1. Inventory (facts at `1e2796c`)

- Version 1.19.0 (release commit `1ec5e64` on `main`, tag run 51665960388); `develop` is 6
  commits ahead carrying the unreleased post-1.19.0 testing pass; test totals 439/388/382
  (net8/net10/net48) gated in ci.yml with pinned per-name lists (`.github/test-names/`), plus
  35 plain-net8.0 `Crystal.UI.LogicTests` cases outside the gate; coverage floors
  55.5/50.0/50.5 %, recorded 56.3/50.3/51.0 (PERF recording run 51594948036 at `03d70ee`);
  21 UI languages (672 resx values, no missing/extra keys); 13 READMEs (12 + generated nuget
  README); schemes Light/Dark/HighContrast with 223 `Crystal.Brush.*` keys per scheme file,
  all parsed by the contrast audit; fork divergence from the upstream baseline (`db199fa`)
  at 321 commits / 730 files; CI parallelized (Build / per-TFM Test matrix / Test gates /
  Template smoke / `Build and test (Windows)` aggregator), verified by run 51668979505.

## 2. Round 11 — closure status

Slices 11-A (1.15.0), 11-B (1.16.0), 11-C (1.17.0) and 11-D (1.18.0) all shipped and are
recorded in round 11 report §5; the post-round-11 changes shipped as 1.19.0. Round 12
re-verified their residuals: F11-CON-01 (P0) is fixed and executed by LogicTests (CON 3 → 6,
new P1s are the next layer of phase-2 paths); F11-ARCH-01's headline (abort/rollback/no
announce) holds but F12-ARCH-01 finds the 11-B elevation hint retaining the last theme;
F11-ARCH-08 and F11-ARCH-07 are carried verbatim (F12-ARCH-02/03/04); F11-QA-11/12 derivation
predicates are carried (F12-QA-02/03); F11-CMP-02's latch covers only the toggle path
(F12-CMP-02); F11-A11Y-01/02 are residuals (F12-A11Y-01/02); F11-I18N-10 template strings are
carried (F12-I18N-01); F11-UXW-01/02 taxonomy is fixed in the template but the demo axis and
results body still leak (F12-UXW-01/02); the PERF currency guard landed for library sources
but not for the measurement system (F12-PERF-01/02); F11-PM-01 (no nuget.org package) and the
manual Windows accessibility pass remain external. Everything else from round 11's register
that is not re-listed in §3 held under re-audit.

## 3. Register (distilled from the thirteen per-role reports in the auditors' working papers)

P0: none.

P1: listed in §0 (17 findings).

P2/P3 by role — titles shortened; full text, evidence and fixes in the working papers:

### ARCH — Architecture / code quality

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-ARCH-01 | P2 | ThemeManager's volatile elevation hint is a strong static reference to the whole CrystalTheme, never cleared; the ElevationInfo shortcut still does... |
| F12-ARCH-02 | P2 | Automatic motion refresh still runs on the arriving thread with no dispatcher marshaling, and still announces success unconditionally |
| F12-ARCH-03 | P2 | Elevation snapshot cache and fallback theme still bind to whichever thread arrives first, with no affinity contract |
| F12-ARCH-04 | P2 | Template ViewModel still depends on process-global static delegates; the TemplateHost compile graph still has no completeness guard (and its Revit-... |
| F12-ARCH-05 | P3 | SetTheme transactionality: a target that throws after mutating is not rolled back; the code constructor still flips the global theme (documented) |
| F12-ARCH-06 | P3 | SharedResourceDictionary: bounds and pre-cache cycle check landed; CopyEntries still recurses with no visited guard, the descendant closure is comp... |
| F12-ARCH-07 | P3 | Shadow clone cache remains unbounded and never invalidated; its sibling mask cache is bounded |
| F12-ARCH-08 | P3 | Dead internal code survives a fourth release (ClearText, AssemblyTextFileReader.ReadFile) |
| F12-ARCH-09 | P3 | Hand-listed mirrors still drift: duplicated option-copy line and missing XmlnsDefinition for the Options namespace |
| F12-ARCH-10 | P3 | DialogHost host resolution is still implemented twice, at the identical line ranges as rounds 10–11 |
| F12-ARCH-11 | P3 | Public API snapshot test still writes into the source tree and excludes a whole namespace from the guard |


### DSGN — Design system

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-DSGN-01 | P2 | CrystalThemeKeys.Brushes covers only 97 of 223 scheme brushes: all 70 Tag and 49 Banner brushes have no constant (new) |
| F12-DSGN-02 | P2 | Spacing: on-scale literals migrated, but the recurring 2dp/6dp one-sided literals (22/21/17 sites) still have no tokens, contradicting the Metrics ... |
| F12-DSGN-03 | P3 | Banner.xaml references nine metric tokens with StaticResource, against the DynamicResource convention used everywhere else (new) |
| F12-DSGN-04 | P3 | Radius literals unchanged at 28 sites / 12 values, and the "whole scale follows" prose is still unqualified (round-11 F11-DSGN-05, unchanged) |
| F12-DSGN-05 | P3 | Token liveness residual: Margin.Lg and Margin.Right.Lg are still repo-dead despite the migration note claiming they were wired; HighContrast Shadow... |
| F12-DSGN-06 | P3 | FocusVisual frames: the same seven verbatim copies and the same literal BorderThickness "1"/"3" sites remain (round-11 F11-DSGN-06, unchanged) |
| F12-DSGN-07 | P3 | Iconography: six glyph StrokeThickness literals remain (three duplicating existing token values), plus one off-scale literal PackIcon size (round-1... |
| F12-DSGN-08 | P3 | Light Tab.Indicator Coral.4 still passes at 3.03:1 with no headroom rule (round-11 F11-DSGN-04 residual, unchanged) |


### CMP — Components

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-CMP-01 | P1 | NavigationRail never tracks items, so direct `IsSelected` writes are not reconciled |
| F12-CMP-02 | P1 | The async WillSelect latch only covers the toggle path; the command path still races (F11-CMP-02 residual) |
| F12-CMP-03 | P1 | DialogHost cancellation returns `null` instead of cancelling the Show task |
| F12-CMP-04 | P2 | Non-selectable items and WillSelect vetoes are bypassed by three of four selection entry points |
| F12-CMP-05 | P2 | `IsSelectable` changes at runtime never reach the template (auto-property-swallowed INPC) |
| F12-CMP-06 | P2 | Reconciliation ignores `PropertyChanged(null)` / `("")` (valid "everything changed") |
| F12-CMP-07 | P2 | TreeView programmatic selection silently fails for descendants of collapsed/unrealized nodes |
| F12-CMP-08 | P2 | Checkbox cascade only touches realized containers; ancestors can be computed from a realized subset |
| F12-CMP-09 | P2 | A throwing DialogHost opened/closing handler leaves a zombie, unclosable session |
| F12-CMP-10 | P2 | `SnackbarMessageQueue.PauseScope` does not pause the queue |
| F12-CMP-11 | P2 | Vertical Slider never shows ticks (and the TickBar is never oriented) |
| F12-CMP-12 | P2 | Code-applied localized names go stale on a runtime culture switch (pin + PopupBox toggle) |
| F12-CMP-13 | P2 | ProgressControl cancel caption is frozen in the construction-time culture, and explicit `null` is coerced away |
| F12-CMP-14 | P3 | NavigationRail.InitItems throws on null/wrong-type entries and mutates the model's Label during synthesis |
| F12-CMP-15 | P3 | An invalid `PercentageStringFormat` throws out of the `Value` setter |
| F12-CMP-16 | P3 | DataGrid space-to-edit swallows the space character for text columns |
| F12-CMP-17 | P3 | `BaseNavigationItem.IsSelected` raises `PropertyChanged` even when unchanged |
| F12-CMP-18 | P3 | Sealed/virtual discipline: two public types advertise subclassability they cannot honour |


### A11Y — Accessibility

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-A11Y-01 | P1 | Rail name synthesis still misses documented icon shapes, produces meaningless/literal names, and permanently mutates `Label` |
| F12-A11Y-02 | P1 | Funnel serializes final outcomes but exposes a wrong Toggle state during the async veto, strands overwritten latched toggles, and the command path ... |
| F12-A11Y-03 | P2 | Empty-state live regions still sit on initially Collapsed elements whose text never changes; custom empty content has no live region; nothing raise... |
| F12-A11Y-04 | P2 | Focus guards gained setter evidence but remain value-blind and thickness-blind; MultiTrigger matching is `Any` despite an "ALL" comment |
| F12-A11Y-05 | P2 | Delegating-justification test is still an OR of weak predicates with an any-chain `StyleSets`; composite pin remains verbatim-only |
| F12-A11Y-06 | P2 | Manual Windows pass still unrecorded; checklist grew new unverified claims (funnel re-read, live announcements, caption keyboard reachability) and ... |
| F12-A11Y-07 | P3 | PackIcon peer removal is still creation-time-only and the `GetNameCore` Kind fallback resurrects after a cached peer's name is cleared |
| F12-A11Y-08 | P3 | PopupBox and pin culture/text re-reads fire only on open/toggle/template-apply; Content changes and immediate culture switches leave stale names |
| F12-A11Y-09 | P3 | Reduced-motion refresh still does not reach already-loaded templates, and the checklist still claims unqualified instant completion |
| F12-A11Y-10 | P3 | Slider thumb is still a bare 16×16 ellipse with no enlarged hit area |
| F12-A11Y-11 | P3 | DataGrid select-all corner focus is still a recoloured single 1 dp right border |
| F12-A11Y-12 | P3 | A11Y-FOCUS.md still omits Slider/ListBox/GridViewColumnHeader rows, misdescribes the guards, and only partially reflects the expanded contrast cove... |
| F12-A11Y-13 | P3 | HighContrast scheme is a static snapshot: a mid-session Windows contrast-theme switch is not picked up unless the consumer re-applies, and the pari... |


### QA — QA / regression protection

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-QA-01 | P1 | Pinned test names are xUnit-truncated display names: renames beyond the cut are invisible to the name gate |
| F12-QA-02 | P2 | Derivation predicates silently exclude whole shapes; a new view in an excluded shape gets no golden and every guard passes (carried F11-QA-11/12) |
| F12-QA-03 | P2 | Template derivation depends on TemplateHost's explicit include list; an unlisted new template view is invisible to every guard |
| F12-QA-04 | P2 | LogicTests has no total/name gate: cases can be deleted with CI green |
| F12-QA-05 | P2 | "Runs on any OS" LogicTests never actually run off Windows in CI |
| F12-QA-06 | P2 | Parallel artifact merge collides on `PublicApi.snapshot.actual.txt` (and ships three copies of VisualBaselines) |
| F12-QA-07 | P2 | Coverage TFM attribution rests on a single first-package/first-class path probe |
| F12-QA-08 | P3 | Gate hygiene gaps: pinned-side distinctness/sortedness and exact trx set are not asserted |
| F12-QA-09 | P3 | Helper contracts unpinned at the edges: null fields, `Equals`-based queue removal, format rounding |
| F12-QA-10 | P3 | CSV formula guard inspects only character 0; leading-whitespace variants uncovered |
| F12-QA-11 | P3 | Golden comparison tolerance can pass small visual regressions (inherited, quantified) |
| F12-QA-12 | P3 | Coverage floors are thin and the net10 floor was lowered for denominator dilution; branch coverage ungated |
| F12-QA-13 | P3 | Public-api snapshot excludes `Crystal.UI.Internal.*` exported types entirely |
| F12-QA-14 | P3 | Executed template-VM coverage remains validation-only; WindowPlacement/UiTheme have zero test references |
| F12-QA-15 | P3 | Accessibility type resolution is first-match-by-simple-name; library smoke enumeration is public-only |


### PERF — Performance

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-PERF-01 | P1 | PERF table was recorded under the sequential CI shape; HEAD parallelized CI and never re-recorded |
| F12-PERF-02 | P1 | The PERF currency guard covers only library sources; the measurement system itself is unguarded, and the coverage paragraph is already stale |
| F12-PERF-03 | P2 | Coverage floors sit 0.3–0.8 pp under (stale) recorded values; net10 margin is 0.3 pp on the current denominator |
| F12-PERF-04 | P2 | Geometry re-parse sample is biased low: includes `None`, misses the entire long tail |
| F12-PERF-05 | P2 | `CreateIcons` is a char-at-a-time parser with per-key `Enum.TryParse`, publicly re-callable; it carries the thinnest budget headroom |
| F12-PERF-06 | P2 | Cards resize/create measurements are warm-cache and homogeneous-size; the PERF label overstates what is recreated |
| F12-PERF-07 | P3 | Geometry cache has no size/count observability, and the missing-icon null path is runtime-sensitive |
| F12-PERF-08 | P3 | `MaskCache` eviction is FIFO, not LRU, and keys are exact doubles |
| F12-PERF-09 | P3 | Window-creation headroom figure does not reproduce, and "no floor" contradicts the code |
| F12-PERF-10 | P3 | Show-window measurement renders the content visual, not the layered window surface; pump drains only Render-and-above |
| F12-PERF-11 | P3 | No allocation budgets anywhere; wall-clock mins on a fast host pass allocation regressions |


### I18N — Localization / i18n

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-I18N-01 | P2 | Revit plugin template is still English-only (carried F11-I18N-10; confirmed template-only by design, not a library leak) |
| F12-I18N-02 | P2 | Template VM number formatting is neither culture-invariant nor localizable (percent placement, binary plural, comma-decimal rejection) |
| F12-I18N-03 | P2 | Five `RoutedUICommand` texts are frozen English and cannot follow `CurrentUICulture` (documentation acknowledges; carried since round 7) |
| F12-I18N-04 | P3 | RTL documentation is overbroad: "does not mirror its layout" contradicts shipped partial RTL handling (carried since round 9, F9-I18N-10) |
| F12-I18N-05 | P3 | README localization guard verifies structure only; body translation completeness is unguarded |
| F12-I18N-06 | P3 | Character-counter converter takes its culture from the WPF binding `Language`, inconsistent with the library's other counters which use `CurrentCul... |
| F12-I18N-07 | P3 | pt-BR distinctive terminology is pinned for only 1 of its 10 differing keys |
| F12-I18N-08 | P3 | Runtime culture switch does not refresh already-loaded templated strings; docs disclose it, test covers only the fresh-control path |


### UXW — Content design / UX writing

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-UXW-01 | P1 | Demo clash-rules showcase still uses Warning/Info severities; the unified vocabulary is only unified in sample+template (new, demo scope) |
| F12-UXW-02 | P2 | Simulated labelling landed in title+CSV, but the results body still asserts "Detected" and the saved message/CSV header still read as developer not... |
| F12-UXW-03 | P2 | Status/Snackbar taxonomy is consistent at call sites, but AbortSearch still has the `?? status` fallback trap and one path still puts a full senten... |
| F12-UXW-04 | P2 | Sample previews/screenshots still diverge from the live windows: wrong count, wrong status, relative dates, invented hint, "Ignorings" tab (new, pr... |
| F12-UXW-05 | P2 | Docs composites (element-card/model-browser/rules-editor) still diverge from the demo views they claim to mirror (new, composite scope) |
| F12-UXW-06 | P2 | Sample windows ship silent dead actions and no loading/error/empty feedback; primary actions are still nouns (round-11 F11-UXW-09, new dead-control... |
| F12-UXW-07 | P2 | Window Version badge is still a free-text subtitle: developer note, clash ID, "v0.9 demo", literal "Version" (round-11 F11-UXW-04, unchanged) |
| F12-UXW-08 | P2 | Library empty-state defaults are still bare fragments, demo override is a third variant, and the template pane list has no empty state at all (roun... |
| F12-UXW-09 | P3 | CancelledSnackbarText still overstates ("nothing was searched") with a vague next step (round-11 F11-UXW-06, unchanged) |
| F12-UXW-10 | P3 | Pin naming: demo toggle label still never flips; Unpin phrase still a negated gerund (round-11 F11-UXW-07, unchanged) |
| F12-UXW-11 | P3 | Demo status/result lines still mix sentences and fragments inside the same property, and leak enum/code identifiers (round-11 F11-UXW-10, unchanged) |
| F12-UXW-12 | P3 | Fictional demo version labels still use two precisions and an unmaintained SDK version (round-11 F11-UXW-11, unchanged) |
| F12-UXW-13 | P3 | Template stub names still unspaced/unitless, sample Due still ISO against its own history format, Slope uses a comma decimal (round-11 F11-UXW-12, ... |


### DOCS — Docs / DX

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-DOCS-01 | P1 | RELEASE.md steps 6–7 fetch from a dead artifact and cannot execute in written order after the CI parallelization |
| F12-DOCS-02 | P1 | PERF.md coverage paragraph conflates the pre-denominator recording run with the new floors; net10 headroom is overstated |
| F12-DOCS-03 | P2 | `[Unreleased]` is empty despite six unreleased post-1.19.0 commits; the guard cannot catch it |
| F12-DOCS-04 | P2 | PERF.md startup-perf provenance ("every run … its job summary") does not match the gates-job shape |
| F12-DOCS-05 | P2 | The LogicTests suite and TemplateHost project are undocumented in the guides; the README tree omits both test projects |
| F12-DOCS-06 | P2 | RELEASE.md overstates the MIGRATION bullet gate; its floor is derived from the file it guards |
| F12-DOCS-07 | P3 | Two MIGRATION bullets for 1.3.4 with different scopes |
| F12-DOCS-08 | P3 | `docs/releases/` summaries exist only from 1.6.0; the gap is nowhere disclosed |
| F12-DOCS-09 | P3 | Per-TFM test totals and the net10 VM-test split appear in no document |


### CON — Consumer (Revit plugin dev)

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-CON-01 | P1 | Duplicate phase-2 entry aborts the *running* search (reentrancy guard defeats itself) |
| F12-CON-02 | P1 | Queued snapshot is taken from live fields at handler Execute time; click-time validation is bypassed (TOCTOU) |
| F12-CON-03 | P1 | Cancel/teardown after compute finishes does not stop `Apply`: results window resurrects after pane close |
| F12-CON-04 | P1 | Fault paths in `ExecuteSearchAsync` still touch UI-bound state off-thread; dispatcher-null abort can be silent |
| F12-CON-05 | P2 | `TryRaiseFor` enqueue→Raise pairing is not atomic; FIFO can hand the accepted raise to the wrong ViewModel |
| F12-CON-06 | P2 | `CancellationTokenSource` lifecycle is unsynchronized, never disposed on completion, and cancel-while-queued cancels a stale source |
| F12-CON-07 | P2 | Fire-and-forget dispatcher operations: `Finish`, progress reports, and `ScanAsync` launches are unobserved and leave stale flags |
| F12-CON-08 | P2 | Pane teardown is incomplete: VM, `MessageQueue` and CTS are never disposed; `Unloaded` steps are ordered cancel → close → remove |
| F12-CON-09 | P2 | Logging: global `Trace` listener lifecycle is leaky, process-global, and unbounded; several catches swallow silently |
| F12-CON-10 | P2 | Handler/`ExternalEvent` lifetime: static handler is never disposed or reset on plugin teardown |
| F12-CON-11 | P2 | No executable test covers the VM/handler concurrency paths |
| F12-CON-12 | P3 | `RaiseQueue` exact-entry contract relies on default equality; `ownerOf` runs under the lock; nulls unguarded |
| F12-CON-13 | P3 | `FormatTolerance("0.###")` silently changes the validated tolerance (CON-01 fix residual) |
| F12-CON-14 | P3 | CSV export async-void handler is re-entrant during the write |
| F12-CON-15 | P3 | `WindowPlacement` read-modify-write has no cross-process synchronization and does sync IO on the UI thread |
| F12-CON-16 | P3 | Guide snippet drift: docs teach an inlined `List` queue and unqualified `Task.Run` advice |


### PM — Product manager

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-PM-01 | P1 | The forgiven-gate rolling rule was breached by its own next two releases; the train did not pause and nothing was published |
| F12-PM-02 | P1 | 1.18.0 removed six public theme keys and their `CrystalThemeKeys` constants in a MINOR, deleting aliases that promised "Removal in 2.0", with no Br... |
| F12-PM-03 | P2 | 1.17.0 is a MINOR for an internal-only release; the SBOM justification is inconsistent either way |
| F12-PM-04 | P2 | Coupled library+templates versioning is enforced everywhere but documented nowhere; 1.19.0 bumps the library for a templates-only change |
| F12-PM-05 | P2 | `develop` is 6 commits ahead of `main`/`v1.19.0` with an empty `[Unreleased]`: the post-release train is tracked only in git log messages |
| F12-PM-06 | P2 | Changelog sections are internal diaries: mega-bullets, PERF numbers and test totals buried at equal prominence with consumer actions |
| F12-PM-07 | P3 | 1.19.0 changelog omits a generated-project-visible template change that shipped in the same range |
| F12-PM-08 | P2 | Support-window text is internally coherent but points at an un-restorable artifact; same-day MINOR churn makes the calendar clauses meaningless |
| F12-PM-09 | P3 | Support/SEMVER wording drift in the small print |


### OPS — DevOps / release / supply chain

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-OPS-01 | P2 | Ruleset allows zero-approval merges; workflow files are self-governed |
| F12-OPS-02 | P2 | Tag flow pushes to nuget.org without attestation or digest verification |
| F12-OPS-03 | P2 | LogicTests suite can shrink silently to zero; nothing pins its count or names |
| F12-OPS-04 | P2 | Dependabot has no entry for tests/Crystal.UI.LogicTests |
| F12-OPS-05 | P3 | Dependabot comment about Directory.Build.props is false; shared analyzer update path is implicit |
| F12-OPS-06 | P3 | publish.yml is the sole `persist-credentials: true`, and its job declares no permissions block |
| F12-OPS-07 | P3 | gen-locks.yml can mask a failed first restore; committed locks satisfy its upload glob |
| F12-OPS-08 | P3 | Build job's `package-locks` artifact is mislabelled and name-collides with gen-locks |
| F12-OPS-09 | P3 | Release build inputs float: setup-dotnet cache on pack-build and unpinned SDK versions |
| F12-OPS-10 | P3 | Aggregator depends on `test` only transitively; one future `if:` breaks the chain silently |
| F12-OPS-11 | P3 | Every test leg uploads the entire VisualBaselines tree; merged diagnostics overwrite each other |
| F12-OPS-12 | P3 | `fetch-depth: 0` in test, gates, and smoke checkouts buys full history for nothing |
| F12-OPS-13 | P3 | No repository-root nuget.config pins restore sources |
| F12-OPS-14 | P3 | Attestation builder identity no longer describes the build after the pack split |
| F12-OPS-15 | P3 | A forgiven unpublished release is a log warning and nothing else |
| F12-OPS-16 | P3 | Fork PRs cannot satisfy the Analyze contexts; CodeQL schedule runs can be superseded |


### UP — Upstream / OSS maintainer

| ID | Sev | Title (shortened) |
| --- | ---: | --- |
| F12-UP-01 | P2 | SBOM Lucide/Feather components are version-less and hash-identical duplicates |
| F12-UP-02 | P2 | SBOM embedded hashes are computed from the source tree and never verified against the artifacts |
| F12-UP-03 | P2 | SBOM generated-project dependencies carry no licence data; dependency graph conflates containment with generation |
| F12-UP-04 | P2 | Sync/cherry-pick viability has decayed: 78% of upstream theme files touched, procedure still unexercised |
| F12-UP-05 | P3 | Two tiny upstream-worthy fixes exist and have not been offered under the policy's own exception |
| F12-UP-06 | P3 | No Lucide snapshot provenance is recorded anywhere |
| F12-UP-07 | P3 | `LICENSE.txt` holder line was completed, not merely "preserved"; `NOTICE.md` overstates preservation |
| F12-UP-08 | P3 | Licence metadata understates embedded licences; Templates package over-packs third-party texts |
## 4. Proposed slices (round 12)

### Slice 12-A — template concurrency: phase-2 lifecycle, queue atomicity, teardown

- F12-CON-01…04 (P1): the duplicate-entry guard must not abort the running search; snapshot
  the validated click-time input (not live fields at Execute); Apply must re-check
  cancellation/teardown after compute; fault paths marshal to the UI thread or stay silent by
  design (never touch UI state off-thread).
- F12-CON-05…11 (P2): atomic enqueue→Raise pairing in the handler, synchronized CTS lifecycle
  with disposal, observed dispatcher operations (no fire-and-forget), full pane teardown
  (ViewModel/queue/CTS disposal, order cancel → close → remove), bounded trace logging,
  handler lifetime reset, and executable VM/handler concurrency tests (realized, not compile).
- F12-ARCH-04: replace the ViewModel's process-global static delegates with instance wiring and
  add a TemplateHost completeness guard (fail when a template file is not linked).
- F12-UXW-02/03 (template parts): simulated disclosure in the results body and saved message;
  remove the `AbortSearch` status fallback trap.

### Slice 12-B — components: funnel completion, rail tracking, DialogHost cancellation

- F12-CMP-01/02 + F12-A11Y-02 (P1): NavigationRail tracks items like SideNavigation (direct
  `IsSelected` writes reconcile); one serialization core settles the toggle and command paths
  alike, with the ToggleButton's exposed state never wrong during an async veto.
- F12-CMP-03 (P1): `DialogHost.Show` cancellation completes the task as cancelled
  (`OperationCanceledException`), never a completed null.
- F12-CMP-04…13 (P2): non-selectable/veto rejection at every selection entry point (not only
  the funnel), runtime `IsSelectable` notification, reconciliation on `PropertyChanged(null)`,
  realized TreeView selection for collapsed descendants, Checkbox cascade over realized +
  unrealized state, zombie-session hardening for throwing opened/closing handlers,
  `PauseScope` that pauses, vertical-Slider ticks, culture re-read for code-applied names,
  culture-invariant ProgressControl caption.
- F12-A11Y-01 (P1) + F12-A11Y-03 (P2): rail synthesis covers IconTemplate/Kind=None/
  both-missing without mutating `Label`; live regions that actually announce (text changes or
  `RaiseNotificationEvent`, incl. custom empty content).

### Slice 12-C — measurement governance: gates, PERF recording, CI/release docs

- F12-QA-01 (P1): pin untruncated test identities (full display names or method-level ids) so
  renames past xUnit's cut cannot slip the per-name gate.
- F12-QA-02…07 + F12-OPS-03 (P2): derivation predicates cover sub-namespaces/non-public/
  parameterized shapes or fail loudly on excluded shapes; TemplateHost link completeness;
  a total/name gate for LogicTests (shared with OPS-03) and a non-Windows LogicTests leg
  (QA-05); per-leg `PublicApi.snapshot.actual.txt` naming so the merged artifact cannot
  present the wrong TFM's actual (QA-06); multi-probe coverage attribution (QA-07).
- F12-PERF-01/02 (P1) + F12-PERF-03…06 (P2): re-record PERF.md under the parallel CI shape from
  a fresh run and widen the currency guard to the measurement inputs (ci.yml test steps, perf
  test sources, test csprojs); refresh the coverage paragraph to the current denominators;
  de-bias the geometry sample (long-tail paths, no `None`); honest Cards labeling.
- F12-DOCS-01…06: RELEASE.md steps 6–7 rewritten for per-leg artifacts and the gates job
  (and made executable in written order when `src/` changes); PERF.md provenance text;
  `[Unreleased]` discipline for the develop train; LogicTests/TemplateHost documented.
- F12-OPS-04/10: dependabot entry for LogicTests; aggregator lists `test` in `needs` directly.

### Slice 12-D — design tokens, demo coherence, governance decisions, SBOM fidelity

- F12-DSGN-01/02 (P2): `CrystalThemeKeys` constants for the Tag/Banner brush families;
  2dp/6dp spacing tokens where the literals recur (Metrics rule applied to itself); Banner.xaml
  metric references to DynamicResource (DSGN-03).
- F12-UXW-01 (P1) + F12-UXW-04…08 (P2): unify the demo clash-rules severity axis
  (Critical/Needs review), refresh sample previews/screenshots and docs composites against the
  live windows, wire or remove the sample's dead actions, empty states in demo + template pane.
- F12-I18N-01…03 (P2): template `Strings.resx` worked example (or an explicit documented
  decision), culture-correct percent/plural formatting in the template VM, localized
  `RoutedUICommand` texts.
- F12-PM-01/02 (P1, owner decisions): publish 1.19.x to nuget.org or re-forgive the gate on
  record and mechanize the review stamp in `bump_version.py --check`; errata for 1.18.0 plus a
  narrow dead-token exception in SEMVER.md (or restore the aliases until 2.0).
- F12-UP-01…03 + F12-OPS-01/02 (P2): SBOM component versioning/dedup and licence data from the
  generated projects, hash verification against packed artifacts in the publisher; ruleset
  approval requirement for workflow changes; digest/attestation verification in pack-publish.
- F12-ARCH-01…03 (P2, lifecycle/threading): the elevation hint becomes weak (or is cleared on
  SetTheme), motion refresh marshals to tracked dispatchers and announces only on success,
  elevation snapshots carry an affinity contract.

## 5. Progress

Round 12 audit state at `1e2796c` (post-1.19.0, develop 6 commits ahead of `main`): average
6.77 (round 11: 6.54), totals P0 0 · P1 17 · P2 64 · P3 74 (155 findings). Slices 12-A…12-D
proposed above; no round-12 code changes yet (this report ships as 1.19.1). External blockers
carried unchanged: `NUGET_API_KEY` for the first nuget.org publication (F12-PM-01), the manual
Windows accessibility pass (F12-A11Y-06), and the immutable-releases UI toggle for the repo
owner (F12-OPS P3s).

- **Report shipped as 1.19.1** (release commit `319984a`, tag run 51670877135; exactly 4 release
  assets): docs/test-infrastructure only — the release also carries the post-1.19.0 parallel-CI
  testing pass; no library API or visual change. Slices 12-A…12-D above are proposed; no
  round-12 code changes yet. External blockers carried (NUGET_API_KEY, manual Windows
  accessibility pass, immutable-releases UI toggle).

- **Slice 12-A shipped as 1.20.0** (release commit `534ea25`, tag run 51674233496; exactly 4 release
  assets): template concurrency — duplicate phase-2 entries ignored instead of aborting the running
  search (F12-CON-01), click-time input snapshot carried by each raise entry with atomic
  AddAndRaise + per-raise rollback (F12-CON-02/05), Apply re-checks cancel/teardown (F12-CON-03),
  fault/finish marshal through the captured dispatcher and are observed (F12-CON-04/07), dead-first
  Teardown detaches/drops/cancels/disposes (F12-CON-08), handler reset at plugin stop and bounded
  trace log (F12-CON-09/10), instance ViewModel delegates via the SearchWiring hook (F12-ARCH-04),
  simulated wording + ID header + export reentrancy + tolerance round-trip normalization
  (F12-UXW-02/03 template parts, F12-CON-13/14). Executed VM concurrency facts and a TemplateHost
  completeness guard landed with it; gate totals 443/392/382, LogicTests 39. Residuals carried to
  later slices: F12-CON-15 (WindowPlacement sync IO) and F12-CON-16 (guide snippet) are P3 doc/IO
  items tracked in 12-C/12-D scopes below.

- **Slice 12-B shipped as 1.21.0** (release commit `170c058`, tag run 51734696422; exactly 4 release
  assets): components completion — one serialized selection pump for toggle+command paths with
  toggle re-assert (F12-CMP-02/F12-A11Y-02), NavigationRail tracking/null-skip/item-preserving name
  synthesis (F12-CMP-01/14, F12-A11Y-01), non-selectable rejection at every entry point and
  IsSelectable notification (F12-CMP-04/05), PropertyChanged(null) reconciliation (F12-CMP-06),
  DialogHost cancel-before-close + fault-isolated opened/closing handlers (F12-CMP-03/09), TreeView
  pending selection with recursive ancestor expansion and cascade intent for unrealized children
  (F12-CMP-07/08), PauseScope actually pausing + sealed SnackbarMessageQueue/DialogSession
  (F12-CMP-10/18), pin/PopupBox culture re-reads (F12-CMP-12/F12-A11Y-08), live-region empty-state
  re-announces (F12-A11Y-03), vertical Slider ticks (F12-CMP-11), ProgressControl caption/format
  (F12-CMP-13/15), DataGrid space delivery (F12-CMP-16). Executed facts for all of the above; gate
  totals 457/406/396, LogicTests 39; PERF.md re-recorded from run 51733544227 at `60e4dc5`.

- **Slice 12-C shipped as 1.21.1** (release commit `729ad44`, tag run 51740966289; exactly 4 release
  assets): measurement governance — untruncated pinned test identities (short theory arguments;
  the gate now rejects `···` pins, non-sorted and duplicate pins) (F12-QA-01/08), golden
  derivation widest predicates with exclusion pins incl. the DemoSection blind spot (F12-QA-02),
  TemplateHost XAML completeness inventory (F12-QA-03), LogicTests pinned total/name gate plus a
  Linux CI leg (F12-QA-04/05, F12-OPS-03), per-leg snapshot-actual/coverage naming with gates
  attribution by leg filename (F12-QA-06/07), PERF currency guard widened to all measurement
  inputs plus a PERF-budgets-vs-test-constants check (F12-PERF-01/02), coverage floors raised to
  57.0/52.0/52.5 % with the paragraph re-recorded (58.0/52.8/53.4) (F12-PERF-03/DOCS-02),
  longest-path geometry sample (F12-PERF-04), buffered icon parser with kind dictionary
  (F12-PERF-05), honest Cards warmth labeling + distinct-size resize (F12-PERF-06),
  RELEASE.md steps 6-7 rewritten for the parallel shape + [Unreleased]/harness discipline +
  pinned MIGRATION floor 1.3.0 (F12-DOCS-01/03/06), PERF provenance rewritten (F12-DOCS-04),
  LogicTests/TemplateHost documented incl. all README trees (F12-DOCS-05), dependabot
  LogicTests entry (F12-OPS-04), aggregator lists logic+test in needs directly (F12-OPS-10),
  REVIT-PLUGIN snippet synced to RaiseQueue/AddAndRaise + Task.Run qualified (F12-CON-16).
  Gate totals unchanged 457/406/396, LogicTests 39; PERF.md re-recorded from run 51739205376
  at `50b0cf8`. No consumer-facing API/behavior change (PATCH).

- **Slice 12-D shipped as 1.22.0** (release commit `885a122`, tag run 51744946818; exactly 4 release
  assets): design tokens/governance/SBOM completion \u2014 ThemeKeys now covers every scheme brush
  (Tag/Banner constants, Border/Link, display palette shades) plus Dp2/Dp6 directional margin
  tokens with ~76 literal sites migrated and Bottom.Md/Bottom.Dp6 skipped (zero sites)
  (F12-DSGN-01/02), Banner metrics on DynamicResource with a guard fact (F12-DSGN-03), unified
  demo severity axis, sample dead actions wired/disabled, Version badges removed, template pane
  empty state, preview/composite alignment (F12-UXW-01/04\u201308), sentence empty-state defaults
  in all 21 languages, routed command texts read from CrystalStrings at first use
  (F12-UXW-08/F12-I18N-03), culture-correct template percent + documented plural/tolerance
  decisions + the REVIT-PLUGIN localizing worked pattern (F12-I18N-01/02), mechanized
  forgiven-gate stamps 1.19.0\u20131.22.0 in bump --check (F12-PM-01; publishing still waits on
  NUGET_API_KEY), 1.18.0 errata + narrow SEMVER dead-token exception (F12-PM-02), SBOM icons
  hash from the built assembly + Lucide snapshot version + Feather as externalReference,
  generated-dep licences and per-component graph (F12-UP-01\u201303), pack-publish attestation +
  release-digest verification (F12-OPS-02), solo-maintainer posture in SECURITY.md (F12-OPS-01),
  weak elevation hint, dispatcher-marshaled motion refresh announcing only on success, and
  affinity-contracted elevation snapshots (F12-ARCH-01\u201303). Gate totals 458/407/397,
  LogicTests 39; PERF re-recorded (58.1/53.0/53.6). **Round 12 is closed**: slices 12-A\u201312-D
  shipped as 1.20.0/1.21.0/1.21.1/1.22.0; honest residuals are external or accepted \u2014 nuget.org
  publication (no NUGET_API_KEY), font SBOM hashes stay source-provenance, OPS-01 solo posture,
  I18N-01 documented decision instead of shipped resx.
