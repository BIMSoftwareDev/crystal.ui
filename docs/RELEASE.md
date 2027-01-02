# Releasing

The version is the single source of truth in the csprojs; the tag must match it. The tag jobs `pack-build`, `pack-release` and `pack-publish` run on every `v*` tag and refuse to continue unless:

- the tag is **annotated** (a lightweight tag fails the job) and its peeled ref equals the checked-out `HEAD`;
- the tagged commit is on `main`;
- the tag version equals `<Version>` in `src/Crystal.UI/Crystal.UI.csproj`,
  `templates/Crystal.UI.Templates.csproj` and the template's pinned `PackageReference`;
- `CHANGELOG.md` has a dated `## [<version>]` section (`tools/bump_version.py --check` also fails
  when `[Unreleased]` still has notes while the current version is already dated).

## Checklist

1. Do NOT write CHANGELOG notes in slice commits: on `develop`, `## [Unreleased]` stays empty
   (`bump_version.py --check` fails a dated current version with pending notes, and CI runs it
   on every push). Author the release notes in the release commit, directly under
   `## [Unreleased]`, in the same commit that bumps (step 3 moves them under the dated
   heading): one `### Added` / `### Changed` / `### Fixed` set per version, plain backticks
   (an escaped backtick renders literally in the GitHub release body, which is this section
   verbatim). Include internal changes — CI shape, gate totals, coverage floors, test
   projects — in the bullets: gate/CI changes that ship unrecorded are how they later
   become folklore (the post-1.19.0 testing pass nearly shipped that way). Write each bullet consumer-first: the first sentence states the consumer outcome (what now behaves differently and what a consumer must change), and audit finding IDs trail in a parenthetical at the end of the bullet (round-22 F22-PM-06).
2. Labeling check (forward rule, docs/SEMVER.md): behavior observable by existing code — rendered
   visuals, defaults, state, announced text — is a MINOR even for XAML/test-only diffs; PATCH is
   for changes no consumer can observe. Removals go through `[Obsolete]` first. Worked MINOR examples (round-19 F19-PM-01/02 labeling errata:
   1.37.3 shipped as PATCH but made a binding-driven close execute `CloseCommand` before `Closed` and
   changed Tag/Banner automation names; 1.37.2 renamed the template-emitted severity string
   "Needs review" to "Minor" that consumers match on) — peer-output changes (automation names,
   announced text), command-execution changes (when a command runs relative to events), and emitted
   string literals other code matches on are MINOR even when the diff is XAML- or template-only. Those
   releases are tagged and are not relabeled; the examples apply prospectively. Round-21 F21-PM-01 errata (tagged releases are not relabeled;
    precedent only negatively): 1.41.1 tightened `ThemeManager.SetTheme` to throw
    `ArgumentOutOfRangeException` for undefined variants, and 1.41.4 changed template LangVersion
    precedence (revit2027 under combined flags) and unknown-severity rendering (Neutral) — both
    consumer-observable and MINOR-shaped under the forward rule, shipped as PATCH with no
    documented-behavior justification recorded. Forward rule: a PATCH carrying a validation
    tightening or a template precedence/generated-shape change must name, in its release notes, the
    documented behavior it restores; with no such citation it bumps MINOR. Round-22 F22-PM-03 errata (tagged releases are not relabeled; precedent only negatively): 1.42.1 shipped set-time rejections of negative durations and sizes as PATCH (MINOR-shaped after the fact; the documented meanings restored are the retained Automatic/zero cases its MIGRATION bullet names), and 1.43.3 shipped announced-text wording plus a throw-to-fallback change as PATCH (likewise MINOR-shaped after the fact, justified at the time by analogy to ProgressControl rather than a documented contract). Both predate this forward rule. The citation duty is now checker-enforced for PATCH trains: a PATCH section carrying set-time rejection or throw/reject/raises/refused/validates wording (stem-matched, round-23 F23-PM-06, widened round-24 F24-PM-05, widened again round-29 F29-PM-03 with the blocked/denied and errors-immediately and guards-against/triggers-an-exception paraphrases) must name the documented behavior it restores (the word 'documented' in the same bullet, round-25 F25-PM-03), or --check fails. The stem list approximates the semantic duty — paraphrases outside the stems still rely on release-thread review, not the checker.
   Analyzer-pin duty (round-19 F19-OPS-08, settled round-20 F20-OPS-04): Dependabot does not
   rewrite the `Microsoft.VisualStudio.Threading.Analyzers` pin in `Directory.Build.props`
   (the dependency-graph snapshots API answers 404 for this repo, so no manifest proof
   exists; the pin is manual-only by design). At each release, check nuget.org for a newer
   analyzer version and bump the pin manually if one exists; do not assume a Dependabot PR
   will come. Check the flat-container index (`https://api.nuget.org/v3-flatcontainer/microsoft.visualstudio.threading.analyzers/index.json`) and record the outcome in this release's CHANGELOG bullets (round-21 F21-PM-07): `Analyzer pin checked against the nuget.org flat-container, stays <pin>` (or the bump itself) — 'checked, current' must be distinguishable from 'never checked'.
