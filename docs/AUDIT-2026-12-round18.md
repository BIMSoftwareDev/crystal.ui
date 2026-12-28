# Audit round 18 — 2026-12-27 (base `4dcc760`, post-1.36.0)

Thirteen-role read-only audit at `develop` HEAD `4dcc760` (the slice 17-D ship-log
commit), after the 1.36.0 release. Nine role papers were delegated (ARCH, DSGN,
CMP, PERF, I18N, UXW, CON, PM, OPS); four were written by the main agent (A11Y,
QA, DOCS, UP). All round-17 slices (17-A to 17-D) are shipped. Upstream was
re-verified live by `git ls-remote`: HEAD/main still at `db199fad3ea3` — zero
drift; fork divergence is 494 commits. One round-17 closure reopened
(F17-UXW-08, as F18-UXW-01); two more are partial with the residual scope
re-filed (F17-DSGN-01/02 via F18-DSGN-01, F17-ARCH-02/03 via F18-ARCH-01/02).
No P0 or P1 findings.

## 1. Scores (round 17 → round 18)

| Role | Round 17 | Round 18 | Delta |
| --- | ---: | ---: | ---: |
| ARCH | 8 | 7 | -1 |
| DSGN | 8 | 7 | -1 |
| CMP | 6 | 6 | 0 |
| A11Y | 7 | 7 | 0 |
| QA | 8 | 7 | -1 |
| PERF | 7 | 8 | +1 |
| I18N | 6 | 7 | +1 |
| UXW | 7 | 7 | 0 |
| DOCS | 7 | 7 | 0 |
| CON | 6 | 7 | +1 |
| PM | 7 | 8 | +1 |
| OPS | 7 | 8 | +1 |
| UP | 8 | 8 | 0 |
| Sum / average | 92 / 7.08 | 94 / 7.23 | +2 |

## 2. Totals

69 findings: P0 0 · P1 0 · P2 17 · P3 52. Per-role headline counts below are the
new F18 findings; carried tails re-verified still-open live in the role papers
(CON carries five further open P3 items: F16-CON-08/11/12/13/14).

## 3. Findings by role

### ARCH (7/10) — 0 P1 · 3 P2 · 4 P3

Closures: F17-ARCH-01/04 verified-closed on the happy paths; F17-ARCH-02/03
partial, residual below.

- F18-ARCH-01 (P2) Fallback theme construction during a switch can clobber the coalesced pending request with the outgoing variant.
- F18-ARCH-02 (P2) Repair failure leaves a mid-switch-registered theme permanently on the outgoing variant.
- F18-ARCH-03 (P2) `HintProxyFabric.Get` propagates consumer callback exceptions into template code.
- F18-ARCH-04 (P3) Pending-theme write side still races the in-flight release at the switch boundary.
- F18-ARCH-05 (P3) A failed switch silently discards a coalesced pending request.
- F18-ARCH-06 (P3) Accordion map still accumulates group names that are never touched again.
- F18-ARCH-07 (P3) `CollapsePeers` iterates the live registry list while peer callbacks can mutate it.

### DSGN (7/10) — 0 P1 · 1 P2 · 7 P3

Closures: F17-DSGN-03 verified-closed; F17-DSGN-01/02 mechanism closed, file
scope residual in F18-DSGN-01.

- F18-DSGN-01 (P2) Icon-size guard scoped to PackIcon.xaml; live `Size="12"` in Menu.Submenu.xaml:199-203 and PackIcon Width/Height literals escape it.
- F18-DSGN-02 (P3) Token-liveness guard covers only Margin+Spacing; 13 demo-only Metrics keys unguarded.
- F18-DSGN-03 (P3) Radius StaticResource freeze unguarded (all 91 Radius refs Dynamic today).
- F18-DSGN-04 (P3) CornerRadius/KeyTime inventories pin counts not sites; 60x `Duration="0"` unpinned.
- F18-DSGN-05 (P3) CrystalThemeKeys (517 consts / 488 distinct, 29 obsolete) has no generated classification.
- F18-DSGN-06 (P3) Contrast WARN headroom band ungated; 82/223 brushes exempt per scheme.
- F18-DSGN-07 (P3) Typography two naming generations, duplicate values, no ordering contract.
- F18-DSGN-08 (P3) RTL doc absolute vs partial RTL code + PackIcon forced LeftToRight.

