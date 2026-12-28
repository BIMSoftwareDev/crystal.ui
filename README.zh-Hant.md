<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**適用於 WPF 的現代設計系統與 XAML 元件庫**  
結合 **Material Design** 的表現力與便利模式，以及 **shadcn/ui** 簡潔的工程美學。

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#環境需求與建置)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#環境需求與建置)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#環境需求與建置)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#主要功能)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**語言：** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | 中文（繁體）

---

> **Fork。** 本儲存庫是 [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) 的 fork。
> fork 的套件為 `BIMSoftwareDev.Crystal.UI`（NuGet），儲存庫為 [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui)。
> fork 的變更記錄在 [CHANGELOG.md](CHANGELOG.md)，稽核見 [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md)（第 1 輪）與 [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md)（第 2 輪）與 [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md)（第 4 輪）與 [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md)（第 5 輪）與[docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)（第 6 輪）與[docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)（第 7 輪），[docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md)（第 8 輪），[docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md)（第 9 輪）與[docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md)（第 10 輪），參與規則見 [CONTRIBUTING.md](CONTRIBUTING.md)。
> 稽核續續，見 [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md)(round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md)(round 12), [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md)(round 13).

## 文件

- [docs/README.md](docs/README.md) — 文件索引：docs/ 中每份指南一行說明。
- [docs/TOKENS.md](docs/TOKENS.md) — 權杖詞彙表：每個 `Crystal.Brush.*` 筆刷（Light/Dark 的十六進位值）、
  度量、陰影；由主題產生（`tools/gen_tokens_doc.py`）。
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — 在 Crystal.UI 之上打造品牌風格（以 6–10 個鍵定義品牌）。
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — 依元件索引的示範章節。
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — 介面語言（預設英文；俄文、德文、法文、義大利文、西班牙文、葡萄牙文與巴西葡萄牙文、波蘭文、捷克文、匈牙利文、荷蘭文、土耳其文、瑞典文、丹麥文、挪威文、芬蘭文、日文、韓文、簡體與繁體中文為附屬資源）、如何切換語言以及如何新增語言。
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — 在 Revit 外掛中使用 Crystal.UI：DockablePane、主題、長時間操作。
- [docs/MIGRATION.md](docs/MIGRATION.md) — 從上游 `Crystal.UI` 1.0.0 與自有樣式遷移（1.1.0 → 1.2.0 的說明為英文）。
- [docs/SEMVER.md](docs/SEMVER.md) — 公開 API、SemVer 與淘汰策略。
- [docs/RELEASE.md](docs/RELEASE.md) — 發佈檢查清單：版本、標籤、`pack` 作業、NuGet。
- [docs/PERF.md](docs/PERF.md) — 啟動與視窗建立成本：CI 實測數字、預算、每個處理程序一個主題。
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — 鍵盤焦點：各控制項的焦點環及其驗證方式。
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — 第一輪稽核：架構、使用方、QA、文件與安全方面的發現。
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — 第二輪稽核：第一輪之後仍未解決的問題。
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — 第 4 輪分角色稽核：發現清單（P0–P3）、計畫及其在 1.2.0 中的收尾。
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — 第 5 輪分角色稽核：發現清單（P0–P3）與後續計畫。
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — 第六輪設計系統稽核：十三個角色的發現登錄（P0–P3）與 1.3.2 之後的計畫。
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — 第 8 輪審計：依十三個角色劃分的登記表（P0–P3）與後續計劃（切片 8-A 至 8-D）。
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — 第 9 輪審計：平均分 6.69，共 164 項發現（P0 0 · P1 8 · P2 54 · P3 102），後續計劃為切片 9-A 至 9-D。
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — 第 10 輪稽核：平均 6.85，133 個問題（P0 0 · P1 10 · P2 54 · P3 69）及後續計劃（slices 10-A 至 10-D）。
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — 第11輪稽核：平均6.54，157項發現（P0 1 · P1 11 · P2 55 · P3 90）及後續計畫（切片11-A至11-D）。
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — 第 12 輪稽核：平均 6.77，155 項發現（P0 0 · P1 17 · P2 64 · P3 74）及後續計劃（切片 12-A 至 12-D，已隨 1.20.0–1.22.0 發布）。
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — 第 13 輪稽核：平均 7.62，134 項發現（P0 0 · P1 6 · P2 32 · P3 96）及後續計劃（切片 13-A 至 13-D）。
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — 第 14 輪稽核：平均 7.77，131 項發現（P0 0 · P1 2 · P2 29 · P3 100）及後續計畫（切片 14-A 至 14-D）。
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — 第 15 輪稽核：平均 7.15，140 項發現（P0 0 · P1 20 · P2 47 · P3 73）及後續計畫（切片 15-A 至 15-D）。
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — 第 16 輪稽核：平均 7.15，135 項發現（P0 0 · P1 19 · P2 55 · P3 61）及後續計畫（切片 16-A 至 16-D）。
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — 第 17 輪稽核：平均 7.08，52 項發現（P0 0 · P1 4 · P2 19 · P3 29）及後續計畫（切片 17-A 至 17-D）。
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — 第 18 輪稽核：平均 7.23，69 項發現（P0 0 · P1 0 · P2 17 · P3 52）及後續計畫（切片 18-A 至 18-D）。
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — 第 19 輪稽核：平均 6.92，73 項發現（P0 0 · P1 6 · P2 27 · P3 40）及後續計畫（切片 19-A 至 19-D）。
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — 第20輪稽核：平均 7.15，91 項發現（P0 0 · P1 3 · P2 32 · P3 56）及後續計畫（切片 20-A 至 20-H）。

