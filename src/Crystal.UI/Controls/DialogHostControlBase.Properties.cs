using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Serves as the base class of the controls that show the content of a dialog, providing the title, message, icon and state properties their template binds to.</summary>
    public abstract partial class DialogHostControlBase : Control
    {
        #region Appearance & Content Properties

        /// <summary>Identifies the <c>UniformCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(DialogHostControlBase),
                new PropertyMetadata(12.0),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the corner radius applied to the dialog surface, twelve device independent pixels by default.</summary>
        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }
        // Round-21 F21-CMP-06: the shared finite non-negative radius validator,
        // matching ButtonAssist/Card/PopupBox instead of silently zeroing in the binding.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        /// <summary>Identifies the <c>DialogLevelType</c> dependency property.</summary>
        public static readonly DependencyProperty DialogLevelTypeProperty =
            DependencyProperty.Register(
                nameof(DialogLevelType),
                typeof(DialogLevelType),
                typeof(DialogHostControlBase),
                new PropertyMetadata(Controls.DialogLevelType.None));

        /// <summary>Gets or sets the level of the dialog, which selects its color, icon and label; <c>DialogLevelType.None</c> by default.</summary>
        public DialogLevelType DialogLevelType
        {
            get => (DialogLevelType)GetValue(DialogLevelTypeProperty);
            set => SetValue(DialogLevelTypeProperty, value);
        }

        /// <summary>Identifies the <c>IsDestructive</c> dependency property.</summary>
        public static readonly DependencyProperty IsDestructiveProperty =
            DependencyProperty.Register(
                nameof(IsDestructive),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets or sets a value indicating whether the dialog asks for a destructive action, which styles the accept button as destructive.</summary>
        public bool IsDestructive
        {
            get => (bool)GetValue(IsDestructiveProperty);
            set => SetValue(IsDestructiveProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IconGeometry</c> dependency property.</summary>
        public static readonly DependencyProperty IconGeometryProperty =
            DependencyProperty.Register(
                nameof(IconGeometry),
                typeof(Geometry),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the geometry of the icon shown beside the dialog message.</summary>
        public Geometry? IconGeometry
        {
            get => (Geometry?)GetValue(IconGeometryProperty);
            set => SetValue(IconGeometryProperty, value);
        }

        /// <summary>Identifies the <c>IconForeground</c> dependency property.</summary>
        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the brush of the icon shown in the dialog.</summary>
        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        /// <summary>Identifies the <c>IconBackground</c> dependency property.</summary>
        public static readonly DependencyProperty IconBackgroundProperty =
            DependencyProperty.Register(
                nameof(IconBackground),
                typeof(Brush),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the background brush of the circle behind the icon of the dialog.</summary>
        public Brush? IconBackground
        {
            get => (Brush?)GetValue(IconBackgroundProperty);
            set => SetValue(IconBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>ShowIcon</c> dependency property.</summary>
        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the dialog shows its icon; enabled by default.</summary>
        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyPropertyKey HasTitlePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasTitle),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasTitle</c> dependency property.</summary>
        public static readonly DependencyProperty HasTitleProperty = HasTitlePropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the dialog has a title, that is whether <c>Title</c> contains non whitespace text.</summary>
        public bool HasTitle => (bool)GetValue(HasTitleProperty);

        /// <summary>Identifies the <c>Title</c> dependency property.</summary>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasTitlePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

        /// <summary>Gets or sets the title shown at the top of the dialog.</summary>
        public string? Title
        {
            get => (string?)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        private static readonly DependencyPropertyKey HasMessagePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasMessage),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasMessage</c> dependency property.</summary>
        public static readonly DependencyProperty HasMessageProperty = HasMessagePropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the dialog has a message, that is whether <c>Message</c> contains non whitespace text.</summary>
        public bool HasMessage => (bool)GetValue(HasMessageProperty);

        /// <summary>Identifies the <c>Message</c> dependency property.</summary>
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasMessagePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

        /// <summary>Gets or sets the main message shown in the dialog.</summary>
        public string? Message
        {
            get => (string?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        private static readonly DependencyPropertyKey HasAdditionalMessagePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasAdditionalMessage),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasAdditionalMessage</c> dependency property.</summary>
        public static readonly DependencyProperty HasAdditionalMessageProperty = HasAdditionalMessagePropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the dialog has an additional message, that is whether <c>AdditionalMessage</c> contains non whitespace text.</summary>
        public bool HasAdditionalMessage => (bool)GetValue(HasAdditionalMessageProperty);

        /// <summary>Identifies the <c>AdditionalMessage</c> dependency property.</summary>
        public static readonly DependencyProperty AdditionalMessageProperty =
            DependencyProperty.Register(
                nameof(AdditionalMessage),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasAdditionalMessagePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

        /// <summary>Gets or sets the detailed text shown below the message and copied to the clipboard by the copy button.</summary>
        public string? AdditionalMessage
        {
            get => (string?)GetValue(AdditionalMessageProperty);
            set => SetValue(AdditionalMessageProperty, value);
        }

        private static readonly DependencyPropertyKey IsCopiedPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsCopied),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>IsCopied</c> dependency property.</summary>
        public static readonly DependencyProperty IsCopiedProperty = IsCopiedPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the details of the dialog have just been copied to the clipboard; it returns to false after a short delay.</summary>
        public bool IsCopied => (bool)GetValue(IsCopiedProperty);

        #endregion Appearance & Content Properties
    }
}
