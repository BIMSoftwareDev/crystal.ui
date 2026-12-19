using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Crystal styled window: a <c>Window</c> with its own chrome, an overlay layer for dialogs, drawers and banner messages.</summary>
    public partial class CrystalWindow
    {
        #region Header & Caption Buttons

        /// <summary>Identifies the <c>ShowLabel</c> dependency property.</summary>
        public static readonly DependencyProperty ShowLabelProperty
            = DependencyProperty.Register(
                nameof(ShowLabel),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the logo at the left of the header is shown; <c>true</c> by default.</summary>
        public bool ShowLabel
        {
            get => (bool)GetValue(ShowLabelProperty);
            set => SetValue(ShowLabelProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowTitle</c> dependency property.</summary>
        public static readonly DependencyProperty ShowTitleProperty
            = DependencyProperty.Register(
                nameof(ShowTitle),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the window title is shown in the header; <c>true</c> by default.</summary>
        public bool ShowTitle
        {
            get => (bool)GetValue(ShowTitleProperty);
            set => SetValue(ShowTitleProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>TitleFontFamily</c> dependency property.</summary>
        public static readonly DependencyProperty TitleFontFamilyProperty
            = DependencyProperty.Register(
                nameof(TitleFontFamily),
                typeof(FontFamily),
                typeof(CrystalWindow),
                new PropertyMetadata(default(FontFamily)));

        /// <summary>Gets or sets the font family of the window title.</summary>
        public FontFamily? TitleFontFamily
        {
            get => (FontFamily?)GetValue(TitleFontFamilyProperty);
            set => SetValue(TitleFontFamilyProperty, value);
        }

        /// <summary>Identifies the <c>TitleFontWeight</c> dependency property.</summary>
        public static readonly DependencyProperty TitleFontWeightProperty
            = DependencyProperty.Register(
                nameof(TitleFontWeight),
                typeof(FontWeight),
                typeof(CrystalWindow),
                new PropertyMetadata(default(FontWeight)));

        /// <summary>Gets or sets the font weight of the window title.</summary>
        public FontWeight TitleFontWeight
        {
            get => (FontWeight)GetValue(TitleFontWeightProperty);
            set => SetValue(TitleFontWeightProperty, value);
        }

        /// <summary>Identifies the <c>ShowMaximizeButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowMaximizeButtonProperty
            = DependencyProperty.Register(
                nameof(ShowMaximizeButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the maximize button is shown in the header; <c>true</c> by default.</summary>
        public bool ShowMaximizeButton
        {
            get => (bool)GetValue(ShowMaximizeButtonProperty);
            set => SetValue(ShowMaximizeButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowMinimizeButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowMinimizeButtonProperty
            = DependencyProperty.Register(
                nameof(ShowMinimizeButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the minimize button is shown in the header; <c>true</c> by default.</summary>
        public bool ShowMinimizeButton
        {
            get => (bool)GetValue(ShowMinimizeButtonProperty);
            set => SetValue(ShowMinimizeButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowPinButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowPinButtonProperty
            = DependencyProperty.Register(
                nameof(ShowPinButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the pin toggle is shown in the header; <c>true</c> by default —
        /// set <c>ShowPinButton="False"</c> to hide it.
        /// The toggle is bound to <see cref="System.Windows.Window.Topmost"/>: a pinned window stays above all other windows.</summary>
        public bool ShowPinButton
        {
            get => (bool)GetValue(ShowPinButtonProperty);
            set => SetValue(ShowPinButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowCloseButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCloseButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets a value indicating whether the close button is shown in the header; <c>true</c> by default.</summary>
        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>LeftCommands</c> dependency property.</summary>
        public static readonly DependencyProperty LeftCommandsProperty
            = DependencyProperty.Register(
                nameof(LeftCommands),
                typeof(CrystalWindowCommands),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        /// <summary>Gets or sets the commands shown on the left side of the header.</summary>
        public CrystalWindowCommands? LeftCommands
        {
            get => (CrystalWindowCommands?)GetValue(LeftCommandsProperty);
            set => SetValue(LeftCommandsProperty, value);
        }

        /// <summary>Identifies the <c>RightCommands</c> dependency property.</summary>
        public static readonly DependencyProperty RightCommandsProperty
            = DependencyProperty.Register(
                nameof(RightCommands),
                typeof(CrystalWindowCommands),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        /// <summary>Gets or sets the commands shown on the right side of the header.</summary>
        public CrystalWindowCommands? RightCommands
        {
            get => (CrystalWindowCommands?)GetValue(RightCommandsProperty);
            set => SetValue(RightCommandsProperty, value);
        }

        #endregion Header & Caption Buttons
    }
}
