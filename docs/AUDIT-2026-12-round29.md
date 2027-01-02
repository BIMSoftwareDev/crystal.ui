# Audit round 29 — Crystal.UI fork (docs-only)

Base: `develop` HEAD `9de1ae6` (28-H ship-log; round 28 complete), version 2.3.17, tree clean
at audit start (982 tracked files, 21 resx files, 13 root READMEs). Thirteen
role auditors ran read-only in parallel; their papers are `/tmp/audit29/F29-<ROLE>.md` on the
audit machine. Round-28 closures were re-verified per role against
`docs/AUDIT-2026-12-round28.md` and `/tmp/audit28/F28-<ROLE>.md`; the assembler personally
re-verified both P2 findings below against current code (the rules-preview footer inversion by
direct grep of live XAML vs preview HTML, and the pwsh-parse 10-minute timeout at
`ci.yml:830` against the classifier suite the job bundles) plus spot checks (the 1002-commit
recount at HEAD vs the printed 994 at `388ce19`, duplicate-free checklist numbering 1-15, the
six-vs-seven expiry enumeration closed).

Gates at audit base: net10 tests 851, LogicTests 105, classifier suite 137, verifier suite 54,
harvest tests 36, recorder tests 25, workflow bindings 12 (5 skipped), snapshot-only 146,
exported 251, theme consts 488, coverage floors line 64.0 / branch 0.42, PERF recording run
53234191106 @`3c885ce` (coverage 67.6, counts 851/105),
analyzer pin `Microsoft.VisualStudio.Threading.Analyzers` 18.13.4. Upstream recount at HEAD:
1002 commits ahead of `db199fa` (994 at the `388ce19` tag anchor printed in UPSTREAM.md),
0 behind, upstream still at `db199fa`.

## 1. Scores (round 28 — round 29)

| Role | Round 28 | Round 29 | Delta |
| :--- | ---: | ---: | ---: |
| ARCH | 9 | 9 | 0 |
| DSGN | 9 | 8 | -1 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 8 | 0 |
| PERF | 7 | 9 | +1 |
| I18N | 9 | 9 | 0 |
| UXW | 8 | 7 | -1 |
| DOCS | 8 | 8 | 0 |
| CON | 7 | 8 | +1 |
| PM | 8 | 8 | 0 |
| OPS | 9 | 8 | -1 |
| UP | 9 | 9 | 0 |
| **Sum / average** | **107 / 8.23** | **106 / 8.15** | **-1 / -0.08** |

## 2. Registry (canonical, duplicates merged)

Raw filings: 51 (P0 0 · P1 0 · P2 2 · P3 49). Canonical after merging cross-role duplicates:
**50 (P0 0 · P1 0 · P2 2 · P3 48)**. Merges: F29-UP-01 absorbs F29-DOCS-01 (the recount
re-anchor missed by the 28-H ship-log and the missing runbook recount step are one procedure
gap). Cross-references kept separate: F29-ARCH-02 (PERF rep-list shape triplication) with
F29-PERF-01 (first-match parse semantics), and F29-CON-03 (bindings parse granularity) with
F29-OPS-03 (concurrency expression pin).

