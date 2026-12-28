using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>DrawerHost part with the properties shared by all four drawers: overlay, open mode, animation durations and the open state flags.</summary>
    public partial class DrawerHost : ContentControl
    {
        #region Common DrawerHost properties

        /// <summary>Identifies the <c>OverlayBackground</c> dependency property.</summary>
        public static readonly DependencyProperty OverlayBackgroundProperty =
            DependencyProperty.Register(
                nameof(OverlayBackground),
                typeof(Brush),
                typeof(DrawerHost),
                new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>OpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty OpenModeProperty =
            DependencyProperty.Register(
                nameof(OpenMode),
                typeof(DrawerHostOpenMode),
                typeof(DrawerHost),
                new PropertyMetadata(DrawerHostOpenMode.Modal, OnOpenModeChanged));

        /// <summary>Identifies the <c>CloseOnEscape</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(true));

        /// <summary>Identifies the <c>OpenDuration</c> dependency property.</summary>
        public static readonly DependencyProperty OpenDurationProperty =
            DependencyProperty.Register(
                nameof(OpenDuration),
                typeof(Duration),
                typeof(DrawerHost),
                new PropertyMetadata(new Duration(_defaultOpenTimeSpan)),
                IsValidDuration);

        /// <summary>Identifies the <c>CloseDuration</c> dependency property.</summary>
        public static readonly DependencyProperty CloseDurationProperty =
            DependencyProperty.Register(
                nameof(CloseDuration),
                typeof(Duration),
                typeof(DrawerHost),
                new PropertyMetadata(new Duration(_defaultCloseTimeSpan)),
                IsValidDuration);

        // Round-21 F21-CMP-05: a negative duration silently meant instant; Automatic
        // stays allowed (the fallback resolver maps it) and zero is a legitimate
        // instant request.
        private static bool IsValidDuration(object value)
            => value is Duration duration && (!duration.HasTimeSpan || duration.TimeSpan >= TimeSpan.Zero);

        private static readonly DependencyPropertyKey _isAnyDrawerOpenPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsAnyDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(false));

        /// <summary>Identifies the <c>IsAnyDrawerOpen</c> read-only dependency property.</summary>
        public static readonly DependencyProperty IsAnyDrawerOpenProperty =
            _isAnyDrawerOpenPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _isAnyModalDrawerOpenPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsAnyModalDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(false));

        /// <summary>Identifies the <c>IsAnyModalDrawerOpen</c> read-only dependency property.</summary>
        public static readonly DependencyProperty IsAnyModalDrawerOpenProperty =
            _isAnyModalDrawerOpenPropertyKey.DependencyProperty;

        /// <summary>Brush of the scrim shown over the content behind an open modal drawer.</summary>
        public Brush? OverlayBackground
        {
            get => (Brush?)GetValue(OverlayBackgroundProperty);
            set => SetValue(OverlayBackgroundProperty, value);
        }

        /// <summary>Default open mode of the drawers of this host: <c>Modal</c> dims the content behind the drawer, <c>Standard</c> leaves it interactive.</summary>
        public DrawerHostOpenMode OpenMode
        {
            get => (DrawerHostOpenMode)GetValue(OpenModeProperty);
            set => SetValue(OpenModeProperty, value);
        }

        /// <summary>Whether the Escape key closes the open drawer. <c>true</c> by default.</summary>
        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        /// <summary>Duration of the opening animation. 300 milliseconds by default.</summary>
        public Duration OpenDuration
        {
            get => (Duration)GetValue(OpenDurationProperty);
            set => SetValue(OpenDurationProperty, value);
        }

        /// <summary>Duration of the closing animation. 250 milliseconds by default.</summary>
        public Duration CloseDuration
        {
            get => (Duration)GetValue(CloseDurationProperty);
            set => SetValue(CloseDurationProperty, value);
        }

        /// <summary>Whether at least one of the four drawers is open; read-only.</summary>
        public bool IsAnyDrawerOpen
        {
            get => (bool)GetValue(IsAnyDrawerOpenProperty);
            private set => SetValue(_isAnyDrawerOpenPropertyKey, value);
        }

        /// <summary>Whether at least one open drawer is shown in modal mode; read-only.</summary>
        public bool IsAnyModalDrawerOpen
        {
            get => (bool)GetValue(IsAnyModalDrawerOpenProperty);
            private set => SetValue(_isAnyModalDrawerOpenPropertyKey, value);
        }

        #endregion Common DrawerHost properties
    }
}
