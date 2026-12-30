# Security Policy

## Supported versions

Security fixes are made on the latest released version of the library (`main`, whose tag is the newest release ('latest release' = newest GitHub Release assets; the package is not yet published to nuget.org — F13-PM-05); day-to-day work happens on `develop`).

| Version | Supported |
| --- | --- |
| 2.x (latest release, since 2.0.0 on 2026-12-29) | yes |
| 1.x (final release 1.44.1) | security fixes only until 2027-03-29, then no |
| older releases | no |

Only the newest release line is supported for security fixes (see `.github/SUPPORT.md`); after the 2.0.0 transition the final 1.x is security-only until 2027-03-29 - older releases are not patched, upgrade to the newest supported release.

## Reporting a vulnerability

Please do **not** open a public issue for a security problem.

Report it privately through the repository's security advisories:
<https://github.com/BIMSoftwareDev/crystal.ui/security/advisories/new>
(or, for the upstream project, <https://github.com/andreev777/Crystal.UI/security/advisories/new>).

Please include:

- the version and target framework (`net10.0-windows`; pre-2.0 TFMs only for final-1.x reports until 2027-03-29) where the problem occurs;
- a short description of the impact and the steps to reproduce;
- a minimal sample (XAML or C#) if one is possible.

You will get an acknowledgement within a few working days. When the report is confirmed, a fix is prepared and
released, and the advisory is published after users have had time to update.

## Scope

The library itself has no package dependencies, opens no network connections and writes no files;
the main risk surface is markup/XAML and resource parsing, and the resources embedded in the assembly
(`Icons.json` and the bundled fonts). Vulnerabilities in the demo application, the sample, the project template,
the GitHub Actions workflow and the build scripts are in scope too.

## Maintainer review posture

This repository has a single maintainer. Workflow files (`.github/workflows/**`) are therefore
self-governed: no second approval identity exists to require, and a wildcard CODEOWNERS implying
review would be theatre (round-12 F12-OPS-01, accepted risk). Mitigations instead: the branch
ruleset's strict required status checks, SHA-pinned actions, credential-split release jobs and
attestation verification on publish. Revisit when a second maintainer joins: then require
code-owner review for `.github/**` in the branch ruleset. Revisit triggers (round-19 F19-PM-06): a second maintainer
joining, the first nuget.org publish, or 2027-06-28 — whichever comes first.

Accepted residual (round-15 F15-OPS-02): commits, tags and the published packages are
unsigned (no signing key/certificate is configured, and bus factor remains one). Packages
leaving GitHub Release assets are therefore not Authenticode/code-signed; trust rests on
the SBOM, build attestations and SHA-256 digests verified in the release pipeline until a
signing identity exists. Revisit signing at the same triggers as the review posture above (a second
maintainer, the first nuget.org publish, or 2027-06-28, whichever comes first).
