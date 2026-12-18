using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties shared by the controls.</summary>
    public static class Helpers
    {
        #region NoScrollingBehaviour

        /// <summary>Identifies the <c>NoScrollingBehaviour</c> attached property.</summary>
        public static readonly DependencyProperty NoScrollingBehaviourProperty
            = DependencyProperty.RegisterAttached("NoScrollingBehaviour", typeof(bool), typeof(Helpers), new UIPropertyMetadata(false, OnScrollingBehaviourChanged));

        /// <summary>Gets the value of the <c>NoScrollingBehaviour</c> attached property for the specified element.</summary>
        public static bool GetNoScrollingBehaviour(Control control) => (bool)control.GetValue(NoScrollingBehaviourProperty);

        /// <summary>Sets the value of the <c>NoScrollingBehaviour</c> attached property.</summary>
        public static void SetNoScrollingBehaviour(Control control, bool value) => control.SetValue(NoScrollingBehaviourProperty, value);

        private static void OnScrollingBehaviourChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Control control && GetNoScrollingBehaviour(control))
            {
                control.RequestBringIntoView += OnRequestBringIntoView;
            }
        }

        private static void OnRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e) => e.Handled = true;

        #endregion NoScrollingBehaviour
    }
}