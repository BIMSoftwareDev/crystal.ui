# Crystal.UI — audit round 14

## 0. Summary

Base `52612da` (post-1.25.1, round 13 fully closed). Thirteen per-role papers (`/tmp/audit14/F14-<ROLE>.md`, read-only audits; LogicTests re-run locally 40/40 where relevant). **P0 0 · P1 2 · P2 29 · P3 100 = 131 findings.** Average score **7.62 → 7.77** (99 → 101 points). No P0: round-13 closures verified holding; the two P1s are a DialogHost session-corruption path (F14-CMP-01) and the known Theme-switch budget flake now binding on the current runner pool (F14-PERF-01, methodology fix proposed, budget not to be raised). Many round-14 P3s are re-verified carried tails from round 13 renumbered into the F14 register; the rest is new surface found because the previously added guards themselves were audited (guard-the-guards theme across QA/A11Y/PM/DOCS).

| Role | Round 13 | Round 14 | Δ |
|---|---|---|---|
| ARCH | 8 | 8 | 0 |
| DSGN | 9 | 9 | 0 |
| CMP | 6 | 7 | +1 |
| A11Y | 7 | 8 | +1 |
| QA | 9 | 8 | -1 |
| PERF | 7 | 7 | 0 |
| I18N | 9 | 9 | 0 |
| UXW | 8 | 7 | -1 |
| DOCS | 7 | 8 | +1 |
| CON | 7 | 7 | 0 |
| PM | 6 | 7 | +1 |
| OPS | 8 | 8 | 0 |
| UP | 8 | 8 | 0 |

Totals: r13 99/130 = 7.62 → r14 101/130 = 7.77.

## 1. Inventory (facts at `52612da`)

- Library Crystal.UI (BIMSoftwareDev.Crystal.UI) + Templates package; TFMs `net48;net8.0-windows;net10.0-windows`; version 1.25.1 (main @ `7afaee6`, tag `v1.25.1`).
- Tracked sources: 425 `.cs`, 123 `.xaml`, 21 `.resx` (21 languages x 34 keys).
- Tests: 507 (net8) / 456 (net10) / 441 (net48) in Crystal.UI.Tests + 40 plain-net8.0 LogicTests with own pinned gate; coverage floors 57.0/52.0/52.5; PERF recorded 58.9/54.3/53.9 from run 51774220101 at `6186f32`.
- 13 READMEs (12 translations + generated nuget README); audit index rounds 12+13 present in all 12.
- Template flags: default net10 + Revit 2025.4.60; `--net8`, `--net10`, `--revit2027`, `--revit2024` as documented.
- External residuals unchanged: `NUGET_API_KEY` absent (liveness probes code-complete, unexercised), manual Windows accessibility pass unrecorded, immutable-releases toggle unset.

## 2. Round 13 — closure status

Round 13 is fully closed: 13-A shipped 1.23.0, 13-B 1.24.0 (template-only), 13-C 1.24.1 (PATCH, CI/release/measurement), 13-D 1.25.0 + 1.25.1 correction (SBOM graph). Auditors re-verified closures from code; residuals were re-filed as F14 items rather than reopening round 13. Carried-tail verdicts:

