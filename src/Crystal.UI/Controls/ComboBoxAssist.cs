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
    /// <summary>Validation state of the combo box field; the border and the hint text take its colour.</summary>
    public enum ComboBoxState
    {
        /// <summary>No validation state; the field uses its normal look.</summary>
        None,
        /// <summary>Error state: the border and the hint use the destructive colour.</summary>
        Error,
        /// <summary>Warning state: the border and the hint use the warning colour.</summary>
        Warning,
        /// <summary>Success state: the border and the hint use the success colour.</summary>
        Success
    }

    /// <summary>Size scale of the combo box field.</summary>
    public enum ComboBoxSize
    {
        /// <summary>Extra small size.</summary>
        Xs,
        /// <summary>Small size.</summary>
        Sm,
        /// <summary>Default size.</summary>
        Md,
        /// <summary>Large size.</summary>
        Lg
    }

    /// <summary>Placement of the field label relative to the input.</summary>
    public enum LabelPlacement
    {
        /// <summary>The label is placed above the input.</summary>
        Top,
        /// <summary>The label is placed to the left of the input.</summary>
        Left
    }

    /// <summary>
    /// Attached properties and behaviors of a <c>ComboBox</c>: field sizes, validation states, the placeholder hint,
    /// search inside the drop-down, the clear commands and smart popup placement.
    /// </summary>
    public static partial class ComboBoxAssist
    {
        internal const string EditableTextBoxPartName = "PART_EditableTextBox";
        internal const string SearchTextBoxPartName = "PART_SearchTextBox";
        internal const string SearchHeaderPartName = "PART_SearchHeader";
        internal const string PopupPartName = "PART_Popup";
        internal const string PopupScrollViewerPartName = "PART_PopupScrollViewer";
        internal const string FieldRootPartName = "PART_FieldRoot";

        /// <summary>The routed command that clears the selected item and the text of the combo box. Its text is read from <see cref="CrystalStrings"/> at first use: set the culture before touching the command.</summary>
        public static readonly RoutedUICommand ClearCommand =
            new(CrystalStrings.ControlClear, nameof(ClearCommand), typeof(ComboBoxAssist));

        /// <summary>The routed command that clears the search text of the combo box drop-down. Its text is read from <see cref="CrystalStrings"/> at first use: set the culture before touching the command.</summary>
        public static readonly RoutedUICommand ClearSearchCommand =
            new(CrystalStrings.ComboBoxClearSearch, nameof(ClearSearchCommand), typeof(ComboBoxAssist));

        private static readonly ConcurrentDictionary<(Type OwnerType, string PropertyPath), Func<object, object?>?> PropertyAccessorCache = new();

        // Bounded accessor cache (round-15 F15-ARCH-07): past the cap an arbitrary
        // entry is evicted instead of growing per distinct (type, path) pair.
        private const int MaxPropertyAccessors = 256;

        private sealed class SearchSessionState
        {
            /// <summary>The selected item saved while the user searches in the drop-down, restored when the search ends without a choice.</summary>
            public object? SavedSelectedItem;
            /// <summary>Whether a selected item was saved for the current search session.</summary>
            public bool HasSavedSelection;
            /// <summary>Whether the user chose an item during the current search session.</summary>
            public bool UserCommittedSelection;
            /// <summary>Whether the filter of the drop-down list is being updated; guards against re-entrant handling.</summary>
            public bool IsUpdatingFilter;
            /// <summary>Whether the search text is being synchronised from the filter; guards against re-entrant handling.</summary>
            public bool IsSyncingSearchText;
            /// <summary>Whether drop-down items may take keyboard focus during the current interaction.</summary>
            public bool AllowItemKeyboardFocus;
            /// <summary>Whether the user is editing the text of the editable combo box.</summary>
            public bool UserEditingEditableText;
            /// <summary>The popup the search session is currently subscribed to, if any.</summary>
            public Popup? SubscribedPopup;
            /// <summary>Handler subscribed to the open event of that popup.</summary>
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

            ValidationErrorAnnouncer.RegisterComboBox();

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