#!/usr/bin/env python3
"""Contrast audit of the Crystal.UI semantic tokens (WCAG 2.1).

Reads the Light/Dark palettes and schemes from src/Crystal.UI/Themes, computes
the contrast ratio of the 'text on background' pairs (AA: 4.5:1), of the
non-text pairs — control borders, the focus ring, the outline button frame
(WCAG 1.4.11: 3:1) — and of the state pairs (text over a hover/pressed overlay
composited on its base surface), and of the High Contrast
scheme SystemColors mapping, and exits with code 1 if any pair is below its
threshold. The High Contrast check is structural: it pins the exact SystemColors
mapping, not legibility in any real user scheme; muted text deliberately follows
GrayText, and legibility in the user's own contrast theme remains a manual-pass
item (docs/A11Y-FOCUS.md, round-15 F15-A11Y-05).

Pairs are also derived from the scheme keys themselves (round-9 F9-DSGN-02): every
X.Foreground brush is audited on its X surface, and the audit fails when a scheme brush
appears in no audited pair and is not in a classified exemption category (hairline
borders, chart series, palette ramps, status dots, translucent state overlays) - see
_is_exempt().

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
# Hand-kept pairs the derivation cannot name (text whose surface is not the X of an
# X.Foreground brush): text on a surface, buttons, badges, banners. derived_text_pairs()
# complements this list from the scheme keys.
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
    # Round-23 F23-A11Y-02: Link is text on these surfaces too, gated at AA_TEXT
    # (moved from UI_PAIRS where they passed silently at the 3:1 non-text bar).
    ("Link", "Popover"),
    ("Link", "Muted"),
    ("Link", "Background.Inset"),
    ("Link", "Sidebar"),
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
    ("Tag.Coral.Foreground", "Tag.Coral.Subtle"),
    ("Tag.Orange.Foreground", "Tag.Orange.Subtle"),
    ("Tag.Pink.Foreground", "Tag.Pink.Subtle"),
    ("Banner.Foreground", "Banner.Done.Subtle"),
    ("Banner.Foreground", "Banner.Error.Subtle"),
    ("Banner.Foreground", "Banner.Info.Subtle"),
    ("Banner.Foreground", "Banner.Success.Subtle"),
    ("Foreground", "Destructive.Subtle"),
    ("Foreground", "Done.Subtle"),
    ("Foreground", "Success.Subtle"),
    ("Foreground", "Warning.Subtle"),
    ("Foreground", "Header"),
    ("Banner.Foreground", "Banner.Outline"),
    ("Banner.Description", "Banner"),
    ("Warning.Foreground", "Warning.Emphasis"),
    ("Actionbar.Destructive.Foreground", "Actionbar"),
]

# (foreground, background) — non-text contrast, WCAG 1.4.11 (3:1): the boundary of a control that
# identifies it (input borders, the outline button frame) and the focus ring have to stand out from
# the surface next to them. The FocusRing* brushes are opaque, so the plain colors are compared.
UI_PAIRS = [
    ("Input", "Background"),
    ("Input", "Card"),
    ("Border.Control", "Background"),
    ("Border.Control", "Card"),
    ("Ring", "Background"),
    ("Ring", "Card"),
    ("FocusRing", "Background"),
    ("FocusRing", "Card"),
    ("FocusRing.Success", "Background"),
    ("FocusRing.Success", "Card"),
    ("FocusRing.Warning", "Background"),
    ("FocusRing.Warning", "Card"),
    ("FocusRing.Destructive", "Background"),
    ("FocusRing.Destructive", "Card"),
    ("Banner.Warning.Icon", "Banner.Warning.Subtle"),
    ("FocusRing", "Popover"),
    ("FocusRing", "Sidebar"),
    ("FocusRing", "Background.Inset"),
    ("FocusRing", "Muted"),
    ("Ring", "Popover"),
    ("Ring", "Sidebar"),
    ("Input", "Popover"),
    ("Border.Control", "Popover"),
    ("Ring", "Muted"),
    ("Ring", "Background.Inset"),
    ("Sidebar.Ring", "Sidebar"),
    ("Sidebar.Ring", "Background"),
    ("ScrollBar.Thumb", "Background"),
    ("Banner.Done.Icon", "Banner.Done.Subtle"),
    ("Banner.Error.Icon", "Banner.Error.Subtle"),
    ("Banner.Info.Icon", "Banner.Info.Subtle"),
    ("Banner.Success.Icon", "Banner.Success.Subtle"),
    ("Banner.Icon", "Banner"),
    ("Banner.Inverted.Icon", "Banner.Filled"),
    ("Tab.Indicator", "Background"),
    ("Tab.Indicator", "Card"),
    ("Tab.Indicator", "Muted"),
    ("Tab.Indicator", "Secondary"),
    # Round-22 F22-A11Y-02: variant focus rings and input borders on every surface
    # those elements can sit on (38 -> 60 pairs incl. the Link pairs since moved to
    # TEXT_PAIRS at AA_TEXT, round-23 F23-A11Y-02). Dark Input/Link on Secondary
    # stays out of scope (see docs/A11Y-FOCUS.md); tokens not lightened.
    ("FocusRing.Success", "Popover"),
    ("FocusRing.Success", "Muted"),
    ("FocusRing.Success", "Sidebar"),
    ("FocusRing.Success", "Background.Inset"),
    ("FocusRing.Warning", "Popover"),
    ("FocusRing.Warning", "Muted"),
    ("FocusRing.Warning", "Sidebar"),
    ("FocusRing.Warning", "Background.Inset"),
    ("FocusRing.Destructive", "Popover"),
    ("FocusRing.Destructive", "Muted"),
    ("FocusRing.Destructive", "Sidebar"),
    ("FocusRing.Destructive", "Background.Inset"),
    ("Input", "Muted"),
    ("Input", "Background.Inset"),
    ("Input", "Sidebar"),
    ("Border.Control", "Muted"),
    ("Border.Control", "Background.Inset"),
    ("Border.Control", "Sidebar"),
]

# (foreground, overlay, base) — text on a state layer. The overlay brush is translucent: it is
# composited over the base surface and the foreground is contrasted with the result.
STATE_PAIRS = [
    ("Primary.Foreground", "Primary.Hover", "Primary"),
    ("Primary.Foreground", "Primary.Pressed", "Primary"),
    ("Primary.Foreground", "Primary", "Background"),
    ("Primary.Foreground", "Primary", "Card"),
    ("Destructive.Foreground", "Destructive.Hover", "Destructive"),
    ("Destructive.Foreground", "Destructive.Pressed", "Destructive"),
    ("Secondary.Foreground", "Secondary.Hover", "Secondary"),
    ("Secondary.Foreground", "Secondary.Pressed", "Secondary"),
    ("Secondary.Foreground", "Secondary.Selected", "Secondary"),
    ("Foreground", "Hover", "Background"),
    ("Foreground", "Hover", "Card"),
    ("Foreground", "Selected", "Background"),
    ("Foreground", "Selected", "Card"),
    ("Actionbar.Foreground", "Actionbar.Hover", "Actionbar"),
    ("Actionbar.Foreground", "Actionbar.Pressed", "Actionbar"),
    ("State.Foreground", "Hover", "Background"),
    ("State.Foreground", "Hover", "Card"),
    ("State.Foreground", "Selected", "Background"),
    ("State.Foreground", "Selected", "Card"),
]

_PALETTE_RE = re.compile(r'<Color x:Key="([^"]+)">([^<]+)</Color>')
_SCHEME_RE = re.compile(
    r'x:Key="([^"]+)"\s+Color="(?:\{StaticResource ([^}]+)\}|(#[0-9A-Fa-f]{6})|(Transparent))"'
)
_OPACITY_RE = re.compile(r'Opacity="([^"]+)"')


def parse_palette(path: Path) -> dict[str, str]:
    text = path.read_text(encoding="utf-8-sig")
    return {k: v.strip().upper() for k, v in _PALETTE_RE.findall(text)}


def parse_scheme(path: Path) -> dict[str, tuple[str, float]]:
    """key -> (palette reference, opacity). A brush without an Opacity attribute is opaque.

    Parsed with an XML parser (round-15 F15-A11Y-06): the previous per-line regex
    silently shrank coverage when an entry wrapped across lines. The parsed brush
    count is asserted against the Crystal.Brush.* keys defined in the file, so a
    parser blind spot fails loud instead of auditing fewer pairs.
    """
    import xml.etree.ElementTree as ET

    text = path.read_text(encoding="utf-8-sig")
    defined = len(re.findall(r'x:Key="Crystal\.Brush\.', text))
    scheme: dict[str, tuple[str, float]] = {}
    for element in ET.fromstring(text).iter():
        key = next((v for k, v in element.attrib.items() if k.endswith("}Key") or k == "x:Key"), None)
        if key is None or not key.startswith("Crystal.Brush."):
            continue
        color = element.get("Color")
        if color is None:
            continue
        m = _SCHEME_RE.search(f'x:Key="{key}" Color="{color}"')
        if not m:
            continue
        ref = m.group(2).strip() if m.group(2) else (m.group(3) or "Transparent")
        opacity = element.get("Opacity")
        scheme[key] = (ref, float(opacity) if opacity is not None else 1.0)
    if len(scheme) != defined:
        raise RuntimeError(
            f"parse_scheme({path.name}): parsed {len(scheme)} brushes but {defined} "
            "Crystal.Brush.* keys are defined - parser blind spot, refusing to audit a subset"
        )
    return scheme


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


def blend(foreground: str, alpha: float, background: str) -> str:
    """The overlay color composited over the base color at the given alpha."""
    f = [int(foreground.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4)]
    b = [int(background.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4)]
    mixed = (round(alpha * f[i] + (1 - alpha) * b[i]) for i in range(3))
    return "#" + "".join(f"{c:02X}" for c in mixed)


def _resolve(palette: dict[str, str], ref: str) -> str | None:
    """Scheme colour reference to hex: palette key, literal #RRGGBB, or None (Transparent)."""
    if ref.startswith("#"):
        return ref
    return palette.get(ref)


