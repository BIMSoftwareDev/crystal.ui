using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Source of the data context assigned to a dialog opened through <c>DialogHost.OpenDialogCommand</c>.
    /// </summary>
    public enum DialogHostOpenDialogCommandDataContextSource
    {
        /// <summary>
        /// The data context of the element that raised the command is used.
        /// </summary>
        SenderElement,
        /// <summary>
        /// The data context of the <c>DialogHost</c> that handles the command is used.
        /// </summary>
        DialogHostInstance,
        /// <summary>
        /// No data context is passed to the dialog.
        /// </summary>
        None
    }

    /// <summary>
    /// Content control that shows modal dialogs in a popup above its content area, with an optional cover behind the dialog.
    /// </summary>
    [TemplatePart(Name = PopupPartName, Type = typeof(Popup))]
    [TemplatePart(Name = PopupContentPartName, Type = typeof(ContentControl))]
    [TemplatePart(Name = ContentCoverGridName, Type = typeof(Grid))]
    [TemplateVisualState(GroupName = PopupStatesGroupName, Name = OpenStateName)]
    [TemplateVisualState(GroupName = PopupStatesGroupName, Name = ClosedStateName)]
    public partial class DialogHost : ContentControl
    {
        /// <summary>
        /// Default identifier of the main dialog host, used when no explicit identifier is set.
        /// </summary>
        public const string DefaultIdentifier = "MainDialogHost";
        /// <summary>
        /// Name of the visual state group that drives the popup.
        /// </summary>
        public const string PopupStatesGroupName = "PopupStates";
        /// <summary>
        /// Name of the template part that hosts the popup.
        /// </summary>
        public const string PopupPartName = "PART_Popup";
        /// <summary>
        /// Name of the template part that hosts the content of the dialog.
        /// </summary>
        public const string PopupContentPartName = "PART_PopupContentElement";
        /// <summary>
        /// Name of the template part of the cover drawn behind the dialog, which also catches clicks outside it.
        /// </summary>
        public const string ContentCoverGridName = "PART_ContentCoverGrid";
        /// <summary>
        /// Visual state of an open popup.
        /// </summary>
        public const string OpenStateName = "Open";
        /// <summary>
        /// Visual state of a closed popup.
        /// </summary>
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
        private UIElement? _focusPopupTarget;
        private Grid? _contentCoverGrid;
        private Window? _subscribedWindow;

        private TaskCompletionSource<object?>? _dialogTaskCompletionSource;

        // Round-21 F21-ARCH-01: bumped on each open; a close-restore queued by an
        // earlier HandleClosed must not steal focus from a dialog reopened by a
        // DialogClosed handler (a generation mismatch skips the stale restore).
        private int _openGeneration;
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
        // Round-15 F15-CMP-10: InternalClose is dispatching DialogClosing handlers;
        // reentrant closes and direct IsOpen=false sets are ignored while it runs so
        // the veto stays authoritative. _suppressIsOpenCallback guards the revert.
        private bool _isInternalCloseDispatching;
        private bool _suppressIsOpenCallback;

        /// <summary>
        /// Routed command that opens the dialog configured in its command parameter in the nearest <c>DialogHost</c>;
        /// it can execute only while no dialog is open, and executing it while a dialog is open throws
        /// <see cref="InvalidOperationException"/> (the same already-open contract as the async Show APIs).
        /// </summary>
        public static readonly RoutedCommand OpenDialogCommand = new(nameof(OpenDialogCommand), typeof(DialogHost));
        /// <summary>
        /// Routed command that closes the dialog of the nearest <c>DialogHost</c>; it can execute only while a dialog is open.
        /// </summary>
        public static readonly RoutedCommand CloseDialogCommand = new(nameof(CloseDialogCommand), typeof(DialogHost));

        static DialogHost()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHost),
                new FrameworkPropertyMetadata(typeof(DialogHost)));

            CommandManager.RegisterClassCommandBinding(
                typeof(DialogHost),
                new CommandBinding(OpenDialogCommand, OnOpenDialogExecuted, OnOpenDialogCanExecute));

            CommandManager.RegisterClassCommandBinding(
                typeof(DialogHost),
                new CommandBinding(CloseDialogCommand, OnCloseDialogExecuted, OnCloseDialogCanExecute));
        }

        /// <summary>
        /// Initializes a new instance of the <c>DialogHost</c> class and subscribes it to the loaded and unloaded events.
        /// </summary>
        public DialogHost()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }


    }
}