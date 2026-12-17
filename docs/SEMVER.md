# Политика версионирования и публичного API

Форк Crystal.UI следует [Semantic Versioning](https://semver.org/lang/ru/) и
[Keep a Changelog](https://keepachangelog.com/ru/1.1.0/).

## Что считается публичным API

- Все `public` / `protected` типы и члены сборки `Crystal.UI` (исключение — пространство имён
  `Crystal.UI.Internal`).
- Ключи ресурсов темы: `Crystal.Brush.*`, `Crystal.FontSize.*`, `Crystal.Radius.*`, `Crystal.Spacing.*`,
  `Crystal.Motion.*`, стили `Crystal.Button.*`, `Crystal.Card.*`, `Crystal.DataGrid.*` и т.д.
- Присоединённые свойства `*Assist` и их имена.

Снимок публичного API — `tests/Crystal.UI.Tests/PublicApi.snapshot.txt`; тест
`PublicApiSnapshotTests` падает при любом расхождении и показывает diff.

## Правила повышения версии

| Версия | Когда |
| --- | --- |
| **MAJOR** | Удаление/переименование публичного типа, члена, ключа темы или стиля; смена сигнатуры; изменение поведения по умолчанию, ломающее существующий код |
| **MINOR** | Новый контрол, `*Assist`-свойство, токен, конвертер, значение enum, новая схема; обратно-совместимое расширение поведения |
| **PATCH** | Исправления багов, контраста, документации; внутренние изменения без изменения API |

Пока мажорная версия `1.x`: ломающие изменения запрещены, вместо них — `[Obsolete]`.

## Процедура deprecation

1. Пометить член `[Obsolete("Причина. Используйте <замена>. Удаление в 2.0.")]`.
2. Внести `Crystal.Brush.Deprecated`-подобных обозначений нет: старый ключ темы оставить на месте.
3. Держать не менее двух MINOR-релизов (минимум 3 месяца).
4. Удалить в следующем MAJOR, отметив `BREAKING` в `CHANGELOG.md`.

## Чеклист при изменении API

- [ ] `dotnet test` зелёный; при намеренном изменении API обновить `PublicApi.snapshot.txt`.
- [ ] Строка в `CHANGELOG.md` (`[Unreleased]`): `Added` / `Changed` / `Deprecated` / `Removed` / `Fixed`.
- [ ] Ключи тем добавлены/изменены синхронно в `Schemes/Light.xaml` и `Schemes/Dark.xaml` (паритет проверяет тест).
- [ ] При изменении цветов — `python tools/contrast_audit.py` проходит (WCAG AA).
- [ ] Ссылка на PR с пояснением «зачем» (issue или ADR-заметка в описании).
