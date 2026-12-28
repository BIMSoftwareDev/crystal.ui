# Migrating to Crystal.UI (BIMSoftwareDev fork)

A guide for a project that already used upstream
[andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) 1.0.0
(the `Crystal.UI` package), or that is moving from its own styles to Crystal.UI.

## 1. Moving from upstream `Crystal.UI` 1.0.0

The namespace (`Crystal.UI.*`), the XAML schema (`http://schemas.crystalui.dev/xaml`)
and the resource keys (`Crystal.Brush.*`, `Crystal.Radius.*`, `Crystal.Spacing.*`) in the fork
**have not changed** — no XAML edits are required.

1. Replace the package in `csproj`:

```xml
<!-- before -->
<PackageReference Include="Crystal.UI" Version="1.0.0" />
<!-- after -->
<PackageReference Include="BIMSoftwareDev.Crystal.UI" Version="1.41.3" />
```

> **Not yet on nuget.org:** until first publication, restore the `BIMSoftwareDev.Crystal.UI.*.nupkg` from the latest GitHub Release via a local feed (see the NuGet section of the README).

2. If the project uses the library from source (for example, a Revit plugin next to
   the repository), reference the project and do not pack the library:

```xml
<ProjectReference Include="<path-to-a-crystal.ui-checkout>\src\Crystal.UI\Crystal.UI.csproj" />
```

3. Leave `App.xaml` with `<crystal:CrystalTheme Theme="Light" BaseRadius="6" />` as it is —
   the composition of `CrystalTheme` and its properties are the same. For Revit (there is no WPF
   `Application`) put `CrystalTheme` into `UserControl.Resources` / `Window.Resources` —
   the recipe is in [REVIT-PLUGIN.md](REVIT-PLUGIN.md).

4. Run `dotnet build` and **check the warnings**: the fork enabled
   `<Nullable>enable</Nullable>` and adjusted the annotations (see section 2).

### What changed in behavior

| Area | What changed in the fork |
| --- | --- |
| `Crystal.Brush.Overlay` / `DialogHost` | The dialog overlay takes its color from the `Crystal.Brush.Overlay` token instead of a hard-coded `#000000`. In Light the look is unchanged, in Dark it matches `DrawerHost`. If your style sets `OverlayOpacity` — reduce it to `1`, the transparency is already in the brush. |
| `Crystal.Brush.Destructive.Text` | A new token for destructive text/icons on a surface (CheckBox, ComboBox, Menu, PasswordBox, RadioButton, TextBox, Window). When overriding the brand, define it both in the theme and in the palette. |
| `Logo` | In the default style `IconTemplate` = the built-in `CrystalLogoIcon`; previously `Logo` without an explicit `IconTemplate` failed on load. If you have your own `IconTemplate` — it takes priority. |
| Localization | Dialog, Actionbar, ComboBox, DataGrid and ProgressControl texts come from `Crystal.UI.Localization.CrystalStrings` (the neutral resource is English with 20 satellites — `Strings.ru.resx` among them — resolved by `CultureInfo.CurrentUICulture`). If you changed these texts via reflection or by overriding the control template — override `CultureInfo` or the template, as before. |
| `Nullable` annotations | Public members got more precise `?`: `RelayCommand` accepts `object?` in `Execute`/`CanExecute`, `ShadowConverter.Convert(Elevation)` returns `DropShadowEffect?`, `WillSelectNavigationItemEventArgs.CurrentNavigationItem`/`NavigationItemToSelect`, `WillSelectNavigationItemCallbackAsync` and the property of the same name allow `null`. Code under `#nullable enable` may get new warnings — a hint, not a break. |
| `ShadowOpacityMaskConverter` | Returns `null` when there is no shadow (previously a `NullReferenceException` was possible). |
| Package | `PackageId` is `BIMSoftwareDev.Crystal.UI`, `GeneratePackageOnBuild` is off: `dotnet pack` must be called explicitly. |

### Upgrading from 1.1.0 to 1.2.0

The default UI language is **English** now (it was Russian in 1.1.0) — the one deliberate exception to the
"no breaking changes in `1.x`" rule (see [SEMVER.md](SEMVER.md)):

- An application that relied on the Russian default sets the culture once at startup:

  ```csharp
  CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
  CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture;
  CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;
  CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
  ```

- `ru-*` cultures keep Russian: the satellite `Strings.ru.resx` is still matched by the culture fallback.
- Cultures without a satellite (`uk-UA`, `kk-KZ`, …) now get English instead of Russian.
- `CrystalWindow.ShowPinButton` is on by default — a pin toggle in the window header bound to
  `Window.Topmost`; set `ShowPinButton="False"` to hide it.

### What each release changed (newest first)