def audit(name: str, palette: dict[str, str], scheme: dict[str, tuple[str, float]],
          pairs: list[tuple[str, str]], threshold: float) -> list[str]:
    problems: list[str] = []
    rows = []
    for fg, bg in pairs:
        key_fg, key_bg = f"Crystal.Brush.{fg}", f"Crystal.Brush.{bg}"
        if key_fg not in scheme or key_bg not in scheme:
            problems.append(f"[{name}] missing key: {key_fg if key_fg not in scheme else key_bg}")
            continue
        ref_fg, opacity_fg = scheme[key_fg]
        ref_bg, opacity_bg = scheme[key_bg]
        color_fg, color_bg = _resolve(palette, ref_fg), _resolve(palette, ref_bg)
        if not color_fg or not color_bg:
            problems.append(f"[{name}] color not found in the palette: {fg} / {bg}")
            continue
        if opacity_bg < 1.0:
            # A translucent background has no single deterministic surface color:
            # fail loud instead of silently discarding the opacity (F15-A11Y-06).
            problems.append(f"[{name}] non-opaque background brush cannot be audited deterministically: {bg} (opacity {opacity_bg})")
            continue
        if opacity_fg < 1.0:
            # Composite the translucent foreground over its background instead of
            # silently discarding the opacity (round-15 F15-A11Y-06).
            color_fg = blend(color_fg, opacity_fg, color_bg)
        ratio = contrast(color_fg, color_bg)
        # Headroom warning (round-16 F16-DSGN-05): a passing pair within margin of the
        # threshold is flagged WARN so palette drift toward the floor is visible in the
        # log before it becomes a failure; WARN never fails the audit.
        headroom = threshold + (0.1 if threshold >= AA_TEXT else 0.2)
        status = "FAIL" if ratio < threshold else ("WARN" if ratio < headroom else "ok")
        if status == "WARN":
            _OBSERVED_WARN_PAIRS.add((name.split()[0], fg, bg))
        rows.append((ratio, status, fg, bg, color_fg, color_bg))
        if ratio < threshold:
            problems.append(
                f"[{name}] {fg} on {bg}: {ratio:.2f} < {threshold} ({color_fg} on {color_bg})"
            )

    print(f"== {name}: {len(rows)} pairs, threshold {threshold}:1")
    for ratio, status, fg, bg, color_fg, color_bg in sorted(rows):
        print(f"  {ratio:5.2f} {status:4} {fg:38} on {bg:28} {color_fg} / {color_bg}")
    return problems


