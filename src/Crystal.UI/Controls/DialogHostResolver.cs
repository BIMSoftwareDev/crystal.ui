using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Shared dialog-host resolution (round-14 F14-ARCH-13): the ancestor walk and
    /// the identifier lookup used to live in two unshared mechanisms that had to agree on
    /// which host owns a piece of content.</summary>
    internal static class DialogHostResolver
    {
        /// <summary>Walks up the visual and the logical tree from <paramref name="current"/>
        /// (inclusive) and returns the containing <see cref="DialogHost"/>, or <c>null</c>.</summary>
        internal static DialogHost? TryFindAncestor(DependencyObject? current)
        {
            while (current is not null)
            {
                if (current is DialogHost dialogHost)
                {
                    return dialogHost;
                }

                var visualParent = current is Visual ? VisualTreeHelper.GetParent(current) : null;
                current = visualParent ?? LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        /// <summary>Finds the host with the given <see cref="DialogHost.Identifier"/> among a
        /// <see cref="DialogHosts"/> container's items, realized or not.</summary>
        internal static DialogHost? TryFindByIdentifier(DialogHosts hosts, object? identifier)
        {
            if (identifier is null)
            {
                return null;
            }

            var count = hosts.Items.Count;
            for (var i = 0; i < count; i++)
            {
                var host = hosts.ItemContainerGenerator.ContainerFromIndex(i) as DialogHost
                           ?? hosts.Items[i] as DialogHost;

                if (host is not null && Equals(host.Identifier, identifier))
                {
                    return host;
                }
            }

            return null;
        }
    }
}
