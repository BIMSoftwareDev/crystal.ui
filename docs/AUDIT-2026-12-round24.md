# Audit round 24 — 2026-12-30 (base `b9bee43`, post-2.2.12)

Thirteen-role read-only audit at `develop` HEAD `b9bee43` (the round-23
ship-log commit), after round 23 shipped end to end (slices 23-A to 23-I,
PATCHes 2.2.4 through 2.2.12): single `net10.0-windows` asset, one CI leg,
goldens 25 scene + 85 non-scene, upstream byte-static at `db199fa`. All
thirteen role papers were delegated (ARCH, DSGN, CMP, A11Y, QA, PERF, I18N,
UXW, DOCS, CON, PM, OPS, UP) and are kept at `/tmp/audit24/F24-<ROLE>.md`.
Round-23 closures were re-verified by every role at HEAD against code, not
against the journal; residuals are re-filed below as F24 findings rather than
silently dropped. Fork divergence at base: 805 commits ahead of `db199fa`,
0 behind (upstream zero drift re-proved live by ls-remote; see F24-UP-01).
Carried tails re-verified still-open: first nuget.org publish (both fork ids
still 404; `NUGET_API_KEY` still absent; stamp #29 consumed by 2.2.0) and the
manual Windows accessibility pass (still human-owned and unrun; its
machine-side scope remains the 14-item checklist in `docs/A11Y-FOCUS.md`).

Base inventory at `b9bee43` (commands, this audit): `src` 474 files,
`tests` 204, `docs` 146; code/doc lines (cs+xaml+md+py) src 89,748, tests
25,454, docs 10,414; extensions cs 430, xaml 123, md 136 (src/tests/docs/
tools/samples/templates partition), py 15, resx 21, csproj 9; root
`README*.md` 13 files. Committed gates at base: net10 tests 830,
LogicTests 96, classifier suite 98 tests, verifier suite 17 tests,
snapshot-only inventory 154, exported universe 251, theme consts 488,
coverage floor 64.0, PERF recording run 52826999427 @ `5eb1309`
(coverage 67.28).

No P0 or P1 findings: the round-23 P1 (F23-PM-01 pause governance) is closed
mechanically by slice 23-A, and its remaining half is the owner's dated
decision (H3 below), not a code defect. One P2, in the demo shell rather than
the library: F24-UXW-01 (the production shell can start with no page selected
because the constructor's `SelectedIndex = 0` is a no-op and `SelectedItem`
stays null; the shell golden masks it by forcing the selection in the test).
The main agent personally re-verified this P2, the triage-arithmetic defect
(F24-CON-01) and the stale upstream ahead-count (F24-UP-01) by direct
reading/commands before consolidation; every consolidated finding carries
file:line evidence from its role paper.

## 1. Scores (round 23 → round 24)

| Role | Round 23 | Round 24 | Delta |
| --- | ---: | ---: | ---: |
| ARCH | 7 | 8 | +1 |
| DSGN | 7 | 7 | 0 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 7 | 8 | +1 |
| PERF | 7 | 8 | +1 |
| I18N | 8 | 9 | +1 |
| UXW | 7 | 8 | +1 |
| DOCS | 7 | 8 | +1 |
| CON | 7 | 8 | +1 |
| PM | 7 | 8 | +1 |
| OPS | 8 | 9 | +1 |
| UP | 8 | 9 | +1 |
| Sum / average | 95 / 7.31 | 105 / 8.08 | +10 |

## 2. Totals

34 canonical findings: P0 0 · P1 0 · P2 1 · P3 33. The thirteen papers file
42 findings raw (P2 1 · P3 41); cross-role duplicates are glued into one
canonical finding here, counted once under its primary role with
cross-references from the duplicate chairs: F24-ARCH-02 and F24-DOCS-02 into
F24-CON-01 (EXECUTED-COVERAGE triage arithmetic 14 + 99 + 43 = 156 against
the 154 pin); F24-PM-03 into F24-UP-01 (stale upstream ahead-count in
present-tense prose); F24-QA-02 and F24-PM-04 into F24-DOCS-01 (RELEASE.md
harvest prose plural-leg residue); F24-QA-01 into F24-PM-02 (flaky renewal
evidence home at the 2.3.0 cliff); F24-PERF-01 into F24-QA-06 (SetTheme thin
margin at the 23-I recording); F24-PERF-02 into F24-QA-07 (FreshProbe
single-sample calibration). Per-role counts in §3 are the as-filed paper
counts. Committed gates at base: totals 830, LogicTests 96 (derived in both
gates), classifier suite 98 tests, verifier suite 17 tests, snapshot-only
inventory 154, exported universe 251, theme consts 488, coverage floor 64.0,
PERF recording run 52826999427 @ `5eb1309` (coverage 67.28, quoted 67.3),
resx 21 files.

## 3. Findings by role

### ARCH (8/10) — 0 P2 · 5 P3 as filed

- **F24-ARCH-01 (P3)** — `check()` after the 23-I extractions is a 359-line
  remainder with 46 `ok = False` sites still communicating through one local
  flag; the stamps/PERF phases proved the pattern, the snapshot-classification
  phase is the next extraction candidate. Slice 24-I.
- **F24-CON-01 (canonical, incl. F24-ARCH-02, F24-DOCS-02)** — see CON below
  (triage arithmetic).
- **F24-ARCH-03 (P3)** — the 23-I funnel pointers are grouped by kind, not
  per type; six pure shapes remain in the behavioral list with no
  exercising test named. Slice 24-I (gradual, with ARCH-01).
- **F24-ARCH-04 (P3)** — "mirroring NavigationRail" comments in base
  `SideNavigation` are stale after the 23-G deduplication made the rail the
  delegator. Slice 24-H (comment-only).
- **F24-ARCH-05 (P3)** — the god-project acceptance record omits the fifth
  project reference (`Crystal.UI.FreshProbe`, scenario exe from 23-D).
  Slice 24-H (docs line).

### DSGN (7/10) — 0 P2 · 2 P3

- **F24-DSGN-01 (P3)** — bare-integer `Task.Delay(20)`/`Thread.Sleep(20)`
  pacing escapes the C# motion census the same way the PopupBox forms did
  before 23-H. Slice 24-H.
- **F24-DSGN-02 (P3)** — `Metrics.xaml` still does not enumerate the
  DrawerHost 0.25 reversal floor and the ToolTipAssist 0.7 close scale
  (documentation remainder of F23-DSGN-02). Slice 24-H.

### CMP (8/10) — 0 P2 · 4 P3

- **F24-CMP-01 (P3)** — min/max length DPs feeding layout still lack set-time
  validators: `ThumbMinLength` (only just consumed in 23-G), the
  `FieldMinHeight` twins, `MaxDropDownWidth`. Slice 24-D (classifier-verified
  per item; any `[dp:]` segment movement is a snapshot harvest).
- **F24-CMP-02 (P3)** — `ValidationErrorAnnouncer` entry cycle still clears
  the presenter after unload; the 23-G `IsLoaded` guard covers only the
  restore half. Slice 24-D.
- **F24-CMP-03 (P3)** — `DataGridAssist` empty-state TextBlock twin restores
  captured text on the catch path with no `IsLoaded` guard, inconsistent
  with the presenter branch fixed in the same 23-G slice. Slice 24-D.
- **F24-CMP-04 (P3)** — set-time validators are invisible to both pinned
  inventories: the snapshot prints no validate segment, and the
  validate-callback inventory counts a literal token method-group
  registrations never emit. Slice 24-D (with CMP-01).

### A11Y (7/10) — 0 P2 · 1 P3

- **F24-A11Y-01 (P3)** — the zero-missing pass resets the retry count but not
  the traced flag, so a second ghost cohort in the same loaded lifetime
  exhausts its 25 retries silently (residual of the 23-G retry fix).
  Slice 24-E. The manual Windows pass (H2) remains human-owned; its
  checklist scope in `docs/A11Y-FOCUS.md` is unchanged.

### QA (8/10) — 0 P2 · 7 P3 as filed

- **F24-PM-02 (canonical, incl. F24-QA-01)** — see PM below (flaky cliff
  evidence home).
- **F24-DOCS-01 (canonical, incl. F24-QA-02, F24-PM-04)** — see DOCS below
  (RELEASE harvest prose).
- **F24-QA-03 (P3)** — `harvest_ci.copy_goldens` parity sync is fail-open and
  unchecked on count; `find_trx` still silently takes the first sorted TRX.
  Slice 24-C (tooling with CON-02).
- **F24-QA-04 (P3)** — `RunVisual` adoption at the visual choke points is
  complete today but pinned by nothing (341 unbounded `Run(` sites remain by
  design). Slice 24-G (pin alongside PERF watch hardening) or 24-C.
- **F24-QA-05 (P3)** — the brace-tracked theme-restore inventory stops at the
  `Visual/` boundary; themed tests outside it are unenforced. Slice 24-G.
- **F24-QA-06 (canonical, incl. F24-PERF-01) (P3)** — SetTheme watch: at the
  23-I recording the pumped minima sit at 134.1/131.6 ms against the 150 ms
  budget (headroom 1.1×) and min-of-5 masks individual reps over the 100 ms
  sub-budget tail. Slice 24-G (watch trigger recorded; no budget change
  without a distribution).
- **F24-QA-07 (canonical, incl. F24-PERF-02) (P3)** — FreshProbe remains
  single-sample report-only behind a 120 s smoke bound with no calibration
  trigger despite multiple recordings now existing (±25-40% spread).
  Slice 24-G.

### PERF (8/10) — 0 P2 · 4 P3 as filed

- **F24-PERF-01 / F24-PERF-02** — glued into F24-QA-06 / F24-QA-07 above.
- **F24-PERF-03 (P3)** — residue of F23-PERF-05: 2-dp sub-millisecond values
  are recorder formatting over 1-dp source data ("3750.0×" cascade headroom
  is still a quantization artifact). Slice 24-G.
- **F24-PERF-04 (P3)** — latent pin gaps in the 23-B methodology pin: rep
  count, the HC alloc cell and the sub-budget quote are pinned by prose and
  labels, not asserts. Slice 24-G.

### I18N (9/10) — 0 P2 · 1 P3

- **F24-I18N-01 (P3)** — the headline token pin still does not cover the
  `net10.0-windows`/`2025.5` tokens (content fixed in 23-F, guard not
  extended). Slice 24-B (docs tails, with the pin extension).

### UXW (8/10) — 1 P2 · 2 P3

- **F24-UXW-01 (P2)** — the production demo shell can start with no page
  selected: the constructor's `SelectedIndex = 0` is a no-op (`SelectedItem`
  stays null on a returning-at-Home launch), and the shell golden masks it
  by forcing the selection in the test — the 23-C fix reached the harness,
  not the view model. Slice 24-A.