## 關於專案

**Crystal UI（`Crystal XAML ToolKit`）** — 用於建構現代企業與桌面 WPF 應用程式的通用 UI 套件。此程式庫以清晰的排版、精確量測的間距、嚴格的語意色彩權杖體系，以及在經典 **.NET Framework 4.8** 與 **.NET 8** 和 **.NET 10** 上皆具高表現的視覺樹為核心。

儲存庫包含三個產品專案（另外還有 `tests/` 下的測試專案和 `templates/` 下的範本套件）：
- **`Crystal.UI`** — 主題、權杖、標記延伸、`*Assist` 附加屬性與控制項的主程式庫（`net48`；`net8.0-windows`；`net10.0-windows`）。
- **`Crystal.UI.Demo`** — 互動式示範應用程式（可即時切換主題與圓角半徑、檢視 XAML 原始碼的元件目錄）。
- **`samples/CrystalClashRevitDemo`** — 以 Crystal.UI 打造的 Revit 碰撞檢測外掛視窗範例（截圖位於 `samples/CrystalClashRevitDemo/screenshots`）。

---

## 主要功能

- **shadcn/ui 美學 + Material Design 模式** — 俐落的輪廓、語意的表面（`Background`、`Inset`、`Card`、`Popover`、`Header`、`Actionbar`）、不搶眼的微動畫，以及 WPF 開發者熟悉的附加屬性（`*Assist`）。
- **單一 XAML 命名空間** — 所有主題、控制項、標記延伸與 `*Assist` 屬性都可透過共用結構描述 `http://schemas.crystalui.dev/xaml` 取得，不必堆疊一堆 `clr-namespace`。
- **三種內建色彩配置（`Light`、`Dark` 與 High Contrast）** — 基礎色階（`Crystal.Palette.*`）、延伸調色盤（`Crystal.Palette.Display.*`）、語意筆刷（`Crystal.Brush.*`），以及會隨主題切換反應的標記延伸 `PaletteBrush` / `DisplayPaletteBrush`。
- **動態圓角半徑刻度（`BaseRadius`）** — `CrystalTheme` 上單一的 `BaseRadius` 屬性即可即時重算整個介面的幾何（`Sm`..`Xl4` 與元件別名 `Control`、`Card`、`Button`、`Window`）。
- **開箱即用的效能** — 筆刷凍結（`po:Freeze="True"`）、自動為調色盤產生凍結的 `SolidColorBrush`，以及向量圖示幾何的延遲快取。
- **Lucide 向量圖示（`PackIcon`）** — 內建圖示集，附尺寸預設、`{crystal:PackIcon}` 標記延伸、變換（`Flip`、`Rotation`、硬體加速的 `Spin`）以及語意底色容器 `PackIconContainer`。
- **完整的視窗基礎設施（`CrystalWindow`）** — 自訂視窗，內建系統 `Banner`、`Snackbar` 通知佇列、視窗內 `DialogHost` 與模態視窗 `CrystalDialog` / `CrystalErrorDialog` 的插槽。
- **為 Revit 外掛而建** — 一個套件涵蓋 `net48`（Revit 2024）、`net8.0-windows`（Revit 2025/2026）和 `net10.0-windows`（Revit 2027 / .NET 10 宿主），附帶 `dotnet new` Revit 範本，並為手動建立的窗格和視窗套用主題（`UserControl.Resources` 中的 `CrystalTheme`；對話框使用共用的後援主題）。
- **開箱即用的高對比度和 21 種語言** — 第三種遵循 Windows 設定的系統色彩方案，以及以英文為首、含 20 種衛星語言的介面字串（見 `docs/LOCALIZATION.md`）。

