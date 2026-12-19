#!/usr/bin/env python3
"""Contrast audit of the Crystal.UI semantic tokens (WCAG 2.1).

Reads the Light/Dark palettes and schemes from src/Crystal.UI/Themes, computes
the contrast ratio of the 'text on background' pairs (AA: 4.5:1) and of the
non-text pairs — control borders, the focus ring, the outline button frame
(WCAG 1.4.11: 3:1) — and exits with code 1 if any pair is below its threshold.

Run locally:  python tools/contrast_audit.py
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
THEMES = ROOT / "src" / "Crystal.UI" / "Themes"

AA_TEXT = 4.5
AA_UI = 3.0

# (foreground, background, minimum contrast) — names without the Crystal.Brush. prefix.
# The list mirrors the real pairs from the theme markup: text on a surface, buttons, badges, banners.
TEXT_PAIRS = [
    ("Foreground", "Background"),
    ("Foreground", "Card"),
    ("Foreground", "Popover"),
    ("Muted.Foreground", "Background"),
    ("Muted.Foreground", "Card"),
    ("Muted.Foreground", "Muted"),
    ("Pale.Foreground", "Background"),
    ("Pale.Foreground", "Card"),
    ("Pale.Foreground", "Background.Inset"),
    ("Primary.Foreground", "Primary"),
    ("Secondary.Foreground", "Secondary"),
    ("Destructive.Foreground", "Destructive"),
    ("Destructive.Text", "Background"),
    ("Destructive.Text", "Card"),
    ("Success.Foreground", "Success.Emphasis"),
    ("Warning.Foreground", "Warning"),
    ("Done.Foreground", "Done.Emphasis"),
    ("Accent.Foreground", "Accent"),
    ("Warning", "Background"),
    ("Success", "Background"),
    ("Foreground", "Banner"),
    ("Banner.Info.Filled.Foreground", "Banner.Info.Filled"),
    ("Banner.Success.Filled.Foreground", "Banner.Success.Filled"),
    ("Banner.Warning.Filled.Foreground", "Banner.Warning.Filled"),
    ("Banner.Error.Filled.Foreground", "Banner.Error.Filled"),
    ("Banner.Done.Filled.Foreground", "Banner.Done.Filled"),
    ("ToolTip.Foreground", "ToolTip"),
    ("ToolTip.MutedForeground", "ToolTip"),
    ("Sidebar.Foreground", "Sidebar"),
    ("Sidebar.Accent.Foreground", "Sidebar.Accent"),
    ("Actionbar.Foreground", "Actionbar"),
    ("Actionbar.MutedForeground", "Actionbar"),
    ("Link", "Background"),
    ("Link", "Card"),
    ("Tag.Primary.Foreground", "Tag.Primary.Subtle"),
    ("Tag.Success.Foreground", "Tag.Success.Subtle"),
    ("Tag.Warning.Foreground", "Tag.Warning.Subtle"),
    ("Tag.Destructive.Foreground", "Tag.Destructive.Subtle"),
    ("Tag.Done.Foreground", "Tag.Done.Subtle"),
    ("Tag.Primary.Filled.Foreground", "Tag.Primary.Filled"),
    ("Tag.Success.Filled.Foreground", "Tag.Success.Filled"),
    ("Tag.Warning.Filled.Foreground", "Tag.Warning.Filled"),
    ("Tag.Destructive.Filled.Foreground", "Tag.Destructive.Filled"),
    ("Tag.Done.Filled.Foreground", "Tag.Done.Filled"),
]

# (foreground, background) — non-text contrast, WCAG 1.4.11 (3:1): the boundary of a control that
# identifies it (input borders, the outline button frame) and the focus ring have to stand out from
# the surface next to them. The FocusRing* brushes carry Opacity=0.5, so they are not in this list.
UI_PAIRS = [
    ("Input", "Background"),
    ("Input", "Card"),
    ("Border.Control", "Background"),
    ("Border.Control", "Card"),
    ("Ring", "Background"),
    ("Ring", "Card"),
]

_PALETTE_RE = re.compile(r'<Color x:Key="([^"]+)">([^<]+)</Color>')
_SCHEME_RE = re.compile(
    r'x:Key="([^"]+)"\s+Color="\{StaticResource ([^}]+)\}"'
)


def parse_palette(path: Path) -> dict[str, str]:
    text = path.read_text(encoding="utf-8-sig")
    return {k: v.strip().upper() for k, v in _PALETTE_RE.findall(text)}


def parse_scheme(path: Path) -> dict[str, str]:
    text = path.read_text(encoding="utf-8-sig")
    return {k: ref.strip() for k, ref in _SCHEME_RE.findall(text)}


def _channel(value: float) -> float:
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def luminance(hex_color: str) -> float:
    h = hex_color.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))
    return 0.2126 * _channel(r) + 0.7152 * _channel(g) + 0.0722 * _channel(b)


def contrast(a: str, b: str) -> float:
    la, lb = luminance(a), luminance(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


def audit(name: str, palette: dict[str, str], scheme: dict[str, str],
          pairs: list[tuple[str, str]], threshold: float) -> list[str]:
    problems: list[str] = []
    rows = []
    for fg, bg in pairs:
        key_fg, key_bg = f"Crystal.Brush.{fg}", f"Crystal.Brush.{bg}"
        if key_fg not in scheme or key_bg not in scheme:
            problems.append(f"[{name}] missing key: {key_fg if key_fg not in scheme else key_bg}")
            continue
        color_fg, color_bg = palette.get(scheme[key_fg]), palette.get(scheme[key_bg])
        if not color_fg or not color_bg:
            problems.append(f"[{name}] color not found in the palette: {fg} / {bg}")
            continue
        ratio = contrast(color_fg, color_bg)
        status = "ok" if ratio >= threshold else "FAIL"
        rows.append((ratio, status, fg, bg, color_fg, color_bg))
        if ratio < threshold:
            problems.append(
                f"[{name}] {fg} on {bg}: {ratio:.2f} < {threshold} ({color_fg} on {color_bg})"
            )

    print(f"== {name}: {len(rows)} pairs, threshold {threshold}:1")
    for ratio, status, fg, bg, color_fg, color_bg in sorted(rows):
        print(f"  {ratio:5.2f} {status:4} {fg:38} on {bg:28} {color_fg} / {color_bg}")
    return problems


def main() -> int:
    # On Windows stdout defaults to cp1252 — non-ASCII output in the report crashes the script.
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")

    pairs = [
        ("Light", "Palette/Palette.Light.xaml", "Schemes/Light.xaml"),
        ("Dark", "Palette/Palette.Dark.xaml", "Schemes/Dark.xaml"),
    ]
    problems: list[str] = []
    for name, palette_file, scheme_file in pairs:
        palette = parse_palette(THEMES / palette_file)
        scheme = parse_scheme(THEMES / scheme_file)
        problems.extend(audit(f"{name} text", palette, scheme, TEXT_PAIRS, AA_TEXT))
        problems.extend(audit(f"{name} non-text", palette, scheme, UI_PAIRS, AA_UI))

    if problems:
        print("\nCONTRAST FAILURES:")
        for p in problems:
            print("  " + p)
        return 1

    print("\nContrast: every text pair passes AA (4.5:1) and every non-text pair passes 3:1.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