- **1.41.3** — PATCH with no public API or consumer-visible change and no consumer action required: this train hardens only the release machinery (the bump classifier now reports metadata-segment retargets and interface-inheritance gains instead of passing them silently, CI gate totals derive from the pinned test lists, and the publish-or-pause triggers gained checker enforcement). If you only consume the packages, upgrading is optional; nothing in your XAML, code or package references needs to change.
- **1.41.2** — No action needed: no public API changes. This is a detection-layer release (CI gates and test coverage only); projects pinned to 1.41.1 upgrade without code changes.
- **1.41.1** — No action needed: no public API changes. Behaviour is tightened in edge cases only: `ThemeManager.SetTheme` now throws `ArgumentOutOfRangeException` for undefined `CrystalThemeVariant` values instead of silently rendering Light, and `DrawerHost` focus restore falls back to the host when the opener died while a modal drawer was open; projects pinned to 1.41.0 upgrade without code changes.
- **1.41.0** — Behaviour tightening: `RelayCommand.Execute` now respects `CanExecute` and `RaiseCanExecuteChanged()` is new; `PopupBox` will not open while disabled and closes on disable; negative `Badge` `MaxValue`, negative snackbar durations and non-finite corner radii/content heights are now rejected instead of silently misbehaving — audit bindings that relied on those sentinel values.
- **1.40.1** — No action needed: PATCH with no public API or behaviour change. Projects pinned to 1.40.0 upgrade without code changes; the release adds High Contrast visual-regression goldens, a one-time trace when HC palette synthesis engages, a reconciled `CrystalThemeKeys` classification table (517), and governance documentation (see `docs/A11Y-FOCUS.md` step 5 for reduced-motion re-creation and the manual-pass log).
- **1.40.0** — No action needed: no public API removals and no XAML changes. One build change to know about: generated Revit plugin templates now use `LangVersion` 12 for the net8 and Revit 2024 (net48) variants, so the .NET 8 SDK suffices where a .NET 9 SDK was previously required; existing generated projects keep their own csproj and are unaffected unless regenerated.
- **1.39.0** — No action needed: no public API removals and no XAML changes. Icon geometries are now kept in a bounded 512-entry cache (evicted kinds transparently re-parse on next use), shadow masks quantize to device pixels so sub-pixel resizes reuse the cached blur mask, and the release SBOM resolves dependency licences fail-closed; otherwise only test and CI gates changed.
- **1.38.0** — Accessibility and behaviour release: unnamed PackIcon, PackIconContainer and Logo peers are now silent instead of announcing their kind name — set an automation name explicitly on instances that must stay informative. `PackIcon.SpinDuration` values are clamped to the 0.05-3600 second range (non-finite values are rejected) on both icon controls, and Badge `CornerRadius` components are sanitized instead of reaching the renderer unchecked. The Snackbar close button announces "Close snackbar" in the neutral culture and carries that text as its default tooltip, and the ComboBox clear buttons gained matching tooltips; the Banner peer name follows the new localized `Banner.NameFormat` key. `ExpanderAssist.IsAnimated` and `ExpanderAssist.AnimationDuration` are obsolete and never had an effect (the template animates from the `Crystal.Motion` tokens) — remove uses ahead of the 2.0.0 removal. Switching `PopupBox.PopupMode` while open no longer closes the popup through the capture release. Gate totals now 693/642/619; the snapshot-only inventory is 197.
- **1.37.3** — Release-integrity and hardening patch: the NuGet confirm step forgives only a proven missing key (empty/unknown push outcomes now fail closed), the SBOM derivation shape and the contrast-audit WARN/coverage counts are pinned exactly, manual publish attests the SBOM too, and docs/RELEASE.md documents the immutable-releases migration. Throwing hint-proxy builders are skipped (traced), coalesced theme requests survive the settle window and are traced when discarded by a failed switch, accordion registration is lazy with snapshot peer collapse, the PopupBox template-swap window defers opens correctly, the TreeView retry hook drops detached sources, binding-driven Banner closes run CloseCommand, Tag/Banner peer names use TextBlock text, and the default template variant is documented as the 2025.5/2026.5 build with Revit 2027 on --revit2027. Gate totals now 672/621/598; the snapshot-only inventory is 203.
- **1.37.2** — Template and sample wording: the soft-clash severity grade is now `Minor` (was `Needs review`) in the template stub, the sample and the demo rules editor — update any code matching on the old string; a cancelled search's pane Status now matches its snackbar's first sentence on both entry paths, the already-running/Revit-busy warnings are two sentences, the results window title is plain `Clash search results`, the rescan fallback reads `Reopen the search from the clash pane.`, and the sample detail window's `New` tag is Neutral like every results status. `MathConverter` and `BrushOpacityConverter` now return `Binding.DoNothing` for null, non-numeric, overflowing or non-finite operands instead of throwing. Bound numbers in comma-decimal cultures follow your culture only when you also set the root element's `Language` (for example to de-DE) — the localization recipe now says so explicitly; the README quick-start now leads with the not-on-nuget.org-yet note.
- **1.37.1** — PATCH release, guard and measurement hardening with no public API or token changes: literal-site inventories (CornerRadius, KeyTime, Duration zero and PackIcon fixed boxes) replace per-file counts, the icon-size guard covers every theme file with the menu chevron tokenized to Crystal.Icon.Size.Xs, Metrics liveness covers all 129 keys with a both-ways-pinned demo-only list, StaticResource use of Crystal.Radius tokens is banned in templates, coverage floors ratchet to 60.0/57.0/56.5 percent with a checker margin assert, the input goldens and docs/4.png refresh to current renders with always-written CI actuals, workflow extraction globs every workflow file, the net48 smoke asserts the exact dll set, and both SHA-512 bindings gain committed replay tests. Nothing was removed and no automation names changed.
- **1.37.0** — MINOR release, behaviour hardening with one additive string: fault isolation is completed on the remaining close/toggle paths (a throwing CanExecute reads as refusal; PopupBox toggle/transition raises, the SideNavigation WillSelect stage, and Badge, SnackbarMessage, TreeViewAssist and DataGridAssist raises/commands are traced and processing continues), a reentrant DialogHost session.Close(result) during Closing dispatch now wins over the outer close parameter (parameterless cooperative closes still keep the outer result), a failed theme repair is retried at the next SetTheme even for the already-active variant, the fallback theme registers without selecting so it cannot clobber a coalesced pending switch, and the Snackbar live region scopes to the message text. New string: `CrystalStrings.BannerClose` (`Banner.Close`, all 21 languages) — the Banner close button now speaks it instead of the dialog close string, so pin that automation name deliberately if your UI tests match on it. Nothing was removed.
- **1.36.0** — MINOR release, no public API change (snapshot unchanged): consumer-observable behaviour fixes — PackIcon glyph sizes now follow the Crystal.Icon.Size.* tokens so a consumer token override re-sizes glyph and container together, Banner's polite live region scopes to its content grid instead of the whole subtree including the close button, repeated theme applies no longer rewrite motion durations, hint-proxy lookups are lock-free snapshots, and dead accordion groups are swept on unload and on map touch; plus guard, test and documentation corrections (round-17 slice 17-D).
- **1.35.2** — PATCH release, no public API or consumer behaviour change: rendered-fidelity and documentation corrections only (README demo screenshots regenerated from the current goldens behind a byte-parity guard, sample previews and screenshots aligned with the live windows' chrome, grid, ordering and pair-card headers, the demo Input hint unclipped, docs index and localization recipe completed, Polish/Japanese translation defects fixed, and the Revit guide's theme-cost, busy-state, porting-seam and LocalFeed passages corrected).
- **1.35.1** — PATCH release, no API or consumer behaviour change: release-pipeline integrity only (publish confirm binds the local artifact hash on the live path, SBOM template derivation fails closed on missing or malformed versions, workflow bash blocks and the release-asset verifier are parse/test-gated in CI), end-to-end checker execution tests, and a template warning fix (CS0420 in the generated handler). Regenerate the plugin project or port the `_disposed` declaration and `Volatile.Read` lines if you want warning-free builds; nothing else to port.
- **1.35.0** — MINOR release, behaviour hardening with no public API change (snapshot unchanged; nothing removed, no new tokens): `PopupBox` opened before template application survives realization when the popup part exists; `TreeViewAssist` pending selection earns a fresh frontier pass after `ItemsSource` replacement; Actionbar/Tag/Snackbar close-path subscriber faults are traced instead of escaping; a throwing `CrystalWindow` banner configure keeps the previous banner armed; themes registered mid-switch are repaired to the committed variant; the obsolete numeric converters parse their parameter invariantly. Port consciously only if you relied on faults escaping close paths or on replace-and-stay-latched TreeView behaviour.
- **1.34.0** — MINOR release: additive API (`Crystal.Icon.Size.Xxs/Lg/Xl` tokens with `CrystalThemeKeys.Sizes.IconSizeXxs/IconSizeLg/IconSizeXl` constants, `HintProxyFabric.UnregisterBuilder`; nothing removed) plus behavior changes to port consciously: `CrystalTheme` affinity setters now throw when called off the owning dispatcher (marshal theme configuration to the UI thread); nested `ThemeManager.SetTheme` requests coalesce to the newest pending switch instead of recursing; `CrystalStrings.Get` throws on whitespace or missing keys instead of echoing the key; the shared-dictionary cache is process-wide LRU with a bounded copy depth; numeric converters follow the binding culture. Template consumers: regenerate the plugin project or port the instance search-handler construction, the injectable scan-service parameter (defaults to the simulated service) and the first-sentence Status strings. Library consumers need no other migration steps.
- **1.33.1** — No API or behavior change: the release checker (`tools/bump_version.py --check`) is hardened (single-step/train enforcement, probed `published` stamps, current-train expiry vs today, PATCH-additions and unnamed-deprecation gates, errata-subsection substance, comment-stripped theme-key diffs, default PERF run verification) and the Revit plugin guide snippets now match the shipped template (constructor injection, disposed double-check plus `DisposeEvent`, idempotent theme-sync Attach, no `SearchWiring`); template README/manifest/lock-file instructions are corrected. Upgraders: nothing to change in code; for `--locked-mode` restore add `RestorePackagesWithLockFile` before the first restore (see docs/REVIT-PLUGIN.md).
- **1.33.0** — MINOR release, additive only (two new padding tokens and their `CrystalThemeKeys.Paddings` constants; nothing removed, no behavior change beyond equal-value tokenization). New tokens: `Crystal.Padding.TextBox` (6,0) and `Crystal.Padding.TextBox.Textarea` (6,8) replace the space-form padding literals in the TextBox/PasswordBox styles, and the Window logo margin now uses `Crystal.Margin.Right.Sm`. If you copied the stock XAML styles, port those three setter/attribute lines deliberately; nothing else needs migration. The rest of this release hardens measurement guards (nested-complete coverage inventory, folder-qualified golden drift allowlist, row-anchored PERF checks) with no consumer action.
- **1.32.0** — MINOR release: one additive protected override (`PopupBoxAutomationPeer.GetNameCore`, snapshot addition only, nothing removed). Behavior changes to port consciously: a PopupBox whose template lacks PART_Popup now reverts a programmatic IsPopupOpen=true instead of phantom-opening; a pending TreeView selection whose target is absent restores its frontier expansions on exhaustion (the tree settles collapsed, still armed for late data); close-path handlers and commands on Tag, Banner, TabAssist, DialogHostControlBase and Snackbar, CrystalWindow banner callbacks, SideNavigation item setters and spinning PackIcons are fault-isolated or correctly detached as described in the CHANGELOG; the Snackbar announcement cycle no longer breaks Title/Content bindings and the toast host no longer nests a second live region. Library consumers need no code migration steps beyond reviewing any handler that relied on throwing out of a close path.
- **1.31.0** — MINOR release: one additive public property (`CrystalStrings.TextBoxCharacterCounterFormat`; snapshot addition only, nothing removed). Template consumers porting the generated files must update two internal seams: `ClashSearchHandler.TryRaiseFor` now returns `RaiseOutcome` instead of `bool`, and the `SearchWiring`/`SearchLogPath` statics are replaced by constructor injection (PluginApplication → provider → view → ViewModel) — regenerate the plugin project or port those wiring lines. Template window title/legend text and the unavailable-vs-busy reporting changed accordingly. Library consumers need no migration steps.
- **1.30.2** — patch release with no consumer-facing API changes: release governance was hardened (the snapshot classifier now catches breaking additions and header changes, deprecations no longer false-fire as removals, breaking headings must name what was removed with bullets, removed theme keys are gated, MIGRATION bullets must be ordered and substantive, the publish-or-pause decision at 12 re-forgiven trains is enforced from the next MINOR train, and the 76 promised 2.0 removals are inventoried in `docs/2.0-REMOVALS.md`); a missing localization key now fails loud in debug builds. No migration steps are required for existing code.
- **1.30.1** — patch release with no consumer-facing API or behavior changes: measurement and QA guards were hardened (golden bottom-band comparison, counter-agreeing CI gates, Dark smoke coverage, comment-aware text scans, Dark/HighContrast theme budgets) and the coverage inventory was honestly renamed to name-referenced; no migration steps are required.
- **1.30.0** — behavior corrections around closing (no API removals; one additive protected override `CrystalDialogBase.OnClosing`): `DrawerOpened` now means "opening finished" and `DrawerClosed` also fires on transitions-disabled closes, so code sequencing on these events should expect the later, complete timing; `Tag.Close()` and `TabAssist.RequestCloseTab` no longer report a close that did not happen (a TabAssist close command must remove the tab itself to count as closed; `AutoRemoveOnClose` defaults to true); a refusing close command now vetoes Banner/Tag/Snackbar/DialogHostControl closes, and Banner `IsOpen=false` is vetoable via `Closing`; DialogHost sessions report `IsEnded` only after the close commits; `CrystalDialogBase.Result` after a vetoed close stays `Canceled`; sortable column headers show a keyboard-focus cue; in dispatcher-less (e.g. Revit) hosts, wrong-thread `SetTheme`/`Register` calls now throw instead of only tracing.
- **1.29.1** — SBOM-only correction: the 1.29.0 SBOM font component versions/purls were garbled by a decoding bug in the pack step; the corrected asset parses them from the TTF name tables (Inter keeps its git build suffix). No API, behaviour or resource changes.
- **1.29.0** — template users: the cancelled-search message and simulated stub names are reworded (no results are claimed searched when cancelled; dimensions are spaced with units). Library consumers: pin tooltips are shortened to a parallel pair and the pin toggle gained the stable name `CrystalStrings.WindowPinName`; new `Crystal.Margin.Horizontal.Dp2`, `Crystal.Margin.Left.Dp10` and `Crystal.FocusVisual.*` tokens exist (template literals now follow them); the Templates package no longer packs the third-party texts and the library nuspec licence expression is composite `MIT AND ISC AND OFL-1.1`. No resource-key removals or API breaks.
- **1.28.0** — template users: the pane now keeps your sets/tolerance/results across hide-show and dock-float cycles, and a stopped plugin's handler is disposed and reported as unavailable instead of "Revit is busy". Library consumers: five new directional margin tokens (`Bottom.Dp6/Md/Xl`, `Top.Xl`, `Right.Xl`) with `CrystalThemeKeys` constants, and the `crystal:` prefix now resolves `Crystal.UI.Windows.Options`. A cyclic merged-dictionary graph inside a theme snapshot now fails with rollback instead of crashing the process. No resource-key removals or API breaks.
- **1.27.0** — template users: if you copied `ClashCsvExport.cs` into a generated plugin, a null field previously crashed the CSV export and now exports as an empty field; the formula-injection guard also catches `=`/`+`/`-`/`@` markers behind leading blanks. `PendingRaiseQueue.Remove` now matches by reference. Library consumers: no API, XAML or resource-key changes; a package bump is optional unless you regenerate or refresh the template sources.
- **1.26.0** — DialogHost users: `OpenDialogCommand` no longer swaps content under an open dialog (CanExecute false while open; direct execution throws InvalidOperationException like Show). Custom `ISnackbarMessageQueue` implementations must add `PauseScope()`. TreeView pending selection now stays armed for late-arriving data instead of rolling back after a fixed pass budget; PopupBox toggle names follow ToggleContent changes; a Snackbar PauseScope taken during snackbar pairing now holds. No XAML/resource-key changes.
- **1.25.1** — no consumer action: SBOM-only correction (the Templates dependency-graph entry in the 1.25.0 SBOM concatenated two purls into one string; fixed). Library, templates and API are unchanged from 1.25.0; a package bump is optional.
- **1.25.0** — governance/docs release with one consumer-visible template text change. Template-generated projects: the completion Snackbar and CSV disclosure wording changed (see CHANGELOG) — port the `ClashPaneViewModel.cs` / `ClashCsvExport.cs` lines deliberately; a package bump alone does not update copied template sources. Library API and visuals are unchanged; the SBOM's Lucide attribution is corrected. No migration action for library consumers.
- **1.24.1** — no consumer action: no public API, XAML or behaviour change; CI/release pipeline hardening only (checked template-smoke commands, exact release asset-set asserts and live-push probes in the tag flow, LogicTests trx-counter gates on Windows and Linux, wider PERF currency/budget guards). A package bump is optional.
- **1.24.0** — template-only behaviour fixes; the library API and visuals are unchanged. Regenerated projects pick up the pane re-arm after unload/load, the dispatcher hop for off-thread phase-2 entry, observed search launches, and inputs disabled while busy. **Already-generated projects do not pick these up by bumping the package pin** \u2014 the template sources are copied into your project; port them deliberately (regenerate-scratch/diff/port per "Upgrading a generated plugin" in [REVIT-PLUGIN.md](REVIT-PLUGIN.md)). No library migration is required.
- **1.23.0** — no breaking API change, but two observable behaviours changed. Rail toggles no longer announce raw icon-kind identifiers (e.g. "Accessibility") and are never unnamed: items without a label or an authored icon name now announce the localized generic "Navigation item {0} of {1}" (new `CrystalStrings.NavigationRailItem`, all 21 languages) \u2014 set `Label` for a meaningful name. A selected navigation item that becomes non-selectable at runtime now clears the selection instead of staying selected-but-disabled. Everything else needs no action: DialogHost closed-handler isolation, TreeView ancestor-only expansion with rollback on give-up, cross-tick empty-state announcements, INotifyCollectionChanged item observation, and motion-refresh notification after completion.
- **1.22.0** — additive only, no breaking surface change: new `CrystalThemeKeys` constants (Tag/Banner brushes, display palette shades, `Dp2`/`Dp6` margins) need no action. Two observable texts changed: routed command texts now come from `CrystalStrings` at first use (set the culture before touching the command; a later switch does not re-read them — bind `MenuItem.Header` explicitly in that case), and the ComboBox/DataGrid empty defaults are now sentences ("No results found." / "No data to display.") in every language. Errata: the 1.18.0 dead-token removals (six keys/constants) are recorded in the 1.18.0 CHANGELOG section and the narrow dead-token exception in `docs/SEMVER.md`; they stay removed. Also in 1.22.0: Banner metric tokens now resolve via `DynamicResource`, so a runtime theme retune takes effect; the elevation hint is held weakly and automatic motion refresh marshals to the theme's dispatcher, announcing only on success; new public property `CrystalStrings.SnackbarCloseCommand`; template-generated projects get culture-correct completion formatting and a pane empty state.
- **1.21.1** — no consumer-facing API or behavior change and no action required when upgrading: the icon index parser is now buffered internally with identical results, and the remaining changes are test/CI gates, PERF recording and documentation.
- **1.21.0** — behavior changes, plus one breaking change and two further breaking-shaped behavior changes (the next two items): `SnackbarMessageQueue` and `DialogSession` are now sealed (subclassing them no longer compiles; `DialogSession` already had only an internal constructor). Also note: `DialogHost.Show` cancellation now throws `OperationCanceledException` instead of completing with null; `ProgressControl.CancelButtonContent` defaults to null (the localized caption is resolved at the template part — code reading the property for the caption string now gets null); `NavigationRail` skips invalid items with a trace warning instead of throwing, and no longer writes a synthesized name into `Label`.
- **1.20.0** — template-only behavior fixes; the library API and visuals are unchanged and there is nothing to migrate. Regenerated projects pick up the click-time input snapshot, duplicate-entry ignore and dead-first teardown. One note: tolerance text that the display format would change (e.g. 10.00004) is now kept as typed and searched as typed. A package bump alone does **not** update the copied template sources in an already-generated project (only the library pin moves): regenerate the same variant to a scratch folder, diff the template files (ViewModel, handler, raise queue, pane view/code-behind, results window, `PluginApplication`, tolerance helpers) and port deliberately \u2014 see "Upgrading a generated plugin" in [REVIT-PLUGIN.md](REVIT-PLUGIN.md). Already-generated projects keep the pre-1.20 defects (duplicate-abort, live-field snapshot, cancel resurrection, off-thread faults) until ported (round-13 F13-CON-01).
- **1.19.1** — test-infrastructure and docs release: no library API or visual change and nothing to migrate; carries the parallel-CI testing pass (template ViewModel tests on the net10 leg, raised coverage floors) after 1.19.0 and ships the round-12 audit report.
- **1.19.0** — Template default is now .NET 10: `dotnet new crystal-revit-plugin` without flags generates a `net10.0-windows` project (Revit 2025 API packages 2025.4.60), for the current .NET 10 Revit hosts (2027, 2025.5, 2026.5). Action for upgraders generating a NEW plugin: for a Revit 2025 / 2026 host that runs on .NET 8, pass `--net8` (new flag); `--net10` still works and now spells the default; `--revit2024` and `--revit2027` are unchanged (precedence `--revit2027` > `--revit2024` > `--net8` > `--net10`). Already-generated projects do not change — retarget their `TargetFramework` manually (and rebuild) if you move a plugin between runtimes. The library package itself is unchanged. Errata (recorded in 1.25.0, F13-PM-08): this release also extracted the template's CSV export and raise queue into `ClashCsvExport.cs` / `PendingRaiseQueue.cs` (behavior unchanged; completed in 1.20.0).
- **1.18.0** — Spacing-token completion and dead-token cleanup. New directional margin tokens (`Crystal.Margin.Left/Top/Right/Bottom.*`, also as `CrystalThemeKeys.Margins` nested constants) cover the on-scale gaps, and the previously dead `Crystal.Margin.Sm/Lg`, `Crystal.Padding.Control`, `Crystal.Icon.StrokeThickness.Thin`, `Crystal.Shadow.Color` and ToolTip delay tokens are now wired — tooltips therefore show after 100 ms and stay for 12 s instead of the WPF defaults (500 ms / 5 s). Six tokens with no rendering proof were removed with their constants (`Crystal.FontFamily.Brand`, `Crystal.Motion.Shimmer`, `Crystal.Easing.EaseInOut`, `Crystal.Easing.ComboBox.Chevron`, `Crystal.Menu.Popup.MaxHeight`, `Crystal.Badge.MinHeight`): if your XAML referenced one by key it now fails fast with a missing-resource error instead of silently doing nothing (`MenuAssist.MaxDropDownHeight` still defaults to 380). Everything else is internal: the contrast audit pins all 222 HighContrast mappings and names its 82 exemptions, the pt-PT string pin is completed, and the docs (MIGRATION accuracy, RELEASE order, README audit rows, A11Y checklist, severity legends/previews) were brought up to date.
- **1.17.0** — Release-pipeline and test-guard hardening; no library API or visual changes. Consumer-actionable: the release SBOM (CycloneDX asset) changed shape — own-package purls/bom-refs are now lowercase (`pkg:nuget/bimsoftwaredev.crystal.ui@<version>`), file components carry bom-refs, a `dependencies` graph is emitted, and embedded components carry purl/version/hash/supplier/copyright. Update any SBOM tooling keyed on the old mixed-case references. The tag pack job is split so only the release step holds write credentials (no consumer action). Everything else is internal: snapshot-generator rendering, built focus-guard setter evidence, the every-version MIGRATION gate and the PERF currency guard in `tools/bump_version.py --check`.
- **1.16.0** — Theme lifecycle and navigation hardening. Consumer-actionable items: (1) `ThemeManager.SetTheme` failure semantics changed — if any registered theme fails to apply the new variant, the switch is aborted and rolled back, `Theme` stays unchanged and `ThemeChanged` is not raised (previously it flipped and announced with the failed theme left behind). (2) A `PopupBox` whose toggle shows text no longer gets the generic "More actions" automation name; the name now comes from the visible text (Label-in-Name) — update anything that addressed the toggle by the generic name. (3) `CrystalThemeKeys`: 31 constants moved to correctly named homes (`Fonts.Size*`/`Weight*`, new `Margins`/`Windows`/`Easings`, `Strokes.IconStrokeThickness*`, `Paddings.ToolTip*`); the old members remain as `[Obsolete]` aliases (removal in 2.0) — switch to the new names to silence warnings. (4) HighContrast modal scrim is now black at 0.5 like Light/Dark instead of `WindowTextColor`. Everything else is internal: scheme-keyed shadow caching, SRD cycle/bounds fixes, converter dedup, funnel gating and `IsSelected` reconciliation in `SideNavigation`.
- **1.15.0** — Navigation and template hardening. Two consumer-actionable changes: (1) `WillSelectNavigationItemCallbackAsync` now follows its documentation — return `false` to cancel the selection (the implementation previously did the opposite; flip callbacks that returned `true` to veto). (2) Regenerate Revit plugins from the template: the shipped tolerance validation rejected every finite value, so searches could not start. Everything else is internal: the navigation toggle re-assert no longer freezes `IsChecked`, rapid toggles during an async veto are serialized, programmatic selection no longer crashes when `NavigationItemSelectedCommand` is unset, and rail items with element/image icons get synthesized automation names.
- **1.14.1** — Documentation only: the round-11 audit report (`docs/AUDIT-2026-12-round11.md`). No code changes.
- **1.14.0** — Guards and docs alignment: the Light tab indicator meets 3:1 (`Coral.4`) behind a 223/223 contrast parser; severity wording is unified (`Critical` / `Needs review`, pane tag colors by severity, "Soft · under X mm" rule tags); `AbortSearch` separates the short Status fragment from the full Snackbar sentence; the pin toggle name follows its state; `CrystalThemeKeys` is completed (31 additive constants). No breaking changes. SearchHint uses a single ellipsis glyph in all 21 cultures, and the HighContrast overlay scrim follows `WindowTextColor` (a literal scrim since 1.16.0). (At 1.14.0 this unification covered the sample and template; the demo page followed in 1.22.0.)
- **1.13.0** — Template hardening: generated plugins marshal handler faults through a captured Dispatcher, queue raises per-entry, release queued busy on pane teardown, reject non-finite and same-set tolerance input, log per plugin assembly (`%LOCALAPPDATA%\\<AssemblyName>\\clash-search.log`), harden CSV export and label stub results as simulated. Library API and visuals unchanged. Combined template flags now resolve with precedence `--revit2027` > `--revit2024` > `--net10` (`NetFrameworkShims.cs` no longer leaks into `--revit2027` output), and `CaptureInput` fails fast on an invalid tolerance.
- **1.12.0** — Navigation toggles are the selection input (`IsChecked` re-asserts from `IsSelected` on cancel/veto/re-click, so screen readers no longer hear a diverged toggle state); rail items synthesize names from their icon when `Label` is empty; `ComboBoxItem` selection has a fill; window header command containers are no longer tab stops; Slider ticks honor `Padding`; `TreeView` virtualization matches `ListView`; the PopupBox toggle defaults to a localized name; nameless `PackIcon`s leave the automation tree. The ComboBox search box has its own automation name, and the ComboBox/DataGrid empty states announce through live regions.
- **1.11.0** — Theming lifecycle: `ThemeManager` is the single owner of the reduced-motion subscription; `SetTheme` applies before flipping (all-fail keeps the old variant); `SharedResourceDictionary` source switches are transactional (cycles throw); `ElevationInfo` moved to `Theming` with instance-keyed caching; the shadow mask cache is bounded. Reduced motion now also stops spins and makes popup placement instant, and merged theme dictionaries are private copies (a consumer edit cannot leak into other themes).
- **1.10.4** — Documentation only: the round-10 audit report (`docs/AUDIT-2026-12-round10.md`, 133 findings). No code changes.
- **1.10.3** — Release engineering: publish verification parity (csproj version + dated CHANGELOG vs tag), SBOM third-party components (Lucide/Feather/fonts), Dependabot and CodeQL coverage for the template projects, bump guards require the human release summary, and the `upstream-v1.0.0` baseline tag is annotated.
- **1.10.2** — Template hardening: per-raise handler queue, ViewModel validation with the parsed tolerance shown back, pane teardown cleanup and busy-state guards, unified sample wording and legends, culture-correct counters, and documentation alignment.

