<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Nowoczesny system projektowy i biblioteka komponentów XAML dla WPF**  
Ekspresyjność i wygodne wzorce **Material Design** połączone z oszczędną estetyką inżynierską **shadcn/ui**.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#wymagania-i-budowa)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#wymagania-i-budowa)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#wymagania-i-budowa)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#najważniejsze-cechy)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Język:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | Polski | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** To jest fork repozytorium [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> Pakiet forka to `BIMSoftwareDev.Crystal.UI` (NuGet), repozytorium to [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Zmiany forka są w [CHANGELOG.md](CHANGELOG.md), audyty w [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (runda 1) i [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (runda 2) i [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (runda 4) i [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (runda 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)(runda 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)(runda 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (runda 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (runda 9) i [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (runda 10), zasady uczestnictwa w [CONTRIBUTING.md](CONTRIBUTING.md).
> Audyty trwają w [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) i [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Dokumentacja

- [docs/README.md](docs/README.md) — indeks dokumentacji: każdy przewodnik w docs/ w jednym wierszu.
- [docs/TOKENS.md](docs/TOKENS.md) — słownik tokenów: każdy pędzel `Crystal.Brush.*` (Light/Dark w hex),
  metryki, cienie; generowany z motywu (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — styl marki na Crystal.UI (marka w 6–10 kluczach).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — indeks sekcji demo według komponentów.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — języki interfejsu (domyślnie angielski; rosyjski, niemiecki, francuski, włoski, hiszpański, portugalski i portugalski brazylijski, polski, czeski, węgierski, niderlandzki, turecki, szwedzki, duński, norweski, fiński, japoński, koreański, chiński uproszczony i tradycyjny jako satelity), jak zmienić język i jak dodać nowy.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI we wtyczce Revit: DockablePane, motyw, długie operacje.
- [docs/MIGRATION.md](docs/MIGRATION.md) — migracja z upstreamowego `Crystal.UI` 1.0.0 i z własnych stylów (notatki 1.1.0 → 1.2.0 po angielsku).
- [docs/SEMVER.md](docs/SEMVER.md) — publiczne API, SemVer i wycofywanie.
- [docs/RELEASE.md](docs/RELEASE.md) — lista kontrolna wydania: wersja, tag, job `pack`, NuGet.
- [docs/PERF.md](docs/PERF.md) — koszt startu i tworzenia okna: wyniki z CI, budżety, jeden temat na proces.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — fokus klawiatury: pierścienie fokusu kontrolek i ich weryfikacja.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — pierwsza runda audytu: ustalenia dotyczące architektury, konsumenta, QA, dokumentacji i bezpieczeństwa.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — druga runda audytu: co zostało otwarte po pierwszej.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — audyt rundy 4 według ról: rejestr (P0–P3), plan i jego zamknięcie w 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — audyt rundy 5 według ról: rejestr (P0–P3) i plan dalszych prac.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — szósta runda audytu systemu projektowego: rejestr (P0–P3) z trzynastu ról i plan po 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — Audyt rundy 8: rejestr (P0–P3) według trzynastu ról oraz plan dalszych prac (slice 8-A do 8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — Audyt rundy 9: średnia 6,69, 164 ustaleń (P0 0 · P1 8 · P2 54 · P3 102) oraz plan dalszych prac (slice 9-A do 9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — Audyt rundy 10: średnia 6,85, 133 ustalenia (P0 0 · P1 10 · P2 54 · P3 69) oraz plan dalszych prac (slices 10-A do 10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — Audyt rundy 11: średnia 6,54, 157 ustaleń (P0 1 · P1 11 · P2 55 · P3 90) i plan dalszych prac (slicey 11-A do 11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — Audyt rundy 12: średnia 6,77, 155 ustaleń (P0 0 · P1 17 · P2 64 · P3 74) i plan dalszych prac (slice 12-A do 12-D, wydane w 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — Audyt rundy 13: średnia 7,62, 134 ustalenia (P0 0 · P1 6 · P2 32 · P3 96) i plan dalszych prac (slice 13-A do 13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — Audyt rundy 14: średnia 7,77, 131 ustaleń (P0 0 · P1 2 · P2 29 · P3 100) oraz plan działań następczych (slice 14-A do 14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — Audyt rundy 15: średnia 7,15, 140 ustaleń (P0 0 · P1 20 · P2 47 · P3 73) oraz plan działań następczych (slice 15-A do 15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — Audyt rundy 16: średnia 7,15, 135 ustaleń (P0 0 · P1 19 · P2 55 · P3 61) oraz plan działań następczych (slice 16-A do 16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — Audyt rundy 17: średnia 7,08, 52 ustaleń (P0 0 · P1 4 · P2 19 · P3 29) oraz plan działań następczych (slice 17-A do 17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — Audyt rundy 18: średnia 7,23, 69 ustaleń (P0 0 · P1 0 · P2 17 · P3 52) oraz plan działań następczych (slice 18-A do 18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — Audyt rundy 19: średnia 6,92, 73 ustaleń (P0 0 · P1 6 · P2 27 · P3 40) oraz plan działań następczych (slice 19-A do 19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — Audyt rundy 20: średnia 7.15, 91 ustaleń (P0 0 · P1 3 · P2 32 · P3 56) i plan dalszych prac (cięcia 20-A do 20-H).

## O projekcie

**Crystal UI (`Crystal XAML ToolKit`)** — uniwersalny zestaw UI do budowania nowoczesnych, korporacyjnych i desktopowych aplikacji WPF. Biblioteka opiera się na czystej typografii, precyzyjnie dobranych odstępach, restrykcyjnym systemie semantycznych tokenów kolorów oraz wysokiej wydajności drzewa wizualnego zarówno na klasycznym **.NET Framework 4.8**, jak i na **.NET 8** i **.NET 10**.

Repozytorium zawiera trzy projekty produktowe (plus projekty testowe w `tests/` i pakiet szablonów w `templates/`):
- **`Crystal.UI`** — główna biblioteka motywów, tokenów, rozszerzeń znaczników, właściwości `*Assist` i kontrolek (`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — interaktywna aplikacja demonstracyjna (katalog komponentów z przetestowaniem zmiany motywu i promienia oraz podglądem kodu źródłowego XAML).
- **`samples/CrystalClashRevitDemo`** — przykład okien wtyczki Revit do wykrywania kolizji zbudowany na Crystal.UI (zrzuty ekranu w `samples/CrystalClashRevitDemo/screenshots`).

---

## Najważniejsze cechy

- **Estetyka shadcn/ui + wzorce Material Design** — schludne obrysy, semantyczne powierzchnie (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), dyskretne mikroanimacje i znane deweloperom WPF właściwości dołączane (`*Assist`).
- **Jedna przestrzeń nazw XAML** — wszystkie motywy, kontrolki, rozszerzenia znaczników i właściwości `*Assist` są dostępne przez wspólny schemat `http://schemas.crystalui.dev/xaml`, bez stosu wpisów `clr-namespace`.
- **Trzy wbudowane schematy kolorów (`Light`, `Dark` i High Contrast)** — skale bazowe (`Crystal.Palette.*`), rozszerzone palety (`Crystal.Palette.Display.*`), pędzle semantyczne (`Crystal.Brush.*`) i reaktywne rozszerzenia znaczników `PaletteBrush` / `DisplayPaletteBrush`.
- **Dynamiczna skala promienia narożników (`BaseRadius`)** — jedyna właściwość `BaseRadius` na `CrystalTheme` przelicza na bieżąco całą geometrię interfejsu (`Sm`..`Xl4` oraz aliasy komponentów `Control`, `Card`, `Button`, `Window`).
- **Wydajność od razu** — zamrażanie pędzli (`po:Freeze="True"`), automatyczne generowanie zamrożonych `SolidColorBrush` dla palet i leniwe buforowanie geometrii ikon wektorowych.
- **Wektorowe ikony Lucide (`PackIcon`)** — wbudowany zestaw ikon z presetami rozmiaru, rozszerzenie `{crystal:PackIcon}`, przekształcenia (`Flip`, `Rotation`, sprzętowo przyspieszany `Spin`) i semantyczne tła `PackIconContainer`.
- **Kompletna infrastruktura okien (`CrystalWindow`)** — własne okno z wbudowanymi slotami na systemowy `Banner`, kolejkę powiadomień `Snackbar`, `DialogHost` w oknie i modalne okna `CrystalDialog` / `CrystalErrorDialog`.
- **Zbudowany z myślą o pluginach Revit** — z jednego pakietu obsługuje `net48` (Revit 2024), `net8.0-windows` (Revit 2025/2026) i `net10.0-windows` (Revit 2027 / hosty .NET 10), dostarcza szablon Revit dla `dotnet new` i motywuje pane i okna tworzone ręcznie (`CrystalTheme` w `UserControl.Resources`; okna dialogowe otrzymują wspólny motyw zapasowy).
- **Wysoki kontrast i 21 języków od razu po wyjęciu z pudełka** — trzeci schemat kolorów systemowych podążający za ustawieniem Windows oraz angielskie ciągi interfejsu jako pierwsze z 20 językami satelitarnymi (zob. `docs/LOCALIZATION.md`).

Dlaczego fork? Upstream 1.0.0 był rdzeniem motywów; ten fork dodaje hosty Revit, schemat Wysokiego kontrastu, lokalizację, szablon oraz wymienione wyżej bramki testowe. Dobrze pasuje do pracy nad pluginami Revit w porównaniu z ustalonymi zestawami narzędzi:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Hosty Revit (presety net48 + net8 + net10) | yes | — | — | — | — |
| Schematy Light / Dark / Wysoki kontrast | yes | — | — | — | — |
| 21 języków interfejsu | yes | — | — | — | — |
| Szablon pluginu Revit `dotnet new` | yes | — | — | — | — |
| Zależności pakietu | brak | — | — | — | — |

— oznacza „nie jest to fokus tego zestawu”, a nie „brakuje”: każdy z nich jest doskonały we własnym zakresie.

---

## Szybki start

### 1. Instalacja pakietu

Zainstaluj pakiet `BIMSoftwareDev.Crystal.UI` za pomocą interfejsu CLI platformy .NET lub Menedżera pakietów NuGet (framework docelowy `net48`, `net8.0-windows` lub `net10.0-windows` jest wybierany automatycznie):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **Jeszcze nie ma go na nuget.org.** Fork nie może opublikować pakietu, dopóki jego właściciel nie doda klucza
> API NuGet, więc `dotnet add package BIMSoftwareDev.Crystal.UI` odpowiada dziś „nie znaleziono”. Do tego
> czasu weź `BIMSoftwareDev.Crystal.UI.*.nupkg` z [najnowszego GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> albo zbuduj pakiet przez `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` i dodaj go do lokalnego
> feedu (`dotnet nuget add source artifacts --name crystal-local`). Pakiet szablonu
> `BIMSoftwareDev.Crystal.UI.Templates` też nie jest opublikowany — zobacz sekcję o szablonie w
> `docs/REVIT-PLUGIN.md`.

### 2. Podłączenie w `App.xaml`

Dodaj słownik główny `CrystalTheme` — automatycznie wczytuje metryki, cienie, skalę promienia i wybrany motyw (`Light`, `Dark` lub High Contrast), a przy `IncludeControls="True"` stosuje style bazowe do objętych kontrolek WPF (`DatePicker`, `Calendar` i `RichTextBox` zachowują domyślne style systemu Windows):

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

### 3. Użycie okna i komponentów

Aby uzyskać własny pasek tytułu oraz wbudowaną infrastrukturę okien dialogowych, banerów i powiadomień, użyj `CrystalWindow` jako elementu głównego okna:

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

> **Uwaga:** upewnij się, że w code-behind (`MainWindow.xaml.cs`) klasa bazowa `Window` została albo usunięta z deklaracji `partial class MainWindow`, albo zastąpiona przez `CrystalWindow`.

### 4. Sterowanie motywem i promieniem z C#

Przełączanie schematu kolorów w czasie działania:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Dynamiczna zmiana bazowego promienia narożników (`BaseRadius`) przez podłączoną instancję `CrystalTheme`:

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

W razie potrzeby `CrystalTheme` można utworzyć programowo w jednym przebiegu (na przykład przy stosowaniu ustawień użytkownika przed pokazaniem okna głównego):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Wskazówki dotyczące zasobów w WPF

- **`DynamicResource` dla motywów i promieni:** tworząc własne szablony i kontenery, odwołuj się do pędzli semantycznych (`Crystal.Brush.*`) i tokenów promienia (`Crystal.Radius.*`) przez `{DynamicResource ...}`. `{StaticResource ...}` utrwala wartość w chwili ładowania XAML i elementy nie zaktualizują się po wywołaniu `ThemeManager.SetTheme(...)` ani po zmianie `BaseRadius`.
- **Rozszerzenia znaczników palety:** aby powiązać się bezpośrednio z odcieniami skal kolorów z automatyczną reakcją na zmianę motywu, użyj `{crystal:PaletteBrush ...}` i `{crystal:DisplayPaletteBrush ...}` zamiast ręcznie duplikować wyzwalacze motywu.
- **Dołączanie modułowe:** jeśli potrzebujesz tylko tokenów projektowych i palet bez nadpisywania niejawnych stylów standardowych elementów WPF, ustaw `IncludeControls="False"` na `CrystalTheme`.

---

## Zawartość biblioteki

### Tokeny projektowe
| Kategoria | Opis |
| :--- | :--- |
| **Kolory** | Semantyczne pędzle `Crystal.Brush.*` (powierzchnie, akcenty, statusy `Primary`, `Success`, `Warning`, `Destructive`, `Done`, seria `Chart.1`..`Chart.5`), skale bazowe palety i `Display`. |
| **Tokeny** | Typografia (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), skala odstępów `Crystal.Spacing.*` (`4..32 px`), standardowe wysokości kontrolek (`24..36 px`) i dynamiczna skala `Crystal.Radius.*`. |

### Komponenty i kontenery
| Komponent | Przeznaczenie |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, natywne okna modalne `CrystalDialog` i `CrystalErrorDialog`, nakładka w oknie `DialogHost` oraz wbudowane zarządzanie banerami/powiadomieniami. |
| **DrawerHost** | Wysuwane panele boczne do nawigacji i inspektorów kontekstowych nad treścią. |
| **Actionbar** | Pływający, odwrócony pasek do akcji wsadowych i kontekstowych, z licznikiem zaznaczenia, animacją i zamykaniem klawiszem `Esc`. |
| **Banner & Snackbar** | Paski informacyjne systemu (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) oraz kolejka powiadomień wyskakujących. |
| **PackIcon** | Wektorowe ikony Lucide, rozszerzenie `{crystal:PackIcon}` i kontener `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Przyciski różnych wariantów i rozmiarów, przyciski ikonowe oraz konfiguracja przez `ButtonAssist`. |
| **Input** | Pola wprowadzania, selektory i kontrolki tekstowe z obsługą podpowiedzi, ikon i stanów walidacji. |
| **Card / GroupBox / Expander** | Karty powierzchni z kontrolą promienia i cienia (`ElevationAssist`), grupowanie i zwijalne bloki. |
| **Badge & Tag** | Kompaktowe wskaźniki, liczniki i etykiety semantyczne. |
| **DataGrid / ListView / Tab / Menu** | Stylizowane tabele, listy, zakładki, menu kontekstowe, `Divider`, `ProgressBar` i własny `ScrollViewer`. |

---

## Aplikacja demonstracyjna (`Crystal.UI.Demo`)

Projekt **`Crystal.UI.Demo`** służy jako żywa dokumentacja i piaskownica systemu projektowego:
- oglądanie każdego wariantu stylu, schematu kolorów i stanu każdej kontrolki;
- przycisk inspektora **`</>`** obok każdego przykładu (oparty na `ShowMeTheXAML` i `AvalonEdit`) do oglądania i kopiowania gotowego znacznika XAML;
- natychmiastowa weryfikacja komponentów w motywach **Light / Dark / High Contrast** i przy różnych presetach **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Wizytówka: okna wtyczki wykrywania kolizji (`samples/CrystalClashRevitDemo`)

Okna demonstracyjne hipotetycznej wtyczki Revit **ClashCheck**, złożone wyłącznie z kontrolek i tokenów biblioteki:
wyszukiwanie kolizji, tabela wyników, karta elementu i edytor reguł w ciemnym motywie.
Źródła XAML są w `samples/CrystalClashRevitDemo/Windows`, podglądy HTML w
`samples/CrystalClashRevitDemo/preview`, galeria to `samples/CrystalClashRevitDemo/screenshots.html`.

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

### Kompozyty dla wtyczek (`Crystal.UI.Demo`)

Gotowe bloki złożone z aplikacji demonstracyjnej (bez nowych kontrolek — tylko `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): przeglądarka modelu, edytor reguł i karta elementu.
Podglądy HTML są w `docs/preview/composites`.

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

## Struktura repozytorium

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

## Wymagania i budowa

### Użycie pakietu w aplikacji
- **SO:** Windows 10 / Windows 11 (lub Windows Server z obsługą Desktop Experience)
- **Platforma docelowa:** `.NET Framework 4.8` lub `.NET 8.0+` (`net8.0-windows`, `net10.0-windows`)

### Budowa repozytorium ze źródeł
- **IDE:** Visual Studio 2022 (**17.13+** lub **17.10+** z włączoną obsługą `.slnx`) lub JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (wymagany — `global.json` przypina 10.0.100; buduje net48/net8.0-windows/net10.0-windows), `.NET Framework 4.8 Developer Pack` (cel net48). Lokalne uruchomienie testów net8.0-windows wymaga środowiska uruchomieniowego .NET 8

Klonowanie i uruchomienie aplikacji demonstracyjnej z wiersza poleceń:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## Licencja

Warunki dystrybucji i użytkowania podano w [LICENSE.txt](LICENSE.txt).
