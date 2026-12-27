# Crystal.UI design token glossary

This document is generated from the theme files (`tools/gen_tokens_doc.py`); do not edit it by hand.

Three layers of color:

1. **Palette** (`Crystal.Palette.*`) — raw scales, the same names in Light and Dark.
2. **Semantic brushes** (`Crystal.Brush.*`) — what the controls and templates use.
   Change those (see [COMPANY-THEME.md](COMPANY-THEME.md)).
3. **Metrics and shadows** (`Crystal.Radius.*`, `Crystal.Spacing.*`, `Crystal.FontSize.*`, `Crystal.Shadow.*`).

Refer to the keys in XAML through `{DynamicResource ...}` so that the theme and `BaseRadius` update on the fly.

## Token inventory

| Family | Key count | File |
| --- | ---: | --- |
| Brushes `Crystal.Brush.*` | 223 | `Themes/Schemes/Light.xaml`, `Dark.xaml`, `HighContrast.xaml` (system roles) |
| Metrics (sizes, spacing, fonts, motion) | 129 | `Themes/Tokens/Metrics.xaml` |
| Shadows `Crystal.Shadow.*` | 5 | `Themes/Schemes/*.xaml` |
| Radius scale `Crystal.Radius.*` | 39 generated keys | `CrystalTheme.ApplyRadiusScale` |
| Palette Light / Dark | 286 / 286 | `Themes/Palette/Palette.Light.xaml`, `Palette.Dark.xaml` |

## Semantic brushes (`Crystal.Brush.*`)

In the table the names carry no `Crystal.Brush.` prefix: the XAML key is `Crystal.Brush.<Name>`. The value is the resulting palette color in the theme; `×0.3` means `Opacity="0.3"` on the brush.

### Surfaces

| Brush | Light | Dark |
| --- | --- | --- |
| `Skeleton` | #E6EAEF | #3D444D |
| `Background` | #FFFFFF | #0D1117 |
| `Background.Inset` | #F6F8FA | #010409 |
| `Foreground` | #1F2328 | #F0F6FC |
| `Card` | #FFFFFF | #151B23 |
| `Card.Foreground` | #1F2328 | #F0F6FC |
| `Popover` | #FFFFFF | #151B23 |
| `Popover.Foreground` | #1F2328 | #F0F6FC |
| `Overlay` | #000000 ×0.5 | #000000 ×0.65 |

### Primary

| Brush | Light | Dark |
| --- | --- | --- |
| `Primary` | #0969DA | #1F6FEB |
| `Primary.Hover` | #0550AE ×0.3 | #1158C7 ×0.3 |
| `Primary.Pressed` | #033D8B ×0.5 | #0D419D ×0.5 |
| `Primary.Foreground` | #FFFFFF | #FFFFFF |
| `Link` | #0969DA | #388BFD |

### Secondary

| Brush | Light | Dark |
| --- | --- | --- |
| `Secondary` | #F6F8FA | #212830 |
| `Secondary.Hover` | #818B98 ×0.1 | #9198A1 ×0.12 |
| `Secondary.Pressed` | #656C76 ×0.15 | #9198A1 ×0.20 |
| `Secondary.Selected` | #656C76 ×0.15 | #9198A1 ×0.20 |
| `Secondary.Foreground` | #393F46 | #D1D7E0 |

### Destructive

| Brush | Light | Dark |
| --- | --- | --- |
| `Destructive` | #CF222E | #DA3633 |
| `Destructive.Hover` | #A40E26 ×0.3 | #B62324 ×0.3 |
| `Destructive.Pressed` | #82071E ×0.5 | #8E1519 ×0.5 |
| `Destructive.Subtle` | #FFEBE9 | #490202 |
| `Destructive.Foreground` | #FFFFFF | #FFFFFF |
| `Destructive.Text` | #CF222E | #FF7B72 |

### Muted / Pale / Accent

| Brush | Light | Dark |
| --- | --- | --- |
| `Muted` | #F6F8FA | #151B23 |
| `Muted.Foreground` | #59636E | #9198A1 |
| `Pale.Foreground` | #656C76 | #9198A1 |
| `Accent` | #DDF4FF | #051D4D |
| `Accent.Foreground` | #0969DA | #388BFD |

### Statuses

| Brush | Light | Dark |
| --- | --- | --- |
| `Success` | #1A7F37 | #3FB950 |
| `Success.Hover` | #116329 ×0.3 | #56D364 ×0.3 |
| `Success.Pressed` | #044F1E ×0.5 | #7EE787 ×0.5 |
| `Success.Emphasis` | #1A7F37 | #2EA043 |
| `Success.Emphasis.Border` | #116329 | #3FB950 |
| `Success.Subtle` | #DAFBE1 | #04260F |
| `Success.Foreground` | #FFFFFF | #010409 |
| `Warning` | #9A6700 | #D29922 |
| `Warning.Emphasis` | #9A6700 | #BB8009 |
| `Warning.Subtle` | #FFF8C5 | #341A00 |
| `Warning.Foreground` | #FFFFFF | #010409 |
| `Done` | #8250DF | #A371F7 |
| `Done.Emphasis` | #8250DF | #A371F7 |
| `Done.Subtle` | #FBEFFF | #271052 |
| `Done.Foreground` | #FFFFFF | #010409 |

### Borders & Focus

| Brush | Light | Dark |
| --- | --- | --- |
| `Border` | #E0E6EB | #2F3742 |
| `Border.Primary` | #54AEFF | #388BFD |
| `Border.Control` | #818B98 | #656C76 |
| `Border.Muted` | #EFF2F5 | #151B23 |
| `Accent.Border` | #818B98 | #656C76 |
| `Input` | #818B98 | #656C76 |
| `Ring` | #0969DA | #1F6FEB |
| `FocusRing` | #0969DA | #1F6FEB |
| `FocusRing.Success` | #1A7F37 | #2EA043 |
| `FocusRing.Warning` | #9A6700 | #BB8009 |
| `FocusRing.Destructive` | #CF222E | #DA3633 |