- **1.10.1** — Golden inventories are cross-checked against code (F9-QA-01): the new `Every_sample_window_has_a_golden` and `Every_template_view_has_a_golden` facts derive the sample window types and the template host view types and assert equality with the golden lists, so a new sample window or template view without a golden fails in CI instead of shipping untested (net8 test total 393 → 395). `ShadowConverter` now returns a shared frozen effect. No public API change.

- **1.10.0** — Navigation selection now exposes the UIA toggle pattern: SideNavigation/NavigationRail items are ToggleButtons (new `Crystal.ToggleButton.Ghost` style) whose checked state reflects `IsSelected` one-way (the routed select command stays the single selection path), and SideNavigation items gained the Label-based automation name the rail already had (F9-A11Y-01/F9-CMP-02).

- **1.9.2** — `docs/AUDIT-2026-12-round9.md` — the round-9 full audit by thirteen role auditors at `3e7540c`: average 6.69 (round 8: 6.62), 164 findings (P0 0 · P1 8 · P2 54 · P3 102), with slices 9-A…9-D proposed; round 8 is closed except the carried external items. No public API change.

- **1.9.1** — Release gate in `tools/bump_version.py --check`: a dated current-version CHANGELOG section now requires `docs/releases/<version>.md` (the human release summary) to exist (F8-PM-06).