3. Bump the version: `python3 tools/bump_version.py X.Y.Z` sets `<Version>` in both csprojs, the
   template's pinned `PackageReference`, the sample pins (csproj and README), the MIGRATION fork
   pin and the demo announcement strings, and dates the `[Unreleased]` section with today's date
   (the notes move under the new heading; `[Unreleased]` starts empty). The bump also rewrites the demo announcement strings (SnackbarViewModel, CardView, DialogHostView, DialogHostViewModel): when they change, harvest the refreshed goldens AFTER the bump commit, in the same train: push the bump commit, let the Windows golden leg render the new announcement text, then land a harvest commit with the affected golden baselines (views/card and views-dark/card, and check the dialoghost/snackbar scenes for visible version strings) and `docs/3.png` copied from the new card golden - and tag that harvest commit (round-25 F25-UXW-01, round-27 F27-UXW-01). A harvest committed before the bump renders the previous version text and fails `--check` on ancestry, so the pre-bump harvest ordering is gone. Publish-or-pause for a MINOR train past the 12-train decision point must land in the bump commit, before tagging (round-21 F21-PM-03), in one of two shapes:
   - Publish (owner action, not a commit content): the `BIMSoftwareDev` owner creates `NUGET_API_KEY`, unsets the `ALLOW_UNPUBLISHED_RELEASE` repository variable, pushes (manually or via the next tag's `pack-publish`), verifies both package ids live on nuget.org, and the bump commit lands the `published` stamp line citing the publish run id (`run <id>`) — see "Publish-or-pause decision" below. A manual Publish dispatch refuses while a CI run for the same tag is queued or in progress (round-29 F29-OPS-02 preflight) — wait for the CI tag train to finish first.
   - Re-forgiven (the commit-local branch): land all of the stamp line (with the computed consecutive count), the dated waiver line, an updated fact sentence (`unpublished trains since 1.19.0 (the fact): N` recounts the re-forgiven stamps — `--check` asserts it), the decision-paragraph range/mix sentence updated to the new count (trains covered, plus the retroactive-vs-contemporaneous split: 6 retroactive 1.19.0-1.24.0 and the rest contemporaneous), and — from train #25 or 2027-06-28 onward, the count trigger having already fired — a dated, train-labeled `Trigger review for X.Y.0` line. PATCH-only releases on the current train need neither (round-18 F18-PM-02). From train 2.3.0 onward a re-forgiven MINOR additionally needs its own dated `- **Pause decision for X.Y.0** — decided YYYY-MM-DD: publish|github-only <reason>` line (round-23 F23-PM-01; a `pause` outcome ships no MINOR, and a `published` stamp exempts the train). The outcome binds its evidence (round-29 F29-PM-02): `github-only` names the unprovisioned key and the computed consecutive count token (`#N`), and `publish` cites the observing run id. A pause decision older than 366 days is stale at bump time and needs a fresh dated line (round-26 F26-PM-02). At a train reaching a flaky row's until-version (2.4.0 for the current 23 rows), renew each `flaky` allowlist row deliberately with its observing run id or remove it — `--check` fails expired rows at the bump (round-23 F23-PM-02); never roll rows blindly. Record each renewed row group's observing run id in that train's CHANGELOG bullet (round-24 F24-PM-02); the allowlist row format stays exactly three fields. Cited run ids are verified through gh when gh is available (the run exists, is a CI run, and its headSha is at or before the train); without gh - or under the `CRYSTAL_SKIP_PERF_VERIFY=1` waiver, which takes cited runs on trust - the citation is shape-only (round-29 F29-PM-04).
4. Create `docs/releases/X.Y.Z.md` with the human summary (a short paragraph; the pack job prepends
   it to the release body). Do this now, with the bump: `bump_version.py --check` fails a dated
   release whose summary file is missing, so there is no fallback body. Summaries exist from 1.6.0 onward; earlier releases are documented in CHANGELOG.md only (F13-DOCS-06). Format (round-21 F21-PM-05): a plain paragraph with no `#` heading (the headed 1.41.6/1.41.7 files stand as shipped — do not clone their format), UTF-8 without BOM.
5. Add the MIGRATION walkthrough bullet: one `- **X.Y.Z** — ...` line as the FIRST bullet under
   "What each release changed (newest first)" in `docs/MIGRATION.md` (consumer-facing: what a
   project pinned to the previous version must know). Re-run `python3 tools/bump_version.py --check`
   now — after both this bullet and the step-4 summary exist — and require it green — it fails a dated release whose version (or any earlier released
   version from 1.3.0 upward) has no bullet; versions before 1.3.0 predate the walkthrough
   and are grandfathered by a floor pinned in the tool (1.3.0), not derived from this file. Draft the bullet from the release's CHANGELOG `### Breaking` / `### Changed` / `### Removed` headings explicitly, so consumer-visible items are not undercounted (F13-PM-07).
   Draft absolutes ("no XAML/behavior change") only after checking the slice's `src/` diff for theme-XAML or trace/output touches (round-20 F20-PM-06).
   Support-window expiry step for the 2027-03-29 close (round-27 F27-PM-04): before that date, update deliberately the seven files
   the gate flags once the window lapses - `docs/2.0-REMOVALS.md`, `docs/ROADMAP.md`, `docs/SEMVER.md`, `SECURITY.md`,
   `.github/SUPPORT.md`, this `docs/RELEASE.md` (its expiry-step sentence carries the literal date and must be
   retired or reworded without it in the same update), and the support-end bullet in `docs/MIGRATION.md` - and record the post-window support statement as a
   dated owner-decision line in this file; the replacement wording is the account owner's decision, not a checklist edit.
6. Commit on `develop`, push, and watch the `Build and test (Windows)` aggregator. Green
   means: the `Build` job (contrast/icons/tokens/components/NuGet-readme checks,
   `bump_version.py --check`, locked restore, the plain-net10.0 LogicTests with their
   pinned-name gate, full build, vulnerability scan), the `Logic tests (Linux)` job (the
   same LogicTests on ubuntu-24.04 (pinned)), the single net10 test leg (`Test gates`: trx
   counters, the net10 test total, the pinned test-name list, the line coverage floor)
   and template smoke. LogicTests also run locally on any OS:
   `dotnet test tests/Crystal.UI.LogicTests/Crystal.UI.LogicTests.csproj -c Release`
   (set `DOTNET_ROLL_FORWARD=LatestMajor` when only a newer SDK is installed). Pin locations: the `Test gates` totals dict in `ci.yml`, the sorted net10 and LogicTests name lists in `.github/test-names/` (F13-DOCS-07; round-20 F20-PM-01: both LogicTests gates derive their expected total from that pinned list — no numeric LogicTests literals in `ci.yml` to update; net10 totals literals are asserted against the pinned lists by `--check`, round-20 F20-OPS-02).
   If the slice touched PERF measurement inputs (library sources, perf test sources, the
   CI test/coverage step lines), the `Build` job may legitimately be red ONLY on the PERF
   currency guard in `--check` while the test leg still produces numbers — that is step
   7's cue, not a stop sign. A `Theme_switch_fits_budget` failure on its own (pumped total
   over 150 ms while the SetTheme-only sub-budget passes comfortably - both directions'
   SetTheme-only minima at or under 40 ms, half the sub-budget (round-16 F16-PERF-03)) is
   a known slow-pool shape (round-14 F14-PERF-01): rerun that single test once in
   isolation, logging the rerun's SetTheme-only and pumped max-of-reps values in the
   release commit notes; only a repeated failure blocks. Never use `gh run rerun
   --failed` on gate-bearing runs — full reruns only, and the sanctioned full
   rerun is a new empty commit citing the flaked run id plus both the SetTheme-only and
   pumped values (round-22 F22-OPS-10; the citation practice is kept, `gh run rerun` is
   deliberately not used on this repository). The inverse shape recurs in practice
   (SetTheme-only minima 81-85 ms against the then-80 ms sub-budget while pumped totals pass;
   recalibrated to a 100 ms sub-budget with timed reps 3 -> 5 in round-23 slice 23-B,
   F23-QA-01, with every timed rep transcribed in docs/PERF.md since F23-PERF-01): one such
   failure gets the same single empty-commit rerun; a second consecutive failure opens the
   budget review instead of another empty commit. Require a fully green aggregator again after the step-7
   harvest commit before step 8.