def derived_state_pairs(scheme: dict[str, tuple[str, float]]) -> list[tuple[str, str, str]]:
    """State pairs derived from the scheme's own keys (round-7 F7-QA-14): for every brush X that
    has an X.Foreground text brush and X.Hover/X.Pressed/X.Selected state layers, that text must
    stay readable on each state over the X surface — no hand-kept list to drift from the theme."""
    keys = {k.removeprefix("Crystal.Brush.") for k in scheme}
    pairs = []
    for key in sorted(keys):
        if not key.endswith(".Foreground"):
            continue
        base = key[: -len(".Foreground")]
        if base not in keys:
            continue
        for overlay in ("Hover", "Pressed", "Selected"):
            if f"{base}.{overlay}" in keys:
                pairs.append((key, f"{base}.{overlay}", base))
    return pairs


def derived_text_pairs(scheme: dict[str, tuple[str, float]]) -> list[tuple[str, str]]:
    """Text pairs derived from the scheme's own keys (round-9 F9-DSGN-02): for every brush
    X.Foreground whose X surface exists, that foreground is audited on X - no hand-kept list
    to drift from the theme. (X.Subtle/X.Filled surfaces are NOT derived: a variant foreground
    is not always the text colour rendered on them, so those pairs stay hand-kept above.)"""
    keys = {k.removeprefix("Crystal.Brush.") for k in scheme}
    pairs = []
    for key in sorted(keys):
        if key.endswith(".Foreground"):
            base = key[: -len(".Foreground")]
            if base in keys:
                pairs.append((key, base))
    return pairs