- **1.9.0** — Template: the clash pane hosts a `DialogHost` (`Identifier="ClashSearch"`) and `docs/REVIT-PLUGIN.md` documents the async dialog recipe — dialogs are shown from pane code, never from inside an ExternalEvent handler (F8-CON-06).

- **1.8.1** — Golden baseline inventories derive from code again (the sample window list, an explicit template list) instead of the PNG folders — folder-derived lists were circular and could not catch a stale or missing golden (round-8 F8-QA-01).

- **1.8.0** (round 8, slice 8-A) — theme switching isolates faulty registered themes,
  `SharedResourceDictionary` source switches replace contents instead of accumulating,
  `DialogHost.IsDialogOpen` and the dead `SideNavigation.IconForeground`/`SelectionBackgroundOpacity`
  are `[Obsolete]`, ListBox scrollbar bindings, PopupBox main-template automation name, DataGrid
  corner focus ring, NavigationRail accessible names. The 1.4.0 entry's ToggleButton claim is
  corrected in CHANGELOG; the UIA toggle pattern stays deferred.

- **1.7.0** (round 8 calibration) — PopupBox toggle corner binds the new
  `Crystal.Radius.PopupBox.Value` double token (the `CornerRadius` token silently failed to
  convert); guard tests for double-token bindings and `[TemplatePart]` contracts. No other
  consumer-visible change.

