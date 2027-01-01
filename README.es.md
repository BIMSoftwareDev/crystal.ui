<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Un sistema de diseño moderno y una biblioteca de componentes XAML para WPF**  
La expresividad y los patrones prácticos de **Material Design**, combinados con la estética sobria de ingeniería de **shadcn/ui**.

Dirigido a .NET 10 (`net10.0-windows`) — para las API de Revit 2025.5+ / 2026.5+ / 2027 y aplicaciones de escritorio .NET 10 sencillas.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#requisitos-y-compilación)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#características-principales)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Idioma:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | Español | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** Este repositorio es un fork de [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> El paquete del fork es `BIMSoftwareDev.Crystal.UI` (NuGet), el repositorio es [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Los cambios del fork están en [CHANGELOG.md](CHANGELOG.md), las auditorías en [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (ronda 1) y [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (ronda 2), y [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (ronda 4), [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (ronda 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md) (ronda 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) (ronda 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (ronda 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (ronda 9) y [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (ronda 10), las reglas de participación en [CONTRIBUTING.md](CONTRIBUTING.md).
> Las auditorías continúan en [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) y [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Documentación

- [docs/README.md](docs/README.md) — el índice de la documentación: cada guía de docs/ en una línea.
- [docs/TOKENS.md](docs/TOKENS.md) — el glosario de tokens: cada pincel `Crystal.Brush.*` (Light/Dark en hexadecimal),
  las métricas, las sombras; generado a partir del tema (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — un estilo de marca sobre Crystal.UI (una marca en 6–10 claves).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — un índice de las secciones de la demo por componente.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — los idiomas de la interfaz (inglés por defecto; ruso, alemán, francés, italiano, español, portugués y portugués de Brasil, polaco, checo, húngaro, neerlandés, turco, sueco, danés, noruego, finés, japonés, coreano, chino simplificado y tradicional como satélites), cómo cambiar el idioma y cómo añadir uno.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI en un plugin de Revit: DockablePane, tema, operaciones largas.
- [docs/MIGRATION.md](docs/MIGRATION.md) — migrar desde el `Crystal.UI` 1.0.0 upstream y desde tus propios estilos (notas 1.1.0 → 1.2.0 en inglés).
- [docs/SEMVER.md](docs/SEMVER.md) — la API pública, SemVer y la obsolescencia.
- [docs/RELEASE.md](docs/RELEASE.md) — la lista de comprobación de la release: versión, etiqueta, el job `pack`, NuGet.
- [docs/PERF.md](docs/PERF.md) — coste del arranque y de crear una ventana: las cifras de CI, presupuestos, un tema por proceso.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — el foco de teclado: los anillos de foco de los controles y cómo se verifican.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — la primera ronda de auditoría: los hallazgos de arquitectura, consumidor, QA, documentación y seguridad.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — la segunda ronda de auditoría: lo que seguía abierto tras la primera.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — la auditoría de la ronda 4 por roles: registro (P0–P3), plan y su cierre en 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — la auditoría de la ronda 5 por roles: registro (P0–P3) y plan de seguimiento.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — la sexta ronda de auditoría del sistema de diseño: el registro (P0–P3) de trece roles y el plan tras 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — La auditoría de la ronda 8: el registro (P0–P3) por trece roles y el plan de seguimiento (bloques 8-A a 8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — La auditoría de la ronda 9: media 6,69, 164 hallazgos (P0 0 · P1 8 · P2 54 · P3 102) y el plan de seguimiento (bloques 9-A a 9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — La auditoría de la ronda 10: media 6,85, 133 hallazgos (P0 0 · P1 10 · P2 54 · P3 69) y el plan de seguimiento (slices 10-A a 10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — La auditoría de la ronda 11: media 6,54, 157 hallazgos (P0 1 · P1 11 · P2 55 · P3 90) y el plan de seguimiento (slices 11-A a 11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — La auditoría de la ronda 12: media 6,77, 155 hallazgos (P0 0 · P1 17 · P2 64 · P3 74) y el plan de seguimiento (slices 12-A a 12-D, publicadas en 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — La auditoría de la ronda 13: media 7,62, 134 hallazgos (P0 0 · P1 6 · P2 32 · P3 96) y el plan de seguimiento (slices 13-A a 13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — La auditoría de la ronda 14: promedio 7,77, 131 hallazgos (P0 0 · P1 2 · P2 29 · P3 100) y el plan de seguimiento (slices 14-A a 14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — La auditoría de la ronda 15: promedio 7,15, 140 hallazgos (P0 0 · P1 20 · P2 47 · P3 73) y el plan de seguimiento (slices 15-A a 15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — La auditoría de la ronda 16: promedio 7,15, 135 hallazgos (P0 0 · P1 19 · P2 55 · P3 61) y el plan de seguimiento (slices 16-A a 16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — La auditoría de la ronda 17: promedio 7,08, 52 hallazgos (P0 0 · P1 4 · P2 19 · P3 29) y el plan de seguimiento (slices 17-A a 17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — La auditoría de la ronda 18: promedio 7,23, 69 hallazgos (P0 0 · P1 0 · P2 17 · P3 52) y el plan de seguimiento (slices 18-A a 18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — La auditoría de la ronda 19: promedio 6,92, 73 hallazgos (P0 0 · P1 6 · P2 27 · P3 40) y el plan de seguimiento (slices 19-A a 19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — La auditoría de la ronda 20: media 7.15, 91 hallazgos (P0 0 · P1 3 · P2 32 · P3 56) y el plan de seguimiento (slices 20-A a 20-H).

## Acerca del proyecto

**Crystal UI (`Crystal XAML ToolKit`)** — un kit de UI universal para construir aplicaciones WPF modernas, corporativas y de escritorio. La biblioteca se basa en una tipografía limpia, unos espaciados medidos con precisión, un sistema estricto de tokens de color semánticos y un alto rendimiento del árbol visual en **.NET 10**.

El repositorio contiene tres proyectos de producto (más los proyectos de prueba en `tests/` y el paquete de plantilla en `templates/`):
- **`Crystal.UI`** — la biblioteca principal de temas, tokens, extensiones de marcado, propiedades `*Assist` y controles (`net10.0-windows`).
- **`Crystal.UI.Demo`** — una aplicación de demostración interactiva (un catálogo de componentes con cambio en vivo de tema y radio y con vista del código XAML fuente).
- **`samples/CrystalClashRevitDemo`** — un ejemplo de las ventanas de un plugin de Revit para la detección de colisiones construido sobre Crystal.UI (capturas en `samples/CrystalClashRevitDemo/screenshots`).

---

## Características principales

- **Estética shadcn/ui + patrones de Material Design** — contornos cuidados, superficies semánticas (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), microanimaciones discretas y propiedades adjuntas familiares para el desarrollador de WPF (`*Assist`).
- **Un único espacio de nombres XAML** — todos los temas, controles, extensiones de marcado y propiedades `*Assist` están disponibles mediante el esquema común `http://schemas.crystalui.dev/xaml`, sin un montón de entradas `clr-namespace`.
- **Tres esquemas de color integrados (`Light`, `Dark` y High Contrast)** — escalas base (`Crystal.Palette.*`), paletas extendidas (`Crystal.Palette.Display.*`), pinceles semánticos (`Crystal.Brush.*`) y extensiones de marcado reactivas `PaletteBrush` / `DisplayPaletteBrush`.
- **Una escala dinámica de radio de esquina (`BaseRadius`)** — la única propiedad `BaseRadius` de `CrystalTheme` recalcula al vuelo toda la geometría de la interfaz (`Sm`..`Xl4` y los alias de componentes `Control`, `Card`, `Button`, `Window`).
- **Rendimiento de serie** — congelación de pinceles (`po:Freeze="True"`), generación automática de objetos `SolidColorBrush` congelados para las paletas y caché diferida de la geometría de los iconos vectoriales.
- **Iconos vectoriales Lucide (`PackIcon`)** — un conjunto de iconos integrado con preajustes de tamaño, la extensión de marcado `{crystal:PackIcon}`, transformaciones (`Flip`, `Rotation`, `Spin` con aceleración por hardware) y fondos semánticos `PackIconContainer`.
- **Una infraestructura completa de ventanas (`CrystalWindow`)** — una ventana propia con ranuras integradas para el `Banner` del sistema, la cola de notificaciones `Snackbar`, un `DialogHost` dentro de la ventana y las ventanas modales `CrystalDialog` / `CrystalErrorDialog`.
- **Pensada para plugins de Revit** — apunta con un solo paquete a `net10.0-windows` (hosts Revit 2025.5+ / 2026.5+ / 2027 en .NET 10), incluye una plantilla de Revit para `dotnet new` y aplica el tema a paneles y ventanas creados a mano (`CrystalTheme` en `UserControl.Resources`; los diálogos reciben el tema de reserva compartido).
- **Alto contraste y 21 idiomas desde el primer momento** — un tercer esquema de colores del sistema que sigue el ajuste de Windows, y cadenas de interfaz en inglés primero con 20 idiomas satélite (véase `docs/LOCALIZATION.md`).

¿Por qué un fork? El upstream 1.0.0 era el núcleo de temas; este fork añade los hosts de Revit, el esquema de alto contraste, la localización, la plantilla y las puertas de prueba anteriores. Adecuada para trabajar en plugins de Revit, comparada con los toolkits consolidados:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Hosts de Revit (ajustes predefinidos net10) | yes | — | — | — | — |
| Esquemas Light / Dark / Alto contraste | yes | — | — | — | — |
| 21 idiomas de interfaz | yes | — | — | — | — |
| Plantilla de plugin de Revit `dotnet new` | yes | — | — | — | — |
| Dependencias del paquete | ninguna | — | — | — | — |

— significa «no es el enfoque de ese toolkit», no «falta»: cada uno es excelente en su ámbito.

---

## Inicio rápido

### 1. Instalación del paquete

Instala el paquete `BIMSoftwareDev.Crystal.UI` mediante la CLI de .NET o el Administrador de paquetes NuGet (el framework de destino `net10.0-windows` se selecciona automáticamente):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **Todavía no está en nuget.org.** El fork no puede publicar hasta que su propietario añada la clave de API
> de NuGet, así que hoy `dotnet add package BIMSoftwareDev.Crystal.UI` responde «no encontrado». Mientras
> tanto, toma `BIMSoftwareDev.Crystal.UI.*.nupkg` de la [última GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> o compila el paquete con `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` y añádelo a un feed
> local (`dotnet nuget add source artifacts --name crystal-local`). El paquete de plantilla
> `BIMSoftwareDev.Crystal.UI.Templates` tampoco está publicado — véase la sección de la plantilla en
> `docs/REVIT-PLUGIN.md`.

### 2. Integración en `App.xaml`

Incluya el diccionario raíz `CrystalTheme` — carga automáticamente las métricas, las sombras, la escala de radio y el tema elegido (`Light`, `Dark` o High Contrast) y, con `IncludeControls="True"`, aplica los estilos base a los controles estándar de WPF cubiertos (`DatePicker`, `Calendar` y `RichTextBox` conservan los estilos predeterminados de Windows):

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

### 3. Uso de la ventana y los componentes

Para una barra de título personalizada y la infraestructura integrada de diálogos, banners y notificaciones, use `CrystalWindow` como elemento raíz de la ventana:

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

> **Nota:** asegúrate de que en el code-behind (`MainWindow.xaml.cs`) la clase base `Window` se elimine de la declaración `partial class MainWindow` o se reemplace por `CrystalWindow`.

### 4. Controlar el tema y el radio desde C#

Cambiar el esquema de color en tiempo de ejecución:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Cambiar dinámicamente el radio de esquina base (`BaseRadius`) mediante la instancia `CrystalTheme` conectada:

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

Si es necesario, `CrystalTheme` puede crearse mediante código en una sola pasada (por ejemplo, al aplicar la configuración del usuario antes de mostrar la ventana principal):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Consejos para trabajar con recursos en WPF

- **`DynamicResource` para temas y radios:** al crear tus propias plantillas y contenedores, referencia los pinceles semánticos (`Crystal.Brush.*`) y los tokens de radio (`Crystal.Radius.*`) mediante `{DynamicResource ...}`. `{StaticResource ...}` fija el valor al cargar el XAML, y los elementos no se actualizarán al llamar a `ThemeManager.SetTheme(...)` o al cambiar `BaseRadius`.
- **Extensiones de marcado de paleta:** para enlazarte directamente a los matices de las escalas de color con reacción automática al cambio de tema, usa `{crystal:PaletteBrush ...}` y `{crystal:DisplayPaletteBrush ...}` en lugar de duplicar a mano los disparadores de tema.
- **Inclusión modular:** si solo necesitas los tokens de diseño y las paletas sin redefinir los estilos implícitos de los elementos estándar de WPF, establece `IncludeControls="False"` en `CrystalTheme`.

---

## Contenido de la biblioteca

### Tokens de diseño
| Categoría | Descripción |
| :--- | :--- |
| **Colores** | Pinceles semánticos `Crystal.Brush.*` (superficies, acentos, los estados `Primary`, `Success`, `Warning`, `Destructive`, `Done`, la serie `Chart.1`..`Chart.5`), las escalas de paleta base y `Display`. |
| **Tokens** | Tipografía (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), la escala de espaciado `Crystal.Spacing.*` (`4..32 px`), las alturas estándar de los controles (`24..36 px`) y la escala dinámica `Crystal.Radius.*`. |

### Componentes y contenedores
| Componente | Propósito |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, las ventanas modales nativas `CrystalDialog` y `CrystalErrorDialog`, el overlay dentro de la ventana `DialogHost` y la gestión integrada de banners/notificaciones. |
| **DrawerHost** | Paneles laterales deslizantes para la navegación y los inspectores contextuales sobre el contenido. |
| **Actionbar** | Una barra flotante invertida para acciones por lotes y contextuales, con contador de selección, animación y cierre con `Esc`. |
| **Banner & Snackbar** | Franjas de información del sistema (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) y la cola de notificaciones emergentes. |
| **PackIcon** | Iconos vectoriales Lucide, la extensión de marcado `{crystal:PackIcon}` y el contenedor `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Botones de diversas variantes y tamaños, botones de icono y configuración mediante `ButtonAssist`. |
| **Input** | Campos de entrada, selectores y controles de texto con soporte para sugerencias, iconos y estados de validación. |
| **Card / GroupBox / Expander** | Tarjetas de superficie con control de radio y sombra (`ElevationAssist`), agrupación y bloques plegables. |
| **Badge & Tag** | Indicadores compactos, contadores y etiquetas semánticas. |
| **DataGrid / ListView / Tab / Menu** | Tablas, listas, pestañas, menús contextuales estilizados, `Divider`, `ProgressBar` y un `ScrollViewer` propio. |

---

## Aplicación de demostración (`Crystal.UI.Demo`)

El proyecto **`Crystal.UI.Demo`** sirve como documentación viva y sandbox del sistema de diseño:
- visualización de cada variante de estilo, esquema de color y estado de cada control;
- un botón inspector **`</>`** junto a cualquier ejemplo (basado en `ShowMeTheXAML` y `AvalonEdit`) para ver y copiar el marcado XAML listo para usar;
- comprobación instantánea de los componentes en los temas **Light / Dark** (cambio en vivo en la ventana de demostración) y con distintos preajustes de **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`); el esquema **High Contrast** lo renderizan las pruebas golden, no un conmutador de la demostración.

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Vitrina: ventanas del plugin de detección de colisiones (`samples/CrystalClashRevitDemo`)

Las ventanas de demostración de un plugin de Revit hipotético **ClashCheck**, ensambladas solo con los controles y tokens de la biblioteca:
búsqueda de colisiones, tabla de resultados, ficha del elemento y editor de reglas en el tema oscuro.
Las fuentes XAML están en `samples/CrystalClashRevitDemo/Windows`, las vistas HTML en
`samples/CrystalClashRevitDemo/preview`, la galería es `samples/CrystalClashRevitDemo/screenshots.html`.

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

### Composites para plugins (`Crystal.UI.Demo`)

Bloques compuestos listos para usar de la aplicación de demostración (sin nuevos controles — solo `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): un navegador de modelo, un editor de reglas y una ficha de elemento.
Las vistas HTML están en `docs/preview/composites`.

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

## Estructura del repositorio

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

## Requisitos y compilación

### Uso del paquete en una aplicación
- **SO:** Windows 10 / Windows 11 (o Windows Server con soporte de Desktop Experience)
- **Framework de destino:** `.NET 10.0+` (`net10.0-windows`)
- **Cambio de framework de destino (2.0.0):** los assets `net48` y `net8.0-windows` se eliminaron en 2.0.0; el paquete incluye un único asset `net10.0-windows` para hosts Revit 2025.5+ / 2026.5+ / 2027. Los consumidores en hosts anteriores permanecen en la línea 1.x.

### Compilar el repositorio desde el código fuente
- **IDE:** Visual Studio 2022 (**17.13+** o **17.10+** con el soporte de `.slnx` activado) o JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (obligatorio: `global.json` fija 10.0.100; compila net10.0-windows). Para ejecutar las pruebas net10.0-windows en local se necesita el runtime de .NET 10

Clonar y ejecutar la aplicación de demostración desde la línea de comandos:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net10.0-windows
```

---

## Licencia

Las condiciones de distribución y uso se indican en [LICENSE.txt](LICENSE.txt).
