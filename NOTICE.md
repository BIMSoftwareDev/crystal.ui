# Notice

Crystal.UI is distributed under the MIT License (see `LICENSE.txt`).

## Third-party assets

The library embeds the following third-party assets:

| Asset | Where | License | Copyright |
| --- | --- | --- | --- |
| Lucide icons (vector paths, `PackIconKind` / `Themes/Resources/Icons.json`) | `src/Crystal.UI/Themes/Resources/Icons.json` | ISC License (Feather-derived icons: MIT) | Lucide Contributors — https://lucide.dev; Feather-derived icons: Cole Bemis (MIT) |
| Inter font | `src/Crystal.UI/Themes/Resources/Inter.ttf` | SIL Open Font License 1.1 | The Inter Project Authors — https://github.com/rsms/inter |
| Comfortaa font | `src/Crystal.UI/Themes/Resources/Comfortaa.ttf` | SIL Open Font License 1.1 | Copyright 2011 The Comfortaa Project Authors (https://github.com/alexeiva/comfortaa), with Reserved Font Name "Comfortaa". |
| Geist Mono font | `src/Crystal.UI/Themes/Resources/GeistMono.ttf` | SIL Open Font License 1.1 | Copyright 2024 The Geist Project Authors (https://github.com/vercel/geist-font.git) |

The full texts of the ISC License and the SIL Open Font License 1.1 are available at

The Lucide `Icons.json` snapshot was vendored with the upstream repository; no upstream Lucide
release identifier was recorded at vendoring time, so the SBOM identifies it by content hash
(`snapshot-<first 12 of the SHA-256>`). To refresh it, export the icon set from
https://lucide.dev and re-run `tools/trim_icons.py`.
https://opensource.org/license/isc-license-txt and https://openfontlicense.org respectively.

UI mechanics in this fork are inspired by shadcn/ui and Material Design patterns, and the palette
direction by GitHub Primer; no code from those projects is included — all XAML and styles are
original to this repository.

## Fork

This repository is a fork of https://github.com/andreev777/Crystal.UI maintained by
BIMSoftwareDev (https://github.com/BIMSoftwareDev/crystal.ui). The upstream author's MIT notice, completed with the fork's contributors, is in `LICENSE.txt`.
The package icon `crystal-256.png` is artwork carried over from the upstream repository (MIT).
