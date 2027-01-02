# Upstream policy

Crystal.UI is a fork of [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) (the
`Crystal.UI` 1.0.0 package). The fork is developed independently on `develop`/`main`; the tag
`upstream-v1.0.0` marks the exact upstream commit the fork started from.

## Rules we keep

- **No upstream PRs by default.** The fork has diverged far beyond a reviewable PR (most files
  differ: at the 2027-01-02 recount counted at `e78c471` (the v2.3.23 tag tree), 1037 fork commits since the `db199fa` baseline, 1001 files
  changed (+130,299/-33,661 lines, 50 files deleted), 287 of 327 upstream files differing (87.8%), 276 of 313
  `src/` files (88.2%)). Open an upstream PR only when the maintainer asks for one, or a fix is
  tiny and self-contained - and any outbound PR must also carry a `net48`/`net8.0-windows`
  backport build proof against the upstream TFMs (the fork builds `net10.0-windows`/
  LangVersion 13 only since 2.0.0, upstream at the base is `net48;net8.0-windows`/LangVersion
  latest); without that proof a fix is not "tiny" however small its fork-side diff
  (round-22 F22-UP-04).
- **The fork ships as `BIMSoftwareDev.Crystal.UI`.** The name `Crystal.UI` on nuget.org is the
  upstream package; the fork never publishes under it. The fork package
  `BIMSoftwareDev.Crystal.UI` is not yet on nuget.org (GitHub Release assets only until
  a publish key is provisioned) — always reference the qualified id, never `Crystal.UI`. Disclosure carried until first publish:
  re-checked 2026-12-31 — both fork flat-containers still answer 404 while upstream `Crystal.UI`
  1.0.0 is live; this bullet closes on the first successful publish (round-19 F19-UP-01).
- **Credit stays.** `LICENSE.txt` opens with the upstream author's MIT notice (andreev777), completed with the fork contributors in `LICENSE.txt` itself (fork line added 2026-12-17; completion basis recorded in `NOTICE.md` 2026-12-28 — the two records previously disagreed on the date, round-20 F20-UP-04); `NOTICE.md` lists the third-party assets (fonts, Lucide icons).
- **Last checked 2027-01-02 (re-verified by ls-remote and a widened fetch):** upstream `HEAD`/`main` still at `db199fad3ea3` (the `upstream-v1.0.0` baseline) — zero drift (0 commits behind; ahead-count — anchored recount above), and no upstream tag or `Crystal.UI` nuget version beyond upstream 1.0.0 was found.
- **Upstream `Latest` anomaly (round-19 F19-UP-02):** upstream's single GitHub Release `1.0.0`
  carries tagName `Latest` pointing at `a6ff86f` "Initial commit" — 10 commits behind the pinned
  base `db199fa`. Never sync from `Latest`: the baseline is the pinned commit `db199fa` (tag
  `upstream-v1.0.0`), and `Latest` is a wrong-base trap for a future sync done by release name.
- **Package provenance vs pinned base (round-20 F20-UP-02):** the upstream nuget package `Crystal.UI` 1.0.0 carries nuspec repository commit `8d1bbecd374d047025d988f4bbaccf2b52ab81eb`, which is not an ancestor of `db199fa` and whose object is absent locally (an orphaned release-branch commit). A recursive tree compare of `8d1bbec` against `db199fa` shows differences only outside `src/` (docs PNGs, `.gitignore`, `Crystal.UI.slnx`, `README.md`) — zero `src/` differences — so the pinned base remains `db199fa`; never "correct" the baseline to the unreachable provenance commit.
- **Tiny-fix offers (round-14 F14-UP-10):** two upstream-worthy fixes have been carried in audit
  notes since round 12 without ever being identified in this repository; upstream remains
  byte-static at the baseline, so the carry is dropped with this recorded rationale. Any future
  tiny-fix offer is recorded here with its commit hash and date before it is made.

## If upstream revives

