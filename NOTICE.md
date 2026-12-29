# Notice

Crystal.UI is distributed under the MIT License (see `LICENSE.txt`).

## Third-party assets

The library embeds the following third-party assets:

| Asset | Where | License | Copyright |
| --- | --- | --- | --- |
| Lucide icons (vector paths, `PackIconKind` / `Themes/Resources/Icons.json`) | `src/Crystal.UI/Themes/Resources/Icons.json` | ISC License (Feather-derived icons: MIT) | Lucide Contributors — https://lucide.dev; Feather-derived icons: Cole Bemis (MIT) |
| Inter font | `src/Crystal.UI/Themes/Resources/Inter.ttf` | SIL Open Font License 1.1 | The Inter Project Authors — https://github.com/rsms/inter |
| Inter font (preview copy) | `samples/CrystalClashRevitDemo/preview/fonts/Inter.ttf` (byte copy of the row above, for the HTML previews) | SIL Open Font License 1.1 | The Inter Project Authors — https://github.com/rsms/inter |
| Comfortaa font | `src/Crystal.UI/Themes/Resources/Comfortaa.ttf` | SIL Open Font License 1.1 | Copyright 2011 The Comfortaa Project Authors (https://github.com/alexeiva/comfortaa), with Reserved Font Name "Comfortaa". |
| Geist Mono font | `src/Crystal.UI/Themes/Resources/GeistMono.ttf` | SIL Open Font License 1.1 | Copyright 2024 The Geist Project Authors (https://github.com/vercel/geist-font.git) |
| Comfortaa font (preview copy) | `samples/CrystalClashRevitDemo/preview/fonts/Comfortaa.ttf` (byte copy of the Comfortaa row above, for the HTML previews) | SIL Open Font License 1.1 | Copyright 2011 The Comfortaa Project Authors (https://github.com/alexeiva/comfortaa), with Reserved Font Name "Comfortaa". |
| Geist Mono font (preview copy) | `samples/CrystalClashRevitDemo/preview/fonts/GeistMono.ttf` (byte copy of the Geist Mono row above, for the HTML previews) | SIL Open Font License 1.1 | Copyright 2024 The Geist Project Authors (https://github.com/vercel/geist-font.git) |
| Geist Mono font (demo copy) | `src/Crystal.UI.Demo/resources/GeistMono.ttf` (byte copy of the library Geist Mono row above, for the demo app) | SIL Open Font License 1.1 | Copyright 2024 The Geist Project Authors (https://github.com/vercel/geist-font.git) |

Byte-identical copies: `Inter.ttf` (md5 `e19174fb2c0e19b1fa67492a07886c75`) at both Inter paths above, `Comfortaa.ttf` (md5 `42b921159cd07c3066f5869927912383`) at both Comfortaa paths, and `GeistMono.ttf` (md5 `6f1feca64cb7b01d74b2a62a1f63e050`) at all three Geist Mono paths — every committed font path is listed exactly once in the table above (round-17 F17-UP-01).

The full texts of the ISC License and the SIL Open Font License 1.1 are available at
https://opensource.org/license/isc-license-txt and https://openfontlicense.org respectively.

## Licence completion (round-19 F19-UP-03)

Upstream's `LICENSE.txt` at the pinned base `db199fa` ships the unfilled MIT placeholder
(`[year] [fullname]`). This fork's `LICENSE.txt` asserts `Copyright (c) 2026 andreev777 (Crystal.UI)`
for the upstream base on the basis of upstream's own csproj Company/Authors metadata and its
2026-12-14/15 commit history (fork completion line added to `LICENSE.txt` 2026-12-17; basis recorded here 2026-12-28, round-20 F20-UP-04); the MIT permission text itself is unchanged.

The Lucide `Icons.json` snapshot was vendored with the upstream repository; the fork file is that vendored snapshot after `tools/trim_icons.py` coordinate rounding (all 1,540 keys identical to upstream, path coordinates rounded to one decimal; round-20 F20-UP-05), and it is the rounded file the SBOM hashes; no upstream Lucide
release identifier was recorded at vendoring time, so the SBOM identifies it by content hash
(`snapshot-<first 12 of the SHA-256>`). There is no importer in this tree: refreshing the snapshot
is a manual procedure. Download the current `Icons.json` export from https://lucide.dev (the exact
artifact the site distributes), replace `src/Crystal.UI/Themes/Resources/Icons.json` with it, run
`python tools/trim_icons.py` (coordinate rounding) and `python tools/trim_icons.py --check`, then
maintain the `PackIconKind` enum by hand (1,540 members today) so its members match the new icon
names — the `[Description]` values are the JSON keys — and review the public-API snapshot diff
and goldens like any other change. The SBOM identifier follows the new content automatically.
Icons Lucide carried over from Feather keep the Feather MIT license (Cole Bemis); Lucide
additions and modifications are ISC — which is why the table row above names both licenses and
both copyrights for the one merged component.

UI mechanics in this fork are inspired by shadcn/ui and Material Design patterns, and the palette
direction by GitHub Primer; no code or XAML from those projects is included. "Original
implementations" describes authorship of the code — the upstream base and this fork alike were
written from scratch for this library — not independence from those design systems, whose visual
language and mechanics both deliberately follow.

## Fork

This repository is a fork of https://github.com/andreev777/Crystal.UI maintained by
BIMSoftwareDev (https://github.com/BIMSoftwareDev/crystal.ui). The upstream author's MIT notice, completed with the fork's contributors, is in `LICENSE.txt`.
The package icon `crystal-256.png` is artwork carried over from the upstream repository (MIT).
