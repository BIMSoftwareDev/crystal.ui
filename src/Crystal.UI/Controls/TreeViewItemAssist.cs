using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class TreeViewItemAssist
    {
        private static readonly CornerRadius _cornerRadiusDefault = new(6.0);

        #region Synchronized Properties & Geometry

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(_cornerRadiusDefault));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTreeVariant),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(CrystalTreeVariant.Subtle));

        public static CrystalTreeVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTreeVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTreeSize),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(CrystalTreeSize.Md));

        public static CrystalTreeSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTreeSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowExpanderProperty =
            DependencyProperty.RegisterAttached(
                "ShowExpander",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowExpander(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowExpanderProperty);
        }

        public static void SetShowExpander(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowExpanderProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingContentDisplayProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentDisplay",
                typeof(TreeTrailingContentDisplay),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeTrailingContentDisplay.Always));

        public static TreeTrailingContentDisplay GetTrailingContentDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TreeTrailingContentDisplay)element.GetValue(TrailingContentDisplayProperty);
        }

        public static void SetTrailingContentDisplay(DependencyObject element, TreeTrailingContentDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentDisplayProperty, value);
        }

        #endregion Synchronized Properties & Geometry

        #region Read-Only State (Depth & Keyboard FocusVisible)

        private static readonly DependencyPropertyKey _depthPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "Depth",
                typeof(int),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(0));

        public static readonly DependencyProperty DepthProperty = _depthPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static int GetDepth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (int)element.GetValue(DepthProperty);
        }

        internal static void SetDepth(DependencyObject element, int value)
            => element.SetValue(_depthPropertyKey, value);

        private static readonly DependencyPropertyKey _isKeyboardFocusVisiblePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsKeyboardFocusVisible",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsKeyboardFocusVisibleProperty =
            _isKeyboardFocusVisiblePropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetIsKeyboardFocusVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsKeyboardFocusVisibleProperty);
        }

        internal static void SetIsKeyboardFocusVisible(DependencyObject element, bool value)
            => element.SetValue(_isKeyboardFocusVisiblePropertyKey, TreeViewAssist.BooleanBoxes.Box(value));

        #endregion Read-Only State (Depth & Keyboard FocusVisible)

        #region Node CheckBox

        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsCheckedProperty =
            DependencyProperty.RegisterAttached(
                "IsChecked",
                typeof(bool?),
                typeof(TreeViewItemAssist),
                new FrameworkPropertyMetadata(
                    TreeViewAssist.BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsCheckedChanged));

        public static bool? GetIsChecked(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool?)element.GetValue(IsCheckedProperty);
        }

        public static void SetIsChecked(DependencyObject element, bool? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckedProperty, TreeViewAssist.BooleanBoxes.BoxNullable(value));
        }

        private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TreeViewItem treeViewItem)
                TreeViewAssist.NotifyItemCheckedChanged(treeViewItem, (bool?)e.NewValue);
        }

        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCheckCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CheckCommandProperty);
        }

        public static void SetCheckCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandProperty, value);
        }

        public static readonly DependencyProperty CheckCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommandParameter",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static object? GetCheckCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CheckCommandParameterProperty);
        }

        public static void SetCheckCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandParameterProperty, value);
        }

        #endregion Node CheckBox

        #region Leading & Expanded Icons

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static PackIconKind GetLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(LeadingIconProperty);
        }

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasLeadingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty HasExpandedLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasExpandedLeadingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasExpandedLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasExpandedLeadingIconProperty);
        }

        public static void SetHasExpandedLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasExpandedLeadingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Альтернативная иконка для раскрытого родительского узла (например, <c>FolderOpen</c>).
        /// </summary>
        public static readonly DependencyProperty ExpandedLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "ExpandedLeadingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(default(PackIconKind), OnExpandedLeadingIconChanged));

        public static PackIconKind GetExpandedLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(ExpandedLeadingIconProperty);
        }

        public static void SetExpandedLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ExpandedLeadingIconProperty, value);
        }

        private static void OnExpandedLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasExpandedLeadingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasExpandedLeadingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(16.0));

        public static double GetIconSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IconSizeProperty);
        }

        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty LeadingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static Brush? GetLeadingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(LeadingIconForegroundProperty);
        }

        public static void SetLeadingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconForegroundProperty, value);
        }

        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingIconProperty);
        }

        public static void SetHasTrailingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasTrailingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        public static PackIconKind GetTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(TrailingIconProperty);
        }

        public static void SetTrailingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconProperty, value);
        }

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasTrailingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty TrailingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static Brush? GetTrailingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(TrailingIconForegroundProperty);
        }

        public static void SetTrailingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconForegroundProperty, value);
        }

        #endregion Leading & Expanded Icons

        #region Custom Leading & Trailing Content Slots

        private static readonly DependencyPropertyKey _hasLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasLeadingContent",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasLeadingContentProperty =
            _hasLeadingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingContentProperty);
        }

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasLeadingContentPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(LeadingContentProperty);
        }

        public static void SetLeadingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingContentProperty, value);
        }

        public static readonly DependencyProperty LeadingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContentTemplate",
                typeof(DataTemplate),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static DataTemplate? GetLeadingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(LeadingContentTemplateProperty);
        }

        public static void SetLeadingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingContentTemplateProperty, value);
        }

        private static readonly DependencyPropertyKey _hasTrailingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasTrailingContent",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasTrailingContentProperty =
            _hasTrailingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingContentProperty);
        }

        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasTrailingContentPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(TrailingContentProperty);
        }

        public static void SetTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentProperty, value);
        }

        public static readonly DependencyProperty TrailingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentTemplate",
                typeof(DataTemplate),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static DataTemplate? GetTrailingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(TrailingContentTemplateProperty);
        }

        public static void SetTrailingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentTemplateProperty, value);
        }

        #endregion Custom Leading & Trailing Content Slots

        #region Counter Badge

        public static readonly DependencyProperty HasCounterProperty =
            DependencyProperty.RegisterAttached(
                "HasCounter",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterProperty);
        }

        public static void SetHasCounter(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasCounterProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.RegisterAttached(
                "Counter",
                typeof(string),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null, OnCounterChanged));

        public static string? GetCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(CounterProperty);
        }

        public static void SetCounter(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterProperty, value);
        }

        private static void OnCounterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasCounterProperty) == DependencyProperty.UnsetValue)
            {
                var hasValue = e.NewValue is string s && !string.IsNullOrEmpty(s);
                d.SetCurrentValue(HasCounterProperty, TreeViewAssist.BooleanBoxes.Box(hasValue));
            }
        }

        private static readonly DependencyPropertyKey _hasCounterBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterBackground",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasCounterBackgroundProperty =
            _hasCounterBackgroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterBackgroundProperty);
        }

        public static readonly DependencyProperty CounterBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterBackground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterBackgroundPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterBackgroundProperty);
        }

        public static void SetCounterBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterBackgroundProperty, value);
        }

        private static readonly DependencyPropertyKey _hasCounterForegroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterForeground",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasCounterForegroundProperty =
            _hasCounterForegroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterForegroundProperty);
        }

        public static readonly DependencyProperty CounterForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterForegroundPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterForegroundProperty);
        }

        public static void SetCounterForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterForegroundProperty, value);
        }

        #endregion Counter Badge
    }
}