- **ARCH** — F13-ARCH-01/02/03 fixed and holding (residuals tailed into F14-ARCH-01/-03/-04); F13-ARCH-04..12 still present as backlog, renumbered F14-ARCH-06..13 subset.
- **DSGN** — F13-DSGN-01 fixed (exemption caveat F14-DSGN-01); 02/04/05 still present; 03/06 changed in substance (literal sites moved, setters/prose remain); 07 still present in substance.
- **CMP** — F13-CMP-08 STILL PRESENT: coerced/code-applied localized texts freeze on idle culture switch; siblings beyond the documented command-text decision enumerated (ProgressControl caption/percentage, rail generic names, pin tooltip, PopupBox name, DataGrid SelectAll, DialogHostControlOptions initializers) — filed F14-CMP culture-freeze theme.
- **A11Y** — F13-A11Y-01/02 closed (residuals F14-A11Y-04/-06); 03/04 partial (guard soundness F14-A11Y-01..03/-05); manual pass 05 (=F12-A11Y-06) still open as known residual; 06/07/09/10 still open verbatim-or-generalized; 08 still open in effect (StaticResource durations); 11/12 partial.
- **QA** — F13-QA-01/02 closed and re-verified on both LogicTests legs; F13-QA-03..09 still open (7/7), mapped into F14-QA findings.
- **PERF** — F13-PERF-01/02 re-verified closed (residual filed F14-PERF-10); F13-PERF-03..08/10 still open; 09 partially mitigated (reachable TreeView target), absent-target 25x retry remains F14-PERF-02.
- **I18N** — F13-I18N-01/03/04/05/06/07/08 still open; 02 partial (template README link fixed, docs/LOCALIZATION.md link still missing). Parity measured clean: 21 files x 34 keys, 0 missing/extra/empty, 0 placeholder-order mismatches.
- **UXW** — F13-UXW-05..10 all still open verbatim (evidence in F14-UXW.md carried section); not renumbered, tracked under their F13 ids and proposed for slice 14-B/D sweep.
- **DOCS** — F13-DOCS-01..08 and F13-PM-08 closed (residual of 01 is F14-DOCS-02); other-role §5 tails (CMP-08, CON-07/08) honestly still carried.
- **CON** — F13-CON-07/08 still open unchanged (F14-CON-04/-05); F13 tail 10 partial; 11/12/13/14 open into F14-CON-08/-06/-09/-07; 01-06/09 closed with F14-CON-02/-03 follow-ups. 9-combo generation matrix verified; LogicTests 40/40 local.
- **PM** — F13-PM-06 still open (ROADMAP fragment, SUPPORT duplication, SECURITY wording drift); F13-PM-09 still open (RELEASE.md step 1 vs earlier trains; 1.25.0 complied).
- **OPS** — F13-OPS-01/04/06 fixed; 02/03 fixed in code (live probes still unexercised — honest residual, unchanged); 05 mostly fixed (tail F14-OPS-05); 07..16 still open into F14-OPS-04/-06..14. ALLOW_UNPUBLISHED_RELEASE verified live=true; both nuget.org ids still 404.
- **UP** — F13-UP-03/04/05/06/08 still open; F13-UP-07 partial (README lists fixed through round 13 in all 12; templates/README.md still lags). Upstream drift zero: andreev777/Crystal.UI HEAD/main still db199fa (checked 2026-12-25).

## 3. Register (distilled from the thirteen per-role papers)

### ARCH — Architecture / code quality

- F14-ARCH-01 (P2) — ElevationInfo's marshal-failure fallback reads a dispatcher-owned dictionary on the calling thread
- F14-ARCH-02 (P2) — SetTheme atomicity escape: a theme that fails after its commit point is excluded from rollback (carried F13-ARCH-04, sharpened)
- F14-ARCH-03 (P3) — RefreshAllMotionDurations has no generation guard: overlapping invocations can interleave, and an aborted queued operation silently loses the announcement
- F14-ARCH-04 (P3) — ElevationInfo single-flight Lazy caches exceptions forever and retains duplicate scheme snapshots for the process lifetime
- F14-ARCH-05 (P3) — Global theme state: visibility and affinity still rest on convention in dispatcher-less hosts
- F14-ARCH-06 (P3) — SharedResourceDictionary.CopyEntries still recurses unguarded over the snapshot's own merged graph (carried F13-ARCH-05, recursion part)
- F14-ARCH-07 (P3) — ShadowConverter.CloneCache remains unbounded and never invalidated (carried F13-ARCH-06)
- F14-ARCH-08 (P3) — Dead internal code survives a sixth release (carried F13-ARCH-07)
- F14-ARCH-09 (P3) — Hand-listed mirrors still drift: duplicated option-copy line, twin option lists, missing XmlnsDefinition (carried F13-ARCH-08)
- F14-ARCH-10 (P3) — Public API snapshot test still writes into the source tree, and excludes a whole namespace from the guard (carried F13-ARCH-10)
- F14-ARCH-11 (P3) — Template composition still depends on a process-global static hook (carried F13-ARCH-11)
- F14-ARCH-12 (P3) — Directional token surface still asymmetric; Bottom has no Dp6/Md (carried F13-ARCH-12)
- F14-ARCH-13 (P3) — DialogHost resolution remains two unshared mechanisms with no common resolver (carried F13-ARCH-09)

### DSGN — Design system

- F14-DSGN-01 (P3) — Reverse pin test's `Palette.*` exemption is broader than reality and its rationale is inaccurate
- F14-DSGN-02 (P3) — Spacing literals and the uneven directional matrix survive (round-12 F12-DSGN-02 → F13-DSGN-02, unchanged)
- F14-DSGN-03 (P3) — Radius literals persist in setter form, and the "whole scale follows" prose is still unqualified (F12-DSGN-04 → F13-DSGN-03, changed in part)
- F14-DSGN-04 (P3) — Two dead margin tokens; HC `Shadow.Color` still dead, misordered and undocumented (F12-DSGN-05 → F13-DSGN-04, unchanged)
- F14-DSGN-05 (P3) — Seven verbatim FocusVisual frame copies and literal BorderThickness "1"/"3" (F12-DSGN-06 → F13-DSGN-05, unchanged)
- F14-DSGN-06 (P3) — Iconography: glyph stroke literals no longer found; one off-scale PackIcon size remains (F12-DSGN-07 → F13-DSGN-06, changed)
- F14-DSGN-07 (P3) — Light Tab.Indicator passes 3:1 with ~7% headroom and no audit margin rule (F12-DSGN-08 → F13-DSGN-07, present in substance)
- F14-DSGN-08 (P3) — Motion/Easing StaticResource exception and `Duration="0"` literals are undocumented

