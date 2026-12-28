<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Um design system moderno e uma biblioteca de componentes XAML para WPF**  
A expressividade e os padrões práticos do **Material Design**, combinados com a estética de engenharia enxuta do **shadcn/ui**.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#requisitos-e-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#requisitos-e-build)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#requisitos-e-build)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#principais-recursos)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Idioma:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | Português (Brasil) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** Este é um fork de [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> O pacote do fork é `BIMSoftwareDev.Crystal.UI` (NuGet), o repositório é [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> As mudanças do fork estão em [CHANGELOG.md](CHANGELOG.md), as auditorias em [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (rodada 1) e [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (rodada 2), e [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (rodada 4), e [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (rodada 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)(rodada 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)(rodada 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (rodada 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (rodada 9) e [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (rodada 10), as regras de participação em [CONTRIBUTING.md](CONTRIBUTING.md).
> As auditorias continuam em [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) e [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Documentação

- [docs/README.md](docs/README.md) — o índice da documentação: cada guia em docs/ em uma linha.
- [docs/TOKENS.md](docs/TOKENS.md) — o glossário de tokens: cada pincel `Crystal.Brush.*` (Light/Dark em hexadecimal),
  as métricas, as sombras; gerado a partir do tema (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — um estilo de marca sobre o Crystal.UI (uma marca em 6–10 chaves).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — um índice das seções da demo por componente.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — os idiomas da interface (inglês por padrão; russo, alemão, francês, italiano, espanhol, português e português do Brasil, polonês, tcheco, húngaro, holandês, turco, sueco, dinamarquês, norueguês, finlandês, japonês, coreano, chinês simplificado e tradicional como satélites), como trocar o idioma e como adicionar um.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI em um plugin do Revit: DockablePane, tema, operações longas.
- [docs/MIGRATION.md](docs/MIGRATION.md) — migração a partir do `Crystal.UI` 1.0.0 upstream e dos seus próprios estilos (notas 1.1.0 → 1.2.0 em inglês).
- [docs/SEMVER.md](docs/SEMVER.md) — a API pública, o SemVer e a depreciação.
- [docs/RELEASE.md](docs/RELEASE.md) — a lista de verificação do release: versão, tag, o job `pack`, NuGet.
- [docs/PERF.md](docs/PERF.md) — custo de inicialização e de criação de janela: os números do CI, orçamentos, um tema por processo.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — o foco de teclado: os anéis de foco dos controles e como eles são verificados.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — a primeira rodada de auditoria: as descobertas de arquitetura, consumidor, QA, documentação e segurança.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — a segunda rodada de auditoria: o que ficou em aberto depois da primeira.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — a auditoria da rodada 4 por papéis: registro (P0–P3), plano e seu encerramento na 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — a auditoria da rodada 5 por papéis: registro (P0–P3) e plano de continuidade.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — a sexta rodada de auditoria do design system: o registro (P0–P3) de treze papéis e o plano após 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — Auditoria da rodada 8: o registro (P0–P3) por treze papéis e o plano de acompanhamento (fatias 8-A a 8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — Auditoria da rodada 9: média 6,69, 164 achados (P0 0 · P1 8 · P2 54 · P3 102) e o plano de acompanhamento (fatias 9-A a 9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — A auditoria da rodada 10: média 6,85, 133 achados (P0 0 · P1 10 · P2 54 · P3 69) e o plano de acompanhamento (slices 10-A a 10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — A auditoria da rodada 11: média 6,54, 157 achados (P0 1 · P1 11 · P2 55 · P3 90) e o plano de acompanhamento (fatias 11-A a 11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — A auditoria da rodada 12: média 6,77, 155 achados (P0 0 · P1 17 · P2 64 · P3 74) e o plano de acompanhamento (slices 12-A a 12-D, lançadas em 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — A auditoria da rodada 13: média 7,62, 134 achados (P0 0 · P1 6 · P2 32 · P3 96) e o plano de acompanhamento (slices 13-A a 13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — A auditoria da rodada 14: média 7,77, 131 achados (P0 0 · P1 2 · P2 29 · P3 100) e o plano de acompanhamento (slices 14-A a 14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — A auditoria da rodada 15: média 7,15, 140 achados (P0 0 · P1 20 · P2 47 · P3 73) e o plano de acompanhamento (slices 15-A a 15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — A auditoria da rodada 16: média 7,15, 135 achados (P0 0 · P1 19 · P2 55 · P3 61) e o plano de acompanhamento (slices 16-A a 16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — A auditoria da rodada 17: média 7,08, 52 achados (P0 0 · P1 4 · P2 19 · P3 29) e o plano de acompanhamento (slices 17-A a 17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — A auditoria da rodada 18: média 7,23, 69 achados (P0 0 · P1 0 · P2 17 · P3 52) e o plano de acompanhamento (slices 18-A a 18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — A auditoria da rodada 19: média 6,92, 73 achados (P0 0 · P1 6 · P2 27 · P3 40) e o plano de acompanhamento (slices 19-A a 19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — A auditoria da rodada 20: média 7.15, 91 achados (P0 0 · P1 3 · P2 32 · P3 56) e o plano de acompanhamento (slices 20-A a 20-H).

## Sobre o projeto

**Crystal UI (`Crystal XAML ToolKit`)** — um kit de UI universal para construir aplicações WPF modernas, corporativas e de desktop. A biblioteca é construída em torno de tipografia limpa, espaçamentos medidos com cuidado, um sistema rigoroso de tokens de cor semânticos e alta performance da árvore visual tanto no clássico **.NET Framework 4.8** quanto no **.NET 8** e **.NET 10**.

O repositório contém três projetos de produto (mais os projetos de teste em `tests/` e o pacote de modelo em `templates/`):
- **`Crystal.UI`** — a biblioteca principal de temas, tokens, extensões de marcação, propriedades `*Assist` e controles (`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — uma aplicação de demonstração interativa (um catálogo de componentes com troca em tempo real de tema e raio e com visualização do código-fonte XAML).
- **`samples/CrystalClashRevitDemo`** — um exemplo das janelas de um plugin do Revit de detecção de interferências sobre o Crystal.UI (capturas em `samples/CrystalClashRevitDemo/screenshots`).

---

## Principais recursos

- **Estética do shadcn/ui + padrões do Material Design** — contornos caprichados, superfícies semânticas (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), microanimações discretas e propriedades anexadas familiares ao desenvolvedor WPF (`*Assist`).
- **Um único namespace XAML** — todos os temas, controles, extensões de marcação e propriedades `*Assist` estão disponíveis pelo schema comum `http://schemas.crystalui.dev/xaml`, sem uma pilha de `clr-namespace`.
- **Três esquemas de cores integrados (`Light`, `Dark` e High Contrast)** — escalas base (`Crystal.Palette.*`), paletas estendidas (`Crystal.Palette.Display.*`), pincéis semânticos (`Crystal.Brush.*`) e extensões de marcação reativas `PaletteBrush` / `DisplayPaletteBrush`.
- **Uma escala dinâmica de raio de canto (`BaseRadius`)** — a única propriedade `BaseRadius` do `CrystalTheme` recalcula na hora toda a geometria da interface (`Sm`..`Xl4` e os aliases dos componentes `Control`, `Card`, `Button`, `Window`).
- **Performance de fábrica** — congelamento de pincéis (`po:Freeze="True"`), geração automática de `SolidColorBrush` congelados para as paletas e cache preguiçoso da geometria dos ícones vetoriais.
- **Ícones vetoriais Lucide (`PackIcon`)** — um conjunto de ícones embutido com predefinições de tamanho, a extensão de marcação `{crystal:PackIcon}`, transformações (`Flip`, `Rotation`, `Spin` acelerado por hardware) e fundos semânticos `PackIconContainer`.
- **Uma infraestrutura completa de janelas (`CrystalWindow`)** — uma janela personalizada com slots embutidos para o `Banner` do sistema, a fila de notificações `Snackbar`, um `DialogHost` dentro da janela e as janelas modais `CrystalDialog` / `CrystalErrorDialog`.
- **Feita para plugins do Revit** — com um único pacote, tem como alvo `net48` (Revit 2024), `net8.0-windows` (Revit 2025/2026) e `net10.0-windows` (Revit 2027 / hosts .NET 10), entrega um modelo Revit `dotnet new` e aplica o tema a painéis e janelas criados manualmente (`CrystalTheme` em `UserControl.Resources`; as caixas de diálogo recebem o tema de reserva compartilhado).
- **Alto contraste e 21 idiomas prontos para uso** — um terceiro esquema de cores do sistema que segue a configuração do Windows, e strings de interface em inglês primeiro com 20 idiomas satélite (consulte `docs/LOCALIZATION.md`).

Por que um fork? O upstream 1.0.0 era o núcleo de temas; este fork adiciona os hosts do Revit, o esquema de alto contraste, a localização, o modelo e os portões de teste acima. Adequado para o trabalho com plugins do Revit, comparado aos kits estabelecidos:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Hosts do Revit (predefinições net48 + net8 + net10) | yes | — | — | — | — |
| Esquemas Light / Dark / Alto contraste | yes | — | — | — | — |
| 21 idiomas de interface | yes | — | — | — | — |
| Modelo de plugin do Revit `dotnet new` | yes | — | — | — | — |
| Dependências do pacote | nenhuma | — | — | — | — |

— significa "não é o foco desse kit", não "ausente": cada um é excelente no seu próprio escopo.

---

## Início rápido

### 1. Instalação do pacote

Instale o pacote `BIMSoftwareDev.Crystal.UI` pela CLI do .NET ou pelo Gerenciador de Pacotes do NuGet (a estrutura de destino `net48`, `net8.0-windows` ou `net10.0-windows` é escolhida automaticamente):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **Ainda não está no nuget.org.** O fork não consegue publicar até que o dono adicione a chave de API do
> NuGet, então hoje `dotnet add package BIMSoftwareDev.Crystal.UI` responde "não encontrado". Até lá, pegue o
> `BIMSoftwareDev.Crystal.UI.*.nupkg` na [última GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases) ou
> compile o pacote com `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` e adicione-o a um feed local
> (`dotnet nuget add source artifacts --name crystal-local`). O pacote de modelo
> `BIMSoftwareDev.Crystal.UI.Templates` também não está publicado — veja a seção do modelo em
> `docs/REVIT-PLUGIN.md`.

### 2. Integração no `App.xaml`

Inclua o dicionário raiz `CrystalTheme` — ele carrega automaticamente as métricas, as sombras, a escala de raio e o tema escolhido (`Light`, `Dark` ou High Contrast) e, com `IncludeControls="True"`, aplica os estilos base aos controles WPF padrão cobertos (`DatePicker`, `Calendar` e `RichTextBox` mantêm os estilos padrão do Windows):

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

### 3. Uso da janela e dos componentes

Para uma barra de título personalizada e a infraestrutura embutida de diálogos, banners e notificações, use o `CrystalWindow` como elemento raiz da janela:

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

> **Nota:** garanta que no code-behind (`MainWindow.xaml.cs`) a classe base `Window` seja removida da declaração `partial class MainWindow` ou substituída por `CrystalWindow`.

### 4. Controle do tema e do raio pelo C#

Trocar o esquema de cores em tempo de execução:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Alterar dinamicamente o raio de canto base (`BaseRadius`) pela instância de `CrystalTheme` conectada:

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

Se necessário, o `CrystalTheme` pode ser criado por código em uma única passada (por exemplo, ao aplicar configurações do usuário antes de mostrar a janela principal):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Orientações sobre o uso de recursos no WPF

- **`DynamicResource` para temas e raios:** ao criar seus próprios templates e contêineres, referencie os pincéis semânticos (`Crystal.Brush.*`) e os tokens de raio (`Crystal.Radius.*`) por `{DynamicResource ...}`. `{StaticResource ...}` fixa o valor no carregamento do XAML e os elementos não serão atualizados ao chamar `ThemeManager.SetTheme(...)` ou ao alterar `BaseRadius`.
- **Extensões de marcação de paleta:** para se ligar diretamente aos matizes das escalas de cor com reação automática à troca de tema, use `{crystal:PaletteBrush ...}` e `{crystal:DisplayPaletteBrush ...}` em vez de duplicar à mão os gatilhos de tema.
- **Inclusão modular:** se você precisa apenas dos tokens de design e das paletas sem sobrescrever os estilos implícitos dos elementos WPF padrão, defina `IncludeControls="False"` no `CrystalTheme`.

---

## Conteúdo da biblioteca

### Tokens de design
| Categoria | Descrição |
| :--- | :--- |
| **Cores** | Pincéis semânticos `Crystal.Brush.*` (superfícies, acentos, os estados `Primary`, `Success`, `Warning`, `Destructive`, `Done`, a série `Chart.1`..`Chart.5`), as escalas de paleta base e `Display`. |
| **Tokens** | Tipografia (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), a escala de espaçamento `Crystal.Spacing.*` (`4..32 px`), as alturas padrão dos controles (`24..36 px`) e a escala dinâmica `Crystal.Radius.*`. |

### Componentes e contêineres
| Componente | Finalidade |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, as janelas modais nativas `CrystalDialog` e `CrystalErrorDialog`, o overlay dentro da janela `DialogHost` e o gerenciamento embutido de banners/notificações. |
| **DrawerHost** | Painéis laterais deslizantes para navegação e inspetores contextuais sobre o conteúdo. |
| **Actionbar** | Uma barra flutuante invertida para ações em lote e contextuais, com contador de seleção, animação e fechamento com `Esc`. |
| **Banner & Snackbar** | Faixas de informação do sistema (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) e a fila de notificações pop-up. |
| **PackIcon** | Ícones vetoriais Lucide, a extensão de marcação `{crystal:PackIcon}` e o contêiner `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Botões de várias variantes e tamanhos, botões de ícone e configuração por `ButtonAssist`. |
| **Input** | Campos de entrada, seletores e controles de texto com suporte a dicas, ícones e estados de validação. |
| **Card / GroupBox / Expander** | Cartões de superfície com controle de raio e sombra (`ElevationAssist`), agrupamento e blocos recolhíveis. |
| **Badge & Tag** | Indicadores compactos, contadores e etiquetas semânticas. |
| **DataGrid / ListView / Tab / Menu** | Tabelas, listas, abas e menus de contexto estilizados, `Divider`, `ProgressBar` e um `ScrollViewer` próprio. |

---

## Aplicação de demonstração (`Crystal.UI.Demo`)

O projeto **`Crystal.UI.Demo`** serve como documentação viva e sandbox do design system:
- visualização de cada variante de estilo, esquema de cores e estado de cada controle;
- um botão inspetor **`</>`** ao lado de qualquer exemplo (baseado em `ShowMeTheXAML` e `AvalonEdit`) para ver e copiar a marcação XAML pronta;
- verificação instantânea dos componentes nos temas **Light / Dark / High Contrast** e com diferentes predefinições de **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Vitrine: janelas do plugin de detecção de interferências (`samples/CrystalClashRevitDemo`)

As janelas de demonstração de um hipotético plugin do Revit **ClashCheck**, montadas apenas com os controles e tokens da biblioteca:
busca de interferências, grade de resultados, cartão do elemento e editor de regras no tema escuro.
Os fontes XAML estão em `samples/CrystalClashRevitDemo/Windows`, as prévias HTML em
`samples/CrystalClashRevitDemo/preview`, a galeria é `samples/CrystalClashRevitDemo/screenshots.html`.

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

### Composições para plugins (`Crystal.UI.Demo`)

Blocos compostos prontos da aplicação de demonstração (sem novos controles — apenas `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): um navegador de modelo, um editor de regras e um cartão do elemento.
As prévias HTML estão em `docs/preview/composites`.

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

## Estrutura do repositório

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

## Requisitos e build

### Uso do pacote em uma aplicação
- **SO:** Windows 10 / Windows 11 (ou Windows Server com suporte a Desktop Experience)
- **Framework de destino:** `.NET Framework 4.8` ou `.NET 8.0+` (`net8.0-windows`, `net10.0-windows`)

### Compilando o repositório a partir do código-fonte
- **IDE:** Visual Studio 2022 (**17.13+** ou **17.10+** com o suporte a `.slnx` habilitado) ou JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (obrigatório — `global.json` fixa 10.0.100; compila net48/net8.0-windows/net10.0-windows), `.NET Framework 4.8 Developer Pack` (destino net48). Executar os testes net8.0-windows localmente requer o runtime .NET 8

Clonar e executar a aplicação de demonstração pela linha de comando:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## Licença

Os termos de distribuição e uso estão indicados em [LICENSE.txt](LICENSE.txt).
