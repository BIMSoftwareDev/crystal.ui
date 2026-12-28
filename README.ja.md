<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**WPF 向けのモダンなデザインシステムと XAML コンポーネントライブラリ**  
**Material Design** の表現力と使いやすいパターンに、**shadcn/ui** の簡潔なエンジニアリング美学を組み合わせました。

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#動作要件とビルド)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#動作要件とビルド)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#動作要件とビルド)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#主な機能)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**言語:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | 日本語 | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork。** これは [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI) の fork です。
> fork のパッケージは `BIMSoftwareDev.Crystal.UI`（NuGet）、リポジトリは [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui) です。
> fork の変更は [CHANGELOG.md](CHANGELOG.md)、監査は [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md)（第 1 回）と [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md)（第 2 回）と [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md)（第 4 回）と [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md)（第 5 回）と[docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)（第 6 回）と[docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)（第 7 回）、[docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md)（第 8 回）、[docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md)（第 9 回）と[docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md)（第 10 回）、参加ルールは [CONTRIBUTING.md](CONTRIBUTING.md) にあります。
> 監査は [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md)(round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md)(round 12), [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md)(round 13).

## ドキュメント

- [docs/README.md](docs/README.md) — ドキュメントの索引：docs/ の各ガイドを一行で。
- [docs/TOKENS.md](docs/TOKENS.md) — トークンの用語集: すべての `Crystal.Brush.*` ブラシ（Light/Dark の 16 進値）、
  メトリクス、シャドウ。テーマから生成されます（`tools/gen_tokens_doc.py`）。
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — Crystal.UI の上に載せるブランドスタイル（6〜10 個のキーでブランドを定義）。
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — コンポーネント別のデモセクションの索引。
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — UI 言語（既定は英語。ロシア語、ドイツ語、フランス語、イタリア語、スペイン語、ポルトガル語とブラジルポルトガル語、ポーランド語、チェコ語、ハンガリー語、オランダ語、トルコ語、スウェーデン語、デンマーク語、ノルウェー語、フィンランド語、日本語、韓国語、簡体字中国語と繁体字中国語がサテライト）、言語の切り替え方法、言語の追加方法。
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Revit プラグインでの Crystal.UI: DockablePane、テーマ、長時間処理。
- [docs/MIGRATION.md](docs/MIGRATION.md) — 上流の `Crystal.UI` 1.0.0 や独自スタイルからの移行（1.1.0 → 1.2.0 の注記は英語）。
- [docs/SEMVER.md](docs/SEMVER.md) — パブリック API、SemVer、非推奨化。
- [docs/RELEASE.md](docs/RELEASE.md) — リリースのチェックリスト: バージョン、タグ、`pack` ジョブ、NuGet。
- [docs/PERF.md](docs/PERF.md) — 起動とウィンドウ作成のコスト：CI の実測値、予算、プロセスごとに1テーマ。
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — キーボードフォーカス: コントロールのフォーカスリングとその検証方法。
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — 第 1 回監査: アーキテクチャ、利用者、QA、ドキュメント、セキュリティの指摘。
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — 第 2 回監査: 1 回目で残った課題。
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — ラウンド4の役割別監査：所見一覧（P0–P3）、計画、1.2.0 での完了。
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — ラウンド5の役割別監査：所見一覧（P0–P3）とフォローアップ計画。
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — 第 6 回デザインシステム監査: 13 の役割による指摘一覧 (P0–P3) と 1.3.2 以降の計画。
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — ラウンド8監査：13役割による台帳（P0–P3）とフォローアップ計画（スライス8-A〜8-D）。
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — ラウンド9監査：平均6.69、164件の指摘（P0 0 · P1 8 · P2 54 · P3 102）とフォローアップ計画（スライス9-A〜9-D）。
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — 第 10 回監査：平均 6.85、133 件の指摘（P0 0 · P1 10 · P2 54 · P3 69）とフォローアップ計画（slices 10-A～10-D）
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — ラウンド11監査: 平均6.54、157件の指摘(P0 1 · P1 11 · P2 55 · P3 90)とフォローアップ計画(slice 11-A〜11-D)。
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — ラウンド12監査：平均6.77、155件の指摘（P0 0 · P1 17 · P2 64 · P3 74）とフォローアップ計画（スライス12-A〜12-D、1.20.0〜1.22.0で出荷）。
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — ラウンド13監査：平均7.62、134件の指摘（P0 0 · P1 6 · P2 32 · P3 96）とフォローアップ計画（スライス13-A〜13-D）。
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — 第14回監査：平均 7.77、131 件の発見（P0 0 · P1 2 · P2 29 · P3 100）とフォローアップ計画（スライス 14-A～14-D）。
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — 第15回監査：平均 7.15、140 件の発見（P0 0 · P1 20 · P2 47 · P3 73）とフォローアップ計画（スライス 15-A～15-D）。
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — 第16回監査：平均 7.15、135 件の発見（P0 0 · P1 19 · P2 55 · P3 61）とフォローアップ計画（スライス 16-A～16-D）。
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — 第17回監査：平均 7.08、52 件の発見（P0 0 · P1 4 · P2 19 · P3 29）とフォローアップ計画（スライス 17-A～17-D）。
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — 第18回監査：平均 7.23、69 件の発見（P0 0 · P1 0 · P2 17 · P3 52）とフォローアップ計画（スライス 18-A～18-D）。
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — 第19回監査：平均 6.92、73 件の発見（P0 0 · P1 6 · P2 27 · P3 40）とフォローアップ計画（スライス 19-A～19-D）。
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — ラウンド20監査：平均7.15、91件の指摘（P0 0 · P1 3 · P2 32 · P3 56）とフォローアップ計画（スライス20-A〜20-H）。

