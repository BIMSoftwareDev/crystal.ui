# Audit round 30 — Crystal.UI fork (docs-only)

Base: `develop` HEAD `8932709` (29-F ship-log follow-up; round 29 complete, releases
2.3.18..2.3.23 shipped), version 2.3.23, tree clean at audit start (328 `src/*.cs` files /
61,120 lines, 81 `tests/*.cs` files / 27,853 lines, 182 `docs/*.md`, 21 resx files, 20 tracked
README files). Thirteen role auditors ran read-only in parallel; their papers are
`/tmp/audit30/F30-<ROLE>.md` on the audit machine. Round-29 closures were re-verified per role
against `docs/AUDIT-2026-12-round29.md` and `/tmp/audit29/F29-<ROLE>.md`; the assembler
personally re-verified both P2 findings against current code (the 30 s `RunVisual` budget at
`tests/Crystal.UI.Tests/StaRunner.cs:59` with the Cards workload inside one action at
`tests/Crystal.UI.Tests/StartupPerformanceTests.cs:399`, and the fixed-height clipping
mechanism behind the clipped screenshots at `samples/CrystalClashRevitDemo/preview/style.css:46,59`
plus the paper's pixel census) plus spot checks (the `[2.3.23]` CHANGELOG section carrying no
`### ` heading, and the UP recount recomputed exact at the tag tree). F29-ARCH-05 was assessed
per the owner decision of 2027-01-02 to revisit it in this round: still deferred, behavior-neutral,
not a regression (see §3 ARCH and §4 human items).

Gates at audit base: net10 tests 853, LogicTests 105, classifier suite 143, verifier suite 61,
harvest tests 38, recorder tests 28, contrast suite 11, workflow bindings 14 (5 skipped),
snapshot-only 146, exported 251, coverage floors line 64.0 / branch 0.42, PERF recording run
53283783857 @`08af535` (coverage 67.51, counts 853/105), analyzer pin
`Microsoft.VisualStudio.Threading.Analyzers` 18.13.4. Upstream recount at the v2.3.23 tag tree
`e78c471`: 1037 commits ahead of `db199fa`, 1001 files changed (+130,299/−33,661, 50 deleted),
287/327 upstream files differing, 276/313 `src/` files differing; at HEAD `8932709` the count
reads 1039 (+2: the 29-F ship-log and its empty follow-up).

## 1. Scores (round 29 — round 30)

| Role | Round 29 | Round 30 | Delta |
| :--- | ---: | ---: | ---: |
| ARCH | 9 | 9 | 0 |
| DSGN | 8 | 9 | +1 |
| CMP | 8 | 8 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 8 | 0 |
| PERF | 9 | 9 | 0 |
| I18N | 9 | 9 | 0 |
| UXW | 7 | 7 | 0 |
| DOCS | 8 | 8 | 0 |
| CON | 8 | 9 | +1 |
| PM | 8 | 8 | 0 |
| OPS | 8 | 9 | +1 |
| UP | 9 | 9 | 0 |
| **Sum / average** | **106 / 8.15** | **109 / 8.38** | **+3 / +0.23** |

## 2. Registry (canonical, duplicates merged)

Raw filings: 58 (P0 0 · P1 0 · P2 2 · P3 56). Canonical after merging cross-role duplicates:
**56 (P0 0 · P1 0 · P2 2 · P3 54)**. Merges: F30-UP-01 absorbs F30-DOCS-03 (the printed recount
triling HEAD by 2 and the RELEASE "+1 past the tag" gloss it falsifies are one procedure text);
F30-A11Y-03 absorbs F30-ARCH-07 (the contrast suite staying green on real-repo drift and the
untested High-Contrast/main tail are one untested-path finding).