### Banner — Base / Neutral

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner` | #F6F8FA | #151B23 |
| `Banner.Border` | #D1D9E0 | #3D444D |
| `Banner.Foreground` | #1F2328 | #F0F6FC |
| `Banner.Description` | #59636E | #9198A1 |
| `Banner.Icon` | #59636E | #9198A1 |
| `Banner.Outline` | #FFFFFF | #0D1117 |
| `Banner.Filled` | #25292E | #F0F6FC |
| `Banner.Filled.Border` | #1F2328 | #FFFFFF |
| `Banner.Filled.Foreground` | #FFFFFF | #010409 |
| `Banner.Inverted.Icon` | #B7BFC7 | #2F3742 |

### Banner — Info

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner.Info.Subtle` | #DDF4FF | #051D4D |
| `Banner.Info.Subtle.Border` | #80CCFF | #0D419D |
| `Banner.Info.Icon` | #0969DA | #58A6FF |
| `Banner.Info.Filled` | #0969DA | #1F6FEB |
| `Banner.Info.Filled.Border` | #0550AE | #388BFD |
| `Banner.Info.Filled.Foreground` | #FFFFFF | #FFFFFF |
| `Banner.Info.Inverted.Icon` | #54AEFF | #58A6FF |

### Banner — Success

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner.Success.Subtle` | #DAFBE1 | #04260F |
| `Banner.Success.Subtle.Border` | #6FDD8B | #0F5323 |
| `Banner.Success.Icon` | #1A7F37 | #3FB950 |
| `Banner.Success.Filled` | #1A7F37 | #238636 |
| `Banner.Success.Filled.Border` | #116329 | #2EA043 |
| `Banner.Success.Filled.Foreground` | #FFFFFF | #FFFFFF |
| `Banner.Success.Inverted.Icon` | #4AC26B | #3FB950 |

### Banner — Warning

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner.Warning.Subtle` | #FFF8C5 | #341A00 |
| `Banner.Warning.Subtle.Border` | #EAC54F | #693E00 |
| `Banner.Warning.Icon` | #9A6700 | #D29922 |
| `Banner.Warning.Filled` | #BF8700 | #9E6A03 |
| `Banner.Warning.Filled.Border` | #9A6700 | #BB8009 |
| `Banner.Warning.Filled.Foreground` | #1F2328 | #FFFFFF |
| `Banner.Warning.Inverted.Icon` | #EAC54F | #E3B341 |

### Banner — Error

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner.Error.Subtle` | #FFEBE9 | #490202 |
| `Banner.Error.Subtle.Border` | #FFABA8 | #8E1519 |
| `Banner.Error.Icon` | #CF222E | #F85149 |
| `Banner.Error.Filled` | #CF222E | #DA3633 |
| `Banner.Error.Filled.Border` | #A40E26 | #F85149 |
| `Banner.Error.Filled.Foreground` | #FFFFFF | #FFFFFF |
| `Banner.Error.Inverted.Icon` | #FF8182 | #FF7B72 |

### Banner — Done

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner.Done.Subtle` | #FBEFFF | #271052 |
| `Banner.Done.Subtle.Border` | #D8B9FF | #553098 |
| `Banner.Done.Icon` | #8250DF | #A371F7 |
| `Banner.Done.Filled` | #8250DF | #8957E5 |
| `Banner.Done.Filled.Border` | #6639BA | #A371F7 |
| `Banner.Done.Filled.Foreground` | #FFFFFF | #FFFFFF |
| `Banner.Done.Inverted.Icon` | #C297FF | #BC8CFF |

### Banner — Close Button States

| Brush | Light | Dark |
| --- | --- | --- |
| `Banner.Close.Hover` | #818B98 ×0.15 | #9198A1 ×0.16 |
| `Banner.Close.Pressed` | #818B98 ×0.25 | #9198A1 ×0.26 |
| `Banner.Close.Filled.Hover` | #FFFFFF ×0.15 | #F0F6FC ×0.16 |
| `Banner.Close.Filled.Pressed` | #FFFFFF ×0.25 | #F0F6FC ×0.26 |

### Actionbar (inverted floating surface)

| Brush | Light | Dark |
| --- | --- | --- |
| `Actionbar` | #25292E | #212830 |
| `Actionbar.Border` | #454C54 | #3D444D |
| `Actionbar.Foreground` | #FFFFFF | #F0F6FC |
| `Actionbar.MutedForeground` | #B7BFC7 | #9198A1 |
| `Actionbar.Hover` | #FFFFFF ×0.12 | #F0F6FC ×0.10 |
| `Actionbar.Pressed` | #FFFFFF ×0.20 | #F0F6FC ×0.18 |
| `Actionbar.Destructive.Foreground` | #FF8182 | #FF7B72 |
| `Actionbar.Destructive.Hover` | #FA4549 ×0.20 | #F85149 ×0.20 |
| `Actionbar.Destructive.Pressed` | #FA4549 ×0.30 | #F85149 ×0.30 |

### ActionList / Menu

| Brush | Light | Dark |
| --- | --- | --- |
| `Hover` | #818B98 ×0.1 | #9198A1 ×0.12 |
| `Selected` | #656C76 ×0.15 | #9198A1 ×0.20 |
| `State.Foreground` | #1F2328 | #F0F6FC |
| `Tab.Indicator` | #EC6547 | #F78166 |

### ScrollBar

| Brush | Light | Dark |
| --- | --- | --- |
| `ScrollBar.Track` | TRANSPARENT | TRANSPARENT |
| `ScrollBar.Thumb` | #656C76 | #656C76 |
| `ScrollBar.Separator` | #D1D9E0 | #2A313C |

### ToolTip (compact inverted surface; the Rich variant uses Popover)