- **F24-UXW-02 (P3)** — the Browse fallback still fails silently outside a
  `CrystalWindow`; the "fail loudly" comment is unreachable in a standalone
  host. Slice 24-A.
- **F24-UXW-03 (P3)** — the drawer-filter guard is VM-level only: no view
  click through a filtered container and no pin on the absence of a
  `SelectedIndex` binding in XAML. Slice 24-A.

### DOCS (8/10) — 0 P2 · 3 P3 as filed

- **F24-DOCS-01 (canonical, incl. F24-QA-02, F24-PM-04) (P3)** — RELEASE.md
  harvest prose still carries plural-leg residue the living-doc gate does
  not ban (incl. step 6 "sorted per-TFM name lists"), and the runbook never
  mentions `--copy-goldens`. Slice 24-B.
- **F24-DOCS-02 / F24-ARCH-02** — glued into F24-CON-01 below.
- **F24-DOCS-03 (P3)** — the UK-spelling gate's file set still omits
  `templates/README.md` (the F23-DOCS-06 recommendation half-applied:
  content gated by tests, not by the spelling scan). Slice 24-B.

### CON (8/10) — 0 P2 · 3 P3

- **F24-CON-01 (canonical, incl. F24-ARCH-02, F24-DOCS-02) (P3)** —
  EXECUTED-COVERAGE triage prose no longer adds up: 14 event-args + 99 other
  + 43 behavioral = 156 against the pinned 154 (23-I synced 41->43 without
  decrementing the shape-only remainder; the "other" bucket should be 97).
  Slice 24-B (docs arithmetic, with DOCS-01).
