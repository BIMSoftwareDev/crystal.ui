# Audit round 7 — Crystal.UI fork — the design system and the library, by role, with a follow-up plan

Subject: `BIMSoftwareDev/crystal.ui` at `89567a2` (v1.3.7), audited read-only by thirteen role
auditors (architecture, design system, components, accessibility, QA, performance, localization,
UX writing, docs/DX, consumer, product, DevOps/supply chain, upstream maintainer). Round 6
(slices 6-A…6-D, releases 1.3.4–1.3.7) was re-checked first; closed items are re-reported only
where they regressed or proved incomplete. Full per-role reports were the auditors' working
papers; this register is the distilled result.

## 0. Summary

No P0. The 6-B surface (Slider, ListBox, ToggleButton, Navigation) shipped without the
accessibility and template completeness the older controls have (F7-A11Y-01, F7-CMP-01…05), the
per-theme elevation shadows of 6-B are defined but never used at runtime (F7-ARCH-04 = F7-DSGN-01,
a regression of F6-DSGN-12), and the template's new results-window wiring breaks on the second
scan (F7-CON-01). The guards themselves have residual holes exactly where 6-A/6-D claimed closure:
the snapshot cannot see `virtual` being removed (F7-QA-01), and the focus guard still excuses
most focus-hiding styles unread (F7-QA-02). Product discipline is now the weakest role (5/10):
1.3.6 removed public API in a PATCH (F7-PM-02), MINOR features shipped as PATCHes (F7-PM-03).

| Role | Round 6 | Round 7 |
| --- | --- | --- |
| Architecture / code quality | 7 | 6 |
| Design system | 7 | 6 |
| Components | 6 | 7 |
| Accessibility | 6 | 6 |
| QA / regression protection | 6 | 7 |
| Performance | 5 | 7 |
| Localization / i18n | 8 | 7 |
| Content design / UX writing | 6 | 6 |
| Docs / DX | 7 | 6 |
| Consumer (Revit plugin dev) | 6 | 7 |
| Product manager | 6 | 5 |
| DevOps / release / supply chain | 6 | 7 |
| Upstream / OSS maintainer | 6 | 6 |
| **Average** | **6.31** | **6.38** |

Totals: P0 0 · P1 13 · P2 57 · P3 73 · 143 findings (round 6: 145).

## 1. Inventory (facts at `89567a2`)

416 `.cs` files, 116 `.xaml`, 32 test files, tests 379/330/330 (net8/net10/net48), line coverage
~55.0/48.3/48.3 against floors 53/47/47, 50 golden baselines, 21 resx satellites, 13 READMEs,
22 commits since v1.3.2.

## 2. Round 6 — closure status

Slices 6-A…6-D are released (1.3.4–1.3.7) and their closures mostly hold. Regressions and
incomplete closures found by round 7: F6-DSGN-12 (elevation shadows unused at runtime),
F6-CMP-05 (new styles present, templates incomplete, no demo), F6-QA-01/F6-QA-07 (guards still
hollow in the spots named in §3.5), F6-DOCS-03 (quick-start prose residue), F6-PM-04/F6-PM-08
(About/changelog regressions), F6-OPS-09 (RELEASE.md disagrees with code again), F6-UP-04
(baseline tag at the wrong commit). External blockers unchanged: no `NUGET_API_KEY` secret
(F6-OPS-01/F6-PM-01), no signing certificate, immutable releases are a UI-only toggle,
bus factor 1 (F6-UP-05).

## 3. Findings register

### 3.1 Architecture / code quality (architect) — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-ARCH-01 | P1 | `SharedResourceDictionary.Source` can merge a dictionary into itself; re-setting `Source` leaves stale `base.Source` entries | `Theming/SharedResourceDictionary.cs` — guard self-merge, reset state on re-set |
| F7-ARCH-02 | P1 | One throwing theme-change subscriber aborts all remaining notifications after the switch | `Theming/ThemeManager.cs` — isolate handlers, aggregate |
| F7-ARCH-03 | P1 | Snackbar loop is fire-and-forget with no catch; action callback rethrows before dismiss, stranding persistent messages | `Controls/Snackbar*.cs` — catch in loop, dismiss in finally |
| F7-ARCH-04 | P1 | *(regression of F6-DSGN-12)* `ElevationInfo` always loads Light shadows in every theme | `Controls/ElevationAssist.cs:29` — resolve the current variant's effects |
| F7-ARCH-05 | P2 | `DialogHost` static API mixes async `InvokeAsync` (Show) with blocking `Dispatcher.Invoke` (Close/GetDialogSession/MatchHosts) | unify on async |
| F7-ARCH-06 | P2 | 14 dead internal types with zero references; some public converters neither used nor obsoleted | delete internals, obsolete-or-wire the public ones |
| F7-ARCH-07 | P2 | Recursive dictionary traversals have no cycle guard — a cyclic merged graph is an uncatchable stack overflow | visited-set in `CrystalThemeFallback.HasCrystalTheme` and peers |
| F7-ARCH-08 | P2 | Converters use three registration mechanisms and two nullable contracts | one mechanism (Converters.xaml), one contract |
| F7-ARCH-09 | P2 | Inconsistent error handling; clipboard copy exists twice with different policies and silent catches | one copy path with retry/report |
| F7-ARCH-10 | P2 | `CrystalTheme` can be left half-initialized if `Register` throws after `_isInitialized = true` | set the flag after successful registration |
| F7-ARCH-11 | P3 | `CrystalDialogOptions.cs` declares `Crystal.UI.Windows(.Options)` but AssemblyInfo maps no `.Options` XAML namespace | map it or move the type |
| F7-ARCH-12 | P3 | Duplicated private corner-radius converters in CheckBox/RadioButton assists with divergent semantics | one shared converter |
| F7-ARCH-13 | P3 | Snackbar availability signal field is unsynchronized (publish/race on null assignment) | lock or Interlocked |
| F7-ARCH-14 | P3 | One code-driven animation still bypasses the motion tokens | route through `MotionDurations` |