| Brush | Light | Dark |
| --- | --- | --- |
| `ToolTip` | #25292E | #F0F6FC |
| `ToolTip.Border` | #25292E | #D1D7E0 |
| `ToolTip.Foreground` | #FFFFFF | #010409 |
| `ToolTip.MutedForeground` | #B7BFC7 | #656C76 |
| `ToolTip.Kbd` | #393F46 | #D1D7E0 |
| `ToolTip.Kbd.Border` | #454C54 | #B7BDC8 |
| `ToolTip.Kbd.Foreground` | #E6EAEF | #151B23 |

### Header / Sidebar

| Brush | Light | Dark |
| --- | --- | --- |
| `Header` | #F6F8FA | #0D1117 |
| `Sidebar` | #FFFFFF | #010409 |
| `Sidebar.Foreground` | #1F2328 | #F0F6FC |
| `Sidebar.Primary` | #0969DA | #1F6FEB |
| `Sidebar.Primary.Foreground` | #FFFFFF | #FFFFFF |
| `Sidebar.Accent` | #EFF2F5 | #151B23 |
| `Sidebar.Accent.Foreground` | #1F2328 | #F0F6FC |
| `Sidebar.Border` | #D1D9E0 | #3D444D |
| `Sidebar.Ring` | #0969DA | #1F6FEB |

### Charts

| Brush | Light | Dark |
| --- | --- | --- |
| `Chart.1` | #0969DA | #1F74E7 |
| `Chart.2` | #118D41 | #1F9E4F |
| `Chart.3` | #8952E0 | #9256E8 |
| `Chart.4` | #D45D00 | #D46208 |
| `Chart.5` | #DE3E35 | #E6433B |

