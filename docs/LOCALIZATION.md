# Localization

Crystal.UI ships two languages: **English** (the neutral resource, `Resources/Strings.resx`) and
**Russian** (the satellite `Resources/Strings.ru.resx`). All user-visible strings of the library are
exposed as properties of `Crystal.UI.Localization.CrystalStrings`; XAML binds to them with
`{x:Static localization:CrystalStrings.Name}` and C# reads the same properties.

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

// Russian (satellite):
CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
```

For a plugin with several threads set the default for new threads as well:

```csharp
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
```

The culture is the user's (or the saved setting's) choice; a typical recipe:

```csharp
var culture = settings.Language == "ru" ? "ru-RU" : "en-US";
CultureInfo.CurrentUICulture = new CultureInfo(culture);
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
```

Already-created controls keep the strings they were loaded with: changing the culture at runtime affects
the next window or pane that is opened (or call `InitializeComponent()` / reload the view to refresh it).

Per-culture formats: `CrystalStrings` contains the complete sentences and `Format(...)` templates
(e.g. `Actionbar.SelectionFormat` = `Selected: {0}`), so pass a culture-aware string for the argument:

```csharp
string.Format(CultureInfo.CurrentUICulture, CrystalStrings.ActionbarSelectionFormat, count)
```

## Adding another language

1. Copy `src/Crystal.UI/Resources/Strings.resx` (English, the neutral resource) to `Strings.<culture>.resx`
   (e.g. `Strings.de.resx`).
2. Translate the `<value>` of every `<data name="...">` entry; do not rename the keys.
3. Rebuild: the satellite assembly is picked up automatically, `Strings.de.resx` needs no code changes.
4. `LocalizationTests.English_and_russian_resources_declare_the_same_keys` guards the en/ru key parity.

## What is localized, what is not

- Localized: dialog buttons and titles, the search box hint and the "no results" text, the empty DataGrid
  text, the Actionbar selection line and tooltips, the copy-text dialog ("Copied"), the snackbar action
  area, and the automation names of icon-only buttons that come from a localized tooltip.
- Not localized: the demo application and the sample windows (English, by design), developer-facing text
  (exception messages, `[Obsolete]` reasons) and the `CrystalTheme` key names.
- The accessibility names of icon-only buttons without a localized tooltip are English literals
  (`Clear`, `Show password`, ...); see `docs/A11Y-FOCUS.md`.
