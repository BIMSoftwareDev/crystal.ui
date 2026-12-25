#!/usr/bin/env python3
"""Generates docs/TOKENS.md — the glossary of the Crystal.UI design tokens.

Sources (the theme files are the single source of truth):
  - Themes/Schemes/Light.xaml, Schemes/Dark.xaml — semantic brushes Crystal.Brush.*
    (grouped by section comments, e.g. <!-- Surfaces -->);
  - Themes/Schemes/HighContrast.xaml — the same semantic brushes mapped to SystemColors roles;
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
_SCHEME_FILES = {name: THEMES / "Schemes" / f"{name}.xaml" for name in ("Light", "Dark", "HighContrast")}

_COMMENT = re.compile(r"<!--\s*(.*?)\s*-->")
_PALETTE_COLOR = re.compile(r'<Color\s+x:Key="([^"]+)">([^<]+)</Color>')
_BRUSH = re.compile(r'<SolidColorBrush\s+x:Key="([^"]+)"\s+Color="([^"]+)"([^/]*)/>')
_OPACITY = re.compile(r'Opacity="([^"]+)"')
_METRIC = re.compile(r'<(sys:\w+|Thickness|Duration|FontFamily|FontWeight|x:Static|CubicEase|SineEase|BackEase|BounceEase|CircleEase|ElasticEase|ExponentialEase|PowerEase|QuadraticEase|QuarticEase|QuinticEase)\s+x:Key="([^"]+)"((?:\s+[^>]*?)?)(?:/>|>([^<]*))')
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
        tag, key, attrs, body = match.group(1), match.group(2), match.group(3) or "", match.group(4)
        member = re.search(r'Member="([^"]+)"', attrs)
        if member:
            value = member.group(1).strip()
        elif body and body.strip():
            value = body.strip()
        else:
            mode = re.search(r'EasingMode="([^"]+)"', attrs)
            value = mode.group(1) if mode else attrs.strip()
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


def parse_shadow_color(path: Path) -> str | None:
    match = re.search(r'<Color\s+x:Key="Crystal\.Shadow\.Color">([^<]+)</Color>', path.read_text(encoding="utf-8-sig"))
    return match.group(1).strip() if match else None


def _eval_radius(expr: str, env: dict[str, float]) -> float:
    expr = expr.replace("Math.Min", "min").replace("Math.Max", "max")
    return float(eval(expr, {"__builtins__": {"min": min, "max": max}}, dict(env)))


def parse_radius_rows() -> list[tuple[str, str, float]]:
    """(key, formula, value at base radius 6) parsed from CrystalTheme.ApplyRadiusScale — every generated key."""
    theming = THEMES.parent / "Theming"
    names = dict(re.findall(r'public const string (\w+) = "(Crystal\.Radius\.[^"]+)";',
                            (theming / "CrystalThemeKeys.cs").read_text(encoding="utf-8-sig")))
    theme = (theming / "CrystalTheme.cs").read_text(encoding="utf-8-sig")
    env: dict[str, float] = {"r": 6.0}
    for var, expr in re.findall(r'\b(?:var|double)\s+(sm|md|lg|xl|xl2|xl3|xl4)\s*=\s*([^;]+);', theme):
        env[var] = _eval_radius(expr, env)
    rows = []
    for const_name, expr in re.findall(r'this\[CrystalThemeKeys\.Radius\.(\w+)\]\s*=\s*([^;]+);', theme):
        key = names.get(const_name)
        if key is None:
            continue
        formula = expr.strip()
        match = re.fullmatch(r'new CornerRadius\((.*)\)', formula)
        if match:
            formula = match.group(1).strip()
        rows.append((key, formula, _eval_radius(formula, env)))
    return rows



def _xml_keys(path: Path) -> list[str]:
    import xml.etree.ElementTree as ET

    root = ET.parse(path).getroot()
    keys = []
    for element in root.iter():
        key = element.attrib.get("{http://www.w3.org/2006/xaml}Key")
        if key:
            keys.append(key)
    return keys


def _assert_parser_covers_xml() -> None:
    """Fail loud when a token element's spelling is invisible to the regex parsers
    (round-15 F15-DSGN-07): every x:Key in the scheme/palette/metrics files must be
    represented in the parsed rows, or the generated glossary silently drops it."""
    checks = []
    for name in ("Light", "Dark", "HighContrast"):
        parsed = {key for _, key, _, _ in parse_scheme(_SCHEME_FILES[name])}
        xml_keys = {k for k in _xml_keys(_SCHEME_FILES[name]) if k.startswith("Crystal.Brush.")}
        checks.append((f"Schemes/{name}.xaml brushes", xml_keys, parsed))
    for name in ("Light", "Dark"):
        parsed = set(parse_palette(_PALETTE_FILE[name]))
        xml_keys = {k for k in _xml_keys(_PALETTE_FILE[name]) if k.startswith("Crystal.Palette.")}
        checks.append((f"Palette/{name}", xml_keys, parsed))
    checks.append(("Metrics.xaml", set(_xml_keys(_METRICS)), {key for _, key, _ in parse_metrics(_METRICS)}))
    for label, xml_keys, parsed in checks:
        missing = sorted(xml_keys - parsed)
        if missing:
            raise SystemExit(
                f"gen_tokens_doc: {missing} in {label} are not recognized by the regex parsers; "
                "extend the parsers so the glossary cannot silently drop tokens (round-15 F15-DSGN-07)"
            )

def build() -> str:
    _assert_parser_covers_xml()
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
        f"| Brushes `Crystal.Brush.*` | {len(light_rows)} | `Themes/Schemes/Light.xaml`, `Dark.xaml`, `HighContrast.xaml` (system roles) |",
        f"| Metrics (sizes, spacing, fonts, motion) | {len(parse_metrics(_METRICS))} | `Themes/Tokens/Metrics.xaml` |",
        f"| Shadows `Crystal.Shadow.*` | {len(re.findall(r'x:Key="Crystal\.Shadow\.[^"]+"', _SHADOWS.read_text(encoding="utf-8-sig")))} | `Themes/Schemes/*.xaml` |",
        f"| Radius scale `Crystal.Radius.*` | {len(parse_radius_rows())} generated keys | `CrystalTheme.ApplyRadiusScale` |",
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

    hc_rows = parse_scheme(_SCHEME_FILES["HighContrast"])
    lines += [
        "## High Contrast brushes (`Crystal.Brush.*` by system role)",
        "",
        "High Contrast states no hex values: every brush maps to a Windows system color",
        "(`Themes/Schemes/HighContrast.xaml`), so the rendered color follows the OS theme.",
        "The `Crystal.Brush.Overlay` scrim is the one literal exception (composited pairs are",
        "asserted in `tools/contrast_audit.py`).",
        "",
        "| Brush | System role |",
        "| --- | --- |",
    ]
    for _hc_section, key, color, opacity in hc_rows:
        role = color.removeprefix("{x:Static SystemColors.").rstrip("}")
        cell = role if opacity is None else f"{role} (Opacity {opacity})"
        lines.append(f"| `{key.removeprefix('Crystal.Brush.')}` | `{_escape_md(cell)}` |")
    lines.append("")

    alias_rows = [
        (key, color.removeprefix("{StaticResource ").rstrip("}"))
        for _, key, color, _opacity in light_rows
        if color.startswith("{StaticResource Crystal.Brush.")
    ]
    if alias_rows:
        lines += [
            "## Brush aliases (`Crystal.Brush.*` forwarding to another brush)",
            "",
            "These semantic brushes state no color of their own; each forwards to another brush, so the",
            "scheme files stay readable (danger = error) while the palette stays the single source of color.",
            "",
            "| Alias | Forwards to |",
            "| --- | --- |",
        ]
        for key, target in alias_rows:
            lines.append(f"| `{key.removeprefix('Crystal.Brush.')}` | `{target.removeprefix('Crystal.Brush.')}` |")
        lines.append("")

    lines += [
        "## Metrics (`Themes/Tokens/Metrics.xaml`)",
        "",
        "Motion durations are referenced with `StaticResource` everywhere except `DialogHost.xaml` and",
        "`DrawerHost.xaml`, which use `DynamicResource` so the reduced-motion runtime switch reaches",
        "their storyboards (round-15 F15-DSGN-05; the discipline is also stated in `Themes/Tokens/Metrics.xaml`).",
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
        "radius and the generated scale follows, except the capped keys (`Math.Min(md, 10)`, `Math.Min(md, 12)`,",
        "`Math.Min(lg, 10) + 3`, `Math.Min(md, 8)`) and the optical sizes listed in `CrystalTheme.ApplyRadiusScale`.",
        "Values below are at the default base radius.",
        "",
        "| Key | Formula | Value at base radius 6 |",
        "| --- | --- | ---: |",
    ]
    radius_rows = parse_radius_rows()
    for key, formula, value in radius_rows:
        lines.append(f"| `{key}` | {formula} | {value:g} |")
    lines.append("")

    shadow_schemes = {name: dict(parse_shadows(path)) for name, path in _SCHEME_FILES.items()}
    lines += [
        "## Shadows (`Themes/Schemes/*.xaml`, per scheme)",
        "",
        "| Key | Light (Blur/Depth/Opacity) | Dark | High Contrast |",
        "| --- | --- | --- | --- |",
    ]
    for key in shadow_schemes["Light"]:
        if "BlurRadius" not in shadow_schemes["Light"][key]:
            continue
        cells = []
        for name in ("Light", "Dark", "HighContrast"):
            attrs = shadow_schemes[name].get(key, {})
            cells.append(f"{attrs.get('BlurRadius', '—')}/{attrs.get('ShadowDepth', '—')}/{attrs.get('Opacity', '—')}")
        lines.append(f"| `{key}` | {cells[0]} | {cells[1]} | {cells[2]} |")
    _shadow_colors = {name: parse_shadow_color(path) for name, path in _SCHEME_FILES.items()}
    lines += [
        "",
        f"The shared shadow tint `Crystal.Shadow.Color` is `{_shadow_colors['Light']}` in Light, "
        f"`{_shadow_colors['Dark']}` in Dark and `{_shadow_colors['HighContrast']}` in High Contrast; the Light/Dark",
        "effects reference it with `StaticResource`, so it is defined before them in each scheme file.",
    ]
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
