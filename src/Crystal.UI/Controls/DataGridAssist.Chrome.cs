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
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that give a <c>DataGrid</c> its surrounding chrome: a label, a description, a toolbar, a footer, the empty state and the loading state.
    /// </summary>
    public static partial class DataGridAssist
    {
        #region Chrome Slots (Label, Description, Toolbar, Footer)

        /// <summary>
        /// Content placed in the label slot above the table, for example a section title.
        /// </summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>Label</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetLabel(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(LabelProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Label</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabel(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LabelProperty, value);
        }

        /// <summary>
        /// Content placed in the description slot under the label: a short explanatory line.
        /// </summary>
        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>Description</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetDescription(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(DescriptionProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Description</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDescription(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionProperty, value);
        }

        /// <summary>
        /// Padding around the label slot. Defaults to 16, 12, 16, 12.
        /// </summary>
        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(DataGridAssist),
                new PropertyMetadata(new Thickness(16, 12, 16, 12)));

        /// <summary>
        /// Gets the value of the <c>LabelMargin</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetLabelMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(LabelMarginProperty);
        }

        /// <summary>
        /// Sets the value of the <c>LabelMargin</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabelMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LabelMarginProperty, value);
        }

        /// <summary>
        /// Content placed in the toolbar slot above the table, for example search or filter controls.
        /// </summary>
        public static readonly DependencyProperty ToolbarContentProperty =
            DependencyProperty.RegisterAttached(
                "ToolbarContent",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>ToolbarContent</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetToolbarContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(ToolbarContentProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ToolbarContent</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetToolbarContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToolbarContentProperty, value);
        }

        /// <summary>
        /// Content placed in the footer slot under the table, for example a summary or a pager.
        /// </summary>
        public static readonly DependencyProperty FooterContentProperty =
            DependencyProperty.RegisterAttached(
                "FooterContent",
                typeof(object),
                typeof(DataGridAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>FooterContent</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetFooterContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(FooterContentProperty);
        }

        /// <summary>
        /// Sets the value of the <c>FooterContent</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetFooterContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(FooterContentProperty, value);
        }

        /// <summary>
        /// Padding around the footer slot. Defaults to 16, 10, 16, 10.
        /// </summary>
        public static readonly DependencyProperty FooterPaddingProperty =
            DependencyProperty.RegisterAttached(
                "FooterPadding",
                typeof(Thickness),
                typeof(DataGridAssist),
                new PropertyMetadata(new Thickness(16, 10, 16, 10)));

        /// <summary>
        /// Gets the value of the <c>FooterPadding</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetFooterPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(FooterPaddingProperty);
        }

        /// <summary>
        /// Sets the value of the <c>FooterPadding</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetFooterPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(FooterPaddingProperty, value);
        }

        #endregion Chrome Slots (Label, Description, Toolbar, Footer)

        #region Empty & Loading States

        /// <summary>
        /// Text shown in the empty state of the table; inherited from the parent container. Defaults to the localized empty-table text.
        /// </summary>
        public static readonly DependencyProperty EmptyTextProperty =
            DependencyProperty.RegisterAttached(
                "EmptyText",
                typeof(string),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits, null, CoerceEmptyText));

        /// <summary>
        /// Gets the value of the <c>EmptyText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetEmptyText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(EmptyTextProperty) ?? CrystalStrings.DataGridEmptyText;
        }

        private static object? CoerceEmptyText(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DataGridEmptyText;

        /// <summary>
        /// Sets the value of the <c>EmptyText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetEmptyText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EmptyTextProperty, value);
        }

        /// <summary>
        /// Content shown instead of the table when it has no items and the empty state is visible; inherited from the parent container.
        /// </summary>
        public static readonly DependencyProperty EmptyContentProperty =
            DependencyProperty.RegisterAttached(
                "EmptyContent",
                typeof(object),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>EmptyContent</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetEmptyContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(EmptyContentProperty);
        }

        /// <summary>
        /// Sets the value of the <c>EmptyContent</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetEmptyContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(EmptyContentProperty, value);
        }

        /// <summary>
        /// Whether the empty state is shown when the source of the table holds no items. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowEmptyWhenNoItemsProperty =
            DependencyProperty.RegisterAttached(
                "ShowEmptyWhenNoItems",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets the value of the <c>ShowEmptyWhenNoItems</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowEmptyWhenNoItems(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowEmptyWhenNoItemsProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowEmptyWhenNoItems</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowEmptyWhenNoItems(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowEmptyWhenNoItemsProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Whether the table is in the loading state, which shows the loader in place of the rows; inherited from the parent container.
        /// </summary>
        public static readonly DependencyProperty IsLoadingProperty =
            DependencyProperty.RegisterAttached(
                "IsLoading",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>IsLoading</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsLoading(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsLoadingProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IsLoading</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsLoading(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsLoadingProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Text shown next to the loader while the table is loading; inherited from the parent container.
        /// </summary>
        public static readonly DependencyProperty LoadingTextProperty =
            DependencyProperty.RegisterAttached(
                "LoadingText",
                typeof(string),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>LoadingText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetLoadingText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(LoadingTextProperty);
        }

        /// <summary>
        /// Sets the value of the <c>LoadingText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLoadingText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LoadingTextProperty, value);
        }

        // The empty state is a Collapsed->Visible flip with unchanged text, which screen
        // readers do not reliably announce (round-12 F12-A11Y-03): re-announce on the visible
        // presenter (custom content when set, else the localized empty text). Round-13
        // F13-CMP-05/F13-A11Y-02: the only setter of this flag is the DataGrid template trigger
        // targeting PART_ScrollViewer, and the presenters live in that ScrollViewer's template
        // namescope, so the receiver handling below works from the ScrollViewer (finding the
        // ancestor DataGrid for the empty-content choice); the empty->restore cycle is split
        // across a Background dispatcher tick so UIA does not coalesce the two text changes
        // into a net-zero event.
        private static void OnIsEmptyStateVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(bool)e.NewValue)
            {
                return;
            }

            var dataGrid = d as DataGrid ?? FindAncestor<DataGrid>(d);
            var namescope = d as FrameworkElement;
            if (d is DataGrid ownerGrid &&
                ownerGrid.Template?.FindName("PART_ScrollViewer", ownerGrid) is FrameworkElement scrollViewerPart)
            {
                namescope = scrollViewerPart;
            }

            if (namescope is null)
            {
                return;
            }

            // The presenters live in the ScrollViewer's own template namescope, which only
            // Template.FindName reaches (round-13 F13-CMP-05, found by the realized fact).
            object? FindPart(string name) => (namescope as Control)?.Template?.FindName(name, namescope) ?? namescope.FindName(name);

            if (dataGrid is not null && GetEmptyContent(dataGrid) is not null &&
                FindPart("PART_EmptyCustomPresenter") is ContentPresenter presenter)
            {
                var content = presenter.Content;
                if (content is null)
                {
                    return;
                }

                presenter.Content = null;
                presenter.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() =>
                    {
                        if (presenter.Content is null && presenter.IsLoaded)
                        {
                            presenter.Content = content;
                        }
                    }));
            }
            else if (FindPart("PART_EmptyText") is TextBlock textBlock &&
                     textBlock.GetBindingExpression(TextBlock.TextProperty) is { } binding)
            {
                var capturedText = textBlock.Text;
                textBlock.Text = string.Empty;
                textBlock.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() =>
                    {
                        // Round-24 F24-CMP-03: never write captured text into an unloaded twin.
                        if (!textBlock.IsLoaded)
                        {
                            return;
                        }

                        try
                        {
                            binding.UpdateTarget();
                        }
                        catch (InvalidOperationException)
                        {
                            // Round-23 F23-CMP-03: the binding detached with the element
                            // (the ComboBox twin's guard); restore the captured text directly.
                            textBlock.SetCurrentValue(TextBlock.TextProperty, capturedText);
                        }
                    }));
            }
        }


        /// <summary>
        /// Internal flag that tells the drop-down part of the table whether the empty state is currently visible.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty IsEmptyStateVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsEmptyStateVisible",
                typeof(bool),
                typeof(DataGridAssist),
                new PropertyMetadata(false, OnIsEmptyStateVisibleChanged));

        /// <summary>
        /// Gets the value of the <c>IsEmptyStateVisible</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool GetIsEmptyStateVisible(DependencyObject element)
            => (bool)element.GetValue(IsEmptyStateVisibleProperty);

        /// <summary>
        /// Sets the value of the <c>IsEmptyStateVisible</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
