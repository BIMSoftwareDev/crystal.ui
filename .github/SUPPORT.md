# Support

Crystal.UI (this fork) is maintained by BIMSoftwareDev.

- **Releases**: cut per fix batch from `main`; patch versions within the newest release line (see `docs/SEMVER.md`).
  The newest release (2.x since 2.0.0) is the supported one; older releases are not patched.
- **Support window**: only the newest release line is supported (2.x since 2.0.0; security fixes included); older
  releases are not patched. There is no LTS branch and no calendar window — releases ship per fix
  batch, so a given version can be superseded the same day; upgrading within the newest release line is the supported
  path (see `docs/SEMVER.md`). Pin an exact version only together with a vendored copy of the package. Since 2.0.0 (2026-12-29) support is 2.x; the final 1.x release (1.44.1) gets security fixes for a 90-day overlap only, then upgrade or vendor it.
- **Questions and bugs**: GitHub issues on this repository. Include the package name (`BIMSoftwareDev.Crystal.UI` or `BIMSoftwareDev.Crystal.UI.Templates` - they share a version, so the version alone is ambiguous), the version, the target
  framework (`net10.0-windows`) and a minimal XAML/C# sample.
- **Security**: use private vulnerability reporting (see `SECURITY.md` at the repository root),
  not a public issue.

Response times are best effort (single maintainer); there is no SLA.
