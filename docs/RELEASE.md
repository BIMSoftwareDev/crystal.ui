# Releasing

The version is the single source of truth in the csprojs; the tag must match it. The CI job `pack`
runs on every `v*` tag and refuses to continue unless:

- the tag is **annotated** (a lightweight tag fails the job) and its peeled ref equals the checked-out `HEAD`;
- the tagged commit is on `main`;
- the tag version equals `<Version>` in `src/Crystal.UI/Crystal.UI.csproj`,
  `templates/Crystal.UI.Templates.csproj` and the template's pinned `PackageReference`;
- `CHANGELOG.md` has a dated `## [<version>]` section (`tools/bump_version.py --check` also fails
  when `[Unreleased]` still has notes while the current version is already dated).

## Checklist

1. Write the user-facing notes under `## [Unreleased]` in `CHANGELOG.md` (one `### Added` /
   `### Changed` / `### Fixed` per version, plain backticks — an escaped backtick renders literally
   in the GitHub release body, which is this section verbatim).
2. Bump the version: `python3 tools/bump_version.py X.Y.Z` sets `<Version>` in both csprojs, the
   template's pinned `PackageReference`, the sample pins (csproj and README), the MIGRATION fork
   pin and the demo announcement strings, and dates the `[Unreleased]` section with today's date
   (the notes move under the new heading; `[Unreleased]` starts empty).
3. Create `docs/releases/X.Y.Z.md` with the human summary (a short paragraph; the pack job prepends
   it to the release body). Do this now, with the bump: `bump_version.py --check` fails a dated
   release whose summary file is missing, so there is no fallback body.
4. Commit on `develop`, push, and wait for a green `build-test` run (contrast/icons/tokens checks,
   all three target frameworks, tests with the per-TFM totals and coverage floors, template smoke).
5. Fast-forward `main`: `git checkout main && git merge --ff-only develop && git push origin main`,
   then back to `develop`. `SECURITY.md` assumes the default branch, the tag and the newest
   CHANGELOG section agree.
6. Tag the `main` commit and push the tag:

   ```bash
   git tag -a vX.Y.Z -m "Crystal.UI X.Y.Z"
   git push origin vX.Y.Z
   ```

7. Watch the tag run. The `pack` job builds, checks that the library nupkg `lib/` folder is exactly
   `net48`, `net8.0-windows7.0`, `net10.0-windows7.0`, then creates the **GitHub Release** (body =
   the human summary from `docs/releases/<version>.md` followed by the `## [<version>]`
   CHANGELOG section) with the library `.nupkg` + `.snupkg`, the templates `.nupkg` and the SBOM
   (`Crystal.UI-<version>-sbom.cdx.json`). The release is created **before** any NuGet push, so a failed push never loses it.

## NuGet

The same job pushes the `.nupkg` and `.snupkg` to nuget.org (`--skip-duplicate`) **only when the
repository secret `NUGET_API_KEY` is set**; without the secret the step logs an `::error::`
annotation and is allowed to fail (`continue-on-error`) — nothing is published. The job then
fails in "Confirm the release is complete" unless the NuGet push step
succeeded **or** the repository variable `ALLOW_UNPUBLISHED_RELEASE=true` is set. The gate inspects the push outcome only — it never queries nuget.org, so a green confirm
means the push was accepted (or forgiven), not verified liveness; check nuget.org manually
after publishing. The fork's current
state: packages are GitHub Release assets only, because `Crystal.UI` on nuget.org is the upstream
package and the fork publishes as `BIMSoftwareDev.Crystal.UI`.

**Decision point (F9-PM-01/02):** the moment `NUGET_API_KEY` (scoped to `BIMSoftwareDev.Crystal.UI*`) is
created, unset `ALLOW_UNPUBLISHED_RELEASE` the same day, run Publish (manual) for the newest release,
and verify liveness manually on nuget.org (the confirm gate never queries it). Until then every tag run
stays green only by forgiveness — the confirm step logs forgiven releases distinctly and warns; review
the variable at each release and remove it as soon as the secret lands.

**Publish floor (F9-OPS-01):** the manual Publish workflow supports releases **>= v1.3.7** (its
exact-set verifier asserts the SBOM + attestation asset set; `>= v1.2.0` carries snupkg attestations).
Older releases fail its exact-set assert by design.

**Proven vs unproven (F9-PM-08):** the Publish workflow was exercised end-to-end on the v1.6.0 assets
(run 51480686002) — verification and attestation checks passed and only the push itself failed on the
missing secret. The first real push remains unproven until it happens; verify liveness on nuget.org
right after it.

When the secret is added later, publish an already-cut release with the manual **Publish (manual)**
workflow (`workflow_dispatch`, input `tag`): it downloads the existing release assets and pushes them.

## Hotfix

Branch from the tag (`fix/vX.Y.Z`), cherry-pick the fix onto `develop` too, bump the patch version,
tag as above. `docs/SEMVER.md` describes the compatibility promises.

## Documentation touched by a release

- `python3 tools/gen_nuget_readme.py` when `README.md` changes (CI runs it with `--check`).
- `python3 tools/gen_tokens_doc.py` when a theme brush or metric changes (CI: `--check`).
- `python3 tools/gen_components_doc.py` when demo sections change (CI: `--check`).
- `docs/AUDIT-*.md` and the READMEs need no per-release edits beyond the above.

## Human-written release summaries

Before tagging, write `docs/releases/<version>.md` with a short human summary of the release
(checklist step 3). The pack job prepends it to the release body; the file is required —
`bump_version.py --check` fails a dated release without it, so there is no fallback body.