### Tag — Base / Neutral & Interactive Overlays

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Outline` | #FFFFFF | #0D1117 |
| `Tag.Outline.Border` | #D1D9E0 | #3D444D |
| `Tag.Outline.Foreground` | #393F46 | #D1D7E0 |
| `Tag.Subtle` | #F6F8FA | #212830 |
| `Tag.Subtle.Border` | #E0E6EB | #2F3742 |
| `Tag.Subtle.Foreground` | #393F46 | #D1D7E0 |
| `Tag.Dot` | #656C76 | #9198A1 |
| `Tag.Filled` | #25292E | #F0F6FC |
| `Tag.Filled.Border` | #1F2328 | #FFFFFF |
| `Tag.Filled.Foreground` | #FFFFFF | #010409 |
| `Tag.Hover` | #818B98 ×0.12 | #9198A1 ×0.14 |
| `Tag.Pressed` | #656C76 ×0.20 | #9198A1 ×0.24 |
| `Tag.Filled.Hover` | #FFFFFF ×0.16 | #F0F6FC ×0.16 |
| `Tag.Filled.Pressed` | #FFFFFF ×0.26 | #F0F6FC ×0.26 |

### Tag — Primary (Blue)

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Primary.Subtle` | #DDF4FF | #051D4D |
| `Tag.Primary.Subtle.Border` | #80CCFF | #0D419D |
| `Tag.Primary.Foreground` | #0550AE | #58A6FF |
| `Tag.Primary.Dot` | #0969DA | #388BFD |
| `Tag.Primary.Filled` | #0969DA | #1F6FEB |
| `Tag.Primary.Filled.Border` | #0550AE | #388BFD |
| `Tag.Primary.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Success (Green)

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Success.Subtle` | #DAFBE1 | #04260F |
| `Tag.Success.Subtle.Border` | #6FDD8B | #0F5323 |
| `Tag.Success.Foreground` | #116329 | #3FB950 |
| `Tag.Success.Dot` | #1A7F37 | #3FB950 |
| `Tag.Success.Filled` | #1A7F37 | #238636 |
| `Tag.Success.Filled.Border` | #116329 | #2EA043 |
| `Tag.Success.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Warning (Yellow)

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Warning.Subtle` | #FFF8C5 | #341A00 |
| `Tag.Warning.Subtle.Border` | #EAC54F | #693E00 |
| `Tag.Warning.Foreground` | #7D4E00 | #E3B341 |
| `Tag.Warning.Dot` | #9A6700 | #D29922 |
| `Tag.Warning.Filled` | #9A6700 | #9E6A03 |
| `Tag.Warning.Filled.Border` | #7D4E00 | #BB8009 |
| `Tag.Warning.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Destructive (Red)

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Destructive.Subtle` | #FFEBE9 | #490202 |
| `Tag.Destructive.Subtle.Border` | #FFABA8 | #8E1519 |
| `Tag.Destructive.Foreground` | #A40E26 | #FF7B72 |
| `Tag.Destructive.Dot` | #CF222E | #F85149 |
| `Tag.Destructive.Filled` | #CF222E | #DA3633 |
| `Tag.Destructive.Filled.Border` | #A40E26 | #F85149 |
| `Tag.Destructive.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Done (Purple)

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Done.Subtle` | #FBEFFF | #271052 |
| `Tag.Done.Subtle.Border` | #D8B9FF | #553098 |
| `Tag.Done.Foreground` | #6639BA | #BC8CFF |
| `Tag.Done.Dot` | #8250DF | #A371F7 |
| `Tag.Done.Filled` | #8250DF | #8957E5 |
| `Tag.Done.Filled.Border` | #6639BA | #A371F7 |
| `Tag.Done.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Orange

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Orange.Subtle` | #FFF1E5 | #3D1300 |
| `Tag.Orange.Subtle.Border` | #FFB77C | #762D0A |
| `Tag.Orange.Foreground` | #953800 | #FFA657 |
| `Tag.Orange.Dot` | #BC4C00 | #F0883E |
| `Tag.Orange.Filled` | #BC4C00 | #BD561D |
| `Tag.Orange.Filled.Border` | #953800 | #DB6D28 |
| `Tag.Orange.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Pink

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Pink.Subtle` | #FFEFF7 | #42062A |
| `Tag.Pink.Subtle.Border` | #FFADDA | #7D2457 |
| `Tag.Pink.Foreground` | #99286E | #F778BA |
| `Tag.Pink.Dot` | #BF3989 | #DB61A2 |
| `Tag.Pink.Filled` | #BF3989 | #BF4B8A |
| `Tag.Pink.Filled.Border` | #99286E | #DB61A2 |
| `Tag.Pink.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Tag — Coral

| Brush | Light | Dark |
| --- | --- | --- |
| `Tag.Coral.Subtle` | #FFF0EB | #460701 |
| `Tag.Coral.Subtle.Border` | #FFB4A1 | #872012 |
| `Tag.Coral.Foreground` | #9E2F1C | #F78166 |
| `Tag.Coral.Dot` | #C4432B | #EA6045 |
| `Tag.Coral.Filled` | #C4432B | #CF462D |
| `Tag.Coral.Filled.Border` | #9E2F1C | #EA6045 |
| `Tag.Coral.Filled.Foreground` | #FFFFFF | #FFFFFF |

### Elevation shadows (per theme)

| Brush | Light | Dark |
| --- | --- | --- |
| `Palette.Neutral.4` | #E0E6EB | #262C36 |
| `Palette.Neutral.5` | #D1D9E0 | #2A313C |
| `Palette.Neutral.6` | #B7BFC7 | #2F3742 |
| `Palette.Neutral.8` | #656C76 | #656C76 |
| `Palette.Neutral.10` | #454C54 | #B7BDC8 |
| `Palette.Neutral.11` | #393F46 | #D1D7E0 |
| `Palette.Display.Blue.2` | #A8CFFF | #023072 |
| `Palette.Display.Blue.3` | #74B1FF | #04439C |
| `Palette.Display.Blue.4` | #3D8EFF | #0858C8 |
| `Palette.Display.Blue.5` | #0969DA | #1F74E7 |
| `Palette.Display.Blue.6` | #0451B0 | #4795FF |

## High Contrast brushes (`Crystal.Brush.*` by system role)

High Contrast states no hex values: every brush maps to a Windows system color
(`Themes/Schemes/HighContrast.xaml`), so the rendered color follows the OS theme.
The `Crystal.Brush.Overlay` scrim is the one literal exception (composited pairs are
asserted in `tools/contrast_audit.py`).

| Brush | System role |
| --- | --- |
| `Skeleton` | `ControlColor` |
| `Background` | `WindowColor` |
| `Background.Inset` | `WindowColor` |
| `Foreground` | `WindowTextColor` |
| `Card` | `WindowColor` |
| `Card.Foreground` | `WindowTextColor` |
| `Popover` | `WindowColor` |
| `Popover.Foreground` | `WindowTextColor` |
| `Overlay` | `#000000 (Opacity 0.5)` |
| `Primary` | `HighlightColor` |
| `Primary.Hover` | `HighlightColor` |
| `Primary.Pressed` | `HighlightColor` |
| `Primary.Foreground` | `HighlightTextColor` |
| `Link` | `HotTrackColor` |
| `Secondary` | `WindowColor` |
| `Secondary.Hover` | `HighlightColor` |
| `Secondary.Pressed` | `HighlightColor` |
| `Secondary.Selected` | `HighlightColor` |
| `Secondary.Foreground` | `WindowTextColor` |
| `Destructive` | `HighlightColor` |
| `Destructive.Hover` | `HighlightColor` |
| `Destructive.Pressed` | `HighlightColor` |
| `Destructive.Subtle` | `WindowColor` |
| `Destructive.Foreground` | `HighlightTextColor` |
| `Destructive.Text` | `HotTrackColor` |
| `Muted` | `WindowColor` |
| `Muted.Foreground` | `GrayTextColor` |
| `Pale.Foreground` | `GrayTextColor` |
| `Accent` | `HighlightColor` |
| `Accent.Foreground` | `HighlightTextColor` |
| `Success` | `HighlightColor` |
| `Success.Hover` | `HighlightColor` |
| `Success.Pressed` | `HighlightColor` |
| `Success.Emphasis` | `HighlightColor` |
| `Success.Emphasis.Border` | `WindowFrameColor` |
| `Success.Subtle` | `WindowColor` |
| `Success.Foreground` | `HighlightTextColor` |
| `Warning` | `HighlightColor` |
| `Warning.Emphasis` | `HighlightColor` |
| `Warning.Subtle` | `WindowColor` |
| `Warning.Foreground` | `HighlightTextColor` |
| `Done` | `HighlightColor` |
| `Done.Emphasis` | `HighlightColor` |
| `Done.Subtle` | `WindowColor` |
| `Done.Foreground` | `HighlightTextColor` |
| `Border` | `WindowFrameColor` |
| `Border.Primary` | `WindowFrameColor` |
| `Border.Control` | `WindowFrameColor` |
| `Border.Muted` | `GrayTextColor` |
| `Accent.Border` | `WindowFrameColor` |
| `Input` | `WindowFrameColor` |
| `Ring` | `HighlightColor` |
| `FocusRing` | `HighlightColor` |
| `FocusRing.Success` | `HighlightColor` |
| `FocusRing.Warning` | `HighlightColor` |
| `FocusRing.Destructive` | `HighlightColor` |
| `Banner` | `WindowColor` |
| `Banner.Border` | `WindowFrameColor` |
| `Banner.Foreground` | `WindowTextColor` |
| `Banner.Description` | `GrayTextColor` |
| `Banner.Icon` | `HighlightColor` |
| `Banner.Outline` | `WindowColor` |
| `Banner.Filled` | `HighlightColor` |
| `Banner.Filled.Border` | `WindowFrameColor` |
| `Banner.Filled.Foreground` | `HighlightTextColor` |
| `Banner.Inverted.Icon` | `WindowTextColor` |
| `Banner.Info.Subtle` | `WindowColor` |
| `Banner.Info.Subtle.Border` | `WindowFrameColor` |
| `Banner.Info.Icon` | `HighlightColor` |
| `Banner.Info.Filled` | `HighlightColor` |
| `Banner.Info.Filled.Border` | `WindowFrameColor` |
| `Banner.Info.Filled.Foreground` | `HighlightTextColor` |
| `Banner.Info.Inverted.Icon` | `WindowTextColor` |
| `Banner.Success.Subtle` | `WindowColor` |
| `Banner.Success.Subtle.Border` | `WindowFrameColor` |
| `Banner.Success.Icon` | `HighlightColor` |
| `Banner.Success.Filled` | `HighlightColor` |
| `Banner.Success.Filled.Border` | `WindowFrameColor` |
| `Banner.Success.Filled.Foreground` | `HighlightTextColor` |
| `Banner.Success.Inverted.Icon` | `WindowTextColor` |
| `Banner.Warning.Subtle` | `WindowColor` |
| `Banner.Warning.Subtle.Border` | `WindowFrameColor` |
| `Banner.Warning.Icon` | `HighlightColor` |
| `Banner.Warning.Filled` | `HighlightColor` |
| `Banner.Warning.Filled.Border` | `WindowFrameColor` |
| `Banner.Warning.Filled.Foreground` | `HighlightTextColor` |
| `Banner.Warning.Inverted.Icon` | `WindowTextColor` |
| `Banner.Error.Subtle` | `WindowColor` |
| `Banner.Error.Subtle.Border` | `WindowFrameColor` |
| `Banner.Error.Icon` | `HighlightColor` |
| `Banner.Error.Filled` | `HighlightColor` |
| `Banner.Error.Filled.Border` | `WindowFrameColor` |
| `Banner.Error.Filled.Foreground` | `HighlightTextColor` |
| `Banner.Error.Inverted.Icon` | `WindowTextColor` |
| `Banner.Done.Subtle` | `WindowColor` |
| `Banner.Done.Subtle.Border` | `WindowFrameColor` |
| `Banner.Done.Icon` | `HighlightColor` |
| `Banner.Done.Filled` | `HighlightColor` |
| `Banner.Done.Filled.Border` | `WindowFrameColor` |
| `Banner.Done.Filled.Foreground` | `HighlightTextColor` |
| `Banner.Done.Inverted.Icon` | `WindowTextColor` |
| `Banner.Close.Hover` | `HighlightColor` |
| `Banner.Close.Pressed` | `HighlightColor` |
| `Banner.Close.Filled.Hover` | `HighlightColor` |
| `Banner.Close.Filled.Pressed` | `HighlightColor` |
| `Actionbar` | `WindowColor` |
| `Actionbar.Border` | `WindowFrameColor` |
| `Actionbar.Foreground` | `WindowTextColor` |
| `Actionbar.MutedForeground` | `GrayTextColor` |
| `Actionbar.Hover` | `HighlightColor` |
| `Actionbar.Pressed` | `HighlightColor` |
| `Actionbar.Destructive.Foreground` | `HotTrackColor` |
| `Actionbar.Destructive.Hover` | `HighlightColor` |
| `Actionbar.Destructive.Pressed` | `HighlightColor` |
| `Hover` | `HighlightColor` |
| `Selected` | `HighlightColor` |
| `ScrollBar.Track` | `WindowColor` |
| `ScrollBar.Thumb` | `GrayTextColor` |
| `ScrollBar.Separator` | `GrayTextColor` |
| `ToolTip` | `WindowColor` |
| `ToolTip.Border` | `WindowFrameColor` |
| `ToolTip.Foreground` | `WindowTextColor` |
| `ToolTip.MutedForeground` | `GrayTextColor` |
| `ToolTip.Kbd` | `WindowColor` |
| `ToolTip.Kbd.Border` | `WindowFrameColor` |
| `ToolTip.Kbd.Foreground` | `WindowTextColor` |
| `Header` | `WindowColor` |
| `Sidebar` | `WindowColor` |
| `Sidebar.Foreground` | `WindowTextColor` |
| `Sidebar.Primary` | `HighlightColor` |
| `Sidebar.Primary.Foreground` | `HighlightTextColor` |
| `Sidebar.Accent` | `HighlightColor` |
| `Sidebar.Accent.Foreground` | `HighlightTextColor` |
| `Sidebar.Border` | `WindowFrameColor` |
| `Sidebar.Ring` | `HighlightColor` |
| `Chart.1` | `HighlightColor` |
| `Chart.2` | `HotTrackColor` |
| `Chart.3` | `WindowTextColor` |
| `Chart.4` | `GrayTextColor` |
| `Chart.5` | `WindowFrameColor` |
| `Tag.Outline` | `WindowColor` |
| `Tag.Outline.Border` | `WindowFrameColor` |
| `Tag.Outline.Foreground` | `WindowTextColor` |
| `Tag.Subtle` | `WindowColor` |
| `Tag.Subtle.Border` | `WindowFrameColor` |
| `Tag.Subtle.Foreground` | `WindowTextColor` |
| `Tag.Dot` | `HighlightColor` |
| `Tag.Filled` | `HighlightColor` |
| `Tag.Filled.Border` | `WindowFrameColor` |
| `Tag.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Hover` | `HighlightColor` |
| `Tag.Pressed` | `HighlightColor` |
| `Tag.Filled.Hover` | `HighlightColor` |
| `Tag.Filled.Pressed` | `HighlightColor` |
| `Tag.Primary.Subtle` | `WindowColor` |
| `Tag.Primary.Subtle.Border` | `WindowFrameColor` |
| `Tag.Primary.Foreground` | `WindowTextColor` |
| `Tag.Primary.Dot` | `HighlightColor` |
| `Tag.Primary.Filled` | `HighlightColor` |
| `Tag.Primary.Filled.Border` | `WindowFrameColor` |
| `Tag.Primary.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Success.Subtle` | `WindowColor` |
| `Tag.Success.Subtle.Border` | `WindowFrameColor` |
| `Tag.Success.Foreground` | `WindowTextColor` |
| `Tag.Success.Dot` | `HighlightColor` |
| `Tag.Success.Filled` | `HighlightColor` |
| `Tag.Success.Filled.Border` | `WindowFrameColor` |
| `Tag.Success.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Warning.Subtle` | `WindowColor` |
| `Tag.Warning.Subtle.Border` | `WindowFrameColor` |
| `Tag.Warning.Foreground` | `WindowTextColor` |
| `Tag.Warning.Dot` | `HighlightColor` |
| `Tag.Warning.Filled` | `HighlightColor` |
| `Tag.Warning.Filled.Border` | `WindowFrameColor` |
| `Tag.Warning.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Destructive.Subtle` | `WindowColor` |
| `Tag.Destructive.Subtle.Border` | `WindowFrameColor` |
| `Tag.Destructive.Foreground` | `WindowTextColor` |
| `Tag.Destructive.Dot` | `HighlightColor` |
| `Tag.Destructive.Filled` | `HighlightColor` |
| `Tag.Destructive.Filled.Border` | `WindowFrameColor` |
| `Tag.Destructive.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Done.Subtle` | `WindowColor` |
| `Tag.Done.Subtle.Border` | `WindowFrameColor` |
| `Tag.Done.Foreground` | `WindowTextColor` |
| `Tag.Done.Dot` | `HighlightColor` |
| `Tag.Done.Filled` | `HighlightColor` |
| `Tag.Done.Filled.Border` | `WindowFrameColor` |
| `Tag.Done.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Orange.Subtle` | `WindowColor` |
| `Tag.Orange.Subtle.Border` | `WindowFrameColor` |
| `Tag.Orange.Foreground` | `WindowTextColor` |
| `Tag.Orange.Dot` | `HighlightColor` |
| `Tag.Orange.Filled` | `HighlightColor` |
| `Tag.Orange.Filled.Border` | `WindowFrameColor` |
| `Tag.Orange.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Pink.Subtle` | `WindowColor` |
| `Tag.Pink.Subtle.Border` | `WindowFrameColor` |
| `Tag.Pink.Foreground` | `WindowTextColor` |
| `Tag.Pink.Dot` | `HighlightColor` |
| `Tag.Pink.Filled` | `HighlightColor` |
| `Tag.Pink.Filled.Border` | `WindowFrameColor` |
| `Tag.Pink.Filled.Foreground` | `HighlightTextColor` |
| `Tag.Coral.Subtle` | `WindowColor` |
| `Tag.Coral.Subtle.Border` | `WindowFrameColor` |
| `Tag.Coral.Foreground` | `WindowTextColor` |
| `Tag.Coral.Dot` | `HighlightColor` |
| `Tag.Coral.Filled` | `HighlightColor` |
| `Tag.Coral.Filled.Border` | `WindowFrameColor` |
| `Tag.Coral.Filled.Foreground` | `HighlightTextColor` |
| `State.Foreground` | `HighlightTextColor` |
| `Tab.Indicator` | `HighlightColor` |
| `Palette.Display.Blue.2` | `HighlightColor` |
| `Palette.Display.Blue.3` | `HighlightColor` |
| `Palette.Display.Blue.4` | `HighlightColor` |
| `Palette.Display.Blue.5` | `HighlightColor` |
| `Palette.Display.Blue.6` | `HighlightColor` |
| `Palette.Neutral.4` | `GrayTextColor` |
| `Palette.Neutral.5` | `GrayTextColor` |
| `Palette.Neutral.6` | `WindowTextColor` |
| `Palette.Neutral.8` | `WindowTextColor` |
| `Palette.Neutral.10` | `WindowTextColor` |
| `Palette.Neutral.11` | `WindowTextColor` |

