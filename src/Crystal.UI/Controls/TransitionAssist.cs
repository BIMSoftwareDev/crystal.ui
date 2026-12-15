using System.Windows;

namespace Crystal.UI.Controls
{
    public static class TransitionAssist
    {
        #region DisableTransitions

        public static readonly DependencyProperty DisableTransitionsProperty
            = DependencyProperty.RegisterAttached("DisableTransitions", typeof(bool), typeof(TransitionAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static void SetDisableTransitions(DependencyObject element, bool value) => element.SetValue(DisableTransitionsProperty, value);

        public static bool GetDisableTransitions(DependencyObject element) => (bool)element.GetValue(DisableTransitionsProperty);

        #endregion DisableTransitions
    }
}