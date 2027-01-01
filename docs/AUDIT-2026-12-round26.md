# Audit round 26 — 2026-12-31 (base `e23a602`, post-2.2.27)

Thirteen-role read-only audit at `develop` HEAD `e23a602` (the round-25
close ship-log), after round 25 shipped end to end (slices 25-A to 25-F,
PATCHes 2.2.22 through 2.2.27): single `net10.0-windows` asset, one CI
leg, goldens 25 scene + 85 non-scene, upstream byte-static at `db199fa`.
All thirteen role papers were delegated (ARCH, DSGN, CMP, A11Y, QA,
PERF, I18N, UXW, DOCS, CON, PM, OPS, UP) and are kept at
`/tmp/audit26/F26-<ROLE>.md`. Round-25 closures were re-verified by every
role at HEAD against code, not against the journal; residuals are
re-filed below as F26 findings rather than silently dropped. Fork
divergence at base: 873 commits ahead of `db199fa`, 0 behind (963 files
changed, +123,337/-33,622 lines, 50 deleted; 287 of 327 upstream files
differing, 276 of 313 `src/` files — the UP paper recount; the printed
anchor in `docs/UPSTREAM.md` still trails at the `7fd9d89` recount,
F26-UP-01). Carried tails re-verified still-open: first nuget.org publish
(the owner decided 2026-12-31 to stay GitHub-only; the dated
pause-decision line for 2.3.0 in `docs/RELEASE.md` is inside its 366-day
freshness window) and the manual Windows accessibility pass (still
human-owned and unrun; scope remains the 14-item checklist in
`docs/A11Y-FOCUS.md`).

Base inventory at `e23a602` (commands, this audit): `src` 10,726 files
under the tree (bin/obj included in the raw count), `tests` 149 `.cs`
files, `docs` 163 files recursive; resx 21 files (neutral + 20 cultures,
39 keys each after F25-I18N-03); root READMEs 13. Committed gates at
base: net10 tests 842, LogicTests 98, classifier suite 101, verifier
suite 26, harvest tool tests 16, workflow bindings 12 (5 skipped),
snapshot-only inventory 150, exported universe 251, theme consts 488,
coverage floor 64.0, PERF recording run 52999236430 @ `8ec3683`
(coverage 67.4 quoted, counts 842/98, watch clear).

No P0 or P1 findings. Two P2s: F26-UXW-01 (REGRESSED F25-UXW-01: the
card goldens and `docs/3.png` again show the stale 2.2.23 announcement
while the live demo announces 2.2.27; the runbook-only remedy from 25-C
was skipped by four consecutive releases because no gate enforces it)
and F26-PM-01 (the flaky-renewal evidence gate shipped in 25-A covers
only the canonical next-MINOR roll: renewing the 23 rows to any other
until-version, or on a PATCH train, passes with no observing run id).
The main agent personally re-verified both P2s before consolidation
(`CardView.xaml:73` announces 2.2.27; `views/card.png` and `docs/3.png`
were last touched by the 25-C harvest `8e93207` for the 2.2.23 text;
`tools/bump_version.py` FLAKY block requires `until == next MINOR` on a
`.0` train only); every consolidated finding carries file:line evidence
from its role paper. Duplicate findings across roles are merged into
one canonical entry in §2/§3 with cross-references (53 as-filed findings
become 46 canonical).

## 1. Scores (round 25 → round 26)

| Role | Round 25 | Round 26 | Delta |
| :--- | ---: | ---: | ---: |
| ARCH | 8 | 8 | 0 |
| DSGN | 8 | 9 | +1 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 9 | +1 |
| PERF | 8 | 8 | 0 |
| I18N | 9 | 9 | 0 |
| UXW | 7 | 7 | 0 |
| DOCS | 8 | 8 | 0 |
| CON | 8 | 8 | 0 |
| PM | 8 | 8 | 0 |
| OPS | 9 | 9 | 0 |
| UP | 9 | 9 | 0 |
| **Sum / average** | **105 / 8.08** | **107 / 8.23** | **+2 / +0.15** |