### 3.2 Design system (designer) — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-DSGN-01 | P1 | Per-theme elevation shadows defined in XAML but unused: `ElevationInfo` hardcodes Light (same root as F7-ARCH-04) | `Controls/ElevationAssist.cs:29` |
| F7-DSGN-02 | P2 | `TOKENS.md` generator drops 10 of 85 metrics, shadows Light-only, radius 25 of 37 keys | `tools/gen_tokens_doc.py` — enumerate all keys |
| F7-DSGN-03 | P2 | `Crystal.Brush.Palette.*` is runtime-generated, but `Logo.xaml` statically binds 11 such keys; HC hand-duplicates them | define the 11 in Light/Dark XAML (as HC does) |
| F7-DSGN-04 | P2 | `Crystal.Spacing.*` are Doubles used for Thickness properties; `Lg`/`Xxl` dead; 181 literal Margin/Padding remain | Thickness tokens for Thickness properties; wire or drop |
| F7-DSGN-05 | P2 | Literal radii bypass `BaseRadius` — `PopupBox` hardcodes 24 (off-scale, scale max 15.6 at base 6); 17 literals remain | bind the generated radius keys |
| F7-DSGN-06 | P3 | 9 inline easings remain (8 byte-identical to tokens) plus stray `Crystal.Badge.Ease` outside Metrics | tokenize the rest |
| F7-DSGN-07 | P3 | `Crystal.Icon.StrokeThickness` exists but stroke weights are literals drifting 1.35–2.0 | bind the token |
| F7-DSGN-08 | P3 | `PackIconContainer` sizes are literals bypassing `Crystal.Icon.Size`; `Md` grows container not icon | derive from the size scale |
| F7-DSGN-09 | P3 | Demo typography conversion incomplete: 31× `FontSize="11"`, one off-scale `21`; sample literal 28 ×4 | add a micro size token or document |
| F7-DSGN-10 | P3 | Naming: `FontFamily.Brand` silently identical to `Sans`; radius constant names invert key names (`Xl2` = `2Xl`) | document aliases, align names in 2.0 |
| F7-DSGN-11 | P3 | Dark scrollbar thumb `#656C76` identical to Light, track transparent in both (~3:1 on Dark surfaces) | per-scheme thumb/track values |

### 3.3 Components (component engineer) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-CMP-01 | P2 | New `Slider` template renders no ticks (`TickPlacement`/`TickFrequency` ignored) and has no keyboard-focus visual | `Themes/Slider.xaml:36,41` — add TickBar + focus ring |
| F7-CMP-02 | P2 | New `ListBox` does not enable virtualization (no `CanContentScroll`/`IsVirtualizing` setters) | `Themes/ListBox.xaml` — set both, as DataGrid does |
| F7-CMP-03 | P2 | New global `ToggleButton` ignores `Padding` (template Border/ContentPresenter never bind it) | bind Padding/Margin in the template |
| F7-CMP-04 | P2 | `NavigationRail` is a bare BasedOn of SideNavigation and always renders labels, contradicting its icon contract | icon-only item template for the rail |
| F7-CMP-05 | P2 | Vertical Expander header drops disabled and keyboard-focus states with the template override | carry the horizontal states over |
| F7-CMP-06 | P3 | `ButtonAssist.UniformCornerRadius` is dead public API (registered, never read) | wire it or obsolete it |
| F7-CMP-07 | P3 | New `ListBoxItem` has no disabled state | disabled trigger (opacity/cursor) |
| F7-CMP-08 | P3 | New stock styles have no demo example (no Slider/ListBox view; `ListSortDirectionIndicator` unused) | demo sections (see also F7-UXW-01) |
| F7-CMP-09 | P3 | `ScrollBar` templates have no keyboard-focus visual | focus ring/FVS on the root |
| F7-CMP-10 | P3 | Window caption buttons keyboard-unreachable while the Pin toggle in the same row is tabbable | decide one rule, apply to all five |
| F7-CMP-11 | P3 | Disabled opacity hardcoded `0.5` in GridSplitter/PackIcon instead of `Crystal.Opacity.Disabled` | bind the token |

### 3.4 Accessibility (accessibility engineer) — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-A11Y-01 | P1 | SideNavigation/NavigationRail selected item ≈1.2:1; `SelectionForeground` never reaches label/icon; selection exposed to no UIA pattern | `Themes/Navigation.xaml` — bind SelectionForeground, SelectionItem pattern |
| F7-A11Y-02 | P2 | Slider has no designed focus ring; 16px thumb shows no focused state | ring on the thumb/root (with F7-CMP-01) |
| F7-A11Y-03 | P2 | Window/dialog caption buttons `Focusable=False` contradict the documented manual keyboard pass | `Themes/Window.xaml`, `Window.Dialog.xaml`; align code or doc |
| F7-A11Y-04 | P2 | Reduced motion incomplete: DrawerHost/Snackbar/ToolTip/ShadowAssist code animations bypass the zeroed tokens | route through `MotionDurations` (as Actionbar was in 6-B) |
| F7-A11Y-05 | P2 | `AccessibilityFocusTests` holes let the 6-B gaps through (file-level ring excuse; no-ring-by-omission passes) | built-style guard (with F7-QA-02) |
| F7-A11Y-06 | P3 | DataGrid select-all corner button is mouse-only and unnamed | keyboard + automation name |
| F7-A11Y-07 | P3 | PopupBox toggle can be icon-only with no screen-reader name and no name DP | name DP or required AutomationProperties |
| F7-A11Y-08 | P3 | `A11Y-FOCUS.md` stale for the 6-B surface and the HC key count | refresh the doc (with F7-DOCS-08) |

