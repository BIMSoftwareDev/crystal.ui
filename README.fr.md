<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Un système de design moderne et une bibliothèque de composants XAML pour WPF**  
L'expressivité et les motifs pratiques de **Material Design**, associés à l'esthétique d'ingénierie sobre de **shadcn/ui**.

Cible .NET 10 (`net10.0-windows`) — pour les API Revit 2025.5+ / 2026.5+ / 2027 et les applications de bureau .NET 10 simples.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#prérequis-et-build)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#fonctionnalités-clés)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Langue :** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | Français | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** Ce dépôt est un fork de [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> Le package du fork est `BIMSoftwareDev.Crystal.UI` (NuGet), le dépôt est [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Les changements du fork sont dans [CHANGELOG.md](CHANGELOG.md), les audits dans [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (tour 1) et [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (tour 2), et [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (tour 4), [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (tour 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md) (tour 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) (tour 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (tour 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (tour 9) et [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (tour 10), les règles de participation dans [CONTRIBUTING.md](CONTRIBUTING.md).
> Les audits se poursuivent dans [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) et [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Documentation

- [docs/README.md](docs/README.md) — l'index de la documentation : chaque guide de docs/ en une ligne.
- [docs/TOKENS.md](docs/TOKENS.md) — le glossaire des jetons : chaque pinceau `Crystal.Brush.*` (Light/Dark en hexadécimal),
  les métriques, les ombres ; généré depuis le thème (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — un style de marque au-dessus de Crystal.UI (une marque en 6–10 clés).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — un index des sections de démo par composant.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — les langues de l'interface (anglais par défaut ; russe, allemand, français, italien, espagnol, portugais et portugais brésilien, polonais, tchèque, hongrois, néerlandais, turc, suédois, danois, norvégien, finnois, japonais, coréen, chinois simplifié et traditionnel en satellites), comment changer la langue et comment en ajouter une.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI dans un plugin Revit : DockablePane, thème, opérations longues.
- [docs/MIGRATION.md](docs/MIGRATION.md) — migrer depuis le `Crystal.UI` 1.0.0 amont et depuis vos propres styles (notes 1.1.0 → 1.2.0 en anglais).
- [docs/SEMVER.md](docs/SEMVER.md) — l'API publique, le SemVer et la dépréciation.
- [docs/RELEASE.md](docs/RELEASE.md) — la liste de vérification de la release : version, tag, le job `pack`, NuGet.
- [docs/PERF.md](docs/PERF.md) — coût du démarrage et de la création de fenêtre : les mesures CI, les budgets, un thème par processus.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — le focus clavier : les anneaux de focus des contrôles et leur vérification.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — la première passe d'audit : les constats architecture, utilisateur, QA, documentation et sécurité.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — la deuxième passe d'audit : ce qui restait ouvert après la première.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — l'audit du tour 4 par rôle : le registre (P0–P3), le plan et sa clôture dans 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — l'audit du tour 5 par rôle : le registre (P0–P3) et le plan.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — la sixième passe d'audit du design system : le registre (P0–P3) par treize rôles et le plan après 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — L’audit de la ronde 8 : le registre (P0–P3) par treize rôles et le plan de suivi (tranches 8-A à 8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — L’audit de la ronde 9 : moyenne 6,69, 164 constats (P0 0 · P1 8 · P2 54 · P3 102) et le plan de suivi (tranches 9-A à 9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — L'audit de la ronde 10 : moyenne 6,85, 133 constatations (P0 0 · P1 10 · P2 54 · P3 69) et le plan de suivi (slices 10-A à 10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — L'audit du round 11 : moyenne 6,54, 157 constats (P0 1 · P1 11 · P2 55 · P3 90) et le plan de suivi (slices 11-A à 11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — L'audit du round 12 : moyenne 6,77, 155 constats (P0 0 · P1 17 · P2 64 · P3 74) et le plan de suivi (slices 12-A à 12-D, livrées en 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — L'audit du round 13 : moyenne 7,62, 134 constats (P0 0 · P1 6 · P2 32 · P3 96) et le plan de suivi (slices 13-A à 13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — L'audit de la ronde 14 : moyenne 7,77, 131 constats (P0 0 · P1 2 · P2 29 · P3 100) et le plan de suivi (tranches 14-A à 14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — L'audit de la ronde 15 : moyenne 7,15, 140 constats (P0 0 · P1 20 · P2 47 · P3 73) et le plan de suivi (tranches 15-A à 15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — L'audit de la ronde 16 : moyenne 7,15, 135 constats (P0 0 · P1 19 · P2 55 · P3 61) et le plan de suivi (tranches 16-A à 16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — L'audit de la ronde 17 : moyenne 7,08, 52 constats (P0 0 · P1 4 · P2 19 · P3 29) et le plan de suivi (tranches 17-A à 17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — L'audit de la ronde 18 : moyenne 7,23, 69 constats (P0 0 · P1 0 · P2 17 · P3 52) et le plan de suivi (tranches 18-A à 18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — L'audit de la ronde 19 : moyenne 6,92, 73 constats (P0 0 · P1 6 · P2 27 · P3 40) et le plan de suivi (tranches 19-A à 19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — L'audit du cycle 20 : moyenne 7.15, 91 constats (P0 0 · P1 3 · P2 32 · P3 56) et le plan de suivi (tranches 20-A à 20-H).

## À propos du projet

**Crystal UI (`Crystal XAML ToolKit`)** — une boîte à outils UI universelle pour construire des applications WPF modernes, professionnelles et de bureau. La bibliothèque est construite autour d'une typographie nette, d'espacements soigneusement mesurés, d'un système strict de jetons de couleur sémantiques et d'une arborescence visuelle performante sur **.NET 10**.

Le dépôt contient trois projets produit (plus les projets de test sous `tests/` et le package de modèle sous `templates/`) :
- **`Crystal.UI`** — la bibliothèque principale : thèmes, jetons, extensions de balisage, propriétés `*Assist` et contrôles (`net10.0-windows`).
- **`Crystal.UI.Demo`** — une application de démonstration interactive (catalogue de composants avec changement en direct du thème et du rayon, et aperçu du code source XAML).
- **`samples/CrystalClashRevitDemo`** — un exemple des fenêtres d'un plugin Revit de détection de collisions sur Crystal.UI (captures dans `samples/CrystalClashRevitDemo/screenshots`).

---

## Fonctionnalités clés

- **Esthétique shadcn/ui + motifs Material Design** — contours soignés, surfaces sémantiques (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), micro-animations discrètes et propriétés attachées familières aux développeurs WPF (`*Assist`).
- **Un seul espace de noms XAML** — tous les thèmes, contrôles, extensions de balisage et propriétés `*Assist` sont disponibles via le schéma commun `http://schemas.crystalui.dev/xaml`, sans une pile d'entrées `clr-namespace`.
- **Trois schémas de couleurs intégrés (`Light`, `Dark` et High Contrast)** — les échelles de base (`Crystal.Palette.*`), les palettes étendues (`Crystal.Palette.Display.*`), les pinceaux sémantiques (`Crystal.Brush.*`) et les extensions de balisage réactives `PaletteBrush` / `DisplayPaletteBrush`.
- **Une échelle dynamique de rayon d'arrondi (`BaseRadius`)** — la seule propriété `BaseRadius` de `CrystalTheme` recalcule à la volée toute la géométrie de l'interface (`Sm`..`Xl4` et les alias de composants `Control`, `Card`, `Button`, `Window`).
- **Performance immédiate** — gel des pinceaux (`po:Freeze="True"`), génération automatique de `SolidColorBrush` gelés pour les palettes et mise en cache paresseuse de la géométrie des icônes vectorielles.
- **Icônes vectorielles Lucide (`PackIcon`)** — un jeu d'icônes intégré avec préréglages de taille, l'extension de balisage `{crystal:PackIcon}`, des transformations (`Flip`, `Rotation`, `Spin` accéléré par le matériel) et les fonds sémantiques `PackIconContainer`.
- **Une infrastructure complète de fenêtres (`CrystalWindow`)** — une fenêtre personnalisée avec des emplacements intégrés pour le `Banner` système, la file de notifications `Snackbar`, un `DialogHost` dans la fenêtre et les fenêtres modales `CrystalDialog` / `CrystalErrorDialog`.
- **Conçue pour les plugins Revit** — cible `net10.0-windows` (hôtes Revit 2025.5+ / 2026.5+ / 2027 .NET 10) depuis un seul package, fournit un modèle Revit `dotnet new` et thématise les volets et fenêtres créés à la main (`CrystalTheme` dans `UserControl.Resources` ; les dialogues reçoivent le thème de secours partagé).
- **Contraste élevé et 21 langues dès la sortie de la boîte** — un troisième schéma aux couleurs système qui suit le réglage Windows, et des chaînes d'interface en anglais d'abord avec 20 langues satellites (voir `docs/LOCALIZATION.md`).

Pourquoi un fork ? L'amont 1.0.0 était le noyau de thèmes ; ce fork ajoute les hôtes Revit, le schéma Contraste élevé, la localisation, le modèle et les portes de test ci-dessus. Un bon choix pour le travail sur les plugins Revit, comparé aux kits établis :

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Hôtes Revit (préréglages net10) | yes | — | — | — | — |
| Schémas Light / Dark / Contraste élevé | yes | — | — | — | — |
| 21 langues d'interface | yes | — | — | — | — |
| Modèle de plugin Revit `dotnet new` | yes | — | — | — | — |
| Dépendances du package | aucune | — | — | — | — |

— signifie « ce n'est pas l'objet de ce kit », pas « absent » : chacun excelle dans son domaine.

---

## Démarrage rapide

### 1. Installation du package

Installez le package `BIMSoftwareDev.Crystal.UI` via la CLI .NET ou le Gestionnaire de packages NuGet (le framework cible `net10.0-windows` est choisi automatiquement) :

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **Pas encore sur nuget.org.** Le fork ne peut pas publier tant que son propriétaire n'a pas ajouté la clé
> API NuGet : `dotnet add package BIMSoftwareDev.Crystal.UI` répond « introuvable » aujourd'hui. En attendant,
> prenez `BIMSoftwareDev.Crystal.UI.*.nupkg` dans la [dernière GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> ou construisez le paquet avec `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` et ajoutez-le à un
> flux local (`dotnet nuget add source artifacts --name crystal-local`). Le paquet de modèle
> `BIMSoftwareDev.Crystal.UI.Templates` n'est pas publié non plus — voir la section du modèle dans
> `docs/REVIT-PLUGIN.md`.

### 2. Intégration dans `App.xaml`

Ajoutez le dictionnaire racine `CrystalTheme` — il charge automatiquement les métriques, les ombres, l'échelle de rayon et le thème choisi (`Light`, `Dark` ou High Contrast) et, avec `IncludeControls="True"`, applique les styles de base aux contrôles WPF standards couverts (`DatePicker`, `Calendar` et `RichTextBox` conservent les styles Windows par défaut) :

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

### 3. Utilisation de la fenêtre et des composants

Pour une barre de titre personnalisée et l'infrastructure intégrée des dialogues, des bannières et des notifications, utilisez `CrystalWindow` comme élément racine de la fenêtre :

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

> **Remarque :** assurez-vous que dans le code-behind (`MainWindow.xaml.cs`), la classe de base `Window` est soit retirée de la déclaration `partial class MainWindow`, soit remplacée par `CrystalWindow`.

### 4. Contrôler le thème et le rayon depuis C#

Basculer le schéma de couleurs à l'exécution :

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Modifier dynamiquement le rayon d'arrondi de base (`BaseRadius`) via l'instance `CrystalTheme` connectée :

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

Au besoin, `CrystalTheme` peut être créé par programme en une seule passe (par exemple lors de l'application des paramètres utilisateur avant d'afficher la fenêtre principale) :

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Conseils sur les ressources WPF

- **`DynamicResource` pour les thèmes et les rayons :** lors de la création de vos propres modèles et conteneurs, référencez les pinceaux sémantiques (`Crystal.Brush.*`) et les jetons de rayon (`Crystal.Radius.*`) via `{DynamicResource ...}`. `{StaticResource ...}` fige la valeur au chargement du XAML, et les éléments ne se mettront pas à jour lors d'un appel `ThemeManager.SetTheme(...)` ou d'un changement de `BaseRadius`.
- **Extensions de balisage de palette :** pour se lier directement aux nuances des échelles de couleurs avec réaction automatique au changement de thème, utilisez `{crystal:PaletteBrush ...}` et `{crystal:DisplayPaletteBrush ...}` au lieu de dupliquer à la main les déclencheurs de thème.
- **Inclusion modulaire :** si vous n'avez besoin que des jetons de design et des palettes sans redéfinir les styles implicites des éléments WPF standards, mettez `IncludeControls="False"` sur `CrystalTheme`.

---

## Contenu de la bibliothèque

### Jetons de design
| Catégorie | Description |
| :--- | :--- |
| **Couleurs** | Pinceaux sémantiques `Crystal.Brush.*` (surfaces, accents, statuts `Primary`, `Success`, `Warning`, `Destructive`, `Done`, série `Chart.1`..`Chart.5`), échelles de palette de base et `Display`. |
| **Jetons** | Typographie (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), échelle d'espacement `Crystal.Spacing.*` (`4..32 px`), hauteurs standard des contrôles (`24..36 px`) et échelle dynamique `Crystal.Radius.*`. |

### Composants et conteneurs
| Composant | Rôle |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, les fenêtres modales natives `CrystalDialog` et `CrystalErrorDialog`, l'overlay dans la fenêtre `DialogHost` et la gestion intégrée des bannières/notifications. |
| **DrawerHost** | Panneaux latéraux coulissants pour la navigation et les inspecteurs contextuels au-dessus du contenu. |
| **Actionbar** | Une barre flottante inversée pour les actions groupées et contextuelles, avec compteur de sélection, animation et fermeture par `Esc`. |
| **Banner & Snackbar** | Bandes d'information système (`Subtle`, `Filled`, `Outline` ; `Inline` / `Stacked`) et file des notifications surgissantes. |
| **PackIcon** | Icônes vectorielles Lucide, l'extension de balisage `{crystal:PackIcon}` et le conteneur `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Boutons de diverses variantes et tailles, boutons d'icône et configuration via `ButtonAssist`. |
| **Input** | Champs de saisie, sélecteurs et contrôles texte avec prise en charge des indications, des icônes et des états de validation. |
| **Card / GroupBox / Expander** | Cartes de surface avec contrôle du rayon et de l'ombre (`ElevationAssist`), regroupement et blocs repliables. |
| **Badge & Tag** | Indicateurs compacts, compteurs et étiquettes sémantiques. |
| **DataGrid / ListView / Tab / Menu** | Grilles, listes, onglets, menus contextuels stylisés, `Divider`, `ProgressBar` et un `ScrollViewer` personnalisé. |

---

## Application de démonstration (`Crystal.UI.Demo`)

Le projet **`Crystal.UI.Demo`** sert de documentation vivante et de bac à sable du système de design :
- consultation de chaque variante de style, de chaque schéma de couleurs et de chaque état de chaque contrôle ;
- un bouton inspecteur **`</>`** à côté de chaque exemple (basé sur `ShowMeTheXAML` et `AvalonEdit`) pour voir et copier le balisage XAML prêt à l'emploi ;
- vérification instantanée des composants dans les thèmes **Light / Dark** (bascule en direct dans la fenêtre de démonstration) et avec différents préréglages **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`) ; le schéma **High Contrast** est rendu par les tests golden plutôt que par un commutateur de démo.

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Vitrine : fenêtres du plugin de détection de collisions (`samples/CrystalClashRevitDemo`)

Les fenêtres de démonstration d'un plugin Revit hypothétique **ClashCheck**, assemblées uniquement avec les contrôles et les jetons de la bibliothèque :
recherche de collisions, grille de résultats, fiche d'objet et éditeur de règles dans le thème sombre.
Les sources XAML sont dans `samples/CrystalClashRevitDemo/Windows`, les aperçus HTML dans
`samples/CrystalClashRevitDemo/preview`, la galerie est `samples/CrystalClashRevitDemo/screenshots.html`.

<table>
<tr>
<td><img src="samples/CrystalClashRevitDemo/screenshots/01-search.png" alt="ClashCheck · Clash search" /></td>
<td><img src="samples/CrystalClashRevitDemo/screenshots/02-results.png" alt="ClashCheck · Clash search results (demo data)" /></td>
</tr>
<tr>
<td><img src="samples/CrystalClashRevitDemo/screenshots/03-detail.png" alt="ClashCheck · Clash card" /></td>
<td><img src="samples/CrystalClashRevitDemo/screenshots/04-rules-dark.png" alt="ClashCheck · Clash rules" /></td>
</tr>
</table>

### Composites pour plugins (`Crystal.UI.Demo`)

Des blocs composites prêts à l'emploi issus de l'application de démonstration (sans nouveaux contrôles — seulement `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`) : un navigateur de modèle, un éditeur de règles et une fiche d'objet.
Les aperçus HTML sont dans `docs/preview/composites`.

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

## Structure du dépôt

```text
├── src/Crystal.UI/            # The library: styles, themes, controls (net10.0-windows)
├── src/Crystal.UI.Demo/       # Demo application and interactive component catalogue
├── samples/CrystalClashRevitDemo/ # Sample windows of the clash detection Revit plugin
├── templates/crystal-revit-plugin/ # `dotnet new` template of a Revit plugin (template package BIMSoftwareDev.Crystal.UI.Templates, not yet on nuget.org)
├── tests/Crystal.UI.Tests/    # xUnit tests and visual baselines
├── tests/Crystal.UI.LogicTests/    # plain-net10.0 logic tests (any OS, no WPF)
├── tests/Crystal.UI.TemplateHost/  # template sources compiled without the Revit API
├── tools/                     # contrast, tokens, icons and README scripts
├── docs/                      # guides, audits, screenshots
├── Crystal.UI.slnx            # Solution file (XML Solution format)
└── LICENSE.txt                # License agreement
```

---

## Prérequis et build

### Utiliser le package dans une application
- **OS :** Windows 10 / Windows 11 (ou Windows Server avec prise en charge de Desktop Experience)
- **Framework cible :** `.NET 10.0+` (`net10.0-windows`)
- **Changement de framework cible (2.0.0) :** les assets `net48` et `net8.0-windows` ont été supprimés dans la 2.0.0 ; le package ne fournit qu’un seul asset `net10.0-windows` pour les hôtes Revit 2025.5+ / 2026.5+ / 2027. Les utilisateurs sur des hôtes plus anciens restent sur la lignée 1.x.

### Construire le dépôt depuis les sources
- **IDE :** Visual Studio 2022 (**17.13+** ou **17.10+** avec la prise en charge de `.slnx` activée) ou JetBrains Rider **2024.2+**
- **SDK :** **.NET SDK 10.0.100+** (requis : `global.json` épingle 10.0.100 ; compile net10.0-windows). L’exécution locale des tests net10.0-windows requiert le runtime .NET 10

Cloner et lancer l'application de démonstration depuis la ligne de commande :

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net10.0-windows
```

---

## Licence

Les conditions de distribution et d'utilisation sont données dans [LICENSE.txt](LICENSE.txt).