### CMP (6/10) — 0 P1 · 3 P2 · 6 P3

Closures: F17-CMP-01/02/03/05 verified-closed; F17-CMP-04 partial. Enumeration:
23 unguarded rows across 29 invocation sites versus 33 guarded rows.

- F18-CMP-01 (P2) `CanExecute` halves unguarded while `Execute` halves are traced.
- F18-CMP-02 (P2) PopupBox toggle/transition raises and command unguarded; a throw strands the popup open.
- F18-CMP-03 (P2) SideNavigation WillSelect stage has no per-stage isolation; toggle funnel is unguarded `async void`.
- F18-CMP-04 (P3) Remaining unguarded raises: Badge, SnackbarMessage, TreeViewAssist check, DataGridAssist synth events.
- F18-CMP-05 (P3) PopupBox known-missing discriminator misclassifies the template-swap window.
- F18-CMP-06 (P3) TreeViewAssist retry hook never unsubscribes replaced ItemsSources/generators.
- F18-CMP-07 (P3) DialogHost reentrant `session.Close(result)` during Closing dispatch loses the handler's result.
- F18-CMP-08 (P3) Banner `CloseCommand` does not run on the binding-driven close path.
- F18-CMP-09 (P3) Automation-peer `GetNameCore` fallbacks are string-content-only.

### A11Y (7/10) — 0 P1 · 1 P2 · 3 P3

Closures: F17-A11Y-01/02/03 verified-closed (keyboard fact, HC wording, Banner
live-region scope). All Themes automation names remain localized.

- F18-A11Y-01 (P2) Snackbar polite live region wraps the whole template including the close button; scope it to the message text like Banner.
- F18-A11Y-02 (P3) Banner close button reuses the DialogClose automation name for an inline region.
- F18-A11Y-03 (P3) A11Y-FOCUS narrates pin tooltip strings as the spoken names; the UI speaks `WindowPinName` (same defect as F18-UXW-02).
- F18-A11Y-04 (P3) PackIcon automation peers announce English enum names in every culture (same defect as F18-I18N-02).

### QA (7/10) — 0 P1 · 1 P2 · 3 P3

Closures: F17-QA-01/02 verified-closed. 50 committed baselines present.

- F18-QA-01 (P2) The views/input golden is stale after the 17-C copy change: golden and `docs/4.png` still render the clipped old helper text while the gate stayed green (same defect as F18-UXW-01).
- F18-QA-02 (P3) Accordion sweep fact is non-discriminating on the net48 leg (green pre-fix there in 17-D).
- F18-QA-03 (P3) Coverage floors lag recorded coverage by roughly 7 points; ratchet at the next PERF re-record.
- F18-QA-04 (P3) Banner realized fact exercises the style-fallback realization path, not a theme-realized template.

### PERF (8/10) — 0 P1 · 0 P2 · 3 P3

Closures: F17-PERF-01..05 all verified-closed. PERF currency verdict at base:
CURRENT — run `52165466988` gh-verified, `--check` green, no measurement-input
changes since the recording commit, no budget loosening since slice 14-B.

- F18-PERF-01 (P3) PERF coverage paragraph states stale facts the checker does not bind (LogicTests 66 vs 68; "1.35.3 recording" label).
- F18-PERF-02 (P3) Coverage floors lag recorded coverage by ~7 points; the checker binds ci<->PERF text, not recorded<->floor margin.
- F18-PERF-03 (P3) Duplicate-row fail-closed hardening missed three `next()` budget-cell lookups in bump_version.py (backstopped by `_row`).

### I18N (7/10) — 0 P1 · 2 P2 · 3 P3

Resource parity is exact: 36 keys x 21 languages, 0 missing/extra/duplicate/
empty/placeholder mismatches in every culture. F17-I18N-01/03/04
verified-closed; F17-I18N-02 partial (residual F18-I18N-01).

