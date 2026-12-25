# Crystal.UI — audit round 15

## 0. Summary

Base `426aed2` (post-1.29.1, round 14 fully closed). Thirteen per-role papers (`/tmp/audit15/F15-<ROLE>.md`, read-only audits against `develop`). **P0 0 · P1 20 · P2 47 · P3 73 = 140 findings.** Average score **7.77 → 7.15** (101 → 93 points). No P0: nothing found that breaks consumers or loses data outright. The drop is not new surface — it is guard soundness: setters that bypass round-14 literal guards, inventories that measure name-mentions instead of execution, presence-only release gates, and a cluster of close-semantics contract holes in components the previous rounds had not audited at this depth (DrawerHost, DialogHostControlBase, CrystalDialogBase, TabAssist). P1 concentration: PM 6 (gate gameability), CMP 5 (close semantics), QA 2, DSGN 2, UXW 2, ARCH 1, A11Y 1, CON 1.

| Role | Round 14 | Round 15 | Δ |
|---|---|---|---|
| ARCH | 8 | 7 | -1 |
| DSGN | 9 | 8 | -1 |
| CMP | 7 | 6 | -1 |
| A11Y | 8 | 7 | -1 |
| QA | 8 | 7 | -1 |
| PERF | 7 | 7 | 0 |
| I18N | 9 | 9 | 0 |
| UXW | 7 | 6 | -1 |
| DOCS | 8 | 8 | 0 |
| CON | 7 | 6 | -1 |
| PM | 7 | 7 | 0 |
| OPS | 8 | 8 | 0 |
| UP | 8 | 7 | -1 |

Totals: r14 101/130 = 7.77 → r15 93/130 = 7.15.

## 1. Inventory (facts at `426aed2`)

