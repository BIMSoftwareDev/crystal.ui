# Support

Crystal.UI (this fork) is maintained by BIMSoftwareDev.

- **Releases**: cut per fix batch from `main`; patch versions within the newest release line (see `docs/SEMVER.md`).
  The newest release (2.x since 2.0.0) is the supported one; older releases are not patched.
- **Support window**: only the newest release line is supported (2.x since 2.0.0; security fixes included); older
  releases are not patched. There is no LTS branch and no calendar window for 2.x — releases ship per fix
  batch, so a given version can be superseded the same day; upgrading within the newest release line is the supported
  path (see `docs/SEMVER.md`). Pin an exact version only together with a vendored copy of the package. Since 2.0.0 (2026-12-29) support is 2.x; the final 1.x release (1.44.1) gets security fixes only until **2027-03-29**, then upgrade or vendor it. Fixes in this window ride the newest 2.x train only; no separate 1.44.x backport train is cut.
- **Questions and bugs**: GitHub issues on this repository. Include the package name (`BIMSoftwareDev.Crystal.UI` or `BIMSoftwareDev.Crystal.UI.Templates` - they share a version, so the version alone is ambiguous), the version, the target
  framework (`net10.0-windows`) and a minimal XAML/C# sample.
- **Security**: use private vulnerability reporting (see `SECURITY.md` at the repository root),
  not a public issue.

Response times are best effort (single maintainer); there is no SLA.