1. Fetch it (`git remote add upstream https://github.com/andreev777/Crystal.UI` if the remote is
   missing, then widen the fetch and pin the remote read-only). Fetch every branch, not just `main`
   (round-21 F21-UP-02): `git fetch upstream '+refs/heads/*:refs/remotes/upstream/*' --tags`, and diff
   every upstream branch (plus any open upstream PR head) against the baseline tag. Open PR heads live outside the heads refspec, so fetch them explicitly before diffing: `git ls-remote upstream 'refs/pull/*/head'` lists them and `git fetch upstream '+refs/pull/*/head:refs/remotes/upstream/pr/*'` materializes them; diff every fetched `upstream/pr/*` against the baseline tag and ignore closed PR heads (check state via the API `pulls?state=open`, not ref presence alone) (round-25 F25-UP-01). For example,
   `git diff upstream-v1.0.0..upstream/main --stat` per branch. Also check upstream tags/releases and the
   `Crystal.UI` nuget package versions for anything the branch diff would miss. Make the remote
   push-proof at setup (if the remote already exists from before this procedure, re-apply all
   pinning commands - the fetch URL write below, the fetch-refspec config write below and this
   push-proof; round-22 F22-UP-03 re-pinned this very checkout that way, and `git remote -v` there
   now shows the placeholder push url): `git remote set-url upstream https://github.com/andreev777/Crystal.UI`
   (the fetch URL itself; a separately-set pushurl is left untouched, round-28 F28-UP-02), then
   `git remote set-url --push upstream https://invalid.invalid/upstream-push-disabled`
   (a non-routable placeholder) so a stray push can never land upstream. Pin the widened fetch refspec in config (a fetch argument alone materializes refs for that run but persists nothing for a pre-existing narrow remote): `git config --replace-all remote.upstream.fetch '+refs/heads/*:refs/remotes/upstream/*'`.
   Review any `LICENSE.txt` delta explicitly before syncing (attribution terms ride along with code).
2. Cherry-pick only isolated fixes, one at a time, onto `develop` (never directly onto `main`),
   first passing a target-framework/LangVersion compatibility check (a revived upstream fix
   targeting `net48`/`net8.0-windows` must be retargeted for the fork's single
   `net10.0-windows`/LangVersion 13 build before the usual guards mean anything), then with the
   usual guards (public-API snapshot diff review plus the snapshot-only reclassification in `docs/EXECUTED-COVERAGE.md` in the same change, goldens, resx parity across the neutral file and its 20 satellites plus the Get-literal/neutral-key bijection pin (`LocalizationTests.CrystalStrings_get_literals_match_the_neutral_resx_keys` - new strings go through `CrystalStrings` accessors, and a key without a literal or a literal without a key fails it), harvest of the generated test-name lists and of `docs/PERF.md`/`docs/EXECUTED-COVERAGE.md` when measurement inputs or the snapshot-only set move, a PERF re-record when measurement inputs change, bump --check label classification, CI green) (round-22 F22-UP-04, round-25 F25-UP-02). Never merge upstream wholesale — the fork's token system, tests and
   release pipeline assume the fork's layout.
3. After a sync lands, move the baseline tag deliberately (record the sync in `CHANGELOG.md` and
   the audit progress first), then recreate it annotated and force-push the move (record the sync in the commit message):
   `git tag -d upstream-v1.0.0 && git tag -a upstream-v1.0.0 <new-base> -m "Upstream baseline: <upstream-ref> (<short-sha>)" && git push -f origin upstream-v1.0.0`.
   Verify the move landed before continuing: `git ls-remote origin "refs/tags/upstream-v1.0.0^{}"` must print exactly one peeled line whose sha equals `<new-base>` — a rejected or interrupted force-push otherwise leaves the local baseline tag silently diverged from `origin` and the next sync diffs against the wrong base (round-20 F20-UP-07). The tag move lands in the same change as the "last checked" recount above: recompute the divergence numbers in the rules and last-checked bullets against `<new-base>` (anchor = the then-current fork commit — the tag/parent tree when the recount lands in the ship-log, so HEAD reads +1; a routine non-sync ship-log re-anchors the rules bullet at its parent/tag tree the same
   way, round-28 F28-UP-01) in that same docs update, so the printed counts never describe the old baseline after the tag moves.
   An annotated tag keeps a peeled-ref audit trail a lightweight move loses.

Fork PRs #3 and #4 to upstream were opened during the early rounds and withdrawn/closed without
review (2026-12); no upstream PR is open and none is planned by default (see the rules above).

## Maintainers

The bus factor is currently one (round-6 F6-UP-05): all commits since the `db199fa` baseline are by BIMSoftwareDev and unsigned
(no signing key configured). A second maintainer with push access is the real fix, not a document —
until then, the `main`/`develop` rulesets (required checks, admin bypass) and the CI gates are the
guardrail.

Baseline tag: `upstream-v1.0.0` points at `db199fa` (the upstream 1.0.0 release merge). It was first pushed at the root commit `a6ff86f` by mistake in 6-D and force-moved to `db199fa` in 7-D and converted to an annotated tag at the same commit in round 9 (9-D); that recorded move is intentional.
