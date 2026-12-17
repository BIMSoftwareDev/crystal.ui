using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public abstract partial class DialogHostControlBase : Control
    {
        #region Appearance & Content Properties

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(DialogHostControlBase),
                new PropertyMetadata(12.0));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogLevelTypeProperty =
            DependencyProperty.Register(
                nameof(DialogLevelType),
                typeof(DialogLevelType),
                typeof(DialogHostControlBase),
                new PropertyMetadata(Controls.DialogLevelType.None));

        public DialogLevelType DialogLevelType
        {
            get => (DialogLevelType)GetValue(DialogLevelTypeProperty);
            set => SetValue(DialogLevelTypeProperty, value);
        }

        public static readonly DependencyProperty IsDestructiveProperty =
            DependencyProperty.Register(
                nameof(IsDestructive),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsDestructive
        {
            get => (bool)GetValue(IsDestructiveProperty);
            set => SetValue(IsDestructiveProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IconGeometryProperty =
            DependencyProperty.Register(
                nameof(IconGeometry),
                typeof(Geometry),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Geometry? IconGeometry
        {
            get => (Geometry?)GetValue(IconGeometryProperty);
            set => SetValue(IconGeometryProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty IconBackgroundProperty =
            DependencyProperty.Register(
                nameof(IconBackground),
                typeof(Brush),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Brush? IconBackground
        {
            get => (Brush?)GetValue(IconBackgroundProperty);
            set => SetValue(IconBackgroundProperty, value);
        }

        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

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

        public static readonly DependencyProperty HasTitleProperty = HasTitlePropertyKey.DependencyProperty;

        public bool HasTitle => (bool)GetValue(HasTitleProperty);

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasTitlePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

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

        public static readonly DependencyProperty HasMessageProperty = HasMessagePropertyKey.DependencyProperty;

        public bool HasMessage => (bool)GetValue(HasMessageProperty);

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasMessagePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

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

        public static readonly DependencyProperty HasAdditionalMessageProperty = HasAdditionalMessagePropertyKey.DependencyProperty;

        public bool HasAdditionalMessage => (bool)GetValue(HasAdditionalMessageProperty);

        public static readonly DependencyProperty AdditionalMessageProperty =
            DependencyProperty.Register(
                nameof(AdditionalMessage),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasAdditionalMessagePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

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

        public static readonly DependencyProperty IsCopiedProperty = IsCopiedPropertyKey.DependencyProperty;

        public bool IsCopied => (bool)GetValue(IsCopiedProperty);

        #endregion Appearance & Content Properties
    }
}