### 3.5 QA / regression protection — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-QA-01 | P1 | Snapshot records no `virtual`/`abstract` — removing `virtual` from an extension point passes CI | `PublicApiSnapshotTests` — add modifiers to method/prop lines |
| F7-QA-02 | P1 | Focus guard still checks only styles literally setting `IsTabStop/Focusable=True` (1 of 24 hide blocks; default-tabbable TextBox/ComboBox/MenuItem excused unread) | inspect built styles (with F7-A11Y-05) |
| F7-QA-03 | P2 | Control smoke silently drops Window/generic/no-parameterless-ctor types with no excluded-set assert; dialog smoke is Light-only, unrendered | assert the excluded set; render dialogs in all schemes |
| F7-QA-04 | P2 | 6-B Slider/ListBox styles are instantiated by no test, demo page or golden | demo sections + smoke entries (with F7-CMP-08) |
| F7-QA-05 | P2 | High Contrast instantiated only with `includeControls:false`, never rendered — no HC smoke or golden | HC smoke render (extend 6-A parity tests) |
| F7-QA-06 | P2 | Golden asymmetry (scene vs page lists) and hard-coded sample/template golden lists | single-source the lists like BaselineInventoryTests does for views |
| F7-QA-07 | P2 | Coverage gate attributes TFM from the first class only; floors are assertion-blind | attribute per package; consider branch-rate floor |
| F7-QA-08 | P3 | Resource-reference guard still `Crystal.*`-only; "defined" includes dead string literals | widen like the structure scan (6-D pattern) |
| F7-QA-09 | P3 | Baseline inventory is non-recursive and ignores committed `.actual.png` files | recurse + fail on stray actuals |
| F7-QA-10 | P3 | Namespace smoke test name promises converters+localization it never exercises | rename or extend the snippet |
| F7-QA-11 | P3 | No per-template PART_ contract guard (no current break found) | template-part smoke assertions |
| F7-QA-12 | P3 | Harness/perf residual flake surfaces (timing, DPI variance) | margins documented per budget |
| F7-QA-13 | P3 | Vulnerability scan: hard-coded project list, wording-match trigger | derive the list from the slnx |
| F7-QA-14 | P3 | Contrast gate audits a hand-listed pair set, not the themes' actual pairs | derive pairs from scheme keys |

### 3.6 Performance (performance engineer) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-PERF-01 | P2 | Every Card defaults to Medium elevation: cloned DropShadowEffect, opacity-mask rebuild per size change, per-card BitmapCache | measure; reconsider the default elevation |
| F7-PERF-02 | P2 | Window budget is proportional-only (theme/2, no absolute ceiling) with ms truncation | add an absolute per-window ceiling |
| F7-PERF-03 | P2 | Still unmeasured: `SetTheme` switch, first-geometry parse, real Show/render (F6-PERF-06/12 carried) | add the three measurements |
| F7-PERF-04 | P3 | Virtualization pinned only for DataGrid; ListBox claim untested, ListView/TreeView defaults unpinned | extend the smoke test |
| F7-PERF-05 | P3 | Icon JSON parser is char-at-a-time with `Enum.TryParse` per key; 600 ms budget allows ~3.4× regression | faster parse or tighter budget from min-of-3 |
| F7-PERF-06 | P3 | `PERF.md` net10 column contradicts its own text and the test's recorded value | re-record the column |
| F7-PERF-07 | P3 | `SharedResourceDictionary` cache is ThreadStatic-forever in production; designer probe allocates per call | bounded cache / shared probe |
| F7-PERF-08 | P3 | PackIcon spin allocates a fresh Forever DoubleAnimation per instance/restart | shared frozen storyboard |
| F7-PERF-09 | P3 | `ToImageSource`/`GetDescription` allocate/reflect per call, uncached | cache per kind |
| F7-PERF-10 | P3 | `CrystalTheme` caches up to 3 scheme dictionaries per instance; HC first switch re-parses the Light palette uncached | share parsed schemes statically |
| F7-PERF-11 | P3 | Geometry/search caches retained forever; memory assert counts only strings | count geometries in the memory budget |
| F7-PERF-12 | P3 | `ElevationInfo` parses a full Light scheme on first shadow use for 4 effects (root: F7-ARCH-04) | read effects from the live theme |

### 3.7 Localization / i18n — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-I18N-01 | P2 | Documented recipe sets only `CurrentUICulture`, but numbers/percent/dates/search folding follow `CurrentCulture` — saved language ≠ OS culture gives mixed-locale UI | `docs/LOCALIZATION.md:51-93`; align recipe or formatting culture |
| F7-I18N-02 | P3 | "All user-visible strings" overclaim: five RoutedUICommand texts and PackIcon automation names stay English | localize or scope the claim |
| F7-I18N-03 | P3 | Template's generated plugin UI is English-only with zero `CrystalStrings` usage | bind template strings or document English-only |
| F7-I18N-04 | P3 | P0 percent fix has no guard test; custom `PercentageStringFormat` 0–100 scale undocumented | add the test, document the scale |
| F7-I18N-05 | P3 | Translation defects: pt-PT "Ocultar senha" (BR term vs "palavra-passe"), ja Dialog.Accept 承諾 ("pledge"), hu Minimize/Maximize noun phrases | fix the three strings |
| F7-I18N-06 | P3 | Culture-switch test exercises a synthetic snippet, not any shipped template | extend to a real template (Window caption) |
| F7-I18N-07 | P3 | Regional aliases beyond zh-CN/zh-TW and pt-PT are neither tested nor documented | table + InlineData rows |