- F18-I18N-01 (P2) Primary language recipe omits the element `Language=` step for converter culture.
- F18-I18N-02 (P2) PackIcon automation peers return English enum names vs the localized-names claim.
- F18-I18N-03 (P3) 11 translated READMEs lag English prose (install sentence, 1.1.0 mention); the structural test is blind to it.
- F18-I18N-04 (P3) Math/BrushOpacity converter failure edges unguarded/untested (overflow, bad/null parameter).
- F18-I18N-05 (P3) RTL guide section overbroad vs partial RTL handling in code.

### UXW (7/10) — 0 P1 · 2 P2 · 6 P3

Closures: F17-UXW-01..07 verified-closed (all six `docs/N.png` byte-identical
to goldens, parity test in tree); F17-UXW-08 REOPENED as F18-UXW-01.

- F18-UXW-01 (P2) REOPENED F17-UXW-08: input golden and `docs/4.png` still clip the old helper mid-word; the shipped changelog claims it fixed.
- F18-UXW-02 (P2) A11Y-FOCUS narrates pin names the UI never speaks.
- F18-UXW-03 (P3) Template VM: one cancelled search, two Status texts; warning snackbars break the first-sentence pattern.
- F18-UXW-04 (P3) Sample README components table invents a Warning tag in the detail window.
- F18-UXW-05 (P3) Severity/status conflation: "Needs review" as a severity grade; "New" red in detail, neutral in results.
- F18-UXW-06 (P3) Docs en-GB vs UI en-US ("minimise/behaviour" vs "Minimize/behavior").
- F18-UXW-07 (P3) Demo Input hints end mid-phrase with literal ellipsis; Textarea/text box naming drift.
- F18-UXW-08 (P3) Template results microcopy: tautological title, overpromising "Search again" button, coined verb "clashed".

### DOCS (7/10) — 0 P1 · 0 P2 · 4 P3

Closures: F17-DOCS-01 verified-closed (DocsIndexTests + index rows).

- F18-DOCS-01 (P3) PERF.md coverage paragraph: stale "1.35.3 recording" label and LogicTests 66 (same defect as F18-PERF-01).
- F18-DOCS-02 (P3) Release record hygiene: Waiver for 1.31.0 out of chronological order; v1.36.0 tag target `06003dc` not recorded in CHANGELOG [1.36.0] (same defects as F18-PM-03/04).
- F18-DOCS-03 (P3) Docs index stops at round 17 at the audit base; the round-18 row is owed by this report commit.
- F18-DOCS-04 (P3) A11Y-FOCUS pin narration names tooltip strings as spoken names (same defect as F18-A11Y-03).

### CON (7/10) — 0 P1 · 1 P2 · 3 P3

Closures: F17-CON-01/02/04/05/06/07 verified-closed; F17-CON-03 partial
(mechanism residual F18-CON-04). Five carried P3 items remain open outside
the headline count (F16-CON-08/11/12/13/14).

- F18-CON-01 (P2) Default template claims Revit 2027 support while compiling against the Revit 2025.4.60 API.
- F18-CON-02 (P3) Sample previews omit the by-default pin button shown by the live windows.
- F18-CON-03 (P3) README quick-start leads with `dotnet add package` that cannot succeed yet.
- F18-CON-04 (P3) CI net48 copy-list hand-mirrored and presence-only; no exact-set assert.

### PM (8/10) — 0 P1 · 1 P2 · 3 P3

Closures: F17-PM-01..06 plus the post-release checker fixes (per-key theme
sets, utf-8-sig decoding) all verified-closed. `--check` verdict at base:
PASS (version 1.36.0 agrees in library, template package and template pin);
checker suite 57 tests green.