| ID | Sev | Role | Title | Slice |
| :--- | :--- | :--- | :--- | :--- |
| F30-QA-01 | P2 | QA | Heavy perf facts ride the single-golden 30 s RunVisual budget; Cards incident shape uninventoried | 30-C |
| F30-UXW-01 | P2 | UXW | Shipped screenshots 01/02 clip preview-window bottom (01 Run footerbar + caption, 02 delta banner absent) | 30-B |
| F30-ARCH-01 | P3 | ARCH | check() phase-state `""` default still fails open on a table reorder | 30-E |
| F30-ARCH-02 | P3 | ARCH | bump_version.py regrew to 2696 lines / 101 functions; `bv._*` surface at 240 test call-sites | 30-E |
| F30-ARCH-03 | P3 | ARCH | PERF parsers: scalar Light→Dark shapes, duplicate gate parse, two budget-wrapper dialects | 30-D |
| F30-ARCH-04 | P3 | ARCH | Classifier "single-pass" parse rescans segments per line in every helper | 30-E |
| F30-ARCH-05 | P3 | ARCH | Recorder: three positional tuples remain; collect is the 59-line successor body | 30-E |
| F30-ARCH-06 | P3 | ARCH | Harvest/verifier each grew one fused body behind the 29-F seams | 30-E |
| F30-ARCH-08 | P3 | ARCH | gen_tokens_doc.py build() 156 lines exercised only by one CI --check | 30-E |
| F30-ARCH-09 | P3 | ARCH | LogicCore pure subset still named three times beside TemplateFiles.targets | 30-E |
| F30-DSGN-01 | P3 | DSGN | Padding.* absolute values (20 keys) have no value pin | 30-F |
| F30-DSGN-02 | P3 | DSGN | Tag/Badge singleton sizes unpinned (missed by the 29-C sweep) | 30-F |
| F30-DSGN-03 | P3 | DSGN | FontFamily pack-URI prefix outside both value pin and generated-docs check | 30-F |
| F30-CMP-01 | P3 | CMP | Object-typed content slots: Has* from `is not null`, so ""/" " enables empty presenters | 30-A |
| F30-CMP-02 | P3 | CMP | DataGrid converter: whitespace Visible; blank EmptyContent suppresses default empty text | 30-A |
| F30-CMP-03 | P3 | CMP | Target-typed `new(...)` metadata escapes coerce classifier + containment scan | 30-E |
| F30-A11Y-01 | P3 | A11Y | Bound-whitespace pin covers only CheckBox; RadioButton bound path unpinned | 30-A |
| F30-A11Y-02 | P3 | A11Y | Ear-field pin inside sample-readme test asserts whole-file strings independently | 30-F |
| F30-A11Y-03 | P3 | A11Y | Contrast suite pins synthetic helpers only; real-repo drift gates live solely in main() (absorbs F30-ARCH-07) | 30-F |
| F30-A11Y-04 | P3 | A11Y | State pairs have no WARN headroom (4.50 passes silently; Dark min 4.63) | 30-F |
| F30-A11Y-05 | P3 | A11Y | FocusRing* on Secondary neither pinned nor documented as excluded | 30-F |
| F30-QA-02 | P3 | QA | Harvest snapshot copy has no content preflight (empty actual harvests clean) | 30-C |
| F30-QA-03 | P3 | QA | `_png_dims_ok` overrun raises struct.error instead of returning None | 30-C |
| F30-QA-04 | P3 | QA | Pump inventory counts bin/obj, pins >=64 of 66, needle whitespace-blind | 30-C |
| F30-QA-05 | P3 | QA | Only one of three pump watchdogs has a starvation fact | 30-C |
| F30-QA-06 | P3 | QA | Gate-totals leg-set asserts landed without mutants | 30-C |
| F30-QA-07 | P3 | QA | Bare-Run census evadable by whitespace around the dot / aliasing | 30-C |
| F30-PERF-01 | P3 | PERF | Recorder previous-watch read duplicates watch shape instead of watch_token | 30-D |
| F30-PERF-02 | P3 | PERF | Gate PERF run probe weaker than recorder/citation probes (no createdAt, no timeout) | 30-D |
| F30-PERF-03 | P3 | PERF | Gate first-match-parses SetTheme minima/worst/D^{ark}/HC segments without exactly-one | 30-D |
| F30-PERF-04 | P3 | PERF | Recorder coverage tolerance 0.1pt vs 0.001pt enforced by doc/CI gates | 30-D |
| F30-PERF-05 | P3 | PERF | Pin-only normalization rides any Version= line; blanket-covers announcement files | 30-D |
| F30-PERF-06 | P3 | PERF | collect() has no negative (missing-line) fixture | 30-D |
| F30-PERF-07 | P3 | PERF | Gate counts regex still accepts the bare-article label | 30-D |
| F30-I18N-01 | P3 | I18N | UK stem list misses present criticise/normalised/theatre/catalogue in living docs | 30-G |
| F30-I18N-02 | P3 | I18N | README audit-round index froze at round 20 in all 13 READMEs | 30-G |
| F30-I18N-03 | P3 | I18N | Living-set derivation/tripwire match only lowercase *.md | 30-G |
| F30-UXW-02 | P3 | UXW | Results preview banner drops live "no intersection points" sentence | 30-B |
| F30-UXW-03 | P3 | UXW | Detail preview schematic labels/history invented vs live text | 30-B |
| F30-UXW-04 | P3 | UXW | Sample README snippet shows Theme="Dark"; App.xaml ships "Light" | 30-B |
| F30-DOCS-01 | P3 | DOCS | CHANGELOG [2.3.23] is the only versioned section with no ### heading | 30-G |
| F30-DOCS-02 | P3 | DOCS | PERF intro still carries the 2026-12 recording month | 30-G |
| F30-CON-01 | P3 | CON | Package-content leaves below entry pins (empty wrong-TFM pdb; garbage template.json) | 30-E |
| F30-CON-02 | P3 | CON | _pin_nuspec binds id/version only; wrong licence expression verifies | 30-E |
| F30-CON-03 | P3 | CON | SBOM copyright unpinned verbatim; Lucide licence pin is a superset | 30-E |
| F30-CON-04 | P3 | CON | Bindings twin blind to ci copyright/description/externalReferences/hash fields | 30-E |
| F30-PM-01 | P3 | PM | Trigger/pause gates pass on filler-plus-tokens; publish run id never verified to exist | 30-D |
| F30-PM-02 | P3 | PM | PATCH justification: the next paraphrase family passes unchecked | 30-D |
| F30-PM-03 | P3 | PM | Flaky citation verification gh-conditional locally; accepts any earlier CI run | 30-D |
| F30-PM-04 | P3 | PM | Deferred-decision ledger lives only in the audit journal (ARCH-05, support replacement) | 30-G |
| F30-OPS-01 | P3 | OPS | SDK step labels say "pinned"/"10"; legs resolve floating 10.0.405, never echoed | 30-F |
| F30-OPS-02 | P3 | OPS | Same-tag preflight guards publish start only (TOCTOU residual) | 30-F |
| F30-OPS-03 | P3 | OPS | Workflow gh call sites remain unbounded beside bounded git/curl calls | 30-F |
| F30-OPS-04 | P3 | OPS | Split-job comment says "four tool suites"; the step runs five | 30-F |
| F30-UP-01 | P3 | UP | Printed recount trails HEAD by 2; RELEASE "+1 past the tag" gloss false at HEAD (absorbs F30-DOCS-03) | 30-G |
| F30-UP-02 | P3 | UP | NuGet re-check date in disclosure lags the "Last checked" date by two days | 30-G |

