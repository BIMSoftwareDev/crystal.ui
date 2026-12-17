#!/usr/bin/env python3
"""Контраст-аудит семантических токенов Crystal.UI (WCAG 2.1).

Читает палитры и схемы Light/Dark из src/Crystal.UI/Themes, считает
коэффициент контраста для пар «текст на фоне» и падает с кодом 1,
если хотя бы одна пара ниже 4.5:1 (уровень AA для обычного текста).

Запуск локально:  python tools/contrast_audit.py
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
THEMES = ROOT / "src" / "Crystal.UI" / "Themes"

AA_TEXT = 4.5

# (foreground, background, минимальный контраст) — имена без префикса Crystal.Brush.
# Список отражает реальные пары из разметки тем: текст на подложке, кнопки, бейджи, баннеры.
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


def audit(name: str, palette: dict[str, str], scheme: dict[str, str]) -> list[str]:
    problems: list[str] = []
    rows = []
    for fg, bg in TEXT_PAIRS:
        key_fg, key_bg = f"Crystal.Brush.{fg}", f"Crystal.Brush.{bg}"
        if key_fg not in scheme or key_bg not in scheme:
            problems.append(f"[{name}] нет ключа: {key_fg if key_fg not in scheme else key_bg}")
            continue
        color_fg, color_bg = palette.get(scheme[key_fg]), palette.get(scheme[key_bg])
        if not color_fg or not color_bg:
            problems.append(f"[{name}] цвет не найден в палитре: {fg} / {bg}")
            continue
        ratio = contrast(color_fg, color_bg)
        status = "ok" if ratio >= AA_TEXT else "FAIL"
        rows.append((ratio, status, fg, bg, color_fg, color_bg))
        if ratio < AA_TEXT:
            problems.append(
                f"[{name}] {fg} на {bg}: {ratio:.2f} < {AA_TEXT} ({color_fg} на {color_bg})"
            )

    print(f"== {name}: {len(rows)} пар, порог {AA_TEXT}:1")
    for ratio, status, fg, bg, color_fg, color_bg in sorted(rows):
        print(f"  {ratio:5.2f} {status:4} {fg:38} на {bg:28} {color_fg} / {color_bg}")
    return problems


def main() -> int:
    # На Windows stdout по умолчанию cp1252 — русский вывод в отчёте роняет скрипт.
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
        problems.extend(audit(name, palette, scheme))

    if problems:
        print("\nПРОВАЛЫ КОНТРАСТА:")
        for p in problems:
            print("  " + p)
        return 1

    print("\nКонтраст: все пары проходят AA (4.5:1).")
    return 0


if __name__ == "__main__":
    sys.exit(main())
