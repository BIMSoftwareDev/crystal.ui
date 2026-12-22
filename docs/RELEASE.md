# Releasing

The version comes from the git tag: the CI job `pack` runs on every `v*` tag, packs the library with
`-p:Version=<tag without the leading v>` (`.nupkg` + `.snupkg`, SourceLink, deterministic build) and
attaches `artifacts/*` to a GitHub Release whose body is the `## [<version>]` section of `CHANGELOG.md`
(the step `Release notes from CHANGELOG` slices it into `release-body.md`).

Before packing, the step `Check tag, csproj version and CHANGELOG agree` fails the run when the tag does
not match `<Version>` in `src/Crystal.UI/Crystal.UI.csproj` or when `CHANGELOG.md` has no
`## [<version>]` heading — the checklist below is enforced by CI, not only by prose.

## Checklist

1. `develop` is green (CI `build-test`: contrast/icons/tokens checks, build of all three target frameworks,
   tests on `net48`, `net8.0-windows` and `net10.0-windows`, vulnerability scan, template smoke).
2. `CHANGELOG.md`: move `## [Unreleased]` to `## [1.X.Y] — YYYY-MM-DD` (SemVer: see `docs/SEMVER.md`;
   a new public API — minor, fixes only — patch, an API break — major with an obsolete cycle first).
   Keep the entries user-facing; one `### Added` / `### Changed` / `### Fixed` per version (no repeated
   subsections), plain backticks — an escaped `` \` `` renders literally in the GitHub release body, which is
   this section verbatim.
3. Bump `<Version>` in `src/Crystal.UI/Crystal.UI.csproj` to the same number (the tag still wins at pack time).
4. `docs/AUDIT-*.md` / the README do not need per-release edits.
5. Push the branch, wait for the green run, then tag and push the tag:

   ```bash
   git tag -a v1.1.0 -m "Crystal.UI 1.1.0"   # annotated: the pack job refuses a lightweight tag
   git push origin v1.1.0
   ```

6. Watch the `pack` job: it must publish the GitHub Release with `BIMSoftwareDev.Crystal.UI.<version>.nupkg`
   and the `.snupkg` symbols.
7. NuGet (only when the repository has the secret `NUGET_API_KEY` configured): the same job pushes the
   `.nupkg` and the `.snupkg` with `dotnet nuget push --skip-duplicate`. Without the secret the step emits
   a `::warning::` annotation (a visible warning, not a silent green step) and skips — the GitHub Release
   assets are still produced.
8. If the API changed — check the `PublicApi.snapshot.txt` diff in the CI artifacts and mention the change
   in the release notes.
9. Fast-forward `main` to the release commit (`git checkout main && git merge --ff-only develop &&
   git push origin main`) so the default branch, the tag and the newest CHANGELOG section agree;
   `SECURITY.md` assumes it.

## Hotfix

Branch from the tag (`fix/v1.1.1`), cherry-pick the fix onto `develop` too, bump the patch version,
tag `v1.1.1`. `docs/SEMVER.md` describes the compatibility promises.

## Documentation touched by a release

- The version bump is `python3 tools/bump_version.py X.Y.Z`: it sets `<Version>` in the library csproj, in the
  templates csproj and in the template's pinned `PackageReference`, and dates the `[Unreleased]` CHANGELOG
  section; `python3 tools/bump_version.py --check` (run in CI) verifies that the three agree.
- When `README.md` changes, regenerate `README-nuget-eng.md` (the readme nuget.org shows):
  `python3 tools/gen_nuget_readme.py`; CI runs the same script with `--check`.
- When a theme brush or metric changes, `python3 tools/gen_tokens_doc.py` keeps `docs/TOKENS.md` in step
  (CI: `--check`).

## After the release

- Update the showcase/screenshots only when the UI changed (re-render from `preview/*.html`).
- For the fork: the upstream PR stays on the `upstream-pr` branch; the fork keeps its own package id
  (`BIMSoftwareDev.Crystal.UI`) and the fork changelog.