### 3.8 Content design / UX writing — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-UXW-01 | P2 | Demo/sample icon-only controls have ToolTip only or nothing — no `AutomationProperties.Name` (demo has 6 total; samples/templates 0) | name every icon-only control (F6-UXW-05 remainder) |
| F7-UXW-02 | P2 | Sample conflates severity/status (`Severity="Resolved"`, "Confirmed" unfilterable, detail stacks Critical+Hard+New) | one vocabulary: severity vs status |
| F7-UXW-03 | P2 | Sample numbers don't reconcile (47 = 12+23 on results cards vs 12 critical + 35 soft in search) | one dataset, consistent counts |
| F7-UXW-04 | P2 | Demo brand/TFM split three ways ("Crystal UI" / "Crystal XAML ToolKit" / "Crystal UI XAML ToolKit"; home claims net48+net8 only) | one brand string, three TFMs |
| F7-UXW-05 | P2 | "Check" vs "Clash search" persists in sample ("Run check", "New check") and two template strings | finish the 6-C terminology pass everywhere |
| F7-UXW-06 | P3 | "Ignorings" is not an English noun (sample) | reword |
| F7-UXW-07 | P3 | XML docs still promise an "OK" button the unified label replaced | fix the doc comments |
| F7-UXW-08 | P3 | Sample locale formats mixed again (F6-UXW-10 half-regressed) | one date/number format in the sample |
| F7-UXW-09 | P3 | Template failure status leaks the raw exception text to the user | user-facing error text |
| F7-UXW-10 | P3 | Ellipsis and short-status voice split across demo, library and template | one voice rule |
| F7-UXW-11 | P3 | Demo teaches a fictional v2.4 as the current release | align with the shipped version |

### 3.9 Docs / DX — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-DOCS-01 | P1 | The only working install path is written wrong in all 13 READMEs and the template README: `Crystal.UI.*.nupkg` instead of `BIMSoftwareDev.Crystal.UI.*.nupkg`, and an `artifacts/` feed the documented `dotnet pack` never creates; template README leads with the failing nuget.org install | `README.md:100-102` — write the real fallback steps |
| F7-DOCS-02 | P2 | RELEASE checklist bumps before moving notes; `bump_version.py` leaves notes above the dated heading so `--check` fails | reorder the checklist (notes → bump) |
| F7-DOCS-03 | P2 | CONTRIBUTING/SEMVER/COMPANY-THEME still teach Light+Dark-only sync; new keys also belong in HighContrast | three-scheme instructions |
| F7-DOCS-04 | P2 | `COMPANY-THEME.md` example uses `po:Freeze` without declaring `xmlns:po` — does not compile as copied | add the declaration |
| F7-DOCS-05 | P2 | Version pins outside the bump guard are stale (sample pin 1.3.0, RELEASE examples) while `--check` passes | extend `bump_version.py --check` to the pins |
| F7-DOCS-06 | P3 | Quick-start prose still says theme is "Light or Dark" | three schemes in prose too |
| F7-DOCS-07 | P3 | `contrast_audit.py` prescribed for user brand overrides but audits only the library themes | scope the doc or add a brand mode |
| F7-DOCS-08 | P3 | `A11Y-FOCUS.md` "212 keys" omits the 11 High Contrast palette-only brushes | state 212 + 11 palette |
| F7-DOCS-09 | P3 | "Requirements" lists .NET 8 SDK; `global.json` mandates SDK 10.0.100 at the root | fix the requirement line |

### 3.10 Consumer (Revit plugin developer) — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-CON-01 | P1 | Results window reused after close (`??=` + `Show()`): every scan after the user closes it throws "Cannot call Show after Close" | `ClashPaneViewModel.cs:90-92` — null the field on Closed |
| F7-CON-02 | P2 | Template preprocessor eats C# `#if` blocks: net48 loses the `Crystal.Window.Square` opt-out, net8/net10 gain a duplicate `IsExternalInit` shim | `ClashResultsWindow.xaml.cs:21-25`, `NetFrameworkShims.cs` — move conditionals out of templated code (verified in all 8 flag combos) |
| F7-CON-03 | P2 | Modeless results window shown without a Revit owner — sinks behind Revit (the modal-only owner helper does not help here) | pass `UIApplication.MainWindowHandle` from PluginApplication |
| F7-CON-04 | P2 | ExternalEvent recipe is not compilable (undefined `searchEvent`/`CompleteSearch`, unused `CreateEvent()`) and shows no Transaction; template ships no handler | complete compilable recipe with a Transaction |
| F7-CON-05 | P2 | Results-window stubs lie: "Search again" enqueues an infinite Loading snackbar never dismissed; double-click hint and Export success have no implementation | wire or remove the promises |
| F7-CON-06 | P3 | Pane async flow relies on an ambient SynchronizationContext the template never establishes | capture/invoke explicitly |
| F7-CON-07 | P3 | Docs snippets drift from the template files they claim to copy | sync snippets or reference files |
| F7-CON-08 | P3 | net48 deployment list omits `System.Buffers.dll` (incomplete F6-CON-04); CI does not check STJ dependencies | add file + CI check |
| F7-CON-09 | P3 | No reachable exit cleanup: scan cannot be cancelled and the results window cannot be closed from the exit handler | expose cancel/close on exit |
| F7-CON-10 | P3 | Ribbon creation failures are swallowed with no diagnostic | log/report in an error dialog |
| F7-CON-11 | P3 | Templates NuGet package has no readme | pack a readme (like the library) |

