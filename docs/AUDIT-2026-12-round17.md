# Audit round 17 — 2026-12-27 (base `57795f0`, post-1.34.0)

13 read-only auditor papers (`/tmp/audit17/F17-<ROLE>.md`), roles ARCH, DSGN, CMP,
A11Y, QA, PERF, I18N, UXW, DOCS, CON, PM, OPS, UP. Upstream drift re-verified live
by `git ls-remote`: HEAD/main still `db199fad3ea3`, zero drift.

## 1. Scores (round 16 → round 17)

| Role | r16 | r17 | Δ |
|---|---|---|---|
| ARCH | 7 | 8 | +1 |
| DSGN | 8 | 8 | 0 |
| CMP | 7 | 6 | −1 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 8 | 0 |
| PERF | 7 | 7 | 0 |
| I18N | 8 | 6 | −2 |
| UXW | 5 | 7 | +2 |
| DOCS | 7 | 7 | 0 |
| CON | 7 | 6 | −1 |
| PM | 6 | 7 | +1 |
| OPS | 7 | 7 | 0 |
| UP | 8 | 8 | 0 |
| **Average** | **7.08** | **7.08** | **0.00** (92 → 92 points) |

Cause split (score honesty): the flat average is churn, not stagnation. Three
round-16 closures regressed or were incomplete and are this round's P1/P2 core:
F17-CMP-01 (the 16-A PopupBox no-part gate also fires before the template is
applied, reverting a legitimate bound `IsPopupOpen=true`), F17-I18N-01/02 (the
16-D converter-culture fix parses the XAML `ConverterParameter` with the binding
culture and never delivers the documented decimal-separator behaviour), and
F17-OPS-01 (the 16-D local-artifact hash binding in `publish.yml` is dead code
inside the mismatch branch, so manual publish — the only path that can publish —
still certifies nuget.org liveness tautologically, while the changelog announces
the fix as shipped). Offsetting gains are verified closures: UXW +2 (the 16-D
preview/screenshot fixes genuinely landed; deductions moved to the rendered layer
a reader meets first), PM +1 (the 16-C `--check` gates were re-verified firing at
HEAD by scratch-copy experiments), ARCH +1 (all 14 round-16 items verified closed
in code; the one residual P2 lives in the new coalescing). CON −1 for a guide that
never mentions `CrystalDialogs.DefaultOwnerHandle` (ownerless dialogs for
hand-written plugins) and the template's own CS0420 warning. No P0; no shipped
release pipeline breakage — the defects are narrow, but three of them are
round-16 fixes that did not survive contact with their own edge cases.

## 2. Totals

**P0 0 · P1 4 · P2 19 · P3 29 = 52 findings.**

P1 list: F17-CMP-01; F17-OPS-01; F17-PM-01; F17-UXW-01.

## 3. Findings by role

### ARCH (8/10) — 0 P1 · 1 P2 · 3 P3

- F17-ARCH-01 (P2) — A theme registered while a switch is applying keeps the outgoing variant, and the coalesced follow-up is dropped
- F17-ARCH-02 (P3) — The accordion static map still grows on group names that are never touched again; round 15's "must not accumulate empty keys" is only partly enforced
- F17-ARCH-03 (P3) — The theme-switch coalescing loop has no settle bound, and its pending slot is unsynchronized state
- F17-ARCH-04 (P3) — `docs/PERF.md` still describes the pre-round-16 per-thread snapshot cache

### DSGN (8/10) — 0 P1 · 1 P2 · 2 P3

- F17-DSGN-01 (P2) — Widened icon-size guard misses PackIcon's glyph `Size` ladder: 5 live literals exactly equal `Crystal.Icon.Size.*`; a token change desyncs container triggers from `Crystal.PackIcon.Lg` etc.
- F17-DSGN-02 (P3) — The icon-size guard added in 16-D is a text regex again (Property-before-Value order, blind to `<Setter.Value>` and to `16.0` vs `16`), where the 16-B sibling guards walk parsed XML
- F17-DSGN-03 (P3) — `Crystal.Spacing.*` has no liveness guard and all six keys have zero template consumers, while the Metrics comment names only Lg/Xxl as consumer/demo steps

### CMP (6/10) — 1 P1 · 2 P2 · 2 P3