- **1.6.1** — Audit round 8 report (`docs/AUDIT-2026-12-round8.md`): thirteen role auditors, 141 findings (P0 0 · P1 10 · P2 52 · P3 79), average score 6.62 (round 7: 6.38). No public API changes.

- **1.6.0** (round 7, slice 7-D) — DialogHost's blocking sync methods (`Close`, `GetDialogSession`) are
  `[Obsolete]` in favor of `CloseAsync` / `GetDialogSessionAsync` / `IsDialogOpenAsync`;
  `CrystalStrings.DialogConfirm` / `DialogCopyTextToolTip` / `DialogCopyDetails` are back as
  `[Obsolete]` aliases; new theme keys `Crystal.Radius.PopupBox` and `Crystal.FontSize.Xs`.

- **1.5.0** (round 7, slice 7-C) — `PopupBox.ToggleAutomationName` for naming an icon-only popup
  toggle and a localized, keyboard-focusable DataGrid select-all corner; sample/demo text and
  translation corrections. No public API removed or changed in shape. (The unused
  `SelectionBackgroundOpacity`/`IconForeground` navigation DPs and the UIA toggle pattern for
  navigation items are decided in 7-D.)

- **1.4.1** (round 7, slice 7-B) — template fixes, no library API change: the results window
  recreates after close and is owned by the Revit main window, searches run through a real
  `ExternalEvent` handler with an explicit transaction, CSV export actually writes the file, and
  the net48 template avoids Square's .NET 5+ APIs at runtime.