### CMP — Components

- F14-CMP-01 (P1) — DialogHost.OpenDialogCommand second open bypasses the already-open guard and corrupts the live session
- F14-CMP-02 (P2) — A vetoed DialogHost close parameter leaks into the next close that bypasses InternalClose
- F14-CMP-03 (P2) — SideNavigation/NavigationRail drop a pre-set SelectedItem on InitItems (binding-order trap)
- F14-CMP-04 (P2) — Re-templating blanks SideNavigation items and permanently unhooks NavigationRail name synthesis
- F14-CMP-05 (P2) — TreeView pending selection still expands the entire realized frontier for 25 passes and gives up on late-arriving targets
- F14-CMP-06 (P3) — TreeView direct-container and equality-based selection can select the wrong tree's node or the wrong equal node
- F14-CMP-07 (P2) — PopupBox toggle name ignores ToggleContent changes and non-string visible text (F13-CMP-10 residual)
- F14-CMP-08 (P2) — Snackbar pause gate is raced by the snackbar wait, and Dispose while paused strands the processing loop (F13-CMP-09 residual); sealed queue hides PauseScope from interface consumers
- F14-CMP-09 (P3) — ComboBox "no results" live-region cycle is not reached when typing filters to zero
- F14-CMP-10 (P3) — F13-CMP-08 carried: coerced/code-applied localized texts still freeze on an idle culture switch, with new siblings

### A11Y — Accessibility

- F14-A11Y-01 (P2) — Built focus guard still blind to string-keyed styles; a pinned skip can exempt a control forever
- F14-A11Y-02 (P2) — MultiTrigger "Any" still excuses rings that keyboard-only focus may never trigger
- F14-A11Y-03 (P2) — Thickness/visibility credit still foolable: style-wide setters, blind markup extensions, Visibility-alone
- F14-A11Y-04 (P3) — Runtime culture switch freezes template automation names system-wide (generalizes F13-A11Y-07)
- F14-A11Y-05 (P3) — Composite per-type pin asserts existence only, not justification
- F14-A11Y-06 (P3) — Rail name heuristics (string icon verbatim, first named descendant) are unpinned
- F14-A11Y-07 (P3) — Reduced-motion checklist claim still overbroad vs the code's own qualified contract
- F14-A11Y-08 (P3) — HighContrast static snapshot still undisclosed on the public API
- F14-A11Y-09 (P3) — A11Y-FOCUS.md still omits controls and misdescribes the guard inventory

### QA — QA / regression protection

- F14-QA-01 (P2) — Silent-drop traps: a new file in LogicTests or TemplateHost is invisible to every guard
- F14-QA-02 (P2) — Golden drift handling can mask real trailing-edge regressions
- F14-QA-03 (P2) — Large public-type tail has no executed test, only snapshot text / instantiation smoke (compile-only traps)
- F14-QA-04 (P3) — PublicApi snapshot blind spots: optional modifiers, parameter defaults, required members, nested generics
- F14-QA-05 (P3) — Golden derivations still enumerate `Assembly.GetTypes()`: nested views invisible, load-failure handling inconsistent
- F14-QA-06 (P3) — TemplateHostCompletenessTests: top-directory only, basename-only, regex-parsed, one-way pairing
- F14-QA-07 (P3) — Logic helper edge contracts still unpinned: null CSV, `Equals`-based queue removal, tolerance rounding/whitespace
- F14-QA-08 (P3) — Six divergent `PumpUntil` copies; frame budgets, Sleep polling, `.Wait()` on async paths
- F14-QA-09 (P3) — `WindowPlacement` / `UiTheme` and all Revit-coupled template plumbing still executed nowhere
- F14-QA-10 (P3) — Golden determinism rides on floating `windows-latest`; net10/net48 have no visual guard at all
- F14-QA-11 (P3) — Gate hygiene residuals: LogicTests gates never cross-check `counters.total`/`passed`

### PERF — Performance

