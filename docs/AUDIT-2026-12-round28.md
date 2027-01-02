# Audit round 28 — Crystal.UI fork (docs-only)

Base: `develop` HEAD `d5fc0bb` (27-G ship-log; round 27 complete), version 2.3.9, tree clean
at audit start (972 tracked files, 21 resx files, 13 root READMEs). Thirteen
role auditors ran read-only in parallel; their papers are `/tmp/audit28/F28-<ROLE>.md` on the
audit machine. Round-27 closures were re-verified per role against
`docs/AUDIT-2026-12-round27.md` and `/tmp/audit27/F27-<ROLE>.md`; the assembler personally
re-verified both P2 findings below against current code (a live classifier probe for
F28-CON-01: de novo `[Obsolete(error: true)]` classifies non-breaking while the flipped
form is breaking; harvest write order vs the before-any-write message for F28-QA-01) plus
spot checks (PERF.md "at the the" segments, duplicate checklist item 7, the 955-commit
recount, the Revit 2024 sample title, six-vs-seven expiry enumeration, publish curls).
No P0 or P1 was filed by any role.

Gates at audit base: net10 tests 850, LogicTests 103, classifier suite 121, verifier suite 40,
harvest tests 31, recorder tests 16, workflow bindings 12 (5 skipped), snapshot-only 148,
exported 251, theme consts 488, coverage floors line 64.0 / branch 0.42, PERF recording run
53169723229 @`aa1eb63` (coverage 67.3, branch 46.3, counts 850/103, watch clear),
analyzer pin `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4. Upstream recount at HEAD:
955 commits ahead of `db199fa` (912 at the `de391da` tag anchor printed in UPSTREAM.md),
0 behind, upstream still at `db199fa`.

## 1. Scores (round 27 — round 28)

| Role | Round 27 | Round 28 | Delta |
| :--- | ---: | ---: | ---: |
| ARCH | 8 | 9 | +1 |
| DSGN | 9 | 9 | 0 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 8 | 0 |
| PERF | 7 | 8 | +1 |
| I18N | 9 | 9 | 0 |
| UXW | 7 | 8 | +1 |
| DOCS | 8 | 8 | 0 |
| CON | 7 | 7 | 0 |
| PM | 8 | 8 | 0 |
| OPS | 9 | 9 | 0 |
| UP | 9 | 9 | 0 |
| **Sum / average** | **104 / 8.00** | **107 / 8.23** | **+3 / +0.23** |

## 2. Registry (canonical, duplicates merged)

Raw filings: 63 (P0 0 · P1 0 · P2 2 · P3 61). Canonical after merging cross-role duplicates:
**58 (P0 0 · P1 0 · P2 2 · P3 56)**. Merges: F28-UXW-01 absorbs F28-I18N-02 (same
sample Revit 2024 title); F28-QA-05 absorbs F28-I18N-03 (hand-listed living-set tail);
F28-PM-03 absorbs F28-QA-03 (flaky per-group substring collapse); F28-DOCS-01 absorbs
F28-PM-04 (six-vs-seven expiry enumeration); F28-UP-01 absorbs F28-DOCS-02 (recount frozen
at the 2.3.2 tag anchor).

| ID | Sev | Role(s) | Finding | Slice |
| :--- | :--- | :--- | :--- | :--- |
| F28-CON-01 | P2 | CON | De novo `[Obsolete(error: true)]` on a clean member/type classifies as non-breaking (assembler probe: breaking False, one deprecated transition): the error-flip gate only fires when the member was already obsolete, so the one-step path rides a PATCH while the identical two-step end state is breaking | 28-B |
| F28-QA-01 | P2 | QA | Harvest writes the pinned test-name lists and the snapshot before the golden validations complete; a golden refusal (exit 2) leaves partial writes behind a message that claims refusal before any write | 28-B |
| F28-ARCH-01 | P3 | ARCH | check() phase table unified the print contract, but data contracts stay adapter-shaped: inter-phase state via nonlocal, the living-doc gate still buried in its phase function | 28-D |
| F28-ARCH-02 | P3 | ARCH (+PERF-03) | PERF sub-phase split delivered, but duplicate parsers and a mutate-in-closure budget reader survive inside it; headroom is the new nested-helper body | 28-C |
| F28-ARCH-03 | P3 | ARCH | Classifier orchestrator is 45 lines, but the two type-payload maps are still built by two independent full-text scans of the same snapshot text | 28-D |
| F28-ARCH-04 | P3 | ARCH | Recorder render split delivered; _validate_measurements (96 lines, six-tuple return) and apply_segments (86 lines, five segments) are the successor bodies | 28-C |
| F28-ARCH-05 | P3 | ARCH (+PERF-03) | Tools/tests coupling beyond the budget parser: PERF sentence shapes and computed-property parsers duplicated between gate and recorder | 28-C |
| F28-ARCH-06 | P3 | ARCH | SideNavigation: fields privatized and helpers extracted, but the InitItems sequence is still duplicated between base and rail and the hook obligation is still a manual ritual | 28-D |
| F28-ARCH-07 | P3 | ARCH | bump_version.py remains a 2845-line single module; each decomposition precipitated successor bodies inside it | 28-D |
| F28-DSGN-01 | P3 | DSGN | Crystal.ToolTip timing token values unpinned against the ApplyDefaultServiceTimings defaults (150/100/12000) | 28-E |
| F28-DSGN-02 | P3 | DSGN | Easing token values (element type and EasingMode) unpinned | 28-E |
| F28-DSGN-03 | P3 | DSGN | Radius caps 8/10/12 are non-binding at the base-8 pin: the table cannot tell a cap retune upward | 28-E |
| F28-CMP-01 | P3 | CMP (+A11Y-02) | TextVisibilityConverter: whitespace-only text still shows its (empty) target | 28-A |
| F28-CMP-02 | P3 | CMP | CrystalErrorDialog: whitespace title bypasses the localized default in the coerce and all three title constructors | 28-A |
| F28-CMP-03 | P3 | CMP (+A11Y-02) | Description/Counter Has* predicates: whitespace-only strings enable an empty description/counter presenter | 28-A |
| F28-CMP-04 | P3 | CMP | Coerce inventory residual: a lambda coerce (and any non-matching OverrideMetadata coerce) passes the pin silently | 28-E |
| F28-A11Y-01 | P3 | A11Y | Manual checklist has two item 7s: the 27-C ear item was inserted without renumbering | 28-H |
| F28-A11Y-02 | P3 | A11Y (+CMP-03) | CheckBox/RadioButton whitespace-only helper text still becomes the HelpText description; the three direct setters are unguarded and unpinned | 28-A |
| F28-A11Y-03 | P3 | A11Y | The manual ear item element-content and whitespace sub-cases have no demo field to run against | 28-H |
| F28-QA-02 | P3 | QA | Golden drift ledger expiry is prose-only; the shell baseline drift persists and demo views still render at t=0 | 28-F |
| F28-QA-04 | P3 | QA | STA census needle misses the whitespace form its own detector catches; pump budgets are cooperative only | 28-E |
| F28-QA-05 | P3 | QA (+I18N-03) | Headline pins remain EN-relative with a synchronized badge anchor; the living-set tail is still hand-listed | 28-F |
| F28-QA-06 | P3 | QA | Snapshot-only census: identity is pinned, but the triage classification is only arithmetic | 28-E |
| F28-QA-07 | P3 | QA | Classifier fixture: derived train and negative card e2e landed, but the refresh simulation is still content-blind and PERF verification is always waived | 28-B |
| F28-QA-08 | P3 | QA | Retained multi-target shapes persist; the margin helper silently truncates extra targets; the snapshot waiver still couples the card gate | 28-B |
| F28-PERF-01 | P3 | PERF | Recorder label templates write "at the the slice ..." into PERF.md (live, x3); the recorder test enshrines "recording recording" | 28-C |
| F28-PERF-02 | P3 | PERF | Canonical warm-process caveat claims min-of-three for asserted rows; the switch row is min-of-five and the thinnest headroom (1.2x at recording) | 28-C |
| F28-PERF-03 | P3 | PERF (+ARCH-02/05) | The one-place parser claim is false for theme/ceiling/fresh budgets: three duplicated parsers remain outside perf_consts | 28-C |
| F28-PERF-04 | P3 | PERF | Stale calibration comments in the perf test headers (per-thread cache, 50/87/50 ceilings, about-3x fresh ratios, blanket min-of-three) | 28-C |
| F28-PERF-05 | P3 | PERF | Recorder run probe is weaker than the gate run verification and hardcodes the repo slug | 28-C |
| F28-PERF-06 | P3 | PERF | Remaining first/last-match parses in the PERF gate/recorder (the anchored-sentence defect class, siblings) | 28-C |
| F28-PERF-07 | P3 | PERF | No negative tests for the 27-B gate checks (watch suffix, anchored coverage/counts, assembly literals); recorder collect() still untested | 28-B |
| F28-PERF-08 | P3 | PERF | Currency pin-only classifier exempts pure line reorderings in counted files (sorted-multiset comparison) | 28-C |
| F28-PERF-09 | P3 | PERF | Unbound PERF literals residual: tree shape 610/61, satellite about 6 KB, window 1 ms floor | 28-C |
| F28-I18N-01 | P3 | I18N | UK gate misses the labell... family already present in six living-doc lines, and every other -ise/-ence family outside its stem list | 28-F |
| F28-UXW-01 | P3 | UXW (+I18N-02) | Sample search window titles itself Revit 2024, a host the net10-only sample cannot run on | 28-H |
| F28-UXW-02 | P3 | UXW | Sample detail preview pair-card rows and Resolution labels diverge from the live window in the README screenshots | 28-H |
| F28-UXW-03 | P3 | UXW | Results preview Export ToolTips add a word the live window does not have (7 demo rows vs 7 rows) | 28-H |
| F28-DOCS-01 | P3 | DOCS (+PM-04) | RELEASE support-expiry step enumerates six gate-flagged files; the gate flags seven, including RELEASE.md itself | 28-H |
| F28-CON-02 | P3 | CON | Package-content pins: the Templates branch still accepts a directory-only content/ entry, duplicate entries and a nuspec-less zip; the library nuspec pin is presence-only | 28-G |
| F28-CON-03 | P3 | CON | The .snupkg is digest-checked but never opened: an empty or non-zip symbol package verifies at exit 0 | 28-G |
| F28-CON-04 | P3 | CON | SBOM envelope residual: third-party hashes, font purl/version pairing, metadata.tools/timestamp, Templates description and file-component bom-ref form unpinned | 28-G |
| F28-CON-05 | P3 | CON | CI asset-set steps still inventory -File only, while the verifier counts directories: the twin steps disagree on what artifacts/ may contain | 28-G |
| F28-CON-06 | P3 | CON (+PM-03) | Flaky-citation gate: the row-count alternative is discharged by digits inside the until-version itself; a brand-new flaky row triggers no citation duty | 28-B |
| F28-CON-07 | P3 | CON | Golden-refresh trigger still keys on extracted version numbers only: a wording-only announcement change needs no golden refresh (F27-CON-07 residual) | 28-B |
| F28-CON-08 | P3 | CON | Workflow-bindings SBOM pin is substring-only: cultures, asset names, Nice versions, third-party identity and file bom-ref form drift between ci.yml and the verifier unseen | 28-F |
| F28-CON-09 | P3 | CON | Analyzer record: source and version may be composed across two different Analyzer pin lines, neither a complete record | 28-F |
| F28-PM-01 | P3 | PM | Waiver lookup has no uniqueness guard: first match wins, unlike pause/trigger/stamps | 28-B |
| F28-PM-02 | P3 | PM | Trigger/pause evidence tokens are unbound: wrong counts, generic deferrals and filler reasons all pass | 28-B |
| F28-PM-03 | P3 | PM (+QA-03, +CON-06) | Flaky per-group citation collapses: one CrystalRevitPlugin line satisfies the Crystal group by substring, and any 5-digit run id passes | 28-B |
| F28-PM-05 | P3 | PM | PATCH justification: restorative form enforced, but out-of-stem paraphrases still pass unchecked | 28-B |
| F28-PM-06 | P3 | PM | Narrative drift, new instances: stale flaky parenthetical in the checklist, trigger block out of order | 28-H |
| F28-OPS-01 | P3 | OPS | Bindings loud-skip note fires only on the direct-script path (the __main__ guard); discovery runners stay silent | 28-B |
| F28-OPS-02 | P3 | OPS | Manual-publish nuget.org liveness curls carry no timeout | 28-G |
| F28-OPS-03 | P3 | OPS | Per-event CI concurrency lets a manual dispatch race the push tag train for the same tag | 28-G |
| F28-OPS-04 | P3 | OPS (+PERF-05) | Standalone PERF re-record probe has no regression test | 28-B |
| F28-UP-01 | P3 | UP (+DOCS-02) | Printed recount trails HEAD by 43 commits (955 vs printed 912 at de391da): the 27-G ship-log did not re-anchor, and the so-HEAD-reads-+1 convention was not applied | 28-H |
| F28-UP-02 | P3 | UP | Step-1 pre-existing-remote path pins the fetch refspec and the push-proof but never pins or verifies the fetch URL itself (scratch-verified with a wrong URL) | 28-H |

## 3. Role summaries

- **ARCH (9, +1)** — 6 of 7 round-27 findings closed as filed (phase table, budget split, classifier decomposition, recorder split, shared parser, single-module question narrowed); the SideNavigation residual (F27-ARCH-05) persists as F28-ARCH-06: helpers landed over private state, but the InitItems sequence is still duplicated and the hook obligation is still a manual ritual with no compiler enforcement. Seven new P3s are successor-body findings in the shapes 27-G created (adapter-shaped phase contracts, duplicate parsers inside the split, twin full-text type-payload scans, the 96-line validate and 86-line apply_segments, sentence/computed-property duplication, the 2845-line module). Score rises because every round-27 item landed and the residuals are now one level down, honestly smaller.
- **DSGN (9, 0)** — F27-DSGN-01 (motion token values) closed fully by the Metrics.xaml pin; F27-DSGN-02 (radius scale) closed as specified, with the caps-binding sub-residual refiled as F28-DSGN-03 (at base 8 the 8/10/12 caps never bind, so an upward retune passes). New: ToolTip timing token values (150/100/12000) and easing token type/EasingMode values are unpinned in the same way motion was. Older residuals F26-DSGN-01/02 and F25-DSGN-01 stay closed.
- **CMP (8, 0)** — F27-CMP-01..04 all verified closed at HEAD with test/inventory evidence, 0 regressed. The four new P3s are the next whitespace/coerce neighbours: TextVisibilityConverter shows an empty target for whitespace-only text (the class 27-C unified on the other paths), CrystalErrorDialog's whitespace title bypasses the localized default in coerce and all three constructors, Description/Counter Has* predicates treat whitespace as present, and the coerce inventory pin still passes a lambda coerce or a non-matching OverrideMetadata coerce silently.
- **A11Y (7, 0)** — Round-27 A11Y-01..03 closed 3/3 (residuals refiled fresh), F22-A11Y-01..04 still closed 4/4. Contrast audit exit 0 (223/223 paired per scheme, 5 pinned WARN rows, 0 FAIL). New: the manual checklist now has two item 7s (the 27-C ear item inserted without renumbering), CheckBox/RadioButton whitespace-only HelpText reaches the description unguarded in three templates, and the ear item's element/whitespace sub-cases have no demo field (18 string HelperText sites, 0 element/whitespace). The manual Windows pass remains unrun (human-owned; docs/A11Y-FOCUS.md status checked).
- **QA (8, 0)** — 3 closed (fixture derivation, living-set, dead branches; residuals refiled), 5 residual (golden determinism, flaky citations, headline anchors, snapshot census, card ancestry), 0 regressed. One new P2: harvest still writes pins and snapshot before goldens validation completes, behind a before-any-write refusal message. Seven new P3s span the drift-ledger expiry being prose-only with the shell baseline still drifting at t=0, the flaky substring collapse, the STA census needle, EN-relative headline anchors, arithmetic-only snapshot triage, the content-blind fixture refresh with always-waived PERF verification, and retained multi-target shapes with margin truncation and waiver coupling.
- **PERF (8, +1)** — 5 of 7 round-27 findings closed (the P2 anchored recording sentences and the watch-suffix gate verify live at HEAD; currency clean at HEAD, all printed headrooms recompute); 2 residual (fresh about-3x wording, unbound tree/satellite/floor literals), refiled as F28-PERF-04/09. Nine new P3s: the recorder now writes "at the the slice" into PERF.md three times (live in the 27-G recording) while its test enshrines "recording recording"; the warm caveat still claims min-of-three for the min-of-five switch row, which recorded the thinnest headroom (1.2x); the one-place parser claim is bypassed by three duplicated theme/ceiling/fresh parsers; stale calibration comments; a recorder probe weaker than the gate's with a hardcoded slug; remaining first/last-match parses; missing negative tests for the 27-B hardening; the pin-only currency classifier exempting line reorderings; and the unbound-literals residual.
- **I18N (9, 0)** — F27-I18N-01/02 closed, 0 residual, 0 regressed (21 resx files x 39 keys verified complete; 13 root READMEs). New: the UK gate misses the labell... family already present in six living-doc lines and every other -ise/-ence family outside its stems; the sample search window still claims the retired Revit 2024 host (merged into F28-UXW-01); and the living-set tail is still hand-pinned, so a future English doc would not auto-enroll (merged into F28-QA-05).
- **UXW (8, +1)** — Both round-27 findings closed: bump-first ordering held across 2.3.7-2.3.9 with docs/3.png showing 2.3.9, and the .NET 8 demo labels are gone (WPF (.NET 10) pinned, docs/4.png re-harvested). Three new P3s are sample-preview truth defects of the same family: the Revit 2024 window title on a net10-only sample, detail-preview pair-card/Resolution rows diverging from the live window, and Export ToolTips that add a word ("7 demo rows" vs live "7 rows").
- **DOCS (8, 0)** — Round-27 DOCS-01..03 all closed (PERF attribution, unified plural-leg scan, tooling list plus pin). Two new P3s: the RELEASE support-expiry step enumerates six gate-flagged files while the gate flags seven including RELEASE.md itself (absorbs F28-PM-04), and the UPSTREAM divergence counts remain anchored at the 2.3.2 tag through seven trains with no gate or checklist step refreshing them (merged into F28-UP-01).
- **CON (7, 0)** — The round-27 verifier hardening re-verifies at HEAD (Nice case fixed against the twin with a ci-form fixture, Templates/library content pins, directory-counting inventory, third-party/root/document identity pins, analyzer line binding; verifier suite 40 green, twins agree today: cultures 20=20, assets 4=4, Nice versions both sides, snapshot-only 148, theme 488). The held score is capped by a new P2 in the classifier itself (F28-CON-01, assembler-probed) and eight P3 residuals one layer deeper: Templates/snupkg content edges, the SBOM envelope around the new identities, the ci -File twins, flaky citations discharged by until-version digits, the still version-only golden trigger, substring-only twin bindings, and cross-line analyzer composition.
- **PM (8, 0)** — 1 closed, 5 closed-narrowed, 1 owner-held residual (bus factor/signing, F27-PM-05), 0 regressed. Six new P3s, all agent-side: waiver lookup without a uniqueness guard, trigger/pause evidence tokens unbound (wrong counts and filler pass), the flaky per-group substring collapse with any 5-digit run id (absorbs F28-QA-03), the six-vs-seven expiry enumeration (merged into F28-DOCS-01), out-of-stem PATCH-justification paraphrases, and two new narrative-drift instances (stale flaky parenthetical, trigger block order).
- **OPS (9, 0)** — 3 closed (publish concurrency outright; harvest/PERF probing closed in code with residuals refiled as F28-OPS-04/-01), 0 regressed; the first nuget.org publish (F23-OPS-01) stays owner-held open and is not counted. Four new P3s: the bindings loud-skip note fires only on the direct-script path while discovery runners stay silent, manual-publish liveness curls without timeouts, per-event CI concurrency letting a manual dispatch race the push tag train for the same tag, and the standalone PERF probe with no regression test.
- **UP (9, 0)** — F27-UP-01 closed (--replace-all verified rc=0 on fresh/narrow/multi-valued/missing-key remotes; first-of-two phrasing gone); F27-UP-02 closed as written (anchor convention at step 3, ahead-count dropped at the Last-checked line) with the residual-in-effect refiled as F28-UP-01: the printed recount still sits at de391da (912 ahead) while HEAD reads 955 ahead / 982 files / +126,638/-33,637 (A695/M237/D50), a 43-commit lag because the 27-G ship-log did not re-anchor. New F28-UP-02: the step-1 pre-existing-remote path never pins or verifies the fetch URL (scratch-verified with a wrong URL, both pins rc=0). Live upstream zero drift re-proved (db199fad, only tag Latest, no open PRs); the first-publish 404 disclosure remains accurate.

## 4. Slice plan (28-A — 28-H)

No MINOR is scheduled by this plan: every slice is PATCH by construction unless the bump
classifier proves otherwise at release time (watch 28-A: whitespace behavior changes ship no
public/protected API or theme-key change, so PATCH is expected; watch 28-D ARCH-06: any
protected-surface widening stops the slice for a MINOR decision instead of riding PATCH —
if the classifier demands MINOR anywhere, stop and report with the evidence, slice stays on
develop). PERF re-record rides every slice whose src/tests measurement inputs move (28-A,
28-C segments, 28-E pins, 28-H sample/demo sources); golden harvest rides 28-F (QA-02 shell
re-settle) and every bump-first release train.

- **28-A whitespace behavior sweep (PATCH, src/tests)** — F28-CMP-01, F28-CMP-02, F28-CMP-03,
  F28-A11Y-02: one whitespace predicate for converters, Has* predicates, the error-dialog
  title coerce/constructors and the CheckBox/RadioButton HelpText setters, pinned by facts
  on each path. PERF re-record from the slice CI run (src inputs move).
- **28-B gate integrity (PATCH, tools/tests)** — F28-CON-01 (P2: de novo error:true obsolete
  is breaking), F28-QA-01 (P2: harvest validates everything before any pin/snapshot write),
  F28-CON-06, F28-CON-07, F28-PM-01, F28-PM-02, F28-PM-03 (incl. F28-QA-03), F28-PM-05,
  F28-QA-07, F28-QA-08, F28-OPS-01, F28-OPS-04, F28-PERF-07: classifier/gate strengthening
  only, no shipped API change. CON-07 content trigger rides the bump-first golden harvest.
- **28-C PERF recorder and budget truth (PATCH, tools/tests/docs)** — F28-PERF-01..09 with
  F28-ARCH-02, F28-ARCH-04, F28-ARCH-05: label templating without the double article, honest
  warm caveat (min-of-five switch), theme/ceiling/fresh parsing into perf_consts, stale
  calibration comments, recorder probe at gate strength without a hardcoded slug, anchored
  remaining parses, pin-only reorder currency. PERF re-record own commit from the slice CI
  run so the live "at the the" segments are rewritten by the fixed recorder.
- **28-D architecture residuals (PATCH, tools/src/tests)** — F28-ARCH-01, F28-ARCH-03,
  F28-ARCH-06, F28-ARCH-07: phase data contracts without nonlocal adapters, one type-payload
  scan feeding both maps, the full InitItems sequence deduped internally (protected surface
  widening stops for MINOR), and the bump_version module seams. Snapshot watch: internal
  only, snapshot must stay byte-identical.
- **28-E pins completion (PATCH, tests)** — F28-DSGN-01, F28-DSGN-02, F28-DSGN-03 (caps bind
  at a larger base), F28-CMP-04, F28-QA-04, F28-QA-06: extend existing facts; PERF re-record
  if the edited test files are measurement inputs (they are).
- **28-F living-set, headline and twin pins (PATCH, tools/docs/tests)** — F28-QA-05
  (incl. F28-I18N-03), F28-I18N-01, F28-QA-02 (shell re-settle with golden harvest),
  F28-CON-08, F28-CON-09: absolute headline anchors, auto-enrolled living tail, widened UK
  stems (labell... present in living docs today), drift-ledger expiry made mechanical,
  bindings SBOM pins at verifier strength, single-line analyzer records.
- **28-G verifier envelope and publish workflow (PATCH, tools/ci)** — F28-CON-02,
  F28-CON-03, F28-CON-04, F28-CON-05, F28-OPS-02, F28-OPS-03: Templates/snupkg content pins
  at library strength, SBOM envelope pins (hashes, purl/version pairing, tools/timestamp,
  description, bom-ref form), ci -File twins aligned with the directory-counting verifier,
  curl timeouts, per-tag publish concurrency. Genuine-assets re-verification at release:
  the hardened verifier must still accept the previously published release assets.
- **28-H docs, upstream and sample truth (PATCH, docs/demo/samples)** — F28-UP-01
  (incl. F28-DOCS-02: re-anchor the recount in this slice ship-log at the tag/parent tree
  per the step-3 convention), F28-UP-02, F28-DOCS-01 (incl. F28-PM-04), F28-PM-06,
  F28-A11Y-01, F28-A11Y-03, F28-UXW-01 (incl. F28-I18N-02), F28-UXW-02, F28-UXW-03:
  fetch-URL pin in step 1, seven-file expiry enumeration, checklist renumbering, the demo
  ear field, and the sample title/preview truth fixes. PERF re-record if sample/demo
  sources move in the slice (they do for the title and demo field).

Human items carried (not slices): H1 provision `NUGET_API_KEY` and the first nuget.org publish
(owner deferred; github-only records inside their 366-day freshness); H2 manual Windows a11y
pass (checklist in `docs/A11Y-FOCUS.md`, still unrun, human-owned); F27-PM-05 bus-factor
identities and signing (owner decision); F27-PM-04 replacement support text for the
post-2027-03-29 wording (owner decision; the RELEASE expiry step exists since 27-F and
28-H recounts its file list).

## 5. Ship log

- **28-A whitespace behavior sweep** — shipped as 2.3.10 under bump-first ordering: slice `77ca0b0` (TextVisibilityConverter collapses whitespace-only text; CrystalErrorDialog whitespace title takes the localized default in the coerce and all three constructors; GroupBox/Expander Description and TabItem/TreeViewItem Counter Has* predicates test whitespace; CheckBox/RadioButton/CardRadioButton HelpText setters routed through HelperTextToHelpTextConverter; one new net10 fact); fix `82c59e5` after run 53180364464 (bare StaRunner.Run census 344 over the 343 ceiling, new fact on RunVisual; snapshot-only computed 146 vs pin 148, pin and EXECUTED-COVERAGE inventory to 146 with behavioral 34->32 as GroupBoxAssist and TextVisibilityConverter became name-referenced; converters xmlns moved onto the controls line so theme line numbers hold); fix `65ce1c6` (doc list lines for both types dropped, doc=148 computed=146); names harvest `795ed44` (net10 850->851, ci.yml literal synced); fix `db7b828` after run 53182958902 (template converter routing flagged PATCH theme-key value changes for Crystal.CheckBox/RadioButton/CardRadioButton vs v2.3.8: templates reverted byte-identical, HelperText DPs gained coerce callbacks); fix `a654262` after run 53183968097 (coerce callbacks flagged snapshot dp-segment retargets and PATCH additions: whitespace now normalized in OnHelperTextChanged storing null, no DP-metadata or template change, snapshot and coerce inventory untouched); PERF `757dec8` re-recorded from run 53184996228 at `a654262` (coverage 67.5, counts 851/103); slice CI run 53185778923 FULL. Release `e6ce17e` (bump only) -> run 53186628162 (Test leg success, Build card gate failure by design) -> harvest `4b1d018` (card goldens and docs/3.png from run 53186628162 actuals at 2.3.10 text) -> harvest CI run 53187311276 FULL. Tag `v2.3.10` points at the harvest commit `4b1d018`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53187869820 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 103, classifier 121, verifier 40, harvest 31, recorder 16, bindings 12 (5 skipped), snapshot-only 146.
- **28-B gate integrity** — shipped as 2.3.11 under bump-first ordering: slice `bbea5e1` (classifier de novo error-obsolete breaking via _obsolete_transition on the not-old branches, F28-CON-01; harvest preflight-all-then-write with the _plan_goldens extraction, both-TRX validation before any pin write, exactly-one Counters fail-closed, find_trx refuse-multiple, selective-zero refuse, F28-QA-01; flaky citation token boundaries so CrystalRevitPlugin never cites the Crystal group, count fallback dropped for 1-row groups and computed on the until-stripped line, run id floor 9 digits, brand-new rows carry the duty, missing previous allowlist fails closed, F28-CON-06/F28-QA-03/F28-PM-03; announcement wording-only changes trigger the card golden refresh and ancestry checks, F28-CON-07; waiver lookup asserts exactly one line, F28-PM-01; trigger review binds the computed consecutive count and the unprovisioned key, pause decision binds the key for github-only, F28-PM-02; PATCH justification stems gain fails fast and no longer accepted, F28-PM-05; margin helper and floors parsers assert single-leg cardinality and the card gate waives on its own CRYSTAL_ALLOW_STALE_CARD_GOLDENS, F28-QA-08; classifier fixture gains an ancestry e2e mutant, a stubbed-gh PERF verification e2e and PNG CRC/dimension asserts on refreshed goldens, F28-QA-07; PERF negatives for the watch suffix, duplicated coverage sentence, edited counts sentence and edited Icons MB, plus a synthetic collect() pin, F28-PERF-07; bindings loud-skip note hoisted into setUpModule covering pwsh and bash legs on every discovery path, F28-OPS-01; recorder _probe_run stubbed tests, F28-OPS-04; local suites classifier 132, harvest 36, recorder 21, verifier 40, bindings 12, local --check ec=0); slice CI run 53190678883 FULL with no PERF re-record (tools-only slice, recording currency unaffected). Release `e637527` (bump only) -> run 53191670827 (Test leg success, Build card gate failure by design) -> harvest `1a3308f` (card goldens and docs/3.png from run 53191670827 actuals at 2.3.11 text) -> harvest CI run 53192832408 FULL. Tag `v2.3.11` points at the harvest commit `1a3308f`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53193869471 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 103, classifier 132, verifier 40, harvest 36, recorder 21, bindings 12 (5 skipped), snapshot-only 146.
- **28-C PERF recorder and budget truth** — shipped as 2.3.12 under bump-first ordering: slice `30424f1` (recorder label normalization in apply_segments/_render_counts so the three segments read at the slice recording with no doubled article, F28-PERF-01; PERF.md caveat now states the theme-switch minimum of five timed reps and enumerates the report-only triples, F28-PERF-02; shared perf_consts anchored property parsers, tree_shape and window_floor_ms plus COVERAGE_RE/COUNTS_RE/WATCH_RE/RUN_RE/COMMIT_RE sentence shapes used by gate and recorder, F28-PERF-03/F28-ARCH-05; stale calibration comments in the StartupPerformanceTests/FreshProcessProbeTests headers, F28-PERF-04; recorder _probe_run mirrors the gate (databaseId, CI workflow, headSha at HEAD, green Test jobs) with a derived slug, F28-PERF-05; exactly-one anchors for the floor quote in its section, cache entries, watch token and run/commit citations, F28-PERF-06; ordered _pin_only_changed so a pure line swap counts as a measurement change, F28-PERF-08; gate binds the tree shape 610/61 and the window 1 ms floor and the satellite bullet is labelled hand-maintained, F28-PERF-09; pure _perf_budget_const reader and module-level _perf_table_row/_perf_table_timings, F28-ARCH-02; recorder decomposed into _headroom_map, _watch_state_and_warnings and four segment-rewrite helpers, F28-ARCH-04; local suites classifier 137, recorder 25, verifier 40, harvest 36, bindings 12 (5 skipped), net10 compile-only green); slice CI run 53197025187 (Test leg success, Build currency failure by design until re-record) -> PERF re-record `2f92d2b` from run 53197025187 at `30424f1` (line coverage 67.6) -> PERF CI run 53198263387 FULL. Release `73e56d7` (bump only) -> run 53199218054 (Test leg success, Build card gate failure by design) -> harvest `218901a` (card goldens and docs/3.png from run 53199218054 actuals at 2.3.12 text) -> harvest CI run 53200457169 FULL. Tag `v2.3.12` points at the harvest commit `218901a`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53201611046 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 103, classifier 137, verifier 40, harvest 36, recorder 25, bindings 12 (5 skipped), snapshot-only 146.
- **28-D architecture residuals** — shipped as 2.3.13 under bump-first ordering: slice `bb99398` (check contracts: migration bullet threaded through an explicit phase-context dict instead of a nonlocal cell, living-doc gate promoted to its own phase at the same print position under the distinct guard, and the stamp-train/stamp-evidence/breaking helpers converted to return-lists, F28-ARCH-01; _parse_snapshot now builds the obsolete and segment payload maps in its single pass, both raw-text scan helpers deleted and the member segment maps lifted to _segment_payload_map, F28-ARCH-03; one internal InitItemsCore template now runs the guard/filter/ItemsSource/prune/track/adopt/hook sequence for SideNavigation and NavigationRail with the public surface unchanged (the protected template-method widening stays a MINOR decision), F28-ARCH-06; classifier family extracted to tools/snapshot_diff.py behind the re-exported bv surface with the fixture copy list and docs index synced (the second free-text unpack caller in bump_version and gen_2_0_removals adjusted to the 4-tuple parse), F28-ARCH-07; harvest preflight was already extracted in 28-B; local suites classifier 137, LogicTests 103, recorder 25, verifier 40, harvest 36, bindings 12 (5 skipped), net10 compile-only green); slice CI run 53204943289 (Test leg success, Build currency failure by design until re-record) -> PERF re-record `4fb6650` from run 53204943289 at `bb99398` (line coverage 67.6) -> PERF CI run 53205819680 FULL. Release `aff307a` (bump only) -> run 53207068998 (Test leg success, Build card gate failure by design) -> harvest `7e554d9` (card goldens and docs/3.png from run 53207068998 actuals at 2.3.13 text) -> harvest CI run 53207949403 FULL. Tag `v2.3.13` points at the harvest commit `7e554d9`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53208680319 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 103, classifier 137, verifier 40, harvest 36, recorder 25, bindings 12 (5 skipped), snapshot-only 146.
- **28-E pins completion** — shipped as 2.3.14 under bump-first ordering: slice `a55b370` (F28-DSGN-01/02: ToolTip timing tokens 150/100/12000 pinned against the ApplyDefaultServiceTimings defaults in both tables and the five easing tokens pinned by element type and EasingMode, all inside the existing LogicTests motion fact; F28-DSGN-03: radius caps asserted binding at base 20, ButtonXs 10 / ButtonSm 12 / ButtonRingCompact 15 / TagSm 8 / Tag 10 / TagRing 13, inside the existing base-8 fact; F28-CMP-04: CollectUncapturedCoerce classifies coerce slots fail-closed for registrations and metadata overrides (unambiguous slots must hold a named Coerce* group or null, ambiguous 2-arg lambdas must touch the changed-event members; the (default, changed, coerce) 3-arg index was caught by a local python mirror before shipping) and the OverrideMetadata orphan scan now runs before the miss bail-out; F28-QA-04: the STA census counts through the whitespace-tolerant CountBareStaRuns probe over the recursive tree (ceiling 343 unchanged), the themed census walks recursively by relative path with the Visual subtree keeping its own exact census, and PumpFrames/PumpBackgroundPasses/PumpUntil budgets are watchdog-owned via a Timer on the captured dispatcher; F28-QA-06: the behavioral/event-args/shape-only triage lists are pinned explicitly (32/14/100) with repo-relative corpus exclusions; tests-only, LogicTests 103 green locally, net10 compile-only green); slice CI run 53211688621 (Test leg success, Build currency failure by design until re-record) -> PERF re-record `3dbed2a` from run 53211688621 at `a55b370` (line coverage 67.5) -> PERF CI run 53212433301 FULL. Release `ece2a2b` (bump only) -> run 53213624996 (Test leg success, Build card gate failure by design) -> harvest `7a20f53` (card goldens and docs/3.png from run 53213624996 actuals at 2.3.14 text) -> harvest CI run 53214408934 FULL. Tag `v2.3.14` points at the harvest commit `7a20f53`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53215172411 FULL with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 103, classifier 137, verifier 40, harvest 36, recorder 25, bindings 12 (5 skipped), snapshot-only 146.
- **28-F living-set, headline and twin pins** — shipped as 2.3.15 under bump-first ordering: slice `9595f1c` (F28-I18N-03/F28-QA-05: the living tail is glob-derived in _living_doc_rels (root *.md minus CHANGELOG.md and the README satellites in both dot and dash forms, README.md and README-nuget-eng.md kept, plus .github, templates and samples globs; the membership test mirrors the derivation and a new-root-doc mutant proves auto-enrollment), EN headline counts pinned as literals 1/1 with the CI badge exactly-once per README in the bump gate and the WPF twin; F28-I18N-01: UK stems widened (labell, relabelled/relabelling, summaris/utilis/finalis/maximis/prioritis/specialis/characteris, defenc/offenc, aluminium, storey, cheque, practis; prioritis not priorit so priority stays clean) with mutants and 11 occurrences across MIGRATION/RELEASE/SEMVER/EXECUTED corrected to en-US; F28-QA-02: the drift-ledger expiry is mechanical in _living_doc_problems (tree version at or past a ledger Expires-at fails; the classifier fixture re-dates at its simulated train) and the t=0 render decision is pinned by comment at the four demo render sites; F28-CON-08: the bindings SBOM test now parses and compares cultures, asset templates, Nice versions against the template project, third-party identity tuples and purl stems, and the file bom-ref form; F28-CON-09: the analyzer record must carry phrase, source and version on one line (per-line stays/boundary evaluation, fragmented-lines negative mutant); the classifier fixture copy list gained docs/MIGRATION.md and docs/SEMVER.md after stale clone copies tripped the widened UK gate on the valid-fixture test; local suites classifier 137, bindings 12 (5 skipped), LogicTests 103, net10 compile-only green); slice CI run 53218691259 (Test leg success, Build currency failure by design until re-record) -> PERF re-record `d377228` from run 53218691259 at `9595f1c` (line coverage 67.6) -> PERF CI run 53219704842 FULL. Release `7c4cfea` (bump only) -> run 53220839815 (Test leg success, Build card gate failure by design) -> harvest `2286435` (card goldens and docs/3.png from run 53220839815 actuals at 2.3.15 text) -> harvest CI run 53222017997 FULL. Tag `v2.3.15` points at the harvest commit `2286435`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); the push tag run 53222828201 was cancelled infra-side (the PowerShell parse job cancelled after about ten minutes with Build, Test and Test gates green, and the same-commit main run 53222827472 FULL; the cancelled run published nothing) and the release completed on a fresh workflow_dispatch tag run 53224032345 FULL (no rerun, tag untouched) with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 103, classifier 137, verifier 40, harvest 36, recorder 25, bindings 12 (5 skipped), snapshot-only 146.
- **28-G verifier envelope and publish workflow** — pending
- **28-H docs, upstream and sample truth** — pending
