using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public static partial class DataGridAssist
    {
        #region Chrome Slots (Label, Description, Toolbar, Footer)

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        public static object? GetLabel(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(LabelProperty);
        }

        public static void SetLabel(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LabelProperty, value);
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        public static object? GetDescription(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(DescriptionProperty);
        }

        public static void SetDescription(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionProperty, value);
        }

        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(DataGridAssist),
                new PropertyMetadata(new Thickness(16, 12, 16, 12)));

        public static Thickness GetLabelMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(LabelMarginProperty);
        }

        public static void SetLabelMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LabelMarginProperty, value);
        }

        public static readonly DependencyProperty ToolbarContentProperty =
            DependencyProperty.RegisterAttached(
                "ToolbarContent",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        public static object? GetToolbarContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(ToolbarContentProperty);
        }

        public static void SetToolbarContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToolbarContentProperty, value);
        }

        public static readonly DependencyProperty FooterContentProperty =
            DependencyProperty.RegisterAttached(
                "FooterContent",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        public static object? GetFooterContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(FooterContentProperty);
        }

        public static void SetFooterContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(FooterContentProperty, value);
        }

        public static readonly DependencyProperty FooterPaddingProperty =
            DependencyProperty.RegisterAttached(
                "FooterPadding",
                typeof(Thickness),
                typeof(DataGridAssist),
                new PropertyMetadata(new Thickness(16, 10, 16, 10)));

        public static Thickness GetFooterPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(FooterPaddingProperty);
        }

        public static void SetFooterPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(FooterPaddingProperty, value);
        }

        #endregion Chrome Slots (Label, Description, Toolbar, Footer)

        #region Empty & Loading States

        public static readonly DependencyProperty EmptyTextProperty =
            DependencyProperty.RegisterAttached(
                "EmptyText",
                typeof(string),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(CrystalStrings.DataGridEmptyText, FrameworkPropertyMetadataOptions.Inherits));

        public static string? GetEmptyText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(EmptyTextProperty);
        }

        public static void SetEmptyText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EmptyTextProperty, value);
        }

        public static readonly DependencyProperty EmptyContentProperty =
            DependencyProperty.RegisterAttached(
                "EmptyContent",
                typeof(object),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static object? GetEmptyContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(EmptyContentProperty);
        }

        public static void SetEmptyContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EmptyContentProperty, value);
        }

        public static readonly DependencyProperty ShowEmptyWhenNoItemsProperty =
            DependencyProperty.RegisterAttached(
                "ShowEmptyWhenNoItems",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(_trueBox));

        public static bool GetShowEmptyWhenNoItems(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowEmptyWhenNoItemsProperty);
        }

        public static void SetShowEmptyWhenNoItems(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowEmptyWhenNoItemsProperty, value ? _trueBox : _falseBox);
        }

        public static readonly DependencyProperty IsLoadingProperty =
            DependencyProperty.RegisterAttached(
                "IsLoading",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(_falseBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetIsLoading(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsLoadingProperty);
        }

        public static void SetIsLoading(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsLoadingProperty, value ? _trueBox : _falseBox);
        }

        public static readonly DependencyProperty LoadingTextProperty =
            DependencyProperty.RegisterAttached(
                "LoadingText",
                typeof(string),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static string? GetLoadingText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(LoadingTextProperty);
        }

        public static void SetLoadingText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LoadingTextProperty, value);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty IsEmptyStateVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsEmptyStateVisible",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(_falseBox));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool GetIsEmptyStateVisible(DependencyObject element)
            => (bool)element.GetValue(IsEmptyStateVisibleProperty);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetIsEmptyStateVisible(DependencyObject element, bool value)
            => element.SetValue(IsEmptyStateVisibleProperty, value ? _trueBox : _falseBox);

        #endregion Empty & Loading States

        #region Tree Helpers & Validators

        private static bool IsInteractiveChrome(DependencyObject current, DataGrid stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ScrollBar or Thumb or DataGridColumnHeader or DataGridRowHeader)
                    return true;

                if (current is ButtonBase && current is not CheckBox)
                    return true;

                current = GetParent(current)!;
            }

            return false;
        }

        private static T? FindAncestor<T>(DependencyObject? current) where T : DependencyObject
        {
            while (current is not null)
            {
                if (current is T match)
                    return match;

                current = GetParent(current);
            }

            return null;
        }

        private static DependencyObject? GetParent(DependencyObject current)
        {
            if (current is Visual or Visual3D)
                return VisualTreeHelper.GetParent(current) ?? LogicalTreeHelper.GetParent(current);

            if (current is FrameworkContentElement fce)
                return fce.Parent;

            return LogicalTreeHelper.GetParent(current);
        }

        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        #endregion Tree Helpers & Validators

    }
}
