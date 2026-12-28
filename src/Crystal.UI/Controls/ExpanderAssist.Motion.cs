using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties for appearance, header slots, animation and grouping of an <c>Expander</c>;
    /// this part covers the expand and collapse animation and the accordion group.
    /// </summary>
    public static partial class ExpanderAssist
    {
        #region Motion & Accordion GroupName

        /// <summary>Identifies the <c>IsAnimated</c> attached property. Deprecated without effect; removal in 2.0.</summary>
        [Obsolete("ExpanderAssist.IsAnimated never drove the expander motion: the template animates from the Crystal.Motion theme tokens. Removal in 2.0.", false)]
        public static readonly DependencyProperty IsAnimatedProperty =
            DependencyProperty.RegisterAttached(
                "IsAnimated",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the expand and collapse of the expander is animated; on by default. Deprecated without effect; removal in 2.0.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Obsolete("ExpanderAssist.IsAnimated never drove the expander motion: the template animates from the Crystal.Motion theme tokens. Removal in 2.0.", false)]
        public static bool GetIsAnimated(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsAnimatedProperty);
        }

        /// <summary>Sets whether the expand and collapse of the expander is animated. Deprecated without effect; removal in 2.0.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        [Obsolete("ExpanderAssist.IsAnimated never drove the expander motion: the template animates from the Crystal.Motion theme tokens. Removal in 2.0.", false)]
        public static void SetIsAnimated(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsAnimatedProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>AnimationDuration</c> attached property. Deprecated without effect; removal in 2.0.</summary>
        [Obsolete("ExpanderAssist.AnimationDuration never drove the expander motion: the template animates from the Crystal.Motion theme tokens. Removal in 2.0.", false)]
        public static readonly DependencyProperty AnimationDurationProperty =
            DependencyProperty.RegisterAttached(
                "AnimationDuration",
                typeof(Duration),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(_defaultAnimationDuration));

        /// <summary>Gets how long the expand and collapse animation of the expander lasts. Deprecated without effect; removal in 2.0.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Obsolete("ExpanderAssist.AnimationDuration never drove the expander motion: the template animates from the Crystal.Motion theme tokens. Removal in 2.0.", false)]
        public static Duration GetAnimationDuration(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Duration)element.GetValue(AnimationDurationProperty);
        }

        /// <summary>Sets how long the expand and collapse animation of the expander lasts. Deprecated without effect; removal in 2.0.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        [Obsolete("ExpanderAssist.AnimationDuration never drove the expander motion: the template animates from the Crystal.Motion theme tokens. Removal in 2.0.", false)]
        public static void SetAnimationDuration(DependencyObject element, Duration value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AnimationDurationProperty, value);
        }

        /// <summary>
        /// Combines several <see cref="Expander"/> controls into an accordion with single expansion:
        /// opening one item automatically collapses the other items with the same <c>GroupName</c> within one root container/window.
        /// </summary>
        public static readonly DependencyProperty GroupNameProperty =
            DependencyProperty.RegisterAttached(
                "GroupName",
                typeof(string),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, OnGroupNameChanged));

        /// <summary>Gets the accordion group of the expander: expanders that share a group name collapse each other when one of them opens.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetGroupName(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(GroupNameProperty);
        }

        /// <summary>Sets the accordion group of the expander; an empty value leaves it out of any group.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetGroupName(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(GroupNameProperty, value);
        }

        private static void OnGroupNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Expander expander)
                return;

            var oldName = e.OldValue as string;
            var newName = e.NewValue as string;

            if (!string.IsNullOrEmpty(oldName))
                UnregisterFromGroup(oldName!, expander);

            if (!string.IsNullOrEmpty(newName))
            {
                // Lazy registration (round-18 F18-ARCH-06): a never-loaded expander
                // never enters the group map, so minting group names for expanders
                // that are never shown cannot accumulate entries for the process
                // life. Loading registers (OnGroupedExpanderLoaded), and the
                // Expanded handler registers on first expansion.
                if (expander.IsLoaded)
                {
                    RegisterInGroup(newName!, expander);
                }

                expander.Expanded -= OnGroupedExpanderExpanded;
                expander.Expanded += OnGroupedExpanderExpanded;
                expander.Loaded -= OnGroupedExpanderLoaded;
                expander.Loaded += OnGroupedExpanderLoaded;
                expander.Unloaded -= OnGroupedExpanderUnloaded;
                expander.Unloaded += OnGroupedExpanderUnloaded;

                if (expander.IsExpanded && expander.IsLoaded)
                    CollapsePeers(expander, newName!);
            }
            else
            {
                expander.Expanded -= OnGroupedExpanderExpanded;
                expander.Loaded -= OnGroupedExpanderLoaded;
                expander.Unloaded -= OnGroupedExpanderUnloaded;
            }
        }

        private static void OnGroupedExpanderLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Expander expander)
                return;

            var groupName = GetGroupName(expander);
            if (!string.IsNullOrEmpty(groupName))
            {
                // Re-register after an unload (round-17 F17-ARCH-02): Unloaded removed the
                // entry, and registration is deduplicated, so a plain (re)load is a no-op here.
                RegisterInGroup(groupName!, expander);
                if (expander.IsExpanded)
                    CollapsePeers(expander, groupName!);
            }
        }

        private static void OnGroupedExpanderExpanded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(sender, e.OriginalSource) || sender is not Expander expander)
                return;

            var groupName = GetGroupName(expander);
            if (!string.IsNullOrEmpty(groupName))
            {
                // Registration on first expansion (round-18 F18-ARCH-06): an expander
                // expanded before it loaded still joins its group here; the
                // registration itself is deduplicated.
                RegisterInGroup(groupName!, expander);
                CollapsePeers(expander, groupName!);
            }
        }

        private static void OnGroupedExpanderUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Expander expander)
                return;

            var groupName = GetGroupName(expander);
            if (!string.IsNullOrEmpty(groupName))
            {
                UnregisterFromGroup(groupName!, expander);
            }
        }

        private static void SweepDeadGroups()
        {
            if (_accordionGroups is null)
                return;

            List<string>? emptyKeys = null;
            foreach (var pair in _accordionGroups)
            {
                pair.Value.RemoveAll(static entry => !entry.TryGetTarget(out _));
                if (pair.Value.Count == 0)
                {
                    emptyKeys ??= new List<string>();
                    emptyKeys.Add(pair.Key);
                }
            }

            if (emptyKeys is not null)
            {
                foreach (var key in emptyKeys)
                {
                    _accordionGroups.Remove(key);
                }
            }
        }

        private static void RegisterInGroup(string groupName, Expander expander)
        {
            _accordionGroups ??= new Dictionary<string, List<WeakReference<Expander>>>(StringComparer.Ordinal);
            SweepDeadGroups();
            if (!_accordionGroups.TryGetValue(groupName, out var list))
            {
                list = new List<WeakReference<Expander>>(4);
                _accordionGroups[groupName] = list;
            }

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].TryGetTarget(out var target))
                    list.RemoveAt(i);
                else if (ReferenceEquals(target, expander))
                    return;
            }

            list.Add(new WeakReference<Expander>(expander));
        }

        private static void UnregisterFromGroup(string groupName, Expander expander)
        {
            SweepDeadGroups();
            if (_accordionGroups is null || !_accordionGroups.TryGetValue(groupName, out var list))
                return;

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].TryGetTarget(out var target) || ReferenceEquals(target, expander))
                    list.RemoveAt(i);
            }

            if (list.Count == 0)
                _accordionGroups.Remove(groupName);
        }

        private static void CollapsePeers(Expander active, string groupName)
        {
            if (_accordionGroups is null || !_accordionGroups.TryGetValue(groupName, out var list))
                return;

            SweepDeadGroups();
            var activeScope = GetRootScope(active);

            // Iterate a snapshot (round-18 F18-ARCH-07): collapsing a peer runs its
            // change handlers synchronously, and a handler may clear the peer's group
            // (unregister) or unload it, mutating the live list under the loop.
            var snapshot = list.ToArray();
            for (var i = snapshot.Length - 1; i >= 0; i--)
            {
                if (!snapshot[i].TryGetTarget(out var peer))
                    continue;

                if (ReferenceEquals(peer, active) || !peer.IsExpanded)
                    continue;

                if (ReferenceEquals(GetRootScope(peer), activeScope))
                    peer.SetCurrentValue(Expander.IsExpandedProperty, BooleanBoxes.FalseBox);
            }

            // A group whose peers all died is dropped here too (round-15 F15-ARCH-07),
            // not only on unregister: the static map must not accumulate empty keys.
            // Re-fetch the live list: a handler may have replaced it during the loop.
            if (_accordionGroups.TryGetValue(groupName, out var current))
            {
                current.RemoveAll(static entry => !entry.TryGetTarget(out _));
                if (current.Count == 0)
                {
                    _accordionGroups.Remove(groupName);
                }
            }
        }

        private static DependencyObject GetRootScope(DependencyObject element)
        {
            var current = element;
            while (true)
            {
                var next = (current is Visual ? VisualTreeHelper.GetParent(current) : null)
                           ?? LogicalTreeHelper.GetParent(current);
                if (next is null)
                    return current;

                current = next;
            }
        }

        #endregion Motion & Accordion GroupName

        #region Validation Callbacks

        private static bool IsValidUniformCornerRadiusOrNaN(object value)
        {
            var r = (double)value;
            return !double.IsInfinity(r) && (double.IsNaN(r) || r >= 0.0);
        }

        private static bool IsValidCornerRadiusStruct(object value)
        {
            var cr = (CornerRadius)value;
            return IsValidNonNegativeFinite(cr.TopLeft)
                && IsValidNonNegativeFinite(cr.TopRight)
                && IsValidNonNegativeFinite(cr.BottomRight)
                && IsValidNonNegativeFinite(cr.BottomLeft);
        }

        private static bool IsValidNonNegativeFinite(double value)
            => !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0.0;

        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static bool IsValidFontSize(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v > 0.0;
        }

        #endregion Validation Callbacks

    }
}
