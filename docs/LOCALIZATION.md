# Localization

Crystal.UI ships twenty-one languages. The library's localized strings are exposed as properties of
`Crystal.UI.Localization.CrystalStrings` (the exceptions are listed under
"What is localized, what is not" below); XAML binds to them with
`{x:Static localization:CrystalStrings.Name}` and C# reads the same properties.

| Language | Culture | Resource |
| --- | --- | --- |
| English (default) | `en`, `en-*` | `Resources/Strings.resx` — the neutral resource |
| Russian | `ru`, `ru-*` | `Resources/Strings.ru.resx` — satellite |
| German | `de`, `de-*` | `Resources/Strings.de.resx` — satellite |
| French | `fr`, `fr-*` | `Resources/Strings.fr.resx` — satellite |
| Italian | `it`, `it-*` | `Resources/Strings.it.resx` — satellite |
| Spanish | `es`, `es-*` | `Resources/Strings.es.resx` — satellite |
| Portuguese (Portugal) | `pt`, `pt-PT` | `Resources/Strings.pt.resx` — satellite |
| Portuguese (Brazil) | `pt-BR` | `Resources/Strings.pt-BR.resx` — satellite |
| Polish | `pl`, `pl-*` | `Resources/Strings.pl.resx` — satellite |
| Czech | `cs`, `cs-*` | `Resources/Strings.cs.resx` — satellite |
| Hungarian | `hu`, `hu-*` | `Resources/Strings.hu.resx` — satellite |
| Japanese | `ja`, `ja-*` | `Resources/Strings.ja.resx` — satellite |
| Korean | `ko`, `ko-*` | `Resources/Strings.ko.resx` — satellite |
| Chinese (Simplified) | `zh-Hans`, `zh-CN` | `Resources/Strings.zh-Hans.resx` — satellite |
| Chinese (Traditional) | `zh-Hant`, `zh-TW` | `Resources/Strings.zh-Hant.resx` — satellite |
| Dutch | `nl`, `nl-*` | `Resources/Strings.nl.resx` — satellite |
| Turkish | `tr`, `tr-*` | `Resources/Strings.tr.resx` — satellite |
| Swedish | `sv`, `sv-*` | `Resources/Strings.sv.resx` — satellite |
| Danish | `da`, `da-*` | `Resources/Strings.da.resx` — satellite |
| Norwegian (Bokmål) | `nb`, `nb-NO` | `Resources/Strings.nb.resx` — satellite |
| Finnish | `fi`, `fi-*` | `Resources/Strings.fi.resx` — satellite |

The UI strings are not the only localization: `README.de.md`, `README.es.md`, `README.fr.md`, `README.it.md`, `README.ja.md`, `README.ko.md`,
`README.pl.md`, `README.pt-BR.md`, `README.ru.md`, `README.zh-Hans.md` and `README.zh-Hant.md` are translations
of `README.md` (a language switcher sits at the top of
every README; `ReadmeLocalizationTests` keeps their section structure in sync). The files under `docs/` stay
English — they are the reference for every language.

The assembly declares `[assembly: NeutralResourcesLanguage("en")]` (the `NeutralLanguage` property in
`Crystal.UI.csproj`), so any culture without a satellite resource gets the English strings.

## Choosing the language

The library picks the language from `CultureInfo.CurrentUICulture` on every read of a `CrystalStrings`
property. The strings are read when the control is loaded, so set the culture **before** the window or
pane is created (for a Revit plugin — in `IExternalApplication.OnStartup`, before the DockablePane
provider and any window are created):

```csharp
using System.Globalization;

// English (neutral; also the default when the culture is not set):
CultureInfo.CurrentUICulture = new CultureInfo("en-US");

// One of the satellites (see the table above): Russian, German, French, Italian, Spanish, Portuguese,
// Portuguese (Brazil), Polish, Czech, Hungarian, Japanese, Korean, Chinese (Simplified and Traditional),
// Dutch, Turkish, Swedish, Danish, Norwegian, Finnish:
CultureInfo.CurrentUICulture = new CultureInfo("ru-RU"); // e.g. "de-DE", "ja-JP", "zh-Hans", "pt-BR"
CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture;
```