- **1.4.0** (round 7, slice 7-A) — behavior of the 6-B controls completed: `Slider` ticks + focus
  ring, `ListBox` virtualization by default, `ToggleButton` Padding honored, `NavigationRail`
  icon-only, elevation shadows follow the active scheme. No public API removed or changed in shape.

- **1.3.8** — The round-7 audit report (`docs/AUDIT-2026-12-round7.md`): 13 role auditors at `89567a2`, 143 findings

- **1.3.7** — the round-6 close-out: license texts inside the nupkg, a CycloneDX SBOM in every release,
  stricter release/tag checks, protected API surface in the snapshot, a tighter golden tolerance and
  coverage floors, min-of-three performance budgets without a floor, and template fixes (relative
  `.addin` assembly path, the library `RelayCommand`, the results window actually opens, the
  `ExternalEvent` recipe in `docs/REVIT-PLUGIN.md`).

- **1.3.6** — one dialog accept label everywhere (`Accept`); the copy-text button tooltip and
  automation name are both "Copy text"; the password reveal button announces "Hide password" while
  the password is shown; `ProgressControl` renders the default percentage with the culture percent
  pattern (`P0`, so tr-TR shows `%50`). The redundant `CrystalStrings` properties `DialogConfirm`,
  `DialogCopyTextToolTip` and `DialogCopyDetails` (and their resx keys) are removed — use
  `DialogAccept` and `DialogCopyText`.