### 3.11 Product manager — 5/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-PM-01 | P1 | *(carried)* No package on nuget.org; `dotnet add package` cannot work (secret still missing) | blocked on `NUGET_API_KEY` |
| F7-PM-02 | P1 | 1.3.6 PATCH deletes 3 public `CrystalStrings` properties, contradicting SEMVER.md and MIGRATION's own "no breaking changes in 1.x" | restore as `[Obsolete]` aliases or declare the exception honestly |
| F7-PM-03 | P2 | MINOR features (new Assist DP, converter, tokens, whole HC scheme, new implicit styles) shipped as PATCHes 1.3.4/1.3.5 | forward rule: features = MINOR (state in SEMVER) |
| F7-PM-04 | P2 | 35 members obsoleted in 1.3.5 with "removal in 2.0" and no replacement named, against the deprecation procedure | name replacements or un-obsolete |
| F7-PM-05 | P2 | Six releases dated 2026-12-23 vs SUPPORT.md "newest only, older not patched" — no plannable support window | state a window (e.g. latest MINOR ± 90 days) |
| F7-PM-06 | P2 | Why-a-fork competitor table is a strawman: only fork-winning rows, unsourced, Light/Dark conflated for rivals | source the claims or soften to fit-for-Revit |
| F7-PM-07 | P2 | About paragraph still omits net10 (both READMEs); Revit positioning buried | lead with Revit + three TFMs |
| F7-PM-08 | P2 | CHANGELOG remains an audit register; release "summary" is identical boilerplate | human-written summary per release |
| F7-PM-09 | P2 | Roadmap/known-issues too thin for enterprise adoption planning | expand ROADMAP (support window, LTS stance) |
| F7-PM-10 | P3 | Third-party license texts packed as URLs only; templates package has no LICENSE/NOTICE | pack texts (with F7-UP-02) |
| F7-PM-11 | P3 | SEMVER checklist stale re High Contrast; snapshot does not pin obsolete messages | update checklist; pin `[Obsolete]` text |
| F7-PM-12 | P3 | Badge/discoverability polish (missing net10 badges in localized READMEs' About) | align badges |

### 3.12 DevOps / release / supply chain — 7/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-OPS-01 | P2 | Release assets mutable: `gh release upload --clobber` on a non-immutable release | drop `--clobber`; fail if the release exists |
| F7-OPS-02 | P2 | Publish (manual) trusts the mutable release record: no attestation/SBOM check, no exact asset-set assert | verify attestation + SBOM hash before push |
| F7-OPS-03 | P2 | `actions/upload-artifact@v4` unpinned at the CI lock upload and `gen-locks.yml` | pin the SHA (fetch the v4 release SHA) |
| F7-OPS-04 | P2 | RELEASE.md still disagrees with code (recurrence of F6-OPS-09): "skipped with warning" and nuget-liveness claims | rewrite those paragraphs to match ci.yml |
| F7-OPS-05 | P2 | Live branch ruleset requires no PR and non-strict checks; CodeQL does not block merges | decide: PR-required for main, CodeQL required check |
| F7-OPS-06 | P3 | Setup-dotnet cache key excludes lock files and Directory.Build.props | extend cache-dependency-path |
| F7-OPS-07 | P3 | Vulnerability scan covers 4 of 6 lock-bearing projects | derive from lock files |
| F7-OPS-08 | P3 | CodeQL analyzes C# only; workflow scripts are never linted/scanned | add a workflow lint/scan step |
| F7-OPS-09 | P3 | SBOM is a file-hash inventory with no dependency graph | include nuspec dependencies as components (already partially done — complete it) |
| F7-OPS-10 | P3 | Dependabot has never opened a PR; pinned action SHAs date from Mar–Jun 2025 | schedule dependabot PRs / bump SHAs |
| F7-OPS-11 | P3 | Publish tag validation looser than pack's; never checks the tag is annotated | same regex + annotated check as pack |
| F7-OPS-12 | P3 | Lock-file artifacts have no retention; the CI one cannot regenerate anything by itself | retention-days + note, or drop the CI upload |
| F7-OPS-13 | P3 | Long-lived `NUGET_API_KEY` remains the design, on a job that also holds OIDC + write | Trusted Publishing when the secret lands |
| F7-OPS-14 | P3 | Pack's tag checks narrower than RELEASE.md describes (coverage is transitive only) | align doc or checks |

### 3.13 Upstream / open-source maintainer — 6/10

| ID | Sev | Finding | Evidence · fix |
| --- | --- | --- | --- |
| F7-UP-01 | P1 | `upstream-v1.0.0` tag points at the root commit `a6ff86f` (tree = `.gitignore` only), not the fork base `db199fa` (1.0.0 release merge) — the documented sync diff shows the whole upstream tree | move the tag to `db199fa` (recorded force-push) |
| F7-UP-02 | P2 | Full OFL/ISC license texts absent from repo and both nupkgs (NOTICE links externally); templates package packs no LICENSE/NOTICE and credits no upstream author | ship `LICENSE-THIRD-PARTY.txt` in both packages |
| F7-UP-03 | P2 | CODE_OF_CONDUCT routes confidential reports "through GitHub issues" (public), contradicting SECURITY.md's private channel | route to private advisories |
| F7-UP-04 | P2 | PR template omits four CI-enforced gates (README translations, goldens, contrast audit, snapshot refresh) | add the four checklist items |
| F7-UP-05 | P2 | *(carried)* Bus factor 1: single CODEOWNERS identity, unsigned history, no second maintainer | a person, not a commit (recorded in UPSTREAM.md) |
| F7-UP-06 | P3 | Commit subjects conventional again but mega-long; documented PR flow is not the practised flow | length guidance; align CONTRIBUTING with practice |
| F7-UP-07 | P3 | Support/security wording drift: "patch versions", and a response-time promise the same repo disclaims | one wording |
| F7-UP-08 | P3 | Blank issues enabled with no security steer in the issue chooser | config.yml contact link to security reporting |
| F7-UP-09 | P3 | README fork blockquote's audit list stops at round 5 | add rounds 6–7 |

## 4. Follow-up plan (slices)

**Slice 7-A — correctness of the 6-B surface and the round-6 regressions.** ElevationInfo per-theme
shadows (F7-ARCH-04, F7-DSGN-01, F7-PERF-12), SharedResourceDictionary self-merge guard (F7-ARCH-01),
ThemeManager subscriber isolation (F7-ARCH-02), Snackbar loop guard (F7-ARCH-03), dictionary cycle
guards (F7-ARCH-07), SideNavigation selection contrast + UIA pattern (F7-A11Y-01), Slider ticks +
focus ring and ListBox virtualization setters, ToggleButton Padding, NavigationRail icon-only,
vertical Expander states (F7-CMP-01…05, F7-A11Y-02), code-animation motion tokens (F7-A11Y-04),
snapshot `virtual`/`abstract` (F7-QA-01), built-style focus guard (F7-QA-02, F7-A11Y-05), Slider/ListBox
render coverage incl. demo sections (F7-QA-04, F7-CMP-08), TOKENS generator completeness (F7-DSGN-02),
Card elevation default measurement (F7-PERF-01).

**Slice 7-B — consumer and template truth.** Results-window lifecycle (F7-CON-01), template
preprocessor `#if` handling (F7-CON-02), Revit owner handle (F7-CON-03), compilable ExternalEvent
recipe with Transaction (F7-CON-04), honest results-window actions (F7-CON-05), System.Buffers in
the net48 list + CI check (F7-CON-08), the fallback install path in all READMEs (F7-DOCS-01),
RELEASE.md checklist order (F7-DOCS-02), three-scheme contributor instructions (F7-DOCS-03), the
COMPANY-THEME `po:` declaration (F7-DOCS-04), bump guard over the remaining pins (F7-DOCS-05).

**Slice 7-C — content, i18n and demo.** Demo/sample automation names (F7-UXW-01, F7-A11Y-06/07),
sample vocabulary and numbers (F7-UXW-02/03/05/06/08), brand/TFM voice (F7-UXW-04/10/11), XML-doc
"OK" residue (F7-UXW-07), template error text (F7-UXW-09), culture recipe alignment (F7-I18N-01),
command/icon names localization decision (F7-I18N-02), template strings (F7-I18N-03), percent guard
test + scale doc (F7-I18N-04), translation fixes (F7-I18N-05), real-template culture test
(F7-I18N-06), alias table (F7-I18N-07), A11Y-FOCUS refresh (F7-A11Y-08, F7-DOCS-08).

**Slice 7-D — product, release hardening and upstream.** SemVer honesty: restore the three
`CrystalStrings` properties as `[Obsolete]` aliases or declare the 1.3.6 exception in SEMVER.md
(F7-PM-02), features = MINOR going forward (F7-PM-03), replacement names for the 35 obsoleted
members (F7-PM-04), a plannable support window (F7-PM-05, F7-PM-09), competitor-table sourcing
(F7-PM-06), About net10/Revit lead (F7-PM-07), human release summaries (F7-PM-08); drop `--clobber`
(F7-OPS-01), publish attestation/SBOM verification (F7-OPS-02), pin upload-artifact (F7-OPS-03),
RELEASE.md truth (F7-OPS-04), PR-required decision for main (F7-OPS-05), remaining OPS P3s;
move the baseline tag to `db199fa` (F7-UP-01), ship OFL/ISC texts (F7-UP-02, F7-PM-10), CoC channel
(F7-UP-03), PR-template gates (F7-UP-04), wording drifts (F7-UP-06…09); SetTheme/geometry/Show
measurements (F7-PERF-03), window-budget ceiling (F7-PERF-02), QA residuals (F7-QA-03/06…14),
dead code and converter consolidation (F7-ARCH-05/06/08/09/10), spacing/radius/token wiring
(F7-DSGN-03…11 minus 7-A items).

## 5. Progress

- Entry state, 2026-12-23: this report is the register at `89567a2` (v1.3.7). The auditors ran
  read-only; the only changes since are this report, the changelog entry and the version bump.
  Slices 7-A…7-D are not started.

- Slice 7-A, 2026-12-23: closed. ElevationInfo resolves the current variant's shadows (F7-ARCH-04,
  F7-DSGN-01, F7-PERF-12); SharedResourceDictionary self-merge guard + stale-entry cleanup
  (F7-ARCH-01); ThemeManager subscriber isolation (F7-ARCH-02); Snackbar callback/loop/signal fixes
  (F7-ARCH-03, F7-ARCH-13); dictionary cycle guard (F7-ARCH-07); DrawerHost/Snackbar/ToolTip/
  ShadowAssist reduced motion via `MotionDurations.GetReducedAware` (F7-A11Y-04); SideNavigation
  solid Primary selection with inherited foregrounds (Button items retained: converting them to
  ToggleButton BasedOn the implicit style broke the PinButton theme-style cache in CI, so the UIA
  toggle pattern is deferred to 7-D), NavigationRail icon-only (F7-A11Y-01 parts (a)/(b); (c)
  deferred; the unused
  `SelectionBackgroundOpacity`/`IconForeground` DPs stay for the 7-D product decision); Slider
  TickBar + focus ring (F7-CMP-01, F7-A11Y-02; vertical ticks remain collapsed — TickBar is a
  horizontal element), ListBox virtualization setters + ListBoxItem disabled (F7-CMP-02/07),
  ToggleButton Padding binding (F7-CMP-03), vertical Expander disabled trigger (F7-CMP-05; its
  FocusVisualStyle already arrives via the BasedOn style); snapshot `virtual`/`abstract`
  (F7-QA-01); built-style focus guard (F7-QA-02, F7-A11Y-05); demo Slider/ListBox sections
  (F7-QA-04, F7-CMP-08); TOKENS generator completeness incl. per-scheme shadows (F7-DSGN-02);
  Card default-elevation render budget test (F7-PERF-01 measurement; the Medium default stays —
  the cost is the cloned effect per card, now measured). Released as 1.4.0 (MINOR: the 6-B template
  fixes are behavior changes; the forward features = MINOR rule is recorded for 7-D).

