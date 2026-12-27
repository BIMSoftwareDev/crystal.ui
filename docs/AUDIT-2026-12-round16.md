# Audit round 16 — 2026-12-25 (base `e32cb13`, post-1.31.0)

13 read-only auditor papers (`/tmp/audit16/F16-<ROLE>.md`), roles ARCH, DSGN, CMP,
A11Y, QA, PERF, I18N, UXW, DOCS, CON, PM, OPS, UP. Upstream drift re-verified live
by `git ls-remote`: HEAD/main still `db199fad3ea3`, zero drift.

## 1. Scores (round 15 → round 16)

| Role | r15 | r16 | Δ |
|---|---|---|---|
| ARCH | 7 | 7 | 0 |
| DSGN | 8 | 8 | 0 |
| CMP | 6 | 7 | +1 |
| A11Y | 7 | 7 | 0 |
| QA | 7 | 8 | +1 |
| PERF | 7 | 7 | 0 |
| I18N | 9 | 8 | −1 |
| UXW | 6 | 5 | −1 |
| DOCS | 8 | 7 | −1 |
| CON | 6 | 7 | +1 |
| PM | 7 | 6 | −1 |
| OPS | 8 | 7 | −1 |
| UP | 7 | 8 | +1 |
| **Average** | **7.15** | **7.08** | **−0.07** (93 → 92 points) |

Cause split (score honesty): no shipped-code regression was found. The −1 net point
is deeper auditing, not worse code: PM demonstrated four `--check` gaming paths in a
scratch copy (HEAD itself is compliant); UXW showed the 15-D "previews mirror live
XAML" claim was overstated (chrome titles, inverted/invented button states, a false
sample-README fidelity claim repeated in the 1.31.0 release note); DOCS/CON found
guide-snippet drift created by the 15-D constructor-injection change; I18N re-rated
the still-deferred template localization scaffold as P1 and found the `{x:Static}`
capture-time documentation still overclaims. OPS found by deeper probing that the
NuGet "live" confirmation compares the remote SHA-512 only to the remote bytes,
never to the attested local artifact. ARCH-01 (spinning PackIcon retained forever
by the static `ReducedMotionRefreshed` event) is a real pre-existing leak newly found.

## 2. Totals

**P0 0 · P1 19 · P2 55 · P3 61 = 135 findings.**

P1 list: F16-ARCH-01; F16-CMP-01, F16-CMP-02; F16-QA-01; F16-I18N-01, F16-I18N-02;
F16-UXW-01, F16-UXW-02, F16-UXW-03, F16-UXW-05; F16-DOCS-01, F16-DOCS-02;
F16-CON-01, F16-CON-02; F16-PM-01..04; F16-OPS-01.

## 3. Findings by role

### ARCH (7/10) — 1 P1 · 7 P2 · 6 P3

- F16-ARCH-01 (P1) — Spinning PackIcon is retained forever by the static `ReducedMotionRefreshed` event
- F16-ARCH-02 (P2) — `CrystalTheme` public setters mutate thread-affine state with no affinity guard
- F16-ARCH-03 (P2) — Elevation resolver reads `CrystalTheme`'s plain fields cross-thread
- F16-ARCH-04 (P2) — `SetTheme` is reentrant, and theme construction triggers a global switch mid-flight
- F16-ARCH-05 (P2) — Shared snapshot cache bound is per-thread, so the process bound is unbounded; eviction is not LRU
- F16-ARCH-06 (P2) — Three theme traversals recurse without a depth bound (process-fatal on deep graphs)
- F16-ARCH-07 (P2) — Template still sources its handler from a process-global static; startup handles are never cleared on shutdown
- F16-ARCH-08 (P2) — TreeView pending-retry hook can be rooted by external sources when a pending selection is abandoned
- F16-ARCH-09 (P3) — Weak subscription / target pruning happens only on the next successful switch or snapshot
- F16-ARCH-10 (P3) — `HintProxyFabric.RegisterBuilder` is an unbounded public registry and `Get` invokes user callbacks under the lock
- F16-ARCH-11 (P3) — HWND hook refcounts use an unlocked plain `Dictionary` shared across potential dispatchers
- F16-ARCH-12 (P3) — `CrystalThemeFallback.EnsureTheme` reads thread-affine resources before its affinity check
- F16-ARCH-13 (P3) — Template ViewModel hard-wires its scan service; injection is partial
- F16-ARCH-14 (P3) — Theme-change handler failures are swallowed without a trace (inconsistent with motion handlers)

### DSGN (8/10) — 0 P1 · 5 P2 · 6 P3

