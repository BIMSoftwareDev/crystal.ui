<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**面向 WPF 的现代设计系统与 XAML 组件库**  
兼具 **Material Design** 的表现力与便捷模式，以及 **shadcn/ui** 简洁的工程美学。

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#环境要求与构建)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#环境要求与构建)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#环境要求与构建)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#主要特性)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**语言：** [English](README.md) | [Russian](README.ru.md) | 中文（简体） | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork。** 本仓库是 [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) 的 fork。
> fork 的包为 `BIMSoftwareDev.Crystal.UI`（NuGet），仓库为 [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui)。
> fork 的改动记录在 [CHANGELOG.md](CHANGELOG.md)，审计见 [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md)（第 1 轮）和 [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md)（第 2 轮）和 [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md)（第 4 轮）和 [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md)（第 5 轮）和[docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)（第 6 轮）和[docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)（第 7 轮），[docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md)（第 8 轮），[docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md)（第 9 轮）和[docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md)（第 10 轮），参与规则见 [CONTRIBUTING.md](CONTRIBUTING.md)。
> 审计继续，见 [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md)(round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md)(round 12), [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md)(round 13).

## 文档

- [docs/README.md](docs/README.md) — 文档索引：docs/ 中每份指南一句话说明。
- [docs/TOKENS.md](docs/TOKENS.md) — 令牌术语表：每个 `Crystal.Brush.*` 画刷（Light/Dark 的十六进制值）、
  度量、阴影；由主题自动生成（`tools/gen_tokens_doc.py`）。
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — 在 Crystal.UI 之上定制品牌风格（6–10 个键即可定义品牌）。
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — 按组件索引的演示章节。
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — 界面语言（默认英文；俄语、德语、法语、意大利语、西班牙语、葡萄牙语及巴西葡萄牙语、波兰语、捷克语、匈牙利语、荷兰语、土耳其语、瑞典语、丹麦语、挪威语、芬兰语、日语、韩语、简体中文和繁体中文为附属资源），如何切换语言以及如何添加语言。
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — 在 Revit 插件中使用 Crystal.UI：DockablePane、主题、长时间运行的操作。
- [docs/MIGRATION.md](docs/MIGRATION.md) — 从上游 `Crystal.UI` 1.0.0 及自有样式迁移（1.1.0 → 1.2.0 的说明为英文）。
- [docs/SEMVER.md](docs/SEMVER.md) — 公共 API、SemVer 与弃用策略。
- [docs/RELEASE.md](docs/RELEASE.md) — 发布清单：版本、标签、`pack` 作业、NuGet。
- [docs/PERF.md](docs/PERF.md) — 启动与窗口创建开销：CI 实测数字、预算、每个进程一个主题。
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — 键盘焦点：控件的焦点环及其验证方式。
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — 第一轮审计：架构、使用方、QA、文档与安全方面的发现。
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — 第二轮审计：第一轮之后仍未解决的问题。
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — 第 4 轮分角色审计：发现清单（P0–P3）、计划及其在 1.2.0 中的收尾。
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — 第 5 轮分角色审计：发现清单（P0–P3）与后续计划。
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — 第六轮设计系统审计：十三个角色的发现登记（P0–P3）与 1.3.2 之后的计划。
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — 第 8 轮审计：按十三个角色划分的登记表（P0–P3）与后续计划（切片 8-A 至 8-D）。
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — 第 9 轮审计：平均分 6.69，共 164 项发现（P0 0 · P1 8 · P2 54 · P3 102），后续计划为切片 9-A 至 9-D。
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — 第 10 轮审计：平均 6.85，133 个问题（P0 0 · P1 10 · P2 54 · P3 69）及后续计划（slices 10-A 至 10-D）。
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — 第11轮审计：平均6.54，157项发现（P0 1 · P1 11 · P2 55 · P3 90）及后续计划（切片11-A至11-D）。
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — 第 12 轮审计：平均 6.77，155 项发现（P0 0 · P1 17 · P2 64 · P3 74）及后续计划（切片 12-A 至 12-D，已随 1.20.0–1.22.0 发布）。
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — 第 13 轮审计：平均 7.62，134 项发现（P0 0 · P1 6 · P2 32 · P3 96）及后续计划（切片 13-A 至 13-D）。
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — 第 14 轮审计：平均 7.77，131 项发现（P0 0 · P1 2 · P2 29 · P3 100）及后续计划（切片 14-A 至 14-D）。
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — 第 15 轮审计：平均 7.15，140 项发现（P0 0 · P1 20 · P2 47 · P3 73）及后续计划（切片 15-A 至 15-D）。
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — 第 16 轮审计：平均 7.15，135 项发现（P0 0 · P1 19 · P2 55 · P3 61）及后续计划（切片 16-A 至 16-D）。
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — 第 17 轮审计：平均 7.08，52 项发现（P0 0 · P1 4 · P2 19 · P3 29）及后续计划（切片 17-A 至 17-D）。
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — 第 18 轮审计：平均 7.23，69 项发现（P0 0 · P1 0 · P2 17 · P3 52）及后续计划（切片 18-A 至 18-D）。
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — 第 19 轮审计：平均 6.92，73 项发现（P0 0 · P1 6 · P2 27 · P3 40）及后续计划（切片 19-A 至 19-D）。
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — 第20轮审计：平均 7.15，91 项发现（P0 0 · P1 3 · P2 32 · P3 56）及后续计划（切片 20-A 至 20-H）。

