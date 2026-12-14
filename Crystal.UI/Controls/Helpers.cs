using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public static class Helpers
    {
        #region NoScrollingBehaviour

        public static readonly DependencyProperty NoScrollingBehaviourProperty
            = DependencyProperty.RegisterAttached("NoScrollingBehaviour", typeof(bool), typeof(Helpers), new UIPropertyMetadata(false, OnScrollingBehaviourChanged));

        public static bool GetNoScrollingBehaviour(Control control) => (bool)control.GetValue(NoScrollingBehaviourProperty);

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