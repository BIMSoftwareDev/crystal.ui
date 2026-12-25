# Crystal.UI — audit round 13

Full-process audit of the Crystal.UI fork (`BIMSoftwareDev/crystal.ui`, branch `develop`) by the
thirteen standing roles (ARCH, DSGN, CMP, A11Y, QA, PERF, I18N, UXW, DOCS, CON, PM, OPS, UP),
at `35963ae` (post-1.22.0, round 12 closed). Each role verified its round-12 closures at HEAD
before reporting anything new; the register below is distilled from the thirteen per-role
papers in the auditors' working papers.

## 0. Summary

**P0 0 · P1 6 · P2 32 · P3 96 = 134 findings.** Average score **6.77 → 7.62** (88 → 99 points).
No P0: no shipped crash, data-loss, or tamperable-release hole was found. The six P1s are
concentrated and mostly residual: two are edge tails of the 12-B component fixes (F13-CMP-01,
F13-CMP-02), one is the rail-naming residual of the same slice (F13-A11Y-01), one is consumer
guidance debt around the 12-A template fixes (F13-CON-01), one is a governance record about
1.21.0 (F13-PM-01), and one is a newly found CI masking hole (F13-OPS-01). Round-12 closures
verify almost everywhere; where they do not, the finding is filed as an incomplete-fix residual
of the round-12 id rather than a new defect class.

| Role | R12 | R13 |
| --- | --- | --- |
| ARCH | 8 | 8 |
| DSGN | 8 | 9 |
| CMP | 5 | 6 |
| A11Y | 7 | 7 |
| QA | 8 | 9 |
| PERF | 5 | 7 |
| I18N | 8 | 9 |
| UXW | 7 | 8 |
| DOCS | 6 | 7 |
| CON | 6 | 7 |
| PM | 5 | 6 |
| OPS | 8 | 8 |
| UP | 7 | 8 |

## 1. Inventory (facts at `35963ae`)