- **F24-CON-02 (P3)** — the publish verifier pins every SBOM subset exactly
  but never the total shape: 13 components / 2 dependency entries; an
  inserted component or dependency entry passes at exit 0. Slice 24-C.
- **F24-CON-03 (P3)** — the 23-H plain-net10 sweep left one trailing clause:
  "the goldens stay net8-only" in `TemplatePaneViewModelTests.cs:1`.
  Slice 24-B.

### PM (8/10) — 0 P2 · 5 P3 as filed

- **F24-PM-01 (P3)** — `_pause_decision_ok` accepts boilerplate content, a
  `published` outcome word in the wrong slot, and any past date; only
  label/outcome-presence/date-not-in-the-future are mechanical. The decision
  itself remains the owner's (H3); this is the checker's remaining softness.
  Slice 24-F.
- **F24-PM-02 (canonical, incl. F24-QA-01) (P3)** — the flaky-renewal
  decision is staged in RELEASE.md step 3, but the required observing run id
  has no defined home and no gate checks it; all 23 rows still expire
  together at 2.3.0 with no per-row evidence field. Slice 24-F (home +
  gate recorded; execution rides the 2.3.0 train, H3-adjacent).
- **F24-PM-03 / F24-ARCH-02(DOCS side)** — glued into F24-UP-01 below.
- **F24-PM-04** — glued into F24-DOCS-01 above.
- **F24-PM-05 (P3)** — PATCH justification stems widened in 23-A, but
  synonym paraphrases (raises/refused/validates) still bypass; step-2 prose
  states a semantic duty the stem list only approximates. Slice 24-F.