# Brushes that legitimately appear in no audited pair, named one by one (round-11 F11-DSGN-02):
# a new brush that matches one of these categories but is not named here fails the coverage
# audit instead of slipping into an exemption. Functional control boundaries (Input,
# Border.Control) and focus rings are audited at 3:1; what remains is decorative by design.
_EXEMPT_BRUSHES = frozenset({
    # hairline dividers
    "Accent.Border",
    "Actionbar.Border",
    "Banner.Border",
    "Banner.Done.Filled.Border",
    "Banner.Done.Subtle.Border",
    "Banner.Error.Filled.Border",
    "Banner.Error.Subtle.Border",
    "Banner.Filled.Border",
    "Banner.Info.Filled.Border",
    "Banner.Info.Subtle.Border",
    "Banner.Success.Filled.Border",
    "Banner.Success.Subtle.Border",
    "Banner.Warning.Filled.Border",
    "Banner.Warning.Subtle.Border",
    "Border",
    "Border.Muted",
    "Border.Primary",
    "Sidebar.Border",
    "Success.Emphasis.Border",
    "Tag.Coral.Filled.Border",
    "Tag.Coral.Subtle.Border",
    "Tag.Destructive.Filled.Border",
    "Tag.Destructive.Subtle.Border",
    "Tag.Done.Filled.Border",
    "Tag.Done.Subtle.Border",
    "Tag.Filled.Border",
    "Tag.Orange.Filled.Border",
    "Tag.Orange.Subtle.Border",
    "Tag.Outline.Border",
    "Tag.Pink.Filled.Border",
    "Tag.Pink.Subtle.Border",
    "Tag.Primary.Filled.Border",
    "Tag.Primary.Subtle.Border",
    "Tag.Subtle.Border",
    "Tag.Success.Filled.Border",
    "Tag.Success.Subtle.Border",
    "Tag.Warning.Filled.Border",
    "Tag.Warning.Subtle.Border",
    "ToolTip.Border",
    "ToolTip.Kbd.Border",
    # actionbar destructive states over the audited Actionbar surface
    "Actionbar.Destructive.Hover",
    "Actionbar.Destructive.Pressed",
    # close-button state overlays over audited banner surfaces
    "Banner.Close.Filled.Hover",
    "Banner.Close.Filled.Pressed",
    "Banner.Close.Hover",
    "Banner.Close.Pressed",
    # glyph duplicates banner title text
    "Banner.Done.Inverted.Icon",
    "Banner.Error.Inverted.Icon",
    "Banner.Info.Inverted.Icon",
    "Banner.Success.Inverted.Icon",
    "Banner.Warning.Inverted.Icon",
    # chart series colours, redundantly labelled
    "Chart.1",
    "Chart.2",
    "Chart.3",
    "Chart.4",
    "Chart.5",
    # translucent scrim composited over audited surfaces
    "Overlay",
    # palette ramp source colours, not rendered surfaces
    "Palette.Display.Blue.2",
    "Palette.Display.Blue.3",
    "Palette.Display.Blue.4",
    "Palette.Display.Blue.5",
    "Palette.Display.Blue.6",
    "Palette.Neutral.10",
    "Palette.Neutral.11",
    "Palette.Neutral.4",
    "Palette.Neutral.5",
    "Palette.Neutral.6",
    "Palette.Neutral.8",
    # decorative separator beside the audited thumb
    "ScrollBar.Separator",
    # transparent: shows the surface beneath
    "ScrollBar.Track",
    # loading placeholder surface, non-essential graphic
    "Skeleton",
    # status dot always paired with tag text
    "Tag.Coral.Dot",
    "Tag.Destructive.Dot",
    "Tag.Done.Dot",
    "Tag.Dot",
    "Tag.Orange.Dot",
    "Tag.Pink.Dot",
    "Tag.Primary.Dot",
    "Tag.Success.Dot",
    "Tag.Warning.Dot",
    # generic overlays over audited tag surfaces
    "Tag.Hover",
    "Tag.Pressed",
})


# Pinned WARN headroom set + per-scheme paired/exempt counts (round-18 F18-DSGN-06):
# WARN rows still pass on ratio alone, but a NEW WARN pair (or one leaving the
# band) and any paired/exempt count drift fail the audit until these pins are
# deliberately updated - the approach to the floor is gated, not just the floor.
_PINNED_WARN_PAIRS = {
    ("Light", "Accent.Foreground", "Accent"),
    ("Light", "Tab.Indicator", "Muted"),
    ("Light", "Tab.Indicator", "Secondary"),
    ("Dark", "Tag.Pink.Filled.Foreground", "Tag.Pink.Filled"),
    ("Dark", "Tag.Coral.Filled.Foreground", "Tag.Coral.Filled"),
}
_PINNED_COVERAGE = {"Light": (141, 82), "Dark": (141, 82)}
_OBSERVED_WARN_PAIRS: set[tuple[str, str, str]] = set()
_OBSERVED_COVERAGE: dict[str, tuple[int, int]] = {}


def _is_exempt(key: str) -> bool:
    """Named-exemption membership (round-11 F11-DSGN-02): see _EXEMPT_BRUSHES."""
    return key in _EXEMPT_BRUSHES


def audit_coverage(name: str, scheme: dict[str, tuple[str, float]], used: set[str]) -> list[str]:
    """Every scheme brush must appear in an audited pair or be classified exempt (F9-DSGN-02):
    a new brush that ships in no pair fails here instead of silently escaping the audit."""
    keys = {k.removeprefix("Crystal.Brush.") for k in scheme}
    uncovered = sorted(k for k in keys - used if not _is_exempt(k))
    exempt = sum(1 for k in keys if _is_exempt(k))
    _OBSERVED_COVERAGE[name] = (len(used & keys), exempt)
    print(f"== {name} coverage: {len(keys) - len(uncovered)} of {len(keys)} brushes in an audited pair or exempt "
          f"({len(used & keys)} paired, {exempt} exempt)")
    return [f"[{name}] brush in no audited pair and not exempt: {k}" for k in uncovered]


