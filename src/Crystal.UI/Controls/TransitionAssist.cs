using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties that switch the library animations off for an element and the subtree below it.</summary>
    public static class TransitionAssist
    {
        #region DisableTransitions

        /// <summary>Identifies the <c>DisableTransitions</c> attached property.</summary>
        public static readonly DependencyProperty DisableTransitionsProperty
            = DependencyProperty.RegisterAttached("DisableTransitions", typeof(bool), typeof(TransitionAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Sets the value of the <c>DisableTransitions</c> attached property on the specified element.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDisableTransitions(DependencyObject element, bool value) => element.SetValue(DisableTransitionsProperty, value);

        /// <summary>Gets the value of the <c>DisableTransitions</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetDisableTransitions(DependencyObject element) => (bool)element.GetValue(DisableTransitionsProperty);

        #endregion DisableTransitions
    }
}