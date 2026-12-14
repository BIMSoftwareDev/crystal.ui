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
        /// Превращает MenuItem в неинтерактивный заголовок секции.
        /// Удобно как в разметке, так и в MVVM через ItemContainerStyle.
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
        /// Размер слота и иконки в пунктах меню (по умолчанию 14.0 — соответствует Crystal.Icon.Size.Sm).
        /// Наследуется от родительского Menu / ContextMenu и может переопределяться на конкретном MenuItem.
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
        /// Отображать InputGestureText в виде клавиши Kbd. Наследуется от родительского Menu / ContextMenu.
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
        /// Вторичная строка описания под заголовком пункта меню.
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
        /// Максимальная высота выпадающего списка до появления вертикальной прокрутки.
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