- Slice 7-B, 2026-12-23: closed. Results-window lifecycle: Closed clears the field, Activate on
  reuse, Revit owner from UiTheme.MainWindowHandle (F7-CON-01/03). Shipped
  ClashSearchHandler (ExternalEvent created once and kept alive, Raise() result checked with a
  direct fallback, Transaction with rollback in Execute) and the REVIT-PLUGIN recipe rewritten to
  mirror it (F7-CON-04). Export writes a real CSV via SaveFileDialog; Search again rescans through
  ClashScanService and dismisses its Loading snackbar; the double-click promise is removed
  (F7-CON-05). The net48 Square opt-out is a runtime Environment.Version check (preprocessor-safe)
  and NetFrameworkShims.cs is excluded from non-revit2024 outputs via sources.modifiers, with CI
  content asserts for both directions (F7-CON-02). System.Buffers/System.ValueTuple join the net48
  deployment list and the CI package gate (F7-CON-08). The fallback install path is corrected in
  all 13 READMEs (asset glob + `dotnet pack -o artifacts`) and the template README/REVIT-PLUGIN
  lead with the source install (F7-DOCS-01); bump_version moves [Unreleased] notes under the dated
  heading (F7-DOCS-02); CONTRIBUTING/SEMVER/COMPANY-THEME teach the three-scheme sync (F7-DOCS-03);
  the COMPANY-THEME snippets declare po:/crystal: (F7-DOCS-04); the bump guard covers the sample
  README/csproj pins and the MIGRATION pin (F7-DOCS-05). Released as 1.4.1.