- F17-CMP-01 (P1) — PopupBox: the F16-CMP-03 no-part gate also fires before the template is applied, reverting a legitimate initial/bound `IsPopupOpen=true` and pushing `false` back through the TwoWay-default DP
- F17-CMP-02 (P2) — TreeView pending selection: the frontier-exhaustion latch clears only on CollectionChanged, so a target arriving via a replaced ItemsSource can never expand again
- F17-CMP-03 (P2) — Round-16 fault isolation stopped at five controls: Actionbar `Dismiss` (CloseCommand execute + Dismissed/DismissedEvent, `IsOpen` left true) and Tag click/selection raises, Snackbar state raises remain unguarded
- F17-CMP-04 (P3) — PopupBox: F16-CMP-03 enforced only on the DP set; a template reapply dropping PART_Popup while open leaves `IsPopupOpen` true; peer `Expand()` conflates "not applied yet" with "no part"
- F17-CMP-05 (P3) — CrystalWindow: complete-then-configure completes the previous banner's `OnClosed` when `configure` throws, while that banner stays displayed

### A11Y (7/10) — 0 P1 · 1 P2 · 2 P3

- F17-A11Y-01 (P2) — Caption/pin keyboard reachability still has no executed evidence (carried from F16-A11Y-05): the chrome buttons rely on WPF defaults and `CrystalWindowHeaderTests` asserts no focusability/tab-stop/keyboard property
- F17-A11Y-02 (P3) — High-Contrast doc claim still overstates the pin: "pins the exact `SystemColors` mapping" vs membership plus four exact mappings (carried from F16-A11Y-04)
- F17-A11Y-03 (P3) — Banner live region wraps the interactive close button and all content (`PART_Root` Polite) (carried from F16-A11Y-10)

### QA (8/10) — 0 P1 · 0 P2 · 2 P3

- F17-QA-01 (P3) — EnglishOnlyTests extension allowlist still leaves extensionless and new-shape text files invisible (carried from F16-QA-09)
- F17-QA-02 (P3) — Gates summary still mislabels `notExecuted` as `skipped=` in ci.yml (carried from F16-QA-10, second half)

### PERF (7/10) — 0 P1 · 1 P2 · 4 P3

- F17-PERF-01 (P2) — `RefreshMotionDurations()` re-mutates five root-dictionary keys on every theme switch, and before the "nothing changed" check
- F17-PERF-02 (P3) — 16-D put a global lock plus an array allocation on every hint-proxy lookup
- F17-PERF-03 (P3) — The new allocation-row checker cannot see the "Theme build Dark" row; 750 ms rerun-ceiling const bound to nothing
- F17-PERF-04 (P3) — The geometry re-parse measurement fails in a documented trimmed-icon build, contradicting PERF.md (no `IsIconSubset` guard)
- F17-PERF-05 (P3) — The TreeView settle measurement passes vacuously when no layout pass happens

### I18N (6/10) — 0 P1 · 3 P2 · 1 P3

- F17-I18N-01 (P2) — 16-D converter fix also parses the XAML `ConverterParameter` with the binding culture: `"0.5"` → 5 or throws in comma-decimal cultures; no test covers either converter
- F17-I18N-02 (P2) — "bound numeric string keeps the user's decimal separator" is not delivered: WPF converter culture is the element `Language` (default en-US); library and the documented recipe never set it
- F17-I18N-03 (P2) — Documented "Adding another language" recipe is stale against the copy-guard: following it leaves `Satellites_do_not_copy_the_neutral_english_text` red
- F17-I18N-04 (P3) — Translation defects: pl `Window.UnpinToolTip` "wierzcha"→"wierzchu"; ja README round-13 average 6.77 vs 7.62 + two mojibake tokens; English "and" in 7 translated READMEs

### UXW (7/10) — 1 P1 · 5 P2 · 2 P3

- F17-UXW-01 (P1) — README's first screenshot (`docs/1.png`) still shows the upstream identity — `dotnet add package Crystal.UI`, `github.com/andreev777/Crystal.UI`, "NET Framework 4.8 & NET 8" vs the current `BIMSoftwareDev.Crystal.UI` / `BIMSoftwareDev/crystal.ui` / .NET 10
- F17-UXW-02 (P2) — Five of six README demo screenshots no longer match the demo at HEAD (only `docs/3.png` is byte-identical to its golden)
- F17-UXW-03 (P2) — Previews/screenshots still draw chrome the live windows lack — theme-switch swatch in 01/04, settings gear in 02/03
- F17-UXW-04 (P2) — Results preview colours the Severity column and adds an eighth row-chevron column the live 7-column DataGrid does not have
- F17-UXW-05 (P2) — Rules preview lower-cases run-history tags ("12 critical" vs live `12 Critical`), invents a day avatar, and inverts the live header/tabs/banner order
- F17-UXW-06 (P2) — Sample README's round-16-rewritten fidelity sentence is again partly untrue (claims a one-to-one mirror despite UXW-03/04/05/07)
- F17-UXW-07 (P3) — Detail preview restructures the A/B pair cards, adds an arrow divider, and draws a 3-D schematic instead of the live flat Canvas
- F17-UXW-08 (P3) — Demo Input hint clipped mid-word in the render (`InputView.xaml:330`, visible in `views/input.png` and `docs/4.png`)