## Metrics (`Themes/Tokens/Metrics.xaml`)

Motion durations are referenced with `StaticResource` everywhere except `DialogHost.xaml` and
`DrawerHost.xaml`, which use `DynamicResource` so the reduced-motion runtime switch reaches
their storyboards (round-15 F15-DSGN-05; the discipline is also stated in `Themes/Tokens/Metrics.xaml`).

| Key | Value |
| --- | --- |
| `Crystal.FontFamily.Sans` | Inter |
| `Crystal.FontFamily.Heading` | Comfortaa |
| `Crystal.FontFamily.Mono` | Geist Mono |
| `Crystal.FontSize.Caption` | 12 |
| `Crystal.FontSize.Body` | 13 |
| `Crystal.FontSize.Title` | 15 |
| `Crystal.FontSize.Heading` | 20 |
| `Crystal.FontWeight.Heading` | FontWeights.SemiBold |
| `Crystal.FontWeight.Normal` | 400 |
| `Crystal.FontWeight.Medium` | 500 |
| `Crystal.FontWeight.SemiBold` | 600 |
| `Crystal.FontWeight.Bold` | 700 |
| `Crystal.Spacing.Xs` | 4 |
| `Crystal.Spacing.Sm` | 8 |
| `Crystal.Spacing.Md` | 12 |
| `Crystal.Spacing.Lg` | 16 |
| `Crystal.Spacing.Xl` | 24 |
| `Crystal.Spacing.Xxl` | 32 |
| `Crystal.Margin.Xs` | 4 |
| `Crystal.Margin.Sm` | 8 |
| `Crystal.Margin.Md` | 12 |
| `Crystal.Margin.Lg` | 16 |
| `Crystal.Margin.Xl` | 24 |
| `Crystal.Margin.Left.Dp2` | 2,0,0,0 |
| `Crystal.Margin.Left.Dp6` | 6,0,0,0 |
| `Crystal.Margin.Left.Dp10` | 10,0,0,0 |
| `Crystal.Margin.Left.Xs` | 4,0,0,0 |
| `Crystal.Margin.Left.Sm` | 8,0,0,0 |
| `Crystal.Margin.Left.Md` | 12,0,0,0 |
| `Crystal.Margin.Left.Lg` | 16,0,0,0 |
| `Crystal.Margin.Left.Xl` | 24,0,0,0 |
| `Crystal.Margin.Top.Dp2` | 0,2,0,0 |
| `Crystal.Margin.Top.Dp6` | 0,6,0,0 |
| `Crystal.Margin.Top.Xs` | 0,4,0,0 |
| `Crystal.Margin.Top.Sm` | 0,8,0,0 |
| `Crystal.Margin.Top.Md` | 0,12,0,0 |
| `Crystal.Margin.Top.Lg` | 0,16,0,0 |
| `Crystal.Margin.Top.Xl` | 0,24,0,0 |
| `Crystal.Margin.Right.Dp2` | 0,0,2,0 |
| `Crystal.Margin.Right.Dp6` | 0,0,6,0 |
| `Crystal.Margin.Right.Xs` | 0,0,4,0 |
| `Crystal.Margin.Right.Sm` | 0,0,8,0 |
| `Crystal.Margin.Right.Md` | 0,0,12,0 |
| `Crystal.Margin.Right.Lg` | 0,0,16,0 |
| `Crystal.Margin.Right.Xl` | 0,0,24,0 |
| `Crystal.Margin.Bottom.Dp2` | 0,0,0,2 |
| `Crystal.Margin.Bottom.Dp6` | 0,0,0,6 |
| `Crystal.Margin.Bottom.Xs` | 0,0,0,4 |
| `Crystal.Margin.Bottom.Sm` | 0,0,0,8 |
| `Crystal.Margin.Bottom.Md` | 0,0,0,12 |
| `Crystal.Margin.Bottom.Lg` | 0,0,0,16 |
| `Crystal.Margin.Bottom.Xl` | 0,0,0,24 |
| `Crystal.Margin.Horizontal.Dp2` | 2,0,2,0 |
| `Crystal.Padding.Control` | 12,0,12,0 |
| `Crystal.Padding.Card` | 16 |
| `Crystal.Padding.Card.Header` | 16,16,16,0 |
| `Crystal.Padding.Card.Footer` | 16,0,16,16 |
| `Crystal.Padding.ToolTip` | 12,4,12,4 |
| `Crystal.Padding.ToolTip.Extended` | 12,8,12,8 |
| `Crystal.ControlHeight.Xs` | 24 |
| `Crystal.ControlHeight.Sm` | 28 |
| `Crystal.ControlHeight.Md` | 32 |
| `Crystal.ControlHeight.Lg` | 36 |
| `Crystal.Window.HeaderHeight` | 53 |
| `Crystal.Window.HeaderPadding` | 16,0,9,0 |
| `Crystal.Window.LogoSize` | 24 |
| `Crystal.FontSize.Button` | 13 |
| `Crystal.FontSize.Button.Sm` | 13 |
| `Crystal.FontSize.Button.Xs` | 12 |
| `Crystal.Padding.Button` | 10,0 |
| `Crystal.Padding.Button.Xs` | 8,0 |
| `Crystal.Icon.Size` | 16 |
| `Crystal.Icon.Size.Sm` | 14 |
| `Crystal.Icon.Size.Xs` | 12 |
| `Crystal.Icon.Size.Xxs` | 11 |
| `Crystal.Icon.Size.Lg` | 20 |
| `Crystal.Icon.Size.Xl` | 24 |
| `Crystal.BorderThickness` | 1 |
| `Crystal.FocusRing.Thickness` | 2 |
| `Crystal.FocusVisual.FrameThickness` | 3 |
| `Crystal.FocusVisual.Offset` | -3 |
| `Crystal.Icon.StrokeThickness` | 1.5 |
| `Crystal.Icon.StrokeThickness.Thin` | 1 |
| `Crystal.Icon.StrokeThickness.Light` | 1.35 |
| `Crystal.Icon.StrokeThickness.Medium` | 1.4 |
| `Crystal.Icon.StrokeThickness.Strong` | 1.6 |
| `Crystal.Icon.StrokeThickness.Bold` | 1.75 |
| `Crystal.Icon.StrokeThickness.Heavy` | 2 |
| `Crystal.Opacity.Disabled` | 0.5 |
| `Crystal.FontSize.Kbd` | 11 |
| `Crystal.Padding.Kbd` | 5,1,5,1 |
| `Crystal.ToolTip.MaxWidth` | 320 |
| `Crystal.ToolTip.MaxWidth.Rich` | 380 |
| `Crystal.ToolTip.InitialShowDelay` | 150 |
| `Crystal.ToolTip.BetweenShowDelay` | 100 |
| `Crystal.ToolTip.ShowDuration` | 12000 |
| `Crystal.Tag.Height.Sm` | 20 |
| `Crystal.Padding.Tag.Sm` | 4,1,4,1 |
| `Crystal.Padding.Tag` | 6,2,6,2 |
| `Crystal.Padding.Tag.Lg` | 8,3,8,3 |
| `Crystal.Badge.DotSize` | 8 |
| `Crystal.FontSize.Badge` | 11 |
| `Crystal.FontSize.Micro` | 9.5 |
| `Crystal.FontSize.Xs` | 11 |
| `Crystal.FontSize.Small` | 14 |
| `Crystal.FontSize.Large` | 16 |
| `Crystal.FontSize.Display` | 30 |
| `Crystal.Padding.Badge` | 6,0,6,0 |
| `Crystal.Padding.TextBox` | 6,0 |
| `Crystal.Padding.TextBox.Textarea` | 6,8 |
| `Crystal.Badge.CutoutThickness` | 2 |
| `Crystal.Padding.Popover.Menu` | 4 |
| `Crystal.Padding.Menu` | 4,2,4,2 |
| `Crystal.Padding.MenuItem` | 8,5,8,5 |
| `Crystal.Padding.MenuItem.TopLevel` | 10,4,10,4 |
| `Crystal.Padding.Menu.Label` | 8,6,8,4 |
| `Crystal.Margin.Menu.Separator` | -4,4,-4,4 |
| `Crystal.Menu.Popup.MinWidth` | 168 |
| `Crystal.Motion.Instant` | 0:0:0.08 |
| `Crystal.Motion.Fast` | 0:0:0.1 |
| `Crystal.Motion.Normal` | 0:0:0.2 |
| `Crystal.Motion.Slow` | 0:0:0.25 |
| `Crystal.Motion.Long` | 0:0:0.8 |
| `Crystal.Motion.ProgressIndeterminate` | 0:0:2 |
| `Crystal.Easing.Standard` | EaseOut |
| `Crystal.Easing.Decelerate` | EaseOut |
| `Crystal.Easing.Accelerate` | EaseIn |
| `Crystal.Easing.SmartHint` | EaseOut |
| `Crystal.Easing.Quadratic` | EaseOut |