- Library version 1.22.0 (418 C# files, 118 XAML files in src/tests/templates, obj/bin excluded); 43 tags; branches `develop` + `main` only.
- Pinned test totals 458/407/397 (net8/net10/net48) + 39 LogicTests cases with their own gate and a Linux leg; coverage floors 57.0/52.0/52.5 %; PERF.md recorded 58.1/53.0/53.6 % from run 51743721631.
- 21 UI languages (English default), 13 READMEs, generated TOKENS.md, SBOM with built-assembly icons hash and per-component graph.
- Release train: 1.19.0–1.22.0 all shipped forgiven (no `NUGET_API_KEY`); forgiven stamps mechanized in `bump_version.py --check`.

## 2. Round 12 — closure status

All four round-12 slices shipped (12-A → 1.20.0, 12-B → 1.21.0, 12-C → 1.21.1, 12-D → 1.22.0) and
the round-13 auditors verified the closures at HEAD. Verified closed in substance: the 12-A
template concurrency core, the 12-B funnel/pump and DialogHost cancellation paths, the 12-C
gate/PERF/CI renames, and the 12-D token completion, weak elevation hint, localized command
texts, sentence empty-state defaults, SBOM fidelity, and governance stamps. The residuals that
did not fully close are filed in section 3 under their F13 ids (notably F13-CMP-01/02,
F13-A11Y-01–05, F13-ARCH-01/02, F13-CON-01–05, F13-PM-01–03, F13-OPS-01–03, F13-UXW-01–04).
The manual Windows accessibility pass (F12-A11Y-06) is still unrecorded, and nuget.org
publication still waits on `NUGET_API_KEY` — both external, unchanged.

## 3. Register (distilled from the thirteen per-role papers)

### ARCH — Architecture / code quality

- **F13-ARCH-01** (P2) — Motion refresh is marshaled but announced before it completes, and the announcement still runs on the arriving thread
- **F13-ARCH-02** (P2) — Elevation snapshots are created on the dispatcher but still read cross-thread; the [ThreadStatic] fallback theme is still pinned per thread with no affinity assertion
- **F13-ARCH-03** (P3) — Snapshot creation outside the lock duplicates scheme loads race-side; the loser is created and discarded
- **F13-ARCH-04** (P3) — SetTheme transactionality tail unchanged; hint-assignment ordering still contradicts its comment
- **F13-ARCH-05** (P3) — SharedResourceDictionary residuals unchanged: unguarded CopyEntries recursion, frozen descendant closure, per-thread retention with no teardown owner
- **F13-ARCH-06** (P3) — Shadow clone cache remains unbounded and never invalidated; its sibling mask cache is bounded
- **F13-ARCH-07** (P3) — Dead internal code survives a fifth release (ClearText, AssemblyTextFileReader.ReadFile)
- **F13-ARCH-08** (P3) — Hand-listed mirrors still drift: duplicated option-copy line and missing XmlnsDefinition for the Options namespace
- **F13-ARCH-09** (P3) — DialogHost host resolution is still implemented twice, at the identical line ranges as rounds 10–12
- **F13-ARCH-10** (P3) — Public API snapshot test still writes into the source tree and excludes a whole namespace from the guard
- **F13-ARCH-11** (P3) — Template ViewModel delegates are per-instance now, but composition still depends on a process-global static hook set by startup order
- **F13-ARCH-12** (P3) — Bottom.Dp6/Bottom.Md skip claim holds for shipped themes but not repo-wide; directional token surface remains asymmetric with no completeness guard

### DSGN — Design system

- **F13-DSGN-01** (P3) — ThemeKeys coverage is complete today but pinned in only one direction: no test asserts scheme→constant, so F12-DSGN-01 can silently re-open (new residual of the F12-DSGN-01 fix)
- **F13-DSGN-02** (P3) — Spacing residual: exact-match Padding literals and recurring asymmetric Margin literals survive the Dp2/Dp6 migration; the directional matrix remains uneven (round-12 F12-DSGN-02 resid…
- **F13-DSGN-03** (P3) — Radius literals unchanged at 28 sites / 12 values, and the "whole scale follows" prose is still unqualified (round-12 F12-DSGN-04, unchanged)
- **F13-DSGN-04** (P3) — Token liveness residual: Margin.Lg and Margin.Right.Lg are still repo-dead; HighContrast Shadow.Color is still dead, misordered and undocumented (round-12 F12-DSGN-05, unchanged)
- **F13-DSGN-05** (P3) — FocusVisual frames: the same seven verbatim copies and the same literal BorderThickness "1"/"3" sites remain (round-12 F12-DSGN-06, unchanged)
- **F13-DSGN-06** (P3) — Iconography: six glyph StrokeThickness literals remain (three duplicating existing token values), plus one off-scale literal PackIcon size (round-12 F12-DSGN-07, unchanged)
- **F13-DSGN-07** (P3) — Light Tab.Indicator Coral.4 still passes at 3.03:1 with no headroom rule (round-12 F12-DSGN-08, unchanged)

### CMP — Components

- **F13-CMP-01** (P1) — A selected item that becomes non-selectable at runtime breaks the invariant; the rejection path can ping-pong into unbounded recursion
- **F13-CMP-02** (P1) — A throwing DialogHost *closed* handler strands the Show task and the session (F12-CMP-09 residual)
- **F13-CMP-03** (P2) — TreeView pending selection expands the entire realized tree and still desyncs `BindableSelectedItem` when it gives up
- **F13-CMP-04** (P2) — Vertical Slider ticks are still never oriented (F12-CMP-11 incomplete)
- **F13-CMP-05** (P2) — DataGrid empty-state live-region announce is dead code; an empty Trigger sits in the ScrollViewer template
- **F13-CMP-06** (P2) — SideNavigation only observes the exact type `ObservableCollection<INavigationItem>`; other observable item collections freeze
- **F13-CMP-07** (P2) — Rail synthesized toggle names freeze after Label/Icon mutations; observed-item subscriptions are only released on unload
- **F13-CMP-08** (P3) — Code-applied/coerced localized texts still freeze on an idle runtime culture switch (F12-CMP-12/13 residual, narrowed)
- **F13-CMP-09** (P3) — Snackbar pause gate is raced by `WaitForAvailableSnackbarAsync`; disposing while paused strands the loop
- **F13-CMP-10** (P3) — PopupBox Label-in-Name only recognizes string toggle content
- **F13-CMP-11** (P3) — Risky keyboard-editing paths landed in 12-B with no executed tests

### A11Y — Accessibility

- **F13-A11Y-01** (P1) — Rail synthesis still leaves documented shapes unnamed, announces raw enum identifiers, and never re-synthesizes on icon changes
- **F13-A11Y-02** (P2) — Live-region empty states cycle text synchronously empty→restore in the same call; custom presenter and Snackbar appearance still rely on reveal, nothing raises a notification
- **F13-A11Y-03** (P2) — Focus guards are unchanged since round 12: still value-blind and thickness-blind, MultiTrigger matching still `Any` under an "ALL" comment
- **F13-A11Y-04** (P2) — Delegating-justification test still an OR of weak predicates with any-chain `StyleSets`; composite pin still verbatim-only; string-keyed BCL styles still unprobed
- **F13-A11Y-05** (P2) — Manual Windows pass still unrecorded; checklist still points at round 4 and carries unqualified claims; header keyboard reachability still unexecuted
- **F13-A11Y-06** (P3) — PackIcon peer removal still creation-time-only; `GetNameCore` Kind fallback still resurrects after a cached peer's name is cleared
- **F13-A11Y-07** (P3) — Pin name/tooltip re-read fires only on toggle, `Topmost` flip, or template apply; a culture switch with the pin untouched leaves stale-language names
- **F13-A11Y-08** (P3) — Reduced-motion refresh still does not reach already-loaded templates (70 StaticResource motion durations vs 12 DynamicResource); checklist still claims unqualified instant completion
- **F13-A11Y-09** (P3) — Slider thumb is still a bare 16×16 ellipse with no enlarged hit area
- **F13-A11Y-10** (P3) — DataGrid select-all corner focus is still a recoloured single 1 dp right border
- **F13-A11Y-11** (P3) — A11Y-FOCUS.md still omits Slider/ListBox/GridViewColumnHeader rows, misdescribes the guards, and lags the contrast/name coverage (file unchanged since round 12)
- **F13-A11Y-12** (P3) — HighContrast scheme is still a static snapshot (mid-session switch needs consumer re-apply, undocumented on the API); parity test name still overclaims

### QA — QA / regression protection

- **F13-QA-01** (P2) — LogicTests gate ignores trx counters: a skipped case passes the total, the names and the Linux leg
- **F13-QA-02** (P3) — Pinned-sortedness assertion is dead code; exact trx set still not asserted (F12-QA-08 incomplete)
- **F13-QA-03** (P3) — Inverted derivations still enumerate `Assembly.GetTypes()`: internal and nested views remain invisible (F12-QA-02 residual)
- **F13-QA-04** (P3) — TemplateHost completeness: top-directory, basename-only and one-way pairing blind spots (F12-QA-03 residual)
- **F13-QA-05** (P3) — PublicApi snapshot still excludes `Crystal.UI.Internal.*` wholesale and pins no non-Obsolete attributes (carried F12-QA-13)
- **F13-QA-06** (P3) — Logic helper edge contracts still unpinned: null CSV fields, `Equals`-based queue removal, tolerance display rounding, whitespace formula variants (carried F12-QA-09/10)
- **F13-QA-07** (P3) — Golden tolerance and coverage floors remain permissive; branch coverage ungated (carried F12-QA-11/12)
- **F13-QA-08** (P3) — `WindowPlacement` / `UiTheme` still have zero test references; Revit-coupled template plumbing remains executed nowhere (carried F12-QA-14)
- **F13-QA-09** (P3) — Duplicated `PumpUntil` helpers with iteration-count budgets; Snackbar wall-clock/Sleep variant (flake-risk carrier)

### PERF — Performance

- **F13-PERF-01** (P2) — Currency guard still blind to runner, SDK, job-topology, and non-.cs/.xaml measurement inputs (incomplete F12-PERF-01/02)
- **F13-PERF-02** (P3) — Budgets check omits IconChars/WindowShare/headroom/floors; window-row headroom still wrong and "no floor" still contradicted (incomplete F12-PERF-02/09)
- **F13-PERF-03** (P3) — Cards resize pays 10 distinct shadow masks per rep, not 50; PERF label still overstates (incomplete F12-PERF-06)
- **F13-PERF-04** (P3) — Buffered icon parser: public full re-parse retained, `ReadToEnd` peak unmeasured, kind-dictionary type-init excluded from the budget (residual F12-PERF-05)
- **F13-PERF-05** (P3) — Still no allocation budgets anywhere (carried F12-PERF-11, aggravated by `ReadToEnd`)
- **F13-PERF-06** (P3) — Geometry cache still has no observability; missing-kind null path still feeds `GetOrAdd` untested on net48/trimmed builds (carried F12-PERF-07)
- **F13-PERF-07** (P3) — MaskCache eviction still FIFO with exact-double keys (carried F12-PERF-08)
- **F13-PERF-08** (P3) — Show measurement still renders the content visual only; pump scope undocumented in PERF.md (carried F12-PERF-10)
- **F13-PERF-09** (P3) — TreeView pending-selection retry walks and lays out the realized tree up to 25 times (new, 12-B)
- **F13-PERF-10** (P3) — Theme budget measures Light only; no slow-host re-run guidance (validity residuals, F12-PERF-01 part 2)

### I18N — Localization / i18n

- **F13-I18N-01** (P3) — Routed commands localize at first touch but freeze thereafter, and no test pins the new behaviour (residual of F12-I18N-03)
- **F13-I18N-02** (P3) — REVIT-PLUGIN localization decision is coherent but its discoverability chain has two wrong/missing links
- **F13-I18N-03** (P3) — pt-BR distinctiveness is pinned for only 1 of its 9 differing keys; the DataGrid sentence is now shared pt/pt-BR (residual of F12-I18N-07)
- **F13-I18N-04** (P3) — Character-counter converter still takes its culture from the WPF binding `Language`, inconsistent with the library's other counters (carried F12-I18N-06)
- **F13-I18N-05** (P3) — RTL documentation is still overbroad: "does not mirror its layout" contradicts shipped partial RTL handling (carried F12-I18N-04)
- **F13-I18N-06** (P3) — README localization guard still verifies structure only; body completeness and `README-nuget-eng.md` remain unguarded (carried F12-I18N-05)
- **F13-I18N-07** (P3) — "English-only" guard is Cyrillic-only and extension-narrow, despite its name and scope claim
- **F13-I18N-08** (P3) — `CrystalStrings.Get()` still leaks the resource key on a miss, and the REVIT-PLUGIN worked pattern teaches the same fallback (residual of F12-I18N-08)

### UXW — Content design / UX writing

- **F13-UXW-01** (P2) — Sample previews still diverge from the live windows in spacing, the “Hard” tag, one date form and the tolerance tag; the live placeholder tabs and one lower-cased “needs review” remain…
- **F13-UXW-02** (P2) — Element-card composite still teaches “Hard” where the live badge says “Solid”; model-browser composite still omits the live empty summary states (round-12 F12-UXW-05, incomplete)
- **F13-UXW-03** (P2) — Sample results toolbar (search / status filter / grouping) is still a silent dead control, and Run still opens results instantly with no loading or in-window simulated label (round-12…
- **F13-UXW-04** (P2) — Template user still reads developer jargon in the completion Snackbar and the CSV first line; completion Status still lacks its period (round-12 F12-UXW-02/03, incomplete)
- **F13-UXW-05** (P3) — CancelledSnackbarText still overstates (“nothing was searched”) with a vague next step (round-11 F11-UXW-06, unchanged)
- **F13-UXW-06** (P3) — Pin naming: demo toggle label still never flips; Unpin phrase still a negated gerund (round-11 F11-UXW-07, unchanged)
- **F13-UXW-07** (P3) — Demo status/result lines still mix sentences and fragments inside the same property, and leak enum/code identifiers (round-11 F11-UXW-10, unchanged)
- **F13-UXW-08** (P3) — Fictional demo version labels still use two precisions and an unmaintained SDK version (round-11 F11-UXW-11, unchanged)
- **F13-UXW-09** (P3) — Template stub names still unspaced/unitless, sample Due still ISO against its own history format, Slope uses a comma decimal (round-11 F11-UXW-12, unchanged)
- **F13-UXW-10** (P3) — Demo rules-editor showcase binds the unified severities but states no legend defining them (new, demo scope)

### DOCS — Docs / DX

- **F13-DOCS-01** (P2) — REVIT-PLUGIN pane snippet still calls `raiser(this)` and drops the click-time `CaptureInput()` snapshot
- **F13-DOCS-02** (P2) — SEMVER API-change checklist still instructs an `[Unreleased]` entry, contradicting the release discipline CI enforces
- **F13-DOCS-03** (P2) — SEMVER dead-token exception does not say what happens to the `CrystalThemeKeys` constants, and "the next release" is ambiguous
- **F13-DOCS-04** (P3) — RELEASE.md summary still overstates the MIGRATION gate (remnant of F12-DOCS-06)
- **F13-DOCS-05** (P3) — Two MIGRATION bullets for 1.3.4 remain, and the guard cannot see duplicates (carried F12-DOCS-07)
- **F13-DOCS-06** (P3) — `docs/releases/` covers 1.6.0–1.22.0 only; the missing 16 earlier summaries are still undisclosed (carried F12-DOCS-08)
- **F13-DOCS-07** (P3) — Current test totals and the VM/golden split still appear in no guide (carried F12-DOCS-09, numbers moved)
- **F13-DOCS-08** (P3) — MIGRATION 1.22.0 bullet omits the new `CrystalStrings.SnackbarCloseCommand` property

### CON — Consumer (Revit plugin dev)

- **F13-CON-01** (P1) — Already-generated plugins never receive the 1.20 template fixes, and no doc tells their authors how to port them
- **F13-CON-02** (P2) — Pane teardown is irreversible: an unload/load cycle of the same pane element leaves a dead ViewModel with no re-arm
- **F13-CON-03** (P2) — `docs/REVIT-PLUGIN.md` §5 snippets still do not compile against the shipped template (F12-CON-16 incomplete)
- **F13-CON-04** (P2) — Two `ExecuteSearchAsync` exits can strand `IsBusy` forever (dispatcher-null return; faulted `Finish`)
- **F13-CON-05** (P2) — Both `ScanAsync` launches are still fire-and-forget; the direct path can fault unobserved before any guard
- **F13-CON-06** (P2) — First-build prerequisites for a generated project are undocumented (SDK floor, net48 targeting pack)
- **F13-CON-07** (P3) — Trace-log lifecycle residuals (F12-CON-09): no re-register guard, `AutoFlush` never restored, `SearchLogPath` never cleared
- **F13-CON-08** (P3) — Handler reset is half-done (F12-CON-10): the `ExternalEvent` instance is never disposed, and surviving VMs misreport a stopped plugin as "Revit is busy"
- **F13-CON-09** (P3) — Pane inputs remain editable while a search is queued/running, so the pane can display different sets than the ones searched
- **F13-CON-10** (P3) — `RaiseQueue` exact-entry and null contracts are still not what F12-CON-12 asked for
- **F13-CON-11** (P3) — `WindowPlacement` cross-process race and corrupt-file overwrite carried over from round 12 (F12-CON-15, deferred then, still open)
- **F13-CON-12** (P3) — CSV export guard is still shared button state: a rescan finishing mid-write re-enables Export, and the export finally enables it while busy
- **F13-CON-13** (P3) — Template defaults collide across plugins generating from the same template (shared ribbon panel/button ids, silent catch)
- **F13-CON-14** (P3) — Dead, unsafe `CloseResultsWindow()` survives next to the new `Teardown()` lifecycle

### PM — Product manager

- **F13-PM-01** (P1) — 1.21.0 sealed two public types in a MINOR: a labelled breaking change shipped against the "no breaking changes in 1.x" rule
- **F13-PM-02** (P2) — The forgiven-gate stamp gate checks presence only: retroactive stamps, no content, date, or expiry validation
- **F13-PM-03** (P2) — Dead-token exception: not abused since 1.18.0, but the written criteria still contain the loopholes F12-PM-02 asked to close
- **F13-PM-04** (P2) — One-train coupling of library + templates is still enforced everywhere and documented in `docs/SEMVER.md` nowhere; template-only releases keep burning the library's support version
- **F13-PM-05** (P2) — Support/distribution coherence: the literal upgrade path in MIGRATION.md still 404s, and the deprecation calendar clause remains unusable at release cadence
- **F13-PM-06** (P3) — Support small print still drifts (F12-PM-09 unfixed after four releases)
- **F13-PM-07** (P3) — MIGRATION bullets are gated for presence, not completeness: 1.22.0 omits consumer-visible changes its own CHANGELOG lists, and 1.21.0 undercounts its breaking surface
- **F13-PM-08** (P3) — Documentation lag: the F12-PM-07 errata never landed, and the README audit index stops at round 11
- **F13-PM-09** (P3) — Changelog sections are brief again, but release policy now mandates the internal totals F12-PM-06 asked to move out

### OPS — DevOps / release / supply chain

- **F13-OPS-01** (P1) — Template-smoke pwsh steps mask middle-variant failures; the required gate can go green on a broken template variant
- **F13-OPS-02** (P2) — pack-publish's NuGet push can mask a failed package push, and confirm never queries nuget.org
- **F13-OPS-03** (P2) — Tag flow still lacks an exact-asset-set assert; pack-publish verification is one-way and vacuous on empty input
- **F13-OPS-04** (P3) — SBOM Lucide component is misattributed in the shipped asset (wrong supplier, wrong external URL)
- **F13-OPS-05** (P3) — SBOM generated-project dependencies are a hard-coded duplicate with a silent licence fallback; templates graph omits the library edge
- **F13-OPS-06** (P3) — Linux LogicTests leg is unpinned and restores unlocked (F12-OPS-03 residual)
- **F13-OPS-07** (P3) — gen-locks.yml can still mask a failed first restore (carried F12-OPS-07, unchanged)
- **F13-OPS-08** (P3) — publish.yml remains the sole persist-credentials: true, with no job-level permissions block (carried F12-OPS-06, unchanged)
- **F13-OPS-09** (P3) — Build job's `package-locks` artifact is still mislabelled and name-collides with gen-locks (carried F12-OPS-08, unchanged)
- **F13-OPS-10** (P3) — Release toolchain still floats: setup-dotnet cache on pack-build, unpinned SDKs, floating runner images (carried F12-OPS-09, unchanged)
- **F13-OPS-11** (P3) — No repository-root nuget.config pins restore sources (carried F12-OPS-13, unchanged)
- **F13-OPS-12** (P3) — fetch-depth: 0 still buys full history for test/gates/smoke checkouts (carried F12-OPS-12, unchanged)
- **F13-OPS-13** (P3) — Dependabot header comment is still false; the shared analyzer has no proven update path and /templates is uncovered (carried F12-OPS-05; F12-OPS-04 itself is fixed)
- **F13-OPS-14** (P3) — A forgiven unpublished release is still only a log warning at tag time (carried F12-OPS-15, partially mitigated)
- **F13-OPS-15** (P3) — CodeQL schedule still shares the per-ref concurrency group; fork PRs still cannot satisfy the Analyze contexts (carried F12-OPS-16, unchanged)
- **F13-OPS-16** (P3) — Immutable-releases residual: still an undocumented external toggle, while pack-release assumes a mutable release on re-run

### UP — Upstream / OSS maintainer

- **F13-UP-01** (P2) — Shipped Lucide SBOM component names the wrong supplier and a synthetic, unmatchable version
- **F13-UP-02** (P3) — Generated-dependency licence lookup reads nuspec members that do not exist; shipped MIT comes only from the pinned table
- **F13-UP-03** (P3) — Publisher verifier still never checks embedded third-party hashes; its "SBOM" step is a presence test
- **F13-UP-04** (P3) — UPSTREAM.md sync procedure unchanged: still generic, still unexercised, no dated upstream check recorded (carried F12-UP-04)
- **F13-UP-05** (P3) — Lucide snapshot provenance still recorded nowhere (carried F12-UP-06)
- **F13-UP-06** (P3) — Licence-metadata small print still understates / overstates (carried F12-UP-07 + F12-UP-08)
- **F13-UP-07** (P3) — Community templates and README audit lists lag the shipped tree
- **F13-UP-08** (P3) — Two tiny upstream-worthy fixes still unoffered and unrecorded (carried F12-UP-05)

## 4. Proposed slices (round 13)

### Slice 13-A — components and accessibility: close the 12-B residuals

F13-CMP-01 (non-selectable selected item must not ping-pong into recursion), F13-CMP-02 (throwing
DialogHost closed handler must not strand the Show task/session), F13-CMP-03..07, F13-A11Y-01
(rail synthesis re-runs on icon changes and stops announcing raw enum ids), F13-A11Y-02..04,
F13-ARCH-01..03 (motion announcement timing/thread, snapshot cross-thread reads). Every fix
lands with an executed realized test, per the established two-track discipline.

### Slice 13-B — consumer and template lifecycle

F13-CON-01 (a porting guide for already-generated plugins covering the 1.20 template fixes, in
docs/REVIT-PLUGIN.md + MIGRATION), F13-CON-02..06 and F13-CON-09 (pane teardown re-arm, the two
stranded-`IsBusy` exits, observed `ScanAsync` launches, first-build prerequisites), F13-DOCS-01
(REVIT-PLUGIN §5 snippet), F13-I18N-01/02 (first-touch freeze pinned by test, decision links fixed).

### Slice 13-C — release/CI integrity and measurement

F13-OPS-01 (template-smoke pwsh must fail on any variant failure), F13-OPS-02/03 (NuGet push
masking, exact release asset-set assert, vacuous verification on empty input), F13-QA-01
(LogicTests gate must read trx outcome counters), F13-QA-02, F13-PERF-01/02 (currency guard over
runner/SDK/topology inputs; budgets check completed), F13-OPS-06 (Linux leg pinning).

### Slice 13-D — governance, docs, and supply-chain fidelity

F13-PM-01 (record the 1.21.0 breaking-in-MINOR errata and tighten the SEMVER wording so a
labelled break is never again shipped in a 1.x MINOR), F13-PM-02 (stamp content/date/expiry
validation), F13-PM-03 (dead-token exception loopholes), F13-PM-04/05 (one-train coupling
documented in SEMVER; MIGRATION upgrade path made real), F13-PM-07/08, F13-DOCS-02..08,
F13-UP-01/02 (Lucide supplier/version fidelity in the shipped SBOM; nuspec member names),
F13-OPS-04/05, F13-UXW-01..04 (preview/composite/sample-toolbar/template-jargon alignment),
F13-DSGN-01 (scheme→constant pin test so token coverage cannot silently regress).

Carried P3 tails that no slice above owns (the unchanged DSGN/I18N/A11Y/UP P3 clusters and the
F13-QA-03..09 / F13-PERF-03..10 tails) roll forward explicitly: they are backlog, not closures,
and round 14 should re-verify them rather than re-derive them.

## 5. Progress

Not started: slices 13-A…13-D await the owner's go-ahead.

- **Slice 13-A shipped as 1.23.0** (release commit `4e5e986`, tag run 51750358038; exactly 4 release
  assets): the 12-B residuals \u2014 runtime-disable selection reconcile with hardened restore
  (F13-CMP-01), DialogHost closed-handler isolation with unconditional cleanup (F13-CMP-02), TreeView
  ancestor-path expansion with snapshot/restore and give-up rollback (F13-CMP-03), verified
  placement-derived vertical Slider ticks with a height-tracking fact (F13-CMP-04; TickBar has no
  Orientation property, so the auditor's suggested binding is impossible \u2014 MC3072), DataGrid
  empty-state handler rebuilt on PART_ScrollViewer with cross-tick re-announce plus the ComboBox
  cross-tick cycle (F13-CMP-05/F13-A11Y-02; the Snackbar reveal part remains checklist-documented
  in docs/A11Y-FOCUS.md), INotifyCollectionChanged item observation (F13-CMP-06), rail name
  re-synthesis on label/icon changes with renumbering (F13-CMP-07), rail toggles never unnamed via
  the localized positional fallback and no raw enum identifiers (F13-A11Y-01), focus guards
  requiring True-valued conditions and positive thickness with negative self-tests (F13-A11Y-03),
  effective-value StyleSets, string-keyed style probing, per-type composite pins (F13-A11Y-04),
  motion-refresh announcement only after queued completions on a captured dispatcher
  (F13-ARCH-01), single-flight elevation snapshots with marshaled shadow reads and a weak
  off-dispatcher-declined fallback theme (F13-ARCH-02/F13-ARCH-03). Gate totals 501/450/440,
  LogicTests 39; PERF re-recorded (58.5/53.4/53.6 \u2192 58.5/53.4/53.9). F13-CMP-08 (P3 culture-switch
  freeze) was not in this slice's scope and carries forward with the other P3 tails.

- **Slice 13-B shipped as 1.24.0** (release commit `9a0b97d`, final tag target `98009c0` after the
  pre-publication tag move below, tag run 51760633036; exactly 4 release assets): template consumer
  lifecycle and guidance \u2014 pane re-arm with a fresh ViewModel after unload/load (F13-CON-02),
  phase-2 entry hopping to the construction-captured dispatcher off-thread plus dispatcher-less
  busy release and faulted-Finish busy clear (F13-CON-04), one observed launch helper for both
  ScanAsync entry points (F13-CON-05), inputs disabled while busy via CanEditInputs (F13-CON-09),
  REVIT-PLUGIN section-5 snippets synced verbatim and pinned by a LogicTests guide test
  (F13-CON-03/F13-DOCS-01), first-build prerequisites (NET 10 SDK / NET 9+ compiler for
  LangVersion 13 / NET Framework 4.8 Developer Pack) in REVIT-PLUGIN section 1 and the template
  README (F13-CON-06), and the Upgrading a generated plugin porting procedure with MIGRATION
  1.20.0 addendum + checklist step (F13-CON-01). Gate totals 506/455/440, LogicTests 40; PERF
  re-recorded (59.1/54.3/54.0). Release unblockers found on the way: the TreeView demo golden
  renders 1717px or 1725px tall depending on the windows-latest runner image (trailing layout
  rounding), so VisualBaseline HeightDrift went 2 \u2192 16 with a best-alignment/trailing-area
  compare for drifted renders only (equal heights stay strict), baselines restored to the
  majority-image 1717px actuals, and the v1.24.0 tag was moved from `81a9944` to `98009c0`
  before any publication (pack never reached the release step on the first target). F13-CON-07/08
  (P3) were not in this slice's section-4 scope and carry forward with the other P3 tails.

- **Slice 13-C shipped as 1.24.1** (release commit `22b23ae`, tag run 51766203358 attempt 3;
  exactly 4 release assets): release/CI integrity and measurement governance \u2014 every native
  command in the three template-smoke steps is exit-code checked via a scriptblock wrapper, so a
  failing variant build can no longer be masked by a later success (F13-OPS-01); pack-build asserts
  the exact four-file release asset set before upload, pack-publish asserts the same set on both
  the artifact and release sides and attestation-verifies every expected asset including the SBOM,
  each NuGet push invocation is exit-checked, and the confirm step probes nuget.org's
  flat-container index for both package ids on a reported-success push (manual Publish mirrors the
  probe) (F13-OPS-02/03); the LogicTests gate reads trx outcome counters on both the Windows Build
  job and the Linux leg (now locked-restore plus its own pinned trx gate), pin-list hygiene is
  asserted on raw lines before any sort, and the main gates assert the exact trx set
  (F13-QA-01/02, F13-OPS-06); the PERF currency guard covers runner/SDK/matrix/topology CI lines
  and Directory.Build.props/global.json/packages.lock.json/xunit.runner.json/.resx inputs, and the
  budgets check is completed (icon-index chars, window share/ceiling, coverage-floor agreement,
  full Headroom recomputation; window row corrected to the binding gate, "1 ms floor" wording
  fixed, literal \u00d7 sequences in the table replaced with the real sign) (F13-PERF-01/02). Gate
  totals unchanged 506/455/440, LogicTests 40; PERF re-recorded (59.0/54.3/54.0). The tag run
  needed two full reruns for the pre-existing Theme_switch budget flake (156.7/164.1 ms vs the
  150 ms budget); the new pack asserts and the SBOM attestation verify passed on the green attempt.
  The liveness probes themselves remain unexercised until NUGET_API_KEY lands (forgiven path).

- **Slice 13-D shipped as 1.25.0** (release commit `f14adb4`, final tag target `b574e8d` after the
  pre-publication tag move below, tag run 51778812675; exactly 4 release assets): governance, docs
  and supply-chain fidelity \u2014 the 1.21.0 sealing errata recorded in SEMVER.md with sealing as a
  MAJOR trigger, the one-train library+templates coupling documented, the dead-token exception
  tightened (same-release Breaking labelling, paired constant kept [Obsolete] until 2.0, fail-fast
  consequence stated), the deprecation calendar term replaced by a removal-version promise, and
  `bump_version.py --check` mechanizing snapshot classification (sealed/removed-line diffs and
  `### Removed` require a Breaking marker), the forgiven-stamp contract (real date, verb, `until`
  expiry, `NUGET_API_KEY` named; every train from 1.19.0 validated, retroactive stamps relabelled)
  and MIGRATION bullet uniqueness (F13-PM-01..05/07/08); MIGRATION completeness (1.22.0 Banner/
  elevation/threading/SnackbarCloseCommand/template items, 1.21.0 break count, 1.19.0 errata,
  nuget.org feed note at the pin, merged duplicate 1.3.4 bullets) and RELEASE/PERF/README
  qualifications with the audit index through round 13 in all twelve READMEs (F13-DOCS-02..08);
  SBOM Lucide attribution corrected (supplier/URL, honest snapshot version), nuspec licence lookup
  on the real schema in both branches (library branch fails loudly), generated-pin sync guard,
  nuspec-miss warnings and the Templates -> library graph edge (F13-UP-01/02, F13-OPS-04/05);
  sample/preview/composite alignment with a wired results filter and demo-data labelling, template
  reader wording in the completion Snackbar/CSV/Status (F13-UXW-01..04); and the reverse
  scheme-to-constant pin test (F13-DSGN-01). Gate totals 507/456/441, LogicTests 40; PERF
  re-recorded (58.9/54.3/53.9). The first tag attempt failed in pack-build on a PowerShell ParserError
  (two stray closing braces left by the licence-branch rewrite) before any release was created, so
  the v1.25.0 tag was moved `f14adb4` \u2192 `b574e8d` pre-publication; the retargeted run is green
  including the corrected SBOM step and a spot-checked Lucide component. **Round 13 is fully closed:**
  slices 13-A (1.23.0), 13-B (1.24.0), 13-C (1.24.1) and 13-D (1.25.0) all shipped; the carried P3
  tails roll to round 14 as backlog.

- **1.25.1 correction shipped** (fix commit `66df60b`, release commit `7afaee6`, tag run
  51781057097; exactly 4 release assets): the 1.25.0 SBOM's Templates `dependsOn` concatenated the
  library purl into the first generated purl as one string (PowerShell scalar-plus-array
  concatenation in the new graph edge); fixed to `@($libraryRef) + $generatedRefs` and verified in
  the shipped 1.25.1 SBOM (8 separate entries, library first). No other change.