## 项目简介

**Crystal UI（`Crystal XAML ToolKit`）** — 用于构建现代企业与桌面 WPF 应用的通用 UI 套件。该库围绕清晰的排版、精细的间距、严格的语义颜色令牌体系，以及在经典 **.NET Framework 4.8** 和 **.NET 8** 和 **.NET 10** 上都保持高性能的视觉树而设计。

仓库包含三个产品项目（另外还有 `tests/` 下的测试项目和 `templates/` 下的模板包）：
- **`Crystal.UI`** — 主题、令牌、标记扩展、`*Assist` 附加属性与控件的主库（`net48`；`net8.0-windows`；`net10.0-windows`）。
- **`Crystal.UI.Demo`** — 交互式演示应用（带实时主题与圆角切换、XAML 源码查看的组件目录）。
- **`samples/CrystalClashRevitDemo`** — 基于 Crystal.UI 的 Revit 碰撞检测插件窗口示例（截图位于 `samples/CrystalClashRevitDemo/screenshots`）。

---

## 主要特性

- **shadcn/ui 美学 + Material Design 模式** — 整洁的描边、语义化表面（`Background`、`Inset`、`Card`、`Popover`、`Header`、`Actionbar`）、不打扰的微动画，以及 WPF 开发者熟悉的附加属性（`*Assist`）。
- **单一 XAML 命名空间** — 所有主题、控件、标记扩展与 `*Assist` 属性都通过共享架构 `http://schemas.crystalui.dev/xaml` 提供，无需一堆 `clr-namespace`。
- **三种内置颜色方案（`Light`、`Dark` 与 High Contrast）** — 基础色阶（`Crystal.Palette.*`）、扩展调色板（`Crystal.Palette.Display.*`）、语义画刷（`Crystal.Brush.*`）以及响应式标记扩展 `PaletteBrush` / `DisplayPaletteBrush`。
- **动态圆角半径刻度（`BaseRadius`）** — `CrystalTheme` 上的单个 `BaseRadius` 属性即可实时重算整个界面几何（`Sm`..`Xl4` 及组件别名 `Control`、`Card`、`Button`、`Window`）。
- **开箱即用的性能** — 画刷冻结（`po:Freeze="True"`）、自动生成冻结的调色板 `SolidColorBrush`，以及矢量图标几何的延迟缓存。
- **Lucide 矢量图标（`PackIcon`）** — 内置图标集，带尺寸预设、`{crystal:PackIcon}` 标记扩展、变换（`Flip`、`Rotation`、硬件加速的 `Spin`）以及语义化底色容器 `PackIconContainer`。
- **完整的窗口基础设施（`CrystalWindow`）** — 自定义窗口，内置系统 `Banner`、`Snackbar` 通知队列、窗口内 `DialogHost` 以及模态窗口 `CrystalDialog` / `CrystalErrorDialog` 的插槽。
- **为 Revit 插件而建** — 一个包涵盖 `net48`（Revit 2024）、`net8.0-windows`（Revit 2025/2026）和 `net10.0-windows`（Revit 2027 / .NET 10 宿主），附带 `dotnet new` Revit 模板，并为手工创建的窗格和窗口应用主题（`UserControl.Resources` 中的 `CrystalTheme`；对话框使用共享的后备主题）。
- **开箱即用的高对比度和 21 种语言** — 第三种遵循 Windows 设置的系统颜色方案，以及以英语为首、含 20 种卫星语言的界面字符串（见 `docs/LOCALIZATION.md`）。

