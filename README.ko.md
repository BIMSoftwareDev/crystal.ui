<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**WPF를 위한 현대적인 디자인 시스템이자 XAML 컴포넌트 라이브러리**  
**Material Design**의 표현력과 편리한 패턴에 **shadcn/ui**의 간결한 엔지니어링 미학을 더했습니다.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#요구-사항-및-빌드)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#요구-사항-및-빌드)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#요구-사항-및-빌드)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#주요-기능)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**언어:** [English](README.md) | [Russian](README.ru.md) | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | 한국어 | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Fork.** 이 저장소는 [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI)의 fork입니다.
> fork의 패키지는 `BIMSoftwareDev.Crystal.UI`(NuGet), 저장소는 [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui)입니다.
> fork의 변경 사항은 [CHANGELOG.md](CHANGELOG.md), 감사 보고서는 [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md)(1차)와 [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md)(2차), [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md)(4차), [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md)(5차), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)(6차), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)(7차), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md)(8차), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md)(9차) 및 [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md)(10차), 참여 규칙은 [CONTRIBUTING.md](CONTRIBUTING.md)에 있습니다.
> 감사는 [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md)(round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md)(round 12), [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md)(round 13).

## 문서

- [docs/README.md](docs/README.md) — 문서 색인: docs/의 각 안내서를 한 줄로.
- [docs/TOKENS.md](docs/TOKENS.md) — 토큰 용어집: 모든 `Crystal.Brush.*` 브러시(Light/Dark의 16진수 값),
  메트릭, 그림자; 테마에서 생성됩니다(`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — Crystal.UI 위에 얹는 브랜드 스타일(6–10개의 키로 브랜드 정의).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — 컴포넌트별 데모 섹션 색인.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — UI 언어(기본은 영어; 러시아어, 독일어, 프랑스어, 이탈리아어, 스페인어, 포르투갈어와 브라질 포르투갈어, 폴란드어, 체코어, 헝가리어, 네덜란드어, 터키어, 스웨덴어, 덴마크어, 노르웨이어, 핀란드어, 일본어, 한국어, 중국어 간체와 번체가 위성 리소스), 언어 전환 방법, 언어 추가 방법.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Revit 플러그인에서의 Crystal.UI: DockablePane, 테마, 장시간 작업.
- [docs/MIGRATION.md](docs/MIGRATION.md) — 업스트림 `Crystal.UI` 1.0.0 및 자체 스타일에서의 마이그레이션 (1.1.0 → 1.2.0 노트는 영어).
- [docs/SEMVER.md](docs/SEMVER.md) — 공개 API, SemVer, 사용 중단 정책.
- [docs/RELEASE.md](docs/RELEASE.md) — 릴리스 체크리스트: 버전, 태그, `pack` 작업, NuGet.
- [docs/PERF.md](docs/PERF.md) — 시작 및 창 생성 비용: CI 측정값, 예산, 프로세스당 하나의 테마.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — 키보드 포커스: 컨트롤의 포커스 링과 검증 방법.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — 1차 감사: 아키텍처, 소비자, QA, 문서, 보안 지적 사항.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — 2차 감사: 1차 이후 남아 있던 항목.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — 4차 역할별 감사: 발견 사항 등록부(P0–P3), 계획과 1.2.0에서의 종료.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — 5차 역할별 감사: 발견 사항 등록부(P0–P3)와 후속 계획.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — 6차 디자인 시스템 감사: 13개 역할의 지적 목록(P0–P3)과 1.3.2 이후 계획.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — 8라운드 감사: 13개 역할별 등록부(P0–P3)와 후속 계획(슬라이스 8-A~8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — 9라운드 감사: 평균 6.69, 발견 164건(P0 0 · P1 8 · P2 54 · P3 102)와 후속 계획(슬라이스 9-A~9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — 10차 감사: 평균 6.85, 발견 사항 133건(P0 0 · P1 10 · P2 54 · P3 69)과 후속 계획(slices 10-A~10-D)
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — 11라운드 감사: 평균 6.54, 발견 157건(P0 1 · P1 11 · P2 55 · P3 90)과 후속 계획(슬라이스 11-A~11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — 12라운드 감사: 평균 6.77, 발견 155건 (P0 0 · P1 17 · P2 64 · P3 74)과 후속 계획(슬라이스 12-A~12-D, 1.20.0~1.22.0 출시).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — 13라운드 감사: 평균 7.62, 발견 134건 (P0 0 · P1 6 · P2 32 · P3 96)과 후속 계획(슬라이스 13-A~13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — 14차 감사: 평균 7.77, 발견 131건 (P0 0 · P1 2 · P2 29 · P3 100) 및 후속 계획(슬라이스 14-A~14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — 15차 감사: 평균 7.15, 발견 140건 (P0 0 · P1 20 · P2 47 · P3 73) 및 후속 계획(슬라이스 15-A~15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — 16차 감사: 평균 7.15, 발견 135건 (P0 0 · P1 19 · P2 55 · P3 61) 및 후속 계획(슬라이스 16-A~16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — 17차 감사: 평균 7.08, 발견 52건 (P0 0 · P1 4 · P2 19 · P3 29) 및 후속 계획(슬라이스 17-A~17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — 18차 감사: 평균 7.23, 발견 69건 (P0 0 · P1 0 · P2 17 · P3 52) 및 후속 계획(슬라이스 18-A~18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — 19차 감사: 평균 6.92, 발견 73건 (P0 0 · P1 6 · P2 27 · P3 40) 및 후속 계획(슬라이스 19-A~19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — 20라운드 감사: 평균 7.15, 발견 91개 (P0 0 · P1 3 · P2 32 · P3 56) 및 후속 계획(슬라이스 20-A~20-H).

## 프로젝트 소개

**Crystal UI(`Crystal XAML ToolKit`)** — 현대적인 기업 및 데스크톱 WPF 애플리케이션을 만들기 위한 범용 UI 키트입니다. 이 라이브러리는 깔끔한 타이포그래피, 정밀하게 설계된 여백, 엄격한 시맨틱 컬러 토큰 체계, 그리고 클래식 **.NET Framework 4.8**과 **.NET 8** 및 **.NET 10** 양쪽에서 높은 비주얼 트리 성능을 중심으로 설계되었습니다.

저장소에는 세 개의 제품 프로젝트가 있습니다(또한 `tests/` 아래의 테스트 프로젝트와 `templates/` 아래의 템플릿 패키지가 있습니다):
- **`Crystal.UI`** — 테마, 토큰, 마크업 확장, `*Assist` 첨부 속성, 컨트롤을 담은 메인 라이브러리(`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — 대화형 데모 애플리케이션(테마와 반경을 실시간으로 전환하고 XAML 소스를 볼 수 있는 컴포넌트 카탈로그).
- **`samples/CrystalClashRevitDemo`** — Crystal.UI로 만든 Revit 간섭 검사 플러그인 윈도우 예제(스크린샷은 `samples/CrystalClashRevitDemo/screenshots`).

---

## 주요 기능

- **shadcn/ui 미학 + Material Design 패턴** — 정돈된 외곽선, 시맨틱 서피스(`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), 은은한 마이크로 애니메이션, WPF 개발자에게 익숙한 첨부 속성(`*Assist`).
- **단일 XAML 네임스페이스** — 모든 테마, 컨트롤, 마크업 확장, `*Assist` 속성이 공통 스키마 `http://schemas.crystalui.dev/xaml`을 통해 제공되어 `clr-namespace` 목록을 잔뜩 쓸 필요가 없습니다.
- **내장된 3가지 컬러 스킴(`Light`, `Dark`, High Contrast)** — 기본 스케일(`Crystal.Palette.*`), 확장 팔레트(`Crystal.Palette.Display.*`), 시맨틱 브러시(`Crystal.Brush.*`), 테마 전환에 반응하는 마크업 확장 `PaletteBrush` / `DisplayPaletteBrush`.
- **동적 모서리 반경 스케일(`BaseRadius`)** — `CrystalTheme`의 단일 속성 `BaseRadius`가 전체 인터페이스의 기하(`Sm`..`Xl4` 및 컴포넌트 별칭 `Control`, `Card`, `Button`, `Window`)를 즉시 다시 계산합니다.
- **기본 성능** — 브러시 고정(`po:Freeze="True"`), 팔레트용 고정 `SolidColorBrush` 자동 생성, 벡터 아이콘 기하의 지연 캐시.
- **Lucide 벡터 아이콘(`PackIcon`)** — 크기 프리셋이 있는 내장 아이콘 세트, `{crystal:PackIcon}` 마크업 확장, 변환(`Flip`, `Rotation`, 하드웨어 가속 `Spin`), 시맨틱 배경 `PackIconContainer`.
- **완전한 윈도우 인프라(`CrystalWindow`)** — 시스템 `Banner`, `Snackbar` 알림 큐, 윈도우 내부 `DialogHost`, 모달 윈도우 `CrystalDialog` / `CrystalErrorDialog`용 슬롯을 내장한 사용자 지정 윈도우.
- **Revit 플러그인용으로 설계** — 하나의 패키지로 `net48`(Revit 2024), `net8.0-windows`(Revit 2025/2026), `net10.0-windows`(Revit 2027 / .NET 10 호스트)를 대상으로 하고, `dotnet new` Revit 템플릿을 제공하며, 직접 만든 창과 창틀에도 테마를 적용합니다(`UserControl.Resources`의 `CrystalTheme`, 대화 상자에는 공유 폴백 테마).
- **처음부터 지원하는 High Contrast와 21개 언어** — Windows 설정을 따르는 세 번째 시스템 색상 구성표와, 영어 우선 UI 문자열에 20개 위성 언어(`docs/LOCALIZATION.md` 참조).

왜 fork인가? 업스트림 1.0.0은 테마 핵심이었습니다. 이 fork는 Revit 호스트, High Contrast 구성표, 현지화, 템플릿, 그리고 위의 테스트 게이트를 더합니다. 기존 툴킷과 비교해도 Revit 플러그인 작업에 잘 맞습니다.

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Revit 호스트(net48 + net8 + net10 프리셋) | yes | — | — | — | — |
| Light / Dark / High Contrast 구성표 | yes | — | — | — | — |
| UI 언어 21개 | yes | — | — | — | — |
| `dotnet new` Revit 플러그인 템플릿 | yes | — | — | — | — |
| 패키지 종속성 | 없음 | — | — | — | — |

— 는 "해당 툴킷의 초점이 아님"을 뜻하며 "없음"이 아닙니다. 각각 자기 분야에서 뛰어납니다.

---

## 빠른 시작

### 1. 패키지 설치

.NET CLI 또는 NuGet 패키지 관리자를 통해 `BIMSoftwareDev.Crystal.UI` 패키지를 설치하세요(대상 프레임워크 `net48`, `net8.0-windows` 또는 `net10.0-windows`가 자동으로 선택됩니다):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **아직 nuget.org에는 없습니다.** 포크 소유자가 NuGet API 키를 추가하기 전까지는 게시할 수 없으므로,
> 지금은 `dotnet add package BIMSoftwareDev.Crystal.UI` 가 "찾을 수 없음"으로 응답합니다. 그때까지는
> [최신 GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)에서 `BIMSoftwareDev.Crystal.UI.*.nupkg`를 받거나
> `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts`로 패키지를 빌드해 로컬 피드에 추가하세요
> (`dotnet nuget add source artifacts --name crystal-local`). 템플릿 패키지
> `BIMSoftwareDev.Crystal.UI.Templates`도 마찬가지로 미게시 상태입니다 — `docs/REVIT-PLUGIN.md`의 템플릿 절을 참고하세요.

### 2. `App.xaml`에서 설정

루트 사전 `CrystalTheme`을 추가합니다 — 메트릭, 그림자, 반경 스케일, 선택한 테마(`Light`, `Dark` 또는 High Contrast)를 자동으로 로드하고, `IncludeControls="True"`일 때 표준 WPF 컨트롤 전체에 기본 스타일을 적용합니다(`DatePicker`, `Calendar`, `RichTextBox`는 Windows 기본 스타일을 유지합니다.):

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

### 3. 윈도우와 컴포넌트 사용

사용자 지정 제목 표시줄과 내장된 대화상자·배너·알림 인프라를 사용하려면 `CrystalWindow`를 윈도우의 루트 요소로 사용합니다:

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

> **참고:** 코드 비하인드(`MainWindow.xaml.cs`)에서 `partial class MainWindow` 선언의 `Window` 기본 클래스를 제거하거나 `CrystalWindow`로 바꾸어야 합니다.

### 4. C#에서 테마와 반경 제어

런타임에 색 구성표 전환:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

연결된 `CrystalTheme` 인스턴스를 통해 기본 모서리 반경(`BaseRadius`)을 동적으로 변경:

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

필요하다면 `CrystalTheme`을 코드에서 한 번에 만들 수 있습니다(예: 메인 윈도우를 표시하기 전에 사용자 설정을 적용할 때):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## WPF 리소스 사용 안내

- **테마와 반경에는 `DynamicResource`:** 자체 템플릿과 컨테이너를 만들 때 시맨틱 브러시(`Crystal.Brush.*`)와 반경 토큰(`Crystal.Radius.*`)을 `{DynamicResource ...}`로 참조하세요. `{StaticResource ...}`는 XAML 로드 시점에 값을 고정하므로 `ThemeManager.SetTheme(...)` 호출이나 `BaseRadius` 변경 시 요소가 갱신되지 않습니다.
- **팔레트 마크업 확장:** 컬러 스케일의 음영에 직접 바인딩하고 테마 전환에 자동으로 반응하려면 테마 트리거를 손으로 복제하는 대신 `{crystal:PaletteBrush ...}`와 `{crystal:DisplayPaletteBrush ...}`를 사용하세요.
- **모듈 단위 로딩:** 디자인 토큰과 팔레트만 필요하고 표준 WPF 요소의 암시적 스타일을 덮어쓰지 않으려면 `CrystalTheme`의 `IncludeControls`를 `"False"`로 설정하세요.

---

## 라이브러리 구성

### 디자인 토큰
| 범주 | 설명 |
| :--- | :--- |
| **색상** | 시맨틱 브러시 `Crystal.Brush.*`(서피스, 강조색, `Primary`, `Success`, `Warning`, `Destructive`, `Done` 상태, `Chart.1`..`Chart.5` 시리즈), 기본 및 `Display` 팔레트 스케일. |
| **토큰** | 타이포그래피(`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), 여백 스케일 `Crystal.Spacing.*`(`4..32 px`), 표준 컨트롤 높이(`24..36 px`), 동적 `Crystal.Radius.*` 스케일. |

### 컴포넌트와 컨테이너
| 컴포넌트 | 용도 |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, 네이티브 모달 윈도우 `CrystalDialog`와 `CrystalErrorDialog`, 윈도우 내부 오버레이 `DialogHost`, 내장 배너/알림 관리. |
| **DrawerHost** | 콘텐츠 위에 표시되는 탐색 및 컨텍스트 인스펙터용 슬라이드 측면 패널. |
| **Actionbar** | 일괄 및 컨텍스트 작업을 위한 떠 있는 반전 막대. 선택 수 카운터, 애니메이션, `Esc`로 닫기 기능 포함. |
| **Banner & Snackbar** | 시스템 정보 바(`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`)와 팝업 알림 큐. |
| **PackIcon** | Lucide 벡터 아이콘, `{crystal:PackIcon}` 마크업 확장, 컨테이너 `PackIconContainer`(`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | 다양한 변형과 크기의 버튼, 아이콘 버튼, `ButtonAssist`를 통한 설정. |
| **Input** | 힌트, 아이콘, 유효성 검사 상태를 지원하는 입력 필드, 선택기, 텍스트 컨트롤. |
| **Card / GroupBox / Expander** | 반경과 그림자를 제어할 수 있는 서피스 카드(`ElevationAssist`), 그룹화, 접을 수 있는 블록. |
| **Badge & Tag** | 컴팩트 표시기, 카운터, 시맨틱 라벨. |
| **DataGrid / ListView / Tab / Menu** | 스타일이 적용된 그리드, 목록, 탭, 컨텍스트 메뉴, `Divider`, `ProgressBar`, 사용자 지정 `ScrollViewer`. |

---

## 데모 애플리케이션 (`Crystal.UI.Demo`)

**`Crystal.UI.Demo`** 프로젝트는 디자인 시스템의 살아 있는 문서이자 샌드박스입니다:
- 모든 컨트롤의 스타일 변형, 색 구성표, 상태를 확인;
- 각 예제 옆의 인스펙터 버튼 **`</>`**(`ShowMeTheXAML`과 `AvalonEdit` 기반)로 바로 사용할 수 있는 XAML 마크업을 보고 복사;
- **Light / Dark / High Contrast** 테마와 다양한 **BaseRadius** 프리셋(`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`)에서 컴포넌트를 즉시 확인.

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## 쇼케이스: 간섭 검사 플러그인 윈도우 (`samples/CrystalClashRevitDemo`)

라이브러리의 컨트롤과 토큰만으로 조립한 가상의 Revit 플러그인 **ClashCheck**의 데모 윈도우:
간섭 검색, 결과 그리드, 요소 카드, 다크 테마의 규칙 편집기.
XAML 소스는 `samples/CrystalClashRevitDemo/Windows`, HTML 미리보기는
`samples/CrystalClashRevitDemo/preview`, 갤러리는 `samples/CrystalClashRevitDemo/screenshots.html`에 있습니다.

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

### 플러그인용 컴포지트 (`Crystal.UI.Demo`)

데모 애플리케이션의 바로 쓸 수 있는 복합 블록(새 컨트롤 없음 — `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`만 사용): 모델 브라우저, 규칙 편집기, 요소 카드.
HTML 미리보기는 `docs/preview/composites`에 있습니다.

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

## 리포지토리 구조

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

## 요구 사항 및 빌드

### 애플리케이션에서 패키지 사용
- **OS:** Windows 10 / Windows 11 (또는 Desktop Experience를 지원하는 Windows Server)
- **대상 프레임워크:** `.NET Framework 4.8` 또는 `.NET 8.0+`(`net8.0-windows`, `net10.0-windows`)

### 소스에서 리포지토리 빌드
- **IDE:** Visual Studio 2022(**17.13+**, 또는 `.slnx` 지원을 켠 **17.10+**) 또는 JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (필수 — `global.json`이 10.0.100을 고정합니다. net48/net8.0-windows/net10.0-windows 빌드), `.NET Framework 4.8 Developer Pack`(net48 대상). 로컬에서 net8.0-windows 테스트를 실행하려면 .NET 8 런타임이 필요합니다

명령줄에서 복제하고 데모 애플리케이션을 실행:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## 라이선스

배포 및 사용 조건은 [LICENSE.txt](LICENSE.txt)에 있습니다.