### DOCS (7/10) — 0 P1 · 0 P2 · 1 P3

- F17-DOCS-01 (P3) — Docs index misses the round-16 report (the only unlinked root doc of 30); the two doc indexes remain ungated (carried root F16-DOCS-10/11)

### CON (6/10) — 0 P1 · 1 P2 · 6 P3

- F17-CON-01 (P2) — Guide never mentions `CrystalDialogs.DefaultOwnerHandle`, so a hand-written Revit plugin gets ownerless modal dialogs
- F17-CON-02 (P3) — Three contradictory numbers for the cost of one `CrystalTheme`; the guide's figure contradicts the PERF table it points at
- F17-CON-03 (P3) — net48 copy list in the template README omits `System.Numerics.Vectors.dll`; CI's required-list mirrors the README, not the output
- F17-CON-04 (P3) — Porting recipe stops at 1.31.0; "release notes name the files each version touches" fails for 1.34.0
- F17-CON-05 (P3) — Busy-state paragraph attributes phase-2 completion to the handler's dispatcher; the view model marshals completion itself
- F17-CON-06 (P3) — Guide §1 leaves the unpublished library package and the `LocalFeed` step to other files
- F17-CON-07 (P3) — The generated project ships a compiler warning of its own: CS0420 on `Volatile.Write(ref _disposed, true)` in every variant and in the PackageReference path

### PM (7/10) — 1 P1 · 2 P2 · 3 P3

- F17-PM-01 (P1) — `### Breaking (errata)` waives every kind of 1.x break, not just the XAML-key exception `docs/SEMVER.md` grants
- F17-PM-02 (P2) — The bump-level gate cannot see theme token *value* changes, so a rendered recolour ships as a PATCH
- F17-PM-03 (P2) — F16-PM-10 is only half closed: the 41 tests pin helpers, but nothing executes `check()` or the stamp/waiver ledger
- F17-PM-04 (P3) — An undated `## [X.Y.Z]` section disables both the human-summary requirement and the pending-notes gate in `--check`
- F17-PM-05 (P3) — The 1.34.0 tag move is recorded in the round report but not in the version's CHANGELOG entry, which `docs/RELEASE.md` requires in both places
- F17-PM-06 (P3) — The deprecation floor ("keep it for at least two MINOR releases") is not checkable by anything built

### OPS (7/10) — 1 P1 · 2 P2 · 0 P3

- F17-OPS-01 (P1) — Round-16's local-artifact hash binding in `publish.yml` is dead code inside the mismatch branch; manual publish — the only path that can publish — still certifies nuget.org liveness tautologically, while CHANGELOG and the 1.34.0 release notes announce the fix as shipped
- F17-OPS-02 (P2) — SBOM template-graph derivation fails open: `GetAttribute('Version')` → `''` yields `pkg:nuget/<id>@`, and a missing/renamed `<RevitApiVersion>` silently drops both RevitAPI pairs ×3 with no throw
- F17-OPS-03 (P2) — No gate parses the 10 bash run blocks or `publish.yml`'s inline Python verifier; `publish.yml` has never been dispatched, so its correctness rests on reading alone

### UP (8/10) — 0 P1 · 0 P2 · 1 P3

- F17-UP-01 (P3) — Duplicate OFL font copies still sit outside the NOTICE table (3 duplicated md5 contents among 7 committed font files; carried from F16-UP-02)

## 4. Proposed slices

