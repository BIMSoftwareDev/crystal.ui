# Versioning and public API policy

The Crystal.UI fork follows [Semantic Versioning](https://semver.org/) and
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## What counts as public API

- All `public` / `protected` types and members of the `Crystal.UI` assembly (every public type is snapshot-guarded, including any future public type under
  `Crystal.UI.Internal` — today that namespace holds only internal types).
- Theme resource keys: `Crystal.Brush.*`, `Crystal.FontSize.*`, `Crystal.Radius.*`, `Crystal.Spacing.*`,
  `Crystal.Motion.*`, `Crystal.Margin.*`, `Crystal.Easing.*`, `Crystal.Icon.StrokeThickness.*`,
  styles `Crystal.Button.*`, `Crystal.Card.*`, `Crystal.DataGrid.*`, etc.
- Attached properties `*Assist` and their names.

The public API snapshot is `tests/Crystal.UI.Tests/PublicApi.snapshot.txt`; the
`PublicApiSnapshotTests` test fails on any divergence and shows the diff. The snapshot pins signatures,
sealed/abstract modifiers, the base type and implemented interfaces (core-library interfaces excluded),
dependency-property defaults and `[Obsolete]` markers — changing any of them is an API change even when
no signature moves. It does not pin `FrameworkPropertyMetadataOptions` (`AffectsRender`,
`BindsTwoWayByDefault`, `Inherits`, `Journal`, ...): those are consumed at registration and absent
from the handed-out metadata on the single net10.0-windows target, so the snapshot generator cannot read them;
they are pinned instead by the `DpMetadataOptionsInventoryTests` source inventory
(round-20 F20-CON-05 / F20-QA-07). The dual mechanism is permanent by design (the reflection limitation is TFM-independent): the snapshot pins shape, defaults and callback identity, while the source inventory pins registration-only options under a literal-spelling contract (its bans on casts, aliases and variable-spelled options are part of that contract, not style; round-22 F22-ARCH-05). The `ValidateValueCallback` registration argument is likewise absent from the handed-out metadata; it is pinned at zero sites by the same inventory test (round-21 F21-CON-05), so a first validate callback must grow that pin deliberately. Template contracts and generic bitmasks are generator-pinned since the round-22 harvest completing round-21 F21-CON-03/05/09: `[TemplatePart]`/`[TemplateVisualState]` type attributes and member-level `[TypeConverter]` render inside the `[attr:]` segment, the `[dp:]` segment pins declaring-type-qualified callback names (lambdas by declaring type and enclosing member; lambda bodies stay unpinned as a deliberate, recorded residual (round-22 F22-ARCH-01/F22-CON-05): with the single pinned SDK (`global.json`) IL streams are comparable within one SDK, but SDK upgrades legitimately churn IL token assignment, so a body hash would force snapshot harvests on every SDK bump for a narrow gain - a lambda body swap behind the same declaring type and enclosing member is therefore an accepted invisible-change class, mitigated by the functional tests over those dependency properties), and generic constraints additionally ride a `[gpa: Name=bitmask]` segment carrying the raw `GenericParameterAttributes` value. Revisit trigger (round-23 F23-ARCH-02): at the next `global.json` SDK bump, either spike a within-SDK normalized body hash or re-record this acceptance deliberately, so an SDK-bump harvest cannot silently bundle a lambda-body swap in with the token churn it legitimately causes.

## Version bump rules

| Version | When |
| --- | --- |
| **MAJOR** | Removing/renaming a public type, member, theme key or style; changing a signature; changing default behavior in a way that breaks existing code |
| **MINOR** | A new control, `*Assist` property, token, converter, enum value, new scheme; a backward-compatible extension of behavior |
| **PATCH** | Bug, contrast and documentation fixes; internal changes that do not alter the API |

While the major version is `2.x`, breaking changes land only in a MAJOR release; within a line, deprecate with `[Obsolete]` first (the 1.x line kept the stricter no-breaking rule). The release check enforces this step-based (round-22 F22-ARCH-02): a breaking diff on a MINOR or PATCH train fails `--check` even with a `### Breaking` heading, which may label a MAJOR only (the 1.x theme-key errata above excepted).

The support window is stated in [.github/SUPPORT.md](../.github/SUPPORT.md) (mirrored in `SECURITY.md`
and `docs/ROADMAP.md`): only the newest release line is supported (2.x since 2.0.0), with no calendar window and no
LTS — releases ship per fix batch. This file states the compatibility promise; the support file states
how long a release is maintained. Since 2.0.0 (2026-12-29) support is 2.x: the final 1.x release (1.44.1) receives security fixes only until 2027-03-29 (90 days after 2.0.0) and is unsupported afterwards — upgrade or vendor it (see `docs/2.0-REMOVALS.md`). Security fixes for the final 1.x release in this window ship only as part of the newest supported 2.x train (the `docs/RELEASE.md` hotfix topology: cherry-pick onto develop, never tag a backport train behind a newer one); no separate 1.44.x security train is cut.

**One version train for library + templates.** The library package and the `Crystal.UI.Templates`
package share a single version: the tag, both csproj `<Version>` values and the template's library
pin always move together (`docs/RELEASE.md`). A consumer-observable template change (flags, defaults,
precedence, generated-project shape) is therefore a MINOR trigger for the whole train, and a
library-only consumer may see MINORs (or PATCHes) that change nothing in the library. A bug report
naming only the version does not disambiguate library vs template experience — name the package.

**Labeling lesson (round-9 F9-PM-03):** judge a release by what *consumers observe*, not by diff size or
file type. Theme XAML and test-only diffs that change rendered visuals are behavior changes — 1.8.1
shipped new focus visuals for `ComboBoxItem`/`ListBox`/`GridViewColumnHeader` as a PATCH under a
"guards/internal" label; under the forward rule above that was a MINOR. Before bumping a PATCH, ask
whether any rendered behavior, default, or observable state changes for existing code; if it does, bump MINOR. Round-21 F21-PM-01 adds two further worked mislabels (tagged, not relabeled): 1.41.1's `ThemeManager.SetTheme` validation tightening (undefined variants now throw) and 1.41.4's template precedence/severity-rendering changes shipped as PATCH with no documented-behavior justification — validation tightenings and template precedence/generated-shape changes are MINOR unless the release notes name the documented behavior restored (see `docs/RELEASE.md` step 2).

Detector counts never label a train (round-20 F20-PM-05): the snapshot classifier's additions/removals are evidence for step 2 of `docs/RELEASE.md`, not the label itself — name the consumer-observable item(s) that justify the bump (1.39.0: rendered shadow masks and bounded geometry-cache memory; 1.40.0: generated template shape and emitted validation copy). The 1.39.0/1.40.0 records that cite classifier counts as the reason for their labels are superseded by this paragraph; the shipped labels stand.

New behavior that changes what existing code observes — while keeping every public signature, key
and default — is a feature, not a fix: it ships as MINOR (the round-7 control revamps shipped as
1.4.0). PATCH stays for fixes that restore documented behavior, contrast/documentation fixes and
internal changes. One historical exception is closed, not repeated: 1.3.6 removed three
`CrystalStrings` string properties inside a PATCH; the properties were restored as `[Obsolete]`
aliases in 1.6.0. From now on removals always go through the deprecation procedure below.

**Theme value changes (round-23 F23-ARCH-03).** Recoloring an existing theme key (its value changes, no key added or removed) is MINOR-by-default with no naming gate: the classifier blocks changed values on a PATCH train (they count as additions there), while a MINOR or MAJOR carrying recolors needs no MIGRATION naming of the changed keys — unlike removed keys, which must be named. The step gate and the value-fingerprint fixtures in `tools/test_bump_version.py` pin this behavior.

**Dead XAML tokens (1.18.0 errata, round 12).** Six unreferenced theme keys — and their
`CrystalThemeKeys` constants, two of them `[Obsolete]` aliases already promising removal in
2.0 — were removed directly in the 1.18.0 MINOR instead of waiting for a MAJOR. That broke
the letter of the rules above and stands as errata (`CHANGELOG.md` 1.18.0; `docs/MIGRATION.md`
1.22.0). The narrow exception going forward: a *XAML resource key* may be removed in a MINOR
only when (a) no shipped XAML, code or test references it (other than the paired
`CrystalThemeKeys` constant definition), (b) the removal is listed under `### Removed` with a
`### Breaking (errata)` heading in that same release's CHANGELOG section before the tag, (c) MIGRATION.md
names the keys, and (d) the release notes state the fail-fast consequence for external XAML
that references the key. The paired `CrystalThemeKeys` constant is a CLR member and is never
removed under this exception: it is marked `[Obsolete]` (naming the key's removal) and kept
until 2.0. All other `[Obsolete]` CLR members keep the removal-in-MAJOR promise without
exception; the 1.18.0 alias removals are the recorded breach, not a precedent. The gate enforces conditions (a), (b) and (d) mechanically since round 21 (F21-CON-07): a prev-tag src scan must find the key unreferenced outside its definition and paired constant, the keys must be named in the `### Breaking (errata)`/`### Removed` bullets, and the release notes must name them or state the fail-fast consequence.

**Sealing errata (1.21.0).** 1.21.0 sealed `SnackbarMessageQueue` and `DialogSession` in a
MINOR — a labeled breaking change against the 1.x rule above. Sealing (removing
subclassability) is a MAJOR trigger from now on: it needs `[Obsolete]` on the subclassing
pattern first, or waits for 2.0. The 1.21.0 sealing was deliberate and labeled
(`### Breaking changes` in CHANGELOG.md, migration note in MIGRATION.md) with composition as
the migration path; it stands as errata, not as a standing exception, and is not a precedent
by analogy.

**Snapshot classification gate.** `tools/bump_version.py --check` diffs the public-API snapshot against the previous release tag with the extended classifier (`tools/test_bump_version.py` pins it): member/type removals, header token changes (base, interfaces, kind, sealing, abstract/static), member additions to interfaces or abstract types, and removed shipped theme `x:Key`s are breaking; pure `[Obsolete]` transitions are not, but newly deprecated members require a `### Deprecated` CHANGELOG entry. In 1.x a breaking diff fails the check outright — only a deliberate `### Breaking (errata)` heading **with bullets naming what was removed** may label it (removed theme keys must additionally be named in the MIGRATION bullet), and a plain mention of the word does not pass. A MAJOR release must carry a `### Breaking` heading with the same substance for the same diff. Obsolete payloads compare per member/type (round-21 F21-CON-01): flipping `[Obsolete(error: true)]` on an already-obsolete member **or adding it de novo** (member or type) is breaking, and a message reword or error downgrade counts as a deprecated transition; un-obsoleting is owned by the 2.0-inventory lift gate. `[dp:]`/`[attr:]`/`[gpa:]` segment appearance, disappearance and retargeting are all reported additions (F21-CON-02; `[gpa:]` joins the family in the round-22 generator harvest). Header tokens include punctuation, so array-rank, variance and nested-name (`+`) changes are visible (F21-CON-04), and segment extraction is quote-aware with indexer names bracket-stripped (F21-CON-06). Conservative false positives are deliberate (F21-CON-08): unsealing, visibility widening and generic-parameter renames classify as breaking because their reversed shapes cannot be distinguished mechanically from member replacement or identity changes; they ship only on a MAJOR train. When no previous tag/snapshot is reachable the check fails instead of skipping, unless `CRYSTAL_ALLOW_UNCLASSIFIED_SNAPSHOT=1` waives it explicitly.

**One deliberate exception (1.2.0).** The default UI language switched from Russian to English while the
major version stays `1.x`. No public type, member, key or signature changed — the string *defaults* are
not part of the API snapshot — but an application that relied on the Russian default now gets English
unless it sets `CultureInfo.CurrentUICulture` to `ru-RU`. The change is marked `### Breaking` in
`CHANGELOG.md`, `docs/MIGRATION.md` carries the migration line, and the release that carries it is
`1.2.0`. A consumer-facing default flip of this kind needs the same treatment (BREAKING entry, migration
note, maintainer-approved MINOR) — and only this once; the next major stays reserved for API removal.

## Target framework support

As of 2.0.0 the package ships a single `net10.0-windows` asset, for Revit 2025.5+ / 2026.5+ /
2027 hosts (all on .NET 10) and plain .NET 10 desktop applications. The `net48` (Revit 2024)
and `net8.0-windows` (base Revit 2025/2026) assets deprecated in 1.44.1 were removed in 2.0.0.
Consumers pinned to `net48` or `net8.0-windows` (older Revit hosts or .NET Framework / .NET 8
desktop applications) stay on the final 1.x release (1.44.1), which receives security fixes only
until 2027-03-29 and no fixes afterwards — vendor that release if your host cannot move; see the support-transition notes in `docs/2.0-REMOVALS.md`.

## No-regression discipline

A fix is not done when the code compiles or an inventory mentions it. It is done
when all of the following hold — this is the standing definition of done for
every slice from round 15 on (adopted after the round-14 → round-15 audit found
guards that covered one spelling of a pattern while sibling spellings bypassed
them, and inventories that measured name-mentions instead of execution):

1. **Behavior-level evidence.** An executed test fails on the pre-fix code and
   passes after it: plain-net10.0 LogicTests on Linux for pure logic, a realized
   WPF test on `windows-2025` for UI behavior. Existence and mention checks
   are inventories, not evidence, and are labeled as such wherever they appear.
2. **Guard generalization.** When a guard is added or fixed, enumerate every
   spelling of the pattern — attribute form vs setter form, code vs comments,
   case variants, `StaticResource` vs `DynamicResource` — and cover each one or
   exempt it explicitly with a reason. A guard covering one spelling is a
   partial fix and must be labeled partial in the slice/commit message.
3. **Adversarial self-review.** Before harvest, try to game each new or changed
   guard (how would a future change pass it while breaking the rule?) and close
   the cheapest hole found in the same slice.
4. **No threshold relief.** Performance budgets, coverage floors and contrast
   bars are never moved to make a flake pass. A flake gets one documented
   isolated rerun; a repeat gets a methodology fix in its own slice (the
   round-14 theme-switch precedent).
5. **Harvested truth only.** Pinned test lists, the API snapshot, goldens and
   PERF.md numbers come from CI actuals at the final source commit — never
   hand-edited to match expectations.
6. **Score honesty.** Audit score moves are reported with their cause split:
   real regression vs deeper audit vs carried tail. A drop caused by auditing
   the guards themselves is new knowledge, not new damage; a drop caused by a
   shipped change is a regression and is fixed before new features.

## Deprecation procedure

1. Mark the member `[Obsolete("Reason. Use <replacement>. Removal in 2.0.")]`. The release gate requires a `### Deprecated` CHANGELOG entry for the transition, and every member promised removal in 2.0 is inventoried in [2.0-REMOVALS.md](2.0-REMOVALS.md) with the version it was deprecated since; the Deprecated bullet must state the removal version, and the release gate refuses a MAJOR removal when fewer than two MINOR trains elapsed since the first deprecation (round-17 F17-PM-06).
2. No `Crystal.Brush.Deprecated`-style markers exist: keep the old theme key in place.
3. Keep it for at least two MINOR releases; the deprecation entry records the earliest version
   it may be removed in (the removal-version promise replaces any calendar term, which release
   cadence cannot honor).
4. Remove it in the next MAJOR, marking `BREAKING` in `CHANGELOG.md`.

## API change checklist

- [ ] `dotnet test` is green; if the API change is intentional, update `PublicApi.snapshot.txt`.
- [ ] Release notes in the release commit per `docs/RELEASE.md` step 1 (do not write slice commits
  under `[Unreleased]`; it stays empty on `develop`): `Added` / `Changed` / `Deprecated` / `Removed` / `Fixed`.
- [ ] Theme keys added/changed synchronously: brushes in `Schemes/Light.xaml`, `Schemes/Dark.xaml` and `Schemes/HighContrast.xaml`; metric/spacing/motion tokens in `Tokens/Metrics.xaml` (parity is checked by a test).
- [ ] When colors change — `python tools/contrast_audit.py` passes (WCAG AA).
- [ ] A link to the PR explaining "why" (an issue or an ADR note in the description).
