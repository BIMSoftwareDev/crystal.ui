# Участие в разработке

Форк Crystal.UI (BIMSoftwareDev). Спасибо, что хотите помочь!

## Ветки

- `main` — стабильная ветка, только merge-коммиты (PR из `develop` или `feature/*`).
- `develop` — интеграционная ветка.
- `feature/<краткое-имя>`, `fix/<краткое-имя>` — рабочие ветки от `develop`.

Правки — только через pull request в `develop`; в `main` — из `develop` после зелёного CI.

## Сборка и тесты (нужен Windows)

Требуется .NET SDK (9.0.200+ для `.slnx`; для проекта без решения достаточно .NET 8 SDK):

```powershell
dotnet build Crystal.UI.slnx -c Release
dotnet test tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj -c Release
# демо-приложение
dotnet run --project src/Crystal.UI.Demo -c Release -f net8.0-windows
```

Библиотека мультицелевая: `net48;net8.0-windows` — обе цели должны собираться без ошибок.
На Linux/macOS WPF-проекты не собираются: CI гоняет сборку и тесты на `windows-latest`.

## Правила кода

- Семантические цвета и размеры — только токенами `Crystal.*`; сырой `#RRGGBB` в XAML тем запрещён
  (проверяется тестом). Новый цвет — в оба файла `Palette.Light.xaml` и `Palette.Dark.xaml`
  и в оба `Schemes/Light.xaml` / `Schemes/Dark.xaml` с одинаковым набором ключей.
- Именование ключей: `Crystal.Brush.<Смысл>[.<Состояние>]`, `Crystal.Radius.<Шаг>`,
  `Crystal.FontSize.*`, `Crystal.Spacing.*`, `Crystal.Motion.*`.
- Публичный API — это контракт: переименование/удаление — только в мажорной версии, сначала `[Obsolete]`.
- Соблюдайте `.editorconfig`; новые файлы C# — file-scoped namespace, `Nullable`, 4 пробела.
- Присоединённые свойства — `*Assist`, стили — `Crystal.<Control>[.<Variant>]`.

## Тесты

- Новое поведение — новый тест в `tests/Crystal.UI.Tests` (xUnit).
- Тесты темы читают XAML из репозитория (`RepoPaths`) — правьте XAML так, чтобы паритет и
  разрешимость ресурсов оставались зелёными.
- WPF-типы создавайте внутри `StaRunner.Run(...)` (STA-поток с Dispatcher).

## Коммиты и PR

- Коммит — в императиве, с областью: `fix(DialogHost): use Crystal.Brush.Overlay token`.
- PR: описание «что/зачем», скриншоты до/после для визуальных изменений (Light и Dark),
  отметка «Closes #…».
- Изменение поведения — строка в `CHANGELOG.md` (раздел `[Unreleased]`).

## Лицензия

Присылая PR, вы соглашаетесь, что ваш вклад лицензируется по MIT (см. `LICENSE.txt`).