## 2. Totals (canonical, duplicates merged)

P0 0 · P1 0 · P2 2 · P3 44 — **46 canonical findings** (53 as filed
across the 13 papers). Canonical primaries and merges:

- F26-PM-01 (P2, PM incl. QA-02) — flaky renewal gate covers only the canonical next-MINOR roll.
- F26-UXW-01 (P2, UXW) — regressed stale card golden/screenshot version; runbook remedy unenforced.
- F26-ARCH-01..07 (P3 x7, ARCH) — dead `ok=False` and dual output in extracted phases; `_perf_currency_problems` god-subphase; `_snapshot_problems`/classifier unsplit remainder; `_stamp_problems` print; `perf_rerecord.main` bulk; SideNavigation manual call still comment-held; project-graph second tier (LogicCore src-link unpinned, two csproj absent from slnx).
- F26-DSGN-01 (P3, DSGN incl. F26-DSGN-02) — census comments describe absent mechanisms (removed clipboard retry; nonexistent ExpanderAssist assert).
- F26-CMP-01..03 (P3 x3, CMP) — PopupShadowOffsetConverter NaN/Infinity passthrough; dialog clipboard retry duplication residual; DividerPanel.Inset validator-less layer.
- F26-A11Y-01..02 (P3 x2, A11Y) — focus table omits ListBox container and GridViewColumnHeader; input helper text never reaches `AutomationProperties.HelpText`.
- F26-QA-01 (P3, QA incl. F26-OPS-02) — harvest golden-total pin fails open when absent/unparseable and writes before parity validation.
- F26-QA-03 (P3, QA) — theme-census predicate is raw `Contains` (misses spaced forms, counts comments/strings).
- F26-QA-05 (P3, QA) — branch-coverage floor has no transcribed recording.
- F26-PERF-01 (P3, PERF incl. F26-QA-04) — fresh budgets bound neither PERF prose nor recorded values; per-spawn 120 s sanity detached.
- F26-PERF-02 (P3, PERF) — watch state durable but unverified; prev-state is a whole-file substring.
- F26-PERF-03 (P3, PERF) — pumped table minima and Dark/HC recording values not cross-checked by the gate.
- F26-PERF-04 (P3, PERF) — warm-process caveat overbroad at the headline, duplicated divergent exception list.
- F26-I18N-01..03 (P3 x3, I18N) — headline pin is whole-file counts (position/nuget unpinned); UK gate still misses `-ising`/`-able`/`-red` forms and licence was not widened; LOCALIZATION.md never names the localized separator/diagnostic boundary.
- F26-UXW-02..04 (P3 x3, UXW) — localized READMEs still promise instant HC checking in the demo; sample detail preview invents coordinates; flagship Card badges net8.0 in a net10-only library.
- F26-DOCS-01 (P3, DOCS) — ROADMAP still claims cold start is not measured.
- F26-DOCS-02 (P3, DOCS) — "every leg" survives in REVIT-PLUGIN.md outside the extended ban (fourth partial sweep).
- F26-DOCS-04 (P3, DOCS incl. F26-PM-04) — support-expiry date gate scans 3 of the living files promising fixes until 2027-03-29.
- F26-DOCS-05 (P3, DOCS) — living-doc gates are four disjoint hand-enumerated file tuples, none derived from the index-defined living set.
- F26-CON-01..06 (P3 x6, CON) — package-content pins incomplete (main assembly may be absent, Templates may be empty); SBOM identity fields unpinned; `artifacts/` never inventoried; analyzer-pin no-`stays` substring bind; every publish check is an `assert` (`python3 -O` passes corrupt fixtures); snapshot triage token multiplicity.
- F26-PM-02 (P3, PM) — content floors: pause filler, 1-char trigger reason, freshness not written in RELEASE.
- F26-PM-03 (P3, PM) — PATCH/analyzer phrase gates: semantics and record source still unverified.
- F26-PM-05 (P3, PM, owner) — bus factor 1 unchanged: no second maintainer, no first publish, no signing.
- F26-OPS-01 (P3, OPS) — harvest `--download`/PERF hint never verify CI run at expected SHA.
- F26-UP-01 (P3, UP incl. F26-DOCS-03, F26-PM-06) — printed recount trails HEAD; anchor refresh point is structurally mid-train.
- F26-UP-02 (P3, UP) — step-2 guard list omits the Get-literal/resx bijection pin that failed 25-F slice CI.
- F26-UP-03 (P3, UP) — step-1 "widened fetch refspec" pin writes nothing for a pre-existing narrow remote.
- F26-UP-04 (P3, UP) — step-3 tag move "same commit" wording; no recount against the new baseline required.

