using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public enum DialogHostOpenDialogCommandDataContextSource
    {
        SenderElement,
        DialogHostInstance,
        None
    }

    [TemplatePart(Name = PopupPartName, Type = typeof(Popup))]
    [TemplatePart(Name = PopupContentPartName, Type = typeof(ContentControl))]
    [TemplatePart(Name = ContentCoverGridName, Type = typeof(Grid))]
    [TemplateVisualState(GroupName = PopupStatesGroupName, Name = OpenStateName)]
    [TemplateVisualState(GroupName = PopupStatesGroupName, Name = ClosedStateName)]
    public partial class DialogHost : ContentControl
    {
        public const string DefaultIdentifier = "MainDialogHost";
        public const string PopupStatesGroupName = "PopupStates";
        public const string PopupPartName = "PART_Popup";
        public const string PopupContentPartName = "PART_PopupContentElement";
        public const string ContentCoverGridName = "PART_ContentCoverGrid";
        public const string OpenStateName = "Open";
        public const string ClosedStateName = "Closed";

        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly object _loadedInstancesLock = new();
        private static readonly HashSet<WeakReference<DialogHost>> _loadedInstances = [];

        private Popup? _popup;
        private ContentControl? _popupContentControl;
        private Grid? _contentCoverGrid;
        private Window? _subscribedWindow;

        private TaskCompletionSource<object?>? _dialogTaskCompletionSource;
        private DialogOpenedEventHandler? _asyncShowOpenedEventHandler;
        private DialogClosingEventHandler? _asyncShowClosingEventHandler;
        private DialogClosedEventHandler? _asyncShowClosedEventHandler;

        private DialogOpenedEventHandler? _attachedDialogOpenedEventHandler;
        private DialogClosingEventHandler? _attachedDialogClosingEventHandler;
        private DialogClosedEventHandler? _attachedDialogClosedEventHandler;

        private IInputElement? _restoreFocusDialogClose;
        private bool _clearDynamicContentOnPopupClosed;
        private bool _clearCommandDataContextOnPopupClosed;
        private bool _isCoverMouseDown;

        public static readonly RoutedCommand OpenDialogCommand = new(nameof(OpenDialogCommand), typeof(DialogHost));
        public static readonly RoutedCommand CloseDialogCommand = new(nameof(CloseDialogCommand), typeof(DialogHost));

        static DialogHost()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHost),
                new FrameworkPropertyMetadata(typeof(DialogHost)));

            CommandManager.RegisterClassCommandBinding(
                typeof(DialogHost),
                new CommandBinding(OpenDialogCommand, OnOpenDialogExecuted));

            CommandManager.RegisterClassCommandBinding(
                typeof(DialogHost),
                new CommandBinding(CloseDialogCommand, OnCloseDialogExecuted, OnCloseDialogCanExecute));
        }

        public DialogHost()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }


    }
}