为何 fork？上游 1.0.0 是主题核心；此 fork 增加了 Revit 宿主、高对比度方案、本地化、模板和上述测试关卡。与成熟的工具包相比，它适合 Revit 插件开发：

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Revit 宿主（net48 + net8 + net10 预设） | yes | — | — | — | — |
| Light / Dark / 高对比度方案 | yes | — | — | — | — |
| 21 种界面语言 | yes | — | — | — | — |
| `dotnet new` Revit 插件模板 | yes | — | — | — | — |
| 包依赖 | 无 | — | — | — | — |

— 表示“不是该工具包的重点”，而不是“缺失”：它们各自在其领域都很出色。

---

## 快速开始

### 1. 安装 NuGet 包

通过 .NET CLI 或 NuGet 包管理器安装 `BIMSoftwareDev.Crystal.UI` 包（目标框架 `net48`、`net8.0-windows` 或 `net10.0-windows` 会自动选择）:

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **尚未发布到 nuget.org。** 在仓库所有者加入 NuGet API 密钥之前，这个 fork 无法发布，因此目前
> `dotnet add package BIMSoftwareDev.Crystal.UI` 会返回“找不到”。在此之前，请从[最新的 GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> 获取 `BIMSoftwareDev.Crystal.UI.*.nupkg`，或用 `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` 构建包并添加到本地源
> （`dotnet nuget add source artifacts --name crystal-local`）。模板包 `BIMSoftwareDev.Crystal.UI.Templates`
> 同样尚未发布 —— 见 `docs/REVIT-PLUGIN.md` 的模板一节。

### 2. 在 `App.xaml` 中配置

引入根字典 `CrystalTheme` — 它会自动加载度量、阴影、圆角刻度和所选主题（`Light`、`Dark` 或 High Contrast），并在 `IncludeControls="True"` 时把基础样式应用到所有原生 WPF 控件（`DatePicker`、`Calendar` 和 `RichTextBox` 保留 Windows 默认样式。）：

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

### 3. 使用窗口和组件

如需自定义标题栏以及内置的对话框、横幅与通知基础设施，请将 `CrystalWindow` 作为窗口的根元素：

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

> **注意：** 请确保在代码隐藏（`MainWindow.xaml.cs`）中，`partial class MainWindow` 声明里的 `Window` 基类已被移除，或替换为 `CrystalWindow`。

### 4. 在 C# 中控制主题和圆角半径

运行时切换配色方案：

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

通过已加载的 `CrystalTheme` 实例动态修改基础圆角半径（`BaseRadius`）：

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

如有需要，可以一次性以编程方式创建 `CrystalTheme`（例如在显示主窗口之前应用用户设置）：

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## WPF 资源使用指南

- **主题与半径请用 `DynamicResource`：** 创建自己的模板和容器时，通过 `{DynamicResource ...}` 引用语义画刷（`Crystal.Brush.*`）和半径令牌（`Crystal.Radius.*`）。`{StaticResource ...}` 会在 XAML 加载时固化取值，调用 `ThemeManager.SetTheme(...)` 或修改 `BaseRadius` 时元素不会更新。
- **调色板标记扩展：** 如需直接绑定到色阶的具体色片并自动响应主题切换，请使用 `{crystal:PaletteBrush ...}` 和 `{crystal:DisplayPaletteBrush ...}`，而不要手工复制主题触发器。
- **按需引入：** 如果只需要设计令牌与调色板、不需要覆盖原生 WPF 元素的隐式样式，可将 `CrystalTheme` 的 `IncludeControls` 设为 `"False"`。

---

## 库内容

### 设计令牌
| 类别 | 说明 |
| :--- | :--- |
| **颜色** | 语义画刷 `Crystal.Brush.*`（表面、强调色、状态 `Primary`、`Success`、`Warning`、`Destructive`、`Done`，以及 `Chart.1`..`Chart.5` 系列），基础色阶与 `Display` 调色板。 |
| **令牌** | 字体排版（`Crystal.FontSize.Heading`、`Title`、`Body`、`Caption`）、间距刻度 `Crystal.Spacing.*`（`4..32 px`）、标准控件高度（`24..36 px`）以及动态 `Crystal.Radius.*` 刻度。 |

### 组件与容器
| 组件 | 用途 |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`、原生模态窗口 `CrystalDialog` 与 `CrystalErrorDialog`、窗口内遮罩层 `DialogHost` 以及内置的横幅/通知管理。 |
| **DrawerHost** | 用于导航和上下文检查器的滑出式侧边面板，覆盖在内容之上。 |
| **Actionbar** | 悬浮的反色操作条，用于批量与上下文操作，带选中计数、动画，按 `Esc` 关闭。 |
| **Banner & Snackbar** | 系统信息条（`Subtle`、`Filled`、`Outline`；`Inline` / `Stacked`）与弹出通知队列。 |
| **PackIcon** | Lucide 矢量图标、`{crystal:PackIcon}` 标记扩展以及 `PackIconContainer` 容器（`Outline`、`Subtle`、`Soft`、`Filled`、`Ghost`）。 |
| **Button** | 多种变体与尺寸的按钮、图标按钮，以及通过 `ButtonAssist` 进行配置。 |
| **Input** | 输入框、选择器与文本控件，支持提示、图标和校验状态。 |
| **Card / GroupBox / Expander** | 可控制圆角与阴影的表面卡片（`ElevationAssist`）、分组与可折叠区块。 |
| **Badge & Tag** | 紧凑指示器、计数器和语义标签。 |
| **DataGrid / ListView / Tab / Menu** | 已样式化的表格、列表、选项卡、上下文菜单、`Divider`、`ProgressBar` 以及自定义 `ScrollViewer`。 |

---

## 演示应用（`Crystal.UI.Demo`）

**`Crystal.UI.Demo`** 项目是设计系统的活文档与沙箱：
- 查看每个控件的所有样式变体、配色方案与状态；
- 任意示例旁的检查器按钮 **`</>`**（基于 `ShowMeTheXAML` 与 `AvalonEdit`），用于查看和复制现成的 XAML 标记；
- 在 **Light / Dark / High Contrast** 主题及不同的 **BaseRadius** 预设（`0 Sharp`、`4 Compact`、`6 Default`、`10 Rounded`）下即时检查组件。

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## 展示：碰撞检测插件窗口（`samples/CrystalClashRevitDemo`）

一个假想的 Revit 插件 **ClashCheck** 的演示窗口，完全由本库的控件与令牌组成：
碰撞搜索、结果表格、构件卡片和规则编辑器（深色主题）。
XAML 源码位于 `samples/CrystalClashRevitDemo/Windows`，HTML 预览位于
`samples/CrystalClashRevitDemo/preview`，图库为 `samples/CrystalClashRevitDemo/screenshots.html`。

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

### 插件复合组件（`Crystal.UI.Demo`）

演示应用中的现成复合区块（没有新增控件 — 仅用 `Card`、`Tag`、`Badge`、`TreeView`、`ListView`、`CheckBox`、`Button`）：
模型浏览器、规则编辑器和构件卡片。
HTML 预览位于 `docs/preview/composites`。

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

## 仓库结构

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

## 环境要求与构建

### 在应用中使用该包
- **操作系统：** Windows 10 / Windows 11（或支持 Desktop Experience 的 Windows Server）
- **目标框架：** `.NET Framework 4.8` 或 `.NET 8.0+`（`net8.0-windows`, `net10.0-windows`）

### 从源码构建仓库
- **IDE：** Visual Studio 2022（**17.13+**，或启用 `.slnx` 支持的 **17.10+**）或 JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+**（必需 — `global.json` 固定为 10.0.100；构建 net48/net8.0-windows/net10.0-windows），`.NET Framework 4.8 Developer Pack`（net48 目标）。在本地运行 net8.0-windows 测试需要 .NET 8 运行时

从命令行克隆并运行演示应用：

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## 许可证

分发与使用条款见 [LICENSE.txt](LICENSE.txt)。
