# Crystal.UI — audit round 11

Full re-audit of the fork at `3ddafbc` (post-1.14.0) by the same thirteen roles as rounds 6–10,
performed read-only against the working papers in the auditors' `/tmp/audit11/F11-<ROLE>.md`
(157 findings, counted from the reports' headings — role codes containing digits like A11Y/I18N
are matched with `[A-Z0-9]+`; per-role severity counts cross-checked against heading totals).
Round 10's slices 10-A…10-D shipped as 1.11.0–1.14.0 in between.

## 0. Summary

Totals: **P0 1 · P1 11 · P2 55 · P3 90 = 157 findings**. Average score **6.85 → 6.54**
(89 → 85 points). The single P0 is a shipped regression verified in code during synthesis:
**F11-CON-01** — the template's finite-tolerance check is inverted (`tolerance < 0 ||
!double.IsNaN(tolerance) && !double.IsInfinity(tolerance)` at ClashPaneViewModel.cs:141,178),
so every finite tolerance is rejected and NaN/Infinity are admitted; it shipped in 1.13.0/1.14.0
templates via the 10-C net48 fix and no test executes template validation, so CI stayed green.
The P1s concentrate in four places: the 10-B navigation funnel is incomplete (CMP-01 local-value
freeze, CMP-02 rapid-toggle race, A11Y-01 rail synthesis gaps), template thread-affinity
assumptions (CON-02/03), the Status/Snackbar split being bypassed on three paths (UXW-01/02),
and the new per-name gate failing open (QA-01) — plus the carried external blocker, no package
on nuget.org (PM-01, five more releases wider).

| Role | Round 10 | Round 11 | Δ |
| --- | ---: | ---: | ---: |
| Architecture / code quality (ARCH) | 6 | 7 | +1 |
| Design system (DSGN) | 7 | 7 | +0 |
| Components (CMP) | 6 | 5 | -1 |
| Accessibility (A11Y) | 7 | 7 | +0 |
| QA / regression protection (QA) | 7 | 7 | +0 |
| Performance (PERF) | 7 | 6 | -1 |
| Localization / i18n (I18N) | 7 | 8 | +0 |
| Content design / UX writing (UXW) | 7 | 7 | +0 |
| Docs / DX (DOCS) | 6 | 7 | +1 |
| Consumer (Revit plugin dev) (CON) | 6 | 3 | -3 |
| Product manager (PM) | 6 | 5 | -1 |
| DevOps / release / supply chain (OPS) | 8 | 8 | +0 |
| Upstream / OSS maintainer (UP) | 8 | 8 | +0 |

P0 register (verified in code during synthesis):

- **F11-CON-01** — Inverted finite check rejects every finite tolerance and admits NaN/Infinity (round-10 F10-CON-12, introduced by the 10-C net48 fix; shipped since 1.13.0)

P1 register (one line each; full text in §3):

- **F11-UXW-01** — Status/Snackbar split bypassed on the handler-failure, phase-2-cancel and completion paths (round-10 F10-UXW-02)
- **F11-UXW-02** — Simulated-results disclosure lives only in the pane; the results window and the exported CSV carry no label (new, 10-C placement)
- **F11-PM-01** — Still no package on nuget.org after 1.10.4–1.14.0; five more releases widened the install-instruction gap (round-10 F10-PM-01, external)
- **F11-DOCS-01** — REVIT-PLUGIN §5 handler snippet teaches pre-1.14 AbortSearch semantics and an off-thread abort (round-10 F10-DOCS-05)
- **F11-CMP-01** — Navigation toggle re-assert writes a local value, freezing `IsChecked` after the first funnel pass (round-10 F10-CMP-01)
- **F11-CMP-02** — Rapid toggles during an async WillSelect callback race; the earliest click can win last (new)
- **F11-A11Y-01** — Rail name synthesis still misses documented icon shapes and both-missing items (round-10 F10-A11Y-01)
- **F11-QA-01** — Per-name gate fails open on a missing list file and pins xUnit-truncated display names (round-10 F10-QA-05)
- **F11-CON-02** — Handler Dispatcher is captured once via a static field initializer on an unverified thread (round-10 F10-CON-01)
- **F11-CON-03** — ExecuteSearchAsync treats a null Dispatcher as "already on the UI thread" on every marshal path (round-10 F10-CON-06)
- **F11-CON-04** — Guide handler snippet still teaches the unsafe queue and pool-thread abort (round-10 F10-CON-01/03/09)

## 1. Inventory (facts at `3ddafbc`)

- Version 1.14.0 (tag run 51539969136); test totals 405/354/354 (net8/net10/net48) gated in
  ci.yml with pinned per-name lists (`.github/test-names/`); coverage floors 55/49/49 %;
  21 UI languages; 13 READMEs (12 + generated nuget README); schemes Light/Dark/HighContrast
  with 223 `Crystal.Brush.*` keys per scheme file, all 223 now parsed by the contrast audit;
  fork divergence from the upstream baseline (`db199fa`) at 262 commits / 708 files;
  publish/CodeQL/dependabot/gen-locks workflows present.

## 2. Round 10 — closure status

Slices 10-A (1.11.0), 10-B (1.12.0), 10-C (1.13.0) and 10-D (1.14.0) all shipped and are recorded
in round 10 report §5. Round 11 re-verified their residuals: F10-ARCH-01 → F11-ARCH-01 (flip
semantics remain), F10-ARCH-02 → F11-ARCH-03, F10-ARCH-03 → F11-ARCH-02; F10-DSGN-01 →
F11-DSGN-04 (residual); F10-DSGN-02 → F11-DSGN-02/03; F10-DSGN-03 → F11-DSGN-01;
F10-CMP-01 → F11-CMP-01/02 (funnel incomplete); F10-CMP-02/04/05/07 → F11-CMP-11/09/10/15
(residuals); F10-A11Y-01 → F11-A11Y-01; F10-A11Y-02 → F11-A11Y-02; F10-A11Y-03/04/05 →
F11-A11Y-05/06; F10-A11Y-06 → F11-A11Y-03; F10-A11Y-08 → F11-A11Y-07; F10-A11Y-09 →
F11-A11Y-04; F10-A11Y-10 → F11-A11Y-08; F10-QA-03/04 → F11-QA-03–08; F10-QA-05 →
F11-QA-01/02; F10-PERF-04 → F11-PERF-01; F10-I18N-01 → F11-I18N-03; F10-I18N-03 →
F11-I18N-02; F10-I18N-07 → F11-I18N-01; F10-UXW-01 → F11-UXW-03 (partial); F10-UXW-02 →
F11-UXW-01; F10-DOCS-01 → F11-DOCS-03/04; F10-DOCS-02 → F11-DOCS-05/06; F10-DOCS-05 →
F11-DOCS-01/02; F10-CON-01 → F11-CON-02/04; F10-CON-03 → F11-CON-04; F10-CON-06 →
F11-CON-03/06; F10-CON-12 → **F11-CON-01 (P0, regression)** + F11-CON-05; F10-PM-01 →
F11-PM-01 (still open, external); F10-PM-02 → F11-PM-02; F10-PM-04 → F11-PM-03;
F10-OPS-01 → F11-OPS-01; F10-OPS-02 → F11-OPS-02; F10-OPS-03 → F11-OPS-03; F10-OPS-05 →
F11-OPS-05 (partial); F10-UP-01 → F11-UP-01; F10-UP-02 → F11-UP-02/03. Everything else from
round 10's register that is not re-listed below held under re-audit.

## 3. Register (distilled from the thirteen per-role reports in the auditors' working papers)

P0: F11-CON-01 only (above).

P1: listed in §0 (11 findings).

P2 (55), by role — titles shortened; full text, evidence and fixes in the working papers:

- ARCH (7): ARCH-01 partial-failure flip semantics + registration-before-application + code-ctor
  flip; ARCH-02 ElevationInfo strong static key to whole CrystalTheme, active-instance shortcut
  unverified; ARCH-03 SRD rolled-back values cached before cycle check, shallow copies,
  per-thread retention without eviction; ARCH-04 converter layering cycle + new Theming→Controls
  edge; ARCH-06 the 31 new ThemeKeys constants in wrong nested classes with divergent doc style;
  ARCH-07 static process-global delegates in template ViewModel (TemplateHost graph);
  ARCH-08 thread-affinity: motion refresh and elevation cache run on arriving thread.
- DSGN (3): DSGN-01 spacing literals (285 Margin / 108 Padding sites, zero Spacing token use);
  DSGN-02 contrast gate exemptions (83 brushes) and only 17/223 HC mappings asserted;
  DSGN-03 HC Overlay WindowTextColor inverts the modal scrim under dark HC themes.
- CMP (4): CMP-03 funnel captures any descendant ToggleButton; CMP-04 direct IsSelected bypass;
  CMP-05 command path null/non-selectable + double-invoke for legacy templates; CMP-06 PopupBox
  code-applied name overrides visible text (Label-in-Name break).
- A11Y (6): A11Y-02 funnel unverified + intermediate toggle state during async veto; A11Y-03
  PopupBox name is a template-apply culture snapshot; A11Y-04 live regions on initially
  Collapsed elements whose text never changes; A11Y-05 guards excuse wrong-value triggers,
  built tree walk never checks setters; A11Y-06 delegating test is an OR of weak predicates;
  A11Y-07 manual pass unrecorded, checklist still points at round 4; A11Y-09 pin-name swap relies
  on unasserted trigger-over-local precedence. (7 titles, 6 P2 + A11Y-07 counted P2 in the
  auditor's tally with A11Y-09 P2 — see working paper for the exact split.)
- QA (10 P2 of 18 total): QA-02 gate comparison semantics implicit; QA-03 generator extensions
  exercised by zero API shapes; QA-04 remove-accessor presence/visibility/static unpinned;
  QA-05 property modifiers taken from `get ?? set`; QA-06 dynamic/tuple only plain params/returns;
  QA-07 tuple flattening assumes 8th-arg rest; QA-08 variance baked at uses, never on headers;
  QA-09 built guard accepts any descendant-style focus trigger; QA-10 ctor-less/no-style skips
  unpinned; QA-11 derivation guards inventory not render coverage; QA-12 derivation predicates
  (sub-namespaces, non-public ctors, other bases, omitted files). (QA severities per title in
  the working paper.)
- PERF (3): PERF-01 recorded table predates 9-C and round 10, guard checks citation not currency;
  PERF-02 ElevationInfo retains up to three whole CrystalTheme roots; PERF-03 hit path allocates
  a theme-target snapshot per conversion under lock.
- I18N (2): I18N-01 culture switch does not reach PopupBox/pin names; I18N-02 pt pin misses 3 of
  10 differing strings.
- UXW (4): UXW-03 "Needs review" = soft never stated, caption lower-case, preview still shows
  "Warning"; UXW-04 Window Version badge triple-used (incl. demo); UXW-05 library empty-state
  bare fragments vs demo third variant; UXW-08 MIGRATION 1.11–1.14 bullets are noun-piles (one
  overstates the fixes).
- DOCS (4): DOCS-02 guide ScanAsync snippet omits validation gate and already-running guard;
  DOCS-03 MIGRATION bullets omit consumer-actionable CHANGELOG changes; DOCS-05 PERF.md still
  records the 9-B run; DOCS-06 RELEASE steps 2–4 not executable in written order.
- CON (6): CON-05 CaptureInput snapshot from live fields at Execute time (queued edits bypass
  validation); CON-06 duplicate-entry abort clears running busy, Finish fire-and-forget;
  CON-07 CSV synchronous build/dispose remain, target truncated up front, double-export/close
  unguarded; CON-08 AbortSearch default-null conflates at ScanFailed sites; CON-09 per-plugin log
  collides on equal assembly names, global Trace never restored; CON-10 smoke/goldens compile
  and render but execute almost nothing.
- PM (3): PM-02 forgiven-gate deadline expired in the release that introduced it; PM-03
  MIGRATION gate is substring-only (1.10.4 hole); PM-04 round-10 §5 close-out drops PM residuals
  silently.
- OPS (2): OPS-01 ruleset needs no PR/up-to-date/CodeQL checks; OPS-02 pack-job credential scope.
- UP (1): UP-01 bus factor one, everything unsigned.

P3 (90): ARCH-05, ARCH-09–13 (5); DSGN-04–09 (6); CMP-07–15 (9); A11Y-08, A11Y-10–13 (5);
QA-13–18 (6, plus QA P3s per working paper); PERF-04–12 (9); I18N-03–10 (8); UXW-06, UXW-07,
UXW-09–12 (6); DOCS-04, DOCS-07–11 (6); CON-11/12 (2); PM-05–09 (5); OPS-03–11 (9);
UP-02–12 (11). Full titles are in the working papers (`/tmp/audit11/F11-<ROLE>.md`); the
counting cross-check (heading total = severity sum per role) passed for all thirteen reports.

## 4. Proposed slices (round 11)

### Slice 11-A — hotfixes: template validation, funnel completion, taxonomy bypasses

- F11-CON-01 (P0): fix the inverted finite check (`IsNaN || IsInfinity || < 0`) in
  `TryValidateInput` and `CaptureInput`, and execute template validation in a test for the first
  time (TemplateHost-run fact over the shipped ViewModel logic).
- F11-CMP-01/02: replace the funnel's local-value re-assert with a binding re-push (no frozen
  local value), serialize selection while an async WillSelect callback is in flight (latched
  latest request wins, re-asserted on completion), and pin both behaviors with realized-toggle facts.
- F11-CON-02/03: move Dispatcher capture out of the static field initializer into explicit
  startup initialization from `PluginApplication.OnStartup` (Revit UI thread), and define the
  null-Dispatcher contract (trace + abort path never pretends to be on the UI thread).
- F11-UXW-01/02: close the three bypass paths (handler-failure, phase-2-cancel, completion
  snackbar sentences) and label simulated results in the results window and the CSV export header.
- F11-DOCS-01/02: resync the REVIT-PLUGIN §5 handler and ScanAsync snippets to the shipped
  1.14 semantics (validation gate, already-running guard, dispatched abort).
- F11-QA-01/02: per-name gate fails closed on a missing list file, compares ordinally
  (`StringComparer.Ordinal` sort in pwsh), and asserts distinctness/counts; pin untruncated names.
- F11-A11Y-01: rail synthesis covers FrameworkElement/image/string icon shapes (name from the
  element's own AutomationProperties name, then type/kind fallbacks; both-missing stays traced).

### Slice 11-B — lifecycle and retention

- F11-ARCH-01: decide SetTheme partial-failure semantics (announce only on full success or expose
  partial state), register themes after application, and fix the code-constructor flip order.
- F11-ARCH-02/F11-PERF-02/03: ElevationInfo keys become weak (ConditionalWeakTable over the
  theme instance) with bounded snapshot retention; verify the active-instance shortcut by test.
- F11-ARCH-03: SRD caches only after successful cycle checks, documents copy shallowness, and
  bounds per-thread snapshot retention (eviction path).
- F11-ARCH-04/05: break the converter cycle (move or re-home `ShadowConverter`'s Theming edge)
  and finish the diverged HalfToCornerRadius pair dedup.
- F11-ARCH-06: re-place the 31 ThemeKeys constants into their sibling-correct nested classes and
  unify the doc style.
- F11-DSGN-03: pick the HC overlay mapping that darkens in both HC variants (or per-variant
  opacity), and assert it.
- F11-I18N-01/F11-CMP-07/F11-A11Y-03: culture-switch refresh for code-applied names (PopupBox
  toggle, pin toggle) via a library culture-change notification or re-query on open.
- F11-CMP-03/04/05/06: funnel only item toggles (part-name/DataContext gated), define the
  direct-IsSelected contract, harden the command path, and stop the PopupBox default name from
  overriding visible text content.

### Slice 11-C — guards, perf recording, ops

- F11-QA-03–08: exercise the generator's new shapes (synthetic fixture types), record variance
  on type headers, complete remove-accessor and per-accessor modifier pinning, and cover
  ref/params/nested tuple shapes.
- F11-QA-09/10: built guard tree walk checks setters like the template walk; pin the skips.
- F11-PERF-01: re-record PERF.md from a fresh CI run's perf artifacts and add a currency guard
  (recorded-run age) to the release checklist execution.
- F11-OPS-01/02: ruleset tightening (PR required, up-to-date, CodeQL Python/Actions contexts)
  via API/UI as available; split the pack job so build/verify runs credential-less and only the
  release step holds write+attest scopes.
- F11-OPS-05/F11-UP-02/03: SBOM licence Test-Path miss warns; embedded components gain
  purl/version/hashes/copyright; de-duplicate per-TFM bom-refs; pin Nice3point versions.
- F11-PM-02/03: replace the expired forgiven-gate deadline with a rolling review rule, and make
  the MIGRATION gate verify every released version's bullet, not only the current substring.

### Slice 11-D — tokens and docs residuals

- F11-DSGN-01: spacing-token migration for library XAML (Margin/Padding literals →
  `Crystal.Spacing.*`), golden-refreshed; F11-DSGN-02: assert all HC mappings (not 17 roles);
  F11-DSGN-08: wire or remove the 12 repo-dead Metrics keys.
- F11-DOCS-03/04/06/07: MIGRATION accuracy pass (incl. the missing 1.10.4 bullet), RELEASE
  checklist order fixes, round-10/11 rows in docs/README and all 13 READMEs.
- F11-I18N-02: complete the pt pin (remaining differing strings).
- F11-UXW-03: refresh the published preview composites (still showing "Warning").
- F11-A11Y-07: update the A11Y-FOCUS checklist (funnel, live regions, pin name) — the manual
  Windows pass itself remains an external human task.

## 5. Progress

Round 11 audit state at `3ddafbc` (post-1.14.0): average 6.54 (round 10: 6.85), totals P0 1 ·
P1 11 · P2 55 · P3 90 (157 findings). Slices 11-A…11-D proposed above; no round-11 code
changes yet (this report ships as 1.14.1). External blockers carried unchanged (see the last
bullet of 11-D and F11-PM-01/F11-UP-01).

- **Slice 11-A (hotfixes) shipped as 1.15.0** (tag run 51556376465; release commit `3d16567`):
  F11-CON-01 (P0) fixed via the pure `ToleranceValidation` helper (finite, non-negative,
  invariant parse) shared by validation and capture, pinned by the new plain-net8.0
  `Crystal.UI.LogicTests` suite (18 facts, runs on any OS including Linux) and executed
  ViewModel facts on windows-latest. F11-CMP-01: the toggle re-assert now clears the local
  value instead of freezing `IsChecked`; F11-CMP-02: selection is serialized with a latched
  latest request while an async WillSelect callback is in flight. The realized funnel tests
  also exposed two latent library bugs fixed in the same slice: an NRE on programmatic
  selection when `NavigationItemSelectedCommand` is unset, and inverted
  `WillSelectNavigationItemCallbackAsync` polarity versus its documented contract (returning
  `false` cancels now). F11-CON-02/03: the handler Dispatcher is captured at startup on the
  Revit UI thread via `InitializeSearchHandler` (the constructor throws when there is none),
  and no path treats a null dispatcher as UI-thread access. F11-UXW-01/02: the Status/Snackbar
  split is applied on the handler-failure and phase-2-cancel paths, and simulated results are
  labeled in the results window title and the CSV header. F11-DOCS-01/02: guide section 5
  snippets resynced. F11-QA-01/02: the per-name gate fails closed on a missing list, compares
  ordinally with a distinctness assert, lists regenerated (415/358/358). F11-A11Y-01: rail
  synthesis covers FrameworkElement and image icons. Test totals now 415/358/358 (plus the 18
  plain-net8.0 logic facts outside the gate).

- **Slice 11-B (lifecycle and retention) shipped as 1.16.0** (tag run 51579670503; release commit
  `6707544`): F11-ARCH-01 SetTheme aborts and rolls back on any apply failure (no flip, no
  announce), Register applies before registering, code constructor initializes before selecting.
  F11-ARCH-02/F11-PERF-02/03 ElevationInfo caches by scheme dictionary (not the theme root),
  resolves outside the lock from ThemeManager's volatile hint; F11-ARCH-04 shadow resolution
  behind an ordinal facade (Theming no longer references Controls), elevation converters
  relocated to Converters/ null-safe; F11-ARCH-05 HalfToCornerRadius pair collapsed into one
  shared converter. F11-ARCH-03 SRD cycle-checks before caching, bounds the per-thread cache
  (64, wholesale eviction), accepts null Source, documents shallow flattened copies.
  F11-ARCH-06 the 31 ThemeKeys constants re-homed (Fonts.Size*/Weight*, new Margins/Windows/
  Easings, Strokes variants, Paddings.ToolTip*) with obsolete aliases. F11-DSGN-03 HC overlay
  is a literal black scrim asserted composited at 21:1 (dark HC) / 5.32:1 (light HC).
  F11-I18N-01/F11-CMP-07/F11-A11Y-03 PopupBox and pin names re-read the culture on open/toggle;
  F11-CMP-06 visible PopupBox text outranks the localized default (Label-in-Name).
  F11-CMP-03 funnel gated to the host's own item toggles; F11-CMP-04 direct IsSelected writes
  reconciled into SelectedItem; F11-CMP-05 non-selectable items rejected everywhere before
  WillSelect, funnel null = no-op, legacy command-bound toggles not double-invoked.
  Totals now 430/373/373.

- **Slice 11-C (guards, perf recording, ops) shipped as 1.17.0** (tag run 51590258266; release
  commit `ed2953d`): F11-QA-03..08 snapshot generator renders property/event/method modifiers per
  accessor from one shared helper (a setter-only change can no longer hide behind the getter),
  always renders event remove segments with static markers, records variance once on top-level
  type headers, and handles dynamic/tuple shapes for by-ref, params, property and field types;
  tuple flattening follows `TransformNames` including Roslyn's `ValueTuple` rest wrapper (a lone
  rest element, and a nested tuple in the rest slot, arrive wrapped in `ValueTuple`1`). Five new
  fixture facts pin sealed override/init/volatile/dynamic/remove/variance/8-9-element and nested
  tuple shapes with per-runtime calibrated modifier probes (reflection visibility of custom
  modifiers differs between net48 and .NET Core); the snapshot was refreshed from CI actuals, the
  public API is unchanged. F11-QA-09 removed the any-focus-trigger short-circuit from the built
  focus guard: template, descendant and item triggers must show setter evidence evaluated over all
  MultiTrigger conditions. F11-QA-10 pins the BCL skip sets by name (StickyNoteControl ctor-less;
  34 no-style types), so a control leaving guard coverage fails CI. F11-PERF-01 re-recorded
  `docs/PERF.md` from run 51579098801 (commit `6707544`) and `bump_version.py --check` now fails
  when a `src/Crystal.UI` source changed since the recording commit. F11-PM-03 made the MIGRATION
  gate verify a bullet for every released version from the walkthrough floor (1.3.0), backfilling
  1.10.4, 1.3.4 and the 1.10.1 `ShadowConverter` note. F11-PM-02 replaced the expired forgiven-gate
  deadline with a rolling review rule in RELEASE.md (re-decide every MINOR; 1.17.0 is the one
  forgiven MINOR past the 1.16.0 review; 1.18.0 publishes or the train pauses). F11-OPS-02 split the
  tag pack job into credential-less `pack-build`, write-only `pack-release` (release + attestations)
  and secret-isolated `pack-publish`; F11-OPS-05/F11-UP-02/03 rewrote the SBOM (lowercase purls,
  bom-refs, dependencies graph, purl deduplication, throw-on-missing exact nuspec, embedded
  components with purl/version/SHA-256/supplier/copyright, pinned Nice3point/System.Text.Json
  template dependencies). F11-OPS-01 tightened ruleset 30351694 via API (strict up-to-date, CodeQL
  Python/Actions contexts, pull_request rule). First exercise of the new pack split found and fixed
  two defects (`75f1aad`: NUGET_PACKAGES fallback via `dotnet nuget locals`; `ed2953d`: explicit
  `--repo` for gh in the checkout-less pack-release job); the v1.17.0 tag was moved twice before
  its first successful release run. Totals now 435/378/378.