## 3. Role summaries

- **ARCH (9, Δ0).** Closures: F29-ARCH-01..04, 06..08 closed as filed with fresh residuals
  reformulated; F29-ARCH-05 residual by owner deferral (assessed behavior-neutral: widening
  `InitItemsCore` to `protected` touches only inheritors, no design-token contact). New: the
  typed phase state's `""` default fails open on reorder (ARCH-01), bump_version.py regrew to
  2696 lines with the `bv._*` test surface at 240 call-sites (ARCH-02, cross-ref PERF-03/D),
  classifier parse rescans per line (ARCH-04), recorder positional tuples + 59-line collect
  (ARCH-05), fused successor bodies in harvest/verifier (ARCH-06), suite-less gen_tokens_doc
  builder (ARCH-08), and the LogicCore subset named three times (ARCH-09). ARCH-07 merged into
  A11Y-03.
- **DSGN (9, +1).** Closures: all five F29-DSGN findings closed (typography, scales, micro
  values, singletons, freeze flags). New residuals are the adjacent unpinned families the 29-C
  sweep missed: Padding.* absolute values (DSGN-01), Tag/Badge singletons (DSGN-02), and the
  FontFamily pack-URI prefix discarded by both pin and docs check (DSGN-03). Census: 106 of 129
  Metrics keys absolutely pinned.