Set **both** cultures. The UI strings follow `CurrentUICulture`, but formatted numbers, percents,
dates and search folding follow `CurrentCulture` — setting only the UI culture leaves those in the
OS culture and produces a mixed-locale UI (round-7 F7-I18N-01).

For a plugin with several threads set the default for new threads as well:

```csharp
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;
```

The culture is the user's (or the saved setting's) choice; a typical recipe:

```csharp
var culture = settings.Language switch
{
    "ru" => "ru-RU",
    "de" => "de-DE",
    "fr" => "fr-FR",
    "it" => "it-IT",
    "es" => "es-ES",
    "pt" => "pt-PT",
    "pl" => "pl-PL",
    "cs" => "cs-CZ",
    "hu" => "hu-HU",
    "ja" => "ja-JP",
    "ko" => "ko-KR",
    "zh-Hans" => "zh-Hans",
    "zh-Hant" => "zh-Hant",
    "nl" => "nl-NL",
    "tr" => "tr-TR",
    "sv" => "sv-SE",
    "da" => "da-DK",
    "nb" => "nb-NO",
    "fi" => "fi-FI",
    "pt-BR" => "pt-BR",
    _ => "en-US",
};
CultureInfo.CurrentUICulture = new CultureInfo(culture);
CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;
```

Set `Language` on your root element as well — for example `Language="de-DE"` on the window. WPF passes the element's `Language` culture (en-US by default) to converters, not the thread culture, so a bound numeric string parses with your culture only when both are set: the thread cultures above drive resource lookup and formatting, `Language=` drives converter culture. The template's tolerance box remains the deliberate exception — it parses invariantly on purpose (round-18 F18-I18N-01).

Already-created controls keep the strings they were loaded with: changing the culture at runtime affects
the next window or pane that is opened (or call `InitializeComponent()` / reload the view to refresh it).

The defaults do not freeze at type initialization. Every localized default is a `null` dependency property
default coerced to the current culture's text when the control is created — the `CrystalDialogBase`
captions, the `CrystalErrorDialog` title and its "Close" accept button, the "DialogHostControlBase"
captions, the `ProgressControl` cancel text, the `Actionbar` selection format and close tooltip, the
`ComboBoxAssist` search hint and not-found text and the `DataGridAssist` empty text — and the strings
inside the control templates (`{x:Static loc:CrystalStrings.*}` captions, tooltips and automation names)
are resolved when the template is applied to a control. So setting the culture after the library's types
were first touched (for example when the language setting is read inside a single command) still reaches
every control created afterwards. Template `{x:Static}` strings are captured when the template is first
applied to a control instance, so an already-realized control keeps its captured strings until its
template is re-applied (the accepted-freeze contract below; round-15 F15-I18N-02). The theme object itself holds no localized strings, so it does not need to be rebuilt after a
culture switch.

**Accepted freeze on an idle runtime switch (round-14 F14-CMP-10/F14-A11Y-04).** A culture switch while a
control already exists does not re-evaluate values already captured for that control: coerced defaults
(dialog captions, Actionbar selection format and close tooltip, ComboBox search hint and not-found text,
DataGrid empty text, including the five routed commands documented at their declarations (four distinct texts; `Clear` is shared by TextBox and ComboBox)), template
`{x:Static CrystalStrings.*}` captions, tooltips and automation names (window caption buttons, clear
buttons, tab close/scroll, DataGrid SelectAll), code-applied values (PopupBox toggle name until reopen or
a ToggleContent change, NavigationRail synthesized generic names, CrystalWindow pin name/tooltip until the
next toggle or template re-apply, ProgressControl cancel caption and formatted percentage until its value
changes again or the template is re-applied) and `DialogHostControlOptions` captions captured when the
options object was constructed. This is the documented contract, not an accident: set the culture before
showing the window (the recipes above), or re-apply the template, recreate the options object, or reopen
the popup after switching. New controls created after the switch read the new culture for
per-instance values (coerced defaults and code-applied strings); template `{x:Static}` strings
in a template already materialized under the old culture can still come from that cached
template, so re-apply the template (or reopen the window after re-applying the theme) to
refresh them. The executed suite pins the freshly-parsed-template behavior and the XAML
text; a materialized-window culture switch is process-order dependent and stays unpinned.

