# Upstream policy

Crystal.UI is a fork of [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) (the
`Crystal.UI` 1.0.0 package). The fork is developed independently on `develop`/`main`; the tag
`upstream-v1.0.0` marks the exact upstream commit the fork started from.

## Rules we keep

- **No upstream PRs by default.** The fork has diverged far beyond a reviewable PR (most files
  differ). Open an upstream PR only when the maintainer asks for one, or a fix is tiny and
  self-contained.
- **The fork ships as `BIMSoftwareDev.Crystal.UI`.** The name `Crystal.UI` on nuget.org is the
  upstream package; the fork never publishes under it. The fork package
  `BIMSoftwareDev.Crystal.UI` is not yet on nuget.org (GitHub Release assets only until
  a publish key is provisioned) — always reference the qualified id, never `Crystal.UI`. Disclosure carried until first publish:
  re-checked 2026-12-28 — both fork flat-containers still answer 404 while upstream `Crystal.UI`
  1.0.0 is live; this bullet closes on the first successful publish (round-19 F19-UP-01).
- **Credit stays.** `LICENSE.txt` opens with the upstream author's MIT notice (andreev777), completed with the fork contributors (completion recorded 2026-12-27); `NOTICE.md` lists the third-party assets (fonts, Lucide icons).
- **Last checked 2026-12-28 (re-verified by ls-remote):** upstream `HEAD`/`main` still at `db199fad3ea3` (the `upstream-v1.0.0` baseline) — zero drift, and no upstream tag or `Crystal.UI` nuget version beyond upstream 1.0.0 was found.
- **Upstream `Latest` anomaly (round-19 F19-UP-02):** upstream's single GitHub Release `1.0.0`
  carries tagName `Latest` pointing at `a6ff86f` "Initial commit" — 11 commits behind the pinned
  base `db199fa`. Never sync from `Latest`: the baseline is the pinned commit `db199fa` (tag
  `upstream-v1.0.0`), and `Latest` is a wrong-base trap for a future sync done by release name.
- **Tiny-fix offers (round-14 F14-UP-10):** two upstream-worthy fixes have been carried in audit
  notes since round 12 without ever being identified in this repository; upstream remains
  byte-static at the baseline, so the carry is dropped with this recorded rationale. Any future
  tiny-fix offer is recorded here with its commit hash and date before it is made.

## If upstream revives

1. Fetch it (`git remote add upstream https://github.com/andreev777/Crystal.UI` if the remote is
   missing, then `git fetch upstream --tags`) and diff against the baseline tag:
   `git diff upstream-v1.0.0..upstream/main --stat`. Also check upstream tags/releases and the `Crystal.UI` nuget package versions for anything the branch diff would miss.
   Review any `LICENSE.txt` delta explicitly before syncing (attribution terms ride along with code).
2. Cherry-pick only isolated fixes, one at a time, onto `develop` (never directly onto `main`), with the usual guards (public-API snapshot diff
   review, goldens, CI green). Never merge upstream wholesale — the fork's token system, tests and
   release pipeline assume the fork's layout.
3. After a sync lands, move the baseline tag deliberately (record the sync in `CHANGELOG.md` and
   the audit progress first), then recreate it annotated and force-push the move (record the sync in the commit message):
   `git tag -d upstream-v1.0.0 && git tag -a upstream-v1.0.0 <new-base> -m "Upstream baseline: <upstream-ref> (<short-sha>)" && git push -f origin upstream-v1.0.0`.
   An annotated tag keeps a peeled-ref audit trail a lightweight move loses. Update the "last checked" date below in the same commit.

Fork PRs #3 and #4 to upstream were opened during the early rounds and withdrawn/closed without
review (2026-12); no upstream PR is open and none is planned by default (see the rules above).

## Maintainers

The bus factor is currently one (round-6 F6-UP-05): all commits are by BIMSoftwareDev and unsigned
(no signing key configured). A second maintainer with push access is the real fix, not a document —
until then, the `main`/`develop` rulesets (required checks, admin bypass) and the CI gates are the
guardrail.

Baseline tag: `upstream-v1.0.0` points at `db199fa` (the upstream 1.0.0 release merge). It was first pushed at the root commit `a6ff86f` by mistake in 6-D and force-moved to `db199fa` in 7-D and converted to an annotated tag at the same commit in round 9 (9-D); that recorded move is intentional.