## プロジェクトについて

**Crystal UI（`Crystal XAML ToolKit`）** — モダンな企業向け・デスクトップ WPF アプリケーションを構築するための汎用 UI キットです。ライブラリは、明快なタイポグラフィ、緻密に設計された余白、厳格なセマンティックカラートークンの体系、そしてクラシックな **.NET Framework 4.8** と **.NET 8** と **.NET 10** の両方で高いビジュアルツリー性能を実現することを軸に設計されています。

リポジトリには 3 つのプロダクトプロジェクトがあります（ほかに `tests/` 配下のテストプロジェクトと `templates/` 配下のテンプレートパッケージがあります）:
- **`Crystal.UI`** — テーマ、トークン、マークアップ拡張、`*Assist` 添付プロパティ、コントロールを収めるメインライブラリ（`net48`; `net8.0-windows`；`net10.0-windows`）。
- **`Crystal.UI.Demo`** — 対話的なデモアプリケーション（テーマと角丸半径のライブ切り替え、XAML ソースの表示を備えたコンポーネントカタログ）。
- **`samples/CrystalClashRevitDemo`** — Crystal.UI で構築した Revit 干渉チェックプラグインのウィンドウのサンプル（スクリーンショットは `samples/CrystalClashRevitDemo/screenshots`）。

---

## 主な機能

- **shadcn/ui の美学 + Material Design のパターン** — 整ったアウトライン、セマンティックなサーフェス（`Background`、`Inset`、`Card`、`Popover`、`Header`、`Actionbar`）、控えめなマイクロアニメーション、WPF 開発者にとって馴染みのある添付プロパティ（`*Assist`）。
- **単一の XAML 名前空間** — すべてのテーマ、コントロール、マークアップ拡張、`*Assist` プロパティが共通スキーマ `http://schemas.crystalui.dev/xaml` から利用でき、`clr-namespace` の山を書く必要はありません。
- **組み込みの3つのカラースキーム（`Light`、`Dark`、High Contrast）** — ベーススケール（`Crystal.Palette.*`）、拡張パレット（`Crystal.Palette.Display.*`）、セマンティックブラシ（`Crystal.Brush.*`）、そしてリアクティブなマークアップ拡張 `PaletteBrush` / `DisplayPaletteBrush`。
- **動的な角丸半径のスケール（`BaseRadius`）** — `CrystalTheme` の単一のプロパティ `BaseRadius` が、インターフェイス全体のジオメトリ（`Sm`..`Xl4` とコンポーネントのエイリアス `Control`、`Card`、`Button`、`Window`）を即座に再計算します。
- **すぐに使えるパフォーマンス** — ブラシのフリーズ（`po:Freeze="True"`）、パレット用のフリーズ済み `SolidColorBrush` の自動生成、ベクターアイコンのジオメトリの遅延キャッシュ。
- **Lucide ベクターアイコン（`PackIcon`）** — サイズプリセット付きの組み込みアイコンセット、`{crystal:PackIcon}` マークアップ拡張、トランスフォーム（`Flip`、`Rotation`、ハードウェアアクセラレーションの `Spin`）、セマンティックな背景 `PackIconContainer`。
- **充実したウィンドウ基盤（`CrystalWindow`）** — カスタムウィンドウ。システム `Banner`、`Snackbar` 通知キュー、ウィンドウ内の `DialogHost`、モーダルウィンドウ `CrystalDialog` / `CrystalErrorDialog` のスロットを内蔵しています。
- **Revit プラグイン向けに構築** — 1 つのパッケージで `net48`（Revit 2024）、`net8.0-windows`（Revit 2025/2026）、`net10.0-windows`（Revit 2027 / .NET 10 ホスト）を対象とし、`dotnet new` の Revit テンプレートを同梱し、手作業で作成したペインやウィンドウにもテーマを適用します（`UserControl.Resources` の `CrystalTheme`、ダイアログには共有のフォールバックテーマ）。
- **最初から High Contrast と 21 言語に対応** — Windows の設定に従う 3 つ目のシステムカラースキームと、英語優先の UI 文字列に 20 のサテライト言語（`docs/LOCALIZATION.md` を参照）。

