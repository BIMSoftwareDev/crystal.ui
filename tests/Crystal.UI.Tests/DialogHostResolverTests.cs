using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Shared dialog-host resolution facts (round-14 F14-ARCH-13): the ancestor walk and the
/// identifier lookup are one resolver, so both mechanisms return the same host.
/// </summary>
public class DialogHostResolverTests
{
    [Fact]
    public void Ancestor_and_identifier_resolution_agree_on_the_same_host()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

            var text = new TextBlock { Text = "content" };
            var inner = new Border { Child = text };
            var host = new DialogHost { Identifier = "main", Content = inner };
            var hosts = new DialogHosts();
            hosts.Items.Add(host);

            var root = new Border { Child = hosts, Width = 400, Height = 300 };
            root.Measure(new Size(400, 300));
            root.Arrange(new Rect(0, 0, 400, 300));
            root.UpdateLayout();

            Assert.Same(host, DialogHostResolver.TryFindAncestor(text));
            Assert.Same(host, DialogHostResolver.TryFindAncestor(inner));
            Assert.Same(host, DialogHostResolver.TryFindByIdentifier(hosts, "main"));
            Assert.Same(host, hosts.FindByIdentifier("main"));
            Assert.Null(DialogHostResolver.TryFindByIdentifier(hosts, "missing"));
            Assert.Null(DialogHostResolver.TryFindAncestor(new TextBlock()));
        });
    }
}