## 3. Findings by role

### ARCH — 8/10 (as filed: P3 7)

Round-25 ARCH-01..06 closures verified (phase extraction, triage pin,
LogicCore docs, SideNavigation comments) with no regressions; the new
findings are residuals of the same decomposition: dead `ok = False`
assignments and the inline `check()` head keep two output mechanisms
alive (F26-ARCH-01); `_perf_currency_problems` (~230 lines) is the new
god-subphase (F26-ARCH-02); the `_snapshot_problems` remainder and the
198-line classifier stay welded in the orchestrator (F26-ARCH-03);
`_stamp_problems` (~168 lines) was never cut and keeps the only direct
`print` in a phase body (F26-ARCH-04); `perf_rerecord.main` (~227 lines)
with duplicated nested formatters repeats the pattern in the neighbour
tool (F26-ARCH-05); the SideNavigation subclass call is still held by a
comment with no structural guard (F26-ARCH-06, residual); the project
graph second tier is unpinned (LogicCore src-link outside the pin, two
csproj silently absent from the slnx) (F26-ARCH-07).

### DSGN — 9/10 (as filed: P3 2, canonical 1)

F25-DSGN-01 (Metrics enumeration) verified closed. Both new findings
are stale census comments in `CSharpLiteralDefaultsTests`: one describes
the removed `Thread.Sleep(20)` clipboard retry (view 11 now yields 0
sites; both retry sites are `Task.Delay(20)`), the other cites an
ExpanderAssist default assertion that does not exist (F26-DSGN-01
canonical, incl. F26-DSGN-02). Values stay pinned; risk is reader-only,
hence the score rise with a single P3 reminder.

### CMP — 8/10 (as filed: P3 3)

25-B validators verified closed with no regressions in the guarded set.
Residuals: `PopupShadowOffsetConverter` passes NaN/Infinity through its
parameter and margin math without the finite check its siblings gained
(F26-CMP-01); the dialog clipboard path still duplicates the retry loop
instead of the unified `ClipboardCopy` policy (F26-CMP-02, residual of
F25-CMP-03); `DividerPanel.Inset` is the next validator-less Thickness
layer whose consumers only `Math.Max(0, …)` (F26-CMP-03).

### A11Y — 7/10 (as filed: P3 2)

F25-A11Y-01/-02 verified closed (focus table rows landed in 25-F;
ScrollBar repeat-button runtime fact present). New residuals: the table
still omits two assigned FocusVisual mechanisms — the ListBox container
(only the item template row landed) and GridViewColumnHeader
(F26-A11Y-01); input helper text renders visually but is never
propagated to `AutomationProperties.HelpText` as CheckBox/RadioButton
do (F26-A11Y-02). Contrast audit identity re-verified in the paper;
manual Windows pass still unrun (human item, not scored).

### QA — 9/10 (as filed: P3 5; canonical primaries below)

25-D closures verified (watch durability, counted inputs, prose parsing,
fresh budgets as constants, harvest split reporting, RunVisual pin,
census pin). Canonical QA primaries: F26-QA-01 (incl. F26-OPS-02,
harvest golden-total fail-open `pinned=None` leg plus write-before-
validate), F26-QA-03 (theme-census raw-`Contains` predicate), F26-QA-05
(branch-coverage floor has no transcribed recording: PERF/recorder
carry line-rate only). Cross-referenced into other canonicals:
F26-QA-02 → F26-PM-01 (flaky renewal cohort scope), F26-QA-04 →
F26-PERF-01 (detached per-spawn sanity bound).

