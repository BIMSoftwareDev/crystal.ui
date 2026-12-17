using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
        #region Header & Caption Buttons

        public static readonly DependencyProperty ShowLabelProperty
            = DependencyProperty.Register(
                nameof(ShowLabel),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowLabel
        {
            get => (bool)GetValue(ShowLabelProperty);
            set => SetValue(ShowLabelProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowTitleProperty
            = DependencyProperty.Register(
                nameof(ShowTitle),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowTitle
        {
            get => (bool)GetValue(ShowTitleProperty);
            set => SetValue(ShowTitleProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TitleFontFamilyProperty
            = DependencyProperty.Register(
                nameof(TitleFontFamily),
                typeof(FontFamily),
                typeof(CrystalWindow),
                new PropertyMetadata(default(FontFamily)));

        public FontFamily? TitleFontFamily
        {
            get => (FontFamily?)GetValue(TitleFontFamilyProperty);
            set => SetValue(TitleFontFamilyProperty, value);
        }

        public static readonly DependencyProperty TitleFontWeightProperty
            = DependencyProperty.Register(
                nameof(TitleFontWeight),
                typeof(FontWeight),
                typeof(CrystalWindow),
                new PropertyMetadata(default(FontWeight)));

        public FontWeight TitleFontWeight
        {
            get => (FontWeight)GetValue(TitleFontWeightProperty);
            set => SetValue(TitleFontWeightProperty, value);
        }

        public static readonly DependencyProperty ShowMaximizeButtonProperty
            = DependencyProperty.Register(
                nameof(ShowMaximizeButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowMaximizeButton
        {
            get => (bool)GetValue(ShowMaximizeButtonProperty);
            set => SetValue(ShowMaximizeButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowMinimizeButtonProperty
            = DependencyProperty.Register(
                nameof(ShowMinimizeButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowMinimizeButton
        {
            get => (bool)GetValue(ShowMinimizeButtonProperty);
            set => SetValue(ShowMinimizeButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowCloseButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeftCommandsProperty
            = DependencyProperty.Register(
                nameof(LeftCommands),
                typeof(CrystalWindowCommands),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public CrystalWindowCommands? LeftCommands
        {
            get => (CrystalWindowCommands?)GetValue(LeftCommandsProperty);
            set => SetValue(LeftCommandsProperty, value);
        }

        public static readonly DependencyProperty RightCommandsProperty
            = DependencyProperty.Register(
                nameof(RightCommands),
                typeof(CrystalWindowCommands),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public CrystalWindowCommands? RightCommands
        {
            get => (CrystalWindowCommands?)GetValue(RightCommandsProperty);
            set => SetValue(RightCommandsProperty, value);
        }

        #endregion Header & Caption Buttons
    }
}
