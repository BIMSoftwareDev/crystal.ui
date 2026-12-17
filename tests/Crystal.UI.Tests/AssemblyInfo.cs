using Xunit;

// ThemeManager — статическое состояние, поэтому тесты выполняем последовательно.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
