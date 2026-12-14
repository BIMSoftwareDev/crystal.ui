<div align="center">

<!-- Если положишь docs/logo.svg в репозиторий, раскомментируй строку ниже -->
<!-- <img src="docs/logo.svg" width="84" height="84" alt="Crystal UI Logo" /> -->

# Crystal UI

**Современная дизайн-система и библиотека XAML-компонентов для WPF**  
Выразительность и удобные паттерны **Material Design** в сочетании с лаконичной инженерной эстетикой **shadcn/ui**.

[![Target Frameworks](https://img.shields.io/badge/.NET%20Framework-4.8-0969DA?style=flat-square)](#требования-и-сборка)
[![Target Frameworks](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=flat-square)](#требования-и-сборка)
[![UI Framework](https://img.shields.io/badge/WPF-XAML-25292E?style=flat-square)](#ключевые-особенности)
[![License](https://img.shields.io/badge/License-see%20LICENSE.txt-1A7F37?style=flat-square)](LICENSE.txt)

</div>

---

## О проекте

**Crystal UI (`Crystal XAML ToolKit`)** — универсальный UI-кит для разработки современных корпоративных и десктопных WPF-приложений. Библиотека спроектирована с упором на чистую типографику, выверенные отступы, строгую систему семантических цветовых токенов и высокую производительность визуального дерева как на классическом **.NET Framework 4.8**, так и на **.NET 8**.

В репозиторий входят два проекта:
- **`Crystal.UI`** — основная библиотека тем, токенов, расширений разметки, Assist-свойств и элементов управления.
- **`Crystal.UI.Demo`** — интерактивное демо-приложение (каталог компонентов с живым переключением темы, радиусов и просмотром XAML-кода).

---

## Ключевые особенности

- **Эстетика shadcn/ui + паттерны Material Design** — аккуратные контуры, семантические поверхности (`Background`, `Inset`, `Card`, `Popover`, `Header`, `Actionbar`), ненавязчивые микро-анимации и привычные для WPF присоединённые свойства (`*Assist`).
- **Двухуровневая система цвета (`Light` & `Dark`)** — базовые шкалы (`Crystal.Palette.*`), расширенные палитры (`Crystal.Palette.Display.*`), семантические кисти (`Crystal.Brush.*`) и реактивные расширения разметки `PaletteBrush` / `DisplayPaletteBrush`.
- **Динамическая шкала скруглений (`BaseRadius`)** — единое свойство `BaseRadius` в `CrystalTheme` автоматически пересчитывает всю геометрию интерфейса (`Sm`..`Xl4` и компонентные алиасы `Control`, `Card`, `Button`, `Window`) налету.
- **Производительность из коробки** — заморозка кистей (`po:Freeze="True"`), автоматическая генерация замороженных `SolidColorBrush` для палитр и ленивое кэширование векторной геометрии иконок.
- **Векторные иконки Lucide (`PackIcon`)** — встроенный набор иконок с поддержкой пресетов размеров, расширения разметки `{controls:PackIcon}`, трансформаций (`Flip`, `Rotation`, аппаратный `Spin`) и семантических подложек `PackIconContainer`.
- **Полноценная оконная инфраструктура (`CrystalWindow`)** — кастомное окно со встроенными слотами под системный `Banner`, очередь уведомлений `Snackbar`, внутриоконный `DialogHost`, модальные окна `CrystalDialog` / `CrystalErrorDialog` и скоуп затемнения `EnterModal()`.

---

## Быстрый старт

### 1. Подключение в `App.xaml`

Подключите корневой словарь `CrystalTheme` — он автоматически загрузит метрики, тени, шкалу радиусов, выбранную тему (`Light` или `Dark`) и стили всех контролов:

```xml
<Application x:Class="MyApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:crystal="clr-namespace:Crystal.UI.Theming;assembly=Crystal.UI">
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

### 2. Управление темой и радиусом из C#

```csharp
using Crystal.UI.Theming;

// Переключение темы в рантайме (Light / Dark)
ThemeManager.SetTheme(CrystalThemeVariant.Dark);
```

При необходимости `CrystalTheme` можно инициализировать программно за один проход:

```csharp
var theme = new CrystalTheme(
    theme: CrystalThemeVariant.Light,
    baseRadius: 6,
    includeControls: true);

Application.Current.Resources.MergedDictionaries.Add(theme);
```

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
| **PackIcon** | Векторные иконки Lucide, расширение разметки `{controls:PackIcon}` и контейнер `PackIconContainer` (`Outline`, `Subtle`, `Soft`, `Filled`, `Ghost`). |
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

---

## Структура репозитория

```text
├── Crystal.UI/               # Исходный код библиотеки стилей, тем и контролов (net48; net8.0-windows)
├── Crystal.UI.Demo/          # Демо-приложение и интерактивный каталог компонентов
├── Crystal.UI.slnx           # Файл решения (XML Solution format)
└── LICENSE.txt               # Лицензионное соглашение
```

---

## Требования и сборка

- **ОС:** Windows 10 / Windows 11
- **IDE:** Visual Studio 2022 (версия **17.10+** для поддержки формата `.slnx`) или JetBrains Rider 2024.2+
- **SDK:** .NET 8 SDK и .NET Framework 4.8 Developer Pack

Клонирование и запуск демо-приложения из командной строки:

```bash
git clone https://github.com/<your-account>/<your-repo>.git
cd <your-repo>
dotnet build Crystal.UI.slnx -c Release
dotnet run --project Crystal.UI.Demo -f net8.0-windows
```

---

## Лицензия

Условия распространения и использования указаны в файле [LICENSE.txt](LICENSE.txt).