7. PERF re-record (whenever `--check` says the table predates measurement-input changes):
   take the numbers from a CI run at the final commit — the `Test gates` job's Startup
   performance summary and the single `test-results-net10` artifact (it carries `startup-perf-*.md` at the artifact root; the values are also in its trx output). Coverage comes from `coverage-net10.xml` at the artifact root. Start
   the harvest with `python3 tools/harvest_ci.py --run <id> --artifacts artifacts` (add
   `--write-names` to rewrite the pinned lists, `--copy-snapshot` to copy a snapshot
   actual, `--copy-goldens` to copy golden actuals and sync the README screenshot
   copies). The `<id>` must be the CI run at that commit (confirm `workflowName` is CI and `headSha` matches): CodeQL also runs on the same push SHA and its runs carry no `test-results-net10` artifact (round-25 F25-OPS-02); it extracts the sorted name sets, diffs them against the pins and prints the
   ci.yml literal moves; the remaining edits stay explicit in the harvest commit. Refresh in
   the same harvest commit: `docs/PERF.md` (table, run/commit citation, coverage
   paragraph), the pinned name lists (`.github/test-names/` — sorted `testName` values
   from the net10 leg's trx; the LogicTests list comes from a local LogicTests trx run), the
   `Test gates` totals in `ci.yml` if they moved (both LogicTests totals derive from `.github/test-names/test-results-logic.txt` in their gates — update that list only, then grep `ci.yml` for a numeric `expectedTotal`/`expected_total` assignment to confirm none remains), and `PublicApi.snapshot.txt` from the
   net10 artifact's `PublicApi.snapshot.actual-net10.txt` (CRLF normalized, committed BOM
   presence kept) when the public API changed — the actual file exists only when the
   snapshot test produced one, so on a green run the committed snapshot already matches
   and stands as-is. The harvest commit touches
   docs/lists/snapshot only — no `src/` or test-source change, or the currency guard
   fails again — then push and require a green aggregator (step 6). Re-record with `python3 tools/perf_rerecord.py --run <id> --artifacts <dir> --label "the slice ... CI run"` from the harvested artifacts; the recording date derives from the cited run's `createdAt` (UTC) unless `--date YYYY-MM-DD` overrides it (round-29 F29-DOCS-02) - never carry the previous recording's date forward silently. Harvests and PERF re-records must land within the 14-day artifact retention window of the cited run or its artifacts expire (round-21 F21-OPS-08). If a slice touched
   no perf inputs, say why no re-record was needed in the release commit message.

