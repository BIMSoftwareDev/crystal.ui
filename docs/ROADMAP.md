# Roadmap and known issues

Where the library is going, and what is knowingly imperfect today. Open audit items that outlive a
slice live here instead of only inside the audit rounds in this folder.

## Near term

- **Publish to nuget.org as `BIMSoftwareDev.Crystal.UI`** — blocked on the `NUGET_API_KEY`
  repository secret; once it exists, the manual Publish workflow publishes the current GitHub
  Release (see [RELEASE.md](RELEASE.md)).
- **Package signing** — waits for a signing certificate; until then, releases carry build-provenance
  attestations and a CycloneDX SBOM.
- **Support window** — stated in `.github/SUPPORT.md` (newest 1.x only; no LTS branch); releases ship per fix batch.
  stance is revisited only if a corporate consumer pins a version long-term.
- **A second maintainer** — bus factor 1 today (see [UPSTREAM.md](UPSTREAM.md)).

## Known issues

- Commits are unsigned (no signing key on the maintainer machine).
- The demo application is a showcase, not an accessibility reference: a demo-wide automation-name
  pass is still open (round-6 F6-UXW-05 remainder).
- Performance: budgets are warm-JIT, in-process numbers under the CI coverage collector; a cold
  process start is not measured in the test run (see `docs/PERF.md`).
- No generated docs site — see the decision in this folder's [README.md](README.md).

## Done

See the audit rounds in this folder (`AUDIT-2026-12*.md`): each slice lists what shipped in which
version.