- **CMP (8, Δ0).** Closures: F29-CMP-01..03 closed, 0 regressed. New: object-typed content
  slots still derive Has* from `is not null` so ""/" " enables empty presenters — the next
  family over from 29-C (CMP-01); the DataGrid visibility converter treats whitespace as
  Visible and a blank EmptyContent suppresses the default empty-state text (CMP-02); target-typed
  `new(...)` metadata escapes the coerce inventory classifier and containment scan (CMP-03,
  shipped code clean).
- **A11Y (7, Δ0).** Closures: F29-A11Y-01..03 closed (01/02 in substance with fresh pin
  residuals, 03 fully). New: bound-whitespace pin covers only CheckBox while the doc claims all
  three setters pinned (A11Y-01, slice 30-A with CMP-01/02); ear-field pin placement fragility
  (A11Y-02); contrast suite pins synthetic helpers only while every real-repo drift gate lives
  in `main()` (A11Y-03, absorbs ARCH-07); state pairs pass 4.50 silently with the Dark minimum
  already at 4.63 (A11Y-04); FocusRing on Secondary unpinned and undocumented as excluded,
  passing by 0.01–0.03 (A11Y-05). The manual Windows pass remains human-only and unrun.
- **QA (8, Δ0).** Closures: 4 closed, 3 closed-with-residual, 0 regressed. New P2: heavy perf
  facts ride the single-golden 30 s `RunVisual` budget — the Cards incident shape
  (run 53289254301), uninventoried for StartupPerformanceTests and unclassified in the flaky
  allowlist (QA-01). P3 residuals: harvest snapshot copy without content preflight (QA-02),
  `_png_dims_ok` overrun raising instead of None (QA-03), pump-inventory counting bin/obj and
  pinning >=64 of 66 (QA-04), starvation facts for only one of three watchdogs (QA-05),
  gate-totals asserts without mutants (QA-06), whitespace-evadable bare-Run census (QA-07).
- **PERF (9, Δ0).** Closures: F29-PERF-03 closed outright; 01/02/04/05 closed core with
  narrowed residuals re-filed. New: recorder previous-watch shape duplication (PERF-01), gate
  run probe weaker than recorder/citation probes (PERF-02, cross-ref PM-03), first-match
  segment parses without exactly-one (PERF-03, cross-ref ARCH-03), recorder coverage tolerance
  100x the enforced 0.001pt (PERF-04), pin-only normalization scope (PERF-05), collect negative
  fixture missing (PERF-06), counts regex accepting the bare-article label (PERF-07).
- **I18N (9, Δ0).** Closures: F29-I18N-01 and F29-I18N-02 closed as filed; resx parity holds
  (21 files x 39 keys, 0 empty, placeholder order exact). New: the UK stem list still misses
  present criticise/normalised/theatre/catalogue in living docs (I18N-01); the README
  audit-round index froze at round 20 in all 13 READMEs against the never-freezes duty
  (I18N-02); living-set globs match only lowercase `*.md` so `.MD`/`.markdown` escape (I18N-03).
- **UXW (7, Δ0).** Closures: F29-UXW-01 fully closed including the shipped PNG; F29-UXW-02
  closed in HTML with the PNG residual re-filed; 0 HTML regressions. New P2: shipped
  screenshots 01/02 clip the preview-window bottom — 01's footerbar with the primary Run button
  and honesty caption and 02's delta banner are absent from the flagship PNGs despite the 29-B
  re-render (UXW-01), mechanism fixed-height clipping in preview CSS. Plus the dropped
  "no intersection points" sentence (UXW-02), invented schematic labels/history in preview 03
  (UXW-03), and the README dark-theme snippet contradicting shipped App.xaml (UXW-04).
- **DOCS (8, Δ0).** Closures: F29-DOCS-01 and F29-DOCS-02 closed (mechanisms landed; the
  RELEASE "+1" wording residual carried into UP-01). New: the [2.3.23] CHANGELOG section is
  the only versioned section with no `### ` heading (DOCS-01, assembler-verified); the PERF
  intro still carries the 2026-12 recording month and neither recorder nor step-7 refresh
  covers it (DOCS-02); DOCS-03 merged into UP-01.