### OPS (9/10) — 0 P2 · 3 P3

- **F24-OPS-01 (P3)** — the manual-publish workflow input example still shows
  a pre-floor tag (`v1.2.0`) under the honest >=2.0.0 floor from 23-H.
  Slice 24-B.
- **F24-OPS-02 (P3)** — `gen-locks.yml` is the sole remaining floating-SDK
  leg (F23-OPS-05 residual narrowed to the manual lock-regeneration leg).
  Slice 24-C (with CON-02), or recorded acceptance.
- **F24-OPS-03 (P3)** — the Dependabot header claim "every project directory
  is listed" is false for `tests/Crystal.UI.FreshProbe`. Slice 24-B.

### UP (9/10) — 0 P2 · 1 P3

- **F24-UP-01 (canonical, incl. F24-PM-03) (P3)** — the anchored divergence
  in `docs/UPSTREAM.md` is honest at `34c61ef` (783 commits, anchor printed)
  but re-staled at HEAD by +22 commits (805 ahead, re-counted this audit);
  the Last-checked bullet repeats "783 ahead" without the anchor qualifier
  and both record dates lag the re-probe by one day. Slice 24-B (recount at
  the slice commit, dates aligned).

## 4. Slice plan (round 24)

- **24-A Demo shell start selection (PATCH, demo/tests)** — F24-UXW-01 (P2),
  F24-UXW-02, F24-UXW-03: production VM selects Home for real (not via the
  no-op `SelectedIndex = 0`), Browse fallback fails loudly or is honestly
  scoped in a standalone host, drawer-filter guard gains a view-level fact
  and an XAML no-SelectedIndex-binding pin. Dependency: possible shell
  golden harvest if the forced-in-test selection and the production-consistent
  selection render differently; PERF re-record only if test inputs change
  the currency guard.
- **24-B Docs tails (PATCH, docs)** — F24-DOCS-01 (canonical, incl.
  F24-QA-02, F24-PM-04), F24-CON-01 (canonical arithmetic), F24-DOCS-03,
  F24-CON-03, F24-OPS-01, F24-OPS-03, F24-UP-01 (canonical, incl. F24-PM-03),
  F24-I18N-01 (pin extension): RELEASE harvest prose singular-leg completion
  + `--copy-goldens` runbook line, triage arithmetic 14+97+43=154, UK gate
  file set extended to the template README, trailing net8-only clause,
  publish input example at/above the floor, Dependabot header truth,
  UPSTREAM recount at the slice commit with aligned dates. No PERF expected
  (docs only; the currency guard watches measurement inputs).
