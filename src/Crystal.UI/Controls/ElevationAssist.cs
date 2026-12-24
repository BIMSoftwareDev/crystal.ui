using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Media.Effects;

namespace Crystal.UI.Controls
{
    /// <summary>Depth of the shadow an element casts, from none to the largest elevation of the design system.</summary>
    public enum Elevation
    {
        /// <summary>No shadow.</summary>
        None,
        /// <summary>Small shadow, for controls raised slightly off the surface.</summary>
        Small,
        /// <summary>Medium shadow, for menus and popovers.</summary>
        Medium,
        /// <summary>Large shadow, for dialogs and panels floating above the page.</summary>
        Large,
        /// <summary>The largest shadow, for full overlay surfaces.</summary>
        Huge
    }

        /// <summary>Attached properties that give an element the drop shadow of one of the elevation levels.</summary>
    public static class ElevationAssist
    {
        #region Elevation

        /// <summary>Identifies the <c>Elevation</c> attached property.</summary>
        public static readonly DependencyProperty ElevationProperty
            = DependencyProperty.RegisterAttached("Elevation", typeof(Elevation), typeof(ElevationAssist),
                new FrameworkPropertyMetadata(default(Elevation), FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Sets the value of the <c>Elevation</c> attached property on the specified element.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetElevation(DependencyObject element, Elevation value) => element.SetValue(ElevationProperty, value);

        /// <summary>Gets the value of the <c>Elevation</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Elevation GetElevation(DependencyObject element) => (Elevation)element.GetValue(ElevationProperty);

        #endregion Elevation

        /// <summary>Returns the drop shadow effect of the given elevation level.</summary>
        /// <param name="elevation">The elevation level whose drop shadow effect is returned.</param>
        public static DropShadowEffect? GetDropShadow(Elevation elevation) => ElevationInfo.GetDropShadow((int)elevation);
    }
}
