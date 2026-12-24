# Upstream policy

Crystal.UI is a fork of [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) (the
`Crystal.UI` 1.0.0 package). The fork is developed independently on `develop`/`main`; the tag
`upstream-v1.0.0` marks the exact upstream commit the fork started from.

## Rules we keep

- **No upstream PRs by default.** The fork has diverged far beyond a reviewable PR (most files
  differ). Open an upstream PR only when the maintainer asks for one, or a fix is tiny and
  self-contained.
- **The fork ships as `BIMSoftwareDev.Crystal.UI`.** The name `Crystal.UI` on nuget.org is the
  upstream package; the fork never publishes under it.
- **Credit stays.** `LICENSE.txt` keeps the original MIT notice; `NOTICE.md` lists the third-party
  assets (fonts, Lucide icons).

## If upstream revives

1. Fetch it (`git remote add upstream https://github.com/andreev777/Crystal.UI` if the remote is
   missing) and diff against the baseline tag:
   `git diff upstream-v1.0.0..upstream/main --stat`.
2. Cherry-pick only isolated fixes, one at a time, with the usual guards (public-API snapshot diff
   review, goldens, CI green). Never merge upstream wholesale — the fork's token system, tests and
   release pipeline assume the fork's layout.
3. After a sync lands, move the baseline tag deliberately (record the sync in `CHANGELOG.md` and
   the audit progress first), then recreate it annotated and force-push the move (record the sync in the commit message):
   `git tag -d upstream-v1.0.0 && git tag -a upstream-v1.0.0 <new-base> -m "Upstream baseline: <upstream-ref> (<short-sha>)" && git push -f origin upstream-v1.0.0`.
   An annotated tag keeps a peeled-ref audit trail a lightweight move loses.

## Maintainers

The bus factor is currently one (round-6 F6-UP-05): all commits are by BIMSoftwareDev and unsigned
(no signing key configured). A second maintainer with push access is the real fix, not a document —
until then, the `main`/`develop` rulesets (required checks, admin bypass) and the CI gates are the
guardrail.

Baseline tag: `upstream-v1.0.0` points at `db199fa` (the upstream 1.0.0 release merge). It was first pushed at the root commit `a6ff86f` by mistake in 6-D and force-moved to `db199fa` in 7-D and converted to an annotated tag at the same commit in round 9 (9-D); that recorded move is intentional.