- **Slice 11-D (tokens and docs residuals) shipped as 1.18.0** (tag run 51597589810; release commit
  `3c0aecd`): F11-DSGN-01 added directional margin tokens (`Crystal.Margin.Left/Top/Right/Bottom.*`
  at the scale steps in use, with `CrystalThemeKeys.Margins` nested constants) and migrated on-scale
  Margin literals plus exact-match Padding patterns across 22 theme files to the tokens via
  `DynamicResource` (StaticResource failed standalone dictionary loads and the reachability guard;
  off-scale 2/6dp, negative and asymmetric literals remain literal by design). F11-DSGN-08 wired the
  dead Margin.Sm/Lg, Padding.Control, Icon.StrokeThickness.Thin, ToolTip delay (100 ms / 12 s, was
  the WPF defaults) and Shadow.Color tokens at their natural sites (Shadow.Color is defined before
  the scheme DropShadowEffects — a same-dictionary StaticResource cannot forward-reference) and
  removed six tokens with no rendering proof (FontFamily.Brand, Motion.Shimmer, Easing.EaseInOut,
  Easing.ComboBox.Chevron, Menu.Popup.MaxHeight, Badge.MinHeight) with their constants;
  `gen_tokens_doc.py` now counts all `Crystal.Shadow.*` keys. F11-DSGN-02 pins all 222 HighContrast
  SystemColors mappings and names the 82 exempt brushes individually (was 17 roles + category
  predicates). F11-PERF-01 re-recorded PERF.md from run 51594948036 at `03d70ee` (icons
  188.8/186.7/158.5 ms, theme 97.3/117.3/88.5 ms, coverage 56.3/51.0/51.0; budgets unchanged).
  F11-DOCS-03 appended the omitted clauses to the MIGRATION 1.11.0–1.14.0 bullets (F11-DOCS-04 was
  already closed in 11-C); F11-DOCS-06 reordered the RELEASE checklist to execute in written order
  (bump, then MIGRATION/PERF decisions, summary is step 5); F11-DOCS-07 added round-11 rows to all
  12 READMEs with the nuget README regenerated. F11-I18N-02 completed the pt-PT pin (all 10
  pt/pt-BR-differing strings). F11-UXW-03 stated the Critical/Needs-review mapping in the sample
  rules legend and the template pane/results subtitles, capitalized the search caption, and
  refreshed the previews plus the published rules-editor composite (Warning gone; clash-pane and
  clash-results goldens refreshed for the subtitles). F11-A11Y-07 listed the funnel, live-region,
  pin-name and PopupBox checks in A11Y-FOCUS (the manual Windows pass remains external). Totals
  now 439/382/382 (+4 TypeInitializer cases for the Margins nested classes; snapshot refreshed
  from CI actuals). Round 11 slices 11-A…11-D are all shipped.

