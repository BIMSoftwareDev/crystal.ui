## Что сделано

<!-- Кратко: что и зачем. Ссылка на issue: Closes #... -->

## Как проверено

- [ ] `dotnet build Crystal.UI.slnx -c Release` (net48 + net8.0-windows)
- [ ] `dotnet test tests/Crystal.UI.Tests/Crystal.UI.Tests.csproj -c Release`
- [ ] Визуальные изменения проверены в Light и Dark (скриншоты до/после приложены)
- [ ] Строка добавлена в `CHANGELOG.md` (`[Unreleased]`)

## Чеклист для UI-компонентов

- [ ] Используются только токены `Crystal.*`, новых сырых hex-цветов нет
- [ ] Ключи Light и Dark изменены синхронно (палитра и схемы)
- [ ] Фокус с клавиатуры видим, клавиатурная навигация проверена
- [ ] Публичный API: переименований/удалений нет, либо есть `[Obsolete]` и пометка `BREAKING`
