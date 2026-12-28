using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties, routed events and handlers at the level of a tree view;
    /// this part covers the node check boxes and their tri-state cascading.
    /// </summary>
    public static partial class TreeViewAssist
    {
        #region Node CheckBoxes & Tri-State Cascading

        /// <summary>Identifies the <c>IsCheckBoxVisible</c> attached property.</summary>
        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsCheckBoxVisible</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        /// <summary>Sets the value of the <c>IsCheckBoxVisible</c> attached property: shows a check box in front of the tree nodes; <c>false</c> by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsThreeState</c> attached property.</summary>
        public static readonly DependencyProperty IsThreeStateProperty =
            DependencyProperty.RegisterAttached(
                "IsThreeState",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsThreeState</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsThreeState(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsThreeStateProperty);
        }

        /// <summary>Sets the value of the <c>IsThreeState</c> attached property, letting the node check boxes take the indeterminate state.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsThreeState(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsThreeStateProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Automatically sync the state of <see cref="TreeViewItemAssist.IsCheckedProperty"/>
        /// down to child nodes and up to the parents (supporting the indeterminate <c>null</c> state).
        /// </summary>
        public static readonly DependencyProperty IsCheckBoxCascadingProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxCascading",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsCheckBoxCascading</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCheckBoxCascading(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxCascadingProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IsCheckBoxCascading</c> attached property: a check state change propagates down to the
        /// child nodes and up to the parents, keeping the indeterminate state in step.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsCheckBoxCascading(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxCascadingProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CheckCommand</c> attached property.</summary>
        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CheckCommand</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ICommand? GetCheckCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CheckCommandProperty);
        }

        /// <summary>Sets the value of the <c>CheckCommand</c> attached property, the command run when the user ticks a node check box.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCheckCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandProperty, value);
        }

        internal static void NotifyItemCheckedChanged(TreeViewItem treeViewItem, bool? newValue)
        {
            var ownerTree = FindAncestorTreeView(treeViewItem);

            var cascadeGuard = GetCascadeGuard(ownerTree);

            if (!cascadeGuard.IsCascading && ownerTree is not null && GetIsCheckBoxCascading(ownerTree))
            {
                try
                {
                    cascadeGuard.IsCascading = true;

                    if (newValue.HasValue)
                        SetDescendantsCheckedRecursive(treeViewItem, newValue.Value);

                    UpdateAncestorsCheckedState(treeViewItem);
                }
                finally
                {
                    cascadeGuard.IsCascading = false;
                }
            }

            var dataItem = ResolveDataItem(treeViewItem);
            var args = new TreeViewItemCheckedChangedEventArgs(
                ItemCheckedChangedEvent,
                (object?)ownerTree ?? treeViewItem,
                treeViewItem,
                dataItem,
                newValue);
            // Fault isolation (round-18 F18-CMP-04): a throwing ItemCheckedChanged
            // handler is traced and must not suppress the consumer's check command.
            try
            {
                treeViewItem.RaiseEvent(args);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a TreeView ItemCheckedChanged handler threw: {ex}");
            }

            if (!cascadeGuard.IsCascading)
            {
                var command = TreeViewItemAssist.GetCheckCommand(treeViewItem)
                              ?? (ownerTree is not null ? GetCheckCommand(ownerTree) : null);

                if (command is not null)
                {
                    var parameter = TreeViewItemAssist.GetCheckCommandParameter(treeViewItem) ?? dataItem;
                    try
                    {
                        if (command.CanExecute(parameter))
                            command.Execute(parameter);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError($"Crystal.UI: a TreeView check command threw: {ex}");
                    }
                }
            }
        }

        private static void SetDescendantsCheckedRecursive(ItemsControl parent, bool isChecked)
        {
            var count = parent.Items.Count;
            var boxed = BooleanBoxes.Box(isChecked);

            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem child)
                {
                    // Unrealized child (round-12 F12-CMP-08): remember the cascade intent on
                    // the parent and apply it when the container generates, instead of
                    // silently dropping this subtree from the cascade.
                    SetPendingDescendantCheckState(parent, isChecked);
                    continue;
                }

                child.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, boxed);

                if (child.HasItems)
                    SetDescendantsCheckedRecursive(child, isChecked);
            }
        }

        private static bool? GetPendingDescendantCheckState(DependencyObject element)
            => (bool?)element.GetValue(TreeViewItemAssist._pendingDescendantCheckStateProperty);

        // Round-20 F20-CMP-11: the pending-cascade StatusChanged handler is named and
        // stored per parent so it can be unsubscribed when the pending state clears;
        // the anonymous lambda it replaces leaked a delegate call into every later
        // generator status change for the parent's lifetime.
        private sealed class CascadeStatusSubscription
        {
            public EventHandler? Handler { get; set; }
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ItemsControl, CascadeStatusSubscription> _cascadeStatusSubscriptions = new();

        private static void SetPendingDescendantCheckState(DependencyObject element, bool? value)
        {
            element.SetValue(TreeViewItemAssist._pendingDescendantCheckStateProperty, value);

            if (element is ItemsControl parent)
            {
                if (value is not null && !(bool)parent.GetValue(TreeViewItemAssist._cascadeHookedProperty))
                {
                    parent.SetValue(TreeViewItemAssist._cascadeHookedProperty, BooleanBoxes.TrueBox);
                    var subscription = _cascadeStatusSubscriptions.GetValue(parent, static _ => new CascadeStatusSubscription());
                    subscription.Handler = (_, _) => ApplyPendingDescendantCheckState(parent);
                    parent.ItemContainerGenerator.StatusChanged += subscription.Handler;
                }
                else if (value is null && (bool)parent.GetValue(TreeViewItemAssist._cascadeHookedProperty))
                {
                    parent.SetValue(TreeViewItemAssist._cascadeHookedProperty, BooleanBoxes.FalseBox);
                    if (_cascadeStatusSubscriptions.TryGetValue(parent, out var subscription) && subscription.Handler is not null)
                    {
                        parent.ItemContainerGenerator.StatusChanged -= subscription.Handler;
                        subscription.Handler = null;
                    }
                }
            }
        }

        private static void ApplyPendingDescendantCheckState(ItemsControl parent)
        {
            var pending = GetPendingDescendantCheckState(parent);
            if (pending is null || parent.ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
            {
                return;
            }

            var allApplied = true;
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem child)
                {
                    allApplied = false;
                    continue;
                }

                if (TreeViewItemAssist.GetIsChecked(child) != pending)
                {
                    // Round-20 F20-CMP-01: deferred application runs under the cascade
                    // guard. The originating cascade already executed the check command
                    // once for the parent; setting the value unguarded here replayed the
                    // command (and its parameter resolution) per descendant as containers
                    // generated, as if each had been ticked individually.
                    var cascadeGuard = GetCascadeGuard(FindAncestorTreeView(parent));
                    var wasCascading = cascadeGuard.IsCascading;
                    cascadeGuard.IsCascading = true;
                    try
                    {
                        child.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, BooleanBoxes.BoxNullable(pending));
                    }
                    finally
                    {
                        cascadeGuard.IsCascading = wasCascading;
                    }
                }

                if (child.HasItems && GetPendingDescendantCheckState(child) is not null)
                {
                    ApplyPendingDescendantCheckState(child);
                }
            }

            if (allApplied)
            {
                SetPendingDescendantCheckState(parent, null);
            }
        }

        private static void UpdateAncestorsCheckedState(TreeViewItem changedItem)
        {
            var parent = ItemsControl.ItemsControlFromItemContainer(changedItem) as TreeViewItem;
            while (parent is not null)
            {
                var count = parent.Items.Count;
                var anyRealized = false;
                var allTrue = true;
                var allFalse = true;

                for (var i = 0; i < count; i++)
                {
                    // Effective state of a sibling: its container's check state, or - for a
                    // not-yet-generated container - the cascade intent recorded on this parent
                    // (round-12 F12-CMP-08). Without an intent the sibling is unknown, which
                    // correctly yields an indeterminate parent instead of a confident state
                    // computed from the realized subset alone.
                    bool? state;
                    if (GetContainerAtIndex(parent, i) is TreeViewItem sibling)
                    {
                        anyRealized = true;
                        state = TreeViewItemAssist.GetIsChecked(sibling);
                    }
                    else
                    {
                        state = GetPendingDescendantCheckState(parent);
                    }

                    if (state != true)
                        allTrue = false;
                    if (state != false)
                        allFalse = false;
                }

                if (anyRealized)
                {
                    bool? parentState = allTrue ? true : (allFalse ? false : null);
                    parent.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, BooleanBoxes.BoxNullable(parentState));
                }

                parent = ItemsControl.ItemsControlFromItemContainer(parent) as TreeViewItem;
            }
        }

        private static object? ResolveDataItem(TreeViewItem treeViewItem)
        {
            var parentItemsControl = ItemsControl.ItemsControlFromItemContainer(treeViewItem);
            if (parentItemsControl is null)
                return treeViewItem;

            var item = parentItemsControl.ItemContainerGenerator.ItemFromContainer(treeViewItem);
            return item == DependencyProperty.UnsetValue ? treeViewItem : item;
        }

        #endregion Node CheckBoxes & Tri-State Cascading

    }
}
