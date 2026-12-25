using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class SnackbarViewModel : BindableBase
    {
        private SnackbarAppearance _selectedAppearance = SnackbarAppearance.Surface;
        private SnackbarPlacement _selectedPlacement = SnackbarPlacement.BottomRight;
        private bool _fadeBackground;
        private string _lastActionStatus = "Click any button to send a notification to the queue.";

        public SnackbarViewModel()
        {
            MessageQueue = new SnackbarMessageQueue(TimeSpan.FromSeconds(3.5));

            ShowKindCommand = new DelegateCommand<SnackbarKind?>(OnShowKind);
            ShowWithTitleAndActionCommand = new DelegateCommand(OnShowWithTitleAndAction);
            ShowPlacementCommand = new DelegateCommand<SnackbarPlacement?>(OnShowPlacement);
            ClearQueueCommand = new DelegateCommand(() => MessageQueue.Clear());
        }

        public SnackbarMessageQueue MessageQueue { get; }

        public SnackbarAppearance SelectedAppearance
        {
            get => _selectedAppearance;
            set => SetProperty(ref _selectedAppearance, value);
        }

        public SnackbarPlacement SelectedPlacement
        {
            get => _selectedPlacement;
            set => SetProperty(ref _selectedPlacement, value);
        }

        public bool FadeBackground
        {
            get => _fadeBackground;
            set => SetProperty(ref _fadeBackground, value);
        }

        public string LastActionStatus
        {
            get => _lastActionStatus;
            set => SetProperty(ref _lastActionStatus, value);
        }

        public DelegateCommand<SnackbarKind?> ShowKindCommand { get; }
        public DelegateCommand ShowWithTitleAndActionCommand { get; }
        public DelegateCommand<SnackbarPlacement?> ShowPlacementCommand { get; }
        public DelegateCommand ClearQueueCommand { get; }

        private void OnShowKind(SnackbarKind? kindArg)
        {
            var kind = kindArg ?? SnackbarKind.Default;

            var content = kind switch
            {
                SnackbarKind.Info => "An update of the Crystal.UI library to version 1.28.0 is available.",
                SnackbarKind.Success => "The project changes were saved.",
                SnackbarKind.Warning => "The session token expires in 5 minutes.",
                SnackbarKind.Error => "Could not connect to the remote build server.",
                SnackbarKind.Loading => "Synchronizing resources and compiling themes…",
                SnackbarKind.Persistent => "The notification stays on screen until the user closes it.",
                _ => "The interface settings were applied."
            };

            MessageQueue.Enqueue(content, kind, options =>
            {
                options.Appearance = SelectedAppearance;
                options.Placement = SelectedPlacement;
                options.FadeBackground = FadeBackground;
                options.AlwaysShow = true;

                if (kind == SnackbarKind.Loading)
                {
                    options.IsClosable = true;
                }
            });
        }

        private void OnShowWithTitleAndAction()
        {
            MessageQueue.Enqueue(
                "The file Architecture_Spec.pdf was moved to the trash.",
                SnackbarKind.Info,
                options =>
                {
                    options.Title = "The item was deleted";
                    options.Appearance = SelectedAppearance;
                    options.Placement = SelectedPlacement;
                    options.FadeBackground = FadeBackground;
                    options.IsClosable = true;
                    options.AlwaysShow = true;
                    options.WithAction("Cancel", () =>
                    {
                        LastActionStatus = $"Action Undo completed at {DateTime.Now:HH:mm:ss}.";
                    });
                });
        }

        private void OnShowPlacement(SnackbarPlacement? placementArg)
        {
            var placement = placementArg ?? SnackbarPlacement.BottomCenter;
            SelectedPlacement = placement;

            var placementText = placement switch
            {
                SnackbarPlacement.TopLeft => "Shown at the top left.",
                SnackbarPlacement.TopCenter => "Shown at the top centre.",
                SnackbarPlacement.TopRight => "Shown at the top right.",
                SnackbarPlacement.BottomLeft => "Shown at the bottom left.",
                SnackbarPlacement.BottomCenter => "Shown at the bottom centre.",
                _ => "Shown at the bottom right.",
            };

            MessageQueue.Enqueue(
                placementText,
                SnackbarKind.Info,
                options =>
                {
                    options.Title = "Positioning (Placement)";
                    options.Placement = placement;
                    options.Appearance = SelectedAppearance;
                    options.FadeBackground = FadeBackground;
                    options.IsClosable = true;
                    options.AlwaysShow = true;
                });
        }
    }
}