- F16-DSGN-01 (P2) — Space-separated Thickness literals evade the Margin/Padding token-equal guard (2 live sites)
- F16-DSGN-02 (P2) — All literal guards are spelling-bound regexes, not XML/value checks (latent bypass class)
- F16-DSGN-03 (P2) — IconSize tokenization is incomplete and its guard is file/property-scoped
- F16-DSGN-04 (P2) — Palette scales are hand-maintained files with key-parity only; no generator, no value/order guard
- F16-DSGN-05 (P2) — Contrast audit passes, but breadth is thinner than the headline (82 exemptions, Dark coverage not executed, HC structural only)
- F16-DSGN-06 (P3) — CornerRadius/KeyTime inventories pin per-file value counts, not sites
- F16-DSGN-07 (P3) — Literal `Duration` is uninventoried while `KeyTime` is pinned
- F16-DSGN-08 (P3) — Radius/Motion StaticResource freeze is advised against but not guarded
- F16-DSGN-09 (P3) — CrystalThemeKeys surface has no generated classification (internal vs code-generated vs consumer-reserved)
- F16-DSGN-10 (P3) — TOKENS generator asserts key presence, not value fidelity
- F16-DSGN-11 (P3) — HighContrast parity test filters out `Crystal.Brush.Palette.*`, weakening the one HC key gate

### CMP (7/10) — 2 P1 · 4 P2 · 6 P3

- F16-CMP-01 (P1) — Close-path raises and command executes are unguarded outside DrawerHost/DialogHost/SideNavigation
- F16-CMP-02 (P1) — CrystalWindow banner: throwing `configure` leaves the previous callback armed; throwing callbacks strand `IsBannerOpen`
- F16-CMP-03 (P2) — PopupBox: programmatic `IsPopupOpen=true` bypasses the no-`PART_Popup` peer gate and reports Opened/Expanded with no popup
- F16-CMP-04 (P2) — DialogHost refocus on template reapply (F15-CMP-17): still code-verified only, realized fact still owed
- F16-CMP-05 (P2) — TreeView pending selection: frontier fallback expands unrelated branches and leaves the tree expanded while armed
- F16-CMP-06 (P2) — SideNavigation: guarded raise/command, but the selection-application loop above them can still throw out of the DP callback
- F16-CMP-07 (P3) — PopupBox transition coalescing recurses without a bound on perpetual flip
- F16-CMP-08 (P3) — NavigationRail: retry bound is reset by any realized toggle; authored-clear after synthesized detection leaves the toggle unnamed
- F16-CMP-09 (P3) — DrawerHost: garbage dock parameters fall through unhandled; immediate re-sync can silently consume a pending Opened/Closed
- F16-CMP-10 (P3) — Focus-ring guards are predominantly static style inspection, presented near realized-focus language
- F16-CMP-11 (P3) — ComboBox empty state: announcement silently absent without `PART_EmptyState`; deferred text-restore races retyping
- F16-CMP-12 (P3) — DialogHost reentrant-close revert pushes `true` to TwoWay bindings mid-close; session-ended has two writers

### A11Y (7/10) — 0 P1 · 5 P2 · 5 P3

- F16-A11Y-01 (P2) — Manual Windows pass still never recorded; all announcement/legibility claims remain human-unverified
- F16-A11Y-02 (P2) — Snackbar announcement cycle is string-only, breaks external bindings, and double-hosts the live region
- F16-A11Y-03 (P2) — PopupBox exposes two interactive automation elements with independently-resolved names for one action
- F16-A11Y-04 (P2) — High Contrast: doc claims the test "pins the exact SystemColors mapping"; the test pins only SystemColors-only membership
- F16-A11Y-05 (P2) — Caption/pin keyboard reachability has no executed evidence; manual checklist pin wording contradicts shipped strings
- F16-A11Y-06 (P3) — DataGridColumnHeader: built guard still skips it as no-style while the text guard credits its focus cue; doc focus table omits it
- F16-A11Y-07 (P3) — Tokenized-thickness guards disagree: markup guard trusts the token name, built guard trusts a reflection hunt over a single-line regex parse
- F16-A11Y-08 (P3) — NavigationRail: an authored toggle name is marked "synthesized"; clearing it later leaves the toggle unnamed until an unrelated model change
- F16-A11Y-09 (P3) — `A11Y-FOCUS.md` inventory tables are incomplete against the guards/tests they describe
- F16-A11Y-10 (P3) — Banner root live region wraps the interactive close button and all content

### QA (8/10) — 1 P1 · 5 P2 · 4 P3