| ID | Sev | Role(s) | Finding | Slice |
| :--- | :--- | :--- | :--- | :--- |
| F29-OPS-01 | P2 | OPS | The pwsh-parse job times out at 10 minutes on the classifier suite it bundles (parse steps take ~6 s; the suite runs 8m08s-9m45s): the three named tag-train cancellations (53222828201, 53231088661, 53237414563) all die at 604-607 s inside it — a timeout tail (4/22 sampled runs cancelled, median success 525 s), not infra flake | 29-A |
| F29-UXW-01 | P2 | UXW | Rules preview 04 truncates the subtitle disclaimer and inverts the footer: preview/screenshot says "Changes apply to the next run" while live `ClashRulesWindow.xaml:41,58` says changes "apply to no run" (assembler grep-verified) | 29-B |
| F29-ARCH-01 | P3 | ARCH | check() phase table: nonlocal retired, but inter-phase state rides an untyped string-keyed dict and six adapters remain | 29-F |
| F29-ARCH-02 | P3 | ARCH (+PERF-01) | PERF parsers: const/property/sentence shapes unified in perf_consts, but the rep-list shape is triplicated and alloc/headroom rows still parse around the lifted helpers | 29-F |
| F29-ARCH-03 | P3 | ARCH | Classifier single-pass payload maps delivered, but the 4-tuple parse result is unpacked positionally by three callers with three different discards, and `_obsolete_transitions` is still the fused body | 29-F |
| F29-ARCH-04 | P3 | ARCH | Recorder validate/segments decomposed, but the six-tuple return, the inline recording-line segment, the hard-coded `pumped_watch=135` default and the collect/coverage prints survive | 29-F |
| F29-ARCH-05 | P3 | ARCH | SideNavigation sequence lives once in InitItemsCore but stops at internal; the protected template method remains an explicit MINOR deferral and the hook contract is still prose | deferred MINOR |
| F29-ARCH-06 | P3 | ARCH | Module seams: bump_version.py is 2538 lines with twelve private re-exports, and `_living_doc_problems` regrew to 99 lines | 29-F |
| F29-ARCH-07 | P3 | ARCH | `_plan_goldens` (75) and `_check_third_party` (58) fused what their extractions exposed; contrast_audit.py's two largest functions have no test file | 29-F |
| F29-ARCH-08 | P3 | ARCH | Template-host coupling by hand-listed Compile-Include: LogicCore and TemplateHost re-list template files and own zero .cs files | 29-F |
| F29-DSGN-01 | P3 | DSGN | Typography absolute values (FontSize 14, FontWeight 5, FontFamily 3) have no value pin; only alias equalities | 29-C |
| F29-DSGN-02 | P3 | DSGN | Spacing/ControlHeight/Icon.Size scale values unpinned (existence and dynamic literal-bans only) | 29-C |
| F29-DSGN-03 | P3 | DSGN | Micro geometry/visibility values unpinned (Icon.StrokeThickness 7, Opacity.Disabled, BorderThickness, FocusRing.Thickness) | 29-C |
| F29-DSGN-04 | P3 | DSGN | Singleton size tokens unpinned, incl. ToolTip.MaxWidth 320/380 and Window.HeaderHeight 53 | 29-C |
| F29-DSGN-05 | P3 | DSGN | Freeze/RenderingBias flags sit outside the easing and shadow pins | 29-C |
| F29-CMP-01 | P3 | CMP | Banner/Snackbar action slots: empty/whitespace string action content still enables the empty action presenter | 29-C |
| F29-CMP-02 | P3 | CMP | Actionbar/ProgressControl whitespace format strings bypass the documented null/empty fallback and render a blank counter/percentage | 29-C |
| F29-CMP-03 | P3 | CMP | Coerce inventory residual: a renamed 2-arg coerce and variable-indirect metadata escape the fail-closed scan | 29-C |
| F29-A11Y-01 | P3 | A11Y | Check/radio whitespace mechanism misdescribed in pin comment and doc (no converter, no coerce — a changed-callback null-store); bound-whitespace path unpinned | 29-B |
| F29-A11Y-02 | P3 | A11Y | Ear item 8 still does not name the demo fields/labels/UniqueKeys it depends on (TextBox_HelperElement/TextBox_HelperWhitespace added in 28-H), and no test pins their existence | 29-B |
| F29-A11Y-03 | P3 | A11Y | Whitespace sub-case realized-pinned only for TextBox; PasswordBox/ComboBox whitespace rests on the shared converter with no direct fact | 29-B |
| F29-QA-01 | P3 | QA | Pump watchdogs still cannot stop a wedged Background callback; the "no longer cooperative" comment overstates the budget | 29-F |
| F29-QA-02 | P3 | QA | Harvest snapshot actual is still first-picked on multiples and copied with no preflight or content validation | 29-E |
| F29-QA-03 | P3 | QA | Drift-ledger shell/input rows stale after the 28-H harvest copied both pockets; the gate checks expiry only, not row truth | 29-E |
| F29-QA-04 | P3 | QA | Waiver split still couples in the no-previous-tag branch: the snapshot waiver silently suppresses the card-gate could-not-run problem | 29-E |
| F29-QA-05 | P3 | QA | `_gate_totals_problems` silently ignores a second test-total leg; the ci.yml retained one-element loop persists beside its parsers | 29-E |
| F29-QA-06 | P3 | QA | LogicTests parallel-raise fact blocks on unbounded Task.WaitAll with live analyzer warnings and no timeout | 29-F |
| F29-QA-07 | P3 | QA | Fixture PNG validator `_png_dims_ok` never requires IEND, so a boundary-truncated golden passes its CRC/dimension assert | 29-E |
| F29-PERF-01 | P3 | PERF (+ARCH-02) | Previous-watch parse still first-match in the gate, `_rep_lists` first-match, and the recorder duplicates the watch shape instead of using WATCH_RE (residual of F28-PERF-06) | 29-E |
| F29-PERF-02 | P3 | PERF | Pin-only normalization rewrites every semver triple in any counted file; a non-pin semver-literal change simulates exempt (residual of F28-PERF-08) | 29-E |
| F29-PERF-03 | P3 | PERF | Geometry row precision lost at the summary: F1 format prints 0.5 ms, PERF renders 0.50 ms with headroom computed from the rounded value | 29-F |
| F29-PERF-04 | P3 | PERF | collect() synthetic pin asserts 8 of ~24 parsed fields; no negative (missing-line) fixture (residual of F28-PERF-07) | 29-E |
| F29-PERF-05 | P3 | PERF | Label grammar contract still implicit: templates require a leading "the", normalization only strips the trailing word, the gate regex accepts the bare form (residual of F28-PERF-01) | 29-E |
| F29-I18N-01 | P3 | I18N | UK gate still misses honour/neighbour/artefact/acknowledgement families already present in 5 living-doc lines; prefixed derivatives escape the word-boundary anchor | 29-B |
| F29-I18N-02 | P3 | I18N | Living-set derivation holes beyond the flat globs: nested docs/.github trees, other top-level trees, and new root README-* English docs escape; the mirror test shares the blind spots | 29-B |
| F29-UXW-02 | P3 | UXW | Search preview 01 banner drops "in the demo data" from the live sentence and its footer joins two separate live texts into one line | 29-B |
| F29-DOCS-02 | P3 | DOCS | PERF recording date carried over by the recorder's default; docs/PERF.md prints 2027-01-01 for a run at a commit dated 2027-01-02 | 29-E |
| F29-CON-01 | P3 | CON | Package-content pins are entry-name lists only: dir-only/dummy .snupkg, shallow Templates content, garbage-bytes nuspecs all verify (exit-0 probes) | 29-D |
| F29-CON-02 | P3 | CON | SBOM value-shape residuals: Lucide snapshot- suffix (short/empty/uppercase), invalid-calendar timestamp, third-party description/externalReferences unpinned (exit-0 probes) | 29-D |
| F29-CON-03 | P3 | CON (+OPS-03) | Workflow-bindings parse is union-based for assets (one-step drift masked) and field-partial for third-party nodes; publish.yml patterns unparsed | 29-D |
| F29-CON-04 | P3 | CON | docs/SEMVER.md still scopes the error-flip rule to already-obsolete members; the de novo classifier fix was never reflected in the contract doc | 29-B |
| F29-PM-01 | P3 | PM | Trigger count binding optional in the helper: cur_count=None silently unbinds it (probe passes with #99) | 29-E |
| F29-PM-02 | P3 | PM | Pause gate passes on filler once the key token is present, and on a bare publish outcome | 29-E |
| F29-PM-03 | P3 | PM | PATCH justification residual: blocked/denied/errors-immediately/guards/triggers-an-exception paraphrases pass unchecked | 29-E |
| F29-PM-04 | P3 | PM | Flaky citation run id is shape-checked (9+ digits) but never verified to exist (fabricated id passes both groups) | 29-E |
| F29-PM-05 | P3 | PM | Checklist step cross-references for steps 4/5 are swapped in docs/RELEASE.md | 29-B |
| F29-OPS-02 | P3 | OPS | Manual Publish and the CI tag train carry disjoint concurrency groups, so same-tag nuget pushes can race across workflows (--skip-duplicate both sides) | 29-A |
| F29-OPS-03 | P3 | OPS (+CON-03) | The per-tag CI concurrency expression (F28-OPS-03 fix) has no regression pin in the bindings suite | 29-A |
| F29-OPS-04 | P3 | OPS | Residual unbounded network calls beside the newly bounded curls: git ls-remote/fetch in publish paths; gh subprocesses without timeout in perf_rerecord/harvest_ci | 29-A |
| F29-UP-01 | P3 | UP (+DOCS-01) | Printed recount (994 at `388ce19`) trails HEAD (1002/992/+128,612/-33,658) and its prescribed ship-log anchor `6d6708b` (1001): third consecutive ship-log without a re-anchor, and the runbook has no enforcing recount step (absorbs F29-DOCS-01) | 29-B |

## 3. Role summaries

- **ARCH (9, delta 0).** Closure: F28-ARCH-01..05 and 07 closed as filed with successor
  residuals, F28-ARCH-06 residual into F29-ARCH-05, 0 regressed; shared F28-PERF-03 closed as
  filed. The round-28 extractions (phase table, PERF sub-phase, recorder render/template
  split) hold, but each extraction exposed a successor body: untyped inter-phase dict state,
  triplicated PERF rep-list shape, positional 4-tuple unpacking, a 2538-line bump monolith
  with twelve private re-exports, and two suite-less sized helpers (contrast auditor). Score
  held at 9: seams improved measurably, residuals are all P3 shape-not-contract edges.
- **DSGN (8, delta -1).** Closure: F28-DSGN-01..03 closed 3/3, 0 regressed. Drop: the
  token-value pinning that rounds 26-28 built covers aliases, easings, shadows and caps, but
  the absolute values of typography, spacing/control-height/icon scales, micro geometry and
  singleton sizes (ToolTip.MaxWidth 320/380, Window.HeaderHeight 53) remain unpinned — a
  retune is still silent drift. All five findings are P3 test-pin additions (29-C).
- **CMP (8, delta 0).** Closure: F28-CMP-01..04 closed 4/4, 0 regressed. New edges are the
  whitespace twins of shipped fixes: empty/whitespace action content still enables the
  Banner/Snackbar action presenter, whitespace format strings bypass the documented fallback
  in Actionbar/ProgressControl, and the coerce inventory scan still misses renamed/indirect
  registrations. Score held: no live misbehaviour beyond blank/empty surfaces.
- **A11Y (7, delta 0).** Closure: F28-A11Y-01/02/03 all closed (renumbering, whitespace
  behavior+pin, demo fields exist), 0 regressed; contrast audit re-run identical (exit 0,
  223/223 coverage, 5 WARN rows). Held at 7 by the still-unrun human Windows pass plus three
  P3 residuals: the check/radio whitespace mechanism is misdescribed in comment and doc, ear
  item 8 does not name the demo fields it depends on and no test pins them, and the whitespace
  sub-case is realized-pinned only for TextBox.
- **QA (8, delta 0).** Closure: 5 closed, 1 closed-with-residual (F28-QA-02), 2 residual
  (F28-QA-04, F28-QA-08), 0 regressed; suites re-run green locally (classifier 137, logic
  105). New P3s cluster in gate honesty: harvest snapshot first-pick without validation,
  drift-ledger rows stale after harvest, waiver coupling in the no-tag branch, a silently
  ignored second totals leg, an unbounded Task.WaitAll fact, and a PNG fixture validator
  that never requires IEND.
- **PERF (9, delta +1).** Closure: F28-PERF-01..09 — 8 closed, 1 residual (F28-PERF-06
  first-match reads), 0 regressed. Rise: the recorder/gate contract (single-source consts,
  pin-only normalization, label grammar) is now mostly mechanical; residuals are narrow
  (first-match watch parse, semver-triple overreach, F1 geometry rounding, an 8-of-24-field
  synthetic pin, implicit label grammar).
- **I18N (9, delta 0).** Closure: F28-I18N-01/02/03 all closed, 0 regressed; resx census
  clean (21x39=819 keys, CrystalStrings 39=39, hyphen/culture sets equal). Held at 9: two
  P3 enrollment edges remain — UK stems honour/neighbour/artefact/acknowledgement already
  present in five living-doc lines escape the gate, and the glob-derived living set still
  misses nested trees and new root README-* English docs (mirror test shares the blind spot).
- **UXW (7, delta -1).** Closure: F28-UXW-01/02/03 closed 3/3 in 28-H, 0 regressed. Drop on
  the one P2 of the round: rules preview 04 inverts the live disclaimer ("apply to no run"
  becomes "Changes apply to the next run" in the shipped screenshot), the same
  preview-invents-what-live-never-says class as F26-UXW-03/F28-UXW-02, plus a P3 banner
  truncation in preview 01. Sample truth pins from 28-H did not cover previews 01/04 footers.
- **DOCS (8, delta 0).** Closure: F28-DOCS-01 closed (seven-file enumeration, gate-pinned),
  F28-DOCS-02 closed at its named site with the residual carried into F29-DOCS-01/F29-UP-01.
  New: the UPSTREAM re-anchor convention still has no RELEASE.md step (merged into F29-UP-01)
  and the PERF recording date is a recorder-default carryover that predates its own commit
  (F29-DOCS-02).
- **CON (8, delta +1).** Closure: 4 fully closed (F28-CON-05/06/07/09), 5 core-closed with
  residuals refiled (01 doc lag, 02/03 depth, 04 value shapes, 08 granularity), 0 regressed;
  suites re-run green (verifier 54, bindings 12, harvest 36, classifier 137). Rise: the
  envelope pins shipped in 28-G hold against the genuine assets and the twins agree today;
  residuals are depth probes (entry-name-only package pins, SBOM value shapes, union-based
  bindings parse) plus the SEMVER.md lag behind the de novo classifier fix.
- **PM (8, delta 0).** Closure: 2 closed (F28-PM-01 uniqueness, F28-PM-06 narrative), 3
  closed-narrowed (F28-PM-02/03/05 token and paraphrase gates), 0 regressed. New P3s are the
  next paraphrase/shape edges of the same gates (optional count binding, filler-tolerant
  pause, blocked/denied paraphrase family, unverified run-id existence) plus swapped step
  cross-references in the runbook checklist.
- **OPS (8, delta -1).** Closure: F28-OPS-01..04 all closed, 0 regressed, control surface
  live-verified. Drop on the P2: the harvest/PERF-tag cancellations long attributed to infra
  are timeout-shaped — the pwsh-parse job's 10-minute timeout clips the 8-9.75-minute
  classifier suite it bundles (604-607 s deaths, 4/22 sampled), so tag trains keep needing
  dispatch recovery. Fail-closed throughout (no bad publish), hence P2 not P1. Plus three
  P3s: cross-workflow same-tag publish race, an unpinned concurrency expression, and residual
  unbounded network calls.
- **UP (9, delta 0).** Closure: F28-UP-02 closed (fetch-URL pin executed in scratch);
  F28-UP-01 closed as written with the residual refiled (the 28-H ship-log again skipped the
  re-anchor), 0 regressed. Held at 9: upstream byte-static at db199fa (0 drift, Latest trap
  intact), identity/fonts/icons byte-identical, steps 1-3 execute literally; the single P3
  is the third consecutive missed ship-log re-anchor (merged with F29-DOCS-01).

## 4. Slice plan (29-A — 29-F)

- **29-A workflow reliability (PATCH, ci/tools)** — F29-OPS-01/02/03/04: raise/split the
  pwsh-parse job so the bundled classifier suite cannot clip its 10-minute timeout (the P2;
  every later train's tag run depends on it), serialize same-tag nuget pushes across the CI
  and Publish workflows, pin the per-tag concurrency expression in the bindings suite, and
  bound the residual ls-remote/fetch/gh calls. No PERF input moves (workflows/tools tests
  only); expected FULL directly.
- **29-B sample, docs and a11y truth (PATCH, docs/demo/samples/tests)** — F29-UXW-01/02,
  F29-A11Y-01/02/03, F29-I18N-01/02, F29-UP-01 (+F29-DOCS-01), F29-PM-05, F29-CON-04: fix
  previews 01/04 against the live windows and re-render screenshots, correct the check/radio
  mechanism wording and pin the demo ear fields + PasswordBox/ComboBox whitespace facts,
  widen UK stems and living-set derivation, re-anchor the UPSTREAM recount at the v2.3.17 tag
  tree in the ship-log with a RELEASE.md recount step, unswap runbook step references, and
  sync SEMVER.md to the de novo error-flip rule. Sample/demo sources move: PERF re-record
  expected.
- **29-C control whitespace edges and token value pins (PATCH, library/tests)** — F29-CMP-01,
  F29-CMP-02, F29-CMP-03, F29-DSGN-01..05: whitespace-content guards for Banner/Snackbar
  action slots and Actionbar/ProgressControl formats with net10 facts, coerce-inventory scan
  hardening, and absolute-value pins for typography/spacing/micro/singleton tokens plus
  freeze/rendering-bias flags. Library sources move: harvest if goldens move, PERF re-record
  expected.
- **29-D verifier and bindings depth (PATCH, tools)** — F29-CON-01, F29-CON-02, F29-CON-03:
  package-content pins below entry names (snupkg entry shapes, Templates content depth,
  nuspec bytes well-formedness), SBOM value shapes (Lucide snapshot suffix, timestamp
  calendar validity, third-party description/externalReferences), and per-step/per-field
  bindings comparison incl. publish.yml patterns. Hardened verifier must still accept the
  genuine v2.3.17 assets (re-verify before the slice commit). Tools only: no PERF re-record.
- **29-E gate mechanics (PATCH, tools/tests)** — F29-PM-01, F29-PM-02, F29-PM-03, F29-PM-04,
  F29-QA-02, F29-QA-03, F29-QA-04, F29-QA-05, F29-QA-07, F29-PERF-01, F29-PERF-02, F29-PERF-04,
  F29-PERF-05, F29-DOCS-02: bind the trigger count, de-filler the pause gate, extend PATCH
  paraphrase stems, verify flaky run ids against gh when available, preflight harvest
  snapshot copies, make drift-ledger row truth mechanical, decouple the waiver split, count
  a second totals leg, require IEND in the PNG fixture validator, single-source the watch
  parse, scope pin-only normalization, complete the collect() pin with a negative fixture,
  make the PERF label grammar explicit, and stamp the recording date from the run. Tools
  only: no PERF re-record unless docs/PERF.md text moves (F29-DOCS-02 date line rides the
  next recording if one is already due, else a text-only correction).
- **29-F architecture residuals (PATCH, tools/tests/library-internal)** — F29-ARCH-01,
  F29-ARCH-02, F29-ARCH-03, F29-ARCH-04, F29-ARCH-06, F29-ARCH-07, F29-ARCH-08, F29-QA-01,
  F29-QA-06, F29-PERF-03: typed inter-phase state, one rep-list parser, record-typed parse
  results, recorder return-shape cleanup, bump_version seam splits, fused-body decomposition,
  a contrast-audit test file, Compile-Include single-sourcing, honest pump-watchdog comments
  with a bounded parallel-raise fact, and F2 geometry precision. F29-ARCH-05 (protected
  SideNavigation template method) stays deferred: it classifies MINOR and needs its own
  dated train decision. Library/test sources move: PERF re-record expected.
- **Human items (not schedulable by agents):** NUGET_API_KEY provisioning and the first
  nuget.org publish (owner deferred; ALLOW_UNPUBLISHED_RELEASE stays); the manual Windows
  a11y pass (unrun; checklist 1-15 in docs/A11Y-FOCUS.md); bus factor/signing
  (F27-PM-05); replacement support text after 2027-03-29 (owner decision, F27-PM-04).

## 5. Ship log

- **29-A workflow reliability** — shipped as 2.3.18: slice `f5c547b` (F29-OPS-01: the release classifier suite moved out of the pwsh-parse job into its own parallel `classifier` job with a 30-minute budget, pwsh-parse raised to 15 minutes for parse/extraction plus the four tool suites, and the build-test aggregator now needs both — the 604-607 s timeout-tail cancellations (53222828201, 53231088661, 53237414563, plus the round-29 audit runs 53242658293 and 53243747979) can no longer clip a tag train, which the 2.3.18 tag run itself proved by completing FULL on the push train; F29-OPS-02: publish.yml carries a preflight step that refuses while a CI run for the same tag is queued/in-progress (gh run list on the tag branch), sequenced in docs/RELEASE.md step 3, and the bash pin rose 11 -> 12 with the classifier fixture (stub extractor count and publish.yml copy-list entry) updated in the same slice; F29-OPS-04: publish git calls wrapped in timeout 60, ci pack-build git calls carry http low-speed config, gh probes in perf_rerecord/harvest_ci carry timeout=60 with a clean timeout refusal; F29-OPS-03: bindings suite pins the four workflows’ concurrency group/cancel lines verbatim and the pwsh-parse/classifier topology (timeouts, suite placement, aggregator needs) — suite 12 -> 14; local suites classifier 137, verifier 54, harvest 36, recorder 25, bindings 14 (5 skipped), extractor counts pwsh 42 / bash 12 with bash -n clean, bump --check ec=0); slice CI run 53246055814 FULL directly (workflows/tools only, PERF recording unchanged). Release `3cc1415` (bump only) -> run 53246919181 (Test leg success, Build card gate failure by design) -> harvest `a770594` (card goldens and docs/3.png from run 53246919181 actuals at 2.3.18 text) -> harvest CI run 53247811350 FULL. Tag `v2.3.18` points at the harvest commit `a770594`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53248493846 FULL on the push train (no dispatch recovery needed) with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Gates: net10 851, Logic 105, classifier 137, verifier 54, harvest 36, recorder 25, bindings 14 (5 skipped), snapshot-only 146.
- **29-B sample, docs and a11y truth** — shipped as 2.3.19: slice `ffc3668` plus fix `b3a7d6f`, harvest `196de02`, PERF `ab00cbb` (F29-UXW-01 P2: preview 04 subtitle restored to the full live text and the inverted footer replaced with the live "Demo only — changes are not saved and apply to no run", screenshot re-rendered at 2360x2486; F29-UXW-02: preview 01 banner restored verbatim ("Found 7 clashes in the demo data: ... intersections, 4 soft ones ...") and the footer split back into the left live text and the right-stack caption, screenshot re-rendered; truthfulness pins added in the title fact; F29-A11Y-01: pin comment and docs/A11Y-FOCUS.md corrected to the changed-callback null-store mechanism (templates bind directly, no converter/coerce; converter and coerce routes recorded as tried-and-reverted in round 28) plus a bound-whitespace CheckBox assertion; F29-A11Y-02: ear item 8 now names the 'Element helper' field (`TextBox_HelperElement`) and 'Whitespace helper' field (`TextBox_HelperWhitespace`), both pinned with labels and helper forms in `Sample_readme_names_the_real_controls`; F29-A11Y-03: PasswordBox and ComboBox whitespace facts realized in the same pin; F29-I18N-01: UK alternation widened with honour/neighbour/labour/rumour/flavour/harbour/artefact/acknowledgement stems and optional un-/dis-/mis- prefixes on both regexes (licence included), the five present sites fixed to en-US (MIGRATION honors, SEMVER honor, COMPONENTS neighboring — its demo source ExpanderView.xaml fixed in `b3a7d6f` after run 53251638650 failed the components-index check, RELEASE artifact, SECURITY acknowledgment), mutants pin both directions with priority/analyses clean; F29-I18N-02: living-set derivation recursive over docs/ (journals and releases excluded) and .github/, hyphenated root README-* topic docs join the tail, and `_unclassified_md_rels` tripwires every markdown file outside the living set and declared excluded buckets in `_living_doc_problems`, with nested/root-topic/tools enrollment mutants; F29-UP-01: divergence bullet re-anchored at `a770594` in the slice (1008/994/+128,935/−33,658) and again at the v2.3.19 tag tree in this ship-log per the new duty, with the recount step written into RELEASE.md checklist step 10; F29-PM-05: RELEASE.md step 4/5 parentheticals unswapped; F29-CON-04: SEMVER.md error-flip sentence widened to de novo additions; local suites classifier 137, LogicTests 105, net10 compile green, bump --check ec=0; slice CI run 53251638650 failed Components index check (demo source regenerated the index) — fix `b3a7d6f`; run 53252794819 failed the Expander golden and PERF currency — harvest `196de02` (run 53253945954) + PERF re-record `ab00cbb` (coverage [67.56] documented 67.6, counts 851/105, label "the slice 29-B harvest CI run") — run 53254918385 FULL). Release `cc13737` (bump only) -> run 53255938846 (Build card gate failure by design) -> harvest `b2522ea` (card goldens and docs/3.png from run 53255938846 actuals at 2.3.19 text) -> harvest CI run 53256778859 FULL. Tag `v2.3.19` points at the harvest commit `b2522ea`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53257752311 FULL on the push train with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Recount at `b2522ea`: 1015 fork commits since `db199fa`, 995 files changed (+129,072/−33,658, 50 deleted), 287/327 + 276/313 unchanged — re-anchored in `docs/UPSTREAM.md` by this ship-log. Gates: net10 851, Logic 105, classifier 137, verifier 54, harvest 36, recorder 25, bindings 14 (5 skipped), snapshot-only 146.
- **29-C control whitespace edges and token value pins** — shipped as 2.3.20: slice `b88f090`, harvest `020fb60`, PERF `1326038` (F29-CMP-01: Banner and SnackbarMessage action slots share one whitespace predicate — `""`/`" "`/null collapse both presenters, non-blank string/object enable both — with a new parity fact (net10 851 -> 852); F29-CMP-02: Actionbar whitespace SelectionStringFormat takes the plain-count fallback and ProgressControl whitespace PercentageStringFormat takes the culture P0 fallback at the consumption sites only (coerce deliberately untouched), facts beside the malformed-format cases; F29-CMP-03: the coerce inventory now flags any unpinned bare identifier in the ambiguous 2-arg metadata slot (93 pinned changed-callback/coerce names incl. CoerceToolTipIsEnabled) and asserts every PropertyMetadata/FrameworkPropertyMetadata construction sits inside a Register/OverrideMetadata/AddOwner block; F29-DSGN-01..04: absolute values pinned in the LogicTests motion fact — FontSize 14 values, FontWeight 5 (Heading = FontWeights.SemiBold), FontFamily 3 pack-URI suffixes, Spacing 4/8/12/16/24/32 with Margin.Xs..Xl mirror equalities, ControlHeight 24/28/32/36, Icon.Size 16/14/12/11/20/24, Icon.StrokeThickness 7 values, Opacity.Disabled 0.5, BorderThickness 1, FocusRing.Thickness 2, ToolTip.MaxWidth 320/380, Window.HeaderHeight 53/HeaderPadding 16,0,9,0/LogoSize 24, Menu.Popup.MinWidth 168; F29-DSGN-05: easing regex now captures po:Freeze=True on all five easings and ShadowTable pins RenderingBias+Freeze per effect plus the StaticResource colour wiring; local LogicTests 105 green, net10 compile green; slice CI run 53260543203 failed only the anticipated PERF-currency and totals legs — harvest `020fb60` (names requoted from run 53260543203 TRX + local LogicTests TRX, ci literal 852), run 53261829918 then failed classifier on the stale PERF counts sentence (851 vs 852) — PERF re-record `1326038` (coverage [67.53] documented 67.5, counts 852/105, label "the slice 29-C harvest CI run") — run 53262850560 FULL). Release `9fc6190` (bump only) -> run 53263993367 (Build card gate failure by design) -> harvest `b33edfc` (card goldens and docs/3.png from run 53263993367 actuals at 2.3.20 text) -> harvest CI run 53264770807 FULL. Tag `v2.3.20` points at the harvest commit `b33edfc`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53265845482 FULL on the push train with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Recount at `b33edfc`: 1021 fork commits since `db199fa`, 996 files changed (+129,355/−33,661, 50 deleted), 287/327 + 276/313 unchanged — re-anchored in `docs/UPSTREAM.md` by this ship-log. Gates: net10 852, Logic 105, classifier 137, verifier 54, harvest 36, recorder 25, bindings 14 (5 skipped), snapshot-only 146.
- **29-D verifier and bindings depth** — shipped as 2.3.21: slice `3937f90` (F29-CON-01: package-content pins below entry names — snupkg requires a rooted nuspec file entry plus a pdb under lib/, Templates requires content/crystal-revit-plugin/.template.config/template.json, and every root nuspec is XML-parsed with id/version pinned to the package identity; mutants snupkg_dir_only, snupkg_no_pdb, templates_shallow_content, garbage_nuspec_bytes; F29-CON-02: SBOM value shapes pinned — Lucide version snapshot-[0-9a-f]{12}, calendar-valid metadata timestamp via strptime, verbatim third-party descriptions and the Lucide externalReferences website pair; mutants lucide_snapshot_shape, invalid_calendar_timestamp, dropped_third_party_description; F29-CON-03: workflow bindings assert each of the three ci exact-set asset blocks individually (3 blocks x 4 templates), pin publish.yml download patterns exactly, and parse the ci third-party table per-field (type, licence ids, supplier) against the verifier pinned tables; verifier suite 54 -> 61, bindings 14 (5 skipped); the hardened verifier was re-run against genuine v2.3.20 assets (ec=0) before the slice commit and against genuine v2.3.21 assets after the tag (ec=0); slice CI run 53268194884 FULL directly (tools only, PERF recording unchanged). Release `bd6601c` (bump only) -> run 53269310762 (Build card gate failure by design) -> harvest `53599bd` (card goldens and docs/3.png from run 53269310762 actuals at 2.3.21 text) -> harvest CI run 53270324505 FULL. Tag `v2.3.21` points at the harvest commit `53599bd`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53271050226 FULL on the push train with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Recount at `53599bd`: 1025 fork commits since `db199fa`, 997 files changed (+129,506/−33,661, 50 deleted), 287/327 + 276/313 unchanged — re-anchored in `docs/UPSTREAM.md` by this ship-log. Gates: net10 852, Logic 105, classifier 137, verifier 61, harvest 36, recorder 25, bindings 14 (5 skipped), snapshot-only 146.
- **29-E gate mechanics** — shipped as 2.3.22: slice `3f3aa34` (F29-PM-01: the trigger-review consecutive count is required in effect — the None default no longer unbinds the #N check, and the omitted-count shape is pinned false beside the bound positives; F29-PM-02: the pause decision binds its outcome evidence — github-only must name the key and the computed #N token for its train (the shipped 2.3.0 line amended with its (#30) token), publish must cite the observing run id — with the count threaded from the caller; F29-PM-03: the PATCH citation stems widened with blocked/denied, errors-immediately, error-at, guards-against and triggers-an-exception paraphrases, each probed in tests and re-probed clean against the shipped 2.3.9-2.3.21 sections, with the RELEASE.md limitation sentence updated honestly; F29-PM-04: flaky renewal run citations are verified through gh when available (run exists, CI workflow, headSha at or before the train via ancestor check, 60 s timeout, cached) and stay shape-only without gh or under the PERF-verify waiver, stubbed-gh exercised; F29-QA-02: find_snapshot_actual refuses multiple net10 actuals naming them (mirroring find_trx) with the selection moved into main's pre-write preflight, e2e pins byte-identical after refusal; F29-QA-03: the shell and input drift-ledger rows deleted from docs/EXECUTED-COVERAGE.md (both pockets harvested long ago; the settle-trial row kept to its 2.4.0 expiry); F29-QA-04: the no-previous-tag card gate waives only on CRYSTAL_ALLOW_STALE_CARD_GOLDENS=1 (the snapshot waiver no longer suppresses its could-not-run problem, mutant pinned); F29-QA-05: _gate_totals_problems asserts the found leg set is exactly {test-results-net10} beside the retained one-element loop; F29-QA-07: the fixture PNG validator requires IEND and guards short chunk reads, IHDR-only prefix pinned None; F29-PERF-01: _rep_lists matches exactly once or None (duplicated segment pinned failing) and the previous-recording watch read parses through perf_consts.watch_token; F29-PERF-02: pin-only normalization restricted to bump rewrite shapes (<Version> elements, Version= attributes, the four Demo announcement surfaces) with a bare semver literal change in counted code pinned as a measurement change; F29-PERF-04: collect() synthetic pin now asserts the full 31-key dict and a missing pumped-reps line refuses naming the pattern; F29-PERF-05: apply_segments normalizes the recording label once (bare labels gain their article, no doubled article); F29-DOCS-02: the recorder derives the recording date from the cited run createdAt (UTC) when --date is omitted, the probe refusing an undated run — the shipped PERF.md 2027-01-02 verified against run 53261829918 createdAt, no text change needed; suites classifier 137 -> 143, harvest 36 -> 38, recorder 25 -> 28; slice CI run 53273915279 FULL directly (tools/tests/docs only, PERF recording unchanged). Release `cacc213` (bump only) -> run 53274747988 (Build card gate failure by design) -> harvest `e34c4f0` (card goldens and docs/3.png from run 53274747988 actuals at 2.3.22 text) -> harvest CI run 53275994325 FULL. Tag `v2.3.22` points at the harvest commit `e34c4f0`, NOT the Release commit (annotated, peeled == harvest HEAD, never moved); tag run 53277195873 FULL on the push train with exactly 4 assets and genuine assets verified locally (ec=0, CycloneDX 1.5, 13 components, 4 Nice3point purls). Recount at `e34c4f0`: 1029 fork commits since `db199fa`, 998 files changed (+129,835/−33,661, 50 deleted), 287/327 + 276/313 unchanged — re-anchored in `docs/UPSTREAM.md` by this ship-log. Gates: net10 852, Logic 105, classifier 143, verifier 61, harvest 38, recorder 28, bindings 14 (5 skipped), snapshot-only 146.
- **29-F architecture residuals** — shipped as 2.3.23: slice `7761536` plus fix `37093c3`, harvests `f789b6e`/`08af535`, PERF `fce8e56` (F29-ARCH-01: check() phase state is a typed `_PhaseState` holder behind a single `_only_problems` adapter; F29-ARCH-02: one `perf_consts.rep_lists` shape serves gate and recorder, `_perf_lists2` deleted, headroom lifted module-level; F29-ARCH-03: `SnapshotParse` named result and split type/member obsolete transitions preserving order; F29-ARCH-04: recorder `ValidationResult`, extracted recording segment, required `pumped_watch`, collect/coverage prints in `main`; F29-ARCH-06: `_living_doc_problems` decomposed in-file; F29-ARCH-07: harvest golden planning and verifier third-party checks split, new `tools/test_contrast_audit.py` characterization suite (11 tests); F29-ARCH-08: `TemplateFiles.targets` single-sources the template file list for TemplateHost/LogicCore; F29-QA-01: pump watchdog comments scoped to starvation with a shortened-budget starvation fact; F29-QA-06: parallel facts await with a named 30 s bound; F29-PERF-03: geometry summary at 2dp. Slice CI run 53280507353 failed on totals/PERF currency, harvest CI run 53281657373 failed on the pump-inventory name the new fact tripped (`void Pump*` pattern; fix `37093c3`), run 53283783857 recorded PERF, run 53285017198 FULL. Release `f808e25` -> run 53286097465 (Build card-gate red by design) -> harvest `e78c471` CI run 53286911140 FULL -> tag `v2.3.23` at `e78c471` -> tag run 53287858268 FULL on the push train, exactly 4 assets, genuine verifier ec=0 on the downloaded assets (SBOM CycloneDX 1.5, 13 components). UPSTREAM recount re-anchored at the tag tree: 1037 commits since `db199fa`, 1001 files changed (+130,299/−33,661, 50 deleted), 287/327 + 276/313 unchanged — re-anchored in `docs/UPSTREAM.md` by this ship-log. F29-ARCH-05 (protected SideNavigation widening) stays deferred MINOR awaiting a dated train decision.) Gates: net10 853, Logic 105, classifier 143, verifier 61, harvest 38, recorder 28, contrast 11, bindings 14 (5 skipped), snapshot-only 146.