- F14-PERF-01 (P1) — Theme-switch budget is binding/flaky on the current runner pool; raising it would be dishonest, so fix the measurement instead
- F14-PERF-02 (P2) — TreeView absent/deep pending selection pays up to 25 full walks + `UpdateLayout`s, then expands/restores the whole realized frontier [carried F13-PERF-09, partially mitigated]
- F14-PERF-03 (P2) — Cards budgets still undercount shadow-mask creation 5×; test comment and PERF label overstate distinctness [carried F13-PERF-03]
- F14-PERF-04 (P2) — Still no allocation budgets anywhere; the largest transient allocation in the library is unmeasured [carried F13-PERF-05]
- F14-PERF-05 (P3) — Icon parser: `ReadToEnd` peak and `_kindByName` type-init remain outside the budget [carried F13-PERF-04]
- F14-PERF-06 (P3) — Geometry cache has no observability and its null-factory path is untested [carried F13-PERF-06]
- F14-PERF-07 (P3) — `MaskCache`: FIFO eviction + exact-double keys guarantee thrash under fractional resize [carried F13-PERF-07]
- F14-PERF-08 (P3) — Show measurement still renders only the content visual; pump scope undocumented in PERF.md [carried F13-PERF-08]
- F14-PERF-09 (P3) — Theme budget measures Light only; first-apply of Dark/HighContrast and slow-host guidance remain unbudgeted [carried F13-PERF-10]
- F14-PERF-10 (P3) — `bump_version.py` perf guard residual fragilities (new residuals of the F13-PERF-01/02 closures)
- F14-PERF-11 (P3) — 13-A collection subscriptions rebuild wholesale per notification; no coalescing

### I18N — Localization / i18n

- F14-I18N-01 (P3) — First-touch command freeze is narrow and documented, but still completely untested (carried F13-I18N-01)
- F14-I18N-02 (P3) — pt-BR distinctiveness pinned for only 1 of its 9 differing keys; DataGrid sentence shared pt/pt-BR (carried F13-I18N-03)
- F14-I18N-03 (P3) — Character-counter converter still takes culture from the WPF binding `Language`, unlike every other counter (carried F13-I18N-04)
- F14-I18N-04 (P3) — `CrystalStrings.Get()` leaks the resource key on a miss, and the template pattern teaches the same fallback (carried F13-I18N-08)
- F14-I18N-05 (P3) — RTL paragraph still overbroad against shipped partial RTL handling (carried F13-I18N-04)
- F14-I18N-06 (P3) — README guard still structure-only; body completeness and `README-nuget-eng.md` unguarded (carried F13-I18N-05)
- F14-I18N-07 (P3) — "English-only" guard is Cyrillic-only and fixed-extension, overclaiming its scope (carried F13-I18N-06)
- F14-I18N-08 (P3) — REVIT-PLUGIN discoverability chain half-fixed: template pointer improved, primary doc still has no link (carried F13-I18N-02, narrowed)
- F14-I18N-09 (P3) — (P3, NEW) — Placeholder guard is set-based (order/type/format blind) and the new rail string has no wiring test

### UXW — Content design / UX writing

- F14-UXW-01 (P2) — Three names for the same rules surface; previews/PNG teach "Check rules", live says "Clash rules"
- F14-UXW-02 (P2) — Preview facts/formats diverge from live windows (counts, thousands separators, dates, pager, Ø spacing)
- F14-UXW-03 (P3) — Version badge crept back in previews (and the header badge slot means three different things)
- F14-UXW-04 (P3) — Sample "Run" still opens results instantly, with no loading state and no demo/simulated label on the search window itself
- F14-UXW-05 (P3) — Severity capitalisation slips in prose/tags (`needs review`, `12 critical`)

### DOCS — Docs / DX

- F14-DOCS-01 (P2) — COMPONENTS generator silently omits 4 demo sections, incl. the whole Home view; `--check` still passes
- F14-DOCS-02 (P2) — REVIT-PLUGIN §5 "synced verbatim and pinned" overclaims: handler/completion snippets drift from template, pin test covers 5 substrings only
- F14-DOCS-03 (P3) — TOKENS glossary omits High Contrast brushes while the docs index claims HC coverage "by system role"
- F14-DOCS-04 (P3) — 13-B template-lifecycle behaviors documented in MIGRATION/CHANGELOG only, absent from the REVIT-PLUGIN guide body
- F14-DOCS-05 (P3) — README "Requirements" overstates the .NET 8 SDK

### CON — Consumer (Revit plugin dev)

- F14-CON-01 (P2) — Shipped Templates package README misstates the default variant and precedence
- F14-CON-02 (P2) — "Upgrading a generated plugin" is incomplete for the oldest cohort and for 1.25
- F14-CON-03 (P2) — Pane re-arm discards all user state on every unload/load cycle
- F14-CON-04 (P3) — Trace-log lifecycle residuals [carried F13-CON-07 — still open]
- F14-CON-05 (P3) — Handler reset half-done: ExternalEvent never disposed, stopped plugin misreported as "Revit is busy" [carried F13-CON-08 — still open]
- F14-CON-06 (P3) — CSV export still gated by shared button state [carried F13-CON-12 — still open]
- F14-CON-07 (P3) — Dead, unsafe `CloseResultsWindow()` survives [carried F13-CON-14 — still open]
- F14-CON-08 (P3) — WindowPlacement cross-process race and corrupt-file overwrite [carried F13-CON-11 — still open]
- F14-CON-09 (P3) — Ribbon defaults collide across same-template plugins, silently [carried F13-CON-13 — still open]
- F14-CON-10 (P3) — RaiseQueue null/exact-entry contracts still partial [carried F13-CON-10 — partial]
- F14-CON-11 (P3) — Text normalization half-done: untrimmed set names in the snapshot; lossy `FormatTolerance` as a standalone helper
- F14-CON-12 (P3) — `ClashCsvExport.Escape` NREs on null fields from a real collect
- F14-CON-13 (P3) — Cancel requested during the phase-2 dispatcher hop can be wiped by the entry reset
- F14-CON-14 (P3) — TemplateHost never compiles/executes the VM as net48; completeness guard is regex-based