- **24-C Verifier total shape + gen-locks SDK (PATCH, tools/ci)** —
  F24-CON-02, F24-OPS-02, F24-QA-03: verifier asserts the total SBOM shape
  (13 components / 2 dependency entries) with inserted-entry mutants,
  `harvest_ci` parity sync fails closed with a count assert and `find_trx`
  ambiguity is explicit, gen-locks leg pinned via `global-json-file` or its
  floating choice recorded at the site. Verifier suite grows; pin syncs in
  ci.yml/tools are deliberate harvests, not silent edits.
- **24-D Library guards batch 2 (PATCH expected — classifier-verified per
  item, library/tests)** — F24-CMP-01..04: set-time validators for the
  remaining length DPs, announcer/DataGrid unload-guard completion, and
  validator visibility in the pinned inventories. Version risk: any new
  `[dp:]` validate segment is a snapshot addition — a PATCH carrying it
  follows the 23-G precedent only if the classifier passes it; otherwise
  the item rides the 2.3.0 train (H3). Dependencies: snapshot harvest if
  segments move; PERF re-record (library sources change).
- **24-E A11Y retry traced flag (PATCH, library/tests)** — F24-A11Y-01:
  reset the traced flag with the count on a zero-missing pass so a second
  ghost cohort in one loaded lifetime traces instead of exhausting silently;
  fact with two sequential ghost cohorts. No API/snapshot change expected.
- **24-F PM mechanics (PATCH, tools/docs)** — F24-PM-01, F24-PM-05,
  F24-PM-02 (canonical): pause-decision content hardening within what the
  checker can mechanically prove, PATCH-justification synonym stems
  (raises/refused/validates) added deliberately, and a defined home + gate
  for the flaky observing run id. Execution of the renewal itself rides the
  2.3.0 train and stays owner-tied (H3); no MINOR ships from this slice.
- **24-G PERF/QA watch hardening (PATCH, tools/tests)** — F24-PERF-03,
  F24-PERF-04, F24-QA-04, F24-QA-05, with F24-QA-06/F24-QA-07 (canonical,
  incl. F24-PERF-01/02) recorded as watch triggers: sub-ms headroom
  quantization made honest, methodology pin gaps asserted (rep count,
  HC alloc cell, sub-budget quote), RunVisual-only and theme-restore
  inventories pinned at their surfaces, SetTheme/FreshProbe calibration
  triggers recorded against the existing distributions. Dependency: PERF
  re-record if test inputs change; no budget raised on one recording.
- **24-H Pins completion (PATCH, tests/docs/comments)** — F24-DSGN-01,
  F24-DSGN-02, F24-ARCH-04, F24-ARCH-05: Task.Delay/Sleep bare-integer census
  kinds, Metrics enumeration of the 0.25 floor and 0.7 close scale,
  NavigationRail-mirroring comments refreshed, CONTRIBUTING acceptance line
  corrected to five project references. Comment/test-only; no shipped values
  change.
- **24-I Architecture remainder (PATCH, tools/docs/tests; deferrable)** —
  F24-ARCH-01, F24-ARCH-03: next `check()` phase extraction (snapshot
  classification) behind the classifier suite, and per-type funnel pointers
  or smoke facts for the six pure shapes still riding the snapshot in the
  behavioral list (each smoke is a pinned-list harvest).

Human-owned items (not slices):

- **H1 — First nuget.org publish** (carried): provision scoped
  `NUGET_API_KEY`, unset `ALLOW_UNPUBLISHED_RELEASE` the same day, dispatch
  Publish for the newest release at or above the >=2.0.0 floor, confirm
  liveness probes, land the `published` stamp.
- **H2 — Manual Windows accessibility pass**: run the 14-item checklist in
  `docs/A11Y-FOCUS.md` steps 1–6 on real Windows and record the log row;
  code-side scope is already the checklist.
- **H3 — Fresh dated owner decision for the 2.3.0 train**: publish (H1) or a
  dated superseding decision recorded in `docs/RELEASE.md` before any MINOR
  ships; slice 23-A mechanizes the form, slice 24-F hardens it, the decision
  itself is the owner's.

## 5. Ship log