- **CON (9, +1).** Closures: all four F29-CON findings closed at shipped scope (one fully,
  three core-closed). New one-layer-deeper residuals: empty wrong-TFM .pdb and garbage
  template.json ride below the new entry pins (CON-01); _pin_nuspec binds id/version only so a
  wrong licence expression verifies (CON-02); SBOM copyright unpinned and Lucide pin a superset
  (CON-03, cross-ref CON-04); bindings twin blind to copyright/description/externalReferences/
  hash fields (CON-04).
- **PM (8, Δ0).** Closures: F29-PM-01 and F29-PM-05 closed; F29-PM-02/03/04 closed-narrowed
  with residuals re-filed. New: trigger/pause gates still pass on filler-plus-tokens and a
  publish outcome cites a run id never verified to exist (PM-01); the next PATCH paraphrase
  family passes unchecked (PM-02); flaky citation verification is gh-conditional locally and
  accepts any earlier CI run (PM-03, cross-ref PERF-02); the deferred-decision ledger
  (ARCH-05, support replacement post-2027-03-29) lives only in audit journals with no dated
  entry in any living doc (PM-04). Owner-held items carried unchanged: ARCH-05 MINOR decision,
  support text after 2027-03-29 (F27-PM-04), bus factor/signing (F27-PM-05), NUGET_API_KEY.
- **OPS (9, +1).** Closures: F29-OPS-01..04 all closed, 0 regressed. New: SDK step labels say
  "pinned"/"10" while legs float to 10.0.405 unconstructed (OPS-01); same-tag preflight guards
  publish start only, TOCTOU residual (OPS-02); workflow gh call sites still unbounded beside
  bounded git/curl (OPS-03); split-job comment says four tool suites, step runs five (OPS-04).
- **UP (9, Δ0).** Closure: F29-UP-01 closed as written (the ship-log recount duty landed and
  five consecutive ship-logs complied). Recount recomputed exact at the tag tree (1037 / 1001 /
  +130,299/−33,661 / 50 / 287/327 / 276/313) and upstream still byte-static at `db199fa`.
  New: printed recount trails HEAD by 2 because the empty follow-up sits outside the "+1" gloss
  (UP-01, absorbs DOCS-03); NuGet re-check date lags the "Last checked" date by two days
  (UP-02), substance re-proved current.

Round-29 closure tally: every round-29 canonical finding closed as filed or core-closed with a
fresh residual, except F29-ARCH-05 which stands residual by explicit owner deferral. Regressions: 0.

## 4. Slice plan (30-A..30-G)

All slices expect **PATCH** (classifier vs the v2.3.23 tag; quiet consumer-first bullets with
finding IDs trailing, per the standing train rules). If the classifier demands MINOR on any
slice, that slice stops unreleased on `develop` and is reported. F29-ARCH-05 stays excluded
from every slice below: it needs its own dated MINOR decision (§5 human items).

- **30-A — Control content-slot parity (PATCH expected).** F30-CMP-01, F30-CMP-02, F30-A11Y-01.
  The object-slot Has* family and the DataGrid converter take the same whitespace-collapses
  semantics 29-C established for string slots; the bound RadioButton path gains its pin beside
  CheckBox. New facts expected → names harvest; `src/` counted files change → PERF re-record
  from the harvest CI run. Quiet-framing precedent: 29-C CMP-01/02.
- **30-B — Preview and screenshot truth (PATCH).** F30-UXW-01 (P2), F30-UXW-02, F30-UXW-03,
  F30-UXW-04. Fix the fixed-height clipping so the 01 footerbar and 02 banner survive, restore
  the dropped sentences/labels verbatim, correct the README snippet, re-render screenshots
  01/02 (and 03 if text changes) and visually verify in-frame. LogicTests pins for the restored
  texts. PNG harvest from the rendering run if the pipeline renders in CI.