- F16-QA-01 (P1) — Name-referenced inventory universe is simple names of non-nested types: new types can escape the pin entirely
- F16-QA-02 (P2) — Golden drift allowance is bare-name ("treeview"), not folder-qualified; cropped/shifted bands are unexamined in the winning candidate
- F16-QA-03 (P2) — Stripper soundness: interpolation holes dropped whole; nested strings inside holes can leak string content as code
- F16-QA-04 (P2) — DirectionalMargin: 6 of 36 values unasserted; raw-text parse lets commented definitions count
- F16-QA-05 (P2) — TemplateHostCompleteness: ancestor ItemGroup/PropertyGroup Condition invisible; only first EnableDefaultItems checked
- F16-QA-06 (P2) — ThemeTokenParity regexes: StaticResource-only palette refs; x:Key-then-Color order coupling; inconsistent comment stripping
- F16-QA-07 (P3) — BaselineInventory pins are lengths over self-derived lists; whole inventory exists only on net8
- F16-QA-08 (P3) — PublicApi snapshot: gates job never asserts actual absence/agreement; BOM assert covers UTF-8 BOM only
- F16-QA-09 (P3) — EnglishOnlyTests allowlists extensions: future text shapes and extensionless files are invisible
- F16-QA-10 (P3) — CI harvest mechanics: Linux Logic gate counter parity lag; gates summary mislabels notExecuted as skipped

### PERF (7/10) — 0 P1 · 3 P2 · 5 P3

- F16-PERF-01 (P2) — TreeView table budget/headroom do not match the asserted budget, and the checker cannot see the row
- F16-PERF-02 (P2) — Checker silent-pass holes: unparsed ceiling divisor, substring-anywhere budget checks, unchecked alloc headrooms
- F16-PERF-03 (P2) — Theme-switch pumped leg: sanctioned-rerun protocol is unenforced and its baseline is a slow-pool artifact
- F16-PERF-04 (P3) — Show and "dispatcher-drained" wording still overclaim what is rendered/pumped
- F16-PERF-05 (P3) — Cold Card first-rep is unasserted and its "process-warm" label is unverifiable
- F16-PERF-06 (P3) — Allocation blind spots: HighContrast never probed, net48 always passes, single-shot probes
- F16-PERF-07 (P3) — PERF-10 coalescing deferral: still wholesale rebuild per notification, still unmeasured (deferral assessed acceptable)
- F16-PERF-08 (P3) — Residual checker/CI silent-pass corners

### I18N (8/10) — 2 P1 · 3 P2 · 2 P3

- F16-I18N-01 (P1) — Template still scaffolds an English-only pane/window; decision is documented, scaffold is still deferred
- F16-I18N-02 (P1) — `{x:Static}` capture-time docs still overclaim: "new controls always read the new culture" is unproven for already-materialized templates
- F16-I18N-03 (P2) — `CrystalStrings.Get` Debug.Fail only: Release still returns the key name to end users/screen readers
- F16-I18N-04 (P2) — Satellite-copy allowlist is legitimate for the invariant pattern, but structurally blind for that key class and never asserted minimal
- F16-I18N-05 (P2) — Five obsolete converters were culture-fixed; two obsolete public converters still ignore `culture`, and the invariant-parameter policy is undocumented
- F16-I18N-06 (P3) — pt/pt-BR divergence is real and pinned for the shipped cultures, but the pt-AO fallback pin only covers vocabulary identical in both variants
- F16-I18N-07 (P3) — Character-counter localization is digit-only and its test is tautological for the separator; format source and digit culture come from different providers

### UXW (5/10) — 4 P1 · 5 P2 · 1 P3

- F16-UXW-01 (P1) — Preview window chrome and headings are not the canonical live titles
- F16-UXW-02 (P1) — Disabled/enabled states are inverted, renamed or invented in previews and screenshots
- F16-UXW-03 (P1) — Previews invent controls and text that do not exist in the live windows
- F16-UXW-04 (P2) — Preview format regressions: dates, decimals, Due format, selected values
- F16-UXW-05 (P1) — Sample README button-state/fidelity claim is false, and the 1.31.0 release note repeats it
- F16-UXW-06 (P2) — README and gallery alt texts/captions only partially canonicalised
- F16-UXW-07 (P2) — Template pane: "simulated" disclosure is transient (Snackbar only), absent from the persistent Status line and inline results
- F16-UXW-08 (P2) — Severity *labels* are canonical, but the legend *sentence* exists in two phrasings and the composite drops it
- F16-UXW-09 (P2) — Composites previews paraphrase the demo views; delete affordance and ToolTips missing
- F16-UXW-10 (P3) — Snackbar/Status phrasing inconsistencies in the template; sample windows have no Snackbar feedback at all

### DOCS (7/10) — 2 P1 · 4 P2 · 5 P3

