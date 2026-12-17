# CompanyTheme: фирменный стиль поверх Crystal.UI

Crystal.UI строит все цвета через семантические кисти `Crystal.Brush.*`
(`Primary`, `Accent`, `Border`, `Foreground`, …). Чтобы перекрасить приложение
под бренд, не нужно править библиотеку: достаточно переопределить несколько
семантических ключей своим словарём, объединённым **после** темы.

## Минимальный пример

`Themes/CompanyTheme.xaml` в вашем приложении:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

    <!-- 1. Акцент: кнопки Primary, фокус-кольцо, ссылки, выбранные элементы -->
    <SolidColorBrush x:Key="Crystal.Brush.Primary"        Color="#0057B8" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Primary.Hover"  Color="#004A9C" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Primary.Pressed" Color="#003F86" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Accent"          Color="#E6F0FA" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Accent.Foreground" Color="#003F86" po:Freeze="True" />

    <!-- 2. Каркас: поверхности и границы -->
    <SolidColorBrush x:Key="Crystal.Brush.Background" Color="#FFFFFF" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Card"       Color="#FFFFFF" po:Freeze="True" />
    <SolidColorBrush x:Key="Crystal.Brush.Border"     Color="#D0D7DE" po:Freeze="True" />
</ResourceDictionary>
```

`App.xaml` — словарь бренда ставится **после** темы, поэтому выигрывает при поиске ресурса:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <crystal:CrystalTheme Theme="Light" IncludeControls="False" />
            <ResourceDictionary Source="/Themes/CompanyTheme.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

## Что переопределять в первую очередь

| Токен | Что красит |
| --- | --- |
| `Crystal.Brush.Primary`, `.Hover`, `.Pressed`, `.Foreground` | основная кнопка, фокус-кольцо, ссылки, активные пункты |
| `Crystal.Brush.Accent`, `.Foreground` | выбранные строки, подсветка, лёгкие подложки |
| `Crystal.Brush.Background`, `Card`, `Popover`, `Background.Inset` | поверхности окна и карточек |
| `Crystal.Brush.Border`, `Border.Muted` | рамки и разделители |
| `Crystal.Brush.Foreground`, `Muted.Foreground`, `Pale.Foreground` | основной / вторичный / третичный текст |

Полный список ключей — в `src/Crystal.UI/Themes/Schemes/Light.xaml` (и `Dark.xaml`):
все 200+ семантических кистей названы по смыслу.

## Тёмная тема

Для бренда нужно переопределить оба варианта: положите тот же набор ключей
в `Themes/CompanyTheme.Dark.xaml` с цветами для тёмного фона и переключайте
словарь вместе с `ThemeManager.SetTheme(...)`, либо задайте только акцент —
он один и тот же в обеих темах.

## Шрифты и заголовки

```xml
<!-- Свой шрифт заголовков вместо Comfortaa -->
<FontFamily x:Key="Crystal.FontFamily.Heading">Segoe UI</FontFamily>
```

## Правила проверки

- После изменения акцента прогоните `python tools/contrast_audit.py`, если
  переопределяете `Primary`/`Accent`/`Destructive` — контраст текста на них
  должен быть не ниже 4.5:1.
- Тесты `tests/Crystal.UI.Tests` следят за паритетом ключей Light/Dark и
  разрешимостью ссылок: новые/переименованные ключи в теме должны быть в обеих схемах.