def audit_states(name: str, palette: dict[str, str], scheme: dict[str, tuple[str, float]],
                 pairs: list[tuple[str, str, str]], threshold: float) -> list[str]:
    """Text on a state layer: the translucent overlay is composited over the base surface."""
    problems: list[str] = []
    rows = []
    for fg, overlay, base in pairs:
        key_fg = f"Crystal.Brush.{fg}"
        key_overlay = f"Crystal.Brush.{overlay}"
        key_base = f"Crystal.Brush.{base}"
        missing = [k for k in (key_fg, key_overlay, key_base) if k not in scheme]
        if missing:
            problems.append(f"[{name}] missing key: {', '.join(missing)}")
            continue
        color_fg = _resolve(palette, scheme[key_fg][0])
        overlay_color = _resolve(palette, scheme[key_overlay][0])
        color_base = _resolve(palette, scheme[key_base][0])
        if not color_fg or not overlay_color or not color_base:
            problems.append(f"[{name}] color not found in the palette: {fg} / {overlay} / {base}")
            continue
        alpha = scheme[key_overlay][1]
        surface = blend(overlay_color, alpha, color_base)
        ratio = contrast(color_fg, surface)
        status = "ok" if ratio >= threshold else "FAIL"
        rows.append((ratio, status, f"{fg} on {overlay} over {base}", surface, color_fg))
        if ratio < threshold:
            problems.append(
                f"[{name}] {fg} on {overlay} over {base}: {ratio:.2f} < {threshold} "
                f"({color_fg} on {surface}, {overlay_color} at {alpha})"
            )

    print(f"== {name} states: {len(rows)} pairs, threshold {threshold}:1")
    for ratio, status, pair, surface, color_fg in sorted(rows):
        print(f"  {ratio:5.2f} {status:4} {pair:52} {color_fg} / {surface}")
    return problems



