# Audit round 25 — 2026-12-31 (base `4e54722`, post-2.2.21)

Thirteen-role read-only audit at `develop` HEAD `4e54722` (the owner
pause-decision record commit), after round 24 shipped end to end (slices
24-A to 24-I, PATCHes 2.2.13 through 2.2.21): single `net10.0-windows`
asset, one CI leg, goldens 25 scene + 85 non-scene, upstream byte-static at
`db199fa`. All thirteen role papers were delegated (ARCH, DSGN, CMP, A11Y,
QA, PERF, I18N, UXW, DOCS, CON, PM, OPS, UP) and are kept at
`/tmp/audit25/F25-<ROLE>.md`. Round-24 closures were re-verified by every
role at HEAD against code, not against the journal; residuals are re-filed
below as F25 findings rather than silently dropped. Fork divergence at
base: 843 commits ahead of `db199fa`, 0 behind (upstream zero drift
re-proved live; see F25-UP-01/F25-UP-02 and the recount in the UP paper).
Carried tails re-verified still-open: first nuget.org publish (the owner
decided 2026-12-31 to stay GitHub-only for now; the dated pause-decision
line for 2.3.0 is recorded in `docs/RELEASE.md:265` and
`_pause_decision_ok` accepts it) and the manual Windows accessibility pass
(still human-owned and unrun; its machine-side scope remains the 14-item
checklist in `docs/A11Y-FOCUS.md`).

Base inventory at `4e54722` (commands, this audit): `src` 474 files,
`tests` 204, `docs` 156 (recursive, excluding `obj`/`bin`); resx 21 files
(neutral + 20 cultures); root-level docs `*.md` 38 before this journal.
Committed gates at base: net10 tests 832, LogicTests 97, classifier suite
98 tests, verifier suite 19 tests, snapshot-only inventory 154, exported
universe 251, theme consts 488, coverage floor 64.0, PERF recording run
52957570639 @ `624fc5f` (coverage 67.3 quoted, counts 832/97).

No P0 or P1 findings. Two P2s: F25-UXW-01 (the committed Card golden and
the README screenshot still show the demo announcement text at version
1.41.1 while the live source announces 2.2.21; the byte-parity guard only
pins README-to-golden and the golden tolerance absorbs the digit drift)
and F25-PM-01 (the flaky-renewal observing-run-id home defined in round 24
is prose-only: `_flaky_expiry_problems` never receives the CHANGELOG, so a
blind 23-row roll stays green at the 2.3.0 train). The main agent
personally re-verified both P2s by direct reading/commands before
consolidation (CardView.xaml:73 announces 2.2.21; `docs/3.png` is
byte-identical to `VisualBaselines/views/card.png`, last touched by
`2ac7c36`; `tools/bump_version.py:82` signature takes only the allowlist
text and the head version); every consolidated finding carries file:line
evidence from its role paper.

## 1. Scores (round 24 → round 25)

| Role | Round 24 | Round 25 | Delta |
| --- | ---: | ---: | ---: |
| ARCH | 8 | 8 | 0 |
| DSGN | 7 | 8 | +1 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 8 | 0 |
| PERF | 8 | 8 | 0 |
| I18N | 9 | 9 | 0 |
| UXW | 8 | 7 | -1 |
| DOCS | 8 | 8 | 0 |
| CON | 8 | 8 | 0 |
| PM | 8 | 8 | 0 |
| OPS | 9 | 9 | 0 |
| UP | 9 | 9 | 0 |
| Sum / average | 105 / 8.08 | 105 / 8.08 | 0 |

The sum is unchanged: DSGN's gain (the 24-H census/Metrics completions
landed) is offset by UXW's drop (the stale golden/screenshot truthfulness
defect). The remaining profile is unusually flat — eleven roles sit at 8
or 9, the two 7s are A11Y (score-capped by the still-unrun manual pass
scope) and UXW (the P2 above).

## 2. Totals

