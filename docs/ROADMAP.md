# Roadmap and known issues

Where the library is going, and what is knowingly imperfect today. Open audit items that outlive a
slice live here instead of only inside the audit rounds in this folder.

## Near term

- **Publish to nuget.org as `BIMSoftwareDev.Crystal.UI`** — blocked on the `NUGET_API_KEY`
  repository secret; once it exists, the manual Publish workflow publishes the current GitHub
  Release (see [RELEASE.md](RELEASE.md)).
- **2.0.0 removal train (done, 2026-12-29)** — the 83 inventoried `[Obsolete]` members were removed in 2.0.0; see [2.0.0.md](releases/2.0.0.md) for the shipped shape. The default and `--revit2027` template variants are the survivors.
- **Package signing** — waits for a signing certificate; decision revisit **2027-06-28** (with the gate re-decision): if no maintainer-held certificate exists by then, signing is dropped from this roadmap rather than carried indefinitely. Until then, releases carry build-provenance
  attestations and a CycloneDX SBOM.
- **Support window** — stated in `.github/SUPPORT.md` (newest release line only, 2.x since 2.0.0; no LTS branch); releases ship per fix batch; the final 1.x (1.44.1) gets security fixes only until **2027-03-29**, then vendor it (see [SEMVER.md](SEMVER.md)). This stance is revisited only if a corporate consumer pins a version long-term.
- **A second maintainer** — bus factor 1 today (see [UPSTREAM.md](UPSTREAM.md)).

## Known issues

- Commits are unsigned (no signing key on the maintainer machine).
- Continuity: bus factor 1 — the `NUGET_API_KEY` secret, release tagging and waiver self-approval all live in the single `BIMSoftwareDev` account (no separation of duties is possible yet). Recovery path if the account is lost: GitHub account recovery, then re-provision the secret from nuget.org; published GitHub Release assets stay public regardless.
- The demo application is a showcase, not an accessibility reference: a demo-wide automation-name
  pass is still open (round-6 F6-UXW-05 remainder).
- Performance: budgets are warm-JIT, in-process numbers under the CI coverage collector; a cold
  process start is covered only by loose median-of-three smoke budgets (icons 600 ms, theme
  1500 ms, show 2000 ms, total 4000 ms), not distribution-calibrated regression budgets
  (see `docs/PERF.md`).
- No generated docs site — see the decision in this folder's [README.md](README.md).

## Done

See the audit rounds in this folder (`AUDIT-2026-12*.md`): each slice lists what shipped in which
version.