- 17-A tentative MINOR (consumer-observable behaviour): CMP-01 (PopupBox gate must not revert an initial/bound open before the template applies), CMP-02 (TreeView latch must clear on ItemsSource replacement, not only CollectionChanged), CMP-03 (complete fault isolation: Actionbar Dismiss, Tag raises, Snackbar state raises), CMP-04/05, ARCH-01 (mid-switch theme registration joins the coalesced follow-up), ARCH-03 (coalescing settle bound + synchronized pending slot), I18N-01 (parse `ConverterParameter` invariantly; add converter tests), I18N-02 (deliver the documented culture behaviour or reword the claim), PM-01 (errata waiver scoped to the XAML-key exception), PM-02 (theme token *value* changes count at bump level). NOTE: the 1.35.0 train must publish, carry a new dated waiver (stamp #17), or be PATCH-only — publish-or-pause resolves before this slice can ship as MINOR.
- 17-B tentative PATCH (publish/SBOM integrity + template warning): OPS-01 (bind the confirm step to the attested local artifact on the live publish path), OPS-02 (SBOM derivation floors: throw on empty version and on missing `RevitApiVersion`), OPS-03 (parse the bash run blocks and the inline Python verifier in the gates job), CON-07 (CS0420-free `_disposed` pattern in the template), PM-03 (execute `check()` and the stamp/waiver ledger in the checker unit tests), PM-04/05/06 (undated-section gates, tag-move changelog record, deprecation-floor checkability).
- 17-C tentative PATCH (rendered fidelity + docs): UXW-01..08 (regenerate `docs/1..6.png` from current goldens with the fork identity; strip invented preview chrome, severity colouring, chevron column and avatar; correct the sample README fidelity sentence; unclip the Input hint), DOCS-01 (link the round-16 report in the docs index + index-coverage assert), I18N-03 (add-a-language recipe aligned with the copy-guard), I18N-04 (translation defects), CON-02/03/04/05/06 (cost numbers, net48 copy list, porting recipe currency, busy-state attribution, §1 package/LocalFeed completeness).
- 17-D tentative PATCH (guards, measurement, polish): DSGN-01/02/03 (PackIcon glyph ladder onto icon-size tokens, XML-walk icon-size guard, `Crystal.Spacing.*` liveness), PERF-01..05 (check-first motion refresh, HintProxyFabric lookup allocation, alloc-row checker sees the Dark row, trimmed-icon measurement guard, TreeView settle non-vacuity), QA-01/02 (extensionless English scan, `notExecuted` summary label), A11Y-01/02/03 (caption/pin keyboard realized fact, HC doc wording, Banner live-region scope), ARCH-02/04 (accordion map bound, PERF.md snapshot-cache prose), CON-01 (`CrystalDialogs.DefaultOwnerHandle` in the guide), UP-01 (NOTICE font-copy rows).

## 5. Ship log

- **17-A shipped as 1.35.0 (MINOR)** — closes F17-CMP-01..05, F17-ARCH-01/03, F17-I18N-01/02, F17-PM-01/02. Behaviour hardening with no public API change (snapshot unchanged): PopupBox known-missing-part discriminator, TreeViewAssist ItemsSource-replacement fresh pass, Actionbar/Tag/Snackbar close-path fault isolation, CrystalWindow banner configure ordering, ThemeManager mid-switch registration repair with bounded settle, invariant converter parameters, errata/theme-value checker scope (classifier tests 46). Harvest `e277349` (lists 634/583/560, LogicTests 66; three net8 goldens refreshed), PERF re-recorded `1b5ff0e` from run 52132080169 (coverage 63.7/59.7/59.3), release `461bd9f`, develop CI run 52133102211 green attempt 1. First tag run 52133451424 at `461bd9f`: attempt 1 net8 theme-switch flake (SetTheme-only 77.3/84.3 ms vs 80 ms sub-budget; pumped minima 126.6/130.4 ms), sanctioned full rerun attempt 2 passed all tests then Pack failed — SBOM generated `Nice3point.Revit.Api.RevitAPI` nuspec licence type `file` was unmappable when the nuspec happened to be present in the pack cache (pinned MIT is correct: the bundled LICENSE.md is MIT). No GitHub Release existed for the tag, so tag `v1.35.0` was moved `461bd9f` -> `0d1ff9d` (SBOM file-licence fix through the pinned table) and main fast-forwarded; develop fix run 52134671585 attempt 1 hit the same theme-switch flake (pumped Light->Dark 151.7 ms, SetTheme-only 79.1/79.0 ms) and passed on the sanctioned full rerun (attempt 2). Final tag run 52135481167 green attempt 1 FULL (pack/release/publish-forgiven): exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors`, Templates dependsOn 8 library-first with Nice3point MIT entries). Stamp #17 + `Waiver for 1.35.0` (until 1.36.0).
- **17-B shipped as 1.35.1 (PATCH)** — closes F17-OPS-01/02/03, F17-CON-07, F17-PM-03/04/05/06. Publish confirm binds the local artifact SHA-512 on every run (dead mismatch-branch binding fixed; stubbed-curl replay: empty artifacts exits 1, matching copy exits 0); SBOM template derivation fails closed on resolved-version shape and a count floor; all workflow bash blocks are syntax-gated (`bash -n`, pin 11; pwsh pin 41) and the publish verifier moved to `tools/verify_release_assets.py` with 5 offline tests; template `CS0420` fixed (`_disposed` via Volatile only, guide synced, generated build clean); `check()` executed end-to-end on cloned fixture trees (valid 1.36.0, missing waiver, short MIGRATION bullet, undated section; checker tests 57); undated CHANGELOG section now fails `--check`; deprecation floor enforced (removal-version bullets, deprecated-since inventory versions, MAJOR two-train gate); CHANGELOG `[1.34.0]`/`[1.35.0]` tag-move records added (F17-PM-05). Slice `fa685b7`, PERF re-recorded `0b53db2` from run 52137318091 (coverage 63.7/59.8/59.3), checker fingerprint-set fix `192bf5c`, release `d3c0353`, fixture anchor/import fixes `0903f01`/`9576ce2`, encoding fix `f0e20fe`. Develop CI: 52137926467 green attempt 1; release-commit run 52138518067 failed pwsh-parse (fixture MIGRATION anchor assumed 1.35.0 newest), fix run 52138957448 failed pwsh-parse (missing `re` import in the test file), next run 52139393197 attempt 1 theme-switch flake (SetTheme-only 80.5/79.6 ms vs 80 ms sub-budget, pumped minima 127.2/125.9 ms) and attempt 2 flake (91.4/80.1 ms, pumped 143.2/131.9 ms) with no measured-code change since the last green run, attempt 3 after a cooldown green FULL. First tag run 52141168264 at `9576ce2`: all tests green, Pack failed — `--check` in the pack job (no `PYTHONUTF8`) decoded git-show output with the locale encoding, so BOM-carrying scheme files fingerprinted empty and 226 theme keys read as value-changed; fixed by explicit utf-8-sig decoding in all 14 git/gh subprocess calls plus a BOM fingerprint test, and theme fingerprints are now compared as per-key sets (scheme files redefine keys). No GitHub Release existed, so tag `v1.35.1` was moved `9576ce2` -> `f0e20fe` (recorded in the `[1.35.1]` CHANGELOG entry too) and main fast-forwarded. Final tag run 52142230619 green attempt 1 FULL (pack/release/publish-forgiven): exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors`, Templates dependsOn 8 library-first, Nice3point x6 MIT). PATCH rides stamp #17 (`Waiver for 1.35.0` until 1.36.0). Gate totals unchanged 634/583/560, LogicTests 66.
- **17-C shipped as 1.35.2 (PATCH)** — closes F17-UXW-01..08, F17-DOCS-01, F17-I18N-03/04, F17-CON-02..06. README demo screenshots regenerated byte-identical from current goldens behind `ReadmeScreenshotParityTests` (LogicTests 66->68, pinned in both CI gate dialects); sample previews corrected (chrome swatches/gears, seven-column plain severity grid, rules banner bottom-docked with Add rule in header, title-case run-history tags without avatars, detail pair-card live headers with ElementId body rows and flat schematic) and re-rendered, sample README fidelity sentence now enumerates the mirrored items; demo Input hint shortened and DialogHost hint period added (dialoghost golden harvested); docs index links round-16/17 behind `DocsIndexTests`; localization recipe names the copy-guard allowList step; pl `Window.UnpinToolTip` spelling, ja README averages/spellings and seven translated READMEs' English "and" fixed, guide CrystalTheme cost unified to tens-of-ms + PERF pointer (UiTheme.cs synced), `System.Numerics.Vectors.dll` added to template README net48 list and CI required list, porting recipe gained 1.34.0 seams/files, busy-state paragraph corrected to the view model's dispatcher, guide section 1 states the unpublished library package and LocalFeed step. Slice `d6fb3dd`, harvest `4365976` (dialoghost golden + LogicTests names from run 52144255410 artifacts; main-leg name lists identical 634/583/560), PERF `9a6f49d` re-recorded from run 52145239741 (coverage 63.7/59.8/59.3; headrooms icons 2.5, theme 2.3, window 5.6, cards-create 4.0, cards-resize 2.5, theme-switch 1.7, geometry 10.9, show 7.0, treeview 10.0), release `b360f87`. CI: slice run 52144255410 failed only on the dialoghost golden drift, the LogicTests name-list pin and PERF currency (pl resx) as expected pre-harvest; harvest run 52145239741 green except Build/pwsh-parse PERF-stale; PERF run 52162041690 and release run 52162494378 green attempt 1 FULL. Tag run 52162851140 green attempt 1 FULL (pack/release/publish-forgiven): exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors`, Templates dependsOn 8 library-first, Nice3point x6 MIT). PATCH rides stamp #17 (`Waiver for 1.35.0` until 1.36.0). Gate totals unchanged 634/583/560, LogicTests 68.
- **17-D shipped as 1.36.0 (MINOR)** — closes F17-DSGN-01/02/03, F17-PERF-01..05, F17-QA-01/02, F17-A11Y-01/02/03, F17-ARCH-02/04, F17-CON-01, F17-UP-01. MINOR (not PATCH) because the classifier correctly flags the PackIcon theme-key value changes: the five `Crystal.PackIcon.*` glyph Size setters now reference the `Crystal.Icon.Size.*` tokens, so a consumer token override propagates to glyph and container together, and the stale deferral comment is rewritten. Behaviour fixes: Banner polite live region scoped to PART_ContentGrid (close button outside), `RefreshMotionDurations` guarded by last-applied reduced-motion state so repeated applies with an unchanged OS setting are no-ops, `HintProxyFabric.Get` reads a volatile copy-on-write snapshot (no lock/array per lookup), accordion groups unregister on Unloaded, re-register on Loaded and sweep dead entries on register/unregister/collapse touches. Guards: icon-size guard rewritten as a numerically-normalized XML walk including PackIcon Size setters and the Setter.Value form with the six token values pinned; the Spacing family joins the token-liveness guard (all six consumed by the demo token browser, allowlist empty); the English-only scan inverted to a binary deny-list plus NUL sniff covering extensionless and new-shape text files; the geometry perf test honours trimmed-icon builds via the shared `IconDataTests.IsIconSubset` helper; the treeview settle asserts a layout pass ran; realized facts pin caption/pin keyboard reachability with Space toggling Topmost, Banner live-setting scope, and the accordion dead-group sweep (main-leg totals 634/583/560 -> 637/586/563, harvested from run 52164962952 trx). Checker: the PERF Dark allocation row is bound in both loops, `_row`/`_perf_cell_ints`/alloc-row matching fails closed on duplicate markers, and `TreeViewAbsentBudgetMs` (750 ceiling) is bound to the PERF table cell. Docs: High Contrast pin wording corrected, PERF.md cache prose updated to the process-wide LRU (64 entries, depth bound 256), the Revit guide documents `CrystalDialogs.DefaultOwnerHandle` for modal dialogs (pinned in `RevitPluginGuideTests`), NOTICE lists the byte-identical font copies with md5s, and the CI summary labels `notExecuted`. Inventory: snapshot-only count 207 -> 206 because the new accordion fact references `ExpanderAssist` from test source (`ExpectedSnapshotOnlyTypeCount` and the EXECUTED-COVERAGE list updated). Slice `ab0e4f2`, fact fixes `ab7c6f2`, harvest `e43d88f`, release `99db693` + fixture tag fix `06003dc` (the tag target; the end-to-end fixture now tags the tree version inside its clone so the single-step gate sees the previous release on a release commit), PERF re-recorded inside the release commit from run 52165466988 (coverage 63.8/60.0/59.5; headrooms icons 5.6, theme 2.4, window 8.6, cards-create 3.9, cards-resize 2.4, theme-switch 1.4, geometry 10.4, show 7.2, treeview 9.6). CI: slice run 52164499161 failed only the two new facts' first forms (banner realization, accordion rooting), the inventory pin and PERF currency as expected pre-harvest; fix run 52164962952 tests green with gates on counts; harvest run 52165466988 green except Build/pwsh-parse PERF-stale; release run 52166077992 green except the fixture chicken-and-egg (single-step vs latest tag pre-tag), fix run 52166567998 FULL green attempt 1. Tag run 52166976417 green attempt 1 FULL (pack/release/publish-forgiven): exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors`, Templates dependsOn 8 library-first, Nice3point x6 MIT). Stamp #18 exercised at 1.36.0 with `Waiver for 1.36.0` granted 2026-12-27 until 1.37.0. Gate totals now 637/586/563, LogicTests 68 unchanged.