- F18-PM-01 (P2) Checker E2E fixture hardcodes next train 1.37.0 / stamp #19; the update obligation is undocumented in the RELEASE checklist.
- F18-PM-02 (P3) The 1.37.0 publish-or-pause re-decision lives only in NuGet prose, not in a numbered checklist.
- F18-PM-03 (P3) Waiver for 1.31.0 out of chronological order (`docs/RELEASE.md:146`).
- F18-PM-04 (P3) `v1.36.0` tag target `06003dc` (past the Release commit) not recorded in CHANGELOG [1.36.0].

### OPS (8/10) — 0 P1 · 2 P2 · 5 P3

Closures: F17-OPS-02/03 verified-closed; F17-OPS-01 partial (binding placement
verified unconditional in publish.yml and ci.yml, but no committed replay
test). Live-verified: rulesets as documented, pins 637/586/563/68 and
extractor blocks 41/11 recount exactly, tag run `52166976417` green attempt 1
with exactly 4 assets, live SBOM clean.

- F18-OPS-01 (P2) Confirm forgives any non-`push-failed` reason, not `missing-key` only.
- F18-OPS-02 (P2) No committed semantic replay test for either SHA-512 local binding.
- F18-OPS-03 (P3) SBOM generated-deps floor `>=3` vs live derived set of 7.
- F18-OPS-04 (P3) Manual publish does not attestation-verify the SBOM.
- F18-OPS-05 (P3) `pack-publish` SDK floats; the "pack-release floating" premise is stale (no setup-dotnet there).
- F18-OPS-06 (P3) Immutable releases still off live and undocumented; the rerun path assumes mutable.
- F18-OPS-07 (P3) Workflow-parse gate enumerates 4 files explicitly; a 5th would be unscanned.

### UP (8/10) — 0 P1 · 0 P2 · 2 P3

Zero drift re-verified live (`db199fad3ea3`); only `develop`/`main` branches;
NOTICE attribution complete including the byte-identical md5 note (F17-UP-01
stays closed).

- F18-UP-01 (P3) UPSTREAM.md last-checked date (2026-12-25) stale; re-verified 2026-12-27 in this audit.
- F18-UP-02 (P3) NuGet name-collision disclosure carried until the fork id publishes; mitigation accurate and prominent.

## 4. Proposed slices

- 18-A tentative MINOR (behaviour correctness): CMP-01..04 (complete the fault-isolation enumeration: CanExecute halves, PopupBox raises/command, SideNavigation WillSelect funnel, remaining raises), CMP-07 (reentrant Close), ARCH-01/02 (pending clobber + repair permanence), A11Y-01 (Snackbar live-region scope), A11Y-02 (new Banner.Close key — a new public string key rides the MINOR). Ships as 1.37.0: stamp #19 plus waiver (the checker fixture is already pre-stamped) or a publish decision is required at release.
- 18-B tentative PATCH (guards, measurement, goldens): QA-01 (harvest the input golden at current source, regenerate `docs/4.png`, probe compare tolerance), QA-02/03/04, PERF-01/02/03 (stale prose, floor ratchet, three missed fail-closed lookups), DSGN-01 (extend the icon-size guard to every Themes file incl. Menu.Submenu Size and PackIcon Width/Height), DSGN-02/03/04, OPS-02 (committed SHA-512 replay tests), OPS-07 (extractor file enumeration), CON-04 (net48 exact-set assert).
- 18-C tentative PATCH (docs, UXW, I18N fidelity): UXW-01..08 (the `docs/4.png` regeneration rides the QA-01 harvest; pin narration with A11Y-03), I18N-01..05 (Language recipe step, PackIcon peer names with A11Y-04, README lag, converter edges, RTL wording), DOCS-01..04, CON-02/03, PM-01..04.
- 18-D tentative PATCH (release integrity + polish): OPS-01 (forgiven-reason allowlist: missing-key only), OPS-03/04/05/06, ARCH-03/04/05/06/07, CMP-05/06/08/09, DSGN-05/06/07/08, CON-01 (template Revit 2027 claim), UP-01/02 (date line; collision disclosure closes on publish).

## 5. Ship log