8. Fast-forward `main`: `git checkout main && git merge --ff-only develop && git push origin main`,
   then back to `develop`. `SECURITY.md` assumes the default branch, the tag and the newest
   CHANGELOG section agree.

   Release-day twin tax (round-22 F22-OPS-04, a chosen cost): pushing the same SHA to
   `develop`, `main` and a tag runs the full suite once per ref - per-ref concurrency never
   supersedes across refs and the pack jobs are tag-gated - measured on 2.0.0 as three full
   CI runs started within seconds. Do not add SHA-keyed cross-ref concurrency without a dry
   run on a dummy tag: it must never cancel the queued tag run itself, and required-check
   contexts must still report on `main`.

9. Tag the `main` commit and push the tag:

   ```bash
   git tag -a vX.Y.Z -m "Crystal.UI X.Y.Z"
   git cat-file -t vX.Y.Z            # must print: tag (annotated, never lightweight)
   git rev-list -n 1 "vX.Y.Z^{}"     # must equal the main HEAD sha
   git push origin vX.Y.Z
   ```

   Verify both lines before pushing (round-19 F19-PM-04): 1.37.3 burned tag run 52248126306 on a
   lightweight tag that had to be recreated. Tags are never moved after publication.

10. Watch the tag run. The `pack-build` job builds, checks that the library nupkg `lib/` folder is exactly
    `net10.0-windows7.0` (the tag-parity step there verifies the library
    `<Version>` against the tag and the dated CHANGELOG section; all-pins parity — templates package,
    template pin, demo strings — comes from `bump_version.py --check` earlier in the same job), then `pack-release`
    **attests build provenance** over the artifacts (an attestation failure blocks the release) and creates the **GitHub Release** (body = the human summary from `docs/releases/<version>.md` followed
    by the `## [<version>]` CHANGELOG section and a "**Full Changelog**" compare link from the previous
    tag) with the library `.nupkg` + `.snupkg`, the templates `.nupkg` and the SBOM
    (`Crystal.UI-<version>-sbom.cdx.json`). The release is created **before** any NuGet push, so a failed push never loses it.

   Ship-log recount duty (round-29 F29-UP-01): the ship-log commit (the audit round
   section 5 entry plus the CHANGELOG tag bullet) also re-anchors the divergence bullet
   in `docs/UPSTREAM.md` at the tag tree just pushed — recompute the fork-commit count,
   shortstat and differing-file counters against the `db199fa` baseline so the printed
   numbers describe that tree and HEAD reads +1. A slice that touches `docs/UPSTREAM.md`
   re-anchors at the newest tag tree the same way.

**Moving a tag (round-14 F14-PM-05):** a release tag may move only after a failed tag run and
before any GitHub Release has been created for it — never after publication, because the release
assets and attestations bind to the tag target. Record every move (old -> new target, failed run
id) in the round progress entry and the version's CHANGELOG entry. The CHANGELOG half applies to the version's section while it is still current; for older shipped versions append the one-line move note to that version's section (recorded for 1.34.0 and 1.35.0 in round 17, F17-PM-05).

**Tag-recreation pre-check (round-22 F22-OPS-08):** every item must hold before a tag is
deleted and recreated, and the evidence goes in the fix commit:

- `gh release view vX.Y.Z` shows no published release for the tag (absent, or draft-only
  with no assets a consumer could have taken);
- no attestations exist for the failed attempt's assets;
- the nuget.org flat-container lists neither package id at that version;
- the failed tag run id(s) and the new target SHA are recorded in the fix commit message.