Per-culture formats: `CrystalStrings` contains the complete sentences and `Format(...)` templates
(e.g. `Actionbar.SelectionFormat` = `Selected: {0}`), so pass a culture-aware string for the argument:

```csharp
string.Format(CultureInfo.CurrentCulture, CrystalStrings.ActionbarSelectionFormat, count)
```

**Progress percentages and the custom-format trap.** `ProgressControl` renders its percentage with the
culture's percent pattern (`P0`) over the 0–1 fraction when no custom format is set, so 50 of 100 renders
`50 %` (and `%50` in tr-TR). A custom `PercentageStringFormat` instead receives the percentage already
scaled to **0–100** (`42.5`, not `0.425`): a custom format is a composite format over the 0–100 value: `{0:0}` renders the number without a percent sign (append it yourself, e.g. `{0:0"%"}` renders `50%`), and passing the raw 0–1 fraction to a custom format renders `0`. Prefer leaving the format unset and letting `P0` localize the pattern.

## Right-to-left languages

The library does not mirror its chrome and has no right-to-left UI languages: the window caption
order, the drawer, the dialog action row and the control paddings stay left-to-right, and an RTL
satellite (`Strings.<culture>.resx` such as Arabic or Hebrew) is deliberately not shipped. A few
surfaces do follow `FlowDirection`: the `TextBox` template parts flip their editing glyphs,
`ResizeGrip` has right-to-left conditions, `PopupBox` placement and `ComboBoxAssist` read
`FlowDirection`, and `PackIcon` deliberately stays left-to-right (its base style forces `FlowDirection="LeftToRight"`; mirror a directional glyph yourself with its `Flip` property). The directional margin tokens (`Crystal.Margin.Left.*` and friends) are physical as well, so token names give no RTL guidance. Setting
`FlowDirection="RightToLeft"` on your own content therefore adapts those pieces only — right-to-left
library chrome is unsupported, and an RTL add-in is out of scope of this library (round-18 F18-I18N-05, F18-DSGN-08).

## Adding another language

1. Copy `src/Crystal.UI/Resources/Strings.resx` (English, the neutral resource) to `Strings.<culture>.resx`
   (e.g. `Strings.pl.resx`).
2. Translate the `<value>` of every `<data name="...">` entry; do not rename the keys.
3. Rebuild: the satellite assembly is picked up automatically, `Strings.pl.resx` needs no code changes.
4. Add the culture to the expected list in `Supported_languages_are_english_and_its_satellites` and a
   row to the `[InlineData]` cases of `Satellite_culture_switches_the_strings` (the `Dialog.Accept` and
   search-hint strings of the new language). `Every_satellite_declares_the_same_keys_as_the_neutral_resource`,
   `Satellite_placeholders_match_the_neutral_resource` and `Satellites_do_not_copy_the_neutral_english_text`
   guard the key parity, the `{n}` placeholders and untranslated copies for every satellite.
One more step belongs to the copy guard: a new satellite's `TextBox.CharacterCounterFormat` is
`{0} / {1}` by design (the pattern is language-invariant), so add
`<culture>:TextBox.CharacterCounterFormat` to the `allowList` in
`Satellites_do_not_copy_the_neutral_english_text` — the count assert there ties the entries to
the satellite list, so the allow-list must grow with the culture.

### Regional aliases

