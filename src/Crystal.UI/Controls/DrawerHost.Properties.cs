using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class DrawerHost : ContentControl
    {
        #region Common DrawerHost properties

        public static readonly DependencyProperty OverlayBackgroundProperty =
            DependencyProperty.Register(
                nameof(OverlayBackground),
                typeof(Brush),
                typeof(DrawerHost),
                new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty OpenModeProperty =
            DependencyProperty.Register(
                nameof(OpenMode),
                typeof(DrawerHostOpenMode),
                typeof(DrawerHost),
                new PropertyMetadata(DrawerHostOpenMode.Modal, OnOpenModeChanged));

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(true));

        public static readonly DependencyProperty OpenDurationProperty =
            DependencyProperty.Register(
                nameof(OpenDuration),
                typeof(Duration),
                typeof(DrawerHost),
                new PropertyMetadata(new Duration(_defaultOpenTimeSpan)));

        public static readonly DependencyProperty CloseDurationProperty =
            DependencyProperty.Register(
                nameof(CloseDuration),
                typeof(Duration),
                typeof(DrawerHost),
                new PropertyMetadata(new Duration(_defaultCloseTimeSpan)));

        private static readonly DependencyPropertyKey _isAnyDrawerOpenPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsAnyDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(false));

        public static readonly DependencyProperty IsAnyDrawerOpenProperty =
            _isAnyDrawerOpenPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _isAnyModalDrawerOpenPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsAnyModalDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(false));

        public static readonly DependencyProperty IsAnyModalDrawerOpenProperty =
            _isAnyModalDrawerOpenPropertyKey.DependencyProperty;

        public Brush? OverlayBackground
        {
            get => (Brush?)GetValue(OverlayBackgroundProperty);
            set => SetValue(OverlayBackgroundProperty, value);
        }

        public DrawerHostOpenMode OpenMode
        {
            get => (DrawerHostOpenMode)GetValue(OpenModeProperty);
            set => SetValue(OpenModeProperty, value);
        }

        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        public Duration OpenDuration
        {
            get => (Duration)GetValue(OpenDurationProperty);
            set => SetValue(OpenDurationProperty, value);
        }

        public Duration CloseDuration
        {
            get => (Duration)GetValue(CloseDurationProperty);
            set => SetValue(CloseDurationProperty, value);
        }

        public bool IsAnyDrawerOpen
        {
            get => (bool)GetValue(IsAnyDrawerOpenProperty);
            private set => SetValue(_isAnyDrawerOpenPropertyKey, value);
        }

        public bool IsAnyModalDrawerOpen
        {
            get => (bool)GetValue(IsAnyModalDrawerOpenProperty);
            private set => SetValue(_isAnyModalDrawerOpenPropertyKey, value);
        }

        #endregion Common DrawerHost properties
    }
}