## Radius scale (`Crystal.Radius.*`)

Generated in code by `CrystalTheme.ApplyRadiusScale` from `BaseRadius` (default 6): change the base
radius and the generated scale follows, except the capped keys (`Math.Min(md, 10)`, `Math.Min(md, 12)`,
`Math.Min(lg, 10) + 3`, `Math.Min(md, 8)`) and the optical sizes listed in `CrystalTheme.ApplyRadiusScale`.
Values below are at the default base radius.

| Key | Formula | Value at base radius 6 |
| --- | --- | ---: |
| `Crystal.Radius.Base` | r | 6 |
| `Crystal.Radius.Sm` | sm | 3.6 |
| `Crystal.Radius.Md` | md | 4.8 |
| `Crystal.Radius.Lg` | lg | 6 |
| `Crystal.Radius.Xl` | xl | 8.4 |
| `Crystal.Radius.2Xl` | xl2 | 10.8 |
| `Crystal.Radius.3Xl` | xl3 | 13.2 |
| `Crystal.Radius.4Xl` | xl4 | 15.6 |
| `Crystal.Radius.Sm.Value` | sm | 3.6 |
| `Crystal.Radius.Md.Value` | md | 4.8 |
| `Crystal.Radius.Lg.Value` | lg | 6 |
| `Crystal.Radius.Xl.Value` | xl | 8.4 |
| `Crystal.Radius.2Xl.Value` | xl2 | 10.8 |
| `Crystal.Radius.3Xl.Value` | xl3 | 13.2 |
| `Crystal.Radius.4Xl.Value` | xl4 | 15.6 |
| `Crystal.Radius.Control` | lg | 6 |
| `Crystal.Radius.Control.Value` | lg | 6 |
| `Crystal.Radius.Card` | xl | 8.4 |
| `Crystal.Radius.Card.Value` | xl | 8.4 |
| `Crystal.Radius.Window` | xl2 | 10.8 |
| `Crystal.Radius.PopupBox` | 24 | 24 |
| `Crystal.Radius.PopupBox.Value` | 24.0 | 24 |
| `Crystal.Radius.Window.Value` | xl2 | 10.8 |
| `Crystal.Radius.Button` | lg | 6 |
| `Crystal.Radius.Button.Xs` | Math.Min(md, 10) | 4.8 |
| `Crystal.Radius.Button.Sm` | Math.Min(md, 12) | 4.8 |
| `Crystal.Radius.Button.Ring` | lg + 3 | 9 |
| `Crystal.Radius.Button.Ring.Compact` | Math.Min(md, 12) + 3 | 7.8 |
| `Crystal.Radius.ToolTip` | md | 4.8 |
| `Crystal.Radius.ToolTip.Rich` | xl | 8.4 |
| `Crystal.Radius.Kbd` | sm | 3.6 |
| `Crystal.Radius.Tag.Sm` | Math.Min(md, 8) | 4.8 |
| `Crystal.Radius.Tag` | Math.Min(lg, 10) | 6 |
| `Crystal.Radius.Tag.Ring` | Math.Min(lg, 10) + 3 | 9 |
| `Crystal.Radius.Popover` | xl | 8.4 |
| `Crystal.Radius.Popover.Value` | xl | 8.4 |
| `Crystal.Radius.MenuItem` | md | 4.8 |
| `Crystal.Radius.Actionbar` | xl | 8.4 |
| `Crystal.Radius.Actionbar.Value` | xl | 8.4 |

