#!/usr/bin/env python3
"""Generates docs/TOKENS.md — the glossary of the Crystal.UI design tokens.

Sources (the theme files are the single source of truth):
  - Themes/Schemes/Light.xaml, Schemes/Dark.xaml — semantic brushes Crystal.Brush.*
    (grouped by section comments, e.g. <!-- Surfaces -->);
  - Themes/Palette/Palette.Light.xaml, Palette.Dark.xaml — the Crystal.Palette.* scales
    (used to show the resulting brush color in each theme);
  - Themes/Tokens/Metrics.xaml — sizes, spacing, typography, motion;
  - Themes/Schemes/Light.xaml — shadows Crystal.Shadow.* (per theme; the Light values are listed).

Run:
    python tools/gen_tokens_doc.py           # regenerate docs/TOKENS.md
    python tools/gen_tokens_doc.py --check   # verify that the document is up to date (CI)
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
THEMES = ROOT / "src" / "Crystal.UI" / "Themes"
OUT = ROOT / "docs" / "TOKENS.md"

_SCHEME_FILE = {name: THEMES / "Schemes" / f"{name}.xaml" for name in ("Light", "Dark")}
_PALETTE_FILE = {name: THEMES / "Palette" / f"Palette.{name}.xaml" for name in ("Light", "Dark")}
_METRICS = THEMES / "Tokens" / "Metrics.xaml"
_SHADOWS = THEMES / "Schemes" / "Light.xaml"

_COMMENT = re.compile(r"<!--\s*(.*?)\s*-->")
_PALETTE_COLOR = re.compile(r'<Color\s+x:Key="([^"]+)">([^<]+)</Color>')
_BRUSH = re.compile(r'<SolidColorBrush\s+x:Key="([^"]+)"\s+Color="([^"]+)"([^/]*)/>')
_OPACITY = re.compile(r'Opacity="([^"]+)"')
_METRIC = re.compile(r'<(sys:\w+|Thickness|Duration|FontFamily|x:Static)\s+x:Key="([^"]+)"\s*(?:Member="([^"]+)")?\s*>?([^<]*)')
_SHADOW = re.compile(r'<DropShadowEffect\s+x:Key="([^"]+)"(.*?)/>', re.S)
_ATTR = re.compile(r'#?\b(\w+)="([^"]+)"')


def _escape_md(text: str) -> str:
    return text.replace("|", "\\|")


def parse_palette(path: Path) -> dict[str, str]:
    text = path.read_text(encoding="utf-8-sig")
    return {key: value.strip().upper() for key, value in _PALETTE_COLOR.findall(text)}


def parse_scheme(path: Path) -> list[tuple[str, str, str, str | None]]:
    """List of (section, key, color, opacity) in file order."""
    rows: list[tuple[str, str, str, str | None]] = []
    section = "Other"
    for line in path.read_text(encoding="utf-8-sig").splitlines():
        comment = _COMMENT.search(line)
        if comment:
            section = comment.group(1).strip()
            continue
        brush = _BRUSH.search(line)
        if not brush:
            continue
        key, color, tail = brush.group(1), brush.group(2), brush.group(3)
        opacity_match = _OPACITY.search(tail)
        rows.append((section, key, color, opacity_match.group(1) if opacity_match else None))
    return rows


def resolve_color(value: str, palette: dict[str, str]) -> str:
    """{StaticResource Crystal.Palette.X.Y} -> #RRGGBB (or the original literal)."""
    match = re.fullmatch(r"\{StaticResource\s+([^}]+)\}", value.strip())
    if not match:
        return value.strip().upper()
    return palette.get(match.group(1).strip(), value.strip())


def format_brush_cell(color: str, opacity: str | None, palette: dict[str, str]) -> str:
    hex_value = resolve_color(color, palette)
    return f"{hex_value} ×{opacity}" if opacity else hex_value


def parse_metrics(path: Path) -> list[tuple[str, str, str]]:
    """(element type, key, value) from Metrics.xaml."""
    rows: list[tuple[str, str, str]] = []
    text = path.read_text(encoding="utf-8-sig")
    for match in _METRIC.finditer(text):
        tag, key, member, body = match.group(1), match.group(2), match.group(3), match.group(4)
        value = member.strip() if member else body.strip()
        value = value.split("pack://")[-1].split("#")[-1] if "pack://" in value else value
        rows.append((tag, key, value))
    return rows


