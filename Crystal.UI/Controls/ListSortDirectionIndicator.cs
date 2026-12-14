using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    [TemplateVisualState(GroupName = DirectionGroupName, Name = NoneStateName)]
    [TemplateVisualState(GroupName = DirectionGroupName, Name = AscendingStateName)]
    [TemplateVisualState(GroupName = DirectionGroupName, Name = DescendingStateName)]
    public class ListSortDirectionIndicator : Control
    {
        public const string DirectionGroupName = "Direction";
        public const string NoneStateName = "None";
        public const string AscendingStateName = "Ascending";
        public const string DescendingStateName = "Descending";

        private static readonly DependencyPropertyKey _isNeutralPropertyKey
            = DependencyProperty.RegisterReadOnly("IsNeutral", typeof(bool), typeof(ListSortDirectionIndicator), new PropertyMetadata(true));

        public static readonly DependencyProperty ListSortDirectionProperty
            = DependencyProperty.Register(nameof(ListSortDirection), typeof(ListSortDirection?), typeof(ListSortDirectionIndicator),
            new PropertyMetadata(null, ListSortDirectionPropertyChangedCallback));

        public static readonly DependencyProperty IsNeutralProperty = _isNeutralPropertyKey.DependencyProperty;

        public ListSortDirection? ListSortDirection
        {
            get => (ListSortDirection?)GetValue(ListSortDirectionProperty);
            set => SetValue(ListSortDirectionProperty, value);
        }

        public bool IsNeutral
        {
            get => (bool)GetValue(IsNeutralProperty);
            private set => SetValue(_isNeutralPropertyKey, value);
        }

        static ListSortDirectionIndicator()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ListSortDirectionIndicator), new FrameworkPropertyMetadata(typeof(ListSortDirectionIndicator)));
        }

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