為何 fork？上游 1.0.0 是主題核心；此 fork 新增了 Revit 宿主、高對比度方案、在地化、範本和上述測試關卡。與成熟的工具包相比，它適合 Revit 外掛開發：

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Revit 宿主（net48 + net8 + net10 預設） | yes | — | — | — | — |
| Light / Dark / 高對比度方案 | yes | — | — | — | — |
| 21 種介面語言 | yes | — | — | — | — |
| `dotnet new` Revit 外掛範本 | yes | — | — | — | — |
| 套件相依性 | 無 | — | — | — | — |

— 表示「不是該工具包的重點」，而不是「缺失」：它們各自在其領域都很出色。

---

## 快速開始

### 1. 安裝套件

透過 .NET CLI 或 NuGet 套件管理員安裝 `BIMSoftwareDev.Crystal.UI` 套件（目標框架 `net48`、`net8.0-windows` 或 `net10.0-windows` 會自動選擇）:

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **尚未發佈到 nuget.org。** 在倉庫擁有者加入 NuGet API 金鑰之前，這個 fork 無法發佈，因此目前
> `dotnet add package BIMSoftwareDev.Crystal.UI` 會回傳「找不到」。在此之前，請從[最新的 GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> 取得 `BIMSoftwareDev.Crystal.UI.*.nupkg`，或用 `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` 建置套件並加入本機來源
> （`dotnet nuget add source artifacts --name crystal-local`）。範本套件 `BIMSoftwareDev.Crystal.UI.Templates`
> 同樣尚未發佈 —— 見 `docs/REVIT-PLUGIN.md` 的範本一節。

### 2. 在 `App.xaml` 中設定

引入根字典 `CrystalTheme` — 它會自動載入度量、陰影、圓角半徑刻度與所選主題（`Light`、`Dark` 或 High Contrast），並在 `IncludeControls="True"` 時將基礎樣式套用到所有原生 WPF 控制項（`DatePicker`、`Calendar` 和 `RichTextBox` 保留 Windows 預設樣式。）：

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

### 3. 使用視窗與元件

如需自訂標題列以及內建的對話框、橫幅與通知基礎設施，請以 `CrystalWindow` 作為視窗的根項目：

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

> **注意：** 請確認程式碼後置（`MainWindow.xaml.cs`）中，`partial class MainWindow` 宣告的 `Window` 基底類別已被移除，或替換為 `CrystalWindow`。

### 4. 從 C# 控制主題與圓角半徑

在執行階段切換配色：

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

透過已載入的 `CrystalTheme` 執行個體動態變更基礎圓角半徑（`BaseRadius`）：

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

如有需要，也可以一次以程式方式建立 `CrystalTheme`（例如在顯示主視窗之前套用使用者設定）：

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## WPF 資源使用指南

- **主題與半徑請用 `DynamicResource`：** 建立自己的範本與容器時，請以 `{DynamicResource ...}` 參照語意筆刷（`Crystal.Brush.*`）與圓角半徑權杖（`Crystal.Radius.*`）。`{StaticResource ...}` 會在 XAML 載入時固定取值，呼叫 `ThemeManager.SetTheme(...)` 或變更 `BaseRadius` 時項目不會更新。
- **調色盤標記延伸：** 若要直接繫結到色階的色階並自動回應主題切換，請使用 `{crystal:PaletteBrush ...}` 與 `{crystal:DisplayPaletteBrush ...}`，而不要手動複製主題觸發程序。
- **按需引入：** 若只需要設計權杖與調色盤，不想覆寫原生 WPF 項目的隱含樣式，請將 `CrystalTheme` 的 `IncludeControls` 設為 `"False"`。

---

## 函式庫內容

### 設計權杖
| 類別 | 說明 |
| :--- | :--- |
| **色彩** | 語意筆刷 `Crystal.Brush.*`（表面、強調色、狀態 `Primary`、`Success`、`Warning`、`Destructive`、`Done`，以及 `Chart.1`..`Chart.5` 系列）、基礎色階與 `Display` 調色盤。 |
| **權杖** | 字體排版（`Crystal.FontSize.Heading`、`Title`、`Body`、`Caption`）、間距刻度 `Crystal.Spacing.*`（`4..32 px`）、標準控制項高度（`24..36 px`）以及動態 `Crystal.Radius.*` 刻度。 |

### 元件與容器
| 元件 | 用途 |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`、原生模態視窗 `CrystalDialog` 與 `CrystalErrorDialog`、視窗內遮罩層 `DialogHost`，以及內建的橫幅／通知管理。 |
| **DrawerHost** | 覆蓋於內容之上、用於導覽與內容檢視器的滑出式側面板。 |
| **Actionbar** | 用於批次與內容操作的浮動反色列，附選取計數、動畫，並可按 `Esc` 關閉。 |
| **Banner & Snackbar** | 系統資訊列（`Subtle`、`Filled`、`Outline`；`Inline` / `Stacked`）與彈出通知佇列。 |
| **PackIcon** | Lucide 向量圖示、`{crystal:PackIcon}` 標記延伸，以及 `PackIconContainer` 容器（`Outline`、`Subtle`、`Soft`、`Filled`、`Ghost`）。 |
| **Button** | 多種樣式與尺寸的按鈕、圖示按鈕，以及透過 `ButtonAssist` 設定。 |
| **Input** | 輸入欄位、選擇器與文字控制項，支援提示、圖示與驗證狀態。 |
| **Card / GroupBox / Expander** | 可控制圓角與陰影的表面卡片（`ElevationAssist`）、分組與可摺疊區塊。 |
| **Badge & Tag** | 精簡的指示器、計數器與語意標籤。 |
| **DataGrid / ListView / Tab / Menu** | 已套用樣式的表格、清單、分頁、內容功能表、`Divider`、`ProgressBar` 與自訂 `ScrollViewer`。 |

---

## 示範應用程式（`Crystal.UI.Demo`）

**`Crystal.UI.Demo`** 專案是設計系統的活文件與沙盒：
- 檢視每個控制項的所有樣式變體、配色與狀態；
- 任何範例旁的檢查器按鈕 **`</>`**（基於 `ShowMeTheXAML` 與 `AvalonEdit`），用來檢視與複製現成的 XAML 標記；
- 在 **Light / Dark / High Contrast** 主題與不同的 **BaseRadius** 預設（`0 Sharp`、`4 Compact`、`6 Default`、`10 Rounded`）下即時檢查元件。

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## 展示：碰撞檢測外掛視窗（`samples/CrystalClashRevitDemo`）

一個假想的 Revit 外掛 **ClashCheck** 的示範視窗，完全只以本程式庫的控制項與權杖組成：
碰撞搜尋、結果表格、元素卡片，以及深色主題的規則編輯器。
XAML 原始碼位於 `samples/CrystalClashRevitDemo/Windows`，HTML 預覽位於
`samples/CrystalClashRevitDemo/preview`，畫廊為 `samples/CrystalClashRevitDemo/screenshots.html`。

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

### 外掛用複合元件（`Crystal.UI.Demo`）

示範應用程式中的現成複合區塊（沒有新增控制項 — 僅使用 `Card`、`Tag`、`Badge`、
`TreeView`、`ListView`、`CheckBox`、`Button`）：模型瀏覽器、規則編輯器與元素卡片。
HTML 預覽位於 `docs/preview/composites`。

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

## 儲存庫結構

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

## 環境需求與建置

### 在應用程式中使用套件
- **作業系統：** Windows 10 / Windows 11（或支援 Desktop Experience 的 Windows Server）
- **目標框架：** `.NET Framework 4.8` 或 `.NET 8.0+`（`net8.0-windows`, `net10.0-windows`）

### 從原始碼建置儲存庫
- **IDE：** Visual Studio 2022（**17.13+**，或啟用 `.slnx` 支援的 **17.10+**）或 JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+**（必要 — `global.json` 固定為 10.0.100；建置 net48/net8.0-windows/net10.0-windows），`.NET Framework 4.8 Developer Pack`（net48 目標）。在本機執行 net8.0-windows 測試需要 .NET 8 執行階段

從命令列複製並啟動示範應用程式：

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## 授權

散佈與使用條款載於 [LICENSE.txt](LICENSE.txt)。