- **30-C — QA machinery (PATCH).** F30-QA-01 (P2), F30-QA-02..07. Per-phase/perf entry-point
  budgets with the StartupPerformanceTests sites inventoried beside the visual 16 and the Cards
  incident disposition recorded; harvest snapshot content preflight; PNG-dims None on overrun;
  pump-inventory enumeration aligned to the real tree; starvation facts for the other two
  watchdogs; mutants for the leg-set asserts; census needle hardened. New facts → harvest;
  test files counted → PERF re-record expected.
- **30-D — Gate evidence binding (PATCH).** F30-PERF-01..07, F30-PM-01, F30-PM-02, F30-PM-03,
  F30-ARCH-03. One watch shape, probes at recorder strength (createdAt + timeout), exactly-one
  segment parses, recorder tolerance aligned to 0.001pt, pin-only normalization scoped, collect
  negative fixture, counts-regex/article grammar unified; pause/trigger filler closed and the
  publish run id existence-probed; next PATCH paraphrase family taken into the stem set with
  shipped sections re-probed clean. Tools/tests only → PERF re-record only if the currency
  gate fires.
- **30-E — Tool structure and verifier depth (PATCH).** F30-ARCH-01, F30-ARCH-02, F30-ARCH-04,
  F30-ARCH-05, F30-ARCH-06, F30-ARCH-08, F30-ARCH-09, F30-CON-01, F30-CON-02, F30-CON-03,
  F30-CON-04, F30-CMP-03. Fail-closed phase default, bump_version seam work against the regrown
  surface, single-pass parse without rescans, ValidationResult-adjacent tuples typed, successor
  fused bodies split, gen_tokens_doc suite, subset named once; package-leaf/SBOM/bindings pins
  one layer deeper; coerce inventory catches target-typed `new(...)`. Test additions → harvest
  if net10 facts change.
- **30-F — Pins and workflow truth (PATCH).** F30-DSGN-01, F30-DSGN-02, F30-DSGN-03, F30-A11Y-02,
  F30-A11Y-03 (absorbing F30-ARCH-07), F30-A11Y-04, F30-A11Y-05, F30-OPS-01, F30-OPS-02,
  F30-OPS-03, F30-OPS-04. Padding/Tag/Badge/pack-URI-prefix pins; ear-pin placement; contrast
  suite wired to the real-repo gates incl. the High-Contrast tail and the pinned-drift channel;
  WARN headroom for state pairs; Secondary FocusRing pinned or documented excluded; SDK labels
  made true (pin or echo), publish preflight re-checked before push, workflow gh bounded,
  suite-count comment corrected. ci.yml edits must keep the bindings suite green.
- **30-G — Docs and governance truth (PATCH).** F30-DOCS-01, F30-DOCS-02, F30-UP-01 (absorbing
  F30-DOCS-03), F30-UP-02, F30-PM-04, F30-I18N-01, F30-I18N-02, F30-I18N-03. Restore the
  `### Changed` heading shape on [2.3.23] and keep it structural for future sections; PERF
  intro month follows the recording (recorder or step-7 list covers it); RELEASE recount gloss
  reads true at any HEAD (or the follow-up edge is named); NuGet re-check dates aligned; the
  deferred-decision ledger gains dated living-doc entries once the owner decides; UK stems
  completed; README round index unfrozen; living-set globs case-insensitive.

Human items (not agent slices):

- `NUGET_API_KEY` provision and the first nuget.org publish (owner; assets already verify
  genuine, `ALLOW_UNPUBLISHED_RELEASE` stays until then).
- Manual Windows accessibility pass (human; checklist in `docs/A11Y-FOCUS.md` steps 1–6).
- F27-PM-04: replacement support text after the final-1.x support date 2027-03-29 (owner
  decision; F30-PM-04 asks for its dated living-doc entry once taken).
- F27-PM-05: bus factor and package signing (owner).
- F29-ARCH-05: dated MINOR-train decision on widening `SideNavigation.InitItemsCore`
  (owner; assessed behavior-neutral this round, still unauthorized — no 2.4.0 train without it).

## 5. Ship-log (filled per slice as shipped)

- **30-A control content-slot parity** — pending
- **30-B preview and screenshot truth** — pending
- **30-C QA machinery** — pending
- **30-D gate evidence binding** — pending
- **30-E tool structure and verifier depth** — pending
- **30-F pins and workflow truth** — pending
- **30-G docs and governance truth** — pending