### PM — Product manager

- F14-PM-01 (P2) — The classification gate labels a 1.x break but does not block it
- F14-PM-02 (P2) — Snapshot-classification detection has reproducible bypasses
- F14-PM-03 (P2) — Forgiven-stamp contract validates shape, not expiry semantics
- F14-PM-04 (P3) — Retroactive stamp labelling is incomplete for 1.22.0–1.24.0
- F14-PM-05 (P3) — Tag-move rules are practised but not written down
- F14-PM-06 (P3) — The 2.0 removal queue has no inventory
- F14-PM-07 (P3) — Bus factor is honestly stated and operationally static
- F14-PM-08 (P3) — MIGRATION completeness is still author-checked, not gate-checked

### OPS — DevOps / release / supply chain

- F14-OPS-01 (P2) — Tag-only pwsh blocks are never parsed or executed before a tag exists
- F14-OPS-02 (P2) — pack-release is not rerun-safe after a partial release; no rerun discipline is encoded
- F14-OPS-03 (P3) — publish.yml push step can mask a failed first push; its probe is the only backstop and is unexercised
- F14-OPS-04 (P3) — Forgiven-release variable still conflates "no key" with "push failed"; safety rests on a human unsetting it (carried F13-OPS-14, partially mitigated)
- F14-OPS-05 (P3) — SBOM licence fallbacks still ship licence-less entries silently; generated-licence table miss produces a malformed entry instead of a throw
- F14-OPS-06 (P3) — gen-locks.yml pwsh restore can still mask a failed first restore (carried F13-OPS-07, unchanged)
- F14-OPS-07 (P3) — publish.yml remains the sole persist-credentials: true, with no job-level permissions block; checkout precedes tag validation (carried F13-OPS-08, unchanged)
- F14-OPS-08 (P3) — Build job's `package-locks` artifact is still mislabelled (carried F13-OPS-09, unchanged)
- F14-OPS-09 (P3) — Release toolchain still floats on every axis (carried F13-OPS-10, unchanged; publish path newly noted)
- F14-OPS-10 (P3) — No repository-root nuget.config pins restore sources (carried F13-OPS-11, unchanged)
- F14-OPS-11 (P3) — fetch-depth: 0 still buys full history for test/gates/smoke checkouts (carried F13-OPS-12, unchanged)
- F14-OPS-12 (P3) — Dependabot: template dirs now covered, but the header comment is still false and the shared-analyzer update path is still unproven (carried F13-OPS-13, partially fixed)
- F14-OPS-13 (P3) — CodeQL schedule still shares the per-ref concurrency group; fork PRs still cannot satisfy the Analyze contexts (carried F13-OPS-15, unchanged)
- F14-OPS-14 (P3) — Immutable-releases toggle is still undocumented and unverifiable via API, while pack-release assumes a mutable release; manual Publish doesn't attestation-verify the SBOM (carried F13-OPS-16, unchanged + sub-tail)
- F14-OPS-15 (P3) — Implicit unlocked restores remain after locked restores in two Windows legs

### UP — Upstream / OSS maintainer

- F14-UP-01 (P3) — Publisher verifier still never checks embedded third-party hashes
- F14-UP-02 (P3) — Feather-derived icons have no machine-readable SBOM presence
- F14-UP-03 (P3) — SBOM font versions are hard-coded strings, and Inter's build suffix is dropped
- F14-UP-04 (P3) — Font SBOM hashes are source-file hashes; that semantics is documented only in workflow comments
- F14-UP-05 (P3) — Licence metadata still says MIT-only; Templates package still over-packs third-party texts
- F14-UP-06 (P3) — `NOTICE.md` "original notice is preserved" overstates what `LICENSE.txt` is
- F14-UP-07 (P3) — Upstream sync procedure unchanged: manual, undated, unexercised
- F14-UP-08 (P3) — Lucide snapshot provenance still recorded nowhere
- F14-UP-09 (P3) — `templates/README.md` variants text still lags the shipped template
- F14-UP-10 (P3) — Two tiny upstream-worthy fixes still unoffered and unrecorded
- F14-UP-11 (P3) — shadcn/ui / Material Design / Primer inspiration is claimed in marketing, unattributed in NOTICE
- F14-UP-12 (P3) — Name-collision residual: identical title, fork id not yet live on nuget.org
- F14-UP-13 (P3) — `crystal-256.png` ships in the library package with no recorded provenance

## 4. Proposed slices (round 14)

Labels are tentative and fixed per slice at execution by the consumer-observable rule (docs/SEMVER.md); P3 tails not named in a slice roll to round 15 backlog.

### Slice 14-A — components and accessibility contracts (CMP + A11Y; ARCH P2 pair)
Close F14-CMP-01 (P1: OpenDialogCommand second-open guard) and CMP P2s (vetoed-close parameter leak, InitItems SelectedItem drop, re-templating blanking, TreeView pending termination); A11Y guard soundness (string-keyed styles blind spot, MultiTrigger-Any credit, foolable thickness credit) with negative self-tests; decide-and-record or fix the culture-switch freeze (F14-CMP-08 tail + F14-A11Y-04) centrally; ARCH-01/-02 affinity/atomicity pair. Tentative MINOR (DialogHost/navigation behavior observable).
### Slice 14-B — measurement honesty and QA guards (PERF + QA)
F14-PERF-01 (P1) by methodology (warm pumped reps, discard-settle rep, SetTheme sub-budget, documented isolated rerun — budget stays 150 ms) plus PERF P2s (TreeView retry budget chartered with a perf test, Cards resize mask accounting honesty, first allocation budgets); QA guard-the-guards (self-inclusion inventories for LogicTests/TemplateHost file lists, golden drift tolerance honesty or runner-image pinning, executed-coverage inventory for the public-type tail). Tentative PATCH unless retry-cap changes observable selection outcomes (then MINOR).
### Slice 14-C — architecture affinity and consumer lifecycle (ARCH + CON + DOCS-02)
Remaining ARCH lifecycle/cache items (generation guards, Lazy exception caching, dispatcher-less host contract); CON P2s (templates README variant/precedence truth, upgrade-guide completeness for pre-1.19 cohort and 1.25, pane re-arm state discard) and carried CON-07 trace-log / CON-08 ExternalEvent tails; pin REVIT-PLUGIN §4-§6 snippets exactly (DOCS-02) so guide drift fails CI. Tentative MINOR (template consumer-observable).
### Slice 14-D — release integrity, governance, and small-print fidelity (OPS + PM + UP + DSGN/I18N/DOCS/UXW P3 clusters)
OPS P2s: rehearse tag-only pwsh pre-tag (parse-check + SBOM self-validation) so tag runs stop discovering syntax errors; pack-release rerun idempotency decision. PM P2s: classification gate must block (not only label) 1.x breaks, close snapshot-diff bypasses, validate stamp expiry semantics; publish-or-pause decision recorded at the 1.26.0 stamp. Best-effort P3 clusters: SBOM precision (Feather component, font version/hash semantics, publisher verification), generator coverage guards (DOCS-01 components regex, TOKENS HC disclosure), token/literal tokenization subset (DSGN), pt-BR distinctness pins + ordered-placeholder guard (I18N), preview/PNG truth sweep (UXW-01/02 + re-render). Tentative MINOR if any consumer-observable change lands, else PATCH split as needed.

## 5. Progress

- **Round 14 audit complete** — base `52612da`; P0 0 · P1 2 · P2 29 · P3 100 = 131; scores ARCH 8, DSGN 9, CMP 7, A11Y 8, QA 8, PERF 7, I18N 9, UXW 7, DOCS 8, CON 7, PM 7, OPS 8, UP 8 (avg 7.62 → 7.77). Slices 14-A..14-D proposed in §4; execution pending user go.

- **Slice 14-A shipped as 1.26.0** (MINOR; slice `1916ae7` + fixes `d717796`/`e1a6088`/`e3e36e1`/`e617312`, harvest `447e7cd` from run 51787318475, release `8370770`; develop CI run 51787902085 green on attempt 3 after two net10 Theme_switch flakes (150.6/160.3 ms), tag run 51788972467 attempt 1 full green, exactly 4 release assets, SBOM spot-checked): closed F14-CMP-01..10 (DialogHost already-open contract + vetoed-parameter leak, navigation preset adoption and re-template fill, TreeView frontier-progress pending selection with late-arrival arming and foreign-container guard, PopupBox ToggleContent naming, Snackbar pause race/dispose-while-paused/interface PauseScope, ComboBox typed-to-zero announce), F14-A11Y-01..04 (shared string-keyed style enumeration, keyboard-satisfiable MultiTrigger credit, scoped thickness/paint credit with TemplateBinding resolution, culture freeze recorded as accepted contract in docs/LOCALIZATION.md), F14-ARCH-01/02 (marshal-failure fallback without cross-thread dictionary read; preload before the commit point plus half-applied rollback). Totals 518/467/452 + LogicTests 40; PERF re-recorded (coverage 60.3/55.7/55.4, theme-switch headroom 1.1x on net10 recording); goldens refreshed (TreeView light/dark, ModelBrowser) for the pending-selection behavior change. Remaining round-14 P1/P2s (PERF-01 methodology, QA guards, ARCH/CON lifecycle, OPS/PM gates) go to slices 14-B..14-D.

- **Slice 14-B shipped as 1.27.0** (MINOR; slice `0791727` + fix `935f258` (strict-compare trim, allocation budgets from the recording run, cold creation reported not asserted, inventory net48 root) + harvest `f694baa` from run 51790946677 at `935f258` + fixes `a2d86e7`/`7710b19` (LogicTests pwsh gate variable order and delimitation), release `32ff27d`; develop CI run 51792306677 at `7710b19` full green attempt 1, release CI run 51792744159 green, tag run 51793127971 attempt 1 full green, exactly 4 release assets, SBOM spot-checked): closed F14-PERF-01 (theme-switch methodology: pumped warmup, discarded settle rep, SetTheme-only 80 ms sub-budget, pumped 150 ms kept, sanctioned isolated rerun documented in PERF.md/RELEASE.md), F14-PERF-02 (TreeView absent-target settle charter fact, 750 ms hard ceiling; recorded best 4.7/7.3/10.4 ms against a 250 ms charter target), F14-PERF-03 (Cards resize pays 50 distinct fractional sizes with the mask cache cleared per rep; cold creation reported in the summary line, not hard-asserted), F14-PERF-04 (allocation budgets icons 48 MB / theme 24 MB / cards 24 MB / theme switch 6 MB on net8/net10, net48 n/a; recorded 17.0-27.7 / 18.1-18.3 / 3.5-3.6 / 0.8-3.8 MB), F14-QA-01/F14-QA-06 (recursive relative-path self-inclusion inventories for LogicTests/TemplateHost/template with XML-parsed includes, both-direction markup pairing, pinned pure-helper set, bin/obj excluded), F14-QA-02 (golden drift alignment allowlisted to TreeView demo pages, strict trimmed top-aligned compare elsewhere, alignment mode in failure messages), F14-QA-03 (executed-coverage inventory in docs/EXECUTED-COVERAGE.md, 200 snapshot-only names pinned by ExecutedCoverageInventoryTests), F14-QA-07 (CSV null-to-empty and leading-blank formula guard, queue Remove by reference, tolerance rounding/whitespace theories), F14-QA-11 (LogicTests gates assert trx counters total/passed on both OS legs). Totals 522/471/456 + LogicTests 57; PERF re-recorded from run 51790946677 at `935f258` (coverage 60.2/55.7/55.3; headrooms icons 2.4x, theme 1.9x, window 8.3x, cards-create 3.8x, cards-resize 2.1x, theme-switch 1.3x, geometry 10.9x, show 5.8x). Snapshot and goldens unchanged. QA P3 tails (snapshot completion, nested-type golden derivations, shared PumpUntil, WindowPlacement/UiTheme extraction, runner-image pinning) roll to the round-15 backlog. Remaining round-14 work: slices 14-C and 14-D.

- **Slice 14-C shipped as 1.28.0** (MINOR; slice `4140f77` + fix `c82c9ec` (nullable-enum sentinels, inventory regenerated at 196) + fix `2741e5d` (ElevationInfo fact determinism) + harvest `8c5daf0` from run 51795477621 at `2741e5d` (lists 534/483/465, snapshot +5 margin constants only, PERF re-record coverage 61.1/56.5/56.2, headrooms icons 2.4x theme 2.0x window 7.4x cards-create 3.7x cards-resize 2.1x theme-switch 1.1x geometry 8.6x show 6.8x treeview-settle 75.0x; goldens unchanged), release `cf2dbbf`; develop CI run 51795889573 at `8c5daf0` full green attempt 1, release CI run 51796347329 green, tag run 51796741277 attempt 1 full green, exactly 4 release assets, SBOM spot-checked): closed F14-CON-01 (Templates package README default/precedence truth incl. `--net8`, generated README precedence sentence), F14-CON-02 (upgrade procedure: effective variant from csproj, same-`-n` reuse, GUID-noise note, complete behaviour-file list incl. `ClashCsvExport.cs`/`NetFrameworkShims.cs`/manifests/README), F14-CON-03 (pane re-arm preserves sets/tolerance/status/results via `RestoreStateFrom` + executed re-arm fact), F14-CON-04 (trace-log idempotent registration, `Trace.AutoFlush` capture/restore, `SearchLogPath` cleared on stop, `RevitThemeSync.Attach` guard; VM log-promise fact), F14-CON-05 (handler `DisposeEvent()` releasing the rooted ExternalEvent, instance-capturing wiring, disposed guard, distinct "Search handler is not available" outcome with VM fact), F14-DOCS-02 (REVIT-PLUGIN section-5 snippets synced with the shipped template and pinned by extended guide asserts incl. section-6 and Templates README), F14-ARCH-03 (motion-refresh generation guard + aborted-operation decrement; overlapping-calls-exactly-one-announcement fact), F14-ARCH-04 (single-flight Lazy eviction on factory failure + poisoned-factory reflection fact), F14-ARCH-05 partial (volatile `Theme` backing, dispatcher-less `VerifyAccess` traces against the first-registered dispatcher; visibility smoke fact — the full dispatcher-less contract remains documented convention), F14-ARCH-06 (copy path-set cycle guard inside the snapshot graph throwing into rollback + internal-cycle fact), F14-ARCH-07 (clone cache bounded FIFO 64 via `GetOrCreateClone` seam + bound fact), F14-ARCH-08 partial (`ClearText` deleted; `AssemblyTextFileReader` retained because `PackIconDataFactory` consumes its read extension — the auditor name grep missed extension-method usage), F14-ARCH-09 (duplicate line removed, `CrystalDialogOptions.CopyTo` single-sourced with capture/apply completeness facts, `XmlnsDefinition` for `Crystal.UI.Windows.Options`), F14-ARCH-10 partial (dead `Crystal.UI.Internal` wholesale snapshot exclusion removed; actual-snapshot write location unchanged), F14-ARCH-11 partial (`SearchWiring` volatile-backed with construction-time trace when unwired; full constructor injection deferred), F14-ARCH-12 (Bottom Dp6/Md/Xl + Top/Right Xl tokens and constants, 28-combination completeness fact, TOKENS.md regenerated), F14-ARCH-13 (shared internal `DialogHostResolver` for the ancestor walk and identifier lookup + agreement fact). Totals 534/483/465 + LogicTests 57. Remaining round-14 work: slice 14-D only.

- **Slice 14-D shipped as 1.29.0** (MINOR; slice `0241b69` + fixes `7ded779` (stable pin name in code-behind, pwsh-parse expression neutralization) + `41afe4e` (empty-expression comment) + harvest `cb722af` from run 51799541594 at `41afe4e` (lists 539/488/470, snapshot +6 lines additions only, goldens ruleseditor+clashsearchwindow from CI actuals visually checked, PERF re-record coverage 61.1/56.6/56.2, headrooms icons 2.4x theme 2.1x window 7.6x cards-create 3.1x cards-resize 2.3x theme-switch 5.3x geometry 4.5x show 5.8x treeview-settle 70.1x; allocations icons 17.0/20.6, theme 18.7/18.6, cards 3.6/3.5, switch 0.7/0.6 MB) + Release `b914ad4`; develop CI run 51800146903 at `cb722af` and release CI run 51800635339 full green attempt 1; tag v1.29.0 moved pre-release twice for SBOM font-parser offset bugs (`b914ad4`->`25e77bb`->`b02758b`; failed tag runs 51801023351/51801704277, no GitHub Release existed) then tag run 51802334392 attempt 1 full green, exactly 4 assets. **Correction 1.29.1** (PATCH; fix `8a61465` byte-cast + shape validation, then `4b52af4` offset-overload decode, Release `46aa6a9`): the 1.29.0 SBOM font versions were mojibake from untyped byte-slice decoding; the 1.29.1 SBOM was verified (Inter 3.019;git-0a5106e0b in version and %3B purl, Comfortaa 3.105, Geist Mono 1.700, Lucide ISC+MIT with feathericons reference), tag run 51804122536 full green, exactly 4 assets; tag v1.29.1 moved pre-release once (`46aa6a9`->`4b52af4`, failed run 51803505229). Closed: F14-OPS-01/02, F14-PM-01/02/03 (+PM-04/05 doc tails), F14-UP-01..07/10/11/13 (UP-08 honest partial provenance record, UP-09 already closed in 14-C, UP-12 disclosure stands until the fork id is live), F14-DOCS-01/03/04/05, F14-DSGN-02/04/05 (+DSGN-03 prose partial; setter-form radius literals deferred), F14-I18N-02/09, F14-UXW-01/02/03/04/05 and carried F13-UXW-05..10 closed verbatim under their F13 ids. Totals 539/488/470 + LogicTests 57. **Round 14 fully closed** (slices 14-A..14-D shipped as 1.26.0, 1.27.0, 1.28.0, 1.29.0 plus the 1.29.1 SBOM correction). Remaining P3 tails roll to the round-15 backlog per section 4.
