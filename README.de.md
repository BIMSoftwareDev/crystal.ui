<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Ein modernes Designsystem und eine XAML-Komponentenbibliothek für WPF**  
Die Ausdrucksstärke und die praktischen Muster von **Material Design**, verbunden mit der knappen Ingenieursästhetik von **shadcn/ui**.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#anforderungen-und-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#anforderungen-und-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#anforderungen-und-build)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#hauptmerkmale)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Sprache:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | Deutsch | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** Dies ist ein Fork von [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> Das Paket des Forks ist `BIMSoftwareDev.Crystal.UI` (NuGet), das Repository ist [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Die Änderungen des Forks stehen in [CHANGELOG.md](CHANGELOG.md), die Audits in [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (Runde 1) und [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (Runde 2), und [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (Runde 4), [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (Runde 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md) (Runde 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) (Runde 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (Runde 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (Runde 9) und [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (Runde 10), die Teilnahmeregeln in [CONTRIBUTING.md](CONTRIBUTING.md).
> Die Audits werden fortgesetzt in [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) und [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Dokumentation

- [docs/README.md](docs/README.md) — das Dokumentationsverzeichnis: jeder Leitfaden in docs/ mit einer Zeile.
- [docs/TOKENS.md](docs/TOKENS.md) — das Token-Glossar: jeder `Crystal.Brush.*`-Pinsel (Light/Dark als Hex),
  Metriken, Schatten; erzeugt aus dem Theme (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — eine Marken-Optik auf Crystal.UI (eine Marke in 6–10 Schlüsseln).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — ein Index der Demo-Abschnitte nach Komponente.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — die UI-Sprachen (standardmäßig Englisch; Russisch, Deutsch, Französisch, Italienisch, Spanisch, Portugiesisch und brasilianisches Portugiesisch, Polnisch, Tschechisch, Ungarisch, Niederländisch, Türkisch, Schwedisch, Dänisch, Norwegisch, Finnisch, Japanisch, Koreanisch, Chinesisch vereinfacht und traditionell als Satelliten), wie man die Sprache wechselt und wie man eine hinzufügt.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI in einem Revit-Plugin: DockablePane, Theme, langlaufende Operationen.
- [docs/MIGRATION.md](docs/MIGRATION.md) — die Migration von Upstream `Crystal.UI` 1.0.0 und von eigenen Styles (Hinweise 1.1.0 → 1.2.0 auf Englisch).
- [docs/SEMVER.md](docs/SEMVER.md) — die öffentliche API, SemVer und die Abkündigung.
- [docs/RELEASE.md](docs/RELEASE.md) — die Release-Checkliste: Version, Tag, der `pack`-Job, NuGet.
- [docs/PERF.md](docs/PERF.md) — Start- und Fensterkosten: die gemessenen CI-Werte, Budgets, ein Thema pro Prozess.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — der Tastaturfokus: die Fokusrahmen der Controls und wie sie geprüft werden.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — die erste Audit-Runde: die Befunde zu Architektur, Nutzung, QA, Doku und Sicherheit.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — die zweite Audit-Runde: was nach der ersten noch offen war.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — das Rollen-Audit der Runde 4: Fundregister (P0–P3), Plan und Abschluss in 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — das Rollen-Audit der Runde 5: Fundregister (P0–P3) und der Folgeplan.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — die sechste Audit-Runde zur Designsystem-Prüfung: das Register (P0–P3) aus dreizehn Rollen und der Plan nach 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — Die Audit-Runde 8: das Register (P0–P3) nach dreizehn Rollen und der Folgeplan (Slices 8-A bis 8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — Die Audit-Runde 9: Durchschnitt 6,69, 164 Befunde (P0 0 · P1 8 · P2 54 · P3 102) und der Folgeplan (Slices 9-A bis 9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — Das Audit der Runde 10: Durchschnitt 6,85, 133 Befunde (P0 0 · P1 10 · P2 54 · P3 69) und der Folgeplan (slices 10-A bis 10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — Das Audit der Runde 11: Durchschnitt 6,54, 157 Befunde (P0 1 · P1 11 · P2 55 · P3 90) und der Folgeplan (Slices 11-A bis 11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — Das Audit der Runde 12: Durchschnitt 6,77, 155 Befunde (P0 0 · P1 17 · P2 64 · P3 74) und der Folgeplan (Slices 12-A bis 12-D, in 1.20.0–1.22.0 veröffentlicht).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — Das Audit der Runde 13: Durchschnitt 7,62, 134 Befunde (P0 0 · P1 6 · P2 32 · P3 96) und der Folgeplan (Slices 13-A bis 13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — Das Audit der Runde 14: Durchschnitt 7,77, 131 Befunde (P0 0 · P1 2 · P2 29 · P3 100) und der Folgeplan (Slices 14-A bis 14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — Das Audit der Runde 15: Durchschnitt 7,15, 140 Befunde (P0 0 · P1 20 · P2 47 · P3 73) und der Folgeplan (Slices 15-A bis 15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — Das Audit der Runde 16: Durchschnitt 7,15, 135 Befunde (P0 0 · P1 19 · P2 55 · P3 61) und der Folgeplan (Slices 16-A bis 16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — Das Audit der Runde 17: Durchschnitt 7,08, 52 Befunde (P0 0 · P1 4 · P2 19 · P3 29) und der Folgeplan (Slices 17-A bis 17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — Das Audit der Runde 18: Durchschnitt 7,23, 69 Befunde (P0 0 · P1 0 · P2 17 · P3 52) und der Folgeplan (Slices 18-A bis 18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — Das Audit der Runde 19: Durchschnitt 6,92, 73 Befunde (P0 0 · P1 6 · P2 27 · P3 40) und der Folgeplan (Slices 19-A bis 19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — Das Audit der Runde 20: Durchschnitt 7.15, 91 Befunde (P0 0 · P1 3 · P2 32 · P3 56) und der Folgeplan (Slices 20-A bis 20-H).

## Über das Projekt

**Crystal UI (`Crystal XAML ToolKit`)** — ein universelles UI-Kit für moderne Unternehmens- und Desktop-WPF-Anwendungen. Die Bibliothek ist auf klare Typografie, sorgfältig bemessene Abstände, ein strenges System semantischer Farb-Tokens und eine hohe Leistung des visuellen Baums sowohl auf dem klassischen **.NET Framework 4.8** als auch auf **.NET 8** und **.NET 10** ausgelegt.

Das Repository enthält drei Produktprojekte (plus die Testprojekte unter `tests/` und das Template-Paket unter `templates/`):
- **`Crystal.UI`** — die Hauptbibliothek mit Themes, Tokens, Markup-Erweiterungen, `*Assist`-Eigenschaften und Controls (`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — eine interaktive Demo-Anwendung (ein Komponentenkatalog mit Live-Umschaltung von Theme und Radius und mit Ansicht des XAML-Quellcodes).
- **`samples/CrystalClashRevitDemo`** — ein Beispiel der Fenster eines Revit-Plugins zur Kollisionsprüfung auf Crystal.UI (Screenshots in `samples/CrystalClashRevitDemo/screenshots`).

---

## Hauptmerkmale

- **shadcn/ui-Ästhetik + Material-Design-Muster** — saubere Konturen, semantische Flächen (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), unaufdringliche Mikro-Animationen und WPF-Entwicklern vertraute Attached Properties (`*Assist`).
- **Ein einziger XAML-Namespace** — alle Themes, Controls, Markup-Erweiterungen und `*Assist`-Eigenschaften sind über das gemeinsame Schema `http://schemas.crystalui.dev/xaml` verfügbar, ohne einen Berg von `clr-namespace`-Einträgen.
- **Drei integrierte Farbschemata (`Light`, `Dark` und High Contrast)** — Basisskalen (`Crystal.Palette.*`), erweiterte Paletten (`Crystal.Palette.Display.*`), semantische Pinsel (`Crystal.Brush.*`) und reaktive Markup-Erweiterungen `PaletteBrush` / `DisplayPaletteBrush`.
- **Eine dynamische Eckenradius-Skala (`BaseRadius`)** — die einzige Eigenschaft `BaseRadius` an `CrystalTheme` berechnet die gesamte Geometrie der Oberfläche (`Sm`..`Xl4` und die Komponenten-Aliase `Control`, `Card`, `Button`, `Window`) sofort neu.
- **Leistung ab Werk** — Pinsel-Freezing (`po:Freeze="True"`), automatische Erzeugung eingefrorener `SolidColorBrush`-Objekte für Paletten und verzögertes Caching der Vektoricons-Geometrie.
- **Lucide-Vektoricons (`PackIcon`)** — ein eingebautes Icon-Set mit Größen-Presets, der Markup-Erweiterung `{crystal:PackIcon}`, Transformationen (`Flip`, `Rotation`, hardwarebeschleunigtes `Spin`) und semantischen Hintergründen `PackIconContainer`.
- **Eine vollständige Fenster-Infrastruktur (`CrystalWindow`)** — ein eigenes Fenster mit eingebauten Slots für das System-`Banner`, die `Snackbar`-Benachrichtigungswarteschlange, ein `DialogHost` im Fenster und die modalen Fenster `CrystalDialog` / `CrystalErrorDialog`.
- **Gebaut für Revit-Plugins** — zielt mit einem Paket auf `net48` (Revit 2024), `net8.0-windows` (Revit 2025/2026) und `net10.0-windows` (Revit 2027 / .NET-10-Hosts), liefert eine `dotnet new`-Revit-Vorlage mit und thematisiert per Hand erstellte Panes und Fenster (`CrystalTheme` in `UserControl.Resources`; Dialoge erhalten das gemeinsame Fallback-Theme).
- **High Contrast und 21 Sprachen ab Werk** — ein drittes, systemfarbenbasiertes Schema, das der Windows-Einstellung folgt, und englischsprachige UI-Zeichenketten zuerst mit 20 Satellitensprachen (siehe `docs/LOCALIZATION.md`).

Warum ein Fork? Das Upstream-1.0.0 war der Theme-Kern; dieser Fork ergänzt ihn um die Revit-Hosts, das High-Contrast-Schema, die Lokalisierung, die Vorlage und die oben genannten Test-Gates. Eine gute Wahl für Revit-Plugin-Arbeit, verglichen mit den etablierten Toolkits:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Revit-Hosts (Presets net48 + net8 + net10) | yes | — | — | — | — |
| Light-/Dark-/High-Contrast-Schemata | yes | — | — | — | — |
| 21 UI-Sprachen | yes | — | — | — | — |
| `dotnet new`-Revit-Plugin-Vorlage | yes | — | — | — | — |
| Paketabhängigkeiten | keine | — | — | — | — |

— bedeutet „nicht der Schwerpunkt dieses Toolkits“, nicht „fehlend“: Jedes davon ist in seinem Bereich hervorragend.

---

## Schnellstart

### 1. Das Paket installieren

Installieren Sie das Paket `BIMSoftwareDev.Crystal.UI` über die .NET CLI oder den NuGet-Paketmanager (das Ziel-Framework `net48`, `net8.0-windows` oder `net10.0-windows` wird automatisch ausgewählt):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **Noch nicht auf nuget.org.** Der Fork kann erst veröffentlichen, wenn sein Besitzer den NuGet-API-Schlüssel
> hinterlegt — `dotnet add package BIMSoftwareDev.Crystal.UI` meldet heute „nicht gefunden“. Bis dahin nehmen
> Sie `BIMSoftwareDev.Crystal.UI.*.nupkg` aus dem [letzten GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> oder bauen das Paket mit `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` und legen es in einen
> lokalen Feed (`dotnet nuget add source artifacts --name crystal-local`). Das Template-Paket
> `BIMSoftwareDev.Crystal.UI.Templates` ist genauso unveröffentlicht — siehe den Template-Abschnitt in
> `docs/REVIT-PLUGIN.md`.

### 2. Einbindung in `App.xaml`

Fügen Sie das Wurzel-Wörterbuch `CrystalTheme` hinzu — es lädt automatisch Metriken, Schatten, die Radius-Skala und das gewählte Theme (`Light`, `Dark` oder High Contrast) und wendet bei `IncludeControls="True"` die Basis-Styles auf die abgedeckten Standard-WPF-Controls an (`DatePicker`, `Calendar` und `RichTextBox` behalten die Windows-Standardstyles):

```xml
<Application x:Class="MyApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:crystal="http://schemas.crystalui.dev/xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <crystal:CrystalTheme Theme="Light"
                                      BaseRadius="6"
                                      IncludeControls="True" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### 3. Fenster und Komponenten verwenden

Für eine eigene Titelleiste und die eingebaute Infrastruktur für Dialoge, Banner und Benachrichtigungen verwenden Sie `CrystalWindow` als Wurzelelement des Fensters:

```xml
<crystal:CrystalWindow x:Class="MyApp.MainWindow"
                       xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                       xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                       xmlns:crystal="http://schemas.crystalui.dev/xaml"
                       Title="My Application"
                       Width="960"
                       Height="640">
    <Grid Margin="24">
        <Button HorizontalAlignment="Left"
                VerticalAlignment="Top"
                Content="Save changes" />
    </Grid>
</crystal:CrystalWindow>
```

> **Hinweis:** Stellen Sie sicher, dass im Code-Behind (`MainWindow.xaml.cs`) die Basisklasse `Window` entweder aus der Deklaration `partial class MainWindow` entfernt oder durch `CrystalWindow` ersetzt wird.

### 4. Thema und Radius aus C# steuern

Das Farbschema zur Laufzeit umschalten:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Den Basis-Eckenradius (`BaseRadius`) dynamisch über die eingebundene `CrystalTheme`-Instanz ändern:

```csharp
using System.Linq;
using System.Windows;
using Crystal.UI.Theming;

var crystalTheme = Application.Current.Resources.MergedDictionaries
    .OfType<CrystalTheme>()
    .FirstOrDefault();

if (crystalTheme is not null)
{
    crystalTheme.BaseRadius = 10; // Recomputes the whole Crystal.Radius.* scale on the fly
}
```

Bei Bedarf lässt sich `CrystalTheme` auch programmatisch in einem Durchgang erzeugen (zum Beispiel beim Anwenden von Benutzereinstellungen vor dem Anzeigen des Hauptfensters):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Hinweise zu Ressourcen in WPF

- **`DynamicResource` für Themes und Radien:** Wenn Sie eigene Templates und Container erstellen, referenzieren Sie die semantischen Pinsel (`Crystal.Brush.*`) und die Radius-Tokens (`Crystal.Radius.*`) über `{DynamicResource ...}`. `{StaticResource ...}` friert den Wert beim Laden des XAML ein, und die Elemente aktualisieren sich nicht, wenn `ThemeManager.SetTheme(...)` aufgerufen wird oder sich `BaseRadius` ändert.
- **Palette-Markup-Erweiterungen:** um sich direkt an die Schattierungen der Farbskalen zu binden und automatisch auf einen Theme-Wechsel zu reagieren, verwenden Sie `{crystal:PaletteBrush ...}` und `{crystal:DisplayPaletteBrush ...}`, statt Theme-Trigger von Hand zu duplizieren.
- **Modulare Einbindung:** wenn Sie nur Design-Tokens und Paletten brauchen und die impliziten Styles der Standard-WPF-Elemente nicht überschreiben wollen, setzen Sie `IncludeControls="False"` am `CrystalTheme`.

---

## Inhalt der Bibliothek

### Design-Tokens
| Kategorie | Beschreibung |
| :--- | :--- |
| **Farben** | Semantische Pinsel `Crystal.Brush.*` (Flächen, Akzente, die Status `Primary`, `Success`, `Warning`, `Destructive`, `Done`, die Serie `Chart.1`..`Chart.5`), die Basis- und die `Display`-Palettenskalen. |
| **Tokens** | Typografie (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), die Abstandsskala `Crystal.Spacing.*` (`4..32 px`), die Standard-Controlhöhen (`24..36 px`) und die dynamische Skala `Crystal.Radius.*`. |

### Komponenten und Container
| Komponente | Zweck |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, die nativen modalen Fenster `CrystalDialog` und `CrystalErrorDialog`, das Overlay im Fenster `DialogHost` und die eingebaute Verwaltung von Bannern/Benachrichtigungen. |
| **DrawerHost** | Ausfahrbare Seitenleisten für Navigation und kontextuelle Inspektoren über dem Inhalt. |
| **Actionbar** | Eine schwebende inversive Leiste für Batch- und Kontextaktionen, mit Zähler der Auswahl, Animation und Schließen mit `Esc`. |
| **Banner & Snackbar** | System-Informationsleisten (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) und die Warteschlange der Popup-Benachrichtigungen. |
| **PackIcon** | Lucide-Vektoricons, die Markup-Erweiterung `{crystal:PackIcon}` und der Container `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Buttons verschiedener Varianten und Größen, Icon-Buttons und die Konfiguration über `ButtonAssist`. |
| **Input** | Eingabefelder, Selektoren und Text-Controls mit Unterstützung für Hinweise, Icons und Validierungszustände. |
| **Card / GroupBox / Expander** | Flächenkarten mit Steuerung von Radius und Schatten (`ElevationAssist`), Gruppierung und einklappbare Blöcke. |
| **Badge & Tag** | Kompakte Indikatoren, Zähler und semantische Label. |
| **DataGrid / ListView / Tab / Menu** | Gestylte Tabellen, Listen, Tabs, Kontextmenüs, `Divider`, `ProgressBar` und ein eigenes `ScrollViewer`. |

---

## Demo-Anwendung (`Crystal.UI.Demo`)

Das Projekt **`Crystal.UI.Demo`** dient als lebendige Dokumentation und Sandbox des Designsystems:
- Ansicht jeder Styling-Variante, jedes Farbschemas und jedes Zustands jedes Controls;
- eine Inspektor-Schaltfläche **`</>`** neben jedem Beispiel (auf Basis von `ShowMeTheXAML` und `AvalonEdit`) zum Ansehen und Kopieren des fertigen XAML-Markups;
- sofortige Prüfung der Komponenten in den Themes **Light / Dark / High Contrast** und bei verschiedenen **BaseRadius**-Presets (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Showcase: Fenster des Kollisionsprüfungs-Plugins (`samples/CrystalClashRevitDemo`)

Die Demo-Fenster eines hypothetischen Revit-Plugins **ClashCheck**, zusammengestellt nur aus den Controls und Tokens der Bibliothek:
Kollisionssuche, Ergebnistabelle, Objektkarte und Regel-Editor im dunklen Theme.
Die XAML-Quellen liegen in `samples/CrystalClashRevitDemo/Windows`, die HTML-Vorschauen in
`samples/CrystalClashRevitDemo/preview`, die Galerie ist `samples/CrystalClashRevitDemo/screenshots.html`.

<table>
<tr>
<td><img src="samples/CrystalClashRevitDemo/screenshots/01-search.png" alt="ClashCheck · Revit 2024" /></td>
<td><img src="samples/CrystalClashRevitDemo/screenshots/02-results.png" alt="ClashCheck · Clash search results (demo data)" /></td>
</tr>
<tr>
<td><img src="samples/CrystalClashRevitDemo/screenshots/03-detail.png" alt="ClashCheck · Clash card" /></td>
<td><img src="samples/CrystalClashRevitDemo/screenshots/04-rules-dark.png" alt="ClashCheck · Clash rules" /></td>
</tr>
</table>

### Composites für Plugins (`Crystal.UI.Demo`)

Fertige zusammengesetzte Blöcke aus der Demo-Anwendung (keine neuen Controls — nur `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): ein Modellbrowser, ein Regel-Editor und eine Objektkarte.
Die HTML-Vorschauen liegen in `docs/preview/composites`.

<table>
<tr>
<td><img src="docs/composites/model-browser.png" alt="Model browser (plugin composite)" /></td>
</tr>
<tr>
<td><img src="docs/composites/rules-editor.png" alt="Clash rules editor (plugin composite)" /></td>
</tr>
<tr>
<td><img src="docs/composites/element-card.png" alt="Element card (plugin composite)" /></td>
</tr>
</table>
---

## Repository-Struktur

```text
├── src/Crystal.UI/            # The library: styles, themes, controls (net48; net8.0-windows; net10.0-windows)
├── src/Crystal.UI.Demo/       # Demo application and interactive component catalogue
├── samples/CrystalClashRevitDemo/ # Sample windows of the clash detection Revit plugin
├── templates/crystal-revit-plugin/ # `dotnet new` template of a Revit plugin (template package BIMSoftwareDev.Crystal.UI.Templates, not yet on nuget.org)
├── tests/Crystal.UI.Tests/    # xUnit tests and visual baselines
├── tests/Crystal.UI.LogicTests/    # plain-net8.0 logic tests (any OS, no WPF)
├── tests/Crystal.UI.TemplateHost/  # template sources compiled without the Revit API
├── tools/                     # contrast, tokens, icons and README scripts
├── docs/                      # guides, audits, screenshots
├── Crystal.UI.slnx            # Solution file (XML Solution format)
└── LICENSE.txt                # License agreement
```

---

## Anforderungen und Build

### Das Paket in einer Anwendung verwenden
- **BS:** Windows 10 / Windows 11 (oder Windows Server mit Unterstützung für Desktop Experience)
- **Zielframework:** `.NET Framework 4.8` oder `.NET 8.0+` (`net8.0-windows`, `net10.0-windows`)

### Das Repository aus dem Quellcode bauen
- **IDE:** Visual Studio 2022 (**17.13+** oder **17.10+** mit aktivierter `.slnx`-Unterstützung) oder JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (erforderlich — `global.json` pinnt 10.0.100; baut net48/net8.0-windows/net10.0-windows), `.NET Framework 4.8 Developer Pack` (net48-Ziel). Für die lokalen net8.0-windows-Tests wird die .NET 8-Runtime benötigt

Klonen und Starten der Demo-Anwendung über die Kommandozeile:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## Lizenz

Die Bedingungen für Verteilung und Nutzung sind in [LICENSE.txt](LICENSE.txt) angegeben.