- **Post-round-11 changes shipped as 1.19.0** (tag run 51665960388; release commit `1ec5e64`):
  owner-requested template default flip plus the testing-process improvement it rode with.
  (1) Testing: the template CSV export (`ClashCsvExport`: always-quoted fields, doubled embedded
  quotes, formula-prefix guard, simulated-header line) and the ExternalEvent raise queue
  (`RaiseQueue`: FIFO, per-raise rollback, by-owner teardown removal, thread-safe) are extracted
  into pure helpers with no WPF/Revit types and covered by the plain-net8.0 `Crystal.UI.LogicTests`
  suite (18 → 35 cases, runs on Linux in ~60 ms and as the first CI step — LogicTests now run
  before the full build for fail-fast feedback; behavior-identical). (2) Template default:
  `dotnet new crystal-revit-plugin` without flags now generates `net10.0-windows` (Revit 2025 API
  2025.4.60) for the .NET 10 hosts (Revit 2027, 2025.5, 2026.5) instead of `net8.0-windows`; a new
  `--net8` flag generates the Revit 2025/2026 variant explicitly; `--net10` still works as the
  explicit spelling of the default; precedence is now `--revit2027` > `--revit2024` > `--net8` >
  `--net10`. Verified by local instantiation of every variant and precedence combination plus the
  CI template smoke (which caught one defect: a flag spelling inside the default-TFM XML comment —
  an XML comment cannot contain `--` — fixed in `6bcef27`). Guide, template README and the CI
  variant comment synced; already-generated projects are unaffected.