**Recovering a failed tag run (round-14 F14-OPS-02):** use a FULL rerun, never a `--failed`-only
rerun across the pack-build -> pack-release artifact boundary (attempt-scoped artifacts would
mix). The release upload is digest-aware and rerun-safe: an asset already on the release with an
identical digest is skipped, a changed one is replaced with `--clobber`. If a partial release
exists that the workflow cannot recover, delete the stale assets by hand
(`gh release delete-asset <tag> <name>`), confirm the exact four-asset set, then full-rerun.

**Immutable releases (round-18 F18-OPS-06):** GitHub's immutable-releases repository setting is
currently **off** for this repository, by deliberate choice for now: the `pack-release` rerun
logic above is digest-aware (an identical asset is skipped, a changed one replaced with
`--clobber`), which requires a mutable release. The setting cannot be flipped through the API —
it is a repository Settings UI toggle owned by the repository owner — and enabling it without
reworking the rerun logic would break reruns of a failed tag run in an unplanned way. Migration,
when the owner decides to enable it:

1. Rework the `pack-release` rerun logic in `ci.yml` to create-only: keep the same-digest skip,
   but a different-digest upload must fail the job with the manual recovery steps above instead
   of `--clobber`. Exercise the reworked path on a PATCH tag run before relying on it.
2. The repository owner enables **Settings -> General -> Immutable releases** (UI only).
3. Verify: a rerun of the next tag keeps the exact four-asset set and attestations, and a
   deliberately changed asset now fails instead of replacing.

Revisit triggers (round-19 F19-PM-06): the first real nuget.org publish, a second maintainer, or
2027-06-28 — whichever comes first; the owner decides by that date rather than leaving the migration
owner-pending indefinitely.

Until then the compensating controls are the tag ruleset (tag deletion and non-fast-forward
moves blocked), the digest-checked rerun path, and the SHA-512 binding in `pack-publish` before
any push. Tags are never moved after publication either way (see above).

## NuGet

The `pack-publish` job pushes the `.nupkg` and `.snupkg` to nuget.org (`--skip-duplicate`) **only when the
repository secret `NUGET_API_KEY` is set**; without the secret the step logs an `::error::`
annotation and is allowed to fail (`continue-on-error`) — nothing is published. The job then
fails in "Confirm the release is complete" unless the NuGet push step
succeeded **or** the repository variable `ALLOW_UNPUBLISHED_RELEASE=true` is set. When the push reports success the confirm step probes nuget.org's flat-container index for both
package ids and fails unless the exact version is listed (F13-OPS-02) — a green confirm then means
verified liveness. The forgiven path (no secret) still proves nothing about nuget.org, so check
it manually after the first real publish. The fork's current
state: packages are GitHub Release assets only, because `Crystal.UI` on nuget.org is the upstream
package and the fork publishes as `BIMSoftwareDev.Crystal.UI`.