# Pinned High Contrast mapping (round-11 F11-DSGN-02): every brush maps to exactly this
# SystemColors entry; a remap, a missing brush or a new unpinned mapping fails the audit.
_HC_EXPECTED = {
    "Crystal.Brush.Accent": "HighlightColor",
    "Crystal.Brush.Accent.Border": "WindowFrameColor",
    "Crystal.Brush.Accent.Foreground": "HighlightTextColor",
    "Crystal.Brush.Actionbar": "WindowColor",
    "Crystal.Brush.Actionbar.Border": "WindowFrameColor",
    "Crystal.Brush.Actionbar.Destructive.Foreground": "HotTrackColor",
    "Crystal.Brush.Actionbar.Destructive.Hover": "HighlightColor",
    "Crystal.Brush.Actionbar.Destructive.Pressed": "HighlightColor",
    "Crystal.Brush.Actionbar.Foreground": "WindowTextColor",
    "Crystal.Brush.Actionbar.Hover": "HighlightColor",
    "Crystal.Brush.Actionbar.MutedForeground": "GrayTextColor",
    "Crystal.Brush.Actionbar.Pressed": "HighlightColor",
    "Crystal.Brush.Background": "WindowColor",
    "Crystal.Brush.Background.Inset": "WindowColor",
    "Crystal.Brush.Banner": "WindowColor",
    "Crystal.Brush.Banner.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Close.Filled.Hover": "HighlightColor",
    "Crystal.Brush.Banner.Close.Filled.Pressed": "HighlightColor",
    "Crystal.Brush.Banner.Close.Hover": "HighlightColor",
    "Crystal.Brush.Banner.Close.Pressed": "HighlightColor",
    "Crystal.Brush.Banner.Description": "GrayTextColor",
    "Crystal.Brush.Banner.Done.Filled": "HighlightColor",
    "Crystal.Brush.Banner.Done.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Done.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Banner.Done.Icon": "HighlightColor",
    "Crystal.Brush.Banner.Done.Inverted.Icon": "WindowTextColor",
    "Crystal.Brush.Banner.Done.Subtle": "WindowColor",
    "Crystal.Brush.Banner.Done.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Error.Filled": "HighlightColor",
    "Crystal.Brush.Banner.Error.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Error.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Banner.Error.Icon": "HighlightColor",
    "Crystal.Brush.Banner.Error.Inverted.Icon": "WindowTextColor",
    "Crystal.Brush.Banner.Error.Subtle": "WindowColor",
    "Crystal.Brush.Banner.Error.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Filled": "HighlightColor",
    "Crystal.Brush.Banner.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Banner.Foreground": "WindowTextColor",
    "Crystal.Brush.Banner.Icon": "HighlightColor",
    "Crystal.Brush.Banner.Info.Filled": "HighlightColor",
    "Crystal.Brush.Banner.Info.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Info.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Banner.Info.Icon": "HighlightColor",
    "Crystal.Brush.Banner.Info.Inverted.Icon": "WindowTextColor",
    "Crystal.Brush.Banner.Info.Subtle": "WindowColor",
    "Crystal.Brush.Banner.Info.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Inverted.Icon": "WindowTextColor",
    "Crystal.Brush.Banner.Outline": "WindowColor",
    "Crystal.Brush.Banner.Success.Filled": "HighlightColor",
    "Crystal.Brush.Banner.Success.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Success.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Banner.Success.Icon": "HighlightColor",
    "Crystal.Brush.Banner.Success.Inverted.Icon": "WindowTextColor",
    "Crystal.Brush.Banner.Success.Subtle": "WindowColor",
    "Crystal.Brush.Banner.Success.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Warning.Filled": "HighlightColor",
    "Crystal.Brush.Banner.Warning.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Banner.Warning.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Banner.Warning.Icon": "HighlightColor",
    "Crystal.Brush.Banner.Warning.Inverted.Icon": "WindowTextColor",
    "Crystal.Brush.Banner.Warning.Subtle": "WindowColor",
    "Crystal.Brush.Banner.Warning.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Border": "WindowFrameColor",
    "Crystal.Brush.Border.Control": "WindowFrameColor",
    "Crystal.Brush.Border.Muted": "GrayTextColor",
    "Crystal.Brush.Border.Primary": "WindowFrameColor",
    "Crystal.Brush.Card": "WindowColor",
    "Crystal.Brush.Card.Foreground": "WindowTextColor",
    "Crystal.Brush.Chart.1": "HighlightColor",
    "Crystal.Brush.Chart.2": "HotTrackColor",
    "Crystal.Brush.Chart.3": "WindowTextColor",
    "Crystal.Brush.Chart.4": "GrayTextColor",
    "Crystal.Brush.Chart.5": "WindowFrameColor",
    "Crystal.Brush.Destructive": "HighlightColor",
    "Crystal.Brush.Destructive.Foreground": "HighlightTextColor",
    "Crystal.Brush.Destructive.Hover": "HighlightColor",
    "Crystal.Brush.Destructive.Pressed": "HighlightColor",
    "Crystal.Brush.Destructive.Subtle": "WindowColor",
    "Crystal.Brush.Destructive.Text": "HotTrackColor",
    "Crystal.Brush.Done": "HighlightColor",
    "Crystal.Brush.Done.Emphasis": "HighlightColor",
    "Crystal.Brush.Done.Foreground": "HighlightTextColor",
    "Crystal.Brush.Done.Subtle": "WindowColor",
    "Crystal.Brush.FocusRing": "HighlightColor",
    "Crystal.Brush.FocusRing.Destructive": "HighlightColor",
    "Crystal.Brush.FocusRing.Success": "HighlightColor",
    "Crystal.Brush.FocusRing.Warning": "HighlightColor",
    "Crystal.Brush.Foreground": "WindowTextColor",
    "Crystal.Brush.Header": "WindowColor",
    "Crystal.Brush.Hover": "HighlightColor",
    "Crystal.Brush.Input": "WindowFrameColor",
    "Crystal.Brush.Link": "HotTrackColor",
    "Crystal.Brush.Muted": "WindowColor",
    "Crystal.Brush.Muted.Foreground": "GrayTextColor",
    "Crystal.Brush.Pale.Foreground": "GrayTextColor",
    "Crystal.Brush.Palette.Display.Blue.2": "HighlightColor",
    "Crystal.Brush.Palette.Display.Blue.3": "HighlightColor",
    "Crystal.Brush.Palette.Display.Blue.4": "HighlightColor",
    "Crystal.Brush.Palette.Display.Blue.5": "HighlightColor",
    "Crystal.Brush.Palette.Display.Blue.6": "HighlightColor",
    "Crystal.Brush.Palette.Neutral.10": "WindowTextColor",
    "Crystal.Brush.Palette.Neutral.11": "WindowTextColor",
    "Crystal.Brush.Palette.Neutral.4": "GrayTextColor",
    "Crystal.Brush.Palette.Neutral.5": "GrayTextColor",
    "Crystal.Brush.Palette.Neutral.6": "WindowTextColor",
    "Crystal.Brush.Palette.Neutral.8": "WindowTextColor",
    "Crystal.Brush.Popover": "WindowColor",
    "Crystal.Brush.Popover.Foreground": "WindowTextColor",
    "Crystal.Brush.Primary": "HighlightColor",
    "Crystal.Brush.Primary.Foreground": "HighlightTextColor",
    "Crystal.Brush.Primary.Hover": "HighlightColor",
    "Crystal.Brush.Primary.Pressed": "HighlightColor",
    "Crystal.Brush.Ring": "HighlightColor",
    "Crystal.Brush.ScrollBar.Separator": "GrayTextColor",
    "Crystal.Brush.ScrollBar.Thumb": "GrayTextColor",
    "Crystal.Brush.ScrollBar.Track": "WindowColor",
    "Crystal.Brush.Secondary": "WindowColor",
    "Crystal.Brush.Secondary.Foreground": "WindowTextColor",
    "Crystal.Brush.Secondary.Hover": "HighlightColor",
    "Crystal.Brush.Secondary.Pressed": "HighlightColor",
    "Crystal.Brush.Secondary.Selected": "HighlightColor",
    "Crystal.Brush.Selected": "HighlightColor",
    "Crystal.Brush.Sidebar": "WindowColor",
    "Crystal.Brush.Sidebar.Accent": "HighlightColor",
    "Crystal.Brush.Sidebar.Accent.Foreground": "HighlightTextColor",
    "Crystal.Brush.Sidebar.Border": "WindowFrameColor",
    "Crystal.Brush.Sidebar.Foreground": "WindowTextColor",
    "Crystal.Brush.Sidebar.Primary": "HighlightColor",
    "Crystal.Brush.Sidebar.Primary.Foreground": "HighlightTextColor",
    "Crystal.Brush.Sidebar.Ring": "HighlightColor",
    "Crystal.Brush.Skeleton": "ControlColor",
    "Crystal.Brush.State.Foreground": "HighlightTextColor",
    "Crystal.Brush.Success": "HighlightColor",
    "Crystal.Brush.Success.Emphasis": "HighlightColor",
    "Crystal.Brush.Success.Emphasis.Border": "WindowFrameColor",
    "Crystal.Brush.Success.Foreground": "HighlightTextColor",
    "Crystal.Brush.Success.Hover": "HighlightColor",
    "Crystal.Brush.Success.Pressed": "HighlightColor",
    "Crystal.Brush.Success.Subtle": "WindowColor",
    "Crystal.Brush.Tab.Indicator": "HighlightColor",
    "Crystal.Brush.Tag.Coral.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Coral.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Coral.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Coral.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Coral.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Coral.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Coral.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Destructive.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Destructive.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Destructive.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Destructive.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Destructive.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Destructive.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Destructive.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Done.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Done.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Done.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Done.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Done.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Done.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Done.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Filled.Hover": "HighlightColor",
    "Crystal.Brush.Tag.Filled.Pressed": "HighlightColor",
    "Crystal.Brush.Tag.Hover": "HighlightColor",
    "Crystal.Brush.Tag.Orange.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Orange.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Orange.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Orange.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Orange.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Orange.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Orange.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Outline": "WindowColor",
    "Crystal.Brush.Tag.Outline.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Outline.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Pink.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Pink.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Pink.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Pink.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Pink.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Pink.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Pink.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Pressed": "HighlightColor",
    "Crystal.Brush.Tag.Primary.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Primary.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Primary.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Primary.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Primary.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Primary.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Primary.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Subtle.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Success.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Success.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Success.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Success.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Success.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Success.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Success.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Warning.Dot": "HighlightColor",
    "Crystal.Brush.Tag.Warning.Filled": "HighlightColor",
    "Crystal.Brush.Tag.Warning.Filled.Border": "WindowFrameColor",
    "Crystal.Brush.Tag.Warning.Filled.Foreground": "HighlightTextColor",
    "Crystal.Brush.Tag.Warning.Foreground": "WindowTextColor",
    "Crystal.Brush.Tag.Warning.Subtle": "WindowColor",
    "Crystal.Brush.Tag.Warning.Subtle.Border": "WindowFrameColor",
    "Crystal.Brush.ToolTip": "WindowColor",
    "Crystal.Brush.ToolTip.Border": "WindowFrameColor",
    "Crystal.Brush.ToolTip.Foreground": "WindowTextColor",
    "Crystal.Brush.ToolTip.Kbd": "WindowColor",
    "Crystal.Brush.ToolTip.Kbd.Border": "WindowFrameColor",
    "Crystal.Brush.ToolTip.Kbd.Foreground": "WindowTextColor",
    "Crystal.Brush.ToolTip.MutedForeground": "GrayTextColor",
    "Crystal.Brush.Warning": "HighlightColor",
    "Crystal.Brush.Warning.Emphasis": "HighlightColor",
    "Crystal.Brush.Warning.Foreground": "HighlightTextColor",
    "Crystal.Brush.Warning.Subtle": "WindowColor",
}