def parse_shadows(path: Path) -> list[tuple[str, dict[str, str]]]:
    rows: list[tuple[str, dict[str, str]]] = []
    text = path.read_text(encoding="utf-8-sig")
    for match in _SHADOW.finditer(text):
        attrs = {name: value for name, value in _ATTR.findall(match.group(2))}
        rows.append((match.group(1), attrs))
    return rows


def build() -> str:
    palettes = {name: parse_palette(path) for name, path in _PALETTE_FILE.items()}
    schemes = {name: parse_scheme(path) for name, path in _SCHEME_FILE.items()}

    light_rows = schemes["Light"]
    dark_by_key = {key: (color, opacity) for _, key, color, opacity in schemes["Dark"]}

    lines: list[str] = [
        "# Crystal.UI design token glossary",
        "",
        "This document is generated from the theme files (`tools/gen_tokens_doc.py`); do not edit it by hand.",
        "",
        "Three layers of color:",
        "",
        "1. **Palette** (`Crystal.Palette.*`) — raw scales, the same names in Light and Dark.",
        "2. **Semantic brushes** (`Crystal.Brush.*`) — what the controls and templates use.",
        "   Change those (see [COMPANY-THEME.md](COMPANY-THEME.md)).",
        "3. **Metrics and shadows** (`Crystal.Radius.*`, `Crystal.Spacing.*`, `Crystal.FontSize.*`, `Crystal.Shadow.*`).",
        "",
        "Refer to the keys in XAML through `{DynamicResource ...}` so that the theme and `BaseRadius` update on the fly.",
        "",
        "## Token inventory",
        "",
        "| Family | Key count | File |",
        "| --- | ---: | --- |",
        f"| Brushes `Crystal.Brush.*` | {len(light_rows)} | `Themes/Schemes/Light.xaml`, `Dark.xaml` |",
        f"| Metrics (sizes, spacing, fonts, motion) | {len(parse_metrics(_METRICS))} | `Themes/Tokens/Metrics.xaml` |",
        f"| Shadows `Crystal.Shadow.*` | {len(parse_shadows(_SHADOWS))} | `Themes/Schemes/Light.xaml` |",
        f"| Radius scale `Crystal.Radius.*` | 25 generated keys | `CrystalTheme.ApplyRadiusScale` |",
        f"| Palette Light / Dark | {len(palettes['Light'])} / {len(palettes['Dark'])} | `Themes/Palette/Palette.Light.xaml`, `Palette.Dark.xaml` |",
        "",
        "## Semantic brushes (`Crystal.Brush.*`)",
        "",
        "In the table the names carry no `Crystal.Brush.` prefix: the XAML key is `Crystal.Brush.<Name>`. "
        "The value is the resulting palette color in the theme; `×0.3` means `Opacity=\"0.3\"` on the brush.",
        "",
    ]

    section: str | None = None
    for row_section, key, color, opacity in light_rows:
        if row_section != section:
            if section is not None:
                lines.append("")
            section = row_section
            lines.append(f"### {section}")
            lines.append("")
            lines.append("| Brush | Light | Dark |")
            lines.append("| --- | --- | --- |")
        name = key.removeprefix("Crystal.Brush.")
        dark = dark_by_key.get(key)
        dark_cell = format_brush_cell(dark[0], dark[1], palettes["Dark"]) if dark else "—"
        light_cell = format_brush_cell(color, opacity, palettes["Light"])
        lines.append(f"| `{name}` | {light_cell} | {dark_cell} |")
    lines.append("")

    lines += [
        "## Metrics (`Themes/Tokens/Metrics.xaml`)",
        "",
        "| Key | Value |",
        "| --- | --- |",
    ]
    for _, key, value in parse_metrics(_METRICS):
        lines.append(f"| `{key}` | {_escape_md(value)} |")
    lines.append("")

    lines += [
        "## Radius scale (`Crystal.Radius.*`)",
        "",
        "Generated in code by `CrystalTheme.ApplyRadiusScale` from `BaseRadius` (default 6): change the base",
        "radius and the whole scale follows. Values below are at the default base radius.",
        "",
        "| Key | Formula | Value at base radius 6 |",
        "| --- | --- | ---: |",
    ]
    radius_rows = [
        ("Crystal.Radius.Base", "r", 6),
        ("Crystal.Radius.Sm", "r × 0.6", 3.6),
        ("Crystal.Radius.Md", "r × 0.8", 4.8),
        ("Crystal.Radius.Lg", "r", 6),
        ("Crystal.Radius.Xl", "r × 1.4", 8.4),
        ("Crystal.Radius.2Xl", "r × 1.8", 10.8),
        ("Crystal.Radius.3Xl", "r × 2.2", 13.2),
        ("Crystal.Radius.4Xl", "r × 2.6", 15.6),
        ("Crystal.Radius.Control", "Lg", 6),
        ("Crystal.Radius.Card", "Xl", 8.4),
        ("Crystal.Radius.Window", "2Xl", 10.8),
        ("Crystal.Radius.Button", "Lg", 6),
        ("Crystal.Radius.Button.Xs", "min(Md, 10)", 4.8),
        ("Crystal.Radius.Button.Sm", "min(Md, 12)", 4.8),
        ("Crystal.Radius.Button.Ring", "Lg + 3", 9),
        ("Crystal.Radius.Button.Ring.Compact", "min(Md, 12) + 3", 7.8),
        ("Crystal.Radius.ToolTip", "Md", 4.8),
        ("Crystal.Radius.ToolTip.Rich", "Xl", 8.4),
        ("Crystal.Radius.Kbd", "Sm", 3.6),
        ("Crystal.Radius.Tag.Sm", "min(Md, 8)", 4.8),
        ("Crystal.Radius.Tag", "min(Lg, 10)", 6),
        ("Crystal.Radius.Tag.Ring", "min(Lg, 10) + 3", 9),
        ("Crystal.Radius.Popover", "Xl", 8.4),
        ("Crystal.Radius.MenuItem", "Md", 4.8),
        ("Crystal.Radius.Actionbar", "Xl", 8.4),
    ]
    for key, formula, value in radius_rows:
        lines.append(f"| `{key}` | {formula} | {value:g} |")
    lines.append("")

    lines += [
        "## Shadows (`Themes/Schemes/Light.xaml`)",
        "",
        "| Key | BlurRadius | ShadowDepth | Opacity |",
        "| --- | ---: | ---: | ---: |",
    ]
    for key, attrs in parse_shadows(_SHADOWS):
        if "BlurRadius" not in attrs:
            continue
        lines.append(
            f"| `{key}` | {attrs.get('BlurRadius', '—')} | {attrs.get('ShadowDepth', '—')} | {attrs.get('Opacity', '—')} |"
        )
    lines += [
        "",
        "## Elevation and shadows by meaning",
        "",
        "`Elevation` (`ElevationAssist.Elevation`) picks a shadow from the `Crystal.Shadow.*` scale: "
        "`Sm` for cards and tooltips, `Md` for menus and popovers, `Lg`/`Xl` for dialogs and drawers.",
        "For contrast, text on `Primary`/`Destructive`/`Success`/`Warning` takes the paired `*.Foreground`, "
        "and error text on a surface uses `Destructive.Text` (not the saturated `Destructive`).",
        "",
    ]
    return "\n".join(lines)


def main() -> int:
    expected = build()
    if "--check" in sys.argv[1:]:
        if not OUT.exists():
            print(f"docs/TOKENS.md is missing: run `python tools/gen_tokens_doc.py`.", file=sys.stderr)
            return 1
        current = OUT.read_text(encoding="utf-8").replace("\r\n", "\n")
        if current != expected:
            print(
                "docs/TOKENS.md is out of date: run `python tools/gen_tokens_doc.py` and commit the result.",
                file=sys.stderr,
            )
            return 1
        print(f"docs/TOKENS.md is up to date: {len(expected.splitlines())} lines.")
        return 0

    OUT.write_text(expected, encoding="utf-8")
    print(f"written {OUT} ({len(expected.splitlines())} lines)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
