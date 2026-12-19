# Releasing

The version comes from the git tag: the CI job `pack` runs on every `v*` tag, packs the library with
`-p:Version=<tag without the leading v>` (`.nupkg` + `.snupkg`, SourceLink, deterministic build) and
attaches `artifacts/*` to a GitHub Release with generated release notes.

## Checklist

1. `develop` is green (CI `build-test`: contrast/icons/tokens checks, build of both target frameworks,
   tests on `net48` and `net8.0-windows`, vulnerability scan, template smoke).
2. `CHANGELOG.md`: move `## [Unreleased]` to `## [1.X.Y] — YYYY-MM-DD` (SemVer: see `docs/SEMVER.md`;
   a new public API — minor, fixes only — patch, an API break — major with an obsolete cycle first).
   Keep the entries user-facing.
3. Bump `<Version>` in `src/Crystal.UI/Crystal.UI.csproj` to the same number (the tag still wins at pack time).
4. `docs/AUDIT-*.md` / the README do not need per-release edits.
5. Push the branch, wait for the green run, then tag and push the tag:

   ```bash
   git tag v1.1.0
   git push origin v1.1.0
   ```

6. Watch the `pack` job: it must publish the GitHub Release with `BIMSoftwareDev.Crystal.UI.<version>.nupkg`
   and the `.snupkg` symbols.
7. NuGet (only when the repository has the secret `NUGET_API_KEY` configured): the same job pushes the
   package with `dotnet nuget push --skip-duplicate`. Without the secret the step prints a notice and
   skips — the GitHub Release assets are still produced.
8. If the API changed — check the `PublicApi.snapshot.txt` diff in the CI artifacts and mention the change
   in the release notes.

## Hotfix

Branch from the tag (`fix/v1.1.1`), cherry-pick the fix onto `develop` too, bump the patch version,
tag `v1.1.1`. `docs/SEMVER.md` describes the compatibility promises.

## After the release

- Update the showcase/screenshots only when the UI changed (re-render from `preview/*.html`).
- For the fork: the upstream PR stays on the `upstream-pr` branch; the fork keeps its own package id
  (`BIMSoftwareDev.Crystal.UI`) and the fork changelog.
