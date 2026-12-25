using System.Reflection;
using System.Windows;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// SharedResourceDictionary transaction facts (round-11 F11-ARCH-03): a cyclic snapshot is
/// detected before caching and rolled back, the per-thread cache is bounded, and a null
/// Source clears the contribution like ResourceDictionary.Source does.
/// </summary>
public class SharedResourceDictionaryTests
{
    private static readonly Uri LightSchemeUri = new(
        "pack://application:,,,/Crystal.UI;component/Themes/Schemes/Light.xaml", UriKind.Absolute);

    private static Dictionary<Uri, ResourceDictionary> Cache()
    {
        var field = typeof(SharedResourceDictionary).GetField(
            "_sharedCache", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return (Dictionary<Uri, ResourceDictionary>)field!.GetValue(null)!;
    }

    [Fact]
    public void Null_source_clears_the_merged_contribution()
    {
        StaRunner.Run(() =>
        {
            var dictionary = new SharedResourceDictionary { Source = LightSchemeUri };
            Assert.NotEmpty(dictionary.MergedDictionaries);

            dictionary.Source = null;

            Assert.Null(dictionary.Source);
            Assert.Empty(dictionary.MergedDictionaries);
        });
    }

    [Fact]
    public void Cyclic_snapshot_is_rolled_back_and_not_cached()
    {
        StaRunner.Run(() =>
        {
            var shared = new SharedResourceDictionary();
            var host = new ResourceDictionary();
            host.MergedDictionaries.Add(shared);
            var snapshot = new ResourceDictionary();
            snapshot.MergedDictionaries.Add(host);

            var uri = new Uri("pack://application:,,,/Crystal.UI;component/Themes/Schemes/__cycle__.xaml", UriKind.Absolute);
            var cache = Cache();
            cache[uri] = snapshot;
            try
            {
                Assert.Throws<InvalidOperationException>(() => shared.Source = uri);
                Assert.Null(shared.Source);
                Assert.Empty(shared.MergedDictionaries);
            }
            finally
            {
                cache.Remove(uri);
            }
        });
    }

    [Fact]
    public void Cyclic_merged_graph_inside_the_snapshot_is_rolled_back_and_not_cached()
    {
        StaRunner.Run(() =>
        {
            var shared = new SharedResourceDictionary();
            var snapshot = new ResourceDictionary();
            var a = new ResourceDictionary();
            var b = new ResourceDictionary();
            a.MergedDictionaries.Add(b);
            b.MergedDictionaries.Add(a);
            snapshot.MergedDictionaries.Add(a);

            var uri = new Uri("pack://application:,,,/Crystal.UI;component/Themes/Schemes/__innercycle__.xaml", UriKind.Absolute);
            var cache = Cache();
            cache[uri] = snapshot;
            try
            {
                var ex = Assert.Throws<InvalidOperationException>(() => shared.Source = uri);
                Assert.Contains("cyclic", ex.Message);
                Assert.Null(shared.Source);
                Assert.Empty(shared.MergedDictionaries);
            }
            finally
            {
                cache.Remove(uri);
            }
        });
    }

    [Fact]
    public void Cache_is_bounded()
    {
        StaRunner.Run(() =>
        {
            var cache = Cache();
            cache.Clear();
            for (var i = 0; i < 70; i++)
            {
                cache[new Uri($"pack://application:,,,/Crystal.UI;component/Themes/Schemes/__dummy{i}.xaml", UriKind.Absolute)] =
                    new ResourceDictionary();
            }

            var dictionary = new SharedResourceDictionary { Source = LightSchemeUri };

            Assert.True(cache.Count <= 64, $"expected a bounded cache, got {cache.Count} entries");
            Assert.NotEmpty(dictionary.MergedDictionaries);
        });
    }
}