### PERF — 8/10 (as filed: P3 4; canonical primaries below)

25-D/25-F PERF closures verified (durable watch state, prose parsed,
fresh constants tightened, caveat rewritten). Canonical primaries:
F26-PERF-01 (incl. F26-QA-04 — the gate binds neither the PERF prose
budget quotes nor the recorded fresh values, the calibration comment
is stale, and ranges are asserted only by the recorder), F26-PERF-02
(watch state is durable but never verified by the gate; previous-state
detection is a whole-file substring), F26-PERF-03 (pumped table minima
and recording-line Dark/HC values escape cross-checks), F26-PERF-04
(headline warm-process caveat still overbroad with a duplicated,
divergent exception list).

### I18N — 9/10 (as filed: P3 3)

25-F closures verified: headline token equality landed in bump (the
residual is granularity — whole-file counts, nuget README excluded,
`2025.5` position unpinned, F26-I18N-01); the UK gate widened but still
misses `-ising`/`-able`/`-red` forms and the `licence` gate kept the
old two-file scope (F26-I18N-02); the separator is localized (verified
in all 21 resx and through the internal accessors) yet
`docs/LOCALIZATION.md` never names it or the diagnostic-detail boundary
(F26-I18N-03). Resx parity at 39 keys re-derived in the paper.

### UXW — 7/10 (as filed: P2 1 · P3 3)

F26-UXW-01 (P2, REGRESSED) is the headline: card goldens in three theme
sets and `docs/3.png` (byte-identical, shown in all 13 READMEs) still
announce 2.2.23 while the live demo announces 2.2.27 — the 25-C runbook
remedy was skipped by releases 2.2.24–2.2.27 because nothing enforces
it. Residuals: all 11 localized READMEs still promise instant
Light/Dark/High Contrast checking in the demo (F26-UXW-02, residual of
the English-only F25-UXW-02 fix); the sample detail preview and its
screenshot invent intersection coordinates the live window never shows
(F26-UXW-03); the flagship Card screenshot/demo still badges "net8.0"
(F26-UXW-04).

### DOCS — 8/10 (as filed: P3 5; canonical primaries below)

25-F DOCS closures verified (PERF/EXECUTED bans, recount anchor).
Canonical primaries: F26-DOCS-01 (ROADMAP still claims a cold process
start is not measured), F26-DOCS-02 ("every leg" survives in
REVIT-PLUGIN.md — the fourth partial sweep of the plural-leg class),
F26-DOCS-04 (incl. F26-PM-04 — the support-expiry gate scans 3 of the
living files promising fixes until 2027-03-29), F26-DOCS-05 (four
disjoint hand-enumerated living-doc tuples, none derived from the
index-defined living set). Cross-referenced: F26-DOCS-03 → F26-UP-01
(upstream recount staleness).

### CON — 8/10 (as filed: P3 6)

25-F verifier closures verified (Nice versions, duplicate edge,
Templates lib-absence, four new mutants; suite 26). New holes:
package-content pins are incomplete — the library main assembly may be
absent and Templates may be empty yet verify (F26-CON-01); SBOM
identity fields (`type`/`name`/`version`/`purl`, Nice licences,
`bomFormat`/`specVersion`) are unpinned (F26-CON-02); the `artifacts/`
directory itself is never inventoried, so stray files ride under an
"exact set" success message (F26-CON-03); the analyzer-pin no-`stays`
branch binds by substring (`18.13.45` passes) and a failed props
extraction silently downgrades the gate (F26-CON-04); every publish
check is an `assert`, so `python3 -O` prints "assets verified" on a
corrupt fixture (F26-CON-05); the snapshot triage pin counts
behavioural tokens with multiplicity, so a duplicated candidate (and a
silently omitted one) keeps it green (F26-CON-06).