The satellite lookup is the standard .NET resource fallback (exact culture, then parents, then the
neutral English). Regional spellings without their own satellite resolve to the nearest shipped one:
`pt-PT`/`pt-AO` → `pt`, `nb-NO` → `nb`, `zh-CN`/`zh-SG` → `zh-Hans`, `zh-TW`/`zh-HK` →
`zh-Hant`, `en-GB`/`en-AU` → neutral English. `zh-CN`, `zh-TW`, `pt-PT`, `zh-SG`, `zh-HK` and `pt-AO` are covered by tests; `nn-NO` has no satellite
(`nn` is not a parent of `nb`) and falls back to neutral English, as do `en-GB`/`en-AU`.

## What is localized, what is not

- Localized: dialog buttons and titles, the search box hint and the "no results" text, the empty DataGrid
  text, the Actionbar selection line and tooltips, the copy-text dialog ("Copied"), the snackbar action
  area, and the automation names of icon-only buttons (localized `CrystalStrings`, resolved in the
  templates). The error dialog's inner-exception separator lines (including the indexed form)
  are localized the same way (`Dialog.InnerExceptionSeparator` and `Dialog.InnerExceptionSeparatorIndexed`).
- READMEs: 12 of the 21 UI languages have a localized README (en, ru, de, fr, it, es, ja, ko, pl,
  pt-BR, zh-Hans, zh-Hant); the other 9 (cs, da, fi, hu, nb, nl, pt, sv, tr) are UI-only and use the
  English README.
- Not localized: the demo application, the sample windows and the Revit plugin template’s own pane/window text (English only: the template localization scaffold is a deferred decision — reaffirmed 2026-12-27, review at the first localized consumer or 2.0 — localize them via `CrystalStrings`/your own resources and set both cultures), developer-facing text
  (exception type names, messages and stack traces shown inside the error dialog details, `[Obsolete]` reasons) and the `CrystalTheme` key names. The peer rule: a standalone `PackIcon` or `PackIconContainer` without an explicit automation name is decorative and announces nothing in any culture (round-19 F19-A11Y-01; the pre-1.38.0 kind-identifier fallback is gone); name it explicitly to make it informative. The library templates always name their icon-only buttons explicitly from `CrystalStrings`.
- Values bound through converters follow the binding culture: converters receive the culture the binding supplies (round-16 F16-I18N-05); the built-in numeric converters
  (`MathConverter`, `BrushOpacityConverter`) were removed in 2.0.0, so supply a custom converter
  for culture-aware numeric formatting. Converter parameters are XAML-authored and parse
  invariantly (round-17 F17-I18N-01), so `ConverterParameter="0.5"` means one half in every
  culture. WPF supplies the element's `Language` culture to converters (en-US by default), so
  an application that wants its thread culture for bound numbers sets `Language` on its root
  element (e.g. `Language="de-DE"` on the window); the template's tolerance box is the
  documented exception — it parses invariantly on purpose (see the template README).
  `CrystalStrings.Get` fails loud on a
  missing or whitespace key (round-16 F16-I18N-03) instead of returning the key itself.
- The accessibility names of the library chrome are localized `CrystalStrings` values — a standalone `PackIcon` peer stays silent unless explicitly named (see the peer rule above and `docs/A11Y-FOCUS.md`).
- Routed command texts (`Clear`, `Clear search`, `Close tab`, `Close Snackbar`) are read from
  `CrystalStrings` when the command's type is first touched (round-12 F12-I18N-03): set
  `CurrentCulture`/`CurrentUICulture` before first use. A later culture switch does not re-read
  them, so an application that binds one of these commands to a `MenuItem` and switches language
  at runtime sets the header itself (the library's own chrome never uses command texts — its
  automation names and tooltips come from `CrystalStrings`):

  ```xml
  <MenuItem Command="{x:Static controls:ComboBoxAssist.ClearCommand}"
            Header="{x:Static loc:CrystalStrings.ControlClear}" />
  ```

