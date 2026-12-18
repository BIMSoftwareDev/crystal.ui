using System.ComponentModel;
using System.Windows;

namespace Crystal.UI.Controls
{
    public static class MenuAssist
    {
        #region IsDestructive

        public static readonly DependencyProperty IsDestructiveProperty =
            DependencyProperty.RegisterAttached(
                "IsDestructive",
                typeof(bool),
                typeof(MenuAssist),
                new FrameworkPropertyMetadata(false));

        public static bool GetIsDestructive(DependencyObject element)
            => (bool)element.GetValue(IsDestructiveProperty);

        public static void SetIsDestructive(DependencyObject element, bool value)
            => element.SetValue(IsDestructiveProperty, value);

        #endregion IsDestructive

        #region IsLabel

        /// <summary>
        /// Turns a MenuItem into a non-interactive section header.
        /// Convenient both in markup and in MVVM through ItemContainerStyle.
        /// </summary>
        public static readonly DependencyProperty IsLabelProperty =
            DependencyProperty.RegisterAttached(
                "IsLabel",
                typeof(bool),
                typeof(MenuAssist),
                new FrameworkPropertyMetadata(false));

        public static bool GetIsLabel(DependencyObject element)
            => (bool)element.GetValue(IsLabelProperty);

        public static void SetIsLabel(DependencyObject element, bool value)
            => element.SetValue(IsLabelProperty, value);

        #endregion IsLabel

        #region IconSize

        /// <summary>
        /// Size of the slot and the icon in menu items (14.0 by default — matches Crystal.Icon.Size.Sm).
        /// Inherited from the parent Menu / ContextMenu and can be overridden on a specific MenuItem.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(MenuAssist),
                new FrameworkPropertyMetadata(14.0, FrameworkPropertyMetadataOptions.Inherits),
                IsValidIconSize);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetIconSize(DependencyObject element)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            return (double)element.GetValue(IconSizeProperty);
        }

        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            element.SetValue(IconSizeProperty, value);
        }

        private static bool IsValidIconSize(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        #endregion IconSize

        #region UseKbdShortcut (Inherits)

        /// <summary>
        /// Render InputGestureText as a Kbd key. Inherited from the parent Menu / ContextMenu.
        /// </summary>
        public static readonly DependencyProperty UseKbdShortcutProperty =
            DependencyProperty.RegisterAttached(
                "UseKbdShortcut",
                typeof(bool),
                typeof(MenuAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetUseKbdShortcut(DependencyObject element)
            => (bool)element.GetValue(UseKbdShortcutProperty);

        public static void SetUseKbdShortcut(DependencyObject element, bool value)
            => element.SetValue(UseKbdShortcutProperty, value);

        #endregion UseKbdShortcut (Inherits)

        #region Description

        /// <summary>
        /// Secondary description line under the menu item title.
        /// </summary>
        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(string),
                typeof(MenuAssist),
                new FrameworkPropertyMetadata(null));

        public static string? GetDescription(DependencyObject element)
            => (string?)element.GetValue(DescriptionProperty);

        public static void SetDescription(DependencyObject element, string? value)
            => element.SetValue(DescriptionProperty, value);

        #endregion Description

        #region MaxDropDownHeight (Inherits)

        /// <summary>
        /// Maximum height of the drop-down list before vertical scrolling appears.
        /// </summary>
        public static readonly DependencyProperty MaxDropDownHeightProperty =
            DependencyProperty.RegisterAttached(
                "MaxDropDownHeight",
                typeof(double),
                typeof(MenuAssist),
                new FrameworkPropertyMetadata(380.0, FrameworkPropertyMetadataOptions.Inherits));

        public static double GetMaxDropDownHeight(DependencyObject element)
            => (double)element.GetValue(MaxDropDownHeightProperty);

        public static void SetMaxDropDownHeight(DependencyObject element, double value)
            => element.SetValue(MaxDropDownHeightProperty, value);

        #endregion MaxDropDownHeight (Inherits)
    }
}