なぜ fork なのか？アップストリームの 1.0.0 はテーマのコアでした。この fork は Revit ホスト、High Contrast スキーム、ローカライゼーション、テンプレート、そして上記のテストゲートを追加します。確立されたツールキットと比較しても、Revit プラグインの作業に適しています。

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Revit ホスト（net48 + net8 + net10 プリセット） | yes | — | — | — | — |
| Light / Dark / High Contrast スキーム | yes | — | — | — | — |
| 21 の UI 言語 | yes | — | — | — | — |
| `dotnet new` Revit プラグインテンプレート | yes | — | — | — | — |
| パッケージの依存関係 | なし | — | — | — | — |

— は「そのツールキットの重点ではない」であり「欠けている」ではありません。それぞれが得意分野で優れています。

---

## クイックスタート

### 1. パッケージのインストール

`.NET CLI` または NuGet パッケージ マネージャーから `BIMSoftwareDev.Crystal.UI` パッケージをインストールします（ターゲット フレームワーク `net48`、`net8.0-windows`、`net10.0-windows` は自動的に選択されます）:

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **nuget.org にはまだ公開されていません。** フォークの持ち主が NuGet API キーを追加するまで公開できないため、
> 現在 `dotnet add package BIMSoftwareDev.Crystal.UI` は「見つかりません」と返します。それまでは
> [最新の GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases) から `BIMSoftwareDev.Crystal.UI.*.nupkg` を入手するか、
> `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` でパッケージをビルドし、ローカル フィードに追加してください
> （`dotnet nuget add source artifacts --name crystal-local`）。テンプレート パッケージ
> `BIMSoftwareDev.Crystal.UI.Templates` も同様に未公開です — `docs/REVIT-PLUGIN.md` のテンプレートの節を参照してください。

### 2. `App.xaml` での設定

ルート辞書 `CrystalTheme` を追加します — メトリクス、シャドウ、角丸半径のスケール、選択したテーマ（`Light`、`Dark`、High Contrast）を自動的に読み込み、`IncludeControls="True"` のとき標準の WPF コントロールすべてにベーススタイルを適用します（`DatePicker`、`Calendar`、`RichTextBox` は Windows の既定スタイルのままです。）:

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

### 3. ウィンドウとコンポーネントの使用

独自のタイトルバーと、ダイアログ・バナー・通知の内蔵インフラを使うには、ウィンドウのルート要素として `CrystalWindow` を使用します:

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

> **注意:** コードビハインド（`MainWindow.xaml.cs`）で `partial class MainWindow` の宣言から `Window` 基底クラスを外すか、`CrystalWindow` に置き換えてください。

### 4. C# からテーマと角丸半径を制御する

実行時に配色スキームを切り替える:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

読み込み済みの `CrystalTheme` インスタンスを通じて、基本の角丸半径（`BaseRadius`）を動的に変更する:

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

必要であれば、`CrystalTheme` を 1 回の呼び出しでコードから作成することもできます（たとえば、メインウィンドウを表示する前にユーザー設定を適用する場合）:

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## WPF でのリソースの扱い

- **テーマと角丸半径には `DynamicResource` を:** 独自のテンプレートやコンテナーを作成するときは、セマンティックブラシ（`Crystal.Brush.*`）と角丸半径トークン（`Crystal.Radius.*`）を `{DynamicResource ...}` で参照してください。`{StaticResource ...}` は XAML の読み込み時に値を固定し、`ThemeManager.SetTheme(...)` の呼び出しや `BaseRadius` の変更に要素が追従しなくなります。
- **パレットのマークアップ拡張:** カラースケールの色味に直接バインドしてテーマ切り替えに自動で追従させるには、テーマトリガーを手で複製せず `{crystal:PaletteBrush ...}` と `{crystal:DisplayPaletteBrush ...}` を使用します。
- **モジュール単位の読み込み:** デザイントークンとパレットだけが必要で、標準の WPF 要素の暗黙的なスタイルを上書きしない場合は、`CrystalTheme` の `IncludeControls` を `"False"` に設定します。

---

## ライブラリの内容