- **1.3.5** — styled `Slider`, `ListBox`/`ListBoxItem` and a global `ToggleButton` join the implicit
  styles (`DatePicker`, `Calendar` and `RichTextBox` keep the default Windows styles). Converters are
  centralized in `Themes/Converters.xaml`.

- **1.3.4** — Round-6 slice 6-A (accessibility): the third scheme `HighContrast` follows the Windows setting; High Contrast header and `State.Foreground` fixes so text no longer disappears on `Highlight`; focus rings are visible on the CheckBox family and switches, with the new `Crystal.FocusRing.Thickness` token + `CheckBoxAssist.IsFocusVisible`; `SnackbarMessage.Title` is rendered; `Snackbar`/`Banner` live regions announce to screen readers; keyboard-reachable 24x24 icon buttons; `Tag` hover/pressed layers and `ButtonAssist` token wiring. If you copied control templates, re-copy them. See CHANGELOG.
- **1.3.3** — `docs/AUDIT-2026-12-round6.md` — the round-6 audit of the design system and the library by thirteen roles

- **1.3.2** — The clash sample screenshots, the docs composites and the preview CSS show the theme of 1.2.0/1.3.0

- **1.3.1** — the public-API snapshot also pins dependency-property defaults, `sealed`, base types
  and interfaces. No code changes; the snapshot is a guard, not a feature.