### PM — 8/10 (as filed: P2 1 · P3 5; canonical primaries below)

25-A closures verified for the canonical paths (flaky evidence,
freshness horizon, same-bullet justification, version-bound analyzer
record, support date gate on its scanned files). Canonical primaries:
F26-PM-01 (P2, incl. F26-QA-02 — off-canonical flaky rolls pass without
run citation), F26-PM-02 (content floors: pause filler +10 still live,
trigger-review accepts a 1-char reason and postponement boilerplate,
pause freshness not written in RELEASE.md), F26-PM-03 (PATCH/analyzer
gates still do not verify semantics or the record's source),
F26-PM-05 (owner item: bus factor 1 unchanged — no second maintainer,
no first publish, no signing). Cross-referenced: F26-PM-04 →
F26-DOCS-04, F26-PM-06 → F26-UP-01.

### OPS — 9/10 (as filed: P3 2; canonical primaries below)

25-F OPS closures verified (gen-locks concurrency, CodeQL note, SDK
comment). Canonical primary via QA: F26-OPS-02 → F26-QA-01. Standalone:
F26-OPS-01 (harvest `--download` and the PERF hint never verify the run
is a CI run at the expected SHA). No new workflow-topology findings;
the manual publish path remains dormant without `NUGET_API_KEY`
(owner-held, not scored).

### UP — 9/10 (as filed: P3 4; canonical primaries below)

Zero upstream drift re-proved (base `db199fa` still HEAD; recount at
base 873 ahead / 963 files). Canonical primary: F26-UP-01 (incl.
F26-DOCS-03, F26-PM-06 — the printed recount trails HEAD because the
anchor-refresh point is structurally mid-train). Standalone:
F26-UP-02 (step-2 guard list omits the Get-literal/resx bijection pin
that failed the 25-F slice CI), F26-UP-03 (the "widened fetch refspec"
pin writes nothing to config for a pre-existing narrow remote),
F26-UP-04 (step-3 tag move wording and no recount against the new
baseline).

## 4. Slice plan (round 26)

- **26-A Governance and contract floors (PATCH, tools/docs)** —
  F26-PM-01 (P2, canonical incl. F26-QA-02), F26-PM-02, F26-PM-03,
  F26-DOCS-04 (canonical incl. F26-PM-04): flaky renewal citation
  required for every renewed cohort reaching the train (or renewal
  restricted to exactly next-MINOR) with 2.5.0/2.3.1 negatives; content
  floors for pause/trigger records and RELEASE freshness prose; support
  date-gate file scan widened to every living file promising the
  2027-03-29 window. Dependency: none (checker + fixture + docs);
  prerequisite for any future 2.3.0 MINOR together with stamp #30.
- **26-B Verifier and publish hardening (PATCH, tools)** — F26-CON-01,
  F26-CON-02, F26-CON-03, F26-CON-04, F26-CON-05, F26-CON-06,
  F26-OPS-01: package-content presence pins, SBOM identity pins,
  artifacts inventory, analyzer substring-bind fix, asserts replaced
  or `-O` guard, triage set (not multiset) pin, harvest/PERF run
  identity verification. Dependency: verifier suite grows with mutants.
- **26-C PERF/QA gate binding (PATCH, tools/tests)** — F26-PERF-01
  (canonical incl. F26-QA-04), F26-PERF-02, F26-PERF-03, F26-PERF-04,
  F26-QA-01 (canonical incl. F26-OPS-02), F26-QA-03, F26-QA-05: bind
  fresh budgets to prose and recorded values, verify watch state,
  cross-check pumped/Dark/HC numbers, headline caveat trim, harvest
  pin fail-closed with validate-before-write, theme-census predicate
  parity, branch-rate transcription. Dependency: PERF re-record if
  counted inputs move.
- **26-D ARCH decomposition II (PATCH, tools/comments)** — F26-ARCH-01,
  F26-ARCH-02, F26-ARCH-03, F26-ARCH-04, F26-ARCH-05, F26-ARCH-06,
  F26-ARCH-07: one output mechanism to the end of `check()`, currency
  subphase split, snapshot/classifier cut, stamp print removal,
  `perf_rerecord.main` split, structural SideNavigation guard,
  project-graph pin completion. No behavior change; classifier suite
  as characterization.
- **26-E CMP/DSGN/A11Y residuals (PATCH, src/tests/docs)** —
  F26-CMP-01, F26-CMP-02, F26-CMP-03, F26-DSGN-01 (canonical incl.
  F26-DSGN-02), F26-A11Y-01, F26-A11Y-02: finite passthrough guard in
  the shadow-offset converter, unified dialog clipboard retry,
  DividerPanel.Inset validator, census comment truth, focus table
  completion, helper-text automation propagation. Dependency: PERF
  re-record if `src/` inputs trip currency; snapshot watch (converter
  body-only change expected PATCH-safe).
- **26-F UXW demo truth with a machine gate (PATCH, demo/goldens/docs)**
  — F26-UXW-01 (P2), F26-UXW-02, F26-UXW-03, F26-UXW-04: regenerate the
  card baselines from the live announcement text and recopy
  `docs/3.png` in the same commit, convert the runbook sentence into a
  bump `--check` gate (announcement changed without golden change
  fails), localized README HC claims corrected, sample preview truth,
  net8.0 badge corrected. Dependency: golden harvest from the Windows
  leg; PERF re-record if demo inputs trip currency.
- **26-G I18N/DOCS/UP polish (PATCH, docs/tools)** — F26-I18N-01,
  F26-I18N-02, F26-I18N-03, F26-DOCS-01, F26-DOCS-02, F26-DOCS-05,
  F26-UP-01 (canonical incl. F26-DOCS-03, F26-PM-06), F26-UP-02,
  F26-UP-03, F26-UP-04: headline-position pin, UK form completion and
  licence file widening, LOCALIZATION boundary prose, ROADMAP cold-
  start claim, REVIT-PLUGIN plural-leg sweep, living-set derivation
  for the doc gate tuples, upstream recount anchor moved to the
  shipped tree with bijection pin and fetch-refspec and tag-move
  recount steps. Dependency: PERF re-record only if tools trip
  currency (expected: none for the docs parts).

Human items carried (not slices): H1 provision `NUGET_API_KEY` and the
first nuget.org publish (owner deferred 2026-12-31; github-only record
inside its 366-day freshness); H2 manual Windows a11y pass (14-item
checklist, `docs/A11Y-FOCUS.md` steps 1–6, still unrun); F26-PM-05
bus-factor identities and signing (owner decision). No MINOR is
scheduled by this plan: every slice is PATCH by construction unless
the classifier proves otherwise at release time, in which case stamp
#30 plus the strengthened flaky-renewal evidence (26-A) are the
remaining prerequisites.

## 5. Ship log

- - **26-A Governance and contract floors** — shipped 2026-12-31 as PATCH 2.2.28: slice `c339d4f`, Release `867e80e`, tag `v2.2.28` at `867e80e` (tag run 53049647630 FULL, exactly 4 assets, SBOM 13 components / 4 Nice3point purls spot-checked); flaky renewal citation now required for every future cohort at a .0 train, pause/trigger/waiver reasons carry a 40-char substance floor with postponement stems rejected and the 366-day pause freshness in RELEASE.md and the failure text, PATCH justification requires the restorative documented form in the trigger bullet, the analyzer record must name its flat-container source on the line, and the support-expiry scan covers ROADMAP, the removals doc and the MIGRATION support-end bullet; gates net10 842 / Logic 98, classifier 101; slice CI 53048839004 FULL, release CI 53049252890 FULL (no PERF re-record: tools/docs only, currency guard stayed green).
- - **26-B Verifier and publish hardening** — shipped 2026-12-31 as PATCH 2.2.29: slice `d12a60e` (PERF `5263ad6`), Release `b232de4`, tag `v2.2.29` at `b232de4` (tag run 53052723792 FULL, exactly 4 assets, SBOM 13 components / CycloneDX 1.5 / 4 Nice3point purls spot-checked); verifier pins the library main assembly and non-empty Templates, SBOM format and root/library/Templates/Nice identities with MIT licences, exact artifacts inventory, and declines optimized-interpreter runs, analyzer-pin record binds by boundary with fail-closed empty extraction, snapshot triage pin is duplicate-free, harvest download verifies a CI run at the expected SHA; gates net10 842 / Logic 98, classifier 101, verifier 33, harvest 19, PERF re-recorded from run 53051336665 (coverage 67.3 quoted, watch clear); slice CI chain 53051336665 -> 53051724143 FULL, release CI 53052200720 FULL.
- - **26-C PERF/QA gate binding** — shipped 2026-12-31 as PATCH 2.2.30: slice `1e40341` (PERF `c0d0bd5`), Release `58dd2dd`, tag `v2.2.30` at `58dd2dd` (tag run 53056228231 FULL, exactly 4 assets, SBOM 13 components / CycloneDX 1.5 / 4 Nice3point purls spot-checked); fresh budgets bind both PERF quotes and recorded medians/ranges with ranges asserted in the spawning fact and per-spawn sanity derived at 10x budget, watch token recomputed from rep lists with anchored recorder prev-state parsing, pumped table minima and Dark/HC recording values cross-checked, PERF caveat canonical with enumerated report-only singles, harvest golden pin fails closed on unparseable PinnedCounts with parity preflight before writes, theme census uses the stripped whitespace-tolerant probe, branch floor ratcheted to 0.42 with the 46.3% branch recording transcribed and margin-checked; gates net10 842 / Logic 98, classifier 101, verifier 33, harvest 21, PERF re-recorded from run 53054655866 (coverage 67.3 quoted, branch 46.3, watch clear); slice CI chain 53054655866 -> 53055161090 FULL, release CI 53055628986 FULL.
- - **26-D ARCH decomposition II** — shipped 2027-01-01 as PATCH 2.2.31: slice `c3d3a8b` (+ style fix `87beb80`, harvest `fd783f4`, recorder/fixture fix `1e52fa2`, PERF `e43195d`), Release `2b61832`, tag `v2.2.31` at `2b61832` (tag run 53061485389 FULL, exactly 4 assets, SBOM 13 components / CycloneDX 1.5 / 4 Nice3point purls spot-checked); bump_version now reports through one list-and-emit mechanism (dead `ok=False` sites removed, `_version_problems`/`_emit_notes` extracted, `_breaking_problems` split out with `_subsection_bullets` lifted), `_stamp_problems` returns notes and splits train/evidence segments with lifted validity/forgiven-count helpers, `_perf_currency_problems` splits into diff/CI/rep with lifted diff/CI/rep helpers, the recorder shares module formatters across a collect/validate/render split with new characterization tests (`tools/test_perf_rerecord.py`, 11 tests), SideNavigation triggers the synthesized-name pass from `HookSideContainers` before its early return (rail manual call removed; hook-only subclass fact pins it), and the LogicCore whole link set plus slnx project membership are pinned exactly; gates net10 843 / Logic 100, classifier 101, recorder 11, PERF re-recorded from run 53059761912 (coverage 67.3 quoted, branch 46.4, watch clear); release CI 53060995122 FULL.
- - **26-E CMP/DSGN/A11Y residuals** — shipped 2027-01-01 as MINOR 2.3.0 (classifier demanded MINOR: the F26-A11Y-02 HelpText setters change the Crystal.TextBox/Crystal.PasswordBox/Crystal.ComboBox theme-key values): slice `e01c77c` (+fixes `ff1c468`, `3d5dbba`, `f9c5b9e`), harvest `cfd2171`, PERF `0c2a519` (run 53113527456 @`f9c5b9e`), Release `6946340` (stamp #30, dated waiver/trigger-review/pause-decision lines for the 2.3.0 train, fact recount to 30, flaky rows renewed to 2.4.0 with observing runs 53059761912/53113038450 cited), fixture-idempotence fix `987e3c7`, tag `v2.3.0` at `987e3c7` (tag run 53115519627 FULL, exactly 4 assets, SBOM 13 components / CycloneDX 1.5 / 4 Nice3point purls spot-checked); PopupShadowOffsetConverter finite guards via FiniteDoubleParsing, dialog clipboard delegated to the single ClipboardCopy policy, DividerPanel.Inset validator (ValidateValueCallback inventory 96 -> 97), census comments corrected with the CrystalDialogBase.cs=20 pin dropped, focus table gains ListBox-container and GridViewColumnHeader rows, string helper text propagates to AutomationProperties.HelpText via the new internal HelperTextToHelpTextConverter (realized pin in AccessibilityFocusTests), snapshot-only set recounts to 149 in code pin and EXECUTED-COVERAGE doc, stale FiniteDoubleParsing zero-hit row removed; gates net10 846 / Logic 100, classifier 101, recorder 11, PERF re-recorded from run 53113527456 (coverage 67.3 quoted, branch 46.4, watch clear); release CI 53115001628 FULL.
- - **26-F UXW demo truth with a machine gate** — shipped 2027-01-01 as PATCH 2.3.1: slice `34c229c`, harvest `fe637e2`, PERF `74f5403` (run 53117629901 @`fe637e2`), Release `39f753c`, fixture fix `aad6f3c`, tag `v2.3.1` at `aad6f3c` (tag run 53119812333 FULL, exactly 4 assets, SBOM 13 components / CycloneDX 1.5 / 4 Nice3point purls spot-checked); card baselines (views/views-dark/views-highcontrast) regenerated from run 53116990126 actuals with docs/3.png recopied in the same harvest commit (shell-dark actual drift left uncopied, theme-toggle pixels only), net8.0 badge corrected to net10.0, bump `--check` card-golden refresh gate added with pure-core unit tests (announcement changed vs prev tag without card baselines/docs/3.png changing fails), localized README High Contrast claims corrected in all 11 translations with a LogicTests pin, sample detail preview subtitle aligned to the live C-012 runtime text with a Slice21 pin and the screenshot re-rendered (byte-diff confined to the subtitle line); classifier fixture advanced to the 2.4.0 simulation with a simulated golden refresh and gc.auto disabled against the copytree race; gates net10 846 / Logic 102, classifier 104, PERF re-recorded from run 53117629901 (coverage 67.3 quoted, branch 46.4, watch clear); release CI chain 53118986652 (fixture gate vs fixture-created v2.3.1 tag) -> 53119367013 FULL.
- - **26-G I18N/DOCS/UP polish** — shipped 2027-01-01 as PATCH 2.3.2: slice `ec0a355`, PERF `684f1e4` (run 53121405235 @`ec0a355`), harvest `666bf4c`, Release `de391da`, tag `v2.3.2` at `de391da` (tag run 53123223183 FULL, exactly 4 assets, SBOM 13 components / CycloneDX 1.5 / 4 Nice3point purls spot-checked); headline-segment token pins for every README including the generated nuget file in bump and ReadmeLocalizationTests, UK stems widened (organis/localis/favour/behaviour/centred forms) with `behavioral` spelled en-US in EXECUTED-COVERAGE and its inventory test, one derived `_living_doc_rels()` set feeding the UK, license, plural-leg and support-expiry scans (REVIT-PLUGIN every-leg removed, ROADMAP cold-start claim rewritten, LOCALIZATION separator boundary named), UPSTREAM recount refreshed at the shipped tag tree with step-1 fetch-refspec config pin, step-2 Get-literal bijection guard and step-3 new-baseline recount wording; card baselines refreshed from run 53121854139 actuals ahead of the bump (shell-dark/input drifts left uncopied); gates net10 846 / Logic 102, classifier 106, PERF re-recorded from run 53121405235 (coverage 67.3 quoted, branch 46.4, watch clear); release CI 53122879569 FULL. Round 26 complete.