- Library Crystal.UI (BIMSoftwareDev.Crystal.UI) + Templates package; TFMs `net48;net8.0-windows;net10.0-windows`; version 1.29.1 (`main` @ `4b52af4`, tag `v1.29.1`); `develop` @ `426aed2`.
- Tracked sources: 431 `.cs`, 123 `.xaml`, 21 `.resx` (21 languages × 35 keys).
- Tests: 539 (net8) / 488 (net10) / 470 (net48) in Crystal.UI.Tests + 57 plain-net8.0 LogicTests, each with its own pinned total/name gate; coverage floors 57.0/52.0/52.5; PERF recorded 61.1/56.6/56.2 from run 51799541594 at `41afe4e` (headrooms icons 2.4x, theme 2.1x, window 7.6x, cards-create 3.1x, cards-resize 2.3x, theme-switch 5.3x, geometry 4.5x, show 5.8x, treeview-settle 70.1x).
- 13 READMEs (12 translations + generated nuget README); round-12/13/14 audit reports present in `docs/`.
- Template flags: default net10 + Revit 2025.4.60; `--net8`, `--net10`, `--revit2027`, `--revit2024` as documented (precedence `--revit2027 > --revit2024 > --net8 > --net10`).
- External residuals unchanged: `NUGET_API_KEY` absent (consecutive re-forgiven count **#11** at 1.29.0; publish-or-pause decision point at 12 recorded in `docs/RELEASE.md`; liveness probes code-complete, never exercised live), manual Windows accessibility pass still never recorded, immutable-releases toggle unset, upstream drift zero at the last recorded check (2026-12-25, `db199fa`).

## 2. Round 14 — closure status

Round 14 is fully closed: 14-A shipped 1.26.0, 14-B 1.27.0, 14-C 1.28.0, 14-D 1.29.0 + 1.29.1 correction. Auditors re-verified the closures from code; what survived did so in narrowed form and is filed as F15 items rather than reopening round 14. Carried-tail verdicts:

- **ARCH** — Lazy-factory eviction (14-C) holds but can evict a healthy replacement factory (F15-ARCH-04); dispatcher-less contract still trace-only and the fallback theme can cross threads (F15-ARCH-01, P1); snapshot test still writes artifacts into the source tree (F15-ARCH-08); `SearchWiring`/`SearchLogPath` still process-global single slots (F15-ARCH-03).
- **DSGN** — Attribute-form literal migrations (14-D) hold, but setter-form Margin/Padding and `BorderThickness="1"` literals bypass the new guards (F15-DSGN-01/-02, P1s — the F14-DSGN-03 tail, generalized); margin completeness test checks key presence, never values (F15-DSGN-03); TOKENS generator parsers have silent blind spots and `--check` compares the generator against itself (F15-DSGN-07).
- **CMP** — Round-14 closures (DialogHost guard, funnel serialization, TreeView pending, Snackbar pause, PopupBox naming, pin name) re-verified holding. New P1 cluster is in close semantics of controls not previously audited at this depth: DrawerHost events (F15-CMP-01/-02), DialogHostControlBase Accept/Reject (F15-CMP-03), CrystalDialogBase result-before-veto (F15-CMP-04), TabAssist false-success close (F15-CMP-05).
- **A11Y** — Focus guards hold for the controls they enumerate; `DataGridColumnHeader` has no keyboard-focus cue in the Crystal template and both guards exempt it (F15-A11Y-01, P1). Manual Windows pass still never recorded (F15-A11Y-03); Snackbar announcement still rides the Collapsed→Visible flip (F15-A11Y-02); reduced-motion checklist states a temporally-scoped behavior unqualified (F15-A11Y-04); HC audit pins mapping shape, not legibility (F15-A11Y-05).
- **QA** — Per-name gates and template-host completeness hold. Two P1s: golden height-drift compare never examines the bottom band (F15-QA-01), and the "executed coverage" inventory measures name-mention in test text, not execution (F15-QA-02). Per-TFM gates still do not assert passed/error counters (F15-QA-03).
- **PERF** — Methodology and budgets hold; theme budget still binds Light only (F15-PERF-01), allocation budgets bind unevenly with net48 blind (F15-PERF-02), and the currency guard does not cover fonts or some ci.yml tooling lines (F15-PERF-03).
- **I18N** — Parity clean (21 × 35, pt-BR pins verified; the pin comment miscounts nine vs eight differing keys, F15-I18N-05). Template English-only decision re-examined — friction remains (F15-I18N-01); "new controls read the new culture" unproven for template `x:Static` strings (F15-I18N-02); obsolete numeric converters ignore their `culture` parameter (F15-I18N-03).
- **UXW** — Live windows still hold the canonical decisions (severity canon, simulated labelling, dead-button tooltips). The rendered previews regressed: dead controls shown enabled (F15-UXW-01, P1), windows renamed and the demo-data disclosure dropped (F15-UXW-02, P1), invented UI text (F15-UXW-03), round-14 number/date/case formats regressed (F15-UXW-05).
- **DOCS** — Generators fixed and holding. REVIT-PLUGIN §5 handler snippet silently drops the disposed guard 1.28.0 added (F15-DOCS-01, P2); documentation index stops at round 13 and omits EXECUTED-COVERAGE.md (F15-DOCS-02); SEMVER.md still excepts the `Crystal.UI.Internal` namespace that 1.28.0 removed from the snapshot exclusion (F15-DOCS-03).
- **CON** — Lifecycle closures (re-arm preservation, trace-log idempotence, handler dispose) hold. But the disposed/unavailable handler is again misreported as "Revit is busy": `TryRaiseFor` swallows the exception the ViewModel classifier depends on (F15-CON-01, P1). The `--net8` template variant is never generated in CI despite the "all variants build in CI" claim (F15-CON-06); upgrade procedure omits files and guide snippets diverge (F15-CON-05).
- **PM** — Gates hold against accidental breaks (1.x blocking worked through 1.29.x), but are gameable by construction: snapshot gate blind to breaking additions and header changes except sealing (F15-PM-01), deprecation asymmetry false-fires correct deprecations and passes type-level ones (F15-PM-02), Breaking heading presence-only — an empty heading legalizes an undocumented break (F15-PM-03), the publish-or-pause point at 12 is counted but never enforced (F15-PM-04), stamps are self-attestation with unbounded date expiries and 6 of 11 counted trains retroactive (F15-PM-05). PM-06 carried tail confirmed: 76 members promise "Removal in 2.0" with no inventory, budget, or roadmap entry (F15-PM-06).
- **OPS** — pwsh-parse job, pack split, SBOM self-validation and ruleset all hold. Residuals are identity-class: NuGet confirmation proves version presence, not package identity (F15-OPS-01), packages remain unsigned once they leave GitHub (F15-OPS-02), forgiven release conflates "no key" with "push failed" (F15-OPS-04).
- **UP** — Provenance honesty holds (ISC+MIT Lucide record, OFL fonts with name-table versions). New P2: `publish.yml`'s embedded-icons verifier searches `.g.resources`, but Icons.json is a direct manifest resource, so the verifier can never find it (F15-UP-01) — a dead verification path shipped in 14-D. NOTICE refresh procedure is not executable as written (F15-UP-02); duplicate OFL font copies in samples/Demo sit outside the NOTICE table (F15-UP-04).

## 3. Register (distilled from the thirteen per-role papers)

### ARCH — Architecture / code quality

- F15-ARCH-01 (P1) — Dispatcher-less theme contract is still trace-only, and the fallback theme can cross threads.
- F15-ARCH-02 (P2) — Pack-icon index: Lazy-poisoned on failure, missing-resource contract inverted, mutable backing dictionary exposed.
- F15-ARCH-03 (P2) — Template `SearchWiring`/`SearchLogPath` remain process-global single slots.
- F15-ARCH-04 (P3) — ElevationInfo Lazy eviction can evict a healthy replacement factory.
- F15-ARCH-05 (P3) — Motion-refresh completion can miss an Aborted operation and strand the announcement.
- F15-ARCH-06 (P3) — SharedResourceDictionary copy revisits diamonds per path with no work budget.
- F15-ARCH-07 (P3) — Two static caches remain unbounded (ComboBox accessors, Expander accordion keys).
- F15-ARCH-08 (P3) — Public-API snapshot test still writes artifacts into the source tree.

### DSGN — Design tokens / themes

- F15-DSGN-01 (P1) — Setter-form Margin/Padding literals bypass the round-14 literal guard; 27 token-equal sites remain.
- F15-DSGN-02 (P1) — Setter-form `BorderThickness="1"` literals bypass the FocusVisual guard; 7 sites.
- F15-DSGN-03 (P2) — Directional-margin completeness test checks key presence, never values; liveness check is substring-gammable.
- F15-DSGN-04 (P2) — CornerRadius literals: 28 sites, mostly justifiable optical sizes, but the exemption inventory is prose-only and partly uncovered (F14-DSGN-03 tail).
- F15-DSGN-05 (P3) — Motion Duration: DynamicResource only in DialogHost (documented in C# only); same-line mixed Dynamic/Static.
- F15-DSGN-06 (P3) — KeyTime motion literals are off the Motion scale and undocumented.
- F15-DSGN-07 (P2) — TOKENS generator regex parsers have silent blind spots; `--check` compares the generator against itself.
- F15-DSGN-08 (P2) — ThemeTokenParityTests can be gamed: duplicate keys deduped, HC shadow/palette keys excluded, `#000000` blanket-exempted.
- F15-DSGN-09 (P3) — No guard for sys:Double size tokens (Icon.Size, ControlHeight, Spacing doubles); recurring token-equal size literals.

### CMP — Components

- F15-CMP-01 (P1) — DrawerHost: `DrawerOpened` fires before opening finishes; `DrawerClosed` never fires on non-transition paths.
- F15-CMP-02 (P1) — DrawerHost: a throwing `DrawerClosing`/`DrawerOpened` handler desyncs DP value from aggregate/visual state.
- F15-CMP-03 (P1) — DialogHostControlBase: Accept/Reject close the dialog even when their command cannot execute, and run the command before the vetoable close.
- F15-CMP-04 (P1) — CrystalDialogBase: `Result` and the explicit-result flag are set before the vetoable `Window.Close()`.
- F15-CMP-05 (P1) — TabAssist: `RequestCloseTab` raises `Closed` and returns `true` when nothing was closed.
- F15-CMP-06 (P2) — CrystalTabControl: cache pruning drops presenters for unrealized tabs; waiting state leaves stale content visible.
- F15-CMP-07 (P2) — Tag: `Close()` raises `Closed` when nothing closes, and bypasses the `ShowCloseButton` gate its own command enforces.
- F15-CMP-08 (P2) — Banner: command refusal doesn't veto `Close()`, and `IsOpen=false` bypasses `Closing` entirely.
- F15-CMP-09 (P2) — DrawerHost commands: invalid dock parameters throw `ArgumentOutOfRangeException`; garbage parameters are swallowed as handled.
- F15-CMP-10 (P2) — DialogHost: session reports ended during closing handlers; reentrant `IsOpen=false` defeats the veto.
- F15-CMP-11 (P2) — CrystalWindow banner: `OnClosed` callback is overwritten without firing, and can stay armed after a no-banner dismissal.
- F15-CMP-12 (P2) — Snackbar: `CloseCommand` does not close when `CloseButtonCommand` is set.
- F15-CMP-13 (P2) — SideNavigation: `NavigationItemSelected` raise and selected-command execute are unguarded in the `SelectedItem` DP callback.
- F15-CMP-14 (P3) — PopupBox: reentrant close in `Opened` inverts `Opened`/`Closed` order; UIA `Expand()` opens with no popup part.
- F15-CMP-15 (P3) — NavigationRail: synthesized-name retry reschedules on Background forever while a toggle is unrealized.
- F15-CMP-16 (P3) — NavigationRail: synthesized/label names overwrite authored toggle automation names and destroy the template binding.
- F15-CMP-17 (P3) — DialogHost: template reapplied while open loses the pending focus move into the new popup.
- F15-CMP-18 (P3) — Template parts: several controls replace the part's `RenderTransform` outright, discarding template-authored transforms.

### A11Y — Accessibility

- F15-A11Y-01 (P1) — Sortable `DataGridColumnHeader` has no keyboard-focus cue in the Crystal template, and both guards exempt it.
- F15-A11Y-02 (P2) — Snackbar announcement still rides the Collapsed→Visible flip that the codebase itself says screen readers do not reliably announce.
- F15-A11Y-03 (P2) — Manual Windows accessibility pass still never recorded (known residual from rounds 12–14, still open).
- F15-A11Y-04 (P2) — Reduced-motion runtime switch reaches only future templates; checklist still states it unqualified (carried A11Y-07, narrowed).
- F15-A11Y-05 (P2) — High Contrast audit pins the mapping shape, not legibility in any real scheme.
- F15-A11Y-06 (P3) — Contrast audit silently discards brush opacity in text/UI pairs, and its scheme parser is single-line (latent).
- F15-A11Y-07 (P3) — Exemption sets still pin existence, not justification (carried A11Y-05, generalized); unstyled BCL controls are a permanent silent skip.
- F15-A11Y-08 (P3) — Rail synthesized-name precedence is still code-only (carried A11Y-06, narrowed).
- F15-A11Y-09 (P3) — Icon-only automation-name guard cannot see several interactive element kinds.
- F15-A11Y-10 (P3) — `A11Y-FOCUS.md` focus table omits shipping tabbable controls, contradicts itself on ProgressBar, and its HC counts are stale (carried A11Y-09).
- F15-A11Y-11 (P3) — High Contrast static snapshot is disclosed in prose but not on the public API (carried A11Y-08).

### QA — Test integrity

- F15-QA-01 (P1) — Golden height-drift compare never examines the bottom band; treeview crop excludes 32 rows even for a 1px drift, and the allowance denominator does not match the compared area.
- F15-QA-02 (P1) — "Executed coverage" inventory measures name-mention in test text, not execution; cross-TFM files, comments, collisions, and nested types all break the claim.
- F15-QA-03 (P2) — Per-TFM CI gates do not assert passed/error/inconclusive counters; the F14-QA-11 counters/results agreement check was applied only to LogicTests.
- F15-QA-04 (P2) — Template golden derivation swallows ReflectionTypeLoadException and silently drops types that fail to load.
- F15-QA-05 (P2) — Every-control smoke renders all controls in Light and HighContrast but never in Dark.
- F15-QA-06 (P2) — TemplateHostCompleteness parses only Include attributes; Condition and Remove are invisible to the inventory.
- F15-QA-07 (P2) — Text-scan guards count comments as definitions/consumers (ThemeResourceReference, DirectionalMargin liveness).
- F15-QA-08 (P2) — IconData full-set checks silently return (pass) when the embedded-json metadata string differs in separator form.
- F15-QA-09 (P3) — Baseline inventory is self-derived for dark views and scenes; the whole inventory exists only on the net8 leg (CI name pins mitigate).
- F15-QA-10 (P3) — Windows LogicTests gate lacks the distinct-actual-names check the per-TFM gates have.
- F15-QA-11 (P3) — Public API snapshot "no BOM" is written but never asserted on read.
- F15-QA-12 (P3) — EnglishOnly guard does not scan several text extensions a future file could hide Cyrillic in.

### PERF — Performance

- F15-PERF-01 (P2) — Theme budget still binds Light only; Dark construction is untimed setup and HighContrast is never built.
- F15-PERF-02 (P2) — Allocation budgets bind unevenly: one warm call, one direction, no headroom accounting, net48 blind.
- F15-PERF-03 (P2) — Currency guard does not cover several measurement inputs (fonts, ci.yml tooling lines).
- F15-PERF-04 (P3) — Bump-checker logic fragilities persist (carried F14-PERF-10, sharpened).
- F15-PERF-05 (P3) — Icon parser: peak live memory, type-init and search index remain outside the budget (carried F14-PERF-05).
- F15-PERF-06 (P3) — Geometry cache: no observability, weakened sample assert, no allocation budget (carried F14-PERF-06).
- F15-PERF-07 (P3) — MaskCache: FIFO without hit-refresh + exact-double keys guarantee near-zero hits under continuous fractional resize (carried F14-PERF-07).
- F15-PERF-08 (P3) — Show and theme-switch "pumps" render less than the labels claim (carried F14-PERF-08, extended to switch).
- F15-PERF-09 (P3) — TreeView settle budget is non-binding against its own charter.
- F15-PERF-10 (P3) — 13-A collection subscriptions still rebuild wholesale per notification; no coalescing, no perf coverage (carried F14-PERF-11).
- F15-PERF-11 (P3) — Cards measurement hygiene: harness work inside the timed resize; "cold" rep is process-warm and unasserted.
- F15-PERF-12 (P3) — ShadowConverter clone cache: FIFO without hit-refresh, clone+freeze under the lock; elevation/theme retention bounded but unobserved.
- F15-PERF-13 (P3) — SharedResourceDictionary scavenges wholesale at 64 and copies the full snapshot on every hit.

### I18N — Localization

- F15-I18N-01 — Revit template still ships English-only literals; documented decision re-examined, friction remains.
- F15-I18N-02 — "New controls always read the new culture" is unproven for template `x:Static` strings, and the test suite says so itself.
- F15-I18N-03 — Obsolete numeric converters ignore their `culture` parameter and round-trip through ambient-culture `ToString()`/`TryParse()`.
- F15-I18N-04 — Character-counter separator is a hardcoded format literal, not a resx string.
- F15-I18N-05 — pt-BR pin test comment miscounts the differing keys (eight differing, not nine).
- F15-I18N-06 — `CrystalStrings.Get` silently returns the key name on a missing neutral entry.

### UXW — UX writing

- F15-UXW-01 (P1) — Sample previews show dead controls as enabled (rendered screenshots lie about affordance).
- F15-UXW-02 (P1) — Previews, screenshot captions and README alt texts rename the windows and drop the demo-data disclosure.
- F15-UXW-03 (P2) — Previews invent UI text and controls that do not exist in the live windows.
- F15-UXW-04 (P2) — Developer-speak replaces the live subtitle in the dark-theme preview.
- F15-UXW-05 (P2) — Number, date and case formats in previews regress the round-14 canonical formats.
- F15-UXW-06 (P2) — Rules preview restructures the live window and drops the severity legend.
- F15-UXW-07 (P2) — Demo "Element card" composite ships enabled-looking dead primary buttons.
- F15-UXW-08 (P3) — Three different phrasings of the severity legend across sample and template.
- F15-UXW-09 (P3) — Template "simulated" labelling uses three variants, title abbreviates it.
- F15-UXW-10 (P3) — Small composite/demo string nits: Ø spacing, header word order, meta-text inside the mock.

### DOCS — Documentation

- F15-DOCS-01 (P2) — REVIT-PLUGIN §5 handler snippet silently drops the disposed guard that 1.28.0 added to the template.
- F15-DOCS-02 (P3) — Documentation index stops at round 13 and omits EXECUTED-COVERAGE.md.
- F15-DOCS-03 (P3) — SEMVER.md still excepts the `Crystal.UI.Internal` namespace after 1.28.0 removed that snapshot exclusion.
- F15-DOCS-04 (P3) — SEMVER API-change checklist sends every theme-key change to the three scheme files, but metric tokens live in Tokens/Metrics.xaml.
- F15-DOCS-05 (P3) — LOCALIZATION.md counts "five routed command texts" where there are five commands but four distinct texts.
- F15-DOCS-06 (P3) — PERF.md's blanket warmup claim does not hold for the 50-Cards creation measurement.
- F15-DOCS-07 (P3) — README "About the project" still stops at .NET 8 (English verified; ru/de carry the same sentence).

### CON — Consumer / template

- F15-CON-01 (P1) — Disposed/unavailable handler is misreported as "Revit is busy": `TryRaiseFor` swallows the exception the ViewModel classifier depends on.
- F15-CON-02 (P2) — CSV export gating has two writers fighting, and the "async" export still formats the whole report on the UI thread.
- F15-CON-03 (P2) — `WindowPlacement` does a non-atomic read-modify-write of the whole JSON file and silently wipes keys on a corrupt/concurrent read.
- F15-CON-04 (P2) — Ribbon tab/button defaults collide between template-based plugins, and the failure is swallowed without a trace.
- F15-CON-05 (P2) — Upgrade procedure omits files, and the guide's recipe snippets diverge from the shipped handler/ViewModel.
- F15-CON-06 (P2) — The `--net8` variant is never generated in CI despite the "all variants build in CI" claim; net48 template behaviour is compiled but never executed by `TemplateHost`.
- F15-CON-07 (P3) — SBOM generated-dependency drift guard runs only at tag time, so pin drift merges green and fails the release.
- F15-CON-08 (P3) — Cancel requested during the dispatcher hop is erased; re-arm restores transient "Searching…" status verbatim.
- F15-CON-09 (P3) — `RaiseQueue` rollback identity and handler dispose ordering are inconsistent with their own contracts.
- F15-CON-10 (P3) — Set-name text is validated trimmed but captured raw; no Unicode normalization anywhere in the snapshot path.
- F15-CON-11 (P3) — Dead `CloseResultsWindow()` helper invites misuse, and best-effort catches leave no trace.

### PM — Release governance

- F15-PM-01 (P1) — Snapshot gate is blind to breaking additions and to all header changes except sealing.
- F15-PM-02 (P1) — A correct member-level deprecation false-fires as a removal; type-level deprecation passes silently (asymmetry).
- F15-PM-03 (P1) — `### Breaking (errata)` / `### Breaking` is checked for heading presence only; an empty heading legalizes an undocumented break.
- F15-PM-04 (P1) — The publish-or-pause decision point at 12 consecutive re-forgiven trains is counted but never enforced.
- F15-PM-05 (P1) — Forgiven-gate stamps are self-attestation: `published` needs no evidence, date expiries are unbounded, and 6 of the 11 counted trains are retroactive.
- F15-PM-06 (P1) — 2.0 story: 76 members promise "Removal in 2.0", but no inventory, budget, or roadmap entry exists.
- F15-PM-07 (P2) — Theme/XAML keys are declared public API but sit outside every gate; the dead-token exception runs on the honor system.
- F15-PM-08 (P2) — MIGRATION gate verifies bullet existence, not guidance: no content, order, placement, or tag-based released set.
- F15-PM-09 (P2) — Version-train coupling is rigid in the wrong places and lax in the dangerous one: arbitrary jumps accepted, direct 2.0 arithmetically trapped.
- F15-PM-10 (P2) — Support-window communication is clear inside 1.x and silent about the 2.0 cliff.
- F15-PM-11 (P3) — PERF gate proves internal arithmetic, not measurement provenance.

### OPS — CI / release engineering

- F15-OPS-01 (P2) — NuGet confirmation proves version presence, not package identity.
- F15-OPS-02 (P2) — Packages remain unsigned once they leave GitHub.
- F15-OPS-03 (P3) — Native-command exit masking survives in pwsh/bash edge steps.
- F15-OPS-04 (P3) — Forgiven release conflates "no key" with "push failed".
- F15-OPS-05 (P3) — publish.yml is the sole `persist-credentials: true`, and checkout precedes tag validation.
- F15-OPS-06 (P3) — pwsh-parse guard completeness is unpinned, and gen-locks.yml is outside it.
- F15-OPS-07 (P3) — SBOM licence fallbacks still ship licence-less or malformed entries silently.
- F15-OPS-08 (P3) — Mutable release, unverified tag target on the automatic path, manual SBOM attestation gap.
- F15-OPS-09 (P3) — Build job's `package-locks` artifact is mislabelled and warn-only.
- F15-OPS-10 (P3) — Release toolchain floats on every axis; vulnerability scan trusts one English substring.
- F15-OPS-11 (P3) — No repository-root `nuget.config` pins restore sources.
- F15-OPS-12 (P3) — `fetch-depth: 0` buys full history for jobs that never read it.
- F15-OPS-13 (P3) — Dependabot header comment is false; shared-analyzer and Templates coverage rests on the root entry.
- F15-OPS-14 (P3) — CodeQL schedule shares the per-ref concurrency group; fork PRs cannot satisfy the Analyze contexts.
- F15-OPS-15 (P3) — Implicit unlocked restores remain in two Windows legs.

### UP — Upstream / third-party

- F15-UP-01 (P2) — publish.yml embedded-icons verifier searches `.g.resources`; Icons.json is a direct manifest resource, so the verifier can never find it.
- F15-UP-02 (P3) — NOTICE.md Lucide refresh procedure is not executable as written: no importer, no enum generator in-tree.
- F15-UP-03 (P3) — SBOM fidelity residuals in the live v1.29.1 SBOM: Lucide `copyright` absent, one-TFM hash sampling, duplicated metadata bom-ref.
- F15-UP-04 (P3) — Duplicate OFL font copies in samples/Demo are outside the NOTICE.md table and carry no adjacent licence text.
- F15-UP-05 (P3) — "All XAML and styles are original to this repository" is overbroad against retained upstream files.
- F15-UP-06 (P3) — Fork-sync procedure (`docs/UPSTREAM.md` "If upstream revives") has enumeration, fetch, licence and tag-move gaps.
- F15-UP-07 (P3) — The fork's withdrawn upstream PRs (#3, #4) are not recorded in `docs/UPSTREAM.md`.
- F15-UP-08 (P3, carried from F14-UP-12) — Name-collision residual stands: identical package Title, fork id still not live on nuget.org.
- F15-UP-09 (P3) — `LICENSE.txt` completion of the upstream placeholder notice is correct but its source is unrecorded.

## 4. Proposed slices (tentative labels; final version decided by scope at execution)

- **15-A — component close semantics + focus/a11y cluster** (tentative MINOR): F15-CMP-01..13 (DrawerHost events and handler-fault isolation, DialogHostControlBase Accept/Reject ordering, CrystalDialogBase result-before-veto, TabAssist/Tag/Banner false-success closes, Snackbar CloseCommand, SideNavigation callback guarding), F15-A11Y-01 (DataGridColumnHeader focus cue + guard exemption removal), F15-ARCH-01/-02 (dispatcher-less contract hardening, pack-icon index contract). Consumer-observable behavior changes → MINOR.
- **15-B — measurement and QA honesty** (tentative PATCH): F15-QA-01..08 (bottom-band examination or honest allowance accounting, executed-vs-mentioned inventory rename/rework, per-TFM counters, Dark smoke leg, Include/Condition/Remove parsing, comment-aware text guards), F15-PERF-01..03 (Dark/HC theme budget legs or honest relabel, evened allocation binding, currency-guard input coverage), F15-DSGN-03/-07/-08/-09 (value-checking margin test, non-self-referential TOKENS check, parity-test hardening, Double-token guard). Test/tooling only → PATCH unless a guard change forces a behavior fix.
- **15-C — governance gate hardening + 2.0 inventory** (tentative PATCH): F15-PM-01..11 (addition/header blindness, deprecation asymmetry, heading-content requirement, enforced publish-or-pause at 12, stamp evidence/expiry bounds, the 2.0 removal inventory for the 76 promised members, theme-key gate honesty, MIGRATION content checks, version-jump rules), F15-DOCS-02/-03/-05/-07 and F15-I18N-05/-06 small-print corrections. Release tooling only → PATCH.
- **15-D — consumer/template + supply small print** (tentative MINOR if F15-CON-01 ships, else PATCH): F15-CON-01..11 (busy-vs-unavailable classifier repair, CSV gating single-writer + off-UI formatting, WindowPlacement atomicity, ribbon collision trace, upgrade-procedure completeness, `--net8` CI generation or claim correction), F15-UP-01..09 (icons verifier resource fix, executable NOTICE refresh or honest downgrade, SBOM residuals, font-copy licences, sync-procedure gaps), F15-DSGN-01/-02/-04/-05/-06 (setter-form literal guard extension and migrations, CornerRadius exemption inventory, motion-literal documentation), F15-OPS-01..15 tails as scoped, F15-UXW-01..10 (preview/composite re-alignment to live windows), F15-I18N-01..04, F15-PERF-04..13 tails, F15-ARCH-03..08 tails, F15-A11Y-02/-04..11 tails, F15-DOCS-01/-04/-06.

Remaining P3 tails roll forward per slice scope; nothing in this round reopens rounds 12–14 closures except where a narrowed residual is explicitly re-filed above.

## 5. Progress (round 15 slices)

Findings are fixed slice by slice (plan in section 4). Entries are appended here as each slice ships, with commit hashes, harvest run ids, release versions, and the finding ids it closes.

- **Slice 15-A shipped as 1.30.0** (MINOR; slice `787e07c` + fix `4571f02` (Tag/TabAssist facts aligned to the request-vs-effect contract; EXECUTED-COVERAGE inventory 196 -> 193 as CrystalDialogResult/TabAssist/TabItemAssist became executed) + harvest `15244e1` from run 51815331323 at `4571f02` (lists 566/515/497, snapshot +1 line `CrystalDialogBase.OnClosing` protected override identical across legs, no golden changes, PERF re-record coverage 62.3/58.0/57.8, headrooms icons 2.5x theme 2.2x window 10.5x cards-create 3.3x cards-resize 2.3x theme-switch 5.8x geometry 6.9x show 5.5x treeview-settle 65.8x; allocations icons 17.0/26.6, theme 18.7/18.5, cards 3.6/3.6, switch 0.5/0.6 MB) + Release `2b0d43b`; harvest CI run 51815841330 and release CI run 51816228547 full green attempt 1; tag run 51816571045 attempt 1 FULL GREEN incl. pack/release/publish, exactly 4 assets, SBOM spot-checked clean (fonts parsed, Lucide ISC+MIT, Templates graph 8 library-first)). Closed: F15-CMP-01..13, F15-A11Y-01, F15-ARCH-01/02. Contract notes: `Closing` is the request/veto point (fires even for a no-op Tag close) while `Closed` is gated on effect, documented in the Tag XML remarks; DialogHostControlBase Accept/Reject run before the vetoable DialogClosing as a documented pre-close notification (backward-compatible alternative to post-veto execution), with refusal vetoing before Closing; ARCH-01 keeps SetTheme inline under the throw-on-mismatch contract instead of marshaling; ARCH-02 eviction and missing-resource paths are code-verified (no fault-injection seam exists), the read-only Icons view is test-pinned. Totals 566/515/497 + LogicTests 57. The 1.30.0 forgiven stamp records consecutive re-forgiven #12 (decision point reached per RELEASE.md; `NUGET_API_KEY` still absent).

- **Slice 15-B shipped as 1.30.1** (PATCH; slice `155ae04` + fix `3ce5d0b` (inventory list alignment: BooleanConverter arity rendering and GeneratedInternalTypeHelper added; per-variant alloc probes interleaved directly after each variant timing loop after a first CI run showed post-all-variants probing inflated the Light delta to 32.6 MB) + harvest `c41f2ea` from run 51820323996 at `3ce5d0b` (lists 568/517/499, LogicTests 58, snapshot unchanged with no actuals on green legs, no golden changes, PERF re-record coverage 62.3/58.0/57.7, headrooms icons 3.3x theme 2.0x window 11.0x cards-create 3.6x cards-resize 2.3x theme-switch 5.7x geometry 7.6x show 5.7x treeview-settle 68.8x; Dark builds 70.5/70.4/51.6 ms, HighContrast 68.3/57.0/42.9 ms on net8/net10/net48; allocs icons 17.0/26.3, theme Light 18.7/18.6, theme Dark 18.7/18.6, cards 3.6/3.6, switch worst-direction 0.5/0.5 MB) + Release `6b0d93f`; harvest CI run 51820883662 and release CI run 51821349173 full green attempt 1; tag run 51821725087 attempt 1 FULL GREEN incl. pack/release/publish, exactly 4 assets, SBOM spot-checked clean). Closed: F15-QA-01..12, F15-PERF-01/02/03, F15-DSGN-03/07/08 fully; F15-DSGN-09 partially (PackIconContainer ladder documented in place as the scale definition; IconSize literal tokenization deferred to slice 15-D with F15-DSGN-01/02/04). Notes: allocation budgets are unchanged (a worst-leg headroom column was added to PERF.md instead of re-deriving budgets; net48 allocation remains n/a per the PERF.md budgets bullet); the alloc probe interleave is a methodology alignment to the historically measured warm state, not threshold relief. Totals 568/517/499 + LogicTests 58. PATCH rides the 1.30.0 forgiven stamp (consecutive re-forgiven #12; the publish-or-pause decision point remains pending the account owner's call).

- **Slice 15-C shipped as 1.30.2** (PATCH; slice `5ad9aac` + harvest `3c963ca` from run 51823227447 at `5ad9aac` (lists 569/518/500, LogicTests 58 unchanged, snapshot unchanged with no actuals on green legs, no golden changes, PERF re-record coverage 62.3/58.0/57.7 unchanged, headrooms icons 3.4x theme 2.5x window 11.4x cards-create 3.3x cards-resize 2.4x theme-switch 4.8x geometry 8.1x show 5.1x treeview-settle 59.1x) + Release `a1990f0`; harvest CI run 51823723663 and release CI run 51824103214 full green attempt 1; tag run 51824462596 attempt 1 FULL GREEN incl. pack/release/publish, exactly 4 assets, SBOM spot-checked clean). Closed: F15-PM-01..11, F15-DOCS-02/03/05/07, F15-I18N-05/06. Notes: classifier extracted to `classify_snapshot_diff` (header token multiset: removals breaking, gains breaking unless dotted type names; interface/abstract member additions breaking; [Obsolete] segments normalized with deprecated_transitions counted) and pinned by 21 synthetic unit tests in `tools/test_bump_version.py` run in the pwsh-parse job; errata/Breaking headings require bullets plus removed member/type names in the section or MIGRATION bullet, and removed theme x:Keys must be named in the MIGRATION bullet; MIGRATION gate parses only the walkthrough region, newest-first, >=40-char tails, required set = CHANGELOG union merged tags union current (floor 1.3.0 pinned); publish-or-pause is enforced from the next MINOR train (a re-forgiven count above 12 fails without a published stamp or a dated RELEASE.md waiver; 1.30 PATCHes ride the #12 stamp), published stamps require nuget.org + run-id evidence, date expiries are capped at 366 days, retroactive markers are required pre-1.25.0 and forbidden after; `bump()` accepts exactly one version step above the latest merged tag and the stamp loop is bounded to released trains plus the current train; PERF gh run/headSha verification is live in CI (explicit --repo slug; local default skip unless `CRYSTAL_VERIFY_PERF_RUN=1`) and unrecomputable headrooms now fail instead of skipping; `docs/2.0-REMOVALS.md` is generated from the snapshot obsolete markers (76 entries: 35 converter types, 29 CrystalThemeKeys aliases, 4 DialogHost static methods, 3 GroupBoxAssist members, 3 CrystalStrings aliases, 2 SideNavigation dependency properties), drift-guarded in `--check`, with the 2.0 breaking budget and the 90-day security-overlap support transition mirrored in SEMVER/ROADMAP/SUPPORT/SECURITY; `CrystalStrings.Get` fails loud (`Debug.Fail`) on a missing neutral key with a mapping fact pinning every property value (totals +1 per leg); README About sentences name .NET 10 in all 12 READMEs (nuget README regenerated). Totals 569/518/500 + LogicTests 58.

- **Slice 15-D shipped as 1.31.0** (MINOR; slice `de94386` + CI fixes `68c160d`/`2317881`/`9245c20` + harvest `ded6c91` from run 51829679087 at `9245c20` (lists 589/538/515, LogicTests 66, snapshot +1 `TextBoxCharacterCounterFormat` only, goldens `clash-pane`+`elementcard` from CI actuals visually sanity-checked, PERF re-record coverage 62.7/58.5/58.0, headrooms icons 2.3x theme 2.9x window 9.9x cards-create 4.0x cards-resize 2.6x theme-switch 1.6x geometry 8.1x show 6.0x treeview-settle 66.4x) + Release `ad4a766`; harvest CI run 51830151595 green attempt 2 (attempt 1 failed only the known theme-switch flake), release CI run 51830966253 green attempt 1, tag run 51831414413 attempt 1 FULL GREEN incl. pack/release/publish, exactly 4 assets, SBOM verified clean (Lucide copyright present)). Closed: F15-CON-01..11, F15-UP-01..09, F15-DSGN-01/02/04/05/06 + F15-DSGN-09 remainder, F15-OPS-01..15, F15-UXW-01..10, F15-I18N-03/04 (+F15-I18N-02 docs qualification; F15-I18N-01 closed as documented decision, scaffold deferred), F15-PERF-04..09/11/12/13 (+PERF-07 MaskCache LRU; F15-PERF-10 coalescing deferred residual), F15-ARCH-03..08, F15-A11Y-02/04/05/06/07/09/10/11 (F15-A11Y-03 manual Windows pass remains external/unrecorded), F15-DOCS-01/04/06, F15-CMP-14..18 (CMP-17 code-verified mirror, no executed fact). Notes: TryRaiseFor returns RaiseOutcome and wiring is constructor-injected (SearchWiring/SearchLogPath statics deleted); publish-or-pause enforced at #13 via the dated waiver for 1.31.0 (NUGET_API_KEY still absent; the next MINOR train 1.32.0 needs a publish, a renewed waiver, or PATCH-only). Totals 589/538/515 + LogicTests 66. Round 15 slices A-D shipped; the residuals above carry forward.
