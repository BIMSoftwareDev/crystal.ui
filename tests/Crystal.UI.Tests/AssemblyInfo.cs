using Xunit;

// ThemeManager is static state, so the tests run sequentially.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
