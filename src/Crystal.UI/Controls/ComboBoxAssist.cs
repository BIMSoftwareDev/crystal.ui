using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml;
using Expression = System.Linq.Expressions.Expression;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public enum ComboBoxState
    {
        None,
        Error,
        Warning,
        Success
    }

    public enum ComboBoxSize
    {
        Xs,
        Sm,
        Md,
        Lg
    }

    public enum LabelPlacement
    {
        Top,
        Left
    }

    public static partial class ComboBoxAssist
    {
        internal const string EditableTextBoxPartName = "PART_EditableTextBox";
        internal const string SearchTextBoxPartName = "PART_SearchTextBox";
        internal const string SearchHeaderPartName = "PART_SearchHeader";
        internal const string PopupPartName = "PART_Popup";
        internal const string PopupScrollViewerPartName = "PART_PopupScrollViewer";
        internal const string FieldRootPartName = "PART_FieldRoot";

        public static readonly RoutedUICommand ClearCommand =
            new("Clear", nameof(ClearCommand), typeof(ComboBoxAssist));

        public static readonly RoutedUICommand ClearSearchCommand =
            new("ClearSearch", nameof(ClearSearchCommand), typeof(ComboBoxAssist));

        private static readonly ConcurrentDictionary<(Type OwnerType, string PropertyPath), Func<object, object?>?> PropertyAccessorCache = new();

        private sealed class SearchSessionState
        {
            public object? SavedSelectedItem;
            public bool HasSavedSelection;
            public bool UserCommittedSelection;
            public bool IsUpdatingFilter;
            public bool IsSyncingSearchText;
            public bool AllowItemKeyboardFocus;
            public bool UserEditingEditableText;
            public Popup? SubscribedPopup;
            public EventHandler? PopupOpenedHandler;
        }

        private static readonly DependencyProperty SearchSessionStateProperty =
            DependencyProperty.RegisterAttached(
                "SearchSessionState",
                typeof(SearchSessionState),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        static ComboBoxAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(ComboBox),
                new CommandBinding(ClearCommand, OnClearCommandExecuted, OnClearCommandCanExecute));

            CommandManager.RegisterClassCommandBinding(
                typeof(ComboBox),
                new CommandBinding(ClearSearchCommand, OnClearSearchCommandExecuted, OnClearSearchCommandCanExecute));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnComboBoxLoaded));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                FrameworkElement.UnloadedEvent,
                new RoutedEventHandler(OnComboBoxUnloaded));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                Selector.SelectionChangedEvent,
                new SelectionChangedEventHandler(OnComboBoxSelectionChanged));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                TextBoxBase.TextChangedEvent,
                new TextChangedEventHandler(OnComboBoxInnerTextChanged));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewTextInputEvent,
                new TextCompositionEventHandler(OnComboBoxPreviewTextInput));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                DataObject.PastingEvent,
                new DataObjectPastingEventHandler(OnComboBoxPasting));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewKeyDownEvent,
                new KeyEventHandler(OnComboBoxPreviewKeyDown));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.KeyDownEvent,
                new KeyEventHandler(OnComboBoxKeyDown));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                Keyboard.PreviewGotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnComboBoxPreviewGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnComboBoxGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewMouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnComboBoxPreviewMouseLeftButtonDown));
        }


        #region Popup Placement Calculation

        private static void OnUseSmartPopupPlacementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Popup popup)
                return;

            if ((bool)e.NewValue)
            {
                popup.Placement = PlacementMode.Custom;
                popup.CustomPopupPlacementCallback = (popupSize, targetSize, _) => CalculatePopupPlacement(popup, popupSize, targetSize);
            }
            else
            {
                popup.CustomPopupPlacementCallback = null;
                popup.Placement = PlacementMode.Bottom;
            }
        }

        private static CustomPopupPlacement[] CalculatePopupPlacement(Popup popup, Size popupSize, Size targetSize)
        {
            Visual? referenceVisual = popup.PlacementTarget ?? popup.Child;
            var scaleX = 1.0;
            var scaleY = 1.0;

            if (referenceVisual is not null)
            {
                var dpi = VisualTreeHelper.GetDpi(referenceVisual);
                scaleX = dpi.DpiScaleX;
                scaleY = dpi.DpiScaleY;
            }

            var childMargin = (popup.Child as FrameworkElement)?.Margin ?? default;
            var marginLeft = childMargin.Left * scaleX;
            var marginRight = childMargin.Right * scaleX;
            var marginTop = childMargin.Top * scaleY;
            var marginBottom = childMargin.Bottom * scaleY;

            var gapDip = popup.TemplatedParent is DependencyObject templatedParent
                ? GetDropDownVerticalOffset(templatedParent)
                : 4.0;
            var gapY = gapDip * scaleY;

            var cardWidth = Math.Max(0.0, popupSize.Width - marginLeft - marginRight);
            var cardHeight = Math.Max(0.0, popupSize.Height - marginTop - marginBottom);

            var isRtl = (popup.PlacementTarget as FrameworkElement)?.FlowDirection == FlowDirection.RightToLeft;
            var x = isRtl ? -cardWidth - marginRight : -marginLeft;

            var bottomPlacement = new CustomPopupPlacement(
                new Point(x, targetSize.Height + gapY - marginTop),
                PopupPrimaryAxis.Horizontal);

            var topPlacement = new CustomPopupPlacement(
                new Point(x, -cardHeight - gapY - marginTop),
                PopupPrimaryAxis.Horizontal);

            return [bottomPlacement, topPlacement];
        }

        #endregion Popup Placement Calculation


    }
}