Entries are appended when each slice ships.
- **18-A shipped as 1.37.0 (MINOR)** — closes F18-CMP-01..04, F18-CMP-07, F18-ARCH-01/02, F18-A11Y-01/02 (plus the opportunistic F18-PM-01 checklist line). Fault isolation completed: every CanExecute query/pre-check is traced-and-refused (Actionbar, Banner, DialogHostControlBase, Snackbar, Tag, TabAssist), PopupBox toggle raise/command and transition raises are guarded, SideNavigation WillSelect is isolated per stage with funnel and reassert guards, and Badge/SnackbarMessage/TreeViewAssist/DataGridAssist raises and commands are traced with processing continuing; a reentrant DialogHost close with a non-null result wins over the outer close parameter while a parameterless cooperative close keeps the outer result (round-15 contract; the first CI form failed the live-session fact and was narrowed before harvest). Theming: `CrystalTheme.CreateRegisteredFallback` register-only construction removes the pending-slot clobber (the public constructor is untouched; the fallback converges via the existing repair pass), and a `_staleRepairNeeded` flag retries a failed repair at the next outer `SetTheme` even when the requested variant is already active. Snackbar `LiveSetting` moved from the root template grid to the message text stack; the Banner close button speaks the new `Banner.Close` string (37th key, all 21 resx files; snapshot gains only `BannerClose`). Realized facts: 11 new (Banner/Tag CanExecute refusal, PopupBox toggle, SnackbarMessage raises, Badge value change, Snackbar live scope, BannerClose name, WillSelect throws, fallback-during-apply single announcement pair, failed-repair retry via the existing `PoisonScheme` seam, DialogClosing reentrant result). Inventory snapshot-only 206 -> 205 (`PopupBoxPopupMode` now referenced from tests; pin and EXECUTED-COVERAGE updated). Slice `a00fffe`, fixes `375f87f`, harvest `17a584c` (648/597/574), release `72e5ed5` (PERF folded in from run 52181380261 @ `17a584c`: coverage 63.8/60.0/59.6; headrooms icons 3.3, theme 2.1, window 4.8, cards-create 2.6, cards-resize 2.2, theme-switch 1.0, geometry 10.4, show 6.2, treeview 8.8; allocs icons 2.8, theme 1.2/1.2, cards 6.7, switch 5.5). CI: slice run 52180572938 failed two facts per leg (inventory pin; the DialogClosing live-session fact against the first latest-wins form) plus PERF-stale Build/pwsh; fix run 52180995879 tests green with gates/Build/pwsh on harvested counts and PERF only; harvest run 52181380261 tests+gates green, Build/pwsh PERF-stale only; release run 52181971241 FULL green attempt 1. Tag run 52182332254 green attempt 1 FULL (pack/release/publish-forgiven): exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.37.0, Nice3point x6 MIT). Stamp #19 exercised at 1.37.0 with `Waiver for 1.37.0` granted 2026-12-27 until 1.38.0; the checker fixture advanced to 1.38.0/#20 and the RELEASE checklist now names that obligation. Gate totals now 648/597/574, LogicTests 68 unchanged.
- **18-B shipped as 1.37.1 (PATCH)** — closes F18-QA-01..04, F18-PERF-02/03, F18-DSGN-01..04, F18-OPS-02/07, F18-CON-04 (F18-PERF-01 was already closed by the 18-A release fold). Guards: CornerRadius/KeyTime/Duration-zero inventories pin sites (file|line|value) instead of counts; PackIcon Width/Height fixed boxes pinned per site (20 attributes, XML line info); the icon-size guard covers Size on PackIcon elements and Size Setters in every theme file (Menu.Submenu chevron tokenized to Crystal.Icon.Size.Xs) with a synthetic self-test; Metrics liveness generalized to all 129 keys with a both-ways-pinned demo-only list of 13; {StaticResource Crystal.Radius.*} banned in templates. Facts: the accordion sweep fact asserts the deferred-collection intermediate state plus a collected-target precondition on every leg; the Banner live-region fact realizes via a shown window (style-fallback path removed). Goldens: views/input light+dark harvested from run 52234008249 actuals at `0426b3e` plus a byte-copy `docs/4.png` — per-band review shows accumulated intentional drift since the round-9 baseline (helper line from 17-C, password clear-button template behaviour, slider ticks, one 2-row antialiasing band), not a helper-only diff; VisualBaseline now always writes actuals so drift is probeable from CI artifacts. Probe of run 52234715327 actuals: 20/50 net8 goldens differ within tolerance (max share 0.0969% inputs-light-100; views/input 0.0672%), all pre-existing sub-cap drift — tolerance 0.001 unchanged, tightening deferred to a per-golden refresh programme (recorded here as the QA-01 decision). Checker: the three remaining first-match budget lookups (theme/icons/window rows) route through the exactly-one `_single_matching_line` helper (module-level, unit-tested), coverage floors ratcheted 57.0/52.0/52.5 -> 60.0/57.0/56.5 with a recorded-minus-5 margin assert (unit-tested); checker tests 57 -> 59. Workflows: extractor globs `.github/workflows/*.yml` in both gate steps (pins 41/11 recount identical, verified locally); the net48 template smoke asserts the exact output dll set (required list plus plugin dll, separator-normalized; the first CI form failed on separator mismatch); the verifier step also runs `tools/test_workflow_bindings.py` — 8 committed replay tests (4 bash cases replaying the extracted publish.yml snippet with stubbed curl, 4 pwsh cases replaying the extracted ci.yml snippet with stubbed Invoke-RestMethod/Invoke-WebRequest) covering match / sidecar-mismatch / local-mismatch / missing-local for BOTH bindings; the pwsh cases passed in CI on first execution, the bash cases needed two fixes (explicit Git Bash resolution instead of the PATH WSL shim, then curl stubbed as a bash function because Git Bash prepends its own /usr/bin ahead of PATH stubs and the first CI replay reached nuget.org for real). Journey: slice `1202767` (CI 52233586725: Width/Height fact line info 0, smoke separator mismatch, PERF-stale) -> fixes `0426b3e` (CI 52234008249 tests green, gates on counts, Build/pwsh PERF-stale) -> harvest `c4cd805` (652/601/578, CI 52234715327 tests+gates green, Build/pwsh PERF-currency only) -> release `5675590` (CI 52235211685 Build green, pwsh-parse red on the WSL-shim bash resolution) -> replay fixes `efe2990` (CI 52235668965: stub bypassed by Git Bash /usr/bin; net8 theme-switch flake SetTheme-only 87.1 ms vs 80 ms sub-budget, green on the next push without a rerun, budget untouched) and `9606bc4` (CI 52236440846 FULL green attempt 1). PERF folded into the release commit from run 52234715327 @ `c4cd805` via adapted `/tmp/perf_rerecord18b.py`: coverage 63.8/60.0/59.6; headrooms icons 3.6, theme 2.7, window 6.4, cards-create 3.4, cards-resize 2.3, theme-switch 6.1, geometry 4.3, show 4.9, treeview 7.6; allocs icons 2.8, theme 1.3/1.3, cards 6.7, switch 30.0. Tag `v1.37.1` points at `9606bc4` (release commit plus the two replay-test fixes; version files identical) and was not moved; tag run 52236821252 green attempt 1 FULL: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.37.1, Nice3point x6). Gate totals now 652/601/578, LogicTests 68, inventory snapshot-only 205 unchanged.
- **18-C shipped as 1.37.2 (PATCH)** — closes F18-UXW-01..08, F18-I18N-01..05, F18-DOCS-01..04, F18-CON-02/03, F18-PM-02/03/04 (F18-A11Y-03/04 are the same defects; F18-PM-01 closed in 18-A; F18-DOCS-01/PERF-01 prose was already fixed by the 18-A/18-B folds). F18-UXW-01 was closed by the 18-B input-golden harvest; this slice refreshes the same golden again for the F18-UXW-07 hint/title completions. Template wording: the cancelled-search Status is the snackbar first sentence on both entry paths (queue-removal AbortSearch passes it now; the short-fragment comment rewritten), already-running/Revit-busy warning snackbars are two sentences, the results title is plain "Clash search results", the rescan fallback reads "Reopen the search from the clash pane.", and sets-must-differ reads "must be different sets". Severity vocabulary: the soft grade is `Minor` (was `Needs review`) in the template stub, the sample data/windows/previews and the demo rules editor (VM severities, view description, COMPONENTS regeneration, composite preview), and the sample detail `New` tag is Neutral (README table now Destructive/Neutral). Sample previews draw the by-default pin in all four titlebars with re-rendered screenshots (2360x2486 local Chromium renders; sampled diffs confined to pin/labels/hint). Demo Input hints completed ("Inset background", "Filled — no border", "Transparent — no fill"), "add-ons" spelling, TextBox prose naming settled. Docs: A11Y-FOCUS pin narration corrected to the constant `WindowPinName` ("Pin window") with toggle state carrying the state (tooltips "Keep on top"/"Remove from top"), Banner close row now `BannerClose`, minimize/maximize quoted en-US; en-GB "behaviour" aligned in REVIT-PLUGIN (2) and LOCALIZATION (1). LOCALIZATION: recipe gains the root-element `Language=` step, the RTL section enumerates FlowDirection-adapted surfaces (TextBox parts, ResizeGrip, popup placement; PackIcon deliberately LTR) against non-mirrored chrome, and the standalone PackIcon peer fallback (English kind identifier, every culture) is documented as the exception in both guides — peer output unchanged, any change remains a separate a11y-reviewed slice (F18-I18N-02). Template README gains the `Language` instruction. README quick-start leads with the not-on-nuget.org-yet blockquote (fenced blocks unchanged; `README-nuget-eng.md` regenerated); all 11 translations synced with the install sentence and the `1.1.0` token, pinned by the new `Every_translation_carries_the_install_instruction_and_the_1_1_0_mention` count fact. Converters: MathConverter/BrushOpacityConverter TryParse both operands (binding culture value, invariant parameter) with finite guards and return `Binding.DoNothing` on null/non-numeric/overflow/non-finite (6 new facts incl. a realized element-`Language` journey fact; net48-safe `IsNaN`/`IsInfinity` checks only). Release hygiene: the 1.31.0 waiver reordered first in `docs/RELEASE.md`, the publish-or-pause checklist sentence added to step 3, and [1.36.0]/[1.37.0] CHANGELOG entries record their tag targets (06003dc / 72e5ed5). Journey: slice `bbe5dd3` (CI 52238747574: PERF-stale Build/pwsh plus 6 net8 goldens; net10/net48 green incl. the new facts) -> harvest `3e5d3b5` goldens + `docs/4.png` (CI 52239263383 tests green, gates on lists) -> harvest fix `318a27d` name lists + totals (CI 52239679540 all test legs and gates green; Build/pwsh PERF-stale only) -> release `c94ef95` (PERF folded in from run 52239679540 @ `318a27d` via adapted `/tmp/perf_rerecord18c.py`; CI 52240410064 FULL green attempt 1). PERF: coverage 63.8/60.0/59.6; headrooms icons 6.0, theme 2.0, window 8.0, cards-create 3.5, cards-resize 2.4, theme-switch 1.2, geometry 10.9, show 6.1, treeview 8.2; allocs icons 2.8, theme 1.2/1.2, cards 6.7, switch 6.0. Tag `v1.37.2` points at `c94ef95` (the Release commit; not moved — recorded in its CHANGELOG entry); tag run 52240831264 green attempt 1 FULL: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.37.2, Nice3point x6). Gate totals now 659/608/585, LogicTests 68, inventory 205 unchanged. PATCH labelling: no library API, snapshot or theme-key change (classifier green); template/demo/sample text and the obsolete-converter failure edges only.
- **18-D shipped as 1.37.3 (PATCH)** — closes F18-OPS-01/03/04/05/06, F18-ARCH-03/04/05/06/07, F18-CMP-05/06/08/09, F18-DSGN-05/06/07/08, F18-CON-01, F18-UP-01 (F18-UP-02 stands until the fork id first publishes; the disclosure is in place). Release integrity: Confirm forgives only a proven missing-key (empty/unknown outcomes fail closed; the reason is written exactly once per exit), the SBOM generated-deps shape is pinned exactly (3 RevitApiVersions, 7 entries, fixed id set — exercised live by the tag pack), manual publish attestation-verifies the SBOM, pack-publish pins its SDK via global.json (with a checkout added after the first tag run showed the job had none), and RELEASE.md documents immutable releases (off by deliberate choice; owner-toggle migration steps). Lifecycle: HintProxyFabric.Get isolates per builder (trace + skip, null falls through; 2 facts); ThemeManager pending publishes via CAS loop with post-release reconcile and traces discards on failed switches (fact via the PoisonScheme seam + collecting trace listener; the ARCH-04 race window itself is reasoned, existing coalesce facts cover the protocol); accordion registration lazy on Loaded/Expanded (never-loaded expanders never enter the map; the sweep fact rewritten to the lazy contract) with snapshot CollapsePeers (reentrancy fact); PopupBox swap window clears stale parts and defers opens (fact); TreeViewAssist fresh-pass consumption prunes detached sources/generators (fact via ConditionalWeakTable hook reflection). Banner DP-driven close executes CloseCommand after the Closing veto when it can execute (3 facts; Close() unchanged exactly-once); Tag/Banner peers fall back to TextBlock text and the Banner peer composes header+content before the base name (which derives the header alone for HeaderedContentControl — found by the CMP-09 fact); inventory 205 -> 203 (both peers now referenced by name). Docs/guards: CrystalThemeKeys classification table + per-class count pin (517), HC parity filter deleted (full brush/shadow sets incl. palette keys), font-size generations + alias groups documented and pinned, contrast audit pins the WARN set (5 pairs) and paired/exempt counts (141/82 per scheme) with tamper-verified failure, RTL section gains Flip/physical-margin sentences, default template variant scoped to 2025.5/2026.5 in guide/template README/template.json/.addin with the LogicTests pin (Revit 2027 stays on --revit2027; --net8 claim build-checked only), UPSTREAM.md date refreshed 2026-12-28 (ls-remote zero drift re-verified). Journey: slice `17a3a5d` (CI 52243264313: 3 facts/leg + PERF-stale) -> fixes `f9fde4b` (52243768674: Banner peer base-name + inventory) and `0d90afc` (52244424460: same Banner fact) -> `f57d188` (52244878875 tests green, gates on lists/totals) -> harvest `ccf0155` (52245366146 tests+gates green, PERF-stale only) -> release `80eac36` (52245951199 FULL green) -> tag run 52246519955 failed in pack-publish Setup .NET (no checkout for global.json; incomplete GitHub Release deleted) -> fix `813df62` -> tag run 52247419815 failed only PERF currency (checkout lines are a measurement input) -> PERF re-record `921ce9e` -> tag run 52248126306 failed the annotated-tag check (the move recreated the tag lightweight by mistake; no Release existed) -> tag recreated annotated at the same commit `921ce9e` -> tag run 52248760881 FULL green attempt 1: exactly 4 assets, SBOM spot-check clean (metadata `root-component` distinct, Lucide `Copyright Lucide Contributors` ISC+MIT, Templates dependsOn 8 library-first at 1.37.3, Nice3point x6). PERF re-recorded from tag run 52247419815 @ `813df62` (script `/tmp/perf_rerecord18d2.py`): coverage 64.1/60.3/59.9; headrooms icons 2.5, theme 2.1, window 7.5, cards-create 4.0, cards-resize 2.4, theme-switch 4.7, geometry 10.9, show 6.1, treeview 9.1; allocs icons 2.8, theme 1.3/1.3, cards 6.7, switch 20.0. Tag `v1.37.3` points at `921ce9e` (moved from `80eac36` via `813df62`; recorded in its CHANGELOG entry). Gate totals now 672/621/598, LogicTests 68, inventory 203. PATCH labelling: no library API, snapshot or theme-key change (classifier green); behaviour hardening and docs/guards only. Round 18 is now fully closed except F18-UP-02 (closes on first publish).
