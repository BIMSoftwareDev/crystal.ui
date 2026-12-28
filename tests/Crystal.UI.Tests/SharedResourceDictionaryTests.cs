using System.Reflection;
using System.Windows;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// SharedResourceDictionary transaction facts (round-11 F11-ARCH-03): a cyclic snapshot is
/// detected before caching and rolled back, the process-wide LRU cache is bounded
/// (round-16 F16-ARCH-05), an over-deep merged chain trips the copy depth bound into the
/// same rollback (round-16 F16-ARCH-06), and a null Source clears the contribution like
/// ResourceDictionary.Source does.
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

    // Fixture inserts must keep the LRU bookkeeping (node map + access order) consistent
    // with the dictionary, exactly like the production InsertSnapshot does
    // (round-16 F16-ARCH-05); writing the dictionary alone desynchronizes eviction.
    private static object CacheLock()
    {
        var field = typeof(SharedResourceDictionary).GetField(
            "_cacheLock", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return field!.GetValue(null)!;
    }

    private static Dictionary<Uri, LinkedListNode<Uri>> CacheNodes()
    {
        var field = typeof(SharedResourceDictionary).GetField(
            "_cacheNodes", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return (Dictionary<Uri, LinkedListNode<Uri>>)field!.GetValue(null)!;
    }

    private static LinkedList<Uri> CacheOrder()
    {
        var field = typeof(SharedResourceDictionary).GetField(
            "_cacheOrder", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return (LinkedList<Uri>)field!.GetValue(null)!;
    }

    private static void CacheInsert(Uri uri, ResourceDictionary snapshot)
    {
        lock (CacheLock())
        {
            var nodes = CacheNodes();
            var order = CacheOrder();
            if (nodes.TryGetValue(uri, out var node))
            {
                order.Remove(node);
            }

            nodes[uri] = order.AddLast(uri);
            Cache()[uri] = snapshot;
        }
    }

    private static void CacheRemove(Uri uri)
    {
        lock (CacheLock())
        {
            var nodes = CacheNodes();
            if (nodes.TryGetValue(uri, out var node))
            {
                CacheOrder().Remove(node);
                nodes.Remove(uri);
            }

            Cache().Remove(uri);
        }
    }

    private static void CacheClearAll()
    {
        lock (CacheLock())
        {
            Cache().Clear();
            CacheNodes().Clear();
            CacheOrder().Clear();
        }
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
            CacheInsert(uri, snapshot);
            try
            {
                Assert.Throws<InvalidOperationException>(() => shared.Source = uri);
                Assert.Null(shared.Source);
                Assert.Empty(shared.MergedDictionaries);
            }
            finally
            {
                CacheRemove(uri);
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
            CacheInsert(uri, snapshot);
            try
            {
                var ex = Assert.Throws<InvalidOperationException>(() => shared.Source = uri);
                Assert.Contains("cyclic", ex.Message);
                Assert.Null(shared.Source);
                Assert.Empty(shared.MergedDictionaries);
            }
            finally
            {
                CacheRemove(uri);
            }
        });
    }

    [Fact]
    public void Merged_chain_deeper_than_the_copy_bound_is_rolled_back()
    {
        StaRunner.Run(() =>
        {
            // Round-16 F16-ARCH-06: CopyEntries recurses per merged level; a 300-deep
            // acyclic chain must trip the depth bound (256) into the setter rollback
            // instead of overflowing the stack.
            var snapshot = new ResourceDictionary();
            var current = snapshot;
            for (var i = 0; i < 300; i++)
            {
                var next = new ResourceDictionary();
                current.MergedDictionaries.Add(next);
                current = next;
            }

            var uri = new Uri("pack://application:,,,/Crystal.UI;component/Themes/Schemes/__deep__.xaml", UriKind.Absolute);
            CacheInsert(uri, snapshot);
            try
            {
                var shared = new SharedResourceDictionary();
                var ex = Assert.Throws<InvalidOperationException>(() => shared.Source = uri);
                Assert.Contains("depth", ex.Message);
                Assert.Null(shared.Source);
                Assert.Empty(shared.MergedDictionaries);
            }
            finally
            {
                CacheRemove(uri);
            }
        });
    }

    [Fact]
    public void Cache_is_bounded()
    {
        StaRunner.Run(() =>
        {
            CacheClearAll();
            for (var i = 0; i < 70; i++)
            {
                CacheInsert(
                    new Uri($"pack://application:,,,/Crystal.UI;component/Themes/Schemes/__dummy{i}.xaml", UriKind.Absolute),
                    new ResourceDictionary());
            }

            var dictionary = new SharedResourceDictionary { Source = LightSchemeUri };

            Assert.True(Cache().Count <= 64, $"expected a bounded cache, got {Cache().Count} entries");
            Assert.NotEmpty(dictionary.MergedDictionaries);
        });
    }

    /// <summary>Round-20 F20-ARCH-07: a failed Source switch rolls the previous merged
    /// copy back at its original index, not appended last over the overriding
    /// dictionary that followed it.</summary>
    [Fact]
    public void Failed_source_switch_restores_the_previous_merged_position()
    {
        StaRunner.Run(() =>
        {
            var shared = new SharedResourceDictionary { Source = LightSchemeUri };
            var copy = Assert.Single(shared.MergedDictionaries);
            var overriding = new ResourceDictionary();
            shared.MergedDictionaries.Add(overriding);

            var host = new ResourceDictionary();
            host.MergedDictionaries.Add(shared);
            var snapshot = new ResourceDictionary();
            snapshot.MergedDictionaries.Add(host);

            var uri = new Uri("pack://application:,,,/Crystal.UI;component/Themes/Schemes/__pos__.xaml", UriKind.Absolute);
            CacheInsert(uri, snapshot);
            try
            {
                Assert.Throws<InvalidOperationException>(() => shared.Source = uri);
            }
            finally
            {
                CacheRemove(uri);
            }

            Assert.Equal(LightSchemeUri, shared.Source);
            Assert.Equal(2, shared.MergedDictionaries.Count);
            Assert.Same(copy, shared.MergedDictionaries[0]);
            Assert.Same(overriding, shared.MergedDictionaries[1]);
        });
    }
}
