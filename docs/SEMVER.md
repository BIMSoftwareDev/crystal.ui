# Versioning and public API policy

The Crystal.UI fork follows [Semantic Versioning](https://semver.org/) and
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## What counts as public API

- All `public` / `protected` types and members of the `Crystal.UI` assembly (the exception is the
  `Crystal.UI.Internal` namespace).
- Theme resource keys: `Crystal.Brush.*`, `Crystal.FontSize.*`, `Crystal.Radius.*`, `Crystal.Spacing.*`,
  `Crystal.Motion.*`, `Crystal.Margin.*`, `Crystal.Easing.*`, `Crystal.Icon.StrokeThickness.*`,
  styles `Crystal.Button.*`, `Crystal.Card.*`, `Crystal.DataGrid.*`, etc.
- Attached properties `*Assist` and their names.

The public API snapshot is `tests/Crystal.UI.Tests/PublicApi.snapshot.txt`; the
`PublicApiSnapshotTests` test fails on any divergence and shows the diff. The snapshot pins signatures,
sealed/abstract modifiers, the base type and implemented interfaces (core-library interfaces excluded),
dependency-property defaults and `[Obsolete]` markers — changing any of them is an API change even when
no signature moves.

## Version bump rules

| Version | When |
| --- | --- |
| **MAJOR** | Removing/renaming a public type, member, theme key or style; changing a signature; changing default behavior in a way that breaks existing code |
| **MINOR** | A new control, `*Assist` property, token, converter, enum value, new scheme; a backward-compatible extension of behavior |
| **PATCH** | Bug, contrast and documentation fixes; internal changes that do not alter the API |

While the major version is `1.x`, breaking changes are not allowed — use `[Obsolete]` instead.

The support window is stated in [.github/SUPPORT.md](../.github/SUPPORT.md) (mirrored in `SECURITY.md`
and `docs/ROADMAP.md`): only the newest `1.x` release is supported, with no calendar window and no
LTS — releases ship per fix batch. This file states the compatibility promise; the support file states
how long a release is maintained.

**Labeling lesson (round-9 F9-PM-03):** judge a release by what *consumers observe*, not by diff size or
file type. Theme XAML and test-only diffs that change rendered visuals are behavior changes — 1.8.1
shipped new focus visuals for `ComboBoxItem`/`ListBox`/`GridViewColumnHeader` as a PATCH under a
"guards/internal" label; under the forward rule above that was a MINOR. Before bumping a PATCH, ask
whether any rendered behavior, default, or observable state changes for existing code; if it does, bump MINOR.

New behavior that changes what existing code observes — while keeping every public signature, key
and default — is a feature, not a fix: it ships as MINOR (the round-7 control revamps shipped as
1.4.0). PATCH stays for fixes that restore documented behavior, contrast/documentation fixes and
internal changes. One historical exception is closed, not repeated: 1.3.6 removed three
`CrystalStrings` string properties inside a PATCH; the properties were restored as `[Obsolete]`
aliases in 1.6.0. From now on removals always go through the deprecation procedure below.

**Dead XAML tokens (1.18.0 errata, round 12).** Six unreferenced theme keys — and their
`CrystalThemeKeys` constants, two of them `[Obsolete]` aliases already promising removal in
2.0 — were removed directly in the 1.18.0 MINOR instead of waiting for a MAJOR. That broke
the letter of the rules above and stands as errata (`CHANGELOG.md` 1.18.0; `docs/MIGRATION.md`
1.22.0). The narrow exception going forward: a *XAML resource key* may be removed in a MINOR
only when (a) no shipped XAML, code or test references it, (b) the removal is listed under
`### Removed` at the next release, and (c) MIGRATION.md names the keys. `[Obsolete]` CLR
members keep the removal-in-MAJOR promise without exception; the 1.18.0 alias removals are
the recorded breach, not a precedent.

**One deliberate exception (1.2.0).** The default UI language switched from Russian to English while the
major version stays `1.x`. No public type, member, key or signature changed — the string *defaults* are
not part of the API snapshot — but an application that relied on the Russian default now gets English
unless it sets `CultureInfo.CurrentUICulture` to `ru-RU`. The change is marked `### Breaking` in
`CHANGELOG.md`, `docs/MIGRATION.md` carries the migration line, and the release that carries it is
`1.2.0`. A consumer-facing default flip of this kind needs the same treatment (BREAKING entry, migration
note, maintainer-approved MINOR) — and only this once; the next major stays reserved for API removal.

## Deprecation procedure

1. Mark the member `[Obsolete("Reason. Use <replacement>. Removal in 2.0.")]`.
2. No `Crystal.Brush.Deprecated`-style markers exist: keep the old theme key in place.
3. Keep it for at least two MINOR releases (at least 3 months).
4. Remove it in the next MAJOR, marking `BREAKING` in `CHANGELOG.md`.

## API change checklist

- [ ] `dotnet test` is green; if the API change is intentional, update `PublicApi.snapshot.txt`.
- [ ] An entry in `CHANGELOG.md` (`[Unreleased]`): `Added` / `Changed` / `Deprecated` / `Removed` / `Fixed`.
- [ ] Theme keys added/changed synchronously in `Schemes/Light.xaml`, `Schemes/Dark.xaml` and `Schemes/HighContrast.xaml` (parity is checked by a test).
- [ ] When colors change — `python tools/contrast_audit.py` passes (WCAG AA).
- [ ] A link to the PR explaining "why" (an issue or an ADR note in the description).
