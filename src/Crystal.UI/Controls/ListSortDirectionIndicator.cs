using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Control that shows the sort direction of a column: an ascending arrow, a descending arrow, or a neutral state.
    /// </summary>
    [TemplateVisualState(GroupName = DirectionGroupName, Name = NoneStateName)]
    [TemplateVisualState(GroupName = DirectionGroupName, Name = AscendingStateName)]
    [TemplateVisualState(GroupName = DirectionGroupName, Name = DescendingStateName)]
    public class ListSortDirectionIndicator : Control
    {
        /// <summary>Name of the visual state group that holds the direction states.</summary>
        public const string DirectionGroupName = "Direction";
        /// <summary>Visual state shown when the column is not sorted.</summary>
        public const string NoneStateName = "None";
        /// <summary>Visual state shown when the column is sorted ascending.</summary>
        public const string AscendingStateName = "Ascending";
        /// <summary>Visual state shown when the column is sorted descending.</summary>
        public const string DescendingStateName = "Descending";

        private static readonly DependencyPropertyKey _isNeutralPropertyKey
            = DependencyProperty.RegisterReadOnly("IsNeutral", typeof(bool), typeof(ListSortDirectionIndicator), new PropertyMetadata(true));

        /// <summary>Identifies the <c>ListSortDirection</c> dependency property.</summary>
        public static readonly DependencyProperty ListSortDirectionProperty
            = DependencyProperty.Register(nameof(ListSortDirection), typeof(ListSortDirection?), typeof(ListSortDirectionIndicator),
            new PropertyMetadata(null, ListSortDirectionPropertyChangedCallback));

        /// <summary>Identifies the <c>IsNeutral</c> read-only dependency property.</summary>
        public static readonly DependencyProperty IsNeutralProperty = _isNeutralPropertyKey.DependencyProperty;

        /// <summary>Gets or sets the sort direction the indicator shows; <c>null</c> shows the neutral state.</summary>
        public ListSortDirection? ListSortDirection
        {
            get => (ListSortDirection?)GetValue(ListSortDirectionProperty);
            set => SetValue(ListSortDirectionProperty, value);
        }

        /// <summary>Gets whether the indicator shows the neutral (not sorted) state.</summary>
        public bool IsNeutral
        {
            get => (bool)GetValue(IsNeutralProperty);
            private set => SetValue(_isNeutralPropertyKey, value);
        }

        static ListSortDirectionIndicator()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ListSortDirectionIndicator), new FrameworkPropertyMetadata(typeof(ListSortDirectionIndicator)));
        }

        /// <summary>Applies the template and moves the indicator to the visual state of the current sort direction.</summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            GotoVisualState(true, ListSortDirection);
        }

        private static void ListSortDirectionPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            var indicator = (ListSortDirectionIndicator)dependencyObject;
            indicator.GotoVisualState(true, indicator.ListSortDirection);
            indicator.IsNeutral = !indicator.ListSortDirection.HasValue;
        }

        private void GotoVisualState(bool useTransitions, ListSortDirection? direction)
        {
            var stateName = direction.HasValue
                ? (direction.Value == System.ComponentModel.ListSortDirection.Ascending
                ? AscendingStateName
                : DescendingStateName)
                : NoneStateName;

            VisualStateManager.GoToState(this, stateName, useTransitions);
        }
    }
}