def audit_high_contrast() -> list[str]:
    """Structural check of the High Contrast scheme: every brush maps to its pinned SystemColors entry (round-11 F11-DSGN-02)."""
    text = (THEMES / "Schemes/HighContrast.xaml").read_text(encoding="utf-8-sig")
    scheme = dict(re.findall(
        r'x:Key="([^"]+)"\s+Color="\{x:Static SystemColors\.(\w+)\}"', text))
    problems: list[str] = []
    rows = []
    for key, expected in _HC_EXPECTED.items():
        actual = scheme.get(key, "(missing)")
        status = "ok" if actual == expected else "FAIL"
        rows.append((status, key, actual))
        if actual != expected:
            problems.append(
                f"[HighContrast] {key}: expected SystemColors.{expected}, found {actual}")

    defined = set(re.findall(r'x:Key="(Crystal\.Brush\.[^"]+)"', text))
    for key in sorted(defined - set(scheme) - {"Crystal.Brush.Overlay"}):
        problems.append(f"[HighContrast] {key}: defined but not mapped to a SystemColors entry")

    for key in sorted(set(scheme) - set(_HC_EXPECTED)):
        problems.append(f"[HighContrast] {key}: mapped to SystemColors.{scheme[key]} but not pinned - pin it deliberately")

    # Overlay scrim (round-11 F11-DSGN-03): a literal black at the Light/Dark opacity, so
    # it darkens under BOTH HC polarities (WindowTextColor is white under dark HC and
    # would brighten the dimmed content). Assert the literal matches Light's and that
    # foreground text over the composited scrim keeps 4.5:1 on both polarities.
    overlay_re = r'x:Key="Crystal\.Brush\.Overlay"\s+Color="(#[0-9A-Fa-f]{6})"[^>]*Opacity="([\d.]+)"'
    overlay_match = re.search(overlay_re, text)
    light_match = re.search(overlay_re, (THEMES / "Schemes/Light.xaml").read_text(encoding="utf-8-sig"))
    if overlay_match is None or light_match is None or overlay_match.groups() != light_match.groups():
        found = overlay_match.groups() if overlay_match else "(not a literal)"
        problems.append(f"[HighContrast] Crystal.Brush.Overlay: expected the Light literal scrim {light_match.groups() if light_match else '(missing)'}, found {found}")
        rows.append(("FAIL", "Crystal.Brush.Overlay", str(found)))
    else:
        overlay_color, overlay_opacity = overlay_match.group(1), float(overlay_match.group(2))
        for polarity, window_color, window_text in (("light HC", "#FFFFFF", "#000000"), ("dark HC", "#000000", "#FFFFFF")):
            composited = blend(overlay_color, overlay_opacity, window_color)
            ratio = contrast(window_text, composited)
            status = "ok" if ratio >= 4.5 else "FAIL"
            rows.append((status, f"Crystal.Brush.Overlay composite ({polarity})", f"{ratio:.2f}:1"))
            if ratio < 4.5:
                problems.append(f"[HighContrast] Crystal.Brush.Overlay composite ({polarity}): {ratio:.2f}:1 over {composited} is below 4.5:1")

    print(f"== HighContrast structure: {len(rows)} audited roles, {len(scheme)} SystemColors mappings of {len(defined)} defined brushes")
    for status, key, actual in sorted(rows):
        print(f"  {status:4} {key:48} -> {actual}")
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
        defined = set(re.findall(r'x:Key="(Crystal\.Brush\.[^"]+)"', (THEMES / scheme_file).read_text(encoding="utf-8-sig")))
        for key in sorted(defined - set(scheme)):
            problems.append(f"[{name}] brush defined in {scheme_file} but not parsed (parser regression): {key}")
        text_pairs = TEXT_PAIRS + [pair for pair in derived_text_pairs(scheme) if pair not in TEXT_PAIRS]
        problems.extend(audit(f"{name} text", palette, scheme, text_pairs, AA_TEXT))
        problems.extend(audit(f"{name} non-text", palette, scheme, UI_PAIRS, AA_UI))
        pairs = STATE_PAIRS + [pair for pair in derived_state_pairs(scheme) if pair not in STATE_PAIRS]
        problems.extend(audit_states(name, palette, scheme, pairs, AA_TEXT))
        # Coverage runs for every scheme (round-16 F16-DSGN-05): a Light-only gate let
        # Dark brushes escape the paired-or-exempt classification entirely.
        used = {key for pair in text_pairs for key in pair} | {key for pair in UI_PAIRS for key in pair} | {key for pair in pairs for key in pair}
        problems.extend(audit_coverage(name, scheme, used))

    problems.extend(audit_high_contrast())

    # Pinned drift gates (round-18 F18-DSGN-06): a new WARN pair or coverage-count
    # drift fails here until the pins above are deliberately updated.
    if sorted(_OBSERVED_WARN_PAIRS) != sorted(_PINNED_WARN_PAIRS):
        problems.append(
            f"WARN headroom pin drift: observed {sorted(_OBSERVED_WARN_PAIRS)} != pinned {sorted(_PINNED_WARN_PAIRS)} "
            "(update _PINNED_WARN_PAIRS deliberately when a palette change intends the new/removed WARN pair)")
    for scheme_name in ("Light", "Dark"):
        if _OBSERVED_COVERAGE.get(scheme_name) != _PINNED_COVERAGE[scheme_name]:
            problems.append(
                f"[{scheme_name}] paired/exempt counts drifted: observed {_OBSERVED_COVERAGE.get(scheme_name)} "
                f"!= pinned {_PINNED_COVERAGE[scheme_name]} (update _PINNED_COVERAGE deliberately)")

    if problems:
        print("\nCONTRAST FAILURES:")
        for p in problems:
            print("  " + p)
        return 1

    print("\nContrast: every audited text pair passes AA (4.5:1), every audited non-text pair passes 3:1, "
          "every audited state pair passes AA (4.5:1) and the High Contrast scheme maps every audited "
          "brush to its pinned system colour, and every brush in both the Light and Dark schemes is in an "
          "audited pair or a named exemption (paired/exempt counts printed per scheme above; WARN rows pass "
          "but sit within headroom margin of their threshold).")
    return 0


if __name__ == "__main__":
    sys.exit(main())