**Review rule for the forgiven gate (F11-PM-02, mechanized in round 12 F12-PM-01, contract tightened in round 13 F13-PM-02):** owner: the `BIMSoftwareDev` account owner. Re-decide at every MINOR release, before tagging: either publish (unset `ALLOW_UNPUBLISHED_RELEASE`, create `NUGET_API_KEY`, push, verify liveness) or explicitly re-forgive with a stamped review below. Stamp contract: `- **X.Y.0** — reviewed YYYY-MM-DD: published ... until <next MINOR or date>` or `- **X.Y.0** — reviewed YYYY-MM-DD: re-forgiven (`NUGET_API_KEY` ...) until <next MINOR or date>`. `tools/bump_version.py --check` validates the contract (real, not future date; verb; `until` expiry; `NUGET_API_KEY` named on re-forgiveness) for EVERY MINOR train from 1.19.0 to the current one, so a forgiven MINOR can no longer ship silently or rubber-stamped. A `published` stamp must cite nuget.org liveness and the publish run id (`run <id>`); a date expiry may run at most 366 days past the review; trains before 1.25.0 are retroactively documented and their lines say so (`retroactively`/`unstamped`), while trains from 1.25.0 must not carry those markers (round-15 F15-PM-05).
- **1.19.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` not yet created; packages remain GitHub Release assets only) until 1.20.0. Recorded retroactively 2026-12-25; the 1.19.0 train shipped unstamped.
- **1.20.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` not yet created; packages remain GitHub Release assets only) until 1.21.0. Recorded retroactively 2026-12-25; the 1.20.0 train shipped unstamped. (The one-forgiven-MINOR limit from the 1.16.0 review was breached by 1.18.0–1.21.0 and is superseded by this stamped record.)
- **1.21.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` not yet created; packages remain GitHub Release assets only) until 1.22.0. Recorded retroactively 2026-12-25; the 1.21.0 train shipped unstamped.
- **1.22.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.23.0. (expiry added retroactively in 1.25.0; the at-tag stamp carried no expiry).
- **1.23.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.24.0. (expiry added retroactively in 1.25.0; the at-tag stamp carried no expiry).
- **1.24.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.25.0. (expiry added retroactively in 1.25.0; the at-tag stamp carried no expiry).
- **1.25.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` not yet created; packages remain GitHub Release assets only) until 1.26.0.
- **1.26.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.27.0.
- **1.27.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.28.0.
- **1.28.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.29.0.
- **1.29.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.30.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #11 (since 1.19.0).
- **1.30.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.31.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #12 (since 1.19.0).
- **1.31.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.32.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #13 (since 1.19.0).
- **1.32.0** — reviewed 2026-12-25: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.33.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #14 (since 1.19.0).
- **1.33.0** — reviewed 2026-12-27: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.34.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #15 (since 1.19.0).
- **1.34.0** — reviewed 2026-12-27: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.35.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #16 (since 1.19.0).
- **1.35.0** — reviewed 2026-12-27: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.36.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #17 (since 1.19.0).
- **1.36.0** — reviewed 2026-12-27: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.37.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #18 (since 1.19.0).
- **1.37.0** — reviewed 2026-12-27: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.38.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #19 (since 1.19.0).
- **1.38.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.39.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #20 (since 1.19.0).
- **1.39.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.40.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #21 (since 1.19.0).
- **1.40.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.41.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #22 (since 1.19.0).
- **1.41.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.42.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #23 (since 1.19.0).
- **1.42.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.43.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #24 (since 1.19.0).
- **1.43.0** — reviewed 2026-12-28: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.44.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #25 (since 1.19.0).
- **1.44.0** — reviewed 2026-12-29: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 1.45.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #26 (since 1.19.0).
- **2.0.0** — reviewed 2026-12-29: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 2.1.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #27 (since 1.19.0).
- **2.1.0** — reviewed 2026-12-29: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 2.2.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #28 (since 1.19.0).
- **2.2.0** — reviewed 2026-12-30: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 2.3.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #29 (since 1.19.0).
- **2.3.0** — reviewed 2027-01-01: re-forgiven (`NUGET_API_KEY` still not created; packages remain GitHub Release assets only) until 2.4.0. Consecutive re-forgiven MINOR trains: consecutive re-forgiven #30 (since 1.19.0).
- **Waiver for 1.31.0** — granted 2026-12-25: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.31.0 train continues under this waiver until 1.32.0.
- **Waiver for 1.32.0** — granted 2026-12-25: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.32.0 train continues under this waiver until 1.33.0.
- **Waiver for 1.33.0** — granted 2026-12-27: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.33.0 train continues under this waiver until 1.34.0.
- **Waiver for 1.34.0** — granted 2026-12-27: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.34.0 train continues under this waiver until 1.35.0.
- **Waiver for 1.35.0** — granted 2026-12-27: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.35.0 train continues under this waiver until 1.36.0.
- **Waiver for 1.36.0** — granted 2026-12-27: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.36.0 train continues under this waiver until 1.37.0.
- **Waiver for 1.37.0** — granted 2026-12-27: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.37.0 train continues under this waiver until 1.38.0.
- **Waiver for 1.38.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.38.0 train continues under this waiver until 1.39.0. The publish-or-pause gate was re-decided consciously for this train (round-19 F19-PM-03): publishing stays blocked on the missing key, and the gate itself is reviewed in round-19 slice 19-D.
- **Waiver for 1.39.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.39.0 train continues under this waiver until 1.40.0.
- **Waiver for 1.40.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.40.0 train continues under this waiver until 1.41.0.
- **Waiver for 1.41.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.41.0 train continues under this waiver until 1.42.0.
- **Waiver for 1.42.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.42.0 train continues under this waiver until 1.43.0.
- **Waiver for 1.43.0** — granted 2026-12-28: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.43.0 train continues under this waiver until 1.44.0.
- **Waiver for 1.44.0** — granted 2026-12-29: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 1.44.0 train continues under this waiver until 1.45.0.
- **Waiver for 2.0.0** — granted 2026-12-29: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 2.0.0 train continues under this waiver until 2.1.0.
- **Waiver for 2.1.0** — granted 2026-12-29: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 2.1.0 train continues under this waiver until 2.2.0.
- **Waiver for 2.2.0** — granted 2026-12-30: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 2.2.0 train continues under this waiver until 2.3.0.
- **Waiver for 2.3.0** — granted 2027-01-01: NUGET_API_KEY is still not provisioned, so GitHub Release assets remain the only distribution channel and the 2.3.0 train continues under this waiver until 2.4.0.
- **Trigger review for 1.43.0** — reviewed 2026-12-28: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the gate is re-reviewed before the next MINOR until 1.44.0.
- **Trigger review for 1.44.0** — reviewed 2026-12-29: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the gate is re-reviewed before the next MINOR until 1.45.0.
- **Trigger review for 2.0.0** — reviewed 2026-12-29: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the gate is re-reviewed before the next MINOR until 2.1.0.
- **Trigger review for 2.1.0** — reviewed 2026-12-29: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the gate is re-reviewed before the next MINOR until 2.2.0.
- **Trigger review for 2.2.0** — reviewed 2026-12-30: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train, so the publish-or-pause mandate is re-decided for this train on the recorded count evidence until 2.3.0.
- **Trigger review for 2.3.0** — reviewed 2027-01-01: the consecutive re-forgiven count reaches the publish-or-pause re-decision trigger at this train (#30); this train re-decides github-only under the 2026-12-29 owner instruction while NUGET_API_KEY remains unprovisioned, ahead of the 2.4.0 decision point, until 2.4.0.
- **Pause decision for 2.3.0** — decided 2027-01-01: github-only the 2026-12-29 owner decision stands while NUGET_API_KEY remains unprovisioned, so GitHub Release assets stay the only distribution channel for this train (#30).

**Decision point (F9-PM-01/02):** the moment `NUGET_API_KEY` (scoped to `BIMSoftwareDev.Crystal.UI*`) is
created, unset `ALLOW_UNPUBLISHED_RELEASE` the same day, run Publish (manual) for the newest release,
and verify liveness manually on nuget.org (the confirm step now probes the flat-container index on a reported-success push, F13-OPS-02; verify manually anyway until the first real push has happened). Until then every tag run
stays green only by forgiveness — the confirm step logs forgiven releases distinctly and warns; review
the variable at each release and remove it as soon as the secret lands.

**Publish-or-pause decision (round-14 F14-PM-03, enforced round-15 F15-PM-04):** consecutive re-forgiven trains are counted in the stamp lines (mechanically checked from 1.29.0); the count reached 12 at 1.30.0 — the decision point. The gate fails a MINOR train whose count would exceed 12 unless the train publishes or carries its own dated waiver: `- **Waiver for X.Y.0** — granted YYYY-MM-DD: <reason> until <next MINOR or a date within 366 days>` (a waiver covers only its own train; a `published` stamp resets the count and is probed for the current train only — a manual Publish run or a CI tag run with a successful `pack-publish` job at the train tag commit, plus BOTH package ids (library and Templates) live on nuget.org — not taken on its wording (round-20 F20-PM-07)). Trains #13 (1.31.0) through #28 (2.1.0) each shipped under their own waiver; the 2.2.0 train shipped under the 2026-12-29 superseding decision recorded below (the instruction to complete audit round 22; the Slider repeat-button theme-key change classifies as a MINOR under the labeling gate), alongside its own waiver line for 2.2.0 recorded below; the 2.3.0 train shipped under its own waiver and dated pause decision below (the 26-E input HelpText style setters are theme-key value changes classifying as MINOR under the labeling gate). PATCH-only releases on the 2.0 train rode the #27 stamp until 2.1.0; PATCH-only releases on the 2.2 train rode the #29 stamp until 2.3.0. Rolling past the decision point on form alone is what the counter exists to prevent. The #30 mixes 6 retroactively documented trains (1.19.0-1.24.0, labeled in their lines) with 24 contemporaneous full-contract trains (1.25.0-2.3.0); unpublished trains since 1.19.0 (the fact): 30.

**Gate re-decision (round-19 F19-PM-03, 2026-12-28; trigger fired and re-decided 2026-12-29, round-22 F22-PM-01):** the decision point (12) was passed on form alone by trains #13-#23; the counter then reached the #25 trigger at 1.43.0 (2026-12-28), and the reviews recorded for trains #25, #26 and #27 (the 2.0.0 MAJOR) deferred the decision again in form. Conscious re-decision recorded 2026-12-29 (at that date): the project entered PATCH-only mode on the 2.0.x line — no new MINOR or MAJOR train ships until the first real nuget.org publish or a fresh dated owner decision superseding this paragraph. PATCH releases continued under the #27 stamp; publishing stayed blocked on provisioning `NUGET_API_KEY` (an owner action, not yet done at that date), and pausing feature trains cost no consumer-visible fix, only new feature trains. Revisit triggers, whichever comes first: the first real nuget.org publish, a second maintainer joining, or 2027-06-28 (the #25 counter trigger has fired and is spent). From train #25 onward a re-forgiven train additionally requires its own dated, train-labeled trigger-review line `- **Trigger review for X.Y.0** — reviewed YYYY-MM-DD: <reason> until <next MINOR or a date within 366 days>` — checker-enforced per train (round-20 F20-PM-02, labeled round-22 F22-PM-05) — unless the train publishes (a `published` stamp resets the count, trigger included). A trigger-review line records a decision, not a deferral: boilerplate that only postpones the fork does not satisfy this paragraph.

**Pause superseded (2026-12-29, round-22 F22-CMP-04):** the PATCH-only pause recorded above is superseded by the owner's instruction of 2026-12-29 to complete audit round 22. The CMP-04 Snackbar coerce callbacks surface as [dp:] segment additions in the snapshot, and the labeling gate (F16-PM-04/F17-PM-02) requires a MINOR train for additions, so 2.1.0 ships as re-forgiven train #28. The pause otherwise stands: no further MINOR train ships until the first publish or a fresh dated owner decision. The same instruction covers the remaining round-22 slices; where the labeling gate requires a MINOR train there (22-F: the Slider repeat-button theme-key change), that train ships re-forgiven under its own waiver (2.2.0, train #29).

**Pause resumption from 2.3.0 (round-23 F23-PM-01, recorded 2026-12-30):** the supersession above is scoped to completing audit round 22, and round 22 is complete, so the PATCH-only pause stands again from train 2.3.0: no MINOR train at or past 2.3.0 ships re-forgiven until the first real publish or a fresh dated owner decision for that train, recorded as `- **Pause decision for X.Y.0** — decided YYYY-MM-DD: publish|github-only <reason>` (a `pause` outcome records that the train does not ship). `--check` enforces the dated artifact from 2.3.0 onward (a `published` stamp exempts its train; a decision older than 366 days is stale at bump time and needs a fresh dated line, round-26 F26-PM-02); this paragraph records the mechanism, not the decision — the decision itself is the `BIMSoftwareDev` account owner's, recorded at train time. PATCH releases on the 2.2.x line continued under the #29 stamp (2.3.x trains ship under stamp #30).

**Publish floor (F9-OPS-01, synced round-25 F25-CON-01):** the manual Publish workflow supports releases **>= v2.0.0** (its
exact-set verifier asserts the exact four-asset set the `publish.yml` header describes: SBOM,
attestations and satellite resource assemblies).
Older releases fail its exact-set assert by design.

**Proven vs unproven (F9-PM-08):** the Publish workflow was exercised end-to-end on the v1.6.0 assets
(run 51480686002) — verification and attestation checks passed and only the push itself failed on the
missing secret. The first real push remains unproven until it happens; both publish paths now probe nuget.org's
flat-container index after a reported-success push (F13-OPS-02), and the first real publish should
still be eyeballed on nuget.org right after it.

When the secret is added later, publish an already-cut release with the manual **Publish (manual)**
workflow (`workflow_dispatch`, input `tag`): it downloads the existing release assets and pushes them.

## Hotfix

Only the newest release is supported (`.github/SUPPORT.md`, `SECURITY.md`), so a hotfix never
branches from an old tag in a way that downgrades version pins. One topology (round-20 F20-PM-03):

1. Author the fix on a branch from the affected release's tag (`fix/vX.Y.Z`).
2. Cherry-pick the fix commit(s) only onto `develop` (the branch is a patch source, never tagged).
3. Run the full checklist steps 1-7 on `develop` (label, bump, notes, MIGRATION bullet, PERF
   re-record if the currency gate demands it, release commit) — the bump, the dated CHANGELOG
   section, the MIGRATION bullet and `docs/releases/<v>.md` all land on `develop`, exactly like a
   normal train.
4. Tag from `develop` via steps 8-10 (fast-forward `main`, tag, watch the tag run), so the tagged
   tree is the same tree step 8 produces from `develop`.
5. Delete the fix branch once the cherry-pick on `develop` is verified (no fix content remains
   reachable only from the branch).

If a newer train has already shipped, land the fix on `develop` the same way (cherry-picking from
the old tag only as a patch source) and let it ride the newest train's next release — never tag a
backport train behind a newer one. `docs/SEMVER.md` describes the compatibility promises.
(Rewritten round-19 F19-PM-05; topology made executable round-20 F20-PM-03.)

## Documentation touched by a release

- `python3 tools/gen_nuget_readme.py` when `README.md` changes (CI runs it with `--check`).
- `python3 tools/gen_tokens_doc.py` when a theme brush or metric changes (CI: `--check`).
- `python3 tools/gen_components_doc.py` when demo sections change (CI: `--check`).
- `docs/MIGRATION.md` — the per-version bullet (checklist step 5; `--check` requires one for every released version from 1.3.0 upward (older versions predate the walkthrough)).
- `docs/PERF.md` — when the slice re-records the performance numbers (checklist step 7).
- `tools/test_bump_version.py` — advance the `CheckEndToEndTests` fixture hardcoded next-train strings (train number, stamp number, stamp/waiver anchors, release-summary file name) to the following train whenever a MINOR ships (round-18 F18-PM-01).
- `docs/AUDIT-*.md` needs no per-release edits. The READMEs need none either, EXCEPT the audit-round index (the Documentation list in `README.md`): it gains one line per audit round shipped, so it never freezes behind the rounds (F13-PM-08).

## Human-written release summaries

Before tagging, write `docs/releases/<version>.md` with a short human summary of the release
(checklist step 4). The pack job prepends it to the release body; the file is required —
`bump_version.py --check` fails a dated release without it, so there is no fallback body.