- **1.3.0** adds the `net10.0-windows` target (Revit 2027 / .NET 10 hosts). The package now carries
  `net48`, `net8.0-windows` and `net10.0-windows`; consumers keep picking by their project target.

There are no breaking API changes in 1.x; the public API is guarded by the snapshot
`tests/Crystal.UI.Tests/PublicApi.snapshot.txt` and the policy in [SEMVER.md](SEMVER.md).

## 2. Moving from your own styles / from MaterialDesignInXaml

1. Install the package and include `CrystalTheme` in `App.xaml` (see [README.md](../README.md),
   "Quick start"). Remove the old `ResourceDictionary` entries with your own palette,
   or move the brand into [CompanyTheme.xaml](COMPANY-THEME.md).
2. For stock controls the implicit styles from `IncludeControls="True"` are enough:
   `Button`, `TextBox`, `ComboBox`, `CheckBox`, `RadioButton`, `DataGrid`, `TabControl`,
   `TreeView` and so on; attached properties are `ButtonAssist`, `TextBoxAssist`,
   `ComboBoxAssist`, `TreeViewAssist`, `TabAssist` (in the same spirit as `materialDesign:*`).
3. Move your own templates to the semantic brushes `Crystal.Brush.*` and the metrics
   `Crystal.Radius.*` / `Crystal.Spacing.*` through `{DynamicResource ...}`:
   the full list is in [TOKENS.md](TOKENS.md), the demo section list is in [COMPONENTS.md](COMPONENTS.md).
4. Check your brand pairs against WCAG AA (4.5:1 text / 3:1 UI; the library audit in `tools/contrast_audit.py` validates the shipped palettes only — see [A11Y-FOCUS.md](A11Y-FOCUS.md)).

## 3. What to do before an update inside the company

- [ ] Replace `PackageReference` with `BIMSoftwareDev.Crystal.UI` and pin the version.
- [ ] If the project was generated from the template: a package bump does **not** update the copied
      template sources. Regenerate the same variant to a scratch folder, diff the template files and
      port deliberately (see "Upgrading a generated plugin" in [REVIT-PLUGIN.md](REVIT-PLUGIN.md));
      keep your pane GUID, `.addin` names and collect edits.
- [ ] Run `dotnet build` (net48, net8.0-windows and net10.0-windows) and `dotnet test` on your own projects.
- [ ] Check the dark theme: overlays, destructive text (`Destructive.Text`), `Destructive` buttons.
- [ ] If you overrode brushes via `CompanyTheme` — extend it with the new tokens
      (`Destructive.Text`, `Overlay`) and check the pairs against WCAG AA (the shipped-palette audit is `tools/contrast_audit.py`).
- [ ] Add a line "Crystal.UI 1.0.0 → BIMSoftwareDev.Crystal.UI <current-version>" to your own CHANGELOG.