45 canonical findings: P0 0 · P1 0 · P2 2 · P3 43. The thirteen papers
file 50 findings raw (P2 2 · P3 48); cross-role duplicates are glued into
one canonical finding here, counted once under its primary role with
cross-references from the duplicate chairs: F25-QA-01 into F25-PM-01
(flaky renewal evidence is prose-defined but machine-unverified);
F25-PERF-02 and the prose parts of F25-QA-05 into F25-DOCS-01 (plural-leg
and stale fresh-process prose in PERF/EXECUTED outside the RELEASE-only
ban; QA-05's dead-branch part stays F25-QA-05); F25-PM-06 into F25-DOCS-02
(the UPSTREAM ahead-count stales within the day it is refreshed);
F25-QA-06 into F25-PERF-05 (FreshProbe budget calibration: test loose
budgets vs recorder sanity); F25-CON-04 into F25-PM-03 (phrase gates check
the sentence, not the value — PATCH justification and the analyzer-pin
record). Per-role counts in §3 are the as-filed paper counts. Committed
gates at base: totals 832, LogicTests 97 (derived in both gates),
classifier suite 98 tests, verifier suite 19 tests, snapshot-only
inventory 154, exported universe 251, theme consts 488, coverage floor
64.0, PERF recording run 52957570639 @ `624fc5f` (coverage 67.3 quoted,
counts 832/97), resx 21 files.

## 3. Findings by role

### ARCH — 8/10 (as filed: P3 6)

- F25-ARCH-01 (P3) — `check()` remainder is 174 lines with two phases
  still inline and two output mechanisms.
- F25-ARCH-02 (P3) — `_perf_problems` is the new 395-line god-function:
  five sub-phases welded inside the extracted phase.
- F25-ARCH-03 (P3) — `_snapshot_problems` is 176 lines over four
  independent gates; the waiver note prints outside the phase contract.
- F25-ARCH-04 (P3) — snapshot-only triage computes (14+103+37=154) but
  the breakdown is not machine-pinned.
- F25-ARCH-05 (P3) — `Crystal.UI.LogicCore` is a phantom link-project:
  the test-to-src/template boundary is invisible in the project graph.
- F25-ARCH-06 (P3) — `SideNavigation` dedup is closed, but the single
  name mechanism is still wired by manual subclass calls in a
  1,388-line god-class.

### DSGN — 8/10 (as filed: P3 1)

- F25-DSGN-01 (P3) — the `Metrics.xaml` enumeration still does not name
  the `SpinDuration` 1.0 s defaults (x2), `ShadowAnimationDuration`
  180 ms, or the ToolTipAssist close floor 60 (residual of the 24-H
  enumeration completion).

### CMP — 8/10 (as filed: P3 5)

- F25-CMP-01 (P3) — the next numeric-DP layer (presenter/panel/offset
  DPs) has no set-time validators; consumers clamp with `Math.Max(0, ...)`
  only, so NaN passes into geometry, or multiply the raw value.
- F25-CMP-02 (P3) — `PasswordBoxAssist.Sync` queued focus-restore has no
  `IsLoaded`/visibility recheck at dispatch.
- F25-CMP-03 (P3) — clipboard retry paths are asymmetric: `ClipboardCopy`
  catches only COM/External, the DialogHost click path is not wrapped.
- F25-CMP-04 (P3) — the 84-site validate inventory is still
  shape-dependent: lambda validators and non-final arguments are
  invisible to both assertions.
- F25-CMP-05 (P3) — `AddCornerRadiusConverter` parameter and
  `ElevationRadiusConverter.Multiplier` pass NaN/Infinity through.

### A11Y — 7/10 (as filed: P3 2)

- F25-A11Y-01 (P3) — the "Who draws the focus" table in
  `docs/A11Y-FOCUS.md` is incomplete: Slider, ToggleButton, the ListBox
  template and ScrollBar are missing.
- F25-A11Y-02 (P3) — ScrollBar repeat-button non-focusability has no
  runtime pin, unlike Slider (the Slider fact from 22-F has no twin).

### QA — 8/10 (as filed: P3 6; canonical primaries below)

- F25-QA-02 (P3) — harvest prints the pinned golden total but does not
  enforce it; the `copied=` line mixes 110 baselines + 6 parity docs.
- F25-QA-03 (P3) — the `RunVisual` inventory pins call sites, not the
  wrapper's semantics; the detector misses a newline before `(`.
- F25-QA-04 (P3) — the theme-restore scope boundary is recorded (24-G)
  but the out-of-scope themed census (21 files) is not pinned.
- F25-QA-05 (P3) — dead gate branch: the `low<TAB>net10` rows form has
  no rows and single-leg loop machinery survives (its plural/stale-prose
  parts ride F25-DOCS-01); F25-QA-01 rides F25-PM-01 and F25-QA-06 rides
  F25-PERF-05.

### PERF — 8/10 (as filed: P3 5; canonical primaries below)

- F25-PERF-01 (P3) — the SetTheme watch trigger exists in three
  formulations and its state lives only in recorder stdout and commit
  messages.
- F25-PERF-03 (P3) — the currency gate does not count the FreshProbe /
  LogicTests / LogicCore measurement projects themselves.
- F25-PERF-04 (P3) — residual: the gate does not parse prose segment
  values (counts sentence, large-shape "min of 3").
- F25-PERF-05 (P3, canonical incl. F25-QA-06) — recorder FreshProbe
  sanity (30 s/60 s) is detached from the test loose budgets
  (2/5/5/10 s, themselves 9–13x the recordings), and ranges are not
  checked at all; F25-PERF-02 rides F25-DOCS-01.

### I18N — 9/10 (as filed: P3 3)

- F25-I18N-01 (P3) — the headline token equality pin lives only in a WPF
  test; bump `--check` does not verify equality and does not see the
  `2025.5` token.
- F25-I18N-02 (P3) — the UK-spelling gate covers 5 stems in 6 files;
  living docs outside the list and forms outside the regex are unseen.
- F25-I18N-03 (P3) — the exception-detail separator in
  `CrystalErrorDialog` is hardcoded English, user-visible in all
  cultures.

### UXW — 7/10 (as filed: P2 1 · P3 4)

- F25-UXW-01 (P2) — golden and README screenshot show the old text
  version (1.41.1) while live/source announce 2.2.21; the parity guard
  and the golden tolerance mask the drift.
- F25-UXW-02 (P3) — the README promises High Contrast checking in the
  demo, but the live demo cannot switch High Contrast.
- F25-UXW-03 (P3) — residual: non-Browse feedback still goes silent
  outside a `CrystalWindow`, and the Browse fallback permanently
  overwrites the button's original ToolTip.
- F25-UXW-04 (P3) — guard-shape residual: the drawer pin lives only
  under `#if CRYSTAL_GOLDENS`, and the shell golden still forces Home.
- F25-UXW-05 (P3) — `Every_demo_view_has_a_scene` does not pin page
  reachability from the catalog: a dead page passes legally.

### DOCS — 8/10 (as filed: P3 2)

- F25-DOCS-01 (P3, canonical incl. F25-PERF-02 and the prose parts of
  F25-QA-05) — plural-leg terminology (`per-TFM`, `every leg`) and the
  stale FreshProbe caveat live in PERF/EXECUTED outside the
  RELEASE-only gate ban (third partial sweep).
- F25-DOCS-02 (P3, canonical incl. F25-PM-06) — the UPSTREAM recount
  anchor trails HEAD by 33 commits on the same "Last checked" day; the
  anchored ahead-count form stales within the day and on every iteration.

### CON — 8/10 (as filed: P3 4; canonical primaries below)

- F25-CON-01 (P3) — `docs/RELEASE.md` publish floor still promises
  `>= v1.3.7` (and `>= v1.2.0` snupkg), two floors below the executable
  `>= v2.0.0`.
- F25-CON-02 (P3) — the verifier pins Nice3point count+ids but not the
  purl versions: a distinct-version swap verifies at exit 0.
- F25-CON-03 (P3) — verifier mutant coverage holes: four asserts have
  no failing test, and one leniency (duplicate `dependsOn` edge)
  passes; F25-CON-04 rides F25-PM-03.

### PM — 8/10 (as filed: P2 1 · P3 5; canonical primaries below)

- F25-PM-01 (P2, canonical incl. F25-QA-01) — flaky renewal: the
  observing-run-id home is defined, but no gate verifies it and the
  execution is untested.
- F25-PM-02 (P3) — pause-decision helper: the content floor is 11 filler
  characters and there is no freshness horizon (the recorded 2026-12-31
  github-only decision itself satisfies it substantively).
- F25-PM-03 (P3, canonical incl. F25-CON-04) — phrase gates check the
  sentence, not the value: PATCH "documented" anywhere in the section
  satisfies the duty, and the analyzer record accepts `stays 0.0.1`.
- F25-PM-04 (P3) — support expiry 2027-03-29 is not mechanized; the
  hotfix topology vs "1.x gets security fixes" is unresolved in text
  (backport exception is an owner decision).
- F25-PM-05 (P3) — bus factor 1 is concentrated on owner-only identities
  in four places at once (owner-decision item, no agent slice).
- F25-PM-06 rides F25-DOCS-02 (see DOCS).

### OPS — 9/10 (as filed: P3 3)

- F25-OPS-01 (P3) — `gen-locks.yml` is the only workflow without
  `concurrency`.
- F25-OPS-02 (P3) — CodeQL on the same SHA: run-selection pollution is
  not documented in the harvest runbook.
- F25-OPS-03 (P3) — the "same SDK build" comment is stronger than
  `rollForward: latestFeature` guarantees.

### UP — 9/10 (as filed: P3 2)

- F25-UP-01 (P3) — UPSTREAM step 1 promises a diff of open PR heads but
  gives no fetch command for them; pull refs live outside the
  heads-refspec.
- F25-UP-02 (P3) — UPSTREAM step 2 names snapshot/goldens/CI but not the
  harvest generated files and resx parity every src-touching train
  requires. Recount at base (UP paper, this audit): HEAD `4e54722` is
  843 ahead of `db199fa` / 956 files / +121,755/-33,616 (A669/M237/D50),
  differing 287/327 files (src 276/313); upstream new commits since
  `db199fa`: 0.

## 4. Slice plan (round 25)

- **25-A PM checker hardening (PATCH, tools/tests/docs; land first)** —
  F25-PM-01 (canonical, incl. F25-QA-01), F25-PM-02, F25-PM-03
  (canonical, incl. F25-CON-04), F25-PM-04 (docs half): the bump gate
  requires the observing run id in the train CHANGELOG section when a
  flaky until-version is reached/renewed, with an e2e negative fixture;
  the CI gates parser validates the until format and warns on
  recovered-flaky; pause-helper content floor and freshness horizon
  strengthened; PATCH justification requires "documented" in the same
  bullet as the trigger and the analyzer record binds the stated
  version to the `Directory.Build.props` pin (classifier 98 → ~100);
  support-expiry text mechanized where the checker can see it. This
  slice makes the 2.3.0 train safe to run in github-only mode (the
  2026-12-31 decision is already recorded) before any MINOR-forcing
  slice below. No PERF expected (tools/docs only).
- **25-B CMP numeric guards (PATCH*, src/tests)** — F25-CMP-01,
  F25-CMP-02, F25-CMP-03, F25-CMP-04, F25-CMP-05, F25-A11Y-02:
  set-time validators for the presenter/panel/offset DP layer (NaN
  rejected, documented sentinels preserved — the 24-D shape: validators
  without snapshot-segment changes, inventory pin re-synced), the
  `PasswordBoxAssist.Sync` IsLoaded recheck, the DialogHost clipboard
  retry wrap, lambda-validator visibility in the 84-site inventory,
  converter finite clamps, and the ScrollBar repeat-button runtime pin
  twin of the Slider fact. Dependency: PERF re-record (src/test inputs
  move); LogicTests/net10 name harvest only if facts are added. *PATCH
  only while no snapshot segment changes — if the classifier demands
  MINOR, stop: the recorded github-only pause decision (2026-12-31)
  satisfies the pause gate, but stamp #30 and the flaky renewal
  execution (25-A) remain prerequisites.
- **25-C UXW demo truth (PATCH, demo/tests/goldens)** — F25-UXW-01 (P2),
  F25-UXW-02, F25-UXW-03, F25-UXW-04, F25-UXW-05: regenerate the card
  baselines (views + views-dark, plus a check of dialoghost/snackbar
  scenes for visible version strings) from the Windows golden leg and
  copy `docs/3.png` from the new golden in the same commit; add the
  bump-tool/RELEASE runbook step "announcement strings changed → golden
  refresh required" naming the four announcement files; align the
  README High Contrast claim with the demo (correct the claim or add
  the switch); fix Browse-fallback ToolTip preservation and non-Browse
  feedback silence; move the drawer XAML pin into LogicTests; pin demo
  page reachability from the catalog. Dependency: golden harvest from
  CI artifacts (`--copy-goldens` fail-closed parity); PERF re-record if
  demo/test inputs move the currency guard.
- **25-D PERF/QA watch and harvest hardening (PATCH, tools/tests)** —
  F25-PERF-01, F25-PERF-03, F25-PERF-04, F25-PERF-05 (canonical, incl.
  F25-QA-06), F25-QA-02, F25-QA-03, F25-QA-04, F25-QA-05 (dead-branch
  part): one durable home and formulation for the SetTheme watch state;
  FreshProbe/LogicTests/LogicCore added to the currency counted-input
  patterns; prose segment values parsed by the gate (counts sentence,
  large-shape min-of-3); FreshProbe budgets tightened toward ~3x the
  recorded maxima at the next harvest with recorder sanity aligned and
  ranges checked; harvest enforces the pinned golden total (exit 2 on
  mismatch) and prints baselines/parity copies separately; `RunVisual`
  wrapper body pinned and the detector taught newline-before-`(`; the
  21-file out-of-scope theme census pinned; the dead `low<TAB>net10`
  branch and single-leg loop machinery commented or removed.
  Dependency: PERF re-record from the slice CI run (counted inputs move).
- **25-E ARCH decomposition (PATCH, tools/comments/docs)** — F25-ARCH-01,
  F25-ARCH-02, F25-ARCH-03, F25-ARCH-04, F25-ARCH-05, F25-ARCH-06:
  `check()` remainder phases unified behind one output mechanism;
  `_perf_problems` split into its five sub-phases; `_snapshot_problems`
  split per gate with the waiver note returned through the phase
  contract instead of printing; the EXECUTED triage breakdown
  (14+103+37) machine-pinned beside
  `NameReferencedCoverageInventoryTests`; the LogicCore phantom link
  made visible in the project-graph docs; SideNavigation subclass-call
  wiring documented at the call sites. No behavior change; classifier
  suite and net10 compile as characterization. No PERF expected unless
  src comment edits trip currency (then re-record).
- **25-F Docs, contracts, i18n, ops and upstream hygiene (PATCH,
  docs/tools/src-comment)** — F25-DOCS-01 (canonical, incl. F25-PERF-02
  and F25-QA-05 prose parts), F25-DOCS-02 (canonical, incl. F25-PM-06),
  F25-CON-01, F25-CON-02, F25-CON-03, F25-I18N-01, F25-I18N-02,
  F25-I18N-03, F25-A11Y-01, F25-DSGN-01, F25-OPS-01, F25-OPS-02,
  F25-OPS-03, F25-UP-01, F25-UP-02: PERF.md caveat rewritten for
  median-of-3 + loose budgets and the plural-leg ban extended to
  PERF/EXECUTED (`per-TFM`, `every leg`); UPSTREAM recount refreshed at
  the slice commit; RELEASE publish floor synced to the executable
  `>= v2.0.0`; verifier pins Nice3point purl versions and the four
  uncovered asserts gain mutants; headline tokens checked in bump
  `--check`; UK-gate stems/files widened; the `CrystalErrorDialog`
  separator localized (resx parity across 21 files); the focus-draw
  table completed; the Metrics enumeration completed (SpinDuration,
  ShadowAnimationDuration, ToolTip floor 60); gen-locks concurrency;
  CodeQL same-SHA run-selection note in the harvest runbook; SDK
  comment qualified to what `latestFeature` guarantees; UPSTREAM
  steps 1–2 completed (PR-head fetch command, harvest generated files
  and resx parity). Dependency: PERF re-record if the src-touching
  items (Metrics comment, resx) trip currency.

Human items carried (not slices): H1 provision `NUGET_API_KEY` and the
first nuget.org publish (owner deferred 2026-12-31; github-only recorded,
`ALLOW_UNPUBLISHED_RELEASE` stays sensible until then); H2 manual Windows
a11y pass (14-item checklist, `docs/A11Y-FOCUS.md` steps 1–6, still
unrun); H3-adjacent owner decisions embedded above (F25-PM-02 freshness
reaffirmation, F25-PM-04 backport exception, F25-PM-05 bus-factor
identities). No MINOR is scheduled by this plan: every slice is PATCH by
construction unless the classifier proves otherwise at release time, in
which case the recorded 2026-12-31 github-only pause decision satisfies
the pause gate and stamp #30 + flaky renewal (25-A) are the remaining
prerequisites.

## 5. Ship log

- **25-A PM checker hardening** — shipped 2026-12-31 as PATCH 2.2.22: slice `6de9104`, Release `c60e546`, tag `v2.2.22` at `c60e546` (tag run 52976764276 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); the flaky-renewal gate now requires a `run <id>` citation naming the renewed until-version in the reaching MINOR train's CHANGELOG section (e2e fixture carries it; a copy without it fails `--check` on exactly that gate, and the CI gates parser validates the until format and warns on recovered exemptions without failing), pause decisions go stale after 366 days, PATCH citations must sit in the trigger bullet, the analyzer record binds its stated version to the props pin, and the final-1.x support window gained a post-2027-03-29 date gate plus newest-train topology sentences (classifier suite 98 -> 100); slice CI 52975417426 and release CI 52976170950 FULL green (no PERF re-record: tools/docs/CI only, currency guard stayed green).
- **25-B CMP numeric guards** — shipped 2026-12-31 as PATCH 2.2.23: slice `040d8bc` (fix `9977216`, harvest `bc2945d`, PERF `41bd6dc`, allowlist fix `9790e23`), Release `d0e5095`, tag `v2.2.23` at `d0e5095` (tag run 52982048356 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); set-time validators on the presenter/panel/offset DP layer (tree indent sizes, tab spacing, divider gaps, popup offsets, combo drop-down offset; Snackbar slide offset keeps its NaN sentinel), PasswordBoxAssist.Sync dispatch recheck, unified async clipboard retry for DialogHost, converter finite clamps, validate inventory 84 -> 96 with orphan/lambda-slot detection (Snackbar MessageQueue validator renamed into the IsValid shape), ScrollBar repeat-button pin; gates net10 841 / Logic 97 / snapshot-only 150, PERF re-recorded from run 52979473001 (coverage 67.3 quoted); slice CI chain 52978866061 -> 52979473001 -> 52980153725 -> 52980817284 FULL, release CI 52981466741 FULL.
- **25-C UXW demo truth** — shipped 2026-12-31 as PATCH 2.2.24: slice `3c67184` (fix `f5d91b0`, harvest `8e93207`, PERF `2dcfa43`), Release `a39fa76`, tag `v2.2.24` at `a39fa76` (tag run 52986439792 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); card baselines regenerated for the 2.2.23 announcement copy (dialoghost/snackbar actuals byte-identical, checked) with docs/3.png recopied and the RELEASE step-3 golden-refresh runbook added, README High Contrast claim aligned to the live demo, HomeView feedback passing the sender at every call site with ToolTip save/restore, drawer ListView pin mirrored to LogicTests, catalogue reachability fact added; gates net10 842 / Logic 98, PERF re-recorded from run 52984513594 (coverage 67.3 quoted); slice CI chain 52983737475 -> 52984513594 -> 52985099059 FULL, release CI 52985856253 FULL.
- **25-D PERF/QA watch and harvest hardening** — shipped 2026-12-31 as PATCH 2.2.25: slice `20c9278` (PERF `df6a797`), Release `599b4d3`, tag `v2.2.25` at `599b4d3` (tag run 52991134030 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); SetTheme watch state recorded durably in the PERF.md segment (pumped threshold derived 0.9x budget, consecutive-raised budget review), FreshProbe/LogicTests/LogicCore + coverlet.runsettings counted as currency inputs, PERF prose parsed by the gate (rep lists, fresh shape, counts sentence), fresh budgets as named constants tightened to 600/1500/2000/4000 with recorder range sanity, harvest pinned-total enforcement with split baseline/parity reporting (suite 15 -> 16), RunVisual body pin + detector CR/LF + census pin, dead branch/loop comments; gates net10 842 / Logic 98, PERF re-recorded from run 52989059147 (coverage 67.3 quoted, watch clear); slice CI chain 52989059147 -> 52989585950 FULL, release CI 52990378371 FULL.
- **25-E ARCH decomposition** — shipped 2026-12-31 as PATCH 2.2.26: slice `697091c` (PERF `e790027`), Release `38e9567`, tag `v2.2.26` at `38e9567` (tag run 52995864278 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); `check()` MIGRATION/CHANGELOG phases extracted behind one output mechanism, `_perf_problems` split into currency/budget/floor/headroom sub-phases sharing one ordered list with waiver notes on the phase contract, `_snapshot_problems` split into errata/deprecated/inventory helpers (exact strings/order preserved, classifier 100 characterization green), EXECUTED triage 14+100+36 machine-pinned beside `NameReferencedCoverageInventoryTests`, LogicCore phantom link documented in CONTRIBUTING, SideNavigation subclass-call contract documented at definition and both call sites; gates net10 842 / Logic 98, PERF re-recorded from run 52993695101 (coverage 67.3 quoted, watch clear); slice CI chain 52993695101 -> 52994334343 FULL, release CI 52995085531 FULL.
- **25-F Docs, contracts, i18n, ops and upstream hygiene** — shipped 2026-12-31 as PATCH 2.2.27: slice `b29545f` (fix `8ec3683`, PERF `c7fbcfe`), Release `7316e06`, tag `v2.2.27` at `7316e06` (tag run 53001173014 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); PERF fresh-process caveat rewritten for median-of-3 plus loose smoke budgets (600/1500/2000/4000) with the plural-leg ban extended to PERF/EXECUTED, UPSTREAM recount refreshed at `7fd9d89` (868 ahead, 962 files) with PR-head fetch and sync guard list, RELEASE publish floor synced to >= v2.0.0 and CodeQL same-SHA run selection documented, verifier pins Nice3point versions 2025.4.60/2027.4.0 plus duplicate-edge and Templates content-only asserts (suite 19 -> 26), headline token equality and widened UK stems/files in bump --check (suite 100 -> 101), CrystalErrorDialog inner-exception separator localized in all 21 resx files through internal CrystalStrings accessors (no public API change; first slice run 52998519063 failed only the Get-literal bijection pin, fixed by `8ec3683`), focus table completed, Metrics enumeration completed, gen-locks concurrency, SDK comment qualified to the latestFeature resolution; gates net10 842 / Logic 98, PERF re-recorded from run 52999236430 (coverage 67.4 quoted, watch clear); slice CI chain 52998519063 -> 52999236430 -> 52999861392 FULL, release CI 53000544899 FULL. Round 25 is complete with this slice.