- **24-A Demo shell start selection** — shipped 2026-12-31 as PATCH 2.2.13: slice `f614d34`, PERF re-record `277785c` (run 52933543339, coverage 67.18 raw / 67.2 quoted, counts 830/96), Release `477d98a`, tag `v2.2.13` at `477d98a` (tag run 52935260710 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); production shell assigns the restored page item directly in the constructor and in `HomeCommand` instead of the no-op `SelectedIndex = 0`, the Browse fallback surfaces its message as a tooltip when no `CrystalWindow` shell hosts it, and the drawer fact pins the construction-time selection and the ListView wiring (filtered collection, `SelectedItem` only) at the source; slice CI 52933543339 (Test green, Build red on PERF currency), PERF CI 52934252756 and release CI 52934834491 FULL green.
- **24-B Docs tails** — shipped 2026-12-31 as PATCH 2.2.14: slice `97d17dd`, PERF re-record `754a84f` (run 52937083605, coverage 67.16 raw / 67.2 quoted, counts 830/96), Release `1d45778`, tag `v2.2.14` at `1d45778` (tag run 52938778919 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); RELEASE harvest prose singular-leg completion with `--copy-goldens` named and plural-leg residue phrases gate-banned in `_living_doc_problems` (fixture copy list extended with `docs/RELEASE.md` and `templates/README.md` deliberately), EXECUTED triage arithmetic corrected to 14 + 97 + 43 = 154, UK-spelling gate extended to `templates/README.md`, trailing net8-only clause dropped, publish example tag `v2.2.13`, Dependabot FreshProbe entry, UPSTREAM recount at `d4ba734` (810 ahead, 948 files, +121,105/-33,615, anchor and check dates refreshed), headline `net10.0-windows`/`2025.5` tokens pinned in the localization fact; slice CI 52937083605 (Test green, Build red on PERF currency), PERF CI 52937567917 and release CI 52938190238 FULL green.
- **24-C Verifier total shape + gen-locks SDK** — shipped 2026-12-31 as PATCH 2.2.15: slice `6c2418a`, Release `6f8ef23`, tag `v2.2.15` at `6f8ef23` (tag run 52941789881 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); the publish verifier now asserts the total SBOM shape (13 components / 2 dependency entries) with inserted-entry mutants (suite 17 -> 19), `gen-locks.yml` installs the global.json-pinned SDK like every other leg, and the golden harvest fails closed on unrefreshed parity goldens, prints copied vs baselines-on-disk vs the pinned topology total parsed from `BaselineInventoryTests`, and warns on multiple TRX candidates (suite 12 -> 15); slice CI 52940601090 and release CI 52941207927 FULL green (no PERF re-record: tools/CI only, currency guard stayed green).
- **24-D Library guards batch 2** — shipped 2026-12-31 as PATCH 2.2.16: slice `474feff`, harvest `26a58bf`, PERF re-record `c88b90e` + citation fix `399013d` (run 52943389908 at `474feff`, coverage 67.17 raw / 67.2 quoted, counts 832/96), Release `d230422`, tag `v2.2.16` at `d230422` (tag run 52945854603 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); set-time validators for `ThumbMinLength`, both `FieldMinHeight` twins and `MaxDropDownWidth` (+infinity stays the unbounded sentinel), announcer entry `IsLoaded` bail and DataGrid/ComboBox TextBlock twin gates (the documented set-time behavior, no snapshot segment change), validate-callback inventory rewritten to the balanced Register scan with 84 pinned sites (net10 tests 830 -> 832 harvested); slice CI 52943389908 (Test green, Build red on PERF currency, Test gates red on the new names), harvest/PERF CI 52944114811 (Build red on the PERF citation commit, corrected to the run headSha), fix CI 52944644142 and release CI 52945270189 FULL green.
- **24-E A11Y retry traced flag** — shipped 2026-12-31 as PATCH 2.2.17: slice `23f0afb`, PERF re-record `a63634c` (run 52947349412, coverage 67.23 raw / 67.2 quoted, counts 832/96), Release `b408f11`, tag `v2.2.17` at `b408f11` (tag run 52948890372 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); the synthesized-name traced flag now resets together with the retry counter on a zero-missing pass in `SideNavigation` (shared by `NavigationRail`), so a second ghost cohort in one loaded lifetime traces its bounded-retry exhaustion instead of staying silent, and the mixed realized-and-ghost fact drains a second cohort to pin the repeated trace; slice CI 52947349412 (Test green, Build red on PERF currency), PERF CI 52947831975 and release CI 52948421831 FULL green.
- **24-F PM mechanics** — shipped 2026-12-31 as PATCH 2.2.18: slice `46d6f7e`, Release `bd3707f`, tag `v2.2.18` at `bd3707f` (tag run 52951491897 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); `_pause_decision_ok` now enforces the documented `publish|github-only` enum (a `published` claim belongs to a probed published stamp), rejects trigger-review boilerplate stems as decision content and refuses decision dates before the 2026-12-29 resumption instruction, with demonstrated negatives; the PATCH citation duty gates the synonym stems `rais`/`refus`/`validat` too and the RELEASE step-2 sentence states the stem limitation explicitly; and the flaky observing run id's home is named per renewed row group in the bump train's CHANGELOG bullet (allowlist stays three fields, execution rides the 2.3.0 train); slice CI 52950568531 and release CI 52951041725 FULL green (no PERF re-record: tools/docs only, currency guard stayed green).
- **24-G PERF/QA watch hardening** — shipped 2026-12-31 as PATCH 2.2.19: slice `4822943`, harvest `72ca840` (LogicTests names 96 → 97), PERF `e1dd30a` (run 52953637101 at `4822943`, cov 67.28/67.3, counts 832/97), Release `839a034`, tag `v2.2.19` at `839a034` (tag run 52955657775 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); FreshProbe now spawns 3x cold processes publishing medians + ranges under loose smoke budgets (icons 2000/theme 5000/show 5000/total 10000 ms) with a recorder sanity offender; SetTheme tail pressure warns in the recorder (2+ of 5 reps over the 100 ms sub-budget per direction or pumped minimum over 135 ms) with the 90 ms-two-recordings revisit trigger beside the constant and no budget change on one recording; sub-ms summaries print F2 at the source; rep counts asserted in test and recorder, HighContrast allocation drift row added, sub-budget anchor narrowed to the segment phrase; RunVisual adoption inventory fact bans bare `StaRunner.Run(` in visual files (files ≥10, RunVisual ≥15, detector self-checks); theme-restore inventory widened to the pinned `StartupPerformanceTests.cs` with the remaining boundary recorded; slice CI 52953637101 (names/currency gates red pre-harvest/pre-PERF by design), PERF CI 52954333749 and release CI 52955075416 FULL green.
- **24-H Pins completion** — shipped 2026-12-31 as PATCH 2.2.20: slice `624fc5f`, PERF `e6e8865` (run 52957570639 at `624fc5f`, cov 67.3, counts 832/97; currency refresh because the src comment edits count as measurement inputs), Release `4f5f940`, tag `v2.2.20` at `4f5f940` (tag run 52959414047 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); the C# motion census gains the `Task.Delay(20)`/`Thread.Sleep(20)` semantic retry kinds (33 → 35 entries, LogicTests stayed 97), the `Metrics.xaml` discipline comment enumerates the DrawerHost 0.25 reversal floor (x4) and ToolTipAssist 0.7 close-scale, the three stale mirroring-NavigationRail comments in `SideNavigation` are rewritten past-tense (single base-class mechanism, rail delegates), and the CONTRIBUTING god-project acceptance lists the fifth `Crystal.UI.FreshProbe` reference with its compile-break trigger; slice CI 52957570639 (Build currency red pre-PERF by design), PERF CI 52958272645 and release CI 52958859475 FULL green.
- **24-I Architecture remainder** — shipped 2026-12-31 as PATCH 2.2.21, closing round 24: slice `dce26ff`, Release `f59659b`, tag `v2.2.21` at `f59659b` (tag run 52962458321 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); the snapshot classification/theme consumption is extracted from `check()` into `_snapshot_problems(...)` behind the unchanged 98-case classifier suite (25 appends, shared-ok chains handled, waiver note still prints directly), and the six pure dialog/window shapes are reclassified in `EXECUTED-COVERAGE` as snapshot-only by design (triage 14+103+37=154, pinned 154 list untouched, per-type funnel pointers recorded when a type gains logic); slice CI 52961144769 and release CI 52961750926 FULL green (no PERF re-record or harvest: tools/docs only). Round 24 slices A–I are now all shipped.
