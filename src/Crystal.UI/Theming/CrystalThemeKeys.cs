namespace Crystal.UI.Theming
{
    public enum CrystalPaletteColor
    {
        Neutral,
        Blue,
        Green,
        Yellow,
        Orange,
        Red,
        Purple,
        Pink,
        Coral
    }

    public enum CrystalDisplayPaletteColor
    {
        Gray,
        Auburn,
        Brown,
        Orange,
        Lemon,
        Yellow,
        Olive,
        Lime,
        Green,
        Pine,
        Teal,
        Cyan,
        Blue,
        Indigo,
        Purple,
        Plum,
        Pink,
        Red,
        Coral
    }

    public static class CrystalThemeKeys
    {
        public static class Brushes
        {
            public const string Background = "Crystal.Brush.Background";
            public const string BackgroundInset = "Crystal.Brush.Background.Inset";
            public const string Foreground = "Crystal.Brush.Foreground";
            public const string Card = "Crystal.Brush.Card";
            public const string CardForeground = "Crystal.Brush.Card.Foreground";
            public const string Popover = "Crystal.Brush.Popover";
            public const string PopoverForeground = "Crystal.Brush.Popover.Foreground";
            public const string Overlay = "Crystal.Brush.Overlay";

            public const string Primary = "Crystal.Brush.Primary";
            public const string PrimaryHover = "Crystal.Brush.Primary.Hover";
            public const string PrimaryPressed = "Crystal.Brush.Primary.Pressed";
            public const string PrimaryForeground = "Crystal.Brush.Primary.Foreground";

            public const string Secondary = "Crystal.Brush.Secondary";
            public const string SecondaryHover = "Crystal.Brush.Secondary.Hover";
            public const string SecondaryPressed = "Crystal.Brush.Secondary.Pressed";
            public const string SecondarySelected = "Crystal.Brush.Secondary.Selected";
            public const string SecondaryForeground = "Crystal.Brush.Secondary.Foreground";

            public const string Muted = "Crystal.Brush.Muted";
            public const string MutedForeground = "Crystal.Brush.Muted.Foreground";
            public const string PaleForeground = "Crystal.Brush.Pale.Foreground";
            public const string Accent = "Crystal.Brush.Accent";
            public const string AccentForeground = "Crystal.Brush.Accent.Foreground";

            public const string Destructive = "Crystal.Brush.Destructive";
            public const string DestructiveHover = "Crystal.Brush.Destructive.Hover";
            public const string DestructivePressed = "Crystal.Brush.Destructive.Pressed";
            public const string DestructiveSubtle = "Crystal.Brush.Destructive.Subtle";
            public const string DestructiveForeground = "Crystal.Brush.Destructive.Foreground";
            public const string DestructiveText = "Crystal.Brush.Destructive.Text";

            public const string Success = "Crystal.Brush.Success";
            public const string SuccessHover = "Crystal.Brush.Success.Hover";
            public const string SuccessPressed = "Crystal.Brush.Success.Pressed";
            public const string SuccessEmphasis = "Crystal.Brush.Success.Emphasis";
            public const string SuccessEmphasisBorder = "Crystal.Brush.Success.Emphasis.Border";
            public const string SuccessSubtle = "Crystal.Brush.Success.Subtle";
            public const string SuccessForeground = "Crystal.Brush.Success.Foreground";

            public const string Warning = "Crystal.Brush.Warning";
            public const string WarningEmphasis = "Crystal.Brush.Warning.Emphasis";
            public const string WarningSubtle = "Crystal.Brush.Warning.Subtle";
            public const string WarningForeground = "Crystal.Brush.Warning.Foreground";

            public const string Done = "Crystal.Brush.Done";
            public const string DoneEmphasis = "Crystal.Brush.Done.Emphasis";
            public const string DoneSubtle = "Crystal.Brush.Done.Subtle";
            public const string DoneForeground = "Crystal.Brush.Done.Foreground";

            public const string Border = "Crystal.Brush.Border";
            public const string BorderMuted = "Crystal.Brush.Border.Muted";
            public const string AccentBorder = "Crystal.Brush.Accent.Border";
            public const string Input = "Crystal.Brush.Input";
            public const string Ring = "Crystal.Brush.Ring";
            public const string FocusRing = "Crystal.Brush.FocusRing";
            public const string FocusRingSuccess = "Crystal.Brush.FocusRing.Success";
            public const string FocusRingWarning = "Crystal.Brush.FocusRing.Warning";
            public const string FocusRingDestructive = "Crystal.Brush.FocusRing.Destructive";

            public const string Actionbar = "Crystal.Brush.Actionbar";
            public const string ActionbarBorder = "Crystal.Brush.Actionbar.Border";
            public const string ActionbarForeground = "Crystal.Brush.Actionbar.Foreground";
            public const string ActionbarMutedForeground = "Crystal.Brush.Actionbar.MutedForeground";
            public const string ActionbarHover = "Crystal.Brush.Actionbar.Hover";
            public const string ActionbarPressed = "Crystal.Brush.Actionbar.Pressed";
            public const string ActionbarDestructiveForeground = "Crystal.Brush.Actionbar.Destructive.Foreground";
            public const string ActionbarDestructiveHover = "Crystal.Brush.Actionbar.Destructive.Hover";
            public const string ActionbarDestructivePressed = "Crystal.Brush.Actionbar.Destructive.Pressed";

            public const string Hover = "Crystal.Brush.Hover";
            public const string Selected = "Crystal.Brush.Selected";

            public const string ScrollBarTrack = "Crystal.Brush.ScrollBar.Track";
            public const string ScrollBarThumb = "Crystal.Brush.ScrollBar.Thumb";
            public const string ScrollBarSeparator = "Crystal.Brush.ScrollBar.Separator";

            public const string ToolTip = "Crystal.Brush.ToolTip";
            public const string ToolTipBorder = "Crystal.Brush.ToolTip.Border";
            public const string ToolTipForeground = "Crystal.Brush.ToolTip.Foreground";
            public const string ToolTipMutedForeground = "Crystal.Brush.ToolTip.MutedForeground";
            public const string ToolTipKbd = "Crystal.Brush.ToolTip.Kbd";
            public const string ToolTipKbdBorder = "Crystal.Brush.ToolTip.Kbd.Border";
            public const string ToolTipKbdForeground = "Crystal.Brush.ToolTip.Kbd.Foreground";

            public const string Header = "Crystal.Brush.Header";
            public const string Sidebar = "Crystal.Brush.Sidebar";
            public const string SidebarForeground = "Crystal.Brush.Sidebar.Foreground";
            public const string SidebarPrimary = "Crystal.Brush.Sidebar.Primary";
            public const string SidebarPrimaryForeground = "Crystal.Brush.Sidebar.Primary.Foreground";
            public const string SidebarAccent = "Crystal.Brush.Sidebar.Accent";
            public const string SidebarAccentForeground = "Crystal.Brush.Sidebar.Accent.Foreground";
            public const string SidebarBorder = "Crystal.Brush.Sidebar.Border";
            public const string SidebarRing = "Crystal.Brush.Sidebar.Ring";

            public const string BorderPrimary = "Crystal.Brush.Border.Primary";

            public const string Chart1 = "Crystal.Brush.Chart.1";
            public const string Chart2 = "Crystal.Brush.Chart.2";
            public const string Chart3 = "Crystal.Brush.Chart.3";
            public const string Chart4 = "Crystal.Brush.Chart.4";
            public const string Chart5 = "Crystal.Brush.Chart.5";

            public const string Skeleton = "Crystal.Brush.Skeleton";
        }

        /// <summary>
        /// Прямые ключи SolidColorBrush для всех оттенков палитры (адаптируются под Light/Dark).
        /// Формат ключа: Crystal.Brush.Palette.{Scale}.{Shade}
        /// </summary>
        public static class PaletteBrushes
        {
            public const string White = "Crystal.Brush.Palette.White";
            public const string Black = "Crystal.Brush.Palette.Black";

            public static string Get(CrystalPaletteColor color, int shade)
            {
                ValidateShade(color, shade);
                return $"Crystal.Brush.Palette.{color}.{shade}";
            }

            public static string GetDisplay(CrystalDisplayPaletteColor color, int shade)
            {
                if (shade is < 0 or > 9)
                    throw new ArgumentOutOfRangeException(nameof(shade), shade, "Для Display-палитры допустимы оттенки 0..9.");

                return $"Crystal.Brush.Palette.Display.{color}.{shade}";
            }

            // Neutral (0..13)
            public const string Neutral0 = "Crystal.Brush.Palette.Neutral.0";

            public const string Neutral1 = "Crystal.Brush.Palette.Neutral.1";
            public const string Neutral2 = "Crystal.Brush.Palette.Neutral.2";
            public const string Neutral3 = "Crystal.Brush.Palette.Neutral.3";
            public const string Neutral4 = "Crystal.Brush.Palette.Neutral.4";
            public const string Neutral5 = "Crystal.Brush.Palette.Neutral.5";
            public const string Neutral6 = "Crystal.Brush.Palette.Neutral.6";
            public const string Neutral7 = "Crystal.Brush.Palette.Neutral.7";
            public const string Neutral8 = "Crystal.Brush.Palette.Neutral.8";
            public const string Neutral9 = "Crystal.Brush.Palette.Neutral.9";
            public const string Neutral10 = "Crystal.Brush.Palette.Neutral.10";
            public const string Neutral11 = "Crystal.Brush.Palette.Neutral.11";
            public const string Neutral12 = "Crystal.Brush.Palette.Neutral.12";
            public const string Neutral13 = "Crystal.Brush.Palette.Neutral.13";

            // Blue (0..9)
            public const string Blue0 = "Crystal.Brush.Palette.Blue.0";

            public const string Blue1 = "Crystal.Brush.Palette.Blue.1";
            public const string Blue2 = "Crystal.Brush.Palette.Blue.2";
            public const string Blue3 = "Crystal.Brush.Palette.Blue.3";
            public const string Blue4 = "Crystal.Brush.Palette.Blue.4";
            public const string Blue5 = "Crystal.Brush.Palette.Blue.5";
            public const string Blue6 = "Crystal.Brush.Palette.Blue.6";
            public const string Blue7 = "Crystal.Brush.Palette.Blue.7";
            public const string Blue8 = "Crystal.Brush.Palette.Blue.8";
            public const string Blue9 = "Crystal.Brush.Palette.Blue.9";

            // Green (0..9)
            public const string Green0 = "Crystal.Brush.Palette.Green.0";

            public const string Green1 = "Crystal.Brush.Palette.Green.1";
            public const string Green2 = "Crystal.Brush.Palette.Green.2";
            public const string Green3 = "Crystal.Brush.Palette.Green.3";
            public const string Green4 = "Crystal.Brush.Palette.Green.4";
            public const string Green5 = "Crystal.Brush.Palette.Green.5";
            public const string Green6 = "Crystal.Brush.Palette.Green.6";
            public const string Green7 = "Crystal.Brush.Palette.Green.7";
            public const string Green8 = "Crystal.Brush.Palette.Green.8";
            public const string Green9 = "Crystal.Brush.Palette.Green.9";

            // Yellow (0..9)
            public const string Yellow0 = "Crystal.Brush.Palette.Yellow.0";

            public const string Yellow1 = "Crystal.Brush.Palette.Yellow.1";
            public const string Yellow2 = "Crystal.Brush.Palette.Yellow.2";
            public const string Yellow3 = "Crystal.Brush.Palette.Yellow.3";
            public const string Yellow4 = "Crystal.Brush.Palette.Yellow.4";
            public const string Yellow5 = "Crystal.Brush.Palette.Yellow.5";
            public const string Yellow6 = "Crystal.Brush.Palette.Yellow.6";
            public const string Yellow7 = "Crystal.Brush.Palette.Yellow.7";
            public const string Yellow8 = "Crystal.Brush.Palette.Yellow.8";
            public const string Yellow9 = "Crystal.Brush.Palette.Yellow.9";

            // Orange (0..9)
            public const string Orange0 = "Crystal.Brush.Palette.Orange.0";

            public const string Orange1 = "Crystal.Brush.Palette.Orange.1";
            public const string Orange2 = "Crystal.Brush.Palette.Orange.2";
            public const string Orange3 = "Crystal.Brush.Palette.Orange.3";
            public const string Orange4 = "Crystal.Brush.Palette.Orange.4";
            public const string Orange5 = "Crystal.Brush.Palette.Orange.5";
            public const string Orange6 = "Crystal.Brush.Palette.Orange.6";
            public const string Orange7 = "Crystal.Brush.Palette.Orange.7";
            public const string Orange8 = "Crystal.Brush.Palette.Orange.8";
            public const string Orange9 = "Crystal.Brush.Palette.Orange.9";

            // Red (0..9)
            public const string Red0 = "Crystal.Brush.Palette.Red.0";

            public const string Red1 = "Crystal.Brush.Palette.Red.1";
            public const string Red2 = "Crystal.Brush.Palette.Red.2";
            public const string Red3 = "Crystal.Brush.Palette.Red.3";
            public const string Red4 = "Crystal.Brush.Palette.Red.4";
            public const string Red5 = "Crystal.Brush.Palette.Red.5";
            public const string Red6 = "Crystal.Brush.Palette.Red.6";
            public const string Red7 = "Crystal.Brush.Palette.Red.7";
            public const string Red8 = "Crystal.Brush.Palette.Red.8";
            public const string Red9 = "Crystal.Brush.Palette.Red.9";

            // Purple (0..9)
            public const string Purple0 = "Crystal.Brush.Palette.Purple.0";

            public const string Purple1 = "Crystal.Brush.Palette.Purple.1";
            public const string Purple2 = "Crystal.Brush.Palette.Purple.2";
            public const string Purple3 = "Crystal.Brush.Palette.Purple.3";
            public const string Purple4 = "Crystal.Brush.Palette.Purple.4";
            public const string Purple5 = "Crystal.Brush.Palette.Purple.5";
            public const string Purple6 = "Crystal.Brush.Palette.Purple.6";
            public const string Purple7 = "Crystal.Brush.Palette.Purple.7";
            public const string Purple8 = "Crystal.Brush.Palette.Purple.8";
            public const string Purple9 = "Crystal.Brush.Palette.Purple.9";

            // Pink (0..9)
            public const string Pink0 = "Crystal.Brush.Palette.Pink.0";

            public const string Pink1 = "Crystal.Brush.Palette.Pink.1";
            public const string Pink2 = "Crystal.Brush.Palette.Pink.2";
            public const string Pink3 = "Crystal.Brush.Palette.Pink.3";
            public const string Pink4 = "Crystal.Brush.Palette.Pink.4";
            public const string Pink5 = "Crystal.Brush.Palette.Pink.5";
            public const string Pink6 = "Crystal.Brush.Palette.Pink.6";
            public const string Pink7 = "Crystal.Brush.Palette.Pink.7";
            public const string Pink8 = "Crystal.Brush.Palette.Pink.8";
            public const string Pink9 = "Crystal.Brush.Palette.Pink.9";

            // Coral (0..9)
            public const string Coral0 = "Crystal.Brush.Palette.Coral.0";

            public const string Coral1 = "Crystal.Brush.Palette.Coral.1";
            public const string Coral2 = "Crystal.Brush.Palette.Coral.2";
            public const string Coral3 = "Crystal.Brush.Palette.Coral.3";
            public const string Coral4 = "Crystal.Brush.Palette.Coral.4";
            public const string Coral5 = "Crystal.Brush.Palette.Coral.5";
            public const string Coral6 = "Crystal.Brush.Palette.Coral.6";
            public const string Coral7 = "Crystal.Brush.Palette.Coral.7";
            public const string Coral8 = "Crystal.Brush.Palette.Coral.8";
            public const string Coral9 = "Crystal.Brush.Palette.Coral.9";
        }

        /// <summary>
        /// Прямые ключи структуры Color из Palette.Light.xaml / Palette.Dark.xaml.
        /// Формат ключа: Crystal.Palette.{Scale}.{Shade}
        /// </summary>
        public static class Palette
        {
            public const string White = "Crystal.Palette.White";
            public const string Black = "Crystal.Palette.Black";

            public static string Get(CrystalPaletteColor color, int shade)
            {
                ValidateShade(color, shade);
                return $"Crystal.Palette.{color}.{shade}";
            }

            public static string GetDisplay(CrystalDisplayPaletteColor color, int shade)
            {
                if (shade is < 0 or > 9)
                    throw new ArgumentOutOfRangeException(nameof(shade), shade, "Для Display-палитры допустимы оттенки 0..9.");

                return $"Crystal.Palette.Display.{color}.{shade}";
            }
        }

        private static void ValidateShade(CrystalPaletteColor color, int shade)
        {
            var max = color == CrystalPaletteColor.Neutral ? 13 : 9;
            if (shade < 0 || shade > max)
                throw new ArgumentOutOfRangeException(nameof(shade), shade, $"Для палитры {color} допустимы оттенки 0..{max}.");
        }

        public static class Radius
        {
            public const string Base = "Crystal.Radius.Base";

            public const string Sm = "Crystal.Radius.Sm";
            public const string Md = "Crystal.Radius.Md";
            public const string Lg = "Crystal.Radius.Lg";
            public const string Xl = "Crystal.Radius.Xl";
            public const string Xl2 = "Crystal.Radius.2Xl";
            public const string Xl3 = "Crystal.Radius.3Xl";
            public const string Xl4 = "Crystal.Radius.4Xl";

            // Числовые (double) значения шкалы для свойств типа UniformCornerRadius
            public const string SmValue = "Crystal.Radius.Sm.Value";

            public const string MdValue = "Crystal.Radius.Md.Value";
            public const string LgValue = "Crystal.Radius.Lg.Value";
            public const string XlValue = "Crystal.Radius.Xl.Value";
            public const string Xl2Value = "Crystal.Radius.2Xl.Value";
            public const string Xl3Value = "Crystal.Radius.3Xl.Value";
            public const string Xl4Value = "Crystal.Radius.4Xl.Value";

            public const string Control = "Crystal.Radius.Control";
            public const string ControlValue = "Crystal.Radius.Control.Value";
            public const string Card = "Crystal.Radius.Card";
            public const string CardValue = "Crystal.Radius.Card.Value";
            public const string Window = "Crystal.Radius.Window";
            public const string WindowValue = "Crystal.Radius.Window.Value";

            public const string Button = "Crystal.Radius.Button";
            public const string ButtonXs = "Crystal.Radius.Button.Xs";
            public const string ButtonSm = "Crystal.Radius.Button.Sm";
            public const string ButtonRing = "Crystal.Radius.Button.Ring";
            public const string ButtonRingCompact = "Crystal.Radius.Button.Ring.Compact";

            public const string ToolTip = "Crystal.Radius.ToolTip";
            public const string ToolTipRich = "Crystal.Radius.ToolTip.Rich";
            public const string Kbd = "Crystal.Radius.Kbd";

            public const string TagSm = "Crystal.Radius.Tag.Sm";
            public const string Tag = "Crystal.Radius.Tag";
            public const string TagRing = "Crystal.Radius.Tag.Ring";

            public const string Popover = "Crystal.Radius.Popover";
            public const string PopoverValue = "Crystal.Radius.Popover.Value";
            public const string MenuItem = "Crystal.Radius.MenuItem";
            public const string Actionbar = "Crystal.Radius.Actionbar";
            public const string ActionbarValue = "Crystal.Radius.Actionbar.Value";
        }

        public static class Fonts
        {
            public const string FamilySans = "Crystal.FontFamily.Sans";
            public const string FamilyHeading = "Crystal.FontFamily.Heading";
            public const string FamilyMono = "Crystal.FontFamily.Mono";
            public const string FamilyBrand = "Crystal.FontFamily.Brand";
            public const string SizeCaption = "Crystal.FontSize.Caption";
            public const string SizeBody = "Crystal.FontSize.Body";
            public const string SizeTitle = "Crystal.FontSize.Title";
            public const string SizeHeading = "Crystal.FontSize.Heading";
            public const string SizeButton = "Crystal.FontSize.Button";
            public const string SizeButtonSm = "Crystal.FontSize.Button.Sm";
            public const string SizeButtonXs = "Crystal.FontSize.Button.Xs";
            public const string WeightHeading = "Crystal.FontWeight.Heading";
            public const string SizeKbd = "Crystal.FontSize.Kbd";
            public const string SizeBadge = "Crystal.FontSize.Badge";
        }

        public static class Spacing
        {
            public const string Xs = "Crystal.Spacing.Xs";
            public const string Sm = "Crystal.Spacing.Sm";
            public const string Md = "Crystal.Spacing.Md";
            public const string Lg = "Crystal.Spacing.Lg";
            public const string Xl = "Crystal.Spacing.Xl";
            public const string Xxl = "Crystal.Spacing.Xxl";
        }

        public static class Paddings
        {
            public const string Control = "Crystal.Padding.Control";
            public const string Card = "Crystal.Padding.Card";
            public const string CardHeader = "Crystal.Padding.Card.Header";
            public const string CardFooter = "Crystal.Padding.Card.Footer";
            public const string Button = "Crystal.Padding.Button";
            public const string ButtonXs = "Crystal.Padding.Button.Xs";
            public const string Kbd = "Crystal.Padding.Kbd";
            public const string TagSm = "Crystal.Padding.Tag.Sm";
            public const string Tag = "Crystal.Padding.Tag";
            public const string TagLg = "Crystal.Padding.Tag.Lg";
            public const string Badge = "Crystal.Padding.Badge";
            public const string PopoverMenu = "Crystal.Padding.Popover.Menu";
            public const string Menu = "Crystal.Padding.Menu";
            public const string MenuItem = "Crystal.Padding.MenuItem";
            public const string MenuItemTopLevel = "Crystal.Padding.MenuItem.TopLevel";
            public const string MenuLabel = "Crystal.Padding.Menu.Label";
            public const string MenuSeparatorMargin = "Crystal.Margin.Menu.Separator";
        }

        public static class Sizes
        {
            public const string ControlHeightXs = "Crystal.ControlHeight.Xs";
            public const string ControlHeightSm = "Crystal.ControlHeight.Sm";
            public const string ControlHeightMd = "Crystal.ControlHeight.Md";
            public const string ControlHeightLg = "Crystal.ControlHeight.Lg";

            public const string IconSize = "Crystal.Icon.Size";
            public const string IconSizeSm = "Crystal.Icon.Size.Sm";
            public const string IconSizeXs = "Crystal.Icon.Size.Xs";

            public const string ToolTipMaxWidth = "Crystal.ToolTip.MaxWidth";
            public const string ToolTipMaxWidthRich = "Crystal.ToolTip.MaxWidth.Rich";

            public const string TagHeightSm = "Crystal.Tag.Height.Sm";

            public const string BadgeMinHeight = "Crystal.Badge.MinHeight";
            public const string BadgeDotSize = "Crystal.Badge.DotSize";

            public const string MenuPopupMinWidth = "Crystal.Menu.Popup.MinWidth";
            public const string MenuPopupMaxHeight = "Crystal.Menu.Popup.MaxHeight";
        }

        public static class Strokes
        {
            public const string BorderThickness = "Crystal.BorderThickness";
            public const string FocusRingThickness = "Crystal.FocusRing.Thickness";
            public const string IconStrokeThickness = "Crystal.Icon.StrokeThickness";
            public const string BadgeCutoutThickness = "Crystal.Badge.CutoutThickness";
        }

        public static class Opacity
        {
            public const string Disabled = "Crystal.Opacity.Disabled";
        }

        public static class Shadows
        {
            public const string Color = "Crystal.Shadow.Color";
            public const string Sm = "Crystal.Shadow.Sm";
            public const string Md = "Crystal.Shadow.Md";
            public const string Lg = "Crystal.Shadow.Lg";
            public const string Xl = "Crystal.Shadow.Xl";
        }

        public static class Motion
        {
            public const string Fast = "Crystal.Motion.Fast";
            public const string Normal = "Crystal.Motion.Normal";
            public const string ProgressIndeterminate = "Crystal.Motion.ProgressIndeterminate";
            public const string Shimmer = "Crystal.Motion.Shimmer";
            public const string Slow = "Crystal.Motion.Slow";
        }

        public static class ToolTipTimings
        {
            public const string InitialShowDelay = "Crystal.ToolTip.InitialShowDelay";
            public const string BetweenShowDelay = "Crystal.ToolTip.BetweenShowDelay";
            public const string ShowDuration = "Crystal.ToolTip.ShowDuration";
        }
    }
}