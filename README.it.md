<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Un design system moderno e una libreria di componenti XAML per WPF**  
L'espressività e i pattern pratici di **Material Design**, uniti all'estetica essenziale da ingegnere di **shadcn/ui**.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#requisiti-e-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#requisiti-e-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#requisiti-e-build)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#caratteristiche-principali)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Lingua:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | Italiano | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** Questo è un fork di [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> Il pacchetto del fork è `BIMSoftwareDev.Crystal.UI` (NuGet), il repository è [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Le modifiche del fork sono in [CHANGELOG.md](CHANGELOG.md), le revisioni in [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (giro 1) e [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (giro 2), e [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (giro 4), [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (giro 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md) (giro 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) (giro 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (giro 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (giro 9) e [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (giro 10), le regole di partecipazione in [CONTRIBUTING.md](CONTRIBUTING.md).
> Gli audit proseguono in [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) e [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Documentazione

- [docs/README.md](docs/README.md) — l'indice della documentazione: ogni guida in docs/ con una riga.
- [docs/TOKENS.md](docs/TOKENS.md) — il glossario dei token: ogni pennello `Crystal.Brush.*` (Light/Dark in esadecimale),
  le metriche, le ombre; generato dal tema (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — uno stile di marca sopra Crystal.UI (una marca in 6–10 chiavi).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — un indice delle sezioni della demo per componente.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — le lingue dell'interfaccia (inglese per impostazione predefinita; russo, tedesco, francese, italiano, spagnolo, portoghese e portoghese brasiliano, polacco, ceco, ungherese, olandese, turco, svedese, danese, norvegese, finlandese, giapponese, coreano, cinese semplificato e tradizionale come satelliti), come cambiare lingua e come aggiungerne una.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI in un plugin di Revit: DockablePane, tema, operazioni lunghe.
- [docs/MIGRATION.md](docs/MIGRATION.md) — la migrazione da `Crystal.UI` 1.0.0 upstream e dai propri stili (note 1.1.0 → 1.2.0 in inglese).
- [docs/SEMVER.md](docs/SEMVER.md) — l'API pubblica, il SemVer e la deprecazione.
- [docs/RELEASE.md](docs/RELEASE.md) — la checklist di rilascio: versione, tag, il job `pack`, NuGet.
- [docs/PERF.md](docs/PERF.md) — costo di avvio e di creazione finestra: i numeri CI, i budget, un tema per processo.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — il focus da tastiera: gli anelli di focus dei controlli e come vengono verificati.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — il primo ciclo di audit: i rilievi su architettura, consumatore, QA, documentazione e sicurezza.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — il secondo ciclo di audit: cosa era ancora aperto dopo il primo.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — l'audit del giro 4 per ruoli: registro (P0–P3), piano e chiusura in 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — l'audit del giro 5 per ruoli: registro (P0–P3) e piano.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — il sesto ciclo di audit del design system: il registro (P0–P3) di tredici ruoli e il piano dopo 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — L’audit del round 8: il registro (P0–P3) per tredici ruoli e il piano di follow-up (slice 8-A–8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — L’audit del round 9: media 6,69, 164 rilievi (P0 0 · P1 8 · P2 54 · P3 102) e il piano di follow-up (slice 9-A–9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — L'audit del giro 10: media 6,85, 133 rilievi (P0 0 · P1 10 · P2 54 · P3 69) e il piano di follow-up (slices 10-A-10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — L'audit del round 11: media 6,54, 157 rilievi (P0 1 · P1 11 · P2 55 · P3 90) e il piano di follow-up (slice 11-A–11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — L'audit del round 12: media 6,77, 155 rilievi (P0 0 · P1 17 · P2 64 · P3 74) e il piano di follow-up (slice 12-A–12-D, rilasciate in 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — L'audit del round 13: media 7,62, 134 rilievi (P0 0 · P1 6 · P2 32 · P3 96) e il piano di follow-up (slice 13-A–13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — L'audit del round 14: media 7,77, 131 rilievi (P0 0 · P1 2 · P2 29 · P3 100) e il piano di follow-up (slice 14-A–14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — L'audit del round 15: media 7,15, 140 rilievi (P0 0 · P1 20 · P2 47 · P3 73) e il piano di follow-up (slice 15-A–15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — L'audit del round 16: media 7,15, 135 rilievi (P0 0 · P1 19 · P2 55 · P3 61) e il piano di follow-up (slice 16-A–16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — L'audit del round 17: media 7,08, 52 rilievi (P0 0 · P1 4 · P2 19 · P3 29) e il piano di follow-up (slice 17-A–17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — L'audit del round 18: media 7,23, 69 rilievi (P0 0 · P1 0 · P2 17 · P3 52) e il piano di follow-up (slice 18-A–18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — L'audit del round 19: media 6,92, 73 rilievi (P0 0 · P1 6 · P2 27 · P3 40) e il piano di follow-up (slice 19-A–19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — L'audit del round 20: media 7.15, 91 rilievi (P0 0 · P1 3 · P2 32 · P3 56) e il piano di follow-up (slice 20-A a 20-H).

## Informazioni sul progetto

**Crystal UI (`Crystal XAML ToolKit`)** — un kit UI universale per costruire applicazioni WPF moderne, aziendali e desktop. La libreria è costruita attorno a una tipografia pulita, spaziature misurate con cura, un rigoroso sistema di token di colore semantici e alte prestazioni dell'albero visivo sia sul classico **.NET Framework 4.8** sia su **.NET 8** e **.NET 10**.

Il repository contiene tre progetti di prodotto (più i progetti di test in `tests/` e il pacchetto template in `templates/`):
- **`Crystal.UI`** — la libreria principale di temi, token, estensioni di markup, proprietà `*Assist` e controlli (`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — un'applicazione demo interattiva (un catalogo di componenti con cambio dal vivo di tema e raggio e con vista del codice sorgente XAML).
- **`samples/CrystalClashRevitDemo`** — un esempio delle finestre di un plugin Revit per il rilevamento delle interferenze basato su Crystal.UI (screenshot in `samples/CrystalClashRevitDemo/screenshots`).

---

## Caratteristiche principali

- **Estetica shadcn/ui + pattern di Material Design** — contorni ordinati, superfici semantiche (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), micro-animazioni discrete e proprietà collegate familiari allo sviluppatore WPF (`*Assist`).
- **Un unico namespace XAML** — tutti i temi, i controlli, le estensioni di markup e le proprietà `*Assist` sono disponibili tramite lo schema comune `http://schemas.crystalui.dev/xaml`, senza una pila di voci `clr-namespace`.
- **Tre schemi di colori integrati (`Light`, `Dark` e High Contrast)** — scale di base (`Crystal.Palette.*`), palette estese (`Crystal.Palette.Display.*`), pennelli semantici (`Crystal.Brush.*`) ed estensioni di markup reattive `PaletteBrush` / `DisplayPaletteBrush`.
- **Una scala dinamica del raggio di angolo (`BaseRadius`)** — la sola proprietà `BaseRadius` di `CrystalTheme` ricalcola al volo l'intera geometria dell'interfaccia (`Sm`..`Xl4` e gli alias dei componenti `Control`, `Card`, `Button`, `Window`).
- **Prestazioni fin da subito** — congelamento dei pennelli (`po:Freeze="True"`), generazione automatica di `SolidColorBrush` congelati per le palette e caching pigro della geometria delle icone vettoriali.
- **Icone vettoriali Lucide (`PackIcon`)** — un set di icone integrato con preset di dimensione, l'estensione di markup `{crystal:PackIcon}`, trasformazioni (`Flip`, `Rotation`, `Spin` accelerato dall'hardware) e sfondi semantici `PackIconContainer`.
- **Un'infrastruttura completa per le finestre (`CrystalWindow`)** — una finestra personalizzata con slot integrati per il `Banner` di sistema, la coda di notifiche `Snackbar`, un `DialogHost` nella finestra e le finestre modali `CrystalDialog` / `CrystalErrorDialog`.
- **Pensata per i plugin Revit** — punta con un unico pacchetto a `net48` (Revit 2024), `net8.0-windows` (Revit 2025/2026) e `net10.0-windows` (Revit 2027 / host .NET 10), include un modello Revit `dotnet new` e applica il tema a riquadri e finestre creati a mano (`CrystalTheme` in `UserControl.Resources`; le finestre di dialogo ricevono il tema di riserva condiviso).
- **Contrasto elevato e 21 lingue fin da subito** — un terzo schema a colori di sistema che segue l'impostazione di Windows e stringhe dell'interfaccia in inglese prima di tutto, con 20 lingue satellite (vedi `docs/LOCALIZATION.md`).

Perché un fork? L'upstream 1.0.0 era il nucleo dei temi; questo fork aggiunge gli host Revit, lo schema Contrasto elevato, la localizzazione, il modello e i gate di test sopra descritti. Adatto al lavoro sui plugin Revit, a confronto con i toolkit consolidati:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Host Revit (preimpostazioni net48 + net8 + net10) | yes | — | — | — | — |
| Schemi Light / Dark / Contrasto elevato | yes | — | — | — | — |
| 21 lingue dell'interfaccia | yes | — | — | — | — |
| Modello di plugin Revit `dotnet new` | yes | — | — | — | — |
| Dipendenze del pacchetto | nessuna | — | — | — | — |

— significa «non è il focus di quel toolkit», non «mancante»: ognuno eccelle nel proprio ambito.

---

## Guida rapida

### 1. Installazione del pacchetto

Installa il pacchetto `BIMSoftwareDev.Crystal.UI` tramite la CLI .NET o il Gestore pacchetti NuGet (il framework di destinazione `net48`, `net8.0-windows` o `net10.0-windows` viene scelto automaticamente):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **Non ancora su nuget.org.** Il fork non può pubblicare finché il proprietario non aggiunge la chiave API
> di NuGet: oggi `dotnet add package BIMSoftwareDev.Crystal.UI` risponde «non trovato». Nel frattempo prendi
> `BIMSoftwareDev.Crystal.UI.*.nupkg` dall'[ultima GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> oppure compila il pacchetto con `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` e aggiungilo a un
> feed locale (`dotnet nuget add source artifacts --name crystal-local`). Anche il pacchetto del modello
> `BIMSoftwareDev.Crystal.UI.Templates` non è pubblicato — vedi la sezione del modello in
> `docs/REVIT-PLUGIN.md`.

### 2. Integrazione in `App.xaml`

Includi il dizionario radice `CrystalTheme` — carica automaticamente le metriche, le ombre, la scala del raggio e il tema scelto (`Light`, `Dark` o High Contrast) e, con `IncludeControls="True"`, applica gli stili di base ai controlli WPF standard coperti (`DatePicker`, `Calendar` e `RichTextBox` mantengono gli stili Windows predefiniti):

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

### 3. Uso della finestra e dei componenti

Per una barra del titolo personalizzata e l'infrastruttura integrata di dialoghi, banner e notifiche, usa `CrystalWindow` come elemento radice della finestra:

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

> **Nota:** assicurati che nel code-behind (`MainWindow.xaml.cs`) la classe base `Window` venga rimossa dalla dichiarazione `partial class MainWindow` oppure sostituita con `CrystalWindow`.

### 4. Controllo di tema e raggio da C#

Cambiare lo schema di colori a runtime:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Cambiare dinamicamente il raggio di angolo di base (`BaseRadius`) tramite l'istanza `CrystalTheme` collegata:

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

Se necessario, `CrystalTheme` può essere creato da codice in un solo passaggio (per esempio quando si applicano le impostazioni utente prima di mostrare la finestra principale):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Suggerimenti sull'uso delle risorse in WPF

- **`DynamicResource` per temi e raggi:** quando crei modelli e contenitori tuoi, riferisci i pennelli semantici (`Crystal.Brush.*`) e i token del raggio (`Crystal.Radius.*`) tramite `{DynamicResource ...}`. `{StaticResource ...}` fissa il valore al caricamento del XAML e gli elementi non si aggiorneranno quando si chiama `ThemeManager.SetTheme(...)` o si modifica `BaseRadius`.
- **Estensioni di markup della palette:** per collegarti direttamente alle sfumature delle scale di colore con reazione automatica al cambio di tema, usa `{crystal:PaletteBrush ...}` e `{crystal:DisplayPaletteBrush ...}` invece di duplicare a mano i trigger del tema.
- **Inclusione modulare:** se ti servono solo i token di design e le palette senza sovrascrivere gli stili impliciti degli elementi WPF standard, imposta `IncludeControls="False"` su `CrystalTheme`.

---

## Contenuto della libreria

### Token di design
| Categoria | Descrizione |
| :--- | :--- |
| **Colori** | Pennelli semantici `Crystal.Brush.*` (superfici, accenti, gli stati `Primary`, `Success`, `Warning`, `Destructive`, `Done`, la serie `Chart.1`..`Chart.5`), le scale di palette di base e `Display`. |
| **Token** | Tipografia (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), la scala di spaziatura `Crystal.Spacing.*` (`4..32 px`), le altezze standard dei controlli (`24..36 px`) e la scala dinamica `Crystal.Radius.*`. |

### Componenti e contenitori
| Componente | Scopo |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, le finestre modali native `CrystalDialog` e `CrystalErrorDialog`, l'overlay nella finestra `DialogHost` e la gestione integrata di banner/notifiche. |
| **DrawerHost** | Pannelli laterali a scomparsa per la navigazione e gli ispettori contestuali sopra il contenuto. |
| **Actionbar** | Una barra flottante invertita per azioni in blocco e contestuali, con contatore della selezione, animazione e chiusura con `Esc`. |
| **Banner & Snackbar** | Bande informative di sistema (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) e la coda delle notifiche pop-up. |
| **PackIcon** | Icone vettoriali Lucide, l'estensione di markup `{crystal:PackIcon}` e il contenitore `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Pulsanti di varie varianti e dimensioni, pulsanti a icona e configurazione tramite `ButtonAssist`. |
| **Input** | Campi di input, selettori e controlli di testo con supporto per suggerimenti, icone e stati di validazione. |
| **Card / GroupBox / Expander** | Card di superficie con controllo di raggio e ombra (`ElevationAssist`), raggruppamento e blocchi comprimibili. |
| **Badge & Tag** | Indicatori compatti, contatori ed etichette semantiche. |
| **DataGrid / ListView / Tab / Menu** | Tabelle, liste, schede e menu contestuali con stile, `Divider`, `ProgressBar` e uno `ScrollViewer` personalizzato. |

---

## Applicazione demo (`Crystal.UI.Demo`)

Il progetto **`Crystal.UI.Demo`** funge da documentazione vivente e da sandbox del design system:
- visione di ogni variante di stile, schema di colori e stato di ogni controllo;
- un pulsante ispettore **`</>`** accanto a ogni esempio (basato su `ShowMeTheXAML` e `AvalonEdit`) per vedere e copiare il markup XAML pronto all'uso;
- verifica istantanea dei componenti nei temi **Light / Dark / High Contrast** e con diversi preset di **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Vetrina: finestre del plugin di rilevamento interferenze (`samples/CrystalClashRevitDemo`)

Le finestre dimostrative di un ipotetico plugin Revit **ClashCheck**, composte solo con i controlli e i token della libreria:
ricerca delle interferenze, griglia dei risultati, scheda dell'elemento e editor delle regole nel tema scuro.
I sorgenti XAML sono in `samples/CrystalClashRevitDemo/Windows`, le anteprime HTML in
`samples/CrystalClashRevitDemo/preview`, la galleria è `samples/CrystalClashRevitDemo/screenshots.html`.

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

### Compositi per plugin (`Crystal.UI.Demo`)

Blocchi compositi pronti dall'applicazione demo (nessun nuovo controllo — solo `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): un browser del modello, un editor delle regole e una scheda dell'elemento.
Le anteprime HTML sono in `docs/preview/composites`.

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

## Struttura del repository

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

## Requisiti e build

### Uso del pacchetto in un'applicazione
- **SO:** Windows 10 / Windows 11 (o Windows Server con supporto Desktop Experience)
- **Framework di destinazione:** `.NET Framework 4.8` o `.NET 8.0+` (`net8.0-windows`, `net10.0-windows`)

### Compilare il repository dai sorgenti
- **IDE:** Visual Studio 2022 (**17.13+** o **17.10+** con il supporto `.slnx` abilitato) o JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (richiesto — `global.json` fissa 10.0.100; compila net48/net8.0-windows/net10.0-windows), `.NET Framework 4.8 Developer Pack` (destinazione net48). L’esecuzione locale dei test net8.0-windows richiede il runtime .NET 8

Clonare e avviare l'applicazione demo dalla riga di comando:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## Licenza

Le condizioni di distribuzione e utilizzo sono indicate in [LICENSE.txt](LICENSE.txt).
