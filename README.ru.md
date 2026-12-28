<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Современная дизайн-система и библиотека XAML-компонентов для WPF**  
Выразительность и удобные паттерны **Material Design**, соединённые с лаконичной инженерной эстетикой **shadcn/ui**.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#требования-и-сборка)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#требования-и-сборка)
[![Target Frameworks](https://img.shields.io/badge/.NET-10.0--windows-023CC0?style=flat-square)](#требования-и-сборка)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#ключевые-возможности)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

**Язык:** [English](README.md) | Русский | [中文（简体）](README.zh-Hans.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [日本語](README.ja.md) | [한국어](README.ko.md) | [Polski](README.pl.md) | [Português (Brasil)](README.pt-BR.md) | [中文（繁體）](README.zh-Hant.md)

---

> **Форк.** Это форк репозитория [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> Пакет форка — `BIMSoftwareDev.Crystal.UI` (NuGet), репозиторий — [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Изменения форка — в [CHANGELOG.md](CHANGELOG.md), аудиты — в [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) (раунд 1) и [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) (раунд 2) и [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) (раунд 4) и [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) (раунд 5), [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md)(раунд 6), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md)(раунд 7), [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) (раунд 8), [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) (раунд 9) и [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) (раунд 10), правила участия — в [CONTRIBUTING.md](CONTRIBUTING.md).
> Аудиты продолжены в [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) (round 11), [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) (round 12) и [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) (round 13).

## Документация

- [docs/README.md](docs/README.md) — индекс документации: каждый гайд в docs/ одной строкой.
- [docs/TOKENS.md](docs/TOKENS.md) — глоссарий токенов: каждая кисть `Crystal.Brush.*` (Light/Dark в hex),
  метрики, тени; генерируется из темы (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — фирменный стиль поверх Crystal.UI (бренд в 6–10 ключах).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — указатель секций демо по компонентам.
- [docs/LOCALIZATION.md](docs/LOCALIZATION.md) — языки интерфейса (по умолчанию английский; русский, немецкий, французский, итальянский, испанский, португальский и бразильский португальский, польский, чешский, венгерский, нидерландский, турецкий, шведский, датский, норвежский, финский, японский, корейский, китайский упрощённый и традиционный — сателлиты), как переключить язык и как добавить новый.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI в плагине Revit: DockablePane, тема, длительные операции.
- [docs/MIGRATION.md](docs/MIGRATION.md) — переход с upstream-версии `Crystal.UI` 1.0.0 и со своих стилей (примечания 1.1.0 → 1.2.0 — на английском).
- [docs/SEMVER.md](docs/SEMVER.md) — публичный API, SemVer и устаревание.
- [docs/RELEASE.md](docs/RELEASE.md) — чек-лист релиза: версия, тег, job `pack`, NuGet.
- [docs/PERF.md](docs/PERF.md) — стоимость старта и создания окна: замеры CI, бюджеты, одна тема на процесс.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — клавиатурный фокус: рамки фокуса у контролов и как они проверяются.
- [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md) — первый раунд аудита: находки по архитектуре, потребителю, QA, документации и безопасности.
- [docs/AUDIT-2026-12-round2.md](docs/AUDIT-2026-12-round2.md) — второй раунд аудита: что осталось открытым после первого.
- [docs/AUDIT-2026-12-round4.md](docs/AUDIT-2026-12-round4.md) — аудит раунда 4 по ролям: реестр (P0–P3), план и его закрытие в 1.2.0.
- [docs/AUDIT-2026-12-round5.md](docs/AUDIT-2026-12-round5.md) — аудит раунда 5 по ролям: реестр (P0–P3) и план дальнейших работ.
- [docs/AUDIT-2026-12-round6.md](docs/AUDIT-2026-12-round6.md), [docs/AUDIT-2026-12-round7.md](docs/AUDIT-2026-12-round7.md) — шестой раунд аудита дизайн-системы: реестр находок (P0–P3) от тринадцати ролей и план после 1.3.2.
- [docs/AUDIT-2026-12-round8.md](docs/AUDIT-2026-12-round8.md) — Аудит раунда 8: реестр (P0–P3) по тринадцати ролям и план продолжения (срезы 8-A–8-D).
- [docs/AUDIT-2026-12-round9.md](docs/AUDIT-2026-12-round9.md) — Аудит раунда 9: средняя оценка 6,69, 164 находки (P0 0 · P1 8 · P2 54 · P3 102) и план продолжения (срезы 9-A–9-D).
- [docs/AUDIT-2026-12-round10.md](docs/AUDIT-2026-12-round10.md) — Аудит раунда 10: средний балл 6,85, 133 находки (P0 0 · P1 10 · P2 54 · P3 69) и план последующих срезов (slices 10-A–10-D).
- [docs/AUDIT-2026-12-round11.md](docs/AUDIT-2026-12-round11.md) — Аудит раунда 11: средний балл 6,54, 157 находок (P0 1 · P1 11 · P2 55 · P3 90) и план дальнейших работ (срезы 11-A–11-D).
- [docs/AUDIT-2026-12-round12.md](docs/AUDIT-2026-12-round12.md) — Аудит раунда 12: средний балл 6,77, 155 находок (P0 0 · P1 17 · P2 64 · P3 74) и план дальнейших работ (срезы 12-A–12-D, выпущены в 1.20.0–1.22.0).
- [docs/AUDIT-2026-12-round13.md](docs/AUDIT-2026-12-round13.md) — Аудит раунда 13: средний балл 7,62, 134 находки (P0 0 · P1 6 · P2 32 · P3 96) и план дальнейших работ (срезы 13-A–13-D).
- [docs/AUDIT-2026-12-round14.md](docs/AUDIT-2026-12-round14.md) — Аудит раунда 14: среднее 7,77, находок 131 (P0 0 · P1 2 · P2 29 · P3 100) и план последующих действий (срезы 14-A–14-D).
- [docs/AUDIT-2026-12-round15.md](docs/AUDIT-2026-12-round15.md) — Аудит раунда 15: среднее 7,15, находок 140 (P0 0 · P1 20 · P2 47 · P3 73) и план последующих действий (срезы 15-A–15-D).
- [docs/AUDIT-2026-12-round16.md](docs/AUDIT-2026-12-round16.md) — Аудит раунда 16: среднее 7,15, находок 135 (P0 0 · P1 19 · P2 55 · P3 61) и план последующих действий (срезы 16-A–16-D).
- [docs/AUDIT-2026-12-round17.md](docs/AUDIT-2026-12-round17.md) — Аудит раунда 17: среднее 7,08, находок 52 (P0 0 · P1 4 · P2 19 · P3 29) и план последующих действий (срезы 17-A–17-D).
- [docs/AUDIT-2026-12-round18.md](docs/AUDIT-2026-12-round18.md) — Аудит раунда 18: среднее 7,23, находок 69 (P0 0 · P1 0 · P2 17 · P3 52) и план последующих действий (срезы 18-A–18-D).
- [docs/AUDIT-2026-12-round19.md](docs/AUDIT-2026-12-round19.md) — Аудит раунда 19: среднее 6,92, находок 73 (P0 0 · P1 6 · P2 27 · P3 40) и план последующих действий (срезы 19-A–19-D).
- [docs/AUDIT-2026-12-round20.md](docs/AUDIT-2026-12-round20.md) — Аудит раунда 20: среднее 7.15, 91 находка (P0 0 · P1 3 · P2 32 · P3 56) и план последующих срезов (20-A — 20-H).

## О проекте

**Crystal UI (`Crystal XAML ToolKit`)** — универсальный UI-набор для построения современных корпоративных и десктопных WPF-приложений. Библиотека построена вокруг чистой типографики, выверенных отступов, строгой системы семантических цветовых токенов и высокой производительности визуального дерева как на классическом **.NET Framework 4.8**, так и на **.NET 8** и **.NET 10**.

В репозитории три продуктовых проекта (плюс тестовые проекты в `tests/` и пакет шаблона в `templates/`):
- **`Crystal.UI`** — основная библиотека тем, токенов, markup-расширений, свойств `*Assist` и контролов (`net48`; `net8.0-windows`; `net10.0-windows`).
- **`Crystal.UI.Demo`** — интерактивное демо-приложение (каталог компонентов с живым переключением темы и радиуса и просмотром XAML-исходников).
- **`samples/CrystalClashRevitDemo`** — пример окон плагина Revit для поиска коллизий, собранный на Crystal.UI (скриншоты в `samples/CrystalClashRevitDemo/screenshots`).

---

## Ключевые возможности

- **Эстетика shadcn/ui + паттерны Material Design** — аккуратные обводки, семантические поверхности (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), ненавязчивые микроанимации и привычные WPF-разработчику присоединённые свойства (`*Assist`).
- **Единое XAML-пространство имён** — все темы, контролы, markup-расширения и свойства `*Assist` доступны через общую схему `http://schemas.crystalui.dev/xaml` без груды `clr-namespace`.
- **Три встроенные цветовые схемы (`Light`, `Dark` и High Contrast)** — базовые шкалы (`Crystal.Palette.*`), расширенные палитры (`Crystal.Palette.Display.*`), семантические кисти (`Crystal.Brush.*`) и реактивные markup-расширения `PaletteBrush` / `DisplayPaletteBrush`.
- **Динамическая шкала скруглений (`BaseRadius`)** — единственное свойство `BaseRadius` у `CrystalTheme` пересчитывает геометрию всего интерфейса (`Sm`..`Xl4` и алиасы компонентов `Control`, `Card`, `Button`, `Window`) на лету.
- **Производительность «из коробки»** — заморозка кистей (`po:Freeze="True"`), автоматическая генерация замороженных `SolidColorBrush` для палитр и ленивое кеширование геометрии векторных иконок.
- **Векторные иконки Lucide (`PackIcon`)** — встроенный набор иконок с пресетами размеров, markup-расширение `{crystal:PackIcon}`, трансформации (`Flip`, `Rotation`, `Spin` на аппаратном ускорении) и семантические подложки `PackIconContainer`.
- **Полная оконная инфраструктура (`CrystalWindow`)** — собственное окно со встроенными слотами под системный `Banner`, очередь уведомлений `Snackbar`, встроенный `DialogHost` и модальные окна `CrystalDialog` / `CrystalErrorDialog`.
- **Создана для плагинов Revit** — одним пакетом нацелена на `net48` (Revit 2024), `net8.0-windows` (Revit 2025/2026) и `net10.0-windows` (Revit 2027 / хосты .NET 10), поставляет шаблон Revit для `dotnet new` и темизирует панели и окна, созданные вручную (`CrystalTheme` в `UserControl.Resources`; диалоги получают общую запасную тему).
- **Высокий контраст и 21 язык из коробки** — третья системная цветовая схема, следующая настройке Windows, и англоязычные строки интерфейса в первую очередь с 20 языками-спутниками (см. `docs/LOCALIZATION.md`).

Зачем форк? Upstream 1.0.0 был ядром темы; этот форк добавляет хосты Revit, схему High Contrast, локализацию, шаблон и тестовые гейты, перечисленные выше. Подходит для работы над плагинами Revit — в сравнении с устоявшимися наборами инструментов:

|  | Crystal.UI (this fork) | MaterialDesignInXaml | WPF-UI | MahApps.Metro | ModernWpf |
| --- | --- | --- | --- | --- | --- |
| Хосты Revit (пресеты net48 + net8 + net10) | yes | — | — | — | — |
| Схемы Light / Dark / High Contrast | yes | — | — | — | — |
| 21 язык интерфейса | yes | — | — | — | — |
| Шаблон плагина Revit `dotnet new` | yes | — | — | — | — |
| Зависимости пакета | нет | — | — | — | — |

— означает «не в фокусе этого набора», а не «отсутствует»: каждый из них великолепен в своей области.

---

## Быстрый старт

### 1. Установка пакета

Установите пакет `BIMSoftwareDev.Crystal.UI` с помощью CLI .NET или диспетчера пакетов NuGet (целевой фреймворк `net48`, `net8.0-windows` или `net10.0-windows` выбирается автоматически):

```bash
dotnet add package BIMSoftwareDev.Crystal.UI
```

> **На nuget.org пакета пока нет.** Форк не может опубликовать пакет, пока его владелец не добавит ключ
> API NuGet, поэтому `dotnet add package BIMSoftwareDev.Crystal.UI` сейчас отвечает «не найдено». До этого
> берите `BIMSoftwareDev.Crystal.UI.*.nupkg` из [последнего GitHub Release](https://github.com/BIMSoftwareDev/crystal.ui/releases)
> или соберите пакет командой `dotnet pack src/Crystal.UI/Crystal.UI.csproj -c Release -o artifacts` и добавьте его в
> локальный фид (`dotnet nuget add source artifacts --name crystal-local`). Пакет шаблона
> `BIMSoftwareDev.Crystal.UI.Templates` не опубликован так же — см. раздел о шаблоне в `docs/REVIT-PLUGIN.md`.

### 2. Подключение в `App.xaml`

Подключите корневой словарь `CrystalTheme` — он автоматически подгрузит метрики, тени, шкалу радиусов и выбранную тему (`Light`, `Dark` или High Contrast) и при `IncludeControls="True"` применит базовые стили к покрытым темой штатным WPF-контролам (`DatePicker`, `Calendar` и `RichTextBox` сохраняют стандартные стили Windows):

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

### 3. Использование окна и компонентов

Для собственной строки заголовка и встроенной инфраструктуры диалогов, баннеров и уведомлений используйте `CrystalWindow` как корневой элемент окна:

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

> **Примечание:** убедитесь, что в code-behind (`MainWindow.xaml.cs`) базовый класс `Window` либо убран из объявления `partial class MainWindow`, либо заменён на `CrystalWindow`.

### 4. Управление темой и радиусом из C#

Переключение цветовой схемы в рантайме:

```csharp
using Crystal.UI.Theming;

// Instant theme switch (Light / Dark / High Contrast)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Динамическое изменение базового радиуса скругления (`BaseRadius`) через подключённый экземпляр `CrystalTheme`:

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

При необходимости `CrystalTheme` можно создать программно в один проход (например, при применении пользовательских настроек до показа главного окна):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Рекомендации по работе с ресурсами в WPF

- **`DynamicResource` для тем и радиусов:** создавая собственные шаблоны и контейнеры, ссылайтесь на семантические кисти (`Crystal.Brush.*`) и токены радиуса (`Crystal.Radius.*`) через `{DynamicResource ...}`. `{StaticResource ...}` фиксирует значение на момент загрузки XAML, и элементы не обновятся при вызове `ThemeManager.SetTheme(...)` или изменении `BaseRadius`.
- **Markup-расширения палитры:** чтобы привязаться напрямую к оттенкам цветовых шкал с автоматической реакцией на переключение темы, используйте `{crystal:PaletteBrush ...}` и `{crystal:DisplayPaletteBrush ...}` вместо ручного дублирования триггеров темы.
- **Модульное подключение:** если нужны только токены и палитры без переопределения неявных стилей штатных WPF-элементов, установите `IncludeControls="False"` у `CrystalTheme`.

---

## Состав библиотеки

### Токены дизайна
| Категория | Описание |
| :--- | :--- |
| **Цвета** | Семантические кисти `Crystal.Brush.*` (поверхности, акценты, статусы `Primary`, `Success`, `Warning`, `Destructive`, `Done`, серия `Chart.1`..`Chart.5`), базовые шкалы палитры и шкалы `Display`. |
| **Токены** | Типографика (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), шкала отступов `Crystal.Spacing.*` (`4..32 px`), стандартные высоты контролов (`24..36 px`) и динамическая шкала `Crystal.Radius.*`. |

### Компоненты и контейнеры
| Компонент | Назначение |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, нативные модальные окна `CrystalDialog` и `CrystalErrorDialog`, оверлей внутри окна `DialogHost` и встроенное управление баннерами/уведомлениями. |
| **DrawerHost** | Выдвижные боковые панели для навигации и контекстных инспекторов поверх контента. |
| **Actionbar** | Плавающая инверсная панель для пакетных и контекстных действий со счётчиком выбранного, анимацией и закрытием по `Esc`. |
| **Banner & Snackbar** | Системные информационные полосы (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) и очередь всплывающих уведомлений. |
| **PackIcon** | Векторные иконки Lucide, markup-расширение `{crystal:PackIcon}` и контейнер `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Кнопки вариантов и размеров, иконочные кнопки и настройка через `ButtonAssist`. |
| **Input** | Поля ввода, селекторы и текстовые контролы с поддержкой подсказок, иконок и состояний валидации. |
| **Card / GroupBox / Expander** | Карточки-поверхности с управлением радиусом и тенью (`ElevationAssist`), группировкой и сворачиваемыми блоками. |
| **Badge & Tag** | Компактные индикаторы, счётчики и семантические метки. |
| **DataGrid / ListView / Tab / Menu** | Стилизованные таблицы, списки, вкладки, контекстные меню, `Divider`, `ProgressBar` и собственный `ScrollViewer`. |

---

## Демо-приложение (`Crystal.UI.Demo`)

Проект **`Crystal.UI.Demo`** служит живой документацией и песочницей дизайн-системы:
- просмотр каждого варианта стилизации, цветовой схемы и состояния каждого контрола;
- кнопка-инспектор **`</>`** рядом с любым примером (на базе `ShowMeTheXAML` и `AvalonEdit`) для просмотра и копирования готовой XAML-разметки;
- мгновенная проверка компонентов в темах **Light / Dark / High Contrast** и при разных пресетах **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="docs/1.png" alt="Demo home page" />
<img src="docs/2.png" alt="Button page" />
<img src="docs/3.png" alt="Card page" />
<img src="docs/4.png" alt="Input page" />
<img src="docs/5.png" alt="TreeView page" />
<img src="docs/6.png" alt="Snackbar page" />
---

## Витрина: окна плагина поиска коллизий (`samples/CrystalClashRevitDemo`)

Демо-окна гипотетического Revit-плагина **ClashCheck**, собранные только из контролов и токенов библиотеки:
поиск коллизий, таблица результатов, карточка объекта и редактор правил в тёмной теме.
Исходники XAML — в `samples/CrystalClashRevitDemo/Windows`, HTML-превью — в
`samples/CrystalClashRevitDemo/preview`, галерея — `samples/CrystalClashRevitDemo/screenshots.html`.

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

### Композиты для плагинов (`Crystal.UI.Demo`)

Готовые составные блоки из демо-приложения (без новых контролов — только `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): браузер модели, редактор правил и карточка объекта.
HTML-превью — в `docs/preview/composites`.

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

## Структура репозитория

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

## Требования и сборка

### Использование пакета в приложении
- **ОС:** Windows 10 / Windows 11 (или Windows Server с поддержкой Desktop Experience)
- **Целевая платформа:** `.NET Framework 4.8` или `.NET 8.0+` (`net8.0-windows`, `net10.0-windows`)

### Сборка репозитория из исходников
- **IDE:** Visual Studio 2022 (**17.13+** или **17.10+** с включённой поддержкой `.slnx`) или JetBrains Rider **2024.2+**
- **SDK:** **.NET SDK 10.0.100+** (обязательно — `global.json` фиксирует 10.0.100; собирает net48/net8.0-windows/net10.0-windows), `.NET Framework 4.8 Developer Pack` (цель net48). Для локального запуска тестов net8.0-windows нужна среда выполнения .NET 8

Клонирование и запуск демо-приложения из командной строки:

```bash
git clone https://github.com/BIMSoftwareDev/crystal.ui.git
cd crystal.ui

# Build the solution (requires .NET SDK 10.0.100+ — global.json pins it)
dotnet build Crystal.UI.slnx -c Release

# Or build and run the demo application directly
dotnet run --project src/Crystal.UI.Demo/Crystal.UI.Demo.csproj -c Release -f net8.0-windows
```

---

## Лицензия

Условия распространения и использования приведены в [LICENSE.txt](LICENSE.txt).
