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
        /// <param name="control">The control whose attached property value is being read.</param>
        public static bool GetNoScrollingBehaviour(Control control) => (bool)control.GetValue(NoScrollingBehaviourProperty);

        /// <summary>Sets the value of the <c>NoScrollingBehaviour</c> attached property.</summary>
        /// <param name="control">The control whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetNoScrollingBehaviour(Control control, bool value) => control.SetValue(NoScrollingBehaviourProperty, value);

        private static void OnScrollingBehaviourChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Control control)
            {
                // Round-19 F19-ARCH-03: turning the behaviour off (or re-setting
                // it) unsubscribes first, so handlers never stack and false
                // truly detaches instead of leaving the handler attached.
                control.RequestBringIntoView -= OnRequestBringIntoView;
                if (GetNoScrollingBehaviour(control))
                {
                    control.RequestBringIntoView += OnRequestBringIntoView;
                }
            }
        }

        private static void OnRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e) => e.Handled = true;

        #endregion NoScrollingBehaviour
    }
}