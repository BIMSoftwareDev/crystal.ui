<div align="center">

<img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" />

# Crystal UI

**Современная дизайн-система и библиотека XAML-компонентов для WPF**  
Выразительность и удобные паттерны **Material Design** в сочетании с лаконичной инженерной эстетикой **shadcn/ui**.

[![CI](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/BIMSoftwareDev/crystal.ui/actions/workflows/ci.yml)
[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#требования-и-сборка)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#требования-и-сборка)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#ключевые-особенности)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

---

> **Форк.** Это форк [andreev777/Crystal.UI](https://github.com/andreev777/Crystal.UI).
> Пакет форка — `BIMSoftwareDev.Crystal.UI` (NuGet), репозиторий — [BIMSoftwareDev/crystal.ui](https://github.com/BIMSoftwareDev/crystal.ui).
> Изменения форка — в [CHANGELOG.md](CHANGELOG.md), аудит и план — в [docs/AUDIT-2026-12.md](docs/AUDIT-2026-12.md), правила участия — в [CONTRIBUTING.md](CONTRIBUTING.md).

## Документация

- [docs/TOKENS.md](docs/TOKENS.md) — глоссарий токенов: все кисти `Crystal.Brush.*` (Light/Dark в hex),
  метрики, тени; генерируется из темы (`tools/gen_tokens_doc.py`).
- [docs/COMPANY-THEME.md](docs/COMPANY-THEME.md) — фирменный стиль поверх Crystal.UI (бренд за 6–10 ключей).
- [docs/COMPONENTS.md](docs/COMPONENTS.md) — индекс разделов демо по компонентам.
- [docs/REVIT-PLUGIN.md](docs/REVIT-PLUGIN.md) — Crystal.UI в Revit-плагине: DockablePane, тема, долгие операции.
- [docs/MIGRATION.md](docs/MIGRATION.md) — миграция с upstream `Crystal.UI` 1.0.0 и со своих стилей.
- [docs/SEMVER.md](docs/SEMVER.md) — публичный API, SemVer и deprecation.
- [docs/A11Y-FOCUS.md](docs/A11Y-FOCUS.md) — клавиатурный фокус: focus-ring’и контролов и их проверка.

## О проекте

**Crystal UI (`Crystal XAML ToolKit`)** — универсальный UI-кит для разработки современных корпоративных и десктопных WPF-приложений. Библиотека спроектирована с упором на чистую типографику, выверенные отступы, строгую систему семантических цветовых токенов и высокую производительность визуального дерева как на классическом **.NET Framework 4.8**, так и на **.NET 8**.

В репозиторий входят два проекта:
- **`Crystal.UI`** — основная библиотека тем, токенов, расширений разметки, Assist-свойств и элементов управления (`net48`; `net8.0-windows`).
- **`Crystal.UI.Demo`** — интерактивное демо-приложение (каталог компонентов с живым переключением темы, радиусов и просмотром XAML-кода).
- **`samples/CrystalClashRevitDemo`** — пример окон Revit-плагина поиска коллизий на Crystal.UI (скриншоты — в `samples/CrystalClashRevitDemo/screenshots`).

---

## Ключевые особенности

- **Эстетика shadcn/ui + паттерны Material Design** — аккуратные контуры, семантические поверхности (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), ненавязчивые микро-анимации и привычные для WPF присоединённые свойства (`*Assist`).
- **Единое пространство имён XAML** — все темы, контролы, расширения разметки и Assist-свойства доступны через общую схему `http://schemas.crystalui.dev/xaml` без нагромождения `clr-namespace`.
- **Двухуровневая система цвета (`Light` & `Dark`)** — базовые шкалы (`Crystal.Palette.*`), расширенные палитры (`Crystal.Palette.Display.*`), семантические кисти (`Crystal.Brush.*`) и реактивные расширения разметки `PaletteBrush` / `DisplayPaletteBrush`.
- **Динамическая шкала скруглений (`BaseRadius`)** — единое свойство `BaseRadius` в `CrystalTheme` автоматически пересчитывает всю геометрию интерфейса (`Sm`..`Xl4` и компонентные алиасы `Control`, `Card`, `Button`, `Window`) налету.
- **Производительность из коробки** — заморозка кистей (`po:Freeze="True"`), автоматическая генерация замороженных `SolidColorBrush` для палитр и ленивое кэширование векторной геометрии иконок.
- **Векторные иконки Lucide (`PackIcon`)** — встроенный набор иконок с поддержкой пресетов размеров, расширения разметки `{crystal:PackIcon}`, трансформаций (`Flip`, `Rotation`, аппаратный `Spin`) и семантических подложек `PackIconContainer`.
- **Полноценная оконная инфраструктура (`CrystalWindow`)** — кастомное окно со встроенными слотами под системный `Banner`, очередь уведомлений `Snackbar`, внутриоконный `DialogHost`, модальные окна `CrystalDialog` / `CrystalErrorDialog`.

---

## Быстрый старт

### 1. Установка пакета

Установите пакет `Crystal.UI` через .NET CLI или диспетчер пакетов NuGet (целевой фреймворк `net48` или `net8.0-windows` выбирается автоматически):

```bash
dotnet add package Crystal.UI
```

### 2. Подключение в `App.xaml`

Подключите корневой словарь `CrystalTheme` — он автоматически загрузит метрики, тени, шкалу радиусов, выбранную тему (`Light` или `Dark`) и при `IncludeControls="True"` применит базовые стили ко всем стандартным контролам WPF:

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

Для получения кастомного заголовка и встроенной инфраструктуры диалогов, баннеров и уведомлений используйте `CrystalWindow` в качестве корневого элемента окна:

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
                Content="Сохранить изменения" />
    </Grid>
</crystal:CrystalWindow>
```

> **Примечание:** убедитесь, что в code-behind (`MainWindow.xaml.cs`) базовый класс `Window` либо удалён из объявления `partial class MainWindow`, либо заменён на `CrystalWindow`.

### 4. Управление темой и радиусом из C#

Переключение цветовой схемы в рантайме:

```csharp
using Crystal.UI.Theming;

// Мгновенное переключение темы (Light / Dark)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

Динамическое изменение базового радиуса скруглений (`BaseRadius`) через подключённый экземпляр `CrystalTheme`:

```csharp
using System.Linq;
using System.Windows;
using Crystal.UI.Theming;

var crystalTheme = Application.Current.Resources.MergedDictionaries
    .OfType<CrystalTheme>()
    .FirstOrDefault();

if (crystalTheme is not null)
{
    crystalTheme.BaseRadius = 10; // Пересчитывает всю шкалу Crystal.Radius.* налету
}
```

При необходимости `CrystalTheme` можно инициализировать программно за один проход (например, при загрузке пользовательских настроек до показа главного окна):

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

---

## Рекомендации по работе с ресурсами в WPF

- **`DynamicResource` для тем и радиусов:** при создании собственных шаблонов и контейнеров обращайтесь к семантическим кистям (`Crystal.Brush.*`) и токенам скруглений (`Crystal.Radius.*`) через `{DynamicResource ...}`. Использование `{StaticResource ...}` зафиксирует значение на момент загрузки XAML, и элементы не обновятся при вызове `ThemeManager.SetTheme(...)` или изменении `BaseRadius`.
- **Расширения разметки палитр:** для прямой привязки к оттенкам цветовых шкал с автоматической реакцией на смену темы используйте `{crystal:PaletteBrush ...}` и `{crystal:DisplayPaletteBrush ...}` вместо ручного дублирования триггеров темы.
- **Модульное подключение:** если вам нужны только дизайн-токены и палитры без переопределения неявных стилей стандартных элементов WPF, установите `IncludeControls="False"` в `CrystalTheme`.

---

## Состав библиотеки

### Дизайн-токены
| Категория | Описание |
| :--- | :--- |
| **Colors** | Семантические кисти `Crystal.Brush.*` (поверхности, акценты, статусы `Primary`, `Success`, `Warning`, `Destructive`, `Done`, графики `Chart.1`..`Chart.5`), базовые и `Display`-шкалы палитры. |
| **Tokens** | Типографика (`Crystal.FontSize.Heading`, `Title`, `Body`, `Caption`), шкала отступов `Crystal.Spacing.*` (`4..32 px`), стандартные высоты контролов (`24..36 px`) и динамическая шкала `Crystal.Radius.*`. |

### Компоненты и контейнеры
| Компонент | Назначение |
| :--- | :--- |
| **Window / DialogHost** | `CrystalWindow`, нативные модальные окна `CrystalDialog` и `CrystalErrorDialog`, внутриоконный оверлей `DialogHost` и встроенное управление баннерами/уведомлениями. |
| **DrawerHost** | Выдвижные боковые панели навигации и контекстных инспекторов поверх контента. |
| **Actionbar** | Всплывающая инверсная панель пакетных и контекстных действий со счётчиком выбора, анимацией и закрытием по `Esc`. |
| **Banner & Snackbar** | Системные информационные полосы (`Subtle`, `Filled`, `Outline`; `Inline` / `Stacked`) и очередь всплывающих уведомлений. |
| **PackIcon** | Векторные иконки Lucide, расширение разметки `{crystal:PackIcon}` и контейнер `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
| **Button** | Кнопки различных вариантов и размеров, иконочные кнопки и настройка через `ButtonAssist`. |
| **Input** | Поля ввода, селекторы и текстовые контролы с поддержкой подсказок, иконок и состояний валидации. |
| **Card / GroupBox / Expander** | Карточки поверхностей с управлением скруглением и тенями (`ElevationAssist`), группирующие и сворачиваемые блоки. |
| **Badge & Tag** | Компактные индикаторы, счётчики и семантические метки. |
| **DataGrid / ListView / Tab / Menu** | Стилизованные таблицы, списки, вкладки, контекстные меню, `Divider`, `ProgressBar` и кастомный `ScrollViewer`. |

---

## Демо-приложение (`Crystal.UI.Demo`)

Проект **`Crystal.UI.Demo`** служит живой документацией и песочницей дизайн-системы:
- просмотр всех вариантов оформления, цветовых схем и состояний каждого контрола;
- кнопка инспектора **`</>`** рядом с любым примером (на базе `ShowMeTheXAML` и `AvalonEdit`) для просмотра и копирования готовой XAML-разметки;
- мгновенная проверка компонентов в темах **Light / Dark** и разных пресетах **BaseRadius** (`0 Sharp`, `4 Compact`, `6 Default`, `10 Rounded`).

<img src="docs/1.png" alt="Screen 1" />
<img src="docs/2.png" alt="Screen 2" />
<img src="docs/3.png" alt="Screen 3" />
<img src="docs/4.png" alt="Screen 4" />
<img src="docs/5.png" alt="Screen 5" />
<img src="docs/6.png" alt="Screen 6" />
---

## Витрина: окна плагина проверки коллизий (`samples/CrystalClashRevitDemo`)

Демо-окна гипотетического Revit-плагина **ClashCheck**, собранные только из контролов и токенов
библиотеки: поиск коллизий, таблица результатов, карточка коллизии и редактор правил в тёмной теме.
XAML-исходники — в `samples/CrystalClashRevitDemo/Windows`, HTML-превью — в
`samples/CrystalClashRevitDemo/preview`, галерея — `samples/CrystalClashRevitDemo/screenshots.html`.

<table>
<tr>
<td><img src="samples/CrystalClashRevitDemo/screenshots/01-search.png" alt="Поиск коллизий" /></td>
<td><img src="samples/CrystalClashRevitDemo/screenshots/02-results.png" alt="Результаты проверки" /></td>
</tr>
<tr>
<td><img src="samples/CrystalClashRevitDemo/screenshots/03-detail.png" alt="Карточка коллизии" /></td>
<td><img src="samples/CrystalClashRevitDemo/screenshots/04-rules-dark.png" alt="Правила проверки, тёмная тема" /></td>
</tr>
</table>

### Композиты для плагинов (`Crystal.UI.Demo`)

Готовые композиционные блоки из демо-приложения (без новых контролов — только `Card`, `Tag`, `Badge`,
`TreeView`, `ListView`, `CheckBox`, `Button`): браузер модели, редактор правил и карточка элемента.
HTML-превью — в `docs/preview/composites`.

<table>
<tr>
<td><img src="docs/composites/model-browser.png" alt="Браузер модели" /></td>
</tr>
<tr>
<td><img src="docs/composites/rules-editor.png" alt="Редактор правил проверки" /></td>
</tr>
<tr>
<td><img src="docs/composites/element-card.png" alt="Карточка элемента" /></td>
</tr>
</table>
---

## Структура репозитория

```text
├── Crystal.UI/               # Исходный код библиотеки стилей, тем и контролов (net48; net8.0-windows)
├── Crystal.UI.Demo/          # Демо-приложение и интерактивный каталог компонентов
├── samples/CrystalClashRevitDemo/ # Демо-окна Revit-плагина поиска коллизий
├── Crystal.UI.slnx           # Файл решения (XML Solution format)
└── LICENSE.txt               # Лицензионное соглашение
```

---

## Требования и сборка

### Для использования пакета в приложении
- **ОС:** Windows 10 / Windows 11 (или Windows Server с поддержкой Desktop Experience)
- **Целевой фреймворк:** `.NET Framework 4.8` или `.NET 8.0+` (`net8.0-windows`)

### Для сборки репозитория из исходников
- **IDE:** Visual Studio 2022 (**17.13+** или **17.10+** с включённой поддержкой `.slnx`) либо JetBrains Rider **2024.2+**
- **SDK:** `.NET Framework 4.8 Developer Pack` и `.NET 8 SDK` (для CLI-сборки файла `.slnx` напрямую рекомендуется **.NET SDK 9.0.200+**)

Клонирование и запуск демо-приложения из командной строки:

```bash
git clone https://github.com/andreev777/Crystal.UI.git
cd Crystal.UI

# Сборка решения (при наличии .NET SDK 9.0.200+)
dotnet build Crystal.UI.slnx -c Release

# Либо сборка и запуск напрямую через проект (если установлен только .NET 8 SDK)
dotnet run --project Crystal.UI.Demo -c Release -f net8.0-windows
```

---

## Лицензия

Условия распространения и использования указаны в файле [LICENSE.txt](LICENSE.txt).