- Slice 7-C, 2026-12-23: closed. Demo/sample icon-only controls gained automation names copied from
  their tooltips (18 sites by script), the theme switch CheckBox is named "Dark theme" (F7-UXW-01;
  the XAML copy/close buttons live in the external ShowMeTheXaml template and stay unnamed — a
  dependency limitation, recorded here). Sample: severity/status separated (no more "Resolved"
  severity or "Confirmed" status; the detail combo loses the Confirmed item), numbers reconciled
  (12 critical + 35 soft = 47; the card now reads 35), "Run check"/"New check"/"Check scope" →
  clash search wording, "Ignorings" → "Ignored" (F7-UXW-02/03/05/06). Demo brand unified to
  Crystal.UI with three TFMs and v1.4 demo data (F7-UXW-04/11). Template failure snackbars are
  generic (F7-UXW-09, also in the results window from 7-B). Culture recipe sets both cultures with
  the split explained (F7-I18N-01); the unlocalized command/icon texts are scoped in the doc
  (F7-I18N-02); the template UI stays English-only by design and says so (F7-I18N-03 — bound via
  CrystalStrings will follow with the template's own localization decision in 7-D if ever);
  percent guard test (tr-TR %50) (F7-I18N-04); three translation fixes (F7-I18N-05); the
  localization guard now also pins the shipped Window.xaml caption bindings (F7-I18N-06 — a
  materialized-window check would race the process-wide template parse); regional alias table
  (F7-I18N-07). DataGrid corner: localized name (new DataGrid.SelectAll string) + keyboard focus
  with focus visuals (F7-A11Y-06). PopupBox.ToggleAutomationName DP + template binding
  (F7-A11Y-07). A11Y-FOCUS count wording deferred with 7-D docs pass (F7-A11Y-08/F7-DOCS-08 stay
  open — the 212+11 clarification did not land in this slice). Released as 1.5.0.

#### Slice 7-D (product, release hardening and upstream) — released as 1.6.0 (tag run 51442841134)

- F7-PM-02 (P1): the three CrystalStrings properties removed in 1.3.6 are restored as `[Obsolete]` aliases — executed, not the SEMVER-exception route; F7-PM-11: the snapshot pins obsolete messages. F7-PM-03: SEMVER.md records the forward rule (observed-behavior changes are features → MINOR) and closes the 1.3.6 exception explicitly.
- F7-PM-04: CountToVisibility/BooleanAnd/BooleanOr converters obsoleted (their ToVisibility twins were already obsolete); their tests removed. F7-PM-05/09: plannable support window (newest 1.x, at least 90 days, no LTS) in SUPPORT.md and ROADMAP.md; the stale SetTheme/Show known-issue retired (now measured). F7-PM-06: verified already softened in 6-D (fit-for-Revit wording) — no claims to retract. F7-PM-07: README About leads with net48/net8/net10 + Revit hosts. F7-PM-08: human release summaries wired (`docs/releases/<version>.md` prepended to the release body when present; first used for 1.6.0 — after un-ignoring the folder, see f48f477).
- F7-OPS-01: `--clobber` dropped from the release upload. OPS-02: publish.yml verifies build attestations and SBOM presence before pushing. OPS-03: upload-artifact pinned by SHA (ci locks step, gen-locks). OPS-04: RELEASE.md corrected to the actual `::error::` + continue-on-error semantics (pack tag checks verified matching). OPS-05: the CodeQL check ("Analyze C#") is now required by the branch ruleset; creating the pull_request rule through the API was rejected in four parameter shapes (422) — UI-only remainder. OPS-07/QA-07: the vulnerability scan derives projects from the tree (template content excluded: its pinned package is unpublished by design, covered via TemplateHost); coverage TFM attribution comes from the report path with disagreement failing the gate. OPS-12: retention-days 14 on the locks artifact (test-results already had it).
- F7-UP-01: `upstream-v1.0.0` force-moved a6ff86f → db199fa, recorded in docs/UPSTREAM.md. UP-02/F7-PM-10: full ISC (Lucide) + OFL 1.1 (Inter/Comfortaa/Geist Mono) texts packed as LICENSE-THIRD-PARTY.txt in both packages; the templates package now credits the upstream author. UP-03: CODE_OF_CONDUCT confidential reports route to private vulnerability reporting. UP-04: PR template lists the four CI gates. UP-08: issue-template config links the security policy. UP-09: README fork blockquote lists audit rounds 6–7 in all 13 READMEs (link parity preserved).
- F7-PERF-02: absolute 500 ms per-window ceiling beside the proportional budget. PERF-03: ThemeManager.SetTheme switch (250 ms), first PackIcon geometry parse (1000 ms / 24 kinds) and real CrystalWindow Show (2000 ms) budgets added.
- F7-QA-03: dialog templates apply and render in every scheme; exempted control shapes pinned (window-derived = CrystalDialog/CrystalErrorDialog/CrystalWindow; no generic-open or constructor-bound framework elements today); focus-guard exemptions pinned verbatim. QA-05: every control renders in HighContrast. QA-06: sample/template baseline lists derived from their folders. QA-08: the resource guard covers every reference (no longer Crystal.*-only) and ignores doc-comment mentions. QA-09: inventory recurses sub-folders and nested directories; the committed-`.actual.png` assert was dropped because golden tests write actuals into the working copy during the same run (false positive on any golden failure). QA-10: the namespace test also parses a converter and a CrystalStrings static through the crystal: prefix. QA-11: PART_ contract over realized visual trees, with open-only parts (DialogHost card transforms/popup content, PopupBox popup content) excluded for stated reasons. QA-14: contrast state pairs derived from scheme keys (flat base brush required).
- F7-ARCH-05: DialogHost async API (`CloseAsync`/`GetDialogSessionAsync`/`IsDialogOpenAsync`; sync primaries obsoleted). ARCH-06: 12 dead internal files deleted; two auditor false positives verified in use and kept (AssemblyTextFileReader via PackIconDataFactory, VisualPresentationExtensions via TabStripScrollViewer). ARCH-07: palette collection cycle-guarded at both sites. ARCH-09: one clipboard retry policy (`Internal.ClipboardCopy`) shared by dialogs and DialogHost; ComboBox/PropertyChangeNotifier catches narrowed. ARCH-10: `_isInitialized` set only after successful registration. ARCH-14: drawer shadow fade honors reduced motion.
- F7-DSGN-03: palette brushes defined statically in Light/Dark schemes (code generation now only fills gaps). DSGN-04: verified token/DP-driven already. DSGN-05: generated `Crystal.Radius.PopupBox` key replaces the template literals. DSGN-06: verified complete (no EaseMode literals remain outside token definitions). DSGN-07: `StrokeThickness="1.5"` literals bound to `Crystal.Icon.StrokeThickness` (5 sites). DSGN-08: verified DP-driven (TemplateBinding IconSize). DSGN-09: `Crystal.FontSize.Xs` (11) across the demo (31 sites); sample 28pt headings now use `Crystal.FontSize.Display`. DSGN-10: no brush-to-brush aliases exist in the schemes (aliasing is palette-level same-name scales); the generator emits an alias section if any appear. DSGN-11: verified already scheme-correct via palette keys (shared Neutral.8 thumb gray by design; Neutral.5 separator follows the scheme).
- CI iterations in this slice: snapshot/golden refresh after the first test run (385 net8 tests); the HC smoke exposed an implicit TabStripScrollViewer style carrying OverridesDefaultStyle, then the Generic.xaml theme dictionary forwarding implicit styles based on OverridesDefaultStyle setters (threw on theme swap with an open window) — fixed by dropping the implicit setter and switching ThemeInfo to None (Generic.xaml is now inert; documented paths merge CrystalTheme, so nothing changes for consumers). The first 1.6.0 release body missed the human summary because the stock `[Rr]eleases/` ignore pattern swallowed docs/releases/1.6.0.md; the folder was un-ignored and the release re-cut at f48f477.
- Round 7 is closed except the external blockers carried from round 6: NUGET_API_KEY (F7-PM-01), the immutable-releases UI toggle, the pull_request ruleset rule (UI-only), second maintainer/signing (F7-UP-05), the navigation UIA toggle pattern (needs a keyed ToggleButton style based on the ghost button style — not the implicit one, see 7-A), template UI localization (English-only by design), and the XamlDisplay copy/close buttons (external ShowMeTheXaml dependency).