## Shadows (`Themes/Schemes/*.xaml`, per scheme)

| Key | Light (Blur/Depth/Opacity) | Dark | High Contrast |
| --- | --- | --- | --- |
| `Crystal.Shadow.Sm` | 4/1/0.05 | 4/1/0.10 | 4/1/0 |
| `Crystal.Shadow.Md` | 10/3/0.07 | 10/3/0.14 | 10/3/0 |
| `Crystal.Shadow.Lg` | 20/6/0.09 | 20/6/0.20 | 20/6/0 |
| `Crystal.Shadow.Xl` | 32/10/0.14 | 32/10/0.26 | 32/10/0 |

The shared shadow tint `Crystal.Shadow.Color` is `#000000` in Light, `#FFFFFF` in Dark and `#000000` in High Contrast; the Light/Dark
effects reference it with `StaticResource`, so it is defined before them in each scheme file.

## Elevation and shadows by meaning

`Elevation` (`ElevationAssist.Elevation`) picks a shadow from the `Crystal.Shadow.*` scale: `Sm` for cards and tooltips, `Md` for menus and popovers, `Lg`/`Xl` for dialogs and drawers.
For contrast, text on `Primary`/`Destructive`/`Success`/`Warning` takes the paired `*.Foreground`, and error text on a surface uses `Destructive.Text` (not the saturated `Destructive`).
