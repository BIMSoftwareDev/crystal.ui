# Audit round 27 — Crystal.UI fork (docs-only)

Base: `develop` HEAD `2d38bc9` (26-G ship-log; round 26 complete), version 2.3.2, tree clean
at audit start (963 tracked files, 124 PNGs, 21 resx files, 13 root READMEs). Thirteen
role auditors ran read-only in parallel; their papers are `/tmp/audit27/F27-<ROLE>.md` on the
audit machine. Round-26 closures were re-verified per role against
`docs/AUDIT-2026-12-round26.md` and `/tmp/audit26/F26-<ROLE>.md`; the assembler personally
re-verified every P2 below against current code (verifier/ci twin lines, PERF.md sentences,
golden-test pump census, fixture literals, gate decision core). No P0 was filed by any role.

Gates at audit base: net10 tests 846, LogicTests 102, classifier suite 106, verifier suite 33,
recorder tests 11, harvest tests 21, workflow bindings 12 (5 skipped), snapshot-only 149,
exported 251, theme consts 488, coverage floors line 64.0 / branch 0.42, PERF recording run
53121405235 @`ec0a355` (coverage 67.3 quoted, branch 46.4, counts 846/102, watch clear),
analyzer pin `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4. Upstream recount at HEAD:
913 commits ahead of `db199fa` (912 at the `de391da` tag anchor printed in UPSTREAM.md),
0 behind, upstream still at `db199fa`.

## 1. Scores (round 26 → round 27)

| Role | Round 26 | Round 27 | Delta |
| :--- | ---: | ---: | ---: |
| ARCH | 8 | 8 | 0 |
| DSGN | 9 | 9 | 0 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 9 | 8 | -1 |
| PERF | 8 | 7 | -1 |
| I18N | 9 | 9 | 0 |
| UXW | 7 | 7 | 0 |
| DOCS | 8 | 8 | 0 |
| CON | 8 | 7 | -1 |
| PM | 8 | 8 | 0 |
| OPS | 9 | 9 | 0 |
| UP | 9 | 9 | 0 |
| **Sum / average** | **107 / 8.23** | **104 / 8.00** | **-3 / -0.23** |

## 2. Registry (canonical, duplicates merged)

Raw filings: 57 (P0 0 · P1 0 · P2 5 · P3 52). Canonical after merging cross-role duplicates:
**50 (P0 0 · P1 0 · P2 5 · P3 45)**. Merges: F27-PERF-01 absorbs F27-DOCS-01 (same PERF.md
sentence); F27-UXW-01 absorbs F27-CON-07 (card-gate content blindness); the flaky-citation
shape findings F27-PM-07 + F27-CON-06 + F27-QA-03 merge into F27-PM-07; the living-set
completeness findings F27-ARCH-06 + F27-I18N-02 + F27-DOCS-02 + F27-QA-04 merge into
F27-ARCH-06.

| ID | Sev | Role(s) | Finding | Slice |
| :--- | :--- | :--- | :--- | :--- |
| F27-CON-01 | P2 | CON | Nice SBOM identity pin is case-inverted vs the ci twin: a genuine ci-generated SBOM (proper-case names, `ci.yml` name from csproj Include) fails the publish verifier, which expects lower-case names derived from the purl; the verifier fixture shares the wrong assumption so the suite stays green | 27-D |
| F27-PERF-01 | P2 | PERF (+DOCS-01) | Coverage recording sentence mistargeted since 26-C: recorder and gate patterns (`% (net10.0-windows)`) match the historical 1.10.0 sentence at PERF.md:68, not the recording sentence at :70 (branch clause inside the paren), so the historical quote was overwritten 58.0 → 67.3 and the real recording sentence is maintained by neither tool | 27-B |
| F27-QA-01 | P2 | QA | Shell/input golden drifts left undisposed at the 26-G harvest (recorded only in a commit message), and the input pocket renders with no settle wait at all (0 pump calls in DemoViewGoldenTests) — the next golden leg is a coin-flip oracle for shell-dark/input | 27-A |
| F27-QA-02 | P2 | QA | Classifier e2e fixture hardcodes the 2.4.0 simulation, skips the real bump at exactly that train, simulates the card-golden refresh with a trailing byte, and has no negative e2e for the card-golden gate — most fragile at the imminent 2.4.0 train | 27-A |
| F27-UXW-01 | P2 | UXW (+CON-07) | Card-golden gate is content-blind (changed-paths vs prev tag only), and the harvest-ahead-of-bump ordering it incentivizes guarantees every tagged tree's card goldens/`docs/3.png` display the previous version (2.3.1 text at the v2.3.2 tag) | 27-E |
| F27-ARCH-01 | P3 | ARCH | `check()` gate composition: nine hand-rolled aggregation loops, three phase contracts, notes emit from three sites | 27-G |
| F27-ARCH-02 | P3 | ARCH | `_perf_budget_problems` successor god-subphase (135 lines) keeps a mutate+return dual contract | 27-G |
| F27-ARCH-03 | P3 | ARCH | `classify_snapshot_diff` still 198 lines, duplicated segment-payload logic for members and types | 27-G |
| F27-ARCH-04 | P3 | ARCH | Recorder `_render_perf` is a 128-line god-function that prints inside render; `collect` dumps its dict | 27-G |
| F27-ARCH-05 | P3 | ARCH | SideNavigation: pass-trigger fixed but hook obligation moved rather than vanished; `InitItems` duplicated base/rail | 27-G |
| F27-ARCH-06 | P3 | ARCH (+I18N-02, DOCS-02, QA-04) | `_living_doc_rels` is half-derived (glob + hard-coded root tail): root docs such as CODE_OF_CONDUCT.md and foster files are outside the set, missing files skip silently, and the derived plural-leg scan still excludes PERF/EXECUTED/RELEASE behind narrower hand bans | 27-F |
| F27-ARCH-07 | P3 | ARCH | Tools/tests coupling: PERF budget parser exists twice with different failure semantics; verify/harvest mains never decomposed | 27-G |
| F27-DSGN-01 | P3 | DSGN | Motion-token values (`Crystal.Motion.*`) unpinned against the DP defaults the registry comment asserts (200 ms Normal, 250 ms Slow) | 27-G |
| F27-DSGN-02 | P3 | DSGN | Radius scale only partially pinned: base 6 asserted, xl2–xl4 steps, caps/rings and PopupBox values unasserted | 27-G |
| F27-CMP-01 | P3 | CMP | `HalfToCornerRadiusConverter` offset parameter (double and string) admits NaN/Infinity without the finite check its siblings got | 27-C |
| F27-CMP-02 | P3 | CMP | `Divider.Inset` public wrapper bypasses the validated `DividerPanel.Inset` from 26-E | 27-C |
| F27-CMP-03 | P3 | CMP | HelperText whitespace semantics split between the object family (TextBox/ComboBox/PasswordBox) and the string family (CheckBox/RadioButton) | 27-C |
| F27-CMP-04 | P3 | CMP | Coerce callbacks sit outside the metadata inventory: 16 coerce registrations are not pinned by the metadata test | 27-C |
| F27-A11Y-01 | P3 | A11Y | Focus-draw table still misdescribes one assigned mechanism: ComboBoxItem draws both the highlight and a FocusVisual adorner | 27-C |
| F27-A11Y-02 | P3 | A11Y | Realized HelpText pin covers 1 of the 3 new setters (TextBox only); PasswordBox/ComboBox propagation unpinned at runtime | 27-C |
| F27-A11Y-03 | P3 | A11Y | HelpText propagation undocumented in the screen-reader section and has no manual-pass ear item | 27-C |
| F27-QA-05 | P3 | QA | Headline token pins are EN-relative with no absolute anchor in the bump gate; segment mutants cover only the German satellite | 27-F |
| F27-QA-06 | P3 | QA | Harvest fails open on parity-pair parse shape, writes the whole tree before the golden-total check, collapses duplicate TRX names | 27-A |
| F27-QA-07 | P3 | QA | StaRunner timeout perimeter stops at the Visual folder; inventory floors sit exactly at current actuals | 27-A |
| F27-QA-08 | P3 | QA | Dead/retained gate branches persist by design; net10 total quadruple-pinned while LogicTests is single-pinned | 27-A |
| F27-PERF-02 | P3 | PERF | Recorder render/collect/coverage paths have no tests and the 11-test suite is not wired into CI | 27-B |
| F27-PERF-03 | P3 | PERF | 26-C PERF gate hardening (fresh quotes/values, watch token, pumped table, Dark/HC) has no classifier negative-mutation tests | 27-B |
| F27-PERF-04 | P3 | PERF | Fresh maxima comment stale again; the fresh-quote gate counts matches anywhere in the file | 27-B |
| F27-PERF-05 | P3 | PERF | Watch "second consecutive" escalation suffix is recorder-written but gate-unverified (prefix token only) | 27-B |
| F27-PERF-06 | P3 | PERF | Assembly-size and scenario-shape literals in PERF.md are owned by neither recorder nor gate | 27-B |
| F27-PERF-07 | P3 | PERF | Warm-process caveat mislabels asserted single-shot rows as "report-only singles" in the canonical enumeration | 27-B |
| F27-I18N-01 | P3 | I18N | UK/licence regexes keep two bounded stems (`colours?`, `licences?`) while every sibling stem is `\w*`-form | 27-F |
| F27-UXW-02 | P3 | UXW | Two spaced ".NET 8" demo strings survived every sweep (Input default-selected item in docs/4.png, one Tag-page tag) | 27-A |
| F27-DOCS-03 | P3 | DOCS | Docs-index tooling list omits 8 of the 16 `tools/*.py` files, including the PERF recorder | 27-G |
| F27-CON-02 | P3 | CON | Package-content pins still shape-only at the edges: dummy-only Templates, nuspec-less library, duplicate zip entries all verify | 27-D |
| F27-CON-03 | P3 | CON | `artifacts/` inventory is blind to directories: a stray directory with files verifies at exit 0 | 27-D |
| F27-CON-04 | P3 | CON | SBOM third-party and document-level identity still unpinned (wrong type/name/version/purl, top-level version/publisher all verify) | 27-D |
| F27-CON-05 | P3 | CON | Analyzer-pin record: version/stays may live on any line, not the analyzer line | 27-D |
| F27-PM-01 | P3 | PM | Two pause-decision lines exist for train 2.3.0; the checker reads only the first (no uniqueness) | 27-F |
| F27-PM-02 | P3 | PM | Trigger substance floor closed, but the shipped #30 template is itself accepted boilerplate | 27-F |
| F27-PM-03 | P3 | PM | PATCH justification: the "documented <noun>" alternative and out-of-stem paraphrases still pass | 27-F |
| F27-PM-04 | P3 | PM | Support window closes 2027-03-29: gate coverage complete, but RELEASE has no expiry step and the gate is purely reactive (replacement text is an owner decision) | 27-F (docs step) |
| F27-PM-05 | P3 | PM | Bus factor 1 and unsigned, unchanged; documents state it truthfully (owner decision) | human |
| F27-PM-06 | P3 | PM | Mechanical recounts exact, narrative recounts drift: decision-paragraph tense, #29-stamp present tense, UPSTREAM exact-count form retained | 27-G |
| F27-PM-07 | P3 | PM (+CON-06, QA-03) | Flaky renewal citation is shape-only: any same-line `run <digits>` on an until line passes, required only at `.0` trains, evidence not per-group; run existence/observance unverified | 27-F |
| F27-OPS-01 | P3 | OPS | Run-identity probing still bypassable on residual harvest/PERF paths | 27-F |
| F27-OPS-02 | P3 | OPS | Workflow-bindings suite reports OK locally with its 5 pwsh replay legs silently skipped | 27-F |
| F27-OPS-03 | P3 | OPS | `publish.yml` concurrency intent is implicit (no `cancel-in-progress` line) | 27-G |
| F27-UP-01 | P3 | UP | Step-1 fetch-refspec config pin fails (rc=5) on a pre-existing multi-valued remote; the literal command needs `--replace-all` | 27-G |
| F27-UP-02 | P3 | UP | Printed recount trails HEAD by the ship-log commit (+1); step 3's "anchor = the then-current fork commit" does not define whether the recount commit itself counts | 27-G |

## 3. Role summaries (with round-26 closure checks)

- **ARCH 8/10 (Δ0)** — 7 P3, no P2. Closures: F26-ARCH-01/02/04/06/07 closed (some as filed, with residuals refiled to F27-ARCH-01/02/05), F26-ARCH-03/05 residual. The 26-D extractions hold structurally; what remains is second-generation shape: `check()` still aggregates through nine hand loops with three phase contracts and three note-emit sites, the budget sub-phase grew into the successor god-function, the 198-line snapshot classifier was untouched, the recorder's extracted render is the new god-function, and the SideNavigation obligation moved into the hook contract rather than vanishing. F27-ARCH-06 (canonical, with I18N-02/DOCS-02/QA-04) is the half-derived living set.
- **DSGN 9/10 (Δ0)** — 2 P3. F26-DSGN-01/02 both closed in 26-E. Fresh residuals are pin-depth: motion-token values are asserted nowhere against the DP defaults the registry comment claims, and the radius scale is pinned only at its base value.
- **CMP 8/10 (Δ0)** — 4 P3. F26-CMP-01/02/03 all closed, no regressions. Fresh: one converter missed the 26-E finite-guard sweep, the `Divider.Inset` wrapper bypasses the 26-E validator, HelperText whitespace semantics split across the two input families, and coerce callbacks sit outside the metadata inventory.
- **A11Y 7/10 (Δ0)** — 3 P3. F26-A11Y-01 closed (ListBox/GridViewColumnHeader rows present); F26-A11Y-02 closed behaviorally (setters + converter + realized pin landed), with the pin-depth and documentation residuals refiled as F27-A11Y-02/03. Contrast audit re-run exit 0 with the identical WARN set. The unrun manual Windows pass still caps the score, as in recent rounds.
- **QA 8/10 (Δ-1)** — 2 P2 + 6 P3, the joint-largest raw count. Closures: 4 closed (01/03 residuals refiled to F27-QA-06/07), 1 residual (02 → F27-QA-03, in canonical F27-PM-07), 0 regressed. Both P2s are live at the 2.4.0 boundary: undisposed shell/input golden drifts with a settle-less input pocket, and a classifier fixture that stops exercising the bump at exactly the 2.4.0 train it simulates.
- **PERF 7/10 (Δ-1)** — 1 P2 + 6 P3. Closures: 1 closed, 3 residual, 0 regressed. The P2 is verified live: the recorder and the gate both maintain the historical 1.10.0 coverage sentence instead of the recording sentence, so published history is falsified (58.0 overwritten) and the actual recording goes stale silently at the next non-67.3 recording.
- **I18N 9/10 (Δ0)** — 2 P3. F26-I18N-01 closed (headline-segment pins in bump + WPF test, nuget included, mutant shipped), F26-I18N-03 closed (LOCALIZATION boundary prose), F26-I18N-02 residual split into bounded-stem (F27-I18N-01, canonical slice 27-F) and living-root-list (merged into F27-ARCH-06) parts. Content itself is again clean: 21×39 resx parity holds, both gates green.
- **UXW 7/10 (Δ0)** — 1 P2 + 1 P3. F26-UXW-02/03/04 closed and pinned; F26-UXW-01 residual as F27-UXW-01: the 26-F gate bounded the drift to one PATCH but made it structural — every tagged tree's card golden now certifiably displays the previous version. Fresh P3: spaced ".NET 8" demo strings the `net8` sweeps never grep.
- **DOCS 8/10 (Δ0)** — 3 P3. F26-DOCS-01/03/04 closed; F26-DOCS-02/05 closed for their named sites with the plural-leg residual refiled (merged into F27-ARCH-06). DocsIndex pin 40↔0 missing, 749 living links 0 broken, all generator checks green; the PERF-sentence attribution defect is canonical F27-PERF-01.
- **CON 7/10 (Δ-1)** — 1 P2 + 6 P3. All six round-26 CON findings closed at their cores with edge residuals refiled (CON-02/03/04/05) — but the 26-B Nice identity pin itself is case-inverted against the ci twin, so the verifier rejects the SBOM ci actually generates while its own fixture (built from the same wrong assumption) stays green: a live false-reject at the publish gate.
- **PM 8/10 (Δ0)** — 7 P3. F26-PM-01 (P2) closed, 0 regressed. Fresh items are gate-shape residuals (duplicate pause line unread, boilerplate-accepting trigger template, PATCH-justification paraphrase room, shape-only flaky citations canonicalized as F27-PM-07), the approaching 2027-03-29 support expiry with no RELEASE expiry step (replacement text is an owner decision), narrative recount drift, and the unchanged bus-factor-1 posture stated truthfully.
- **OPS 9/10 (Δ0)** — 3 P3. F26-OPS-01 closed on the download path (residual probing paths refiled as F27-OPS-01), F26-OPS-02 closed. Remainder: locally silent pwsh bindings skips and publish.yml's implicit concurrency default.
- **UP 9/10 (Δ0)** — 2 P3. F26-UP-02/03/04 closed by the 26-G text edits; F26-UP-01 residual → F27-UP-02 (the recount now anchors at the tag tree, which trails HEAD by exactly the ship-log commit). Recount re-verified: anchor `de391da` reproduces exactly (912/973/+124,827/−33,632, 287/327 + 276/313, 50 deleted), HEAD is 913 ahead, upstream still zero-drift at `db199fa`.

## 4. Slice plan (27-A → 27-G)

No MINOR is scheduled by this plan: every slice is PATCH by construction unless the bump
classifier proves otherwise at release time (watch 27-C: CMP-02/CMP-03 change behaviour, not
signatures or theme-key values, so PATCH is expected — if the classifier demands MINOR, stop
and report with the slice left on `develop`). PERF re-records are needed wherever counted
inputs move (27-A tests/tools, 27-B recorder/gate, 27-F checker); golden harvests ride 27-A
(settle/spec changes) and 27-E (announcement ordering). Fixture work in 27-A should land
before any 2.4.0 train.

- **27-A QA golden determinism + classifier fixture (PATCH, tests/tools/demo)** — F27-QA-01 (P2),
  F27-QA-02 (P2), F27-QA-06, F27-QA-07, F27-QA-08, F27-UXW-02: settle discipline for the demo-view
  golden pockets, a durable drift-disposition ledger, selective-harvest output in `copy_goldens`,
  the fixture deriving its simulated train from the tree version with a real bump always run and
  a negative card-gate e2e, harvest fail-open edges closed, timeout/inventory-floor review, and
  the two spaced ".NET 8" demo strings corrected with input/tag golden + docs/4.png harvest.
  Dependency: Windows golden harvest; PERF re-record if counted inputs trip currency.
- **27-B PERF recording integrity (PATCH, tools/docs)** — F27-PERF-01 (P2, canonical incl.
  F27-DOCS-01), F27-PERF-02, F27-PERF-03, F27-PERF-04, F27-PERF-05, F27-PERF-06, F27-PERF-07:
  anchor coverage/branch/counts sentences as single exactly-one-match records in recorder and
  gate (byte-identical patterns), restore the historical 1.10.0 quote, wire recorder tests into
  CI or disposition their manual status, negative mutants for the 26-C hardening, fresh-maxima
  and watch-suffix verification, literal ownership for assembly/scenario values, caveat wording.
  Dependency: PERF re-record from the slice CI run (the recorder change itself trips currency).
- **27-C CMP/A11Y residuals (PATCH expected, src/tests/docs)** — F27-CMP-01, F27-CMP-02,
  F27-CMP-03, F27-CMP-04, F27-A11Y-01, F27-A11Y-02, F27-A11Y-03: finite guard for the missed
  converter, Divider wrapper routed through the panel validator, one whitespace semantics for
  HelperText across both families, coerce callbacks pinned in the metadata inventory, ComboBoxItem
  focus-table correction, realized HelpText pins for PasswordBox/ComboBox, screen-reader docs
  and a manual-pass ear item. Dependency: none beyond the usual classifier check at release.
- **27-D CON verifier twin hardening (PATCH, tools)** — F27-CON-01 (P2), F27-CON-02, F27-CON-03,
  F27-CON-04, F27-CON-05: proper-case Nice identity map (or case-insensitive compare) with the
  fixture rebuilt in ci-twin form plus a mutant, package-content edges (dummy Templates,
  nuspec-less library, duplicate zip entries), directory-aware artifacts inventory, third-party
  and document-level SBOM identity, analyzer record bound to its own line.
- **27-E UXW gate content truth (PATCH, demo/tools/docs)** — F27-UXW-01 (P2, canonical incl.
  F27-CON-07): runbook ordering bump-then-harvest-then-tag in docs/RELEASE.md step 3, an
  ancestry condition in `_announcement_golden_problems` (last card-path commit must not predate
  the last announcement commit), and gate tests proving a pre-bump harvest now fails. Depends on
  27-A's fixture/harvest mechanics; golden harvest rides the train.
- **27-F living-set + governance checker completion (PATCH, tools/docs)** — F27-ARCH-06
  (canonical incl. F27-I18N-02, F27-DOCS-02, F27-QA-04), F27-I18N-01, F27-QA-05, F27-PM-01,
  F27-PM-02, F27-PM-03, F27-PM-07 (canonical flaky citation incl. F27-CON-06, F27-QA-03),
  F27-PM-04 (agent-docs part: a RELEASE expiry step for 2027-03-29), F27-OPS-01, F27-OPS-02:
  complete the derived living set (root docs incl. CODE_OF_CONDUCT.md et al.), one plural-leg
  token set over the whole set, bounded UK/licence stems closed, absolute headline anchors,
  pause-line uniqueness, trigger-template and PATCH-justification tightening, per-group flaky
  evidence with run observance, residual run-identity probing, loud pwsh-leg skips.
  Dependency: PERF re-record if tools trip currency.
- **27-G architecture/docs residuals (PATCH, tools/tests/docs)** — F27-ARCH-01, F27-ARCH-02,
  F27-ARCH-03, F27-ARCH-04, F27-ARCH-05, F27-ARCH-07, F27-DSGN-01, F27-DSGN-02, F27-DOCS-03,
  F27-OPS-03, F27-UP-01, F27-UP-02 (incl. the F27-PM-06 upstream-count part), F27-PM-06:
  `check()` aggregation/contract unification, budget-subphase and classifier decomposition,
  recorder render/collect decomposition, SideNavigation InitItems dedupe, one PERF-budget
  parser, verify/harvest main decomposition, motion/radius pins, docs-index tooling list
  completed from the tools glob, publish concurrency made explicit, UPSTREAM step-1
  `--replace-all` form and a recount-anchor convention that states whether the recount commit
  itself counts, narrative recount tense fixes.

Human items carried (not slices): H1 provision `NUGET_API_KEY` and the first nuget.org publish
(owner deferred; github-only records of 2026-12-29/2027-01-01 inside their 366-day freshness);
H2 manual Windows a11y pass (checklist in `docs/A11Y-FOCUS.md`, still unrun, human-owned);
F27-PM-05 bus-factor identities and signing (owner decision); F27-PM-04 replacement support
text for the post-2027-03-29 wording (owner decision; the 27-F docs step only prepares the
expiry procedure).

## 5. Ship log
- **27-A QA golden determinism + classifier fixture** — shipped as 2.3.3: slice `19a39f0` (harvest fail-closed hardening with selective mode, per-folder projected-count preflight and TRX duplicate/counter integrity, STA pump wall-clock budgets, exact visual inventory censuses with a bare-Run ratchet ceiling, derived classifier fixture with negative card-gate end-to-end cases, dead three-field coverage-allowlist branch deleted, card-gate waiver note, `WPF (.NET 10)` demo labels with a logic pin); harvest `2018940`; fix `06f5808` exempting animated pockets after run 53142843400 showed wall-clock-variable flips (Actionbar 2068, ScrollViewer 1711, Snackbar dark 6017 differing pixels); fix `64334fd` reverting the background-settle trial entirely after run 53143427333 flipped DataGrid (43309 differing pixels), restoring d5dc692 baselines and recording the trial evidence in the new golden drift ledger in docs/EXECUTED-COVERAGE.md; harvest `aede551` from run 53143883222 (input/tag/card pockets, shell 424-pixel drift left uncopied); PERF `4839653` re-recorded from run 53144307408 at `aede551` (coverage 67.3, counts 846/103, watch clear); Release `3751c95`; tag `v2.3.3` at `3751c95` (annotated, peeled == Release commit, never moved), tag run 53145584437 FULL with exactly 4 assets and SBOM spot-check (CycloneDX 1.5, 13 components, 4 Nice3point purls). CI chain 53142374310 -> 53142843400 -> 53143427333 -> 53143883222 -> 53144307408 -> 53144726922 FULL -> release 53145166527 FULL. Gates: net10 846, Logic 103, classifier 108, harvest 27.
- **27-B PERF recording integrity** — shipped as 2.3.4: slice `3a83ad5` (anchored exactly-one coverage+branch and counts recording sentences byte-identical in recorder and gate, historical 1.10.0 quote restored to 58.0 %, recorder render/coverage/scenario characterization tests wired into CI (11 -> 16), five negative clone-fixture mutants for the 26-C hardening (classifier 108 -> 113), fresh-budget quotes anchored to caveat+Budgets, watch escalation suffix cross-checked against the previous recording via git show, source-derivable assembly-size literals gate-bound, warm-process caveat reworded, fresh maxima comment refreshed to 704.5/1455.8); PERF `10f4b34` re-recorded from run 53147242334 at `3a83ad5` (coverage 67.3, counts 846/103, watch clear, historical quote preserved by the anchored recorder); Release `8f1a4d7` including card goldens harvested from run 53147701973 at `10f4b34` (2.3.3-text actuals, docs/3.png synced, gate green); tag `v2.3.4` at `8f1a4d7` (annotated, peeled == Release commit, never moved), tag run 53148808298 FULL with exactly 4 assets and SBOM spot-check (CycloneDX 1.5, 13 components, 4 Nice3point purls). CI chain 53147242334 -> 53147701973 FULL -> release 53148244975 FULL. Gates: net10 846, Logic 103, classifier 113, recorder 16.
- **27-C converter/helper parity** — shipped as 2.3.5: slice `abc7fbb` (HalfToCornerRadiusConverter offset collapses non-finite to 0; Divider.Inset wrapper carries the panel twin IsValidThickness validator with inventory 97 -> 98; HelperText whitespace unified on the HelperTextToHelpTextConverter and ObjectNotNullOrEmptyToVisibilityConverter paths; coerce callbacks pinned by a new sibling inventory fact, 19 sites incl. the PopupBox OverrideMetadata; ComboBoxItem focus-table row split (highlight + Crystal.ComboBoxItem.FocusVisualStyle adorner, MenuItem highlight-only); realized HelpText pins extended to PasswordBox and ComboBox plus a whitespace visibility fact, +4 net10 facts); fix `0aa6495` snapshot-only pin 149 -> 148 (run 53150581503 computed 148 against pin 149; the whitespace fact name-references ObjectNotNullOrEmptyToVisibilityConverter); harvest `d5500e4` names 846 -> 850 from run 53150581503 with the ci.yml pinned literal synced; fix `a35484b` EXECUTED-COVERAGE snapshot-only doc inventory 149 -> 148 (run 53151193089: only in doc ObjectNotNullOrEmptyToVisibilityConverter, doc=149 computed=148; grouping 14/100/34 restated); PERF `f0590d8` re-recorded from run 53151673708 at `a35484b` (coverage 67.4, counts 850/103, watch clear); fix `6a26856` recorder tests derive counts and the recording sentence from the tree instead of hardcoding 846 and the stale 67.3/46.4 quote (run 53152143245: lists differ [846] != [850]); Release `d64364a` including card goldens harvested from run 53152673166 at `6a26856` (2.3.4-text actuals, docs/3.png synced, gate green); tag `v2.3.5` at `d64364a` (annotated, peeled == Release commit, never moved), tag run 53153793164 FULL with exactly 4 assets and SBOM spot-check (CycloneDX 1.5, 13 components, 4 Nice3point purls). CI chain 53150581503 -> 53151193089 -> 53151673708 -> 53152143245 -> 53152673166 FULL -> release 53153272854 FULL. Gates: net10 850, Logic 103, classifier 113, recorder 16, snapshot-only 148.
- **27-D verifier twin hardening** — shipped as 2.3.6: slice `2f8f8d0` (Nice identity pin now the proper-case map Nice3point.Revit.Api.RevitAPI/RevitAPIUI - the fixture rebuilt in ci-twin form and a genuine v2.3.5 SBOM verified locally against the new verifier before the slice commit; Templates requires a content/ entry, library requires a .nuspec entry and unique zip entries; artifacts/ inventory counts directories; third-party nodes pin type/name/purl-prefix/version/supplier, root pins publisher BIMSoftwareDev, document pins version 1; analyzer pin value bound to its record line in _analyzer_record_ok) with 7 new verifier mutants (suite 33 -> 40) and 2 analyzer other-line negatives in the classifier suite (113, unchanged count). Tools-only slice: no test-name, golden or PERF-input movement, no PERF re-record (slice CI run 53155962837 FULL on first run). Release `5b346bf` including card goldens harvested from run 53155962837 at `2f8f8d0` (2.3.5-text actuals, docs/3.png synced, gate green); tag `v2.3.6` at `5b346bf` (annotated, peeled == Release commit, never moved), tag run 53157007496 FULL with exactly 4 assets and the genuine downloaded assets verified locally with the hardened verifier (ec=0; CycloneDX 1.5, 13 components, 4 Nice3point purls, document version 1). Release CI 53156470924 FULL. Gates: net10 850, Logic 103, classifier 113, verifier 40, recorder 16.
- **27-E UXW gate content truth** — shipped as 2.3.7 under the new bump-first ordering: slice `02b86b1` (_announcement_golden_problems gains _card_ancestry_problems - each card path's last train commit must be descendant-or-equal of the last announcement commit via git log/merge-base, with uncommitted local harvests skipped and clean CI trees checked; docs/RELEASE.md step 3 rewritten to bump-push-harvest-tag with the "in the same commit" wording gone; 2 scratch-repo ancestry tests prove a pre-bump harvest now fails and a post-bump harvest passes, classifier suite 113 -> 115); slice CI run 53158757203 FULL. Release `538bca2` (bump only, card gate red by design pre-harvest) -> run 53159363082 (Test leg success, Build card gate failure expected) -> harvest `035efed` with card goldens and docs/3.png harvested from run 53159363082 actuals (2.3.7 announcement text) -> harvest CI run 53160002814 FULL with the ancestry condition evaluating true on the clean tree. Tag `v2.3.7` points at the harvest commit `035efed`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved), as the new runbook prescribes; tag run 53160415884 FULL with exactly 4 assets, genuine assets verified locally with the hardened verifier (ec=0; CycloneDX 1.5, 13 components, 4 Nice3point purls). No PERF re-record (tools/docs-only slice, no measurement inputs moved). Gates: net10 850, Logic 103, classifier 115, verifier 40, recorder 16.
- **27-F living-set/governance completion** — shipped as 2.3.8 under bump-first ordering: slice `d7892cc` (living set completed with CODE_OF_CONDUCT.md, .github/pull_request_template.md and samples/CrystalClashRevitDemo/README.md, read once into one dict for the licence/plural-leg/UK scans, missing rels now problems, exact membership plus existence pinned; one plural-leg tuple over the whole set with PERF/EXECUTED/RELEASE dedicated bans retired into it and RELEASE legacy tokens kept as additions; colours? -> colour\w* and licences? -> \blicenc\w+; English headline nonzero anchor plus nuget segment mutant; exactly-one pause/trigger line per train with the duplicate 2026-12-31 pause line removed and the shipped 2.3.0 trigger line rewritten with train-specific evidence, the #30 skeleton banned; PATCH justification restorative-only (documented-fallback positive flipped to negative); per-group flaky citations (until+group key before first dot, run id, flaky/renew wording, group name or row count) triggered at .0 trains or on any until-change vs the previous tag, with the call site reading the prev-tag allowlist; RELEASE.md support-expiry step naming the six gate-flagged files plus a dated owner line, replacement wording left owner-held (the step names 2027-03-29 so the post-window gate flags 7 sites including RELEASE.md itself); harvest download refuses without a resolvable HEAD SHA, missing gh prints guidance, PERF hint only for the probe-verified id returned by download_leg, perf_rerecord probes CI+HEAD before writing; bindings suite prints the pwsh-skip note and honors CRYSTAL_REQUIRE_PWSH=1; classifier 115 -> 121, harvest suite 27 -> 31); slice CI run 53162912107 FULL on first run. Release `424f023` (bump only) -> run 53163695362 (Test leg success, Build card gate failure by design) -> harvest `ea7712f` (card goldens and docs/3.png from run 53163695362 actuals at 2.3.8 text, plus the justification wording fix: the refuses stem in the OPS-01 bullet reddened the post-harvest --check, reworded to stops with an error) -> harvest CI run 53164305767 FULL. Tag `v2.3.8` points at the harvest commit `ea7712f`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53165141154 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). No PERF re-record (tools/docs-only). Gates: net10 850, Logic 103, classifier 121, verifier 40, harvest 31, recorder 16, bindings 12 (5 skipped, note printed locally).
- **27-G architecture/docs residuals** — shipped as 2.3.9 under bump-first ordering: slice `c7127b6` (check() one phase table returning (problems, notes) with check() the only printer and _flaky_expiry_phase extracted; _perf_budget_problems split into ms/alloc/window/fresh return-list sub-phases with _perf_cell_ints/_perf_lists2 lifted and every PERF sub-phase on the return contract; classify_snapshot_diff decomposed into _obsolete_transitions/_member_removals/_member_additions/_header_diff over one shared _segment_changes loop, the type payloads from the raw-lhs _lhs_segment_payloads scan the parsed keys strip; recorder _render_perf split into _render_rows/_render_allocs/_render_counts with the consecutive-raised watch state computed in _validate_measurements and the collect dict dump replaced by a one-line summary; one shared anchored PERF-budget parser in tools/perf_consts.py used by the gate and the recorder, with verify/harvest mains decomposed into collect/check/render phases behind thin mains; SideNavigation InitItems deduped into PruneSideSubscriptions/AdoptPresetSelection helpers over private _side* state; Crystal.Motion token values and the full radius scale pinned inside existing facts; docs-index tooling list completed from the tools inventory and pinned in DocsIndexTests; publish.yml explicit cancel-in-progress false; UPSTREAM step-1 --replace-all form, recount-anchor convention (tag/parent tree, HEAD reads +1) and RELEASE/UPSTREAM narrative tense sweep; classifier 121, recorder 16, harvest 31, verifier 40 unchanged); snapshot harvest `7f7603f` from run 53168335698 at `c7127b6` (two protected helper lines); fix `aa1eb63` making the helpers internal like HookSideContainers after run 53169022566 post-PERF --check flagged PATCH public-API additions (AdoptPresetSelection, PruneSideSubscriptions) vs v2.3.7, snapshot reverted; PERF `0bca839` re-recorded from run 53169723229 at `aa1eb63` (coverage 67.3, counts 850/103, watch clear); slice CI run 53170340723 FULL. Release `5e04701` (bump only) -> run 53171171387 (Test leg success, Build card gate failure by design) -> harvest `9d31cc5` (card goldens and docs/3.png from run 53171171387 actuals at 2.3.9 text) -> harvest CI run 53172016999 FULL. Tag `v2.3.9` points at the harvest commit `9d31cc5`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53172559989 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 850, Logic 103, classifier 121, verifier 40, harvest 31, recorder 16, bindings 12 (5 skipped). Round 27 complete with this slice.