### デザイントークン
| カテゴリ | 説明 |
| :--- | :--- |
| **色** | セマンティックブラシ `Crystal.Brush.*`（サーフェス、アクセント、`Primary`、`Success`、`Warning`、`Destructive`、`Done` ステータス、`Chart.1`..`Chart.5` の系列）、ベースと `Display` のパレットスケール。 |
| **トークン** | タイポグラフィ（`Crystal.FontSize.Heading`、`Title`、`Body`、`Caption`）、余白スケール `Crystal.Spacing.*`（`4..32 px`）、標準のコントロール高さ（`24..36 px`）、動的な `Crystal.Radius.*` スケール。 |

### コンポーネントとコンテナ
| コンポーネント | 目的 |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`、ネイティブなモーダルウィンドウ `CrystalDialog` と `CrystalErrorDialog`、ウィンドウ内オーバーレイ `DialogHost`、内蔵のバナー/通知管理。 |
| **DrawerHost** | コンテンツの上に重ねる、ナビゲーションやコンテキストインスペクター用のスライド式サイドパネル。 |
| **Actionbar** | 一括操作・コンテキスト操作のための浮遊する反転バー。選択数のカウンター、アニメーション、`Esc` での閉じる機能付き。 |
| **Banner & Snackbar** | システム情報バー（`Subtle`、`Filled`、`Outline`; `Inline` / `Stacked`）とポップアップ通知のキュー。 |
| **PackIcon** | Lucide ベクターアイコン、`{crystal:PackIcon}` マークアップ拡張、コンテナー `PackIconContainer`（`Outline`、`Subtle`、`Soft`、`Filled`、`Ghost`）。 |
| **Button** | 各種バリアントとサイズのボタン、アイコンボタン、`ButtonAssist` による設定。 |
| **Input** | ヒント、アイコン、検証状態に対応した入力フィールド、セレクター、テキストコントロール。 |
| **Card / GroupBox / Expander** | 角丸と影を制御できるサーフェスカード（`ElevationAssist`）、グループ化、折りたたみブロック。 |
| **Badge & Tag** | コンパクトなインジケーター、カウンター、セマンティックラベル。 |
| **DataGrid / ListView / Tab / Menu** | スタイル付きのグリッド、リスト、タブ、コンテキストメニュー、`Divider`、`ProgressBar`、独自の `ScrollViewer`。 |

---

## デモアプリケーション（`Crystal.UI.Demo`）

**`Crystal.UI.Demo`** プロジェクトは、デザインシステムの生きたドキュメント兼サンドボックスです:
- すべてのコントロールのスタイルバリアント、配色スキーム、状態を確認できる；
- 各サンプルの横にあるインスペクターボタン **`</>`**（`ShowMeTheXAML` と `AvalonEdit` ベース）で、すぐに使える XAML マークアップを表示・コピーできる；
- **Light / Dark / High Contrast** テーマや異なる **BaseRadius** プリセット（`0 Sharp`、`4 Compact`、`6 Default`、`10 Rounded`）でコンポーネントを即座に確認できる。

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## ショーケース：干渉チェックプラグインのウィンドウ（`samples/CrystalClashRevitDemo`）

ライブラリのコントロールとトークンのみで組み立てた、仮想の Revit プラグイン **ClashCheck** のデモウィンドウ:
干渉検索、結果グリッド、要素カード、ダークテーマのルールエディター。
XAML ソースは `samples/CrystalClashRevitDemo/Windows`、HTML プレビューは
`samples/CrystalClashRevitDemo/preview`、ギャラリーは `samples/CrystalClashRevitDemo/screenshots.html` にあります。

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

### プラグイン用コンポジット（`Crystal.UI.Demo`）

デモアプリケーションのすぐに使える複合ブロック（新しいコントロールはなし — `Card`、`Tag`、`Badge`、
`TreeView`、`ListView`、`CheckBox`、`Button` のみ）: モデルブラウザー、ルールエディター、要素カード。
HTML プレビューは `docs/preview/composites` にあります。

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

## リポジトリ構成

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

## 動作要件とビルド

### アプリケーションでパッケージを使う
- **OS:** Windows 10 / Windows 11（または Desktop Experience をサポートする Windows Server）
- **ターゲットフレームワーク:** `.NET Framework 4.8` または `.NET 8.0+`（`net8.0-windows`, `net10.0-windows`）

### ソースからリポジトリをビルドする
- **IDE:** Visual Studio 2022（**17.13+** または `.slnx` サポートを有効にした **17.10+**）または JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (必須 — `global.json` が 10.0.100 を固定します。net48/net8.0-windows/net10.0-windows をビルド)。`.NET Framework 4.8 Developer Pack` (net48 ターゲット)。net8.0-windows テストをローカルで実行するには .NET 8 ランタイムが必要です

コマンドラインからクローンしてデモアプリケーションを起動する:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## ライセンス

配布と利用の条件は [LICENSE.txt](LICENSE.txt) に記載されています。
