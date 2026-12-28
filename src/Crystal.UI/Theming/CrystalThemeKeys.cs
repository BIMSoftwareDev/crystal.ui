namespace Crystal.UI.Theming
{
    /// <summary>Palette colours a theme can use as its accent hue.</summary>
    public enum CrystalPaletteColor
    {
        /// <summary>Neutral palette colour, the default accent hue.</summary>
        Neutral,
        /// <summary>Blue palette colour.</summary>
        Blue,
        /// <summary>Green palette colour.</summary>
        Green,
        /// <summary>Yellow palette colour.</summary>
        Yellow,
        /// <summary>Orange palette colour.</summary>
        Orange,
        /// <summary>Red palette colour.</summary>
        Red,
        /// <summary>Purple palette colour.</summary>
        Purple,
        /// <summary>Pink palette colour.</summary>
        Pink,
        /// <summary>Coral palette colour.</summary>
        Coral
    }

    /// <summary>Colours of the display palette shown in the theme editor.</summary>
    public enum CrystalDisplayPaletteColor
    {
        /// <summary>Gray palette colour.</summary>
        Gray,
        /// <summary>Auburn palette colour.</summary>
        Auburn,
        /// <summary>Brown palette colour.</summary>
        Brown,
        /// <summary>Orange palette colour.</summary>
        Orange,
        /// <summary>Lemon palette colour.</summary>
        Lemon,
        /// <summary>Yellow palette colour.</summary>
        Yellow,
        /// <summary>Olive palette colour.</summary>
        Olive,
        /// <summary>Lime palette colour.</summary>
        Lime,
        /// <summary>Green palette colour.</summary>
        Green,
        /// <summary>Pine palette colour.</summary>
        Pine,
        /// <summary>Teal palette colour.</summary>
        Teal,
        /// <summary>Cyan palette colour.</summary>
        Cyan,
        /// <summary>Blue palette colour.</summary>
        Blue,
        /// <summary>Indigo palette colour.</summary>
        Indigo,
        /// <summary>Purple palette colour.</summary>
        Purple,
        /// <summary>Plum palette colour.</summary>
        Plum,
        /// <summary>Pink palette colour.</summary>
        Pink,
        /// <summary>Red palette colour.</summary>
        Red,
        /// <summary>Coral palette colour.</summary>
        Coral
    }

    /// <summary>Names of the theme resource keys the library resolves brushes,
    /// <para>Classification of the nested key classes (where each class keys are
    /// defined; per-class const counts are pinned by ThemeTokenParityTests):</para>
    /// <list type="bullet">
    /// <item><c>Brushes</c> (212) and <c>Shadows</c> (5): defined in the Light, Dark
    /// and High Contrast scheme dictionaries.</item>
    /// <item><c>PaletteBrushes</c> (101): 11 keys live in the schemes; the remaining 90 are generated
    /// at runtime by <c>Get</c>/<c>GetDisplay</c> for the selected accent palette.</item>
    /// <item><c>Palette</c> (2): defined in Palette.Light.xaml / Palette.Dark.xaml.</item>
    /// <item><c>Radius</c> (39): built at runtime from the radius scale; no XAML
    /// <c>x:Key</c> exists for these keys.</item>
    /// <item><c>Fonts</c> (30), <c>Spacing</c> (6), <c>Margins</c> (6) plus its nested
    /// <c>Left</c> (8), <c>Top</c> (7), <c>Right</c> (7) and <c>Bottom</c> (7)
    /// (29 nested keys, which reconcile the table to the pinned total of 517), <c>Paddings</c> (28),
    /// <c>Sizes</c> (24), <c>Windows</c> (3), <c>Strokes</c> (10),
    /// <c>FocusVisual</c> (2), <c>Opacity</c> (1), <c>Motion</c> (11),
    /// <c>Easings</c> (5) and <c>ToolTipTimings</c> (3): defined in
    /// Themes/Tokens/Metrics.xaml.</item>
    /// </list>
    /// <para>All classes are consumer-facing token keys. The 29 obsolete alias consts
    /// (removal in 2.0) intentionally duplicate their replacements values; spacing and
    /// demo-showcase scale steps are classified in the Metrics.xaml comment block.</para>
    /// metrics and timings with. Every key is a string constant grouped by kind.</summary>
    public static class CrystalThemeKeys
    {
        /// <summary>Theme keys of the semantic brushes of the design system.</summary>
        public static class Brushes
        {
            /// <summary>Theme key of the <c>Crystal.Brush.Background</c> brush.</summary>
            public const string Background = "Crystal.Brush.Background";
            /// <summary>Theme key of the <c>Crystal.Brush.Background.Inset</c> brush.</summary>
            public const string BackgroundInset = "Crystal.Brush.Background.Inset";
            /// <summary>Theme key of the <c>Crystal.Brush.Foreground</c> brush.</summary>
            public const string Foreground = "Crystal.Brush.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Card</c> brush.</summary>
            public const string Card = "Crystal.Brush.Card";
            /// <summary>Theme key of the <c>Crystal.Brush.Card.Foreground</c> brush.</summary>
            public const string CardForeground = "Crystal.Brush.Card.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Popover</c> brush.</summary>
            public const string Popover = "Crystal.Brush.Popover";
            /// <summary>Theme key of the <c>Crystal.Brush.Popover.Foreground</c> brush.</summary>
            public const string PopoverForeground = "Crystal.Brush.Popover.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Overlay</c> brush.</summary>
            public const string Overlay = "Crystal.Brush.Overlay";

            /// <summary>Theme key of the <c>Crystal.Brush.Primary</c> brush.</summary>
            public const string Primary = "Crystal.Brush.Primary";
            /// <summary>Theme key of the <c>Crystal.Brush.Primary.Hover</c> brush.</summary>
            public const string PrimaryHover = "Crystal.Brush.Primary.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Primary.Pressed</c> brush.</summary>
            public const string PrimaryPressed = "Crystal.Brush.Primary.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Primary.Foreground</c> brush.</summary>
            public const string PrimaryForeground = "Crystal.Brush.Primary.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Secondary</c> brush.</summary>
            public const string Secondary = "Crystal.Brush.Secondary";
            /// <summary>Theme key of the <c>Crystal.Brush.Secondary.Hover</c> brush.</summary>
            public const string SecondaryHover = "Crystal.Brush.Secondary.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Secondary.Pressed</c> brush.</summary>
            public const string SecondaryPressed = "Crystal.Brush.Secondary.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Secondary.Selected</c> brush.</summary>
            public const string SecondarySelected = "Crystal.Brush.Secondary.Selected";
            /// <summary>Theme key of the <c>Crystal.Brush.Secondary.Foreground</c> brush.</summary>
            public const string SecondaryForeground = "Crystal.Brush.Secondary.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Muted</c> brush.</summary>
            public const string Muted = "Crystal.Brush.Muted";
            /// <summary>Theme key of the <c>Crystal.Brush.Muted.Foreground</c> brush.</summary>
            public const string MutedForeground = "Crystal.Brush.Muted.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Pale.Foreground</c> brush.</summary>
            public const string PaleForeground = "Crystal.Brush.Pale.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Accent</c> brush.</summary>
            public const string Accent = "Crystal.Brush.Accent";
            /// <summary>Theme key of the <c>Crystal.Brush.Accent.Foreground</c> brush.</summary>
            public const string AccentForeground = "Crystal.Brush.Accent.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Destructive</c> brush.</summary>
            public const string Destructive = "Crystal.Brush.Destructive";
            /// <summary>Theme key of the <c>Crystal.Brush.Destructive.Hover</c> brush.</summary>
            public const string DestructiveHover = "Crystal.Brush.Destructive.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Destructive.Pressed</c> brush.</summary>
            public const string DestructivePressed = "Crystal.Brush.Destructive.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Destructive.Subtle</c> brush.</summary>
            public const string DestructiveSubtle = "Crystal.Brush.Destructive.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Destructive.Foreground</c> brush.</summary>
            public const string DestructiveForeground = "Crystal.Brush.Destructive.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Destructive.Text</c> brush.</summary>
            public const string DestructiveText = "Crystal.Brush.Destructive.Text";

            /// <summary>Theme key of the <c>Crystal.Brush.Success</c> brush.</summary>
            public const string Success = "Crystal.Brush.Success";
            /// <summary>Theme key of the <c>Crystal.Brush.Success.Hover</c> brush.</summary>
            public const string SuccessHover = "Crystal.Brush.Success.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Success.Pressed</c> brush.</summary>
            public const string SuccessPressed = "Crystal.Brush.Success.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Success.Emphasis</c> brush.</summary>
            public const string SuccessEmphasis = "Crystal.Brush.Success.Emphasis";
            /// <summary>Theme key of the <c>Crystal.Brush.Success.Emphasis.Border</c> brush.</summary>
            public const string SuccessEmphasisBorder = "Crystal.Brush.Success.Emphasis.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Success.Subtle</c> brush.</summary>
            public const string SuccessSubtle = "Crystal.Brush.Success.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Success.Foreground</c> brush.</summary>
            public const string SuccessForeground = "Crystal.Brush.Success.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Warning</c> brush.</summary>
            public const string Warning = "Crystal.Brush.Warning";
            /// <summary>Theme key of the <c>Crystal.Brush.Warning.Emphasis</c> brush.</summary>
            public const string WarningEmphasis = "Crystal.Brush.Warning.Emphasis";
            /// <summary>Theme key of the <c>Crystal.Brush.Warning.Subtle</c> brush.</summary>
            public const string WarningSubtle = "Crystal.Brush.Warning.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Warning.Foreground</c> brush.</summary>
            public const string WarningForeground = "Crystal.Brush.Warning.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Done</c> brush.</summary>
            public const string Done = "Crystal.Brush.Done";
            /// <summary>Theme key of the <c>Crystal.Brush.Done.Emphasis</c> brush.</summary>
            public const string DoneEmphasis = "Crystal.Brush.Done.Emphasis";
            /// <summary>Theme key of the <c>Crystal.Brush.Done.Subtle</c> brush.</summary>
            public const string DoneSubtle = "Crystal.Brush.Done.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Done.Foreground</c> brush.</summary>
            public const string DoneForeground = "Crystal.Brush.Done.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Border</c> brush.</summary>
            public const string Border = "Crystal.Brush.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Border.Muted</c> brush.</summary>
            public const string BorderMuted = "Crystal.Brush.Border.Muted";
            /// <summary>Theme key of the <c>Crystal.Brush.Accent.Border</c> brush.</summary>
            public const string AccentBorder = "Crystal.Brush.Accent.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Input</c> brush.</summary>
            public const string Input = "Crystal.Brush.Input";
            /// <summary>Theme key of the <c>Crystal.Brush.Ring</c> brush.</summary>
            public const string Ring = "Crystal.Brush.Ring";
            /// <summary>Theme key of the <c>Crystal.Brush.FocusRing</c> brush.</summary>
            public const string FocusRing = "Crystal.Brush.FocusRing";
            /// <summary>Theme key of the <c>Crystal.Brush.FocusRing.Success</c> brush.</summary>
            public const string FocusRingSuccess = "Crystal.Brush.FocusRing.Success";
            /// <summary>Theme key of the <c>Crystal.Brush.FocusRing.Warning</c> brush.</summary>
            public const string FocusRingWarning = "Crystal.Brush.FocusRing.Warning";
            /// <summary>Theme key of the <c>Crystal.Brush.FocusRing.Destructive</c> brush.</summary>
            public const string FocusRingDestructive = "Crystal.Brush.FocusRing.Destructive";

            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar</c> brush.</summary>
            public const string Actionbar = "Crystal.Brush.Actionbar";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Border</c> brush.</summary>
            public const string ActionbarBorder = "Crystal.Brush.Actionbar.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Foreground</c> brush.</summary>
            public const string ActionbarForeground = "Crystal.Brush.Actionbar.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.MutedForeground</c> brush.</summary>
            public const string ActionbarMutedForeground = "Crystal.Brush.Actionbar.MutedForeground";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Hover</c> brush.</summary>
            public const string ActionbarHover = "Crystal.Brush.Actionbar.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Pressed</c> brush.</summary>
            public const string ActionbarPressed = "Crystal.Brush.Actionbar.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Destructive.Foreground</c> brush.</summary>
            public const string ActionbarDestructiveForeground = "Crystal.Brush.Actionbar.Destructive.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Destructive.Hover</c> brush.</summary>
            public const string ActionbarDestructiveHover = "Crystal.Brush.Actionbar.Destructive.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Actionbar.Destructive.Pressed</c> brush.</summary>
            public const string ActionbarDestructivePressed = "Crystal.Brush.Actionbar.Destructive.Pressed";

            /// <summary>Theme key of the <c>Crystal.Brush.Hover</c> brush.</summary>
            public const string Hover = "Crystal.Brush.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Selected</c> brush.</summary>
            public const string Selected = "Crystal.Brush.Selected";

            /// <summary>Theme key of the <c>Crystal.Brush.Tab.Indicator</c> brush.</summary>
            public const string TabIndicator = "Crystal.Brush.Tab.Indicator";

            /// <summary>Theme key of the <c>Crystal.Brush.State.Foreground</c> brush — the text drawn on a hover, pressed or selected state fill.</summary>
            public const string StateForeground = "Crystal.Brush.State.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.ScrollBar.Track</c> brush.</summary>
            public const string ScrollBarTrack = "Crystal.Brush.ScrollBar.Track";
            /// <summary>Theme key of the <c>Crystal.Brush.ScrollBar.Thumb</c> brush.</summary>
            public const string ScrollBarThumb = "Crystal.Brush.ScrollBar.Thumb";
            /// <summary>Theme key of the <c>Crystal.Brush.ScrollBar.Separator</c> brush.</summary>
            public const string ScrollBarSeparator = "Crystal.Brush.ScrollBar.Separator";

            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip</c> brush.</summary>
            public const string ToolTip = "Crystal.Brush.ToolTip";
            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip.Border</c> brush.</summary>
            public const string ToolTipBorder = "Crystal.Brush.ToolTip.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip.Foreground</c> brush.</summary>
            public const string ToolTipForeground = "Crystal.Brush.ToolTip.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip.MutedForeground</c> brush.</summary>
            public const string ToolTipMutedForeground = "Crystal.Brush.ToolTip.MutedForeground";
            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip.Kbd</c> brush.</summary>
            public const string ToolTipKbd = "Crystal.Brush.ToolTip.Kbd";
            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip.Kbd.Border</c> brush.</summary>
            public const string ToolTipKbdBorder = "Crystal.Brush.ToolTip.Kbd.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.ToolTip.Kbd.Foreground</c> brush.</summary>
            public const string ToolTipKbdForeground = "Crystal.Brush.ToolTip.Kbd.Foreground";

            /// <summary>Theme key of the <c>Crystal.Brush.Header</c> brush.</summary>
            public const string Header = "Crystal.Brush.Header";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar</c> brush.</summary>
            public const string Sidebar = "Crystal.Brush.Sidebar";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Foreground</c> brush.</summary>
            public const string SidebarForeground = "Crystal.Brush.Sidebar.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Primary</c> brush.</summary>
            public const string SidebarPrimary = "Crystal.Brush.Sidebar.Primary";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Primary.Foreground</c> brush.</summary>
            public const string SidebarPrimaryForeground = "Crystal.Brush.Sidebar.Primary.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Accent</c> brush.</summary>
            public const string SidebarAccent = "Crystal.Brush.Sidebar.Accent";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Accent.Foreground</c> brush.</summary>
            public const string SidebarAccentForeground = "Crystal.Brush.Sidebar.Accent.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Border</c> brush.</summary>
            public const string SidebarBorder = "Crystal.Brush.Sidebar.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Sidebar.Ring</c> brush.</summary>
            public const string SidebarRing = "Crystal.Brush.Sidebar.Ring";

            /// <summary>Theme key of the <c>Crystal.Brush.Border.Primary</c> brush.</summary>
            public const string BorderPrimary = "Crystal.Brush.Border.Primary";

            /// <summary>Theme key of the <c>Crystal.Brush.Chart.1</c> brush.</summary>
            public const string Chart1 = "Crystal.Brush.Chart.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Chart.2</c> brush.</summary>
            public const string Chart2 = "Crystal.Brush.Chart.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Chart.3</c> brush.</summary>
            public const string Chart3 = "Crystal.Brush.Chart.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Chart.4</c> brush.</summary>
            public const string Chart4 = "Crystal.Brush.Chart.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Chart.5</c> brush.</summary>
            public const string Chart5 = "Crystal.Brush.Chart.5";

            /// <summary>Theme key of the <c>Crystal.Brush.Skeleton</c> brush.</summary>
            public const string Skeleton = "Crystal.Brush.Skeleton";

            /// <summary>Theme key of the <c>Crystal.Brush.Banner</c> brush.</summary>
            public const string Banner = "Crystal.Brush.Banner";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Border</c> brush.</summary>
            public const string BannerBorder = "Crystal.Brush.Banner.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Close.Filled.Hover</c> brush.</summary>
            public const string BannerCloseFilledHover = "Crystal.Brush.Banner.Close.Filled.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Close.Filled.Pressed</c> brush.</summary>
            public const string BannerCloseFilledPressed = "Crystal.Brush.Banner.Close.Filled.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Close.Hover</c> brush.</summary>
            public const string BannerCloseHover = "Crystal.Brush.Banner.Close.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Close.Pressed</c> brush.</summary>
            public const string BannerClosePressed = "Crystal.Brush.Banner.Close.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Description</c> brush.</summary>
            public const string BannerDescription = "Crystal.Brush.Banner.Description";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Filled</c> brush.</summary>
            public const string BannerDoneFilled = "Crystal.Brush.Banner.Done.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Filled.Border</c> brush.</summary>
            public const string BannerDoneFilledBorder = "Crystal.Brush.Banner.Done.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Filled.Foreground</c> brush.</summary>
            public const string BannerDoneFilledForeground = "Crystal.Brush.Banner.Done.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Icon</c> brush.</summary>
            public const string BannerDoneIcon = "Crystal.Brush.Banner.Done.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Inverted.Icon</c> brush.</summary>
            public const string BannerDoneInvertedIcon = "Crystal.Brush.Banner.Done.Inverted.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Subtle</c> brush.</summary>
            public const string BannerDoneSubtle = "Crystal.Brush.Banner.Done.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Done.Subtle.Border</c> brush.</summary>
            public const string BannerDoneSubtleBorder = "Crystal.Brush.Banner.Done.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Filled</c> brush.</summary>
            public const string BannerErrorFilled = "Crystal.Brush.Banner.Error.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Filled.Border</c> brush.</summary>
            public const string BannerErrorFilledBorder = "Crystal.Brush.Banner.Error.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Filled.Foreground</c> brush.</summary>
            public const string BannerErrorFilledForeground = "Crystal.Brush.Banner.Error.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Icon</c> brush.</summary>
            public const string BannerErrorIcon = "Crystal.Brush.Banner.Error.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Inverted.Icon</c> brush.</summary>
            public const string BannerErrorInvertedIcon = "Crystal.Brush.Banner.Error.Inverted.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Subtle</c> brush.</summary>
            public const string BannerErrorSubtle = "Crystal.Brush.Banner.Error.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Error.Subtle.Border</c> brush.</summary>
            public const string BannerErrorSubtleBorder = "Crystal.Brush.Banner.Error.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Filled</c> brush.</summary>
            public const string BannerFilled = "Crystal.Brush.Banner.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Filled.Border</c> brush.</summary>
            public const string BannerFilledBorder = "Crystal.Brush.Banner.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Filled.Foreground</c> brush.</summary>
            public const string BannerFilledForeground = "Crystal.Brush.Banner.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Foreground</c> brush.</summary>
            public const string BannerForeground = "Crystal.Brush.Banner.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Icon</c> brush.</summary>
            public const string BannerIcon = "Crystal.Brush.Banner.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Filled</c> brush.</summary>
            public const string BannerInfoFilled = "Crystal.Brush.Banner.Info.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Filled.Border</c> brush.</summary>
            public const string BannerInfoFilledBorder = "Crystal.Brush.Banner.Info.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Filled.Foreground</c> brush.</summary>
            public const string BannerInfoFilledForeground = "Crystal.Brush.Banner.Info.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Icon</c> brush.</summary>
            public const string BannerInfoIcon = "Crystal.Brush.Banner.Info.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Inverted.Icon</c> brush.</summary>
            public const string BannerInfoInvertedIcon = "Crystal.Brush.Banner.Info.Inverted.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Subtle</c> brush.</summary>
            public const string BannerInfoSubtle = "Crystal.Brush.Banner.Info.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Info.Subtle.Border</c> brush.</summary>
            public const string BannerInfoSubtleBorder = "Crystal.Brush.Banner.Info.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Inverted.Icon</c> brush.</summary>
            public const string BannerInvertedIcon = "Crystal.Brush.Banner.Inverted.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Outline</c> brush.</summary>
            public const string BannerOutline = "Crystal.Brush.Banner.Outline";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Filled</c> brush.</summary>
            public const string BannerSuccessFilled = "Crystal.Brush.Banner.Success.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Filled.Border</c> brush.</summary>
            public const string BannerSuccessFilledBorder = "Crystal.Brush.Banner.Success.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Filled.Foreground</c> brush.</summary>
            public const string BannerSuccessFilledForeground = "Crystal.Brush.Banner.Success.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Icon</c> brush.</summary>
            public const string BannerSuccessIcon = "Crystal.Brush.Banner.Success.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Inverted.Icon</c> brush.</summary>
            public const string BannerSuccessInvertedIcon = "Crystal.Brush.Banner.Success.Inverted.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Subtle</c> brush.</summary>
            public const string BannerSuccessSubtle = "Crystal.Brush.Banner.Success.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Success.Subtle.Border</c> brush.</summary>
            public const string BannerSuccessSubtleBorder = "Crystal.Brush.Banner.Success.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Filled</c> brush.</summary>
            public const string BannerWarningFilled = "Crystal.Brush.Banner.Warning.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Filled.Border</c> brush.</summary>
            public const string BannerWarningFilledBorder = "Crystal.Brush.Banner.Warning.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Filled.Foreground</c> brush.</summary>
            public const string BannerWarningFilledForeground = "Crystal.Brush.Banner.Warning.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Icon</c> brush.</summary>
            public const string BannerWarningIcon = "Crystal.Brush.Banner.Warning.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Inverted.Icon</c> brush.</summary>
            public const string BannerWarningInvertedIcon = "Crystal.Brush.Banner.Warning.Inverted.Icon";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Subtle</c> brush.</summary>
            public const string BannerWarningSubtle = "Crystal.Brush.Banner.Warning.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Banner.Warning.Subtle.Border</c> brush.</summary>
            public const string BannerWarningSubtleBorder = "Crystal.Brush.Banner.Warning.Subtle.Border";

            /// <summary>Theme key of the <c>Crystal.Brush.Border.Control</c> brush.</summary>
            public const string BorderControl = "Crystal.Brush.Border.Control";
            /// <summary>Theme key of the <c>Crystal.Brush.Link</c> brush.</summary>
            public const string Link = "Crystal.Brush.Link";

            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Dot</c> brush.</summary>
            public const string TagCoralDot = "Crystal.Brush.Tag.Coral.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Filled</c> brush.</summary>
            public const string TagCoralFilled = "Crystal.Brush.Tag.Coral.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Filled.Border</c> brush.</summary>
            public const string TagCoralFilledBorder = "Crystal.Brush.Tag.Coral.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Filled.Foreground</c> brush.</summary>
            public const string TagCoralFilledForeground = "Crystal.Brush.Tag.Coral.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Foreground</c> brush.</summary>
            public const string TagCoralForeground = "Crystal.Brush.Tag.Coral.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Subtle</c> brush.</summary>
            public const string TagCoralSubtle = "Crystal.Brush.Tag.Coral.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Coral.Subtle.Border</c> brush.</summary>
            public const string TagCoralSubtleBorder = "Crystal.Brush.Tag.Coral.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Dot</c> brush.</summary>
            public const string TagDestructiveDot = "Crystal.Brush.Tag.Destructive.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Filled</c> brush.</summary>
            public const string TagDestructiveFilled = "Crystal.Brush.Tag.Destructive.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Filled.Border</c> brush.</summary>
            public const string TagDestructiveFilledBorder = "Crystal.Brush.Tag.Destructive.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Filled.Foreground</c> brush.</summary>
            public const string TagDestructiveFilledForeground = "Crystal.Brush.Tag.Destructive.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Foreground</c> brush.</summary>
            public const string TagDestructiveForeground = "Crystal.Brush.Tag.Destructive.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Subtle</c> brush.</summary>
            public const string TagDestructiveSubtle = "Crystal.Brush.Tag.Destructive.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Destructive.Subtle.Border</c> brush.</summary>
            public const string TagDestructiveSubtleBorder = "Crystal.Brush.Tag.Destructive.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Dot</c> brush.</summary>
            public const string TagDoneDot = "Crystal.Brush.Tag.Done.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Filled</c> brush.</summary>
            public const string TagDoneFilled = "Crystal.Brush.Tag.Done.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Filled.Border</c> brush.</summary>
            public const string TagDoneFilledBorder = "Crystal.Brush.Tag.Done.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Filled.Foreground</c> brush.</summary>
            public const string TagDoneFilledForeground = "Crystal.Brush.Tag.Done.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Foreground</c> brush.</summary>
            public const string TagDoneForeground = "Crystal.Brush.Tag.Done.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Subtle</c> brush.</summary>
            public const string TagDoneSubtle = "Crystal.Brush.Tag.Done.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Done.Subtle.Border</c> brush.</summary>
            public const string TagDoneSubtleBorder = "Crystal.Brush.Tag.Done.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Dot</c> brush.</summary>
            public const string TagDot = "Crystal.Brush.Tag.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Filled</c> brush.</summary>
            public const string TagFilled = "Crystal.Brush.Tag.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Filled.Border</c> brush.</summary>
            public const string TagFilledBorder = "Crystal.Brush.Tag.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Filled.Foreground</c> brush.</summary>
            public const string TagFilledForeground = "Crystal.Brush.Tag.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Filled.Hover</c> brush.</summary>
            public const string TagFilledHover = "Crystal.Brush.Tag.Filled.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Filled.Pressed</c> brush.</summary>
            public const string TagFilledPressed = "Crystal.Brush.Tag.Filled.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Hover</c> brush.</summary>
            public const string TagHover = "Crystal.Brush.Tag.Hover";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Dot</c> brush.</summary>
            public const string TagOrangeDot = "Crystal.Brush.Tag.Orange.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Filled</c> brush.</summary>
            public const string TagOrangeFilled = "Crystal.Brush.Tag.Orange.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Filled.Border</c> brush.</summary>
            public const string TagOrangeFilledBorder = "Crystal.Brush.Tag.Orange.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Filled.Foreground</c> brush.</summary>
            public const string TagOrangeFilledForeground = "Crystal.Brush.Tag.Orange.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Foreground</c> brush.</summary>
            public const string TagOrangeForeground = "Crystal.Brush.Tag.Orange.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Subtle</c> brush.</summary>
            public const string TagOrangeSubtle = "Crystal.Brush.Tag.Orange.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Orange.Subtle.Border</c> brush.</summary>
            public const string TagOrangeSubtleBorder = "Crystal.Brush.Tag.Orange.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Outline</c> brush.</summary>
            public const string TagOutline = "Crystal.Brush.Tag.Outline";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Outline.Border</c> brush.</summary>
            public const string TagOutlineBorder = "Crystal.Brush.Tag.Outline.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Outline.Foreground</c> brush.</summary>
            public const string TagOutlineForeground = "Crystal.Brush.Tag.Outline.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Dot</c> brush.</summary>
            public const string TagPinkDot = "Crystal.Brush.Tag.Pink.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Filled</c> brush.</summary>
            public const string TagPinkFilled = "Crystal.Brush.Tag.Pink.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Filled.Border</c> brush.</summary>
            public const string TagPinkFilledBorder = "Crystal.Brush.Tag.Pink.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Filled.Foreground</c> brush.</summary>
            public const string TagPinkFilledForeground = "Crystal.Brush.Tag.Pink.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Foreground</c> brush.</summary>
            public const string TagPinkForeground = "Crystal.Brush.Tag.Pink.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Subtle</c> brush.</summary>
            public const string TagPinkSubtle = "Crystal.Brush.Tag.Pink.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pink.Subtle.Border</c> brush.</summary>
            public const string TagPinkSubtleBorder = "Crystal.Brush.Tag.Pink.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Pressed</c> brush.</summary>
            public const string TagPressed = "Crystal.Brush.Tag.Pressed";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Dot</c> brush.</summary>
            public const string TagPrimaryDot = "Crystal.Brush.Tag.Primary.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Filled</c> brush.</summary>
            public const string TagPrimaryFilled = "Crystal.Brush.Tag.Primary.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Filled.Border</c> brush.</summary>
            public const string TagPrimaryFilledBorder = "Crystal.Brush.Tag.Primary.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Filled.Foreground</c> brush.</summary>
            public const string TagPrimaryFilledForeground = "Crystal.Brush.Tag.Primary.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Foreground</c> brush.</summary>
            public const string TagPrimaryForeground = "Crystal.Brush.Tag.Primary.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Subtle</c> brush.</summary>
            public const string TagPrimarySubtle = "Crystal.Brush.Tag.Primary.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Primary.Subtle.Border</c> brush.</summary>
            public const string TagPrimarySubtleBorder = "Crystal.Brush.Tag.Primary.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Subtle</c> brush.</summary>
            public const string TagSubtle = "Crystal.Brush.Tag.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Subtle.Border</c> brush.</summary>
            public const string TagSubtleBorder = "Crystal.Brush.Tag.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Subtle.Foreground</c> brush.</summary>
            public const string TagSubtleForeground = "Crystal.Brush.Tag.Subtle.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Dot</c> brush.</summary>
            public const string TagSuccessDot = "Crystal.Brush.Tag.Success.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Filled</c> brush.</summary>
            public const string TagSuccessFilled = "Crystal.Brush.Tag.Success.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Filled.Border</c> brush.</summary>
            public const string TagSuccessFilledBorder = "Crystal.Brush.Tag.Success.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Filled.Foreground</c> brush.</summary>
            public const string TagSuccessFilledForeground = "Crystal.Brush.Tag.Success.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Foreground</c> brush.</summary>
            public const string TagSuccessForeground = "Crystal.Brush.Tag.Success.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Subtle</c> brush.</summary>
            public const string TagSuccessSubtle = "Crystal.Brush.Tag.Success.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Success.Subtle.Border</c> brush.</summary>
            public const string TagSuccessSubtleBorder = "Crystal.Brush.Tag.Success.Subtle.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Dot</c> brush.</summary>
            public const string TagWarningDot = "Crystal.Brush.Tag.Warning.Dot";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Filled</c> brush.</summary>
            public const string TagWarningFilled = "Crystal.Brush.Tag.Warning.Filled";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Filled.Border</c> brush.</summary>
            public const string TagWarningFilledBorder = "Crystal.Brush.Tag.Warning.Filled.Border";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Filled.Foreground</c> brush.</summary>
            public const string TagWarningFilledForeground = "Crystal.Brush.Tag.Warning.Filled.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Foreground</c> brush.</summary>
            public const string TagWarningForeground = "Crystal.Brush.Tag.Warning.Foreground";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Subtle</c> brush.</summary>
            public const string TagWarningSubtle = "Crystal.Brush.Tag.Warning.Subtle";
            /// <summary>Theme key of the <c>Crystal.Brush.Tag.Warning.Subtle.Border</c> brush.</summary>
            public const string TagWarningSubtleBorder = "Crystal.Brush.Tag.Warning.Subtle.Border";
        }

        /// <summary>
        /// Theme keys of the raw palette brushes (white, black and the numbered ramps):
        /// <c>Crystal.Brush.Palette.{Scale}.{Shade}</c>, adapted to the active theme.
        /// </summary>
        public static class PaletteBrushes
        {
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.White</c> white palette brush.</summary>
            public const string White = "Crystal.Brush.Palette.White";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Black</c> black palette brush.</summary>
            public const string Black = "Crystal.Brush.Palette.Black";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Display.Blue.2</c> display palette brush (also built by <see cref="GetDisplay"/>).</summary>
            public const string DisplayBlue2 = "Crystal.Brush.Palette.Display.Blue.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Display.Blue.3</c> display palette brush (also built by <see cref="GetDisplay"/>).</summary>
            public const string DisplayBlue3 = "Crystal.Brush.Palette.Display.Blue.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Display.Blue.4</c> display palette brush (also built by <see cref="GetDisplay"/>).</summary>
            public const string DisplayBlue4 = "Crystal.Brush.Palette.Display.Blue.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Display.Blue.5</c> display palette brush (also built by <see cref="GetDisplay"/>).</summary>
            public const string DisplayBlue5 = "Crystal.Brush.Palette.Display.Blue.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Display.Blue.6</c> display palette brush (also built by <see cref="GetDisplay"/>).</summary>
            public const string DisplayBlue6 = "Crystal.Brush.Palette.Display.Blue.6";

            /// <summary>Builds the brush key of the given palette colour and shade, for example <c>Crystal.Brush.Palette.Blue.5</c>.
            /// Neutral accepts shades 0..13, every other colour 0..9.</summary>
            /// <param name="color">The palette colour whose brush key is built.</param>
            /// <param name="shade">The shade of the colour; Neutral accepts 0..13 and every other colour 0..9.</param>
            public static string Get(CrystalPaletteColor color, int shade)
            {
                ValidateShade(color, shade);
                return $"Crystal.Brush.Palette.{color}.{shade}";
            }

            /// <summary>Builds the brush key of the given display palette colour and shade (0..9),
            /// for example <c>Crystal.Brush.Palette.Display.Teal.4</c>.</summary>
            /// <param name="color">The display palette colour whose brush key is built.</param>
            /// <param name="shade">The shade of the display colour, from 0 to 9.</param>
            public static string GetDisplay(CrystalDisplayPaletteColor color, int shade)
            {
                if (shade is < 0 or > 9)
                    throw new ArgumentOutOfRangeException(nameof(shade), shade, "The Display palette accepts shades 0..9 only.");

                return $"Crystal.Brush.Palette.Display.{color}.{shade}";
            }

            // Neutral (0..13)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.0</c> palette brush, step 0 of the neutral ramp.</summary>
            public const string Neutral0 = "Crystal.Brush.Palette.Neutral.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.1</c> palette brush, step 1 of the neutral ramp.</summary>
            public const string Neutral1 = "Crystal.Brush.Palette.Neutral.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.2</c> palette brush, step 2 of the neutral ramp.</summary>
            public const string Neutral2 = "Crystal.Brush.Palette.Neutral.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.3</c> palette brush, step 3 of the neutral ramp.</summary>
            public const string Neutral3 = "Crystal.Brush.Palette.Neutral.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.4</c> palette brush, step 4 of the neutral ramp.</summary>
            public const string Neutral4 = "Crystal.Brush.Palette.Neutral.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.5</c> palette brush, step 5 of the neutral ramp.</summary>
            public const string Neutral5 = "Crystal.Brush.Palette.Neutral.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.6</c> palette brush, step 6 of the neutral ramp.</summary>
            public const string Neutral6 = "Crystal.Brush.Palette.Neutral.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.7</c> palette brush, step 7 of the neutral ramp.</summary>
            public const string Neutral7 = "Crystal.Brush.Palette.Neutral.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.8</c> palette brush, step 8 of the neutral ramp.</summary>
            public const string Neutral8 = "Crystal.Brush.Palette.Neutral.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.9</c> palette brush, step 9 of the neutral ramp.</summary>
            public const string Neutral9 = "Crystal.Brush.Palette.Neutral.9";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.10</c> palette brush, step 10 of the neutral ramp.</summary>
            public const string Neutral10 = "Crystal.Brush.Palette.Neutral.10";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.11</c> palette brush, step 11 of the neutral ramp.</summary>
            public const string Neutral11 = "Crystal.Brush.Palette.Neutral.11";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.12</c> palette brush, step 12 of the neutral ramp.</summary>
            public const string Neutral12 = "Crystal.Brush.Palette.Neutral.12";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Neutral.13</c> palette brush, step 13 of the neutral ramp.</summary>
            public const string Neutral13 = "Crystal.Brush.Palette.Neutral.13";

            // Blue (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.0</c> palette brush, step 0 of the blue ramp.</summary>
            public const string Blue0 = "Crystal.Brush.Palette.Blue.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.1</c> palette brush, step 1 of the blue ramp.</summary>
            public const string Blue1 = "Crystal.Brush.Palette.Blue.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.2</c> palette brush, step 2 of the blue ramp.</summary>
            public const string Blue2 = "Crystal.Brush.Palette.Blue.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.3</c> palette brush, step 3 of the blue ramp.</summary>
            public const string Blue3 = "Crystal.Brush.Palette.Blue.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.4</c> palette brush, step 4 of the blue ramp.</summary>
            public const string Blue4 = "Crystal.Brush.Palette.Blue.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.5</c> palette brush, step 5 of the blue ramp.</summary>
            public const string Blue5 = "Crystal.Brush.Palette.Blue.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.6</c> palette brush, step 6 of the blue ramp.</summary>
            public const string Blue6 = "Crystal.Brush.Palette.Blue.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.7</c> palette brush, step 7 of the blue ramp.</summary>
            public const string Blue7 = "Crystal.Brush.Palette.Blue.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.8</c> palette brush, step 8 of the blue ramp.</summary>
            public const string Blue8 = "Crystal.Brush.Palette.Blue.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Blue.9</c> palette brush, step 9 of the blue ramp.</summary>
            public const string Blue9 = "Crystal.Brush.Palette.Blue.9";

            // Green (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.0</c> palette brush, step 0 of the green ramp.</summary>
            public const string Green0 = "Crystal.Brush.Palette.Green.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.1</c> palette brush, step 1 of the green ramp.</summary>
            public const string Green1 = "Crystal.Brush.Palette.Green.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.2</c> palette brush, step 2 of the green ramp.</summary>
            public const string Green2 = "Crystal.Brush.Palette.Green.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.3</c> palette brush, step 3 of the green ramp.</summary>
            public const string Green3 = "Crystal.Brush.Palette.Green.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.4</c> palette brush, step 4 of the green ramp.</summary>
            public const string Green4 = "Crystal.Brush.Palette.Green.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.5</c> palette brush, step 5 of the green ramp.</summary>
            public const string Green5 = "Crystal.Brush.Palette.Green.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.6</c> palette brush, step 6 of the green ramp.</summary>
            public const string Green6 = "Crystal.Brush.Palette.Green.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.7</c> palette brush, step 7 of the green ramp.</summary>
            public const string Green7 = "Crystal.Brush.Palette.Green.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.8</c> palette brush, step 8 of the green ramp.</summary>
            public const string Green8 = "Crystal.Brush.Palette.Green.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Green.9</c> palette brush, step 9 of the green ramp.</summary>
            public const string Green9 = "Crystal.Brush.Palette.Green.9";

            // Yellow (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.0</c> palette brush, step 0 of the yellow ramp.</summary>
            public const string Yellow0 = "Crystal.Brush.Palette.Yellow.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.1</c> palette brush, step 1 of the yellow ramp.</summary>
            public const string Yellow1 = "Crystal.Brush.Palette.Yellow.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.2</c> palette brush, step 2 of the yellow ramp.</summary>
            public const string Yellow2 = "Crystal.Brush.Palette.Yellow.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.3</c> palette brush, step 3 of the yellow ramp.</summary>
            public const string Yellow3 = "Crystal.Brush.Palette.Yellow.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.4</c> palette brush, step 4 of the yellow ramp.</summary>
            public const string Yellow4 = "Crystal.Brush.Palette.Yellow.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.5</c> palette brush, step 5 of the yellow ramp.</summary>
            public const string Yellow5 = "Crystal.Brush.Palette.Yellow.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.6</c> palette brush, step 6 of the yellow ramp.</summary>
            public const string Yellow6 = "Crystal.Brush.Palette.Yellow.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.7</c> palette brush, step 7 of the yellow ramp.</summary>
            public const string Yellow7 = "Crystal.Brush.Palette.Yellow.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.8</c> palette brush, step 8 of the yellow ramp.</summary>
            public const string Yellow8 = "Crystal.Brush.Palette.Yellow.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Yellow.9</c> palette brush, step 9 of the yellow ramp.</summary>
            public const string Yellow9 = "Crystal.Brush.Palette.Yellow.9";

            // Orange (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.0</c> palette brush, step 0 of the orange ramp.</summary>
            public const string Orange0 = "Crystal.Brush.Palette.Orange.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.1</c> palette brush, step 1 of the orange ramp.</summary>
            public const string Orange1 = "Crystal.Brush.Palette.Orange.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.2</c> palette brush, step 2 of the orange ramp.</summary>
            public const string Orange2 = "Crystal.Brush.Palette.Orange.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.3</c> palette brush, step 3 of the orange ramp.</summary>
            public const string Orange3 = "Crystal.Brush.Palette.Orange.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.4</c> palette brush, step 4 of the orange ramp.</summary>
            public const string Orange4 = "Crystal.Brush.Palette.Orange.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.5</c> palette brush, step 5 of the orange ramp.</summary>
            public const string Orange5 = "Crystal.Brush.Palette.Orange.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.6</c> palette brush, step 6 of the orange ramp.</summary>
            public const string Orange6 = "Crystal.Brush.Palette.Orange.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.7</c> palette brush, step 7 of the orange ramp.</summary>
            public const string Orange7 = "Crystal.Brush.Palette.Orange.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.8</c> palette brush, step 8 of the orange ramp.</summary>
            public const string Orange8 = "Crystal.Brush.Palette.Orange.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Orange.9</c> palette brush, step 9 of the orange ramp.</summary>
            public const string Orange9 = "Crystal.Brush.Palette.Orange.9";

            // Red (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.0</c> palette brush, step 0 of the red ramp.</summary>
            public const string Red0 = "Crystal.Brush.Palette.Red.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.1</c> palette brush, step 1 of the red ramp.</summary>
            public const string Red1 = "Crystal.Brush.Palette.Red.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.2</c> palette brush, step 2 of the red ramp.</summary>
            public const string Red2 = "Crystal.Brush.Palette.Red.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.3</c> palette brush, step 3 of the red ramp.</summary>
            public const string Red3 = "Crystal.Brush.Palette.Red.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.4</c> palette brush, step 4 of the red ramp.</summary>
            public const string Red4 = "Crystal.Brush.Palette.Red.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.5</c> palette brush, step 5 of the red ramp.</summary>
            public const string Red5 = "Crystal.Brush.Palette.Red.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.6</c> palette brush, step 6 of the red ramp.</summary>
            public const string Red6 = "Crystal.Brush.Palette.Red.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.7</c> palette brush, step 7 of the red ramp.</summary>
            public const string Red7 = "Crystal.Brush.Palette.Red.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.8</c> palette brush, step 8 of the red ramp.</summary>
            public const string Red8 = "Crystal.Brush.Palette.Red.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Red.9</c> palette brush, step 9 of the red ramp.</summary>
            public const string Red9 = "Crystal.Brush.Palette.Red.9";

            // Purple (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.0</c> palette brush, step 0 of the purple ramp.</summary>
            public const string Purple0 = "Crystal.Brush.Palette.Purple.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.1</c> palette brush, step 1 of the purple ramp.</summary>
            public const string Purple1 = "Crystal.Brush.Palette.Purple.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.2</c> palette brush, step 2 of the purple ramp.</summary>
            public const string Purple2 = "Crystal.Brush.Palette.Purple.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.3</c> palette brush, step 3 of the purple ramp.</summary>
            public const string Purple3 = "Crystal.Brush.Palette.Purple.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.4</c> palette brush, step 4 of the purple ramp.</summary>
            public const string Purple4 = "Crystal.Brush.Palette.Purple.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.5</c> palette brush, step 5 of the purple ramp.</summary>
            public const string Purple5 = "Crystal.Brush.Palette.Purple.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.6</c> palette brush, step 6 of the purple ramp.</summary>
            public const string Purple6 = "Crystal.Brush.Palette.Purple.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.7</c> palette brush, step 7 of the purple ramp.</summary>
            public const string Purple7 = "Crystal.Brush.Palette.Purple.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.8</c> palette brush, step 8 of the purple ramp.</summary>
            public const string Purple8 = "Crystal.Brush.Palette.Purple.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Purple.9</c> palette brush, step 9 of the purple ramp.</summary>
            public const string Purple9 = "Crystal.Brush.Palette.Purple.9";

            // Pink (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.0</c> palette brush, step 0 of the pink ramp.</summary>
            public const string Pink0 = "Crystal.Brush.Palette.Pink.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.1</c> palette brush, step 1 of the pink ramp.</summary>
            public const string Pink1 = "Crystal.Brush.Palette.Pink.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.2</c> palette brush, step 2 of the pink ramp.</summary>
            public const string Pink2 = "Crystal.Brush.Palette.Pink.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.3</c> palette brush, step 3 of the pink ramp.</summary>
            public const string Pink3 = "Crystal.Brush.Palette.Pink.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.4</c> palette brush, step 4 of the pink ramp.</summary>
            public const string Pink4 = "Crystal.Brush.Palette.Pink.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.5</c> palette brush, step 5 of the pink ramp.</summary>
            public const string Pink5 = "Crystal.Brush.Palette.Pink.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.6</c> palette brush, step 6 of the pink ramp.</summary>
            public const string Pink6 = "Crystal.Brush.Palette.Pink.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.7</c> palette brush, step 7 of the pink ramp.</summary>
            public const string Pink7 = "Crystal.Brush.Palette.Pink.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.8</c> palette brush, step 8 of the pink ramp.</summary>
            public const string Pink8 = "Crystal.Brush.Palette.Pink.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Pink.9</c> palette brush, step 9 of the pink ramp.</summary>
            public const string Pink9 = "Crystal.Brush.Palette.Pink.9";

            // Coral (0..9)
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.0</c> palette brush, step 0 of the coral ramp.</summary>
            public const string Coral0 = "Crystal.Brush.Palette.Coral.0";

            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.1</c> palette brush, step 1 of the coral ramp.</summary>
            public const string Coral1 = "Crystal.Brush.Palette.Coral.1";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.2</c> palette brush, step 2 of the coral ramp.</summary>
            public const string Coral2 = "Crystal.Brush.Palette.Coral.2";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.3</c> palette brush, step 3 of the coral ramp.</summary>
            public const string Coral3 = "Crystal.Brush.Palette.Coral.3";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.4</c> palette brush, step 4 of the coral ramp.</summary>
            public const string Coral4 = "Crystal.Brush.Palette.Coral.4";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.5</c> palette brush, step 5 of the coral ramp.</summary>
            public const string Coral5 = "Crystal.Brush.Palette.Coral.5";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.6</c> palette brush, step 6 of the coral ramp.</summary>
            public const string Coral6 = "Crystal.Brush.Palette.Coral.6";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.7</c> palette brush, step 7 of the coral ramp.</summary>
            public const string Coral7 = "Crystal.Brush.Palette.Coral.7";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.8</c> palette brush, step 8 of the coral ramp.</summary>
            public const string Coral8 = "Crystal.Brush.Palette.Coral.8";
            /// <summary>Theme key of the <c>Crystal.Brush.Palette.Coral.9</c> palette brush, step 9 of the coral ramp.</summary>
            public const string Coral9 = "Crystal.Brush.Palette.Coral.9";
        }

        /// <summary>
        /// Direct Color struct keys from Palette.Light.xaml / Palette.Dark.xaml.
        /// Key format: Crystal.Palette.{Scale}.{Shade}
        /// </summary>
        /// <summary>Theme keys of the palette resources.</summary>
        public static class Palette
        {
            /// <summary>Theme key of the <c>Crystal.Palette.White</c> palette resource.</summary>
            public const string White = "Crystal.Palette.White";
            /// <summary>Theme key of the <c>Crystal.Palette.Black</c> palette resource.</summary>
            public const string Black = "Crystal.Palette.Black";

            /// <summary>Builds the colour key of the given palette colour and shade, for example <c>Crystal.Palette.Blue.5</c>.
            /// Neutral accepts shades 0..13, every other colour 0..9.</summary>
            /// <param name="color">The palette colour whose colour key is built.</param>
            /// <param name="shade">The shade of the colour; Neutral accepts 0..13 and every other colour 0..9.</param>
            public static string Get(CrystalPaletteColor color, int shade)
            {
                ValidateShade(color, shade);
                return $"Crystal.Palette.{color}.{shade}";
            }

            /// <summary>Builds the colour key of the given display palette colour and shade (0..9),
            /// for example <c>Crystal.Palette.Display.Teal.4</c>.</summary>
            /// <param name="color">The display palette colour whose colour key is built.</param>
            /// <param name="shade">The shade of the display colour, from 0 to 9.</param>
            public static string GetDisplay(CrystalDisplayPaletteColor color, int shade)
            {
                if (shade is < 0 or > 9)
                    throw new ArgumentOutOfRangeException(nameof(shade), shade, "The Display palette accepts shades 0..9 only.");

                return $"Crystal.Palette.Display.{color}.{shade}";
            }
        }

        private static void ValidateShade(CrystalPaletteColor color, int shade)
        {
            var max = color == CrystalPaletteColor.Neutral ? 13 : 9;
            if (shade < 0 || shade > max)
                throw new ArgumentOutOfRangeException(nameof(shade), shade, $"The {color} palette accepts shades 0..{max} only.");
        }

        /// <summary>Theme keys of the corner radius metrics.</summary>
        public static class Radius
        {
            /// <summary>Theme key of the <c>Crystal.Radius.Base</c> corner radius metric.</summary>
            public const string Base = "Crystal.Radius.Base";

            /// <summary>Theme key of the <c>Crystal.Radius.Sm</c> corner radius metric.</summary>
            public const string Sm = "Crystal.Radius.Sm";
            /// <summary>Theme key of the <c>Crystal.Radius.Md</c> corner radius metric.</summary>
            public const string Md = "Crystal.Radius.Md";
            /// <summary>Theme key of the <c>Crystal.Radius.Lg</c> corner radius metric.</summary>
            public const string Lg = "Crystal.Radius.Lg";
            /// <summary>Theme key of the <c>Crystal.Radius.Xl</c> corner radius metric.</summary>
            public const string Xl = "Crystal.Radius.Xl";
            /// <summary>Theme key of the <c>Crystal.Radius.2Xl</c> corner radius metric.</summary>
            public const string Xl2 = "Crystal.Radius.2Xl";
            /// <summary>Theme key of the <c>Crystal.Radius.3Xl</c> corner radius metric.</summary>
            public const string Xl3 = "Crystal.Radius.3Xl";
            /// <summary>Theme key of the <c>Crystal.Radius.4Xl</c> corner radius metric.</summary>
            public const string Xl4 = "Crystal.Radius.4Xl";

            // Numeric (double) values of the scale for properties of type UniformCornerRadius
            /// <summary>Theme key of the <c>Crystal.Radius.Sm.Value</c> corner radius metric.</summary>
            public const string SmValue = "Crystal.Radius.Sm.Value";

            /// <summary>Theme key of the <c>Crystal.Radius.Md.Value</c> corner radius metric.</summary>
            public const string MdValue = "Crystal.Radius.Md.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.Lg.Value</c> corner radius metric.</summary>
            public const string LgValue = "Crystal.Radius.Lg.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.Xl.Value</c> corner radius metric.</summary>
            public const string XlValue = "Crystal.Radius.Xl.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.2Xl.Value</c> corner radius metric.</summary>
            public const string Xl2Value = "Crystal.Radius.2Xl.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.3Xl.Value</c> corner radius metric.</summary>
            public const string Xl3Value = "Crystal.Radius.3Xl.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.4Xl.Value</c> corner radius metric.</summary>
            public const string Xl4Value = "Crystal.Radius.4Xl.Value";

            /// <summary>Theme key of the <c>Crystal.Radius.Control</c> corner radius metric.</summary>
            public const string Control = "Crystal.Radius.Control";
            /// <summary>Theme key of the <c>Crystal.Radius.Control.Value</c> corner radius metric.</summary>
            public const string ControlValue = "Crystal.Radius.Control.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.Card</c> corner radius metric.</summary>
            public const string Card = "Crystal.Radius.Card";
            /// <summary>Theme key of the <c>Crystal.Radius.Card.Value</c> corner radius metric.</summary>
            public const string CardValue = "Crystal.Radius.Card.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.Window</c> corner radius metric.</summary>
            public const string Window = "Crystal.Radius.Window";
            /// <summary>Theme key of the fixed <c>Crystal.Radius.PopupBox</c> corner radius.</summary>
            public const string PopupBox = "Crystal.Radius.PopupBox";
            /// <summary>Theme key of the <c>Crystal.Radius.PopupBox.Value</c> double twin (for double DPs such as UniformCornerRadius).</summary>
            public const string PopupBoxValue = "Crystal.Radius.PopupBox.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.Window.Value</c> corner radius metric.</summary>
            public const string WindowValue = "Crystal.Radius.Window.Value";

            /// <summary>Theme key of the <c>Crystal.Radius.Button</c> corner radius metric.</summary>
            public const string Button = "Crystal.Radius.Button";
            /// <summary>Theme key of the <c>Crystal.Radius.Button.Xs</c> corner radius metric.</summary>
            public const string ButtonXs = "Crystal.Radius.Button.Xs";
            /// <summary>Theme key of the <c>Crystal.Radius.Button.Sm</c> corner radius metric.</summary>
            public const string ButtonSm = "Crystal.Radius.Button.Sm";
            /// <summary>Theme key of the <c>Crystal.Radius.Button.Ring</c> corner radius metric.</summary>
            public const string ButtonRing = "Crystal.Radius.Button.Ring";
            /// <summary>Theme key of the <c>Crystal.Radius.Button.Ring.Compact</c> corner radius metric.</summary>
            public const string ButtonRingCompact = "Crystal.Radius.Button.Ring.Compact";

            /// <summary>Theme key of the <c>Crystal.Radius.ToolTip</c> corner radius metric.</summary>
            public const string ToolTip = "Crystal.Radius.ToolTip";
            /// <summary>Theme key of the <c>Crystal.Radius.ToolTip.Rich</c> corner radius metric.</summary>
            public const string ToolTipRich = "Crystal.Radius.ToolTip.Rich";
            /// <summary>Theme key of the <c>Crystal.Radius.Kbd</c> corner radius metric.</summary>
            public const string Kbd = "Crystal.Radius.Kbd";

            /// <summary>Theme key of the <c>Crystal.Radius.Tag.Sm</c> corner radius metric.</summary>
            public const string TagSm = "Crystal.Radius.Tag.Sm";
            /// <summary>Theme key of the <c>Crystal.Radius.Tag</c> corner radius metric.</summary>
            public const string Tag = "Crystal.Radius.Tag";
            /// <summary>Theme key of the <c>Crystal.Radius.Tag.Ring</c> corner radius metric.</summary>
            public const string TagRing = "Crystal.Radius.Tag.Ring";

            /// <summary>Theme key of the <c>Crystal.Radius.Popover</c> corner radius metric.</summary>
            public const string Popover = "Crystal.Radius.Popover";
            /// <summary>Theme key of the <c>Crystal.Radius.Popover.Value</c> corner radius metric.</summary>
            public const string PopoverValue = "Crystal.Radius.Popover.Value";
            /// <summary>Theme key of the <c>Crystal.Radius.MenuItem</c> corner radius metric.</summary>
            public const string MenuItem = "Crystal.Radius.MenuItem";
            /// <summary>Theme key of the <c>Crystal.Radius.Actionbar</c> corner radius metric.</summary>
            public const string Actionbar = "Crystal.Radius.Actionbar";
            /// <summary>Theme key of the <c>Crystal.Radius.Actionbar.Value</c> corner radius metric.</summary>
            public const string ActionbarValue = "Crystal.Radius.Actionbar.Value";
        }

        /// <summary>Theme keys of the typography metrics (font families, sizes and weights).</summary>
        public static class Fonts
        {
            /// <summary>Theme key of the <c>Crystal.FontFamily.Sans</c> typography metric.</summary>
            public const string FamilySans = "Crystal.FontFamily.Sans";
            /// <summary>Theme key of the <c>Crystal.FontFamily.Heading</c> typography metric.</summary>
            public const string FamilyHeading = "Crystal.FontFamily.Heading";
            /// <summary>Theme key of the <c>Crystal.FontFamily.Mono</c> typography metric.</summary>
            public const string FamilyMono = "Crystal.FontFamily.Mono";
            /// <summary>Theme key of the <c>Crystal.FontSize.Caption</c> typography metric.</summary>
            public const string SizeCaption = "Crystal.FontSize.Caption";
            /// <summary>Theme key of the <c>Crystal.FontSize.Body</c> typography metric.</summary>
            public const string SizeBody = "Crystal.FontSize.Body";
            /// <summary>Theme key of the <c>Crystal.FontSize.Title</c> typography metric.</summary>
            public const string SizeTitle = "Crystal.FontSize.Title";
            /// <summary>Theme key of the <c>Crystal.FontSize.Heading</c> typography metric.</summary>
            public const string SizeHeading = "Crystal.FontSize.Heading";
            /// <summary>Theme key of the <c>Crystal.FontSize.Button</c> typography metric.</summary>
            public const string SizeButton = "Crystal.FontSize.Button";
            /// <summary>Theme key of the <c>Crystal.FontSize.Xs</c> typography metric.</summary>
            public const string SizeXs = "Crystal.FontSize.Xs";
            /// <summary>Theme key of the <c>Crystal.FontSize.Button.Sm</c> typography metric.</summary>
            public const string SizeButtonSm = "Crystal.FontSize.Button.Sm";
            /// <summary>Theme key of the <c>Crystal.FontSize.Button.Xs</c> typography metric.</summary>
            public const string SizeButtonXs = "Crystal.FontSize.Button.Xs";
            /// <summary>Theme key of the <c>Crystal.FontWeight.Heading</c> typography metric.</summary>
            public const string WeightHeading = "Crystal.FontWeight.Heading";
            /// <summary>Theme key of the <c>Crystal.FontSize.Kbd</c> typography metric.</summary>
            public const string SizeKbd = "Crystal.FontSize.Kbd";
            /// <summary>Theme key of the <c>Crystal.FontSize.Badge</c> typography metric.</summary>
            public const string SizeBadge = "Crystal.FontSize.Badge";
            /// <summary>Theme key of the <c>Crystal.FontSize.Display</c> typography metric.</summary>
            public const string SizeDisplay = "Crystal.FontSize.Display";
            /// <summary>Theme key of the <c>Crystal.FontSize.Large</c> typography metric.</summary>
            public const string SizeLarge = "Crystal.FontSize.Large";
            /// <summary>Theme key of the <c>Crystal.FontSize.Micro</c> typography metric.</summary>
            public const string SizeMicro = "Crystal.FontSize.Micro";
            /// <summary>Theme key of the <c>Crystal.FontSize.Small</c> typography metric.</summary>
            public const string SizeSmall = "Crystal.FontSize.Small";
            /// <summary>Theme key of the <c>Crystal.FontWeight.Bold</c> typography metric.</summary>
            public const string WeightBold = "Crystal.FontWeight.Bold";
            /// <summary>Theme key of the <c>Crystal.FontWeight.Medium</c> typography metric.</summary>
            public const string WeightMedium = "Crystal.FontWeight.Medium";
            /// <summary>Theme key of the <c>Crystal.FontWeight.Normal</c> typography metric.</summary>
            public const string WeightNormal = "Crystal.FontWeight.Normal";
            /// <summary>Theme key of the <c>Crystal.FontWeight.SemiBold</c> typography metric.</summary>
            public const string WeightSemiBold = "Crystal.FontWeight.SemiBold";
            /// <summary>Obsolete alias of <see cref="SizeDisplay"/>; removal in 2.0.</summary>
            [System.Obsolete("Use SizeDisplay instead. Removal in 2.0.")]
            public const string FontSizeDisplay = "Crystal.FontSize.Display";
            /// <summary>Obsolete alias of <see cref="SizeLarge"/>; removal in 2.0.</summary>
            [System.Obsolete("Use SizeLarge instead. Removal in 2.0.")]
            public const string FontSizeLarge = "Crystal.FontSize.Large";
            /// <summary>Obsolete alias of <see cref="SizeMicro"/>; removal in 2.0.</summary>
            [System.Obsolete("Use SizeMicro instead. Removal in 2.0.")]
            public const string FontSizeMicro = "Crystal.FontSize.Micro";
            /// <summary>Obsolete alias of <see cref="SizeSmall"/>; removal in 2.0.</summary>
            [System.Obsolete("Use SizeSmall instead. Removal in 2.0.")]
            public const string FontSizeSmall = "Crystal.FontSize.Small";
            /// <summary>Obsolete alias of <see cref="WeightBold"/>; removal in 2.0.</summary>
            [System.Obsolete("Use WeightBold instead. Removal in 2.0.")]
            public const string FontWeightBold = "Crystal.FontWeight.Bold";
            /// <summary>Obsolete alias of <see cref="WeightMedium"/>; removal in 2.0.</summary>
            [System.Obsolete("Use WeightMedium instead. Removal in 2.0.")]
            public const string FontWeightMedium = "Crystal.FontWeight.Medium";
            /// <summary>Obsolete alias of <see cref="WeightNormal"/>; removal in 2.0.</summary>
            [System.Obsolete("Use WeightNormal instead. Removal in 2.0.")]
            public const string FontWeightNormal = "Crystal.FontWeight.Normal";
            /// <summary>Obsolete alias of <see cref="WeightSemiBold"/>; removal in 2.0.</summary>
            [System.Obsolete("Use WeightSemiBold instead. Removal in 2.0.")]
            public const string FontWeightSemiBold = "Crystal.FontWeight.SemiBold";
        }

        /// <summary>Theme keys of the spacing scale.</summary>
        public static class Spacing
        {
            /// <summary>Theme key of the <c>Crystal.Spacing.Xs</c> spacing metric.</summary>
            public const string Xs = "Crystal.Spacing.Xs";
            /// <summary>Theme key of the <c>Crystal.Spacing.Sm</c> spacing metric.</summary>
            public const string Sm = "Crystal.Spacing.Sm";
            /// <summary>Theme key of the <c>Crystal.Spacing.Md</c> spacing metric.</summary>
            public const string Md = "Crystal.Spacing.Md";
            /// <summary>Theme key of the <c>Crystal.Spacing.Lg</c> spacing metric.</summary>
            public const string Lg = "Crystal.Spacing.Lg";
            /// <summary>Theme key of the <c>Crystal.Spacing.Xl</c> spacing metric.</summary>
            public const string Xl = "Crystal.Spacing.Xl";
            /// <summary>Theme key of the <c>Crystal.Spacing.Xxl</c> spacing metric.</summary>
            public const string Xxl = "Crystal.Spacing.Xxl";
        }

        /// <summary>Theme keys of the margin metrics.</summary>
        public static class Margins
        {
            /// <summary>Theme key of the <c>Crystal.Margin.Xs</c> margin metric.</summary>
            public const string Xs = "Crystal.Margin.Xs";
            /// <summary>Theme key of the <c>Crystal.Margin.Sm</c> margin metric.</summary>
            public const string Sm = "Crystal.Margin.Sm";
            /// <summary>Theme key of the <c>Crystal.Margin.Md</c> margin metric.</summary>
            public const string Md = "Crystal.Margin.Md";
            /// <summary>Theme key of the <c>Crystal.Margin.Lg</c> margin metric.</summary>
            public const string Lg = "Crystal.Margin.Lg";
            /// <summary>Theme key of the <c>Crystal.Margin.Xl</c> margin metric.</summary>
            public const string Xl = "Crystal.Margin.Xl";
            /// <summary>Theme key of the <c>Crystal.Margin.Horizontal.Dp2</c> margin metric.</summary>
            public const string HorizontalDp2 = "Crystal.Margin.Horizontal.Dp2";
            /// <summary>Theme keys of the left margin metrics.</summary>
            public static class Left
            {
                    /// <summary>Theme key of the <c>Crystal.Margin.Left.Dp2</c> margin metric.</summary>
                public const string Dp2 = "Crystal.Margin.Left.Dp2";
                /// <summary>Theme key of the <c>Crystal.Margin.Left.Dp6</c> margin metric.</summary>
                public const string Dp6 = "Crystal.Margin.Left.Dp6";
                    /// <summary>Theme key of the <c>Crystal.Margin.Left.Dp10</c> margin metric.</summary>
                public const string Dp10 = "Crystal.Margin.Left.Dp10";
            /// <summary>Theme key of the <c>Crystal.Margin.Left.Xs</c> margin metric.</summary>
                public const string Xs = "Crystal.Margin.Left.Xs";
                /// <summary>Theme key of the <c>Crystal.Margin.Left.Sm</c> margin metric.</summary>
                public const string Sm = "Crystal.Margin.Left.Sm";
                /// <summary>Theme key of the <c>Crystal.Margin.Left.Md</c> margin metric.</summary>
                public const string Md = "Crystal.Margin.Left.Md";
                /// <summary>Theme key of the <c>Crystal.Margin.Left.Lg</c> margin metric.</summary>
                public const string Lg = "Crystal.Margin.Left.Lg";
                /// <summary>Theme key of the <c>Crystal.Margin.Left.Xl</c> margin metric.</summary>
                public const string Xl = "Crystal.Margin.Left.Xl";
            }
            /// <summary>Theme keys of the top margin metrics.</summary>
            public static class Top
            {
                    /// <summary>Theme key of the <c>Crystal.Margin.Top.Dp2</c> margin metric.</summary>
                public const string Dp2 = "Crystal.Margin.Top.Dp2";
                /// <summary>Theme key of the <c>Crystal.Margin.Top.Dp6</c> margin metric.</summary>
                public const string Dp6 = "Crystal.Margin.Top.Dp6";
            /// <summary>Theme key of the <c>Crystal.Margin.Top.Xs</c> margin metric.</summary>
                public const string Xs = "Crystal.Margin.Top.Xs";
                /// <summary>Theme key of the <c>Crystal.Margin.Top.Sm</c> margin metric.</summary>
                public const string Sm = "Crystal.Margin.Top.Sm";
                /// <summary>Theme key of the <c>Crystal.Margin.Top.Md</c> margin metric.</summary>
                public const string Md = "Crystal.Margin.Top.Md";
                /// <summary>Theme key of the <c>Crystal.Margin.Top.Lg</c> margin metric.</summary>
                public const string Lg = "Crystal.Margin.Top.Lg";
                /// <summary>Theme key of the <c>Crystal.Margin.Top.Xl</c> margin metric.</summary>
                public const string Xl = "Crystal.Margin.Top.Xl";
            }
            /// <summary>Theme keys of the right margin metrics.</summary>
            public static class Right
            {
                    /// <summary>Theme key of the <c>Crystal.Margin.Right.Dp2</c> margin metric.</summary>
                public const string Dp2 = "Crystal.Margin.Right.Dp2";
                /// <summary>Theme key of the <c>Crystal.Margin.Right.Dp6</c> margin metric.</summary>
                public const string Dp6 = "Crystal.Margin.Right.Dp6";
            /// <summary>Theme key of the <c>Crystal.Margin.Right.Xs</c> margin metric.</summary>
                public const string Xs = "Crystal.Margin.Right.Xs";
                /// <summary>Theme key of the <c>Crystal.Margin.Right.Sm</c> margin metric.</summary>
                public const string Sm = "Crystal.Margin.Right.Sm";
                /// <summary>Theme key of the <c>Crystal.Margin.Right.Md</c> margin metric.</summary>
                public const string Md = "Crystal.Margin.Right.Md";
                /// <summary>Theme key of the <c>Crystal.Margin.Right.Lg</c> margin metric.</summary>
                public const string Lg = "Crystal.Margin.Right.Lg";
                /// <summary>Theme key of the <c>Crystal.Margin.Right.Xl</c> margin metric.</summary>
                public const string Xl = "Crystal.Margin.Right.Xl";
            }
            /// <summary>Theme keys of the bottom margin metrics.</summary>
            public static class Bottom
            {
                    /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Dp2</c> margin metric.</summary>
                public const string Dp2 = "Crystal.Margin.Bottom.Dp2";
                /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Dp6</c> margin metric.</summary>
                public const string Dp6 = "Crystal.Margin.Bottom.Dp6";
            /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Xs</c> margin metric.</summary>
                public const string Xs = "Crystal.Margin.Bottom.Xs";
                /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Sm</c> margin metric.</summary>
                public const string Sm = "Crystal.Margin.Bottom.Sm";
                /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Md</c> margin metric.</summary>
                public const string Md = "Crystal.Margin.Bottom.Md";
                /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Lg</c> margin metric.</summary>
                public const string Lg = "Crystal.Margin.Bottom.Lg";
                /// <summary>Theme key of the <c>Crystal.Margin.Bottom.Xl</c> margin metric.</summary>
                public const string Xl = "Crystal.Margin.Bottom.Xl";
            }
        }

        /// <summary>Theme keys of the padding metrics.</summary>
        public static class Paddings
        {
            /// <summary>Theme key of the <c>Crystal.Padding.Control</c> padding metric.</summary>
            public const string Control = "Crystal.Padding.Control";
            /// <summary>Theme key of the <c>Crystal.Padding.Card</c> padding metric.</summary>
            public const string Card = "Crystal.Padding.Card";
            /// <summary>Theme key of the <c>Crystal.Padding.Card.Header</c> padding metric.</summary>
            public const string CardHeader = "Crystal.Padding.Card.Header";
            /// <summary>Theme key of the <c>Crystal.Padding.Card.Footer</c> padding metric.</summary>
            public const string CardFooter = "Crystal.Padding.Card.Footer";
            /// <summary>Theme key of the <c>Crystal.Padding.Button</c> padding metric.</summary>
            public const string Button = "Crystal.Padding.Button";
            /// <summary>Theme key of the <c>Crystal.Padding.Button.Xs</c> padding metric.</summary>
            public const string ButtonXs = "Crystal.Padding.Button.Xs";
            /// <summary>Theme key of the <c>Crystal.Padding.Kbd</c> padding metric.</summary>
            public const string Kbd = "Crystal.Padding.Kbd";
            /// <summary>Theme key of the <c>Crystal.Padding.Tag.Sm</c> padding metric.</summary>
            public const string TagSm = "Crystal.Padding.Tag.Sm";
            /// <summary>Theme key of the <c>Crystal.Padding.Tag</c> padding metric.</summary>
            public const string Tag = "Crystal.Padding.Tag";
            /// <summary>Theme key of the <c>Crystal.Padding.Tag.Lg</c> padding metric.</summary>
            public const string TagLg = "Crystal.Padding.Tag.Lg";
            /// <summary>Theme key of the <c>Crystal.Padding.Badge</c> padding metric.</summary>
            public const string Badge = "Crystal.Padding.Badge";
            /// <summary>Theme key of the <c>Crystal.Padding.Popover.Menu</c> padding metric.</summary>
            public const string PopoverMenu = "Crystal.Padding.Popover.Menu";
            /// <summary>Theme key of the <c>Crystal.Padding.Menu</c> padding metric.</summary>
            public const string Menu = "Crystal.Padding.Menu";
            /// <summary>Theme key of the <c>Crystal.Padding.MenuItem</c> padding metric.</summary>
            public const string MenuItem = "Crystal.Padding.MenuItem";
            /// <summary>Theme key of the <c>Crystal.Padding.MenuItem.TopLevel</c> padding metric.</summary>
            public const string MenuItemTopLevel = "Crystal.Padding.MenuItem.TopLevel";
            /// <summary>Theme key of the <c>Crystal.Padding.Menu.Label</c> padding metric.</summary>
            public const string MenuLabel = "Crystal.Padding.Menu.Label";
            /// <summary>Theme key of the <c>Crystal.Margin.Menu.Separator</c> margin metric.</summary>
            public const string MenuSeparatorMargin = "Crystal.Margin.Menu.Separator";
            /// <summary>Theme key of the <c>Crystal.Padding.ToolTip</c> padding metric.</summary>
            public const string ToolTip = "Crystal.Padding.ToolTip";
            /// <summary>Theme key of the <c>Crystal.Padding.ToolTip.Extended</c> padding metric.</summary>
            public const string ToolTipExtended = "Crystal.Padding.ToolTip.Extended";
            /// <summary>Theme key of the <c>Crystal.Padding.TextBox</c> padding metric.</summary>
            public const string TextBox = "Crystal.Padding.TextBox";
            /// <summary>Theme key of the <c>Crystal.Padding.TextBox.Textarea</c> padding metric.</summary>
            public const string TextBoxTextarea = "Crystal.Padding.TextBox.Textarea";
            /// <summary>Obsolete alias of <see cref="Margins.Lg"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Margins.Lg instead. Removal in 2.0.")]
            public const string MarginLg = "Crystal.Margin.Lg";
            /// <summary>Obsolete alias of <see cref="Margins.Md"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Margins.Md instead. Removal in 2.0.")]
            public const string MarginMd = "Crystal.Margin.Md";
            /// <summary>Obsolete alias of <see cref="Margins.Sm"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Margins.Sm instead. Removal in 2.0.")]
            public const string MarginSm = "Crystal.Margin.Sm";
            /// <summary>Obsolete alias of <see cref="Margins.Xl"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Margins.Xl instead. Removal in 2.0.")]
            public const string MarginXl = "Crystal.Margin.Xl";
            /// <summary>Obsolete alias of <see cref="Margins.Xs"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Margins.Xs instead. Removal in 2.0.")]
            public const string MarginXs = "Crystal.Margin.Xs";
            /// <summary>Obsolete alias of <see cref="ToolTip"/>; removal in 2.0.</summary>
            [System.Obsolete("Use ToolTip instead. Removal in 2.0.")]
            public const string PaddingToolTip = "Crystal.Padding.ToolTip";
            /// <summary>Obsolete alias of <see cref="ToolTipExtended"/>; removal in 2.0.</summary>
            [System.Obsolete("Use ToolTipExtended instead. Removal in 2.0.")]
            public const string PaddingToolTipExtended = "Crystal.Padding.ToolTip.Extended";
        }

        /// <summary>Theme keys of the size metrics.</summary>
        public static class Sizes
        {
            /// <summary>Theme key of the <c>Crystal.ControlHeight.Xs</c> size metric.</summary>
            public const string ControlHeightXs = "Crystal.ControlHeight.Xs";
            /// <summary>Theme key of the <c>Crystal.ControlHeight.Sm</c> size metric.</summary>
            public const string ControlHeightSm = "Crystal.ControlHeight.Sm";
            /// <summary>Theme key of the <c>Crystal.ControlHeight.Md</c> size metric.</summary>
            public const string ControlHeightMd = "Crystal.ControlHeight.Md";
            /// <summary>Theme key of the <c>Crystal.ControlHeight.Lg</c> size metric.</summary>
            public const string ControlHeightLg = "Crystal.ControlHeight.Lg";

            /// <summary>Theme key of the <c>Crystal.Icon.Size</c> size metric.</summary>
            public const string IconSize = "Crystal.Icon.Size";
            /// <summary>Theme key of the <c>Crystal.Icon.Size.Sm</c> size metric.</summary>
            public const string IconSizeSm = "Crystal.Icon.Size.Sm";
            /// <summary>Theme key of the <c>Crystal.Icon.Size.Xs</c> size metric.</summary>
            public const string IconSizeXs = "Crystal.Icon.Size.Xs";
            /// <summary>Theme key of the <c>Crystal.Icon.Size.Xxs</c> size metric.</summary>
            public const string IconSizeXxs = "Crystal.Icon.Size.Xxs";
            /// <summary>Theme key of the <c>Crystal.Icon.Size.Lg</c> size metric.</summary>
            public const string IconSizeLg = "Crystal.Icon.Size.Lg";
            /// <summary>Theme key of the <c>Crystal.Icon.Size.Xl</c> size metric.</summary>
            public const string IconSizeXl = "Crystal.Icon.Size.Xl";

            /// <summary>Theme key of the <c>Crystal.ToolTip.MaxWidth</c> size metric.</summary>
            public const string ToolTipMaxWidth = "Crystal.ToolTip.MaxWidth";
            /// <summary>Theme key of the <c>Crystal.ToolTip.MaxWidth.Rich</c> size metric.</summary>
            public const string ToolTipMaxWidthRich = "Crystal.ToolTip.MaxWidth.Rich";

            /// <summary>Theme key of the <c>Crystal.Tag.Height.Sm</c> size metric.</summary>
            public const string TagHeightSm = "Crystal.Tag.Height.Sm";

            /// <summary>Theme key of the <c>Crystal.Badge.DotSize</c> size metric.</summary>
            public const string BadgeDotSize = "Crystal.Badge.DotSize";

            /// <summary>Theme key of the <c>Crystal.Menu.Popup.MinWidth</c> size metric.</summary>
            public const string MenuPopupMinWidth = "Crystal.Menu.Popup.MinWidth";
            /// <summary>Obsolete alias of <see cref="Strokes.IconStrokeThicknessBold"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Strokes.IconStrokeThicknessBold instead. Removal in 2.0.")]
            public const string IconStrokeThicknessBold = "Crystal.Icon.StrokeThickness.Bold";
            /// <summary>Obsolete alias of <see cref="Strokes.IconStrokeThicknessHeavy"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Strokes.IconStrokeThicknessHeavy instead. Removal in 2.0.")]
            public const string IconStrokeThicknessHeavy = "Crystal.Icon.StrokeThickness.Heavy";
            /// <summary>Obsolete alias of <see cref="Strokes.IconStrokeThicknessLight"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Strokes.IconStrokeThicknessLight instead. Removal in 2.0.")]
            public const string IconStrokeThicknessLight = "Crystal.Icon.StrokeThickness.Light";
            /// <summary>Obsolete alias of <see cref="Strokes.IconStrokeThicknessMedium"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Strokes.IconStrokeThicknessMedium instead. Removal in 2.0.")]
            public const string IconStrokeThicknessMedium = "Crystal.Icon.StrokeThickness.Medium";
            /// <summary>Obsolete alias of <see cref="Strokes.IconStrokeThicknessStrong"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Strokes.IconStrokeThicknessStrong instead. Removal in 2.0.")]
            public const string IconStrokeThicknessStrong = "Crystal.Icon.StrokeThickness.Strong";
            /// <summary>Obsolete alias of <see cref="Strokes.IconStrokeThicknessThin"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Strokes.IconStrokeThicknessThin instead. Removal in 2.0.")]
            public const string IconStrokeThicknessThin = "Crystal.Icon.StrokeThickness.Thin";
            /// <summary>Obsolete alias of <see cref="Windows.HeaderHeight"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Windows.HeaderHeight instead. Removal in 2.0.")]
            public const string WindowHeaderHeight = "Crystal.Window.HeaderHeight";
            /// <summary>Obsolete alias of <see cref="Windows.HeaderPadding"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Windows.HeaderPadding instead. Removal in 2.0.")]
            public const string WindowHeaderPadding = "Crystal.Window.HeaderPadding";
            /// <summary>Obsolete alias of <see cref="Windows.LogoSize"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Windows.LogoSize instead. Removal in 2.0.")]
            public const string WindowLogoSize = "Crystal.Window.LogoSize";
        }

        /// <summary>Theme keys of the window metrics.</summary>
        public static class Windows
        {
            /// <summary>Theme key of the <c>Crystal.Window.HeaderHeight</c> window metric.</summary>
            public const string HeaderHeight = "Crystal.Window.HeaderHeight";
            /// <summary>Theme key of the <c>Crystal.Window.HeaderPadding</c> window metric.</summary>
            public const string HeaderPadding = "Crystal.Window.HeaderPadding";
            /// <summary>Theme key of the <c>Crystal.Window.LogoSize</c> window metric.</summary>
            public const string LogoSize = "Crystal.Window.LogoSize";
        }

        /// <summary>Theme keys of the stroke thickness metrics.</summary>
        public static class Strokes
        {
            /// <summary>Theme key of the <c>Crystal.BorderThickness</c> stroke thickness metric.</summary>
            public const string BorderThickness = "Crystal.BorderThickness";
            /// <summary>Theme key of the <c>Crystal.FocusRing.Thickness</c> stroke thickness metric.</summary>
            public const string FocusRingThickness = "Crystal.FocusRing.Thickness";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness</c> size metric.</summary>
            public const string IconStrokeThickness = "Crystal.Icon.StrokeThickness";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness.Bold</c> stroke thickness metric.</summary>
            public const string IconStrokeThicknessBold = "Crystal.Icon.StrokeThickness.Bold";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness.Heavy</c> stroke thickness metric.</summary>
            public const string IconStrokeThicknessHeavy = "Crystal.Icon.StrokeThickness.Heavy";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness.Light</c> stroke thickness metric.</summary>
            public const string IconStrokeThicknessLight = "Crystal.Icon.StrokeThickness.Light";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness.Medium</c> stroke thickness metric.</summary>
            public const string IconStrokeThicknessMedium = "Crystal.Icon.StrokeThickness.Medium";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness.Strong</c> stroke thickness metric.</summary>
            public const string IconStrokeThicknessStrong = "Crystal.Icon.StrokeThickness.Strong";
            /// <summary>Theme key of the <c>Crystal.Icon.StrokeThickness.Thin</c> stroke thickness metric.</summary>
            public const string IconStrokeThicknessThin = "Crystal.Icon.StrokeThickness.Thin";
            /// <summary>Theme key of the <c>Crystal.Badge.CutoutThickness</c> size metric.</summary>
            public const string BadgeCutoutThickness = "Crystal.Badge.CutoutThickness";
        }

        /// <summary>Theme keys of the focus-visual frame metrics.</summary>
        public static class FocusVisual
        {
            /// <summary>Theme key of the <c>Crystal.FocusVisual.FrameThickness</c> thickness metric.</summary>
            public const string FrameThickness = "Crystal.FocusVisual.FrameThickness";
            /// <summary>Theme key of the <c>Crystal.FocusVisual.Offset</c> thickness metric.</summary>
            public const string Offset = "Crystal.FocusVisual.Offset";
        }

        /// <summary>Theme keys of the opacity metrics.</summary>
        public static class Opacity
        {
            /// <summary>Theme key of the <c>Crystal.Opacity.Disabled</c> opacity metric.</summary>
            public const string Disabled = "Crystal.Opacity.Disabled";
        }

        /// <summary>Theme keys of the drop shadow metrics.</summary>
        public static class Shadows
        {
            /// <summary>Theme key of the <c>Crystal.Shadow.Color</c> shadow metric.</summary>
            public const string Color = "Crystal.Shadow.Color";
            /// <summary>Theme key of the <c>Crystal.Shadow.Sm</c> shadow metric.</summary>
            public const string Sm = "Crystal.Shadow.Sm";
            /// <summary>Theme key of the <c>Crystal.Shadow.Md</c> shadow metric.</summary>
            public const string Md = "Crystal.Shadow.Md";
            /// <summary>Theme key of the <c>Crystal.Shadow.Lg</c> shadow metric.</summary>
            public const string Lg = "Crystal.Shadow.Lg";
            /// <summary>Theme key of the <c>Crystal.Shadow.Xl</c> shadow metric.</summary>
            public const string Xl = "Crystal.Shadow.Xl";
        }

        /// <summary>Theme keys of the animation duration metrics.</summary>
        public static class Motion
        {
            /// <summary>Theme key of the <c>Crystal.Motion.Fast</c> motion metric.</summary>
            public const string Fast = "Crystal.Motion.Fast";
            /// <summary>Theme key of the <c>Crystal.Motion.Instant</c> motion metric.</summary>
            public const string Instant = "Crystal.Motion.Instant";
            /// <summary>Theme key of the <c>Crystal.Motion.Long</c> motion metric.</summary>
            public const string Long = "Crystal.Motion.Long";
            /// <summary>Theme key of the <c>Crystal.Motion.Normal</c> motion metric.</summary>
            public const string Normal = "Crystal.Motion.Normal";
            /// <summary>Theme key of the <c>Crystal.Motion.ProgressIndeterminate</c> motion metric.</summary>
            public const string ProgressIndeterminate = "Crystal.Motion.ProgressIndeterminate";
            /// <summary>Theme key of the <c>Crystal.Motion.Slow</c> motion metric.</summary>
            public const string Slow = "Crystal.Motion.Slow";
            /// <summary>Obsolete alias of <see cref="Easings.Accelerate"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Easings.Accelerate instead. Removal in 2.0.")]
            public const string EasingAccelerate = "Crystal.Easing.Accelerate";
            /// <summary>Obsolete alias of <see cref="Easings.Decelerate"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Easings.Decelerate instead. Removal in 2.0.")]
            public const string EasingDecelerate = "Crystal.Easing.Decelerate";
            /// <summary>Obsolete alias of <see cref="Easings.Quadratic"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Easings.Quadratic instead. Removal in 2.0.")]
            public const string EasingQuadratic = "Crystal.Easing.Quadratic";
            /// <summary>Obsolete alias of <see cref="Easings.SmartHint"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Easings.SmartHint instead. Removal in 2.0.")]
            public const string EasingSmartHint = "Crystal.Easing.SmartHint";
            /// <summary>Obsolete alias of <see cref="Easings.Standard"/>; removal in 2.0.</summary>
            [System.Obsolete("Use Easings.Standard instead. Removal in 2.0.")]
            public const string EasingStandard = "Crystal.Easing.Standard";
        }

        /// <summary>Theme keys of the easing function metrics.</summary>
        public static class Easings
        {
            /// <summary>Theme key of the <c>Crystal.Easing.Accelerate</c> easing metric.</summary>
            public const string Accelerate = "Crystal.Easing.Accelerate";
            /// <summary>Theme key of the <c>Crystal.Easing.Decelerate</c> easing metric.</summary>
            public const string Decelerate = "Crystal.Easing.Decelerate";
            /// <summary>Theme key of the <c>Crystal.Easing.Quadratic</c> easing metric.</summary>
            public const string Quadratic = "Crystal.Easing.Quadratic";
            /// <summary>Theme key of the <c>Crystal.Easing.SmartHint</c> easing metric.</summary>
            public const string SmartHint = "Crystal.Easing.SmartHint";
            /// <summary>Theme key of the <c>Crystal.Easing.Standard</c> easing metric.</summary>
            public const string Standard = "Crystal.Easing.Standard";
        }

        /// <summary>Theme keys of the tooltip timing metrics.</summary>
        public static class ToolTipTimings
        {
            /// <summary>Theme key of the <c>Crystal.ToolTip.InitialShowDelay</c> tooltip timing metric.</summary>
            public const string InitialShowDelay = "Crystal.ToolTip.InitialShowDelay";
            /// <summary>Theme key of the <c>Crystal.ToolTip.BetweenShowDelay</c> tooltip timing metric.</summary>
            public const string BetweenShowDelay = "Crystal.ToolTip.BetweenShowDelay";
            /// <summary>Theme key of the <c>Crystal.ToolTip.ShowDuration</c> tooltip timing metric.</summary>
            public const string ShowDuration = "Crystal.ToolTip.ShowDuration";
        }
    }
}