- F16-DOCS-01 (P1) — DockablePane recipe still teaches parameterless construction; 1.31 constructor injection omitted
- F16-DOCS-02 (P1) — Porting recipe references nonexistent `SearchWiring`; procedure framed as the 1.20 recipe
- F16-DOCS-03 (P2) — `Event` getter snippet is a pre-fix single-check version; fields and `DisposeEvent` omitted
- F16-DOCS-04 (P2) — Theme-sync and view-construction snippets omit the guards/wiring that make the shipped code correct
- F16-DOCS-05 (P2) — RELEASE.md publish-or-pause paragraph is stale at 1.31.0; waiver wording over-broad
- F16-DOCS-06 (P2) — MIGRATION walkthrough gate exists but its length bar is 40 chars; region parse truncates at the next `##`
- F16-DOCS-07 (P3) — SEMVER deprecation duration is unenforced; API checklist omits most release steps
- F16-DOCS-08 (P3) — PERF provenance cites the pre-release slice commit, Dark/HC numbers prose-only
- F16-DOCS-09 (P3) — EXECUTED-COVERAGE.md content is now honest; filename still mislabels
- F16-DOCS-10 (P3) — README parity holds in substance; no automated parity gate, two indexes to maintain
- F16-DOCS-11 (P3) — Snippet/index drift has no checker; docs tooling list already incomplete

### CON (7/10) — 2 P1 · 5 P2 · 7 P3

- F16-CON-01 (P1) — Guide §4 DockablePane snippets bypass the injected wiring
- F16-CON-02 (P1) — Locked-mode restore instructions reference a lock file nothing generates
- F16-CON-03 (P2) — Guide §5 handler snippet drops the inner disposed re-check
- F16-CON-04 (P2) — Guide §3 RevitThemeSync snippet omits the idempotence guard
- F16-CON-05 (P2) — Upgrading recipe names a `SearchWiring` type that no longer exists
- F16-CON-06 (P2) — Default `.addin` comment and README year list misdirect default-variant installs
- F16-CON-07 (P2) — Third-party license texts are claimed to ship in the wrong package
- F16-CON-08 (P3) — WindowPlacement atomicity does not cover writer–writer lost updates
- F16-CON-09 (P3) — CSV export snackbar calls are not closed-window guarded; "snapshot" is an alias
- F16-CON-10 (P3) — VM outcome-matrix and cancel-hop tests leave the seams unasserted
- F16-CON-11 (P3) — Injection is mutable after construction; "no process-global slot" overstates it
- F16-CON-12 (P3) — Startup is not atomic if pane registration throws
- F16-CON-13 (P3) — Combined-flag precedence is documented but never generated in CI
- F16-CON-14 (P3) — Re-arm copies stale progress for terminal (non-searching) states

### PM (6/10) — 4 P1 · 5 P2 · 1 P3

- F16-PM-01 (P1) — `--check` never enforces the single-step/train rule; a hand-edited version skip ships green
- F16-PM-02 (P1) — A forged `published` stamp resets the publish-or-pause counter; evidence is substring + digits only
- F16-PM-03 (P1) — Stamp/waiver expiry is never compared with today; a years-expired waiver passes
- F16-PM-04 (P1) — Bump level is never checked against the diff: a PATCH can carry new API (and a MAJOR can carry nothing)
- F16-PM-05 (P2) — `### Deprecated` needs only a heading (no names); undeprecating silently shrinks the 2.0 inventory
- F16-PM-06 (P2) — Classifier treats *any* dotted header-token gain as a pure interface addition — generic-constraint tightening passes clean
- F16-PM-07 (P2) — Errata substance is "named anywhere in the section", not "named under the errata heading"
- F16-PM-08 (P2) — Theme-key removal detection counts commented-out `x:Key`s; a removed key can be masked by a comment
- F16-PM-09 (P2) — PERF gh-verification is environment-gated: local `--check` and CI `--check` are different gates
- F16-PM-10 (P3) — `test_bump_version.py` pins only the classifier; the entire `check()` contract (where F16-PM-01…09 live) has zero unit coverage

### OPS (7/10) — 1 P1 · 4 P2 · 4 P3

- F16-OPS-01 (P1) — NuGet "live" confirmation is tautological: remote SHA-512 is compared only to remote bytes, never to the attested local artifact (`--skip-duplicate` identity gap)
- F16-OPS-02 (P2) — SBOM ships licence-less entries green: exact-version dependency with no `<license>` element falls through, and ranged dependencies are licence-less by design
- F16-OPS-03 (P2) — Templates SBOM graph silently omits any generated-project dependency beyond RevitAPI + System.Text.Json; licence lookup failure only warns
- F16-OPS-04 (P2) — Manual publish's embedded-third-party verification is vacuous if the SBOM contains zero `third-party/*` components
- F16-OPS-05 (P2) — Dependabot config: exact duplicate LogicTests entry, and stale claim that Directory.Build.props carries no package references (analyzer pin coverage missing)
- F16-OPS-06 (P3) — pwsh-parse gate never sees codeql.yml: "all three workflows" is stale, the fourth workflow's PowerShell blocks are unparse-checked
- F16-OPS-07 (P3) — pack-build's "credential-less" claim is overstated: a GITHUB_TOKEN is handed to the version-check step in the pack job
- F16-OPS-08 (P3) — `global.json` SDK pin is honoured only by manual publish; every CI job floats `8.0.x`/`10.0.x`
- F16-OPS-09 (P3) — CI's `committed-locks-audit` upload warns instead of failing when empty; test-results upload ignores empty results (gates still fail closed, artifacts still noisy)

### UP (8/10) — 0 P1 · 0 P2 · 9 P3

- F16-UP-01 (P3, carried from F15-UP-02) — NOTICE Lucide refresh procedure is still not executable end-to-end
- F16-UP-02 (P3, carried from F15-UP-04, partially closed) — Duplicate OFL font copies still outside the NOTICE table
- F16-UP-03 (P3, carried from F15-UP-03, partially closed) — SBOM metadata/component bom-ref duplication and one-TFM hash sampling remain
- F16-UP-04 (P3) — Feather-derived icons have no separate SBOM component, supplier or copyright
- F16-UP-05 (P3, carried from F15-UP-09) — `LICENSE.txt` placeholder-completion source still unrecorded
- F16-UP-06 (P3, carried from F15-UP-05) — NOTICE "original implementations" wording still overbroad against retained upstream files
- F16-UP-07 (P3, carried from F15-UP-06, partial) — Sync procedure lacks an explicit fetch; UPSTREAM.md has a stale orphan fragment and a duplicated credit sentence
- F16-UP-08 (P3, carried from F15-UP-08 / F14-UP-12) — Package Title/AssemblyTitle collision stands; fork id still unpublished
- F16-UP-09 (P3) — Icon-subset builds fail silently (blank glyphs), and `trim_icons.py --out` lacks an argument guard

Verified closed since round 15 (UP paper): F15-UP-01 dead verifier fixed
(publish.yml hashes the direct manifest `Icons.json`), Lucide copyright present in
the live v1.31.0 SBOM with a matching content hash, upstream PRs #3/#4 closed and
unmerged with none open, preview-Inter byte-copy row hash-verified.

## 4. Proposed slices

- **16-A (tentative MINOR) — components close-path hardening + realized facts.**
  F16-CMP-01 (guard raises/command executes on the remaining close paths with the
  Drawer/Dialog/SideNav isolation pattern), F16-CMP-02 (banner configure/callback
  fault isolation; `IsBannerOpen` cannot strand), F16-CMP-03 (programmatic
  `IsPopupOpen=true` honors the no-part gate), F16-CMP-04 (the still-owed realized
  DialogHost refocus fact, F15-CMP-17), F16-CMP-05, F16-CMP-06, F16-ARCH-01
  (spinning PackIcon unsubscribes from the static motion event), F16-A11Y-02
  (Snackbar announcement cycle must not break external bindings or double-host the
  live region), F16-A11Y-03 (one interactive automation element, one name).
  F16-CMP-07..12 and F16-A11Y-06..10 tails as they fit.
- **16-B (tentative PATCH) — measurement and QA honesty.**
  F16-QA-01 (inventory universe: full type names incl. nested, so new types cannot
  escape the pin), F16-QA-02 (folder-qualified treeview allowance; examine the
  cropped/shifted bands of the winning candidate), F16-QA-03 (stripper soundness
  for interpolation holes), F16-QA-04 (remaining 6 margin values; comment-stripped
  parse), F16-QA-05 (ancestor Condition visibility; every EnableDefaultItems),
  F16-QA-06 (ThemeTokenParity: DynamicResource palette refs, order independence,
  uniform comment stripping), F16-PERF-01 (TreeView row budget = asserted charter,
  checker sees the row), F16-PERF-02 (ceiling divisor parsed; anchored budget
  checks; alloc headrooms checked), F16-PERF-03 (theme-switch rerun protocol made
  auditable without raising budgets), F16-DSGN-01 (space-separated thickness
  normalization + 2 sites migrated), F16-DSGN-02 (spelling-bound guards labeled
  partial or upgraded to XML/value checks). QA-07..10 and PERF-04..08 tails.
  No threshold relief: budgets and floors stay.
- **16-C (tentative PATCH) — governance checker hardening + consumer docs truth.**
  F16-PM-01 (`--check` enforces the single-step/train rule against tags + csproj),
  F16-PM-02 (`published` stamp evidence verified, not substring-matched: gh run
  probe + nuget.org existence when the CI environment provides them),
  F16-PM-03 (stamp/waiver expiry compared with today), F16-PM-04 (bump level
  checked against the classified diff: PATCH carries no new public API, MAJOR
  carries a breaking diff), F16-PM-05 (Deprecated entry names required),
  F16-PM-06 (dotted-token gains legal only as interface additions on interfaces),
  F16-PM-07 (errata names must sit under the errata heading), F16-PM-08
  (comment-stripped theme-key diff), F16-PM-09 (local/CI gate parity documented
  and narrowed), F16-PM-10 (unit coverage for `check()` paths).
  Docs: F16-DOCS-01/02/03/04 + F16-CON-01/03/04/05 (guide snippets re-synced to
  the 1.31 injection: DockablePane construction, porting recipe without the deleted
  type, full `Event` getter, theme-sync guard), F16-CON-02 (locked-mode restore
  instructions aligned with what the template actually generates), F16-DOCS-05
  (RELEASE.md paragraph refreshed at #13/waiver), F16-CON-06, F16-CON-07,
  F16-I18N-02 (`{x:Static}` capture-time wording qualified), F16-DOCS-06 (MIGRATION
  region parse no longer truncates at the next `##`).
- **16-D (tentative MINOR if affinity fixes are consumer-observable, else PATCH) —
  affinity, supply chain, previews and small print.**
  F16-ARCH-02..08 (theme setter affinity contract, resolver field visibility,
  `SetTheme` reentrancy guard, process-wide snapshot bound, traversal depth bound,
  template startup/shutdown handle clearing, TreeView hook rooting) and
  F16-ARCH-09..14 tails. F16-OPS-01 (live confirmation binds the served SHA-512 to
  the attested local artifact), F16-OPS-02 (licence-less exact-version entries
  throw also when `<license>` is absent), F16-OPS-03 (Templates SBOM graph derived
  fully from the template pins; unmapped dependency throws), F16-OPS-04 (publish
  verification fails on zero third-party components), F16-OPS-05 (dependabot
  dedupe + stale comment), F16-OPS-06 (pwsh-parse covers codeql.yml — four
  workflows), F16-OPS-07/08/09. F16-DSGN-03 (Actionbar `LeadingIconSize`
  token-equal site + wider guard), F16-DSGN-04 (palette value guard),
  F16-DSGN-05 (contrast breadth honesty), F16-I18N-03/04/05, F16-I18N-01 (template
  localization scaffold is an owner decision: ship a minimal scaffold or reaffirm
  the deferral with a dated review).
  F16-UXW-01/02/03/05 (previews and screenshots re-mirrored: canonical chrome
  titles, true button states, no invented controls; sample README fidelity claim
  corrected, with an errata note for the 1.31.0 release note), F16-UXW-04/06/07/08/09/10.
  F16-UP-01..09 P3 tail (NOTICE refresh executable end-to-end, OFL copies listed,
  LICENSE.txt source recorded, icon-subset silent failures traced).

External residuals carry forward unchanged: `NUGET_API_KEY` still absent (the
1.32.0 train needs publish, a renewed waiver, or PATCH-only — F16-PM-03 now also
asks the checker to compare expiry with today), the manual Windows accessibility
pass remains unrecorded (F16-A11Y-01), packages remain unsigned (accepted,
documented in SECURITY.md).

## 5. Ship log

- **Slice 16-A shipped as 1.32.0** (MINOR; slice `048459f` + fixes `f1a91e7`/`ff1f9de`/`6f33374` + harvest `c3968b0` from run 52078104645 at `6f33374` (lists 608/557/534 from UnitTestResult testNames, snapshot +1 `PopupBoxAutomationPeer.GetNameCore` only, goldens `treeview` Light+Dark from CI actuals visually sanity-checked (frontier-restored state, 1653px vs 1781px), PERF re-record coverage 63.1/59.1/58.7, headrooms icons 2.6x theme 2.7x window 5.1x cards-create 4.4x cards-resize 2.5x theme-switch 1.5x geometry 5.8x show 6.5x treeview-settle 30.7x) + Release `5be6615`; harvest CI run 52078603231 green attempt 1, release CI run 52078958080 green attempt 1, tag run 52079317283 attempt 1 FULL GREEN incl. pack/release/publish, exactly 4 assets, SBOM verified clean (Lucide copyright present)). Closed: F16-CMP-01..06, F16-ARCH-01, F16-A11Y-02, F16-A11Y-03. Notes: close-path fault isolation completed on Tag/Banner/TabAssist/DialogHostControlBase/Snackbar with per-control semantics (Tag throwing command counts as not executed; TabAssist decides by actual removal; Banner/Snackbar/DialogHostControlBase proceed after tracing); CrystalWindow banner completion is complete-then-configure and guarded at all three sites; PopupBox DP open without PART_Popup traces and reverts (transition-state guard, no phantom Closed) and the peer forwards the toggle resolved name via the new GetNameCore (snapshot +1); TreeView frontier exhaustion restores the expansion snapshot while staying armed, gated by a frontier-exhausted flag cleared only by collection changes (generator status events deliberately do not clear it — that loop cost ~330ms of settle churn on slow legs before the fix; snapshot restore skips no-op writes); SideNavigation per-item setter isolation plus traced restore fallback; spinning PackIcon attaches the static motion event only while loaded; Snackbar cycle uses SetCurrentValue (bindings survive; string-only documented) and the toast-host duplicate Polite region is removed; DialogHost refocus fact closes the F15-CMP-17 residual. CI lesson: on net48 the trx UnitTest/@name collapses the BooleanToVisibility theory to one entry while UnitTestResult/@testName stays parameterized (534) — harvest lists must come from result testNames, as the gates step reads them. Totals 608/557/534 + LogicTests 66. Forgiven stamp #14 for 1.32.0 under a renewed dated waiver (granted 2026-12-25, until 1.33.0); NUGET_API_KEY still absent.
- **Slice 16-B shipped as 1.33.0** (MINOR; slice `8aa65e3` + fix `c02e8bf` (Window margin token, generated-helper exclusion, HC shadow resources) + harvest `add63aa` from run 52081491886 at `c02e8bf` (lists 613/562/539 from UnitTestResult testNames, snapshot +2 padding consts only, no golden changes, PERF re-record coverage 63.1/59.1/58.7) + Release `f598c43`; release CI run 52082235507 green attempt 1, tag run 52082598535 attempt 1 FULL GREEN incl. pack/release/publish (forgiven path), exactly 4 assets, SBOM verified clean incl. Lucide copyright, Templates graph 8 library-first): closed **F16-QA-01..06, F16-PERF-01..03, F16-DSGN-01, F16-DSGN-02**. Contracts now in force: name-reference inventory universe is every exported type including nested (287 exported, 21 nested, 211 snapshot-only, zero collision groups pinned; XamlGeneratedNamespace excluded as compiler-generated); golden drift allowlist is folder-qualified (`views/treeview`, `views-dark/treeview`) and the trailing-crop candidate is removed so bottom-band pixels are examined at shift 0 and every shift; the comment/string stripper tracks interpolation holes (nested strings/chars/comments/brace depth) with unbounded char literals; the margin matrix asserts all 36 `Crystal.Margin.*` values on comment-stripped text with duplicate-key failure; TemplateHost guards reject ancestor-Conditioned includes and require exactly one unconditional `EnableDefaultItems=false`; theme color maps are XML-parsed (Static+Dynamic palette refs, order-agnostic, duplicate-checked, DropShadowEffect resources asserted by Color); thickness normalization splits on commas and whitespace with numeric canonicalization; `Crystal.Padding.TextBox`/`TextBox.Textarea` tokens replace the space-form setters (Window logo margin tokenized to `Crystal.Margin.Right.Sm`); Margin/Padding/BorderThickness/Motion guards walk parsed XML; `TreeViewCharterMs`=250 is the quoted PERF budget (750 ms rerun ceiling); bump checker anchors PERF budgets/headrooms to their rows and parses the window divisor from the test; theme-switch summaries record pumped max-of-reps and a sanctioned rerun requires SetTheme-only at or under 40 ms both directions. Forgiven stamp #15 + waiver until 1.34.0.
- **Slice 16-C shipped as 1.33.1** (PATCH; slice `eab622e`, CI run 52084108289 green attempt 1, no harvest - totals unchanged 613/562/539, LogicTests 66, snapshot identical, PERF inputs untouched so the recorded table stands; Release `f7dd209`, release CI run 52084490525 green attempt 1, tag run 52084819557 attempt 1 FULL GREEN incl. pack/release/publish (forgiven path), exactly 4 assets, SBOM verified clean incl. Lucide copyright): closed **F16-PM-01..10, F16-DOCS-01/02/03/04/05/06, F16-CON-01/02/03/04/05/06/07, F16-I18N-02**. Contracts now in force: `--check` enforces the single step from the previous tag/section and requires stamps for every train 1.19.0..current enumerated, not tag-derived (F16-PM-01); `published` stamps are probed - publish-workflow run bound to the train tag's peeled commit plus live nuget.org flat-container 200 - fail-closed unless `CRYSTAL_ALLOW_UNVERIFIED_PUBLISHED_STAMP=1` (F16-PM-02); current-train stamp/waiver date expiries must be >= today, historical trains exempt as ledger (F16-PM-03); a PATCH with snapshot/theme-key additions fails and a MAJOR with no breaking/inventory substance fails, classifier reporting `additions` (F16-PM-04); newly deprecated members must be named under `### Deprecated`, inventory lifts without removal must be named under Deprecated/Changed, classifier reporting `deprecated_names` (F16-PM-05); dotted header gains are legal only in the implements segment - base/where/kind gains break, headers segment-parsed (F16-PM-06); errata substance must sit under the errata/Breaking subsection with HTML comments stripped (F16-PM-07); theme-key diffs are comment-stripped and skip `{x:Static}` values explicitly (F16-PM-08); PERF run verification defaults on when gh exists, local skips are loud named waivers (`CRYSTAL_SKIP_PERF_VERIFY=1`), CI without gh fails (F16-PM-09); the `check()` helper/classifier contract is pinned by 41 unit tests in tools/test_bump_version.py (F16-PM-10). MIGRATION walkthrough region ends at equal-or-higher headings, stray subsections and prose-before-first-bullet fail, current bullet floor 120 chars (F16-DOCS-06). Guide re-synced: injected-construction provider/view/registration snippets, Event getter disposed double-check + `DisposeEvent`, RevitThemeSync `_attached` guard, upgrading recipe without `SearchWiring` (1.28/1.29/1.31 seams named), `RestorePackagesWithLockFile` enabling step in guide + template README, template README 2026 year and license-in-library-package correction, year-generic default .addin comment, RELEASE waivers singularized with the publish-or-pause paragraph at stamp #15, LOCALIZATION `{x:Static}` capture-time qualification for cached templates; RevitPluginGuideTests pins added inside the existing fact (LogicTests count unchanged at 66). Stamp #15 rides the 1.33 train until 1.34.0.
- **Slice 16-D shipped as 1.34.0** (MINOR; slice `a1ee10c` + harvest `7081b7a` from run 52087980961 (snapshot +`HintProxyFabric.UnregisterBuilder` +3 `CrystalThemeKeys.Sizes` icon consts, lists/counters 622/571/548, two goldens refreshed for the legend-text change, palette/VM/inventory drift fixes, TOKENS/COMPONENTS regenerated) + PERF re-record `420e46c` from harvest run 52088619922 at `7081b7a` (coverage 63.3/59.3/58.7) + Release `c80352f` (CI run 52089726207 green attempt 1) + SBOM tag-run fix `baab71b` (SelectNodes derivation expanding `$(RevitApiVersion)`; first tag run 52090212827 failed at SBOM with empty generated ids, no release was created, so tag `v1.34.0` was moved from `c80352f` to `baab71b` and `main` fast-forwarded again; second tag run 52091262358 green attempt 1 incl. pack/release/publish forgiven path, exactly 4 assets, SBOM verified: metadata bom-ref `root-component` distinct, Lucide copyright/supplier present, Templates dependsOn 8 derived entries library-first) — F16-ARCH-02..14 (dispatcher-captured affinity with throwing setters, atomic applied-state snapshot, nested SetTheme coalescing, process-wide LRU shared-dictionary cache with depth bound, HintProxy outside-lock dedup/cap/`UnregisterBuilder`, fallback/threading/close-path hardening), F16-I18N-01 (deferral reaffirmed dated 2026-12-27, no scaffold)/03 (`CrystalStrings.Get` throws)/04 (allowlist-fact necessity)/05 (binding-culture converters), F16-DSGN-03/04/05 (icon-size tokens Xxs/Lg/Xl, palette monotonicity enforced, contrast audit covers Dark with headroom warnings), F16-UP-01/03/08/09 (honest Lucide procedure, all-TFM embedded-hash verification, distinct metadata bom-ref, missing-icon warning), F16-OPS-01..08 (local-artifact hash binding, exact-version resolution, fail-closed licences, csproj-derived template graph, exact-set SBOM asserts, dependabot dedup, credential-comment correction, pwsh-parse pin 40 incl. codeql.yml and global.json-pinned pack-build/codeql), F16-UXW-01..04/07/10 (preview/composite/screenshot/README fidelity, instance template handler, first-sentence Status strings). Stamp #16 rides the 1.34 train until 1.35.0 (`Waiver for 1.34.0`). Round 16 fully shipped (16-A..16-D).
