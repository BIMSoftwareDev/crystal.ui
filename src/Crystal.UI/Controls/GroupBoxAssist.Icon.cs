using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties of a <c>GroupBox</c>: the icon in its header, the template that renders it, its color, size and margin.</summary>
    public static partial class GroupBoxAssist
    {
        #region Icon

        private static readonly DependencyPropertyKey HasIconPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasIcon",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        /// <summary>Identifies the read-only <c>HasIcon</c> attached property.</summary>
        public static readonly DependencyProperty HasIconProperty =
            HasIconPropertyKey.DependencyProperty;

        /// <summary>Gets the value of the read-only <c>HasIcon</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasIcon(DependencyObject element)
            => (bool)element.GetValue(HasIconProperty);

        private static void SetHasIcon(DependencyObject element, bool value)
            => element.SetValue(HasIconPropertyKey, value);

        /// <summary>Identifies the <c>Icon</c> attached property.</summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, OnIconChanged));

        /// <summary>Gets the value of the <c>Icon</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetIcon(DependencyObject element)
            => element.GetValue(IconProperty);

        /// <summary>Sets the value of the <c>Icon</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIcon(DependencyObject element, object? value)
            => element.SetValue(IconProperty, value);

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetHasIcon(d, e.NewValue is not null);

        /// <summary>Identifies the <c>IconTemplate</c> attached property.</summary>
        public static readonly DependencyProperty IconTemplateProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplate",
                typeof(DataTemplate),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>IconTemplate</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetIconTemplate(DependencyObject element)
            => (DataTemplate?)element.GetValue(IconTemplateProperty);

        /// <summary>Sets the value of the <c>IconTemplate</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconTemplate(DependencyObject element, DataTemplate? value)
            => element.SetValue(IconTemplateProperty, value);

        /// <summary>Identifies the <c>IconTemplateSelector</c> attached property.</summary>
        public static readonly DependencyProperty IconTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>IconTemplateSelector</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplateSelector? GetIconTemplateSelector(DependencyObject element)
            => (DataTemplateSelector?)element.GetValue(IconTemplateSelectorProperty);

        /// <summary>Sets the value of the <c>IconTemplateSelector</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconTemplateSelector(DependencyObject element, DataTemplateSelector? value)
            => element.SetValue(IconTemplateSelectorProperty, value);

        /// <summary>Identifies the <c>IconForeground</c> attached property.</summary>
        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the value of the <c>IconForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetIconForeground(DependencyObject element)
            => (Brush?)element.GetValue(IconForegroundProperty);

        /// <summary>Sets the value of the <c>IconForeground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconForeground(DependencyObject element, Brush? value)
            => element.SetValue(IconForegroundProperty, value);

        /// <summary>Identifies the <c>IconSize</c> attached property.</summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        /// <summary>Gets the value of the <c>IconSize</c> attached property for the specified element; the default is 16.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static double GetIconSize(DependencyObject element)
            => (double)element.GetValue(IconSizeProperty);

        /// <summary>Sets the value of the <c>IconSize</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconSize(DependencyObject element, double value)
            => element.SetValue(IconSizeProperty, value);

        /// <summary>Identifies the <c>IconMargin</c> attached property.</summary>
        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.RegisterAttached(
                "IconMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 0, 8, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the value of the <c>IconMargin</c> attached property for the specified element; the default keeps 8 units between the icon and the header text.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetIconMargin(DependencyObject element)
            => (Thickness)element.GetValue(IconMarginProperty);

        /// <summary>Sets the value of the <c>IconMargin</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconMargin(DependencyObject element, Thickness value)
            => element.SetValue(IconMarginProperty, value);

        #endregion Icon
    }
}
