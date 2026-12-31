using Crystal.UI.Demo.Models;
using System.IO;
using System.Text.Json;
using Crystal.UI.Demo.Views;
using Crystal.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed class MainWindowViewModel : BindableBase
    {
        public MainWindowViewModel(IServiceProvider services)
        {
            _services = services;

            ThemeManager.ThemeChanged += OnThemeChanged;

            // Round-20 F20-UXW-06: restore the shell choices from the previous run
            // (theme + page); a missing or unreadable file just means defaults.
            var savedSettings = LoadSettings();

            DemoItems =
            [
                CreatePage<HomeView>("Home"),
                .. GenerateDemoItems(),
            ];

            // Round-22 F22-UXW-04: a filtered view over the catalogue for the drawer
            // filter box, and the drawer starts open on first run (no saved settings
            // file yet) so the catalogue is discoverable without guessing the toggle.
            FilteredDemoItems = System.Windows.Data.CollectionViewSource.GetDefaultView(DemoItems);
            FilteredDemoItems.Filter = item => string.IsNullOrWhiteSpace(FilterText)
                || (item as DemoItem)?.Title?.Contains(FilterText!, StringComparison.OrdinalIgnoreCase) == true;
            _isDrawerOpen = !File.Exists(SettingsFilePath);

            HomeCommand = new DelegateCommand(() => SelectedItem = DemoItems[0]);
            MovePrevCommand = new DelegateCommand(() => SelectedIndex--, () => SelectedIndex > 0);
            MoveNextCommand = new DelegateCommand(() => SelectedIndex++, () => SelectedIndex < DemoItems.Count - 1);

            if (savedSettings.IsDarkTheme)
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Dark);
            }

            var restoredIndex = savedSettings.SelectedIndex >= 0 && savedSettings.SelectedIndex < DemoItems.Count
                ? savedSettings.SelectedIndex
                : 0;
            // Round-24 F24-UXW-01: assign the item directly. SelectedIndex = 0 equals the
            // backing-field default, so SetProperty would never propagate it to SelectedItem
            // and a fresh or returning-at-Home start rendered an empty content host.
            SelectedItem = DemoItems[restoredIndex];
        }

        /// <summary>Unsubscribes the theme-changed persistence handler (round-23 F23-QA-02):
        /// the shell view calls this on unload so a closed window's view model cannot keep
        /// writing settings for the lifetime of the process.</summary>
        internal void DetachThemeChanged() => ThemeManager.ThemeChanged -= OnThemeChanged;

        #region Fields

        private readonly IServiceProvider _services;
        private DemoItem? _selectedItem;
        private int _selectedIndex;
        private string? _filterText;
        private bool _isDrawerOpen;

        #endregion Fields

        #region Properties

        public ObservableCollection<DemoItem> DemoItems { get; }

        public ICollectionView FilteredDemoItems { get; }

        // Round-23 F23-UXW-02: drives the drawer's "No pages match" line; raised
        // from the FilterText setter after each refresh.
        public bool HasNoMatches => (FilteredDemoItems as System.Windows.Data.CollectionView)?.IsEmpty == true;

        public string? FilterText
        {
            get => _filterText;
            set
            {
                if (SetProperty(ref _filterText, value))
                {
                    FilteredDemoItems.Refresh();
                    RaisePropertyChanged(nameof(HasNoMatches));
                }
            }
        }

        public bool IsDrawerOpen
        {
            get => _isDrawerOpen;
            set => SetProperty(ref _isDrawerOpen, value);
        }

        public DemoItem? SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (SetProperty(ref _selectedItem, value))
                {
                    SelectedIndex = value is null ? -1 : DemoItems.IndexOf(value);
                }
            }
        }

        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (SetProperty(ref _selectedIndex, value))
                {
                    SelectedItem = value >= 0 && value < DemoItems.Count
                        ? DemoItems[value]
                        : null;

                    MovePrevCommand?.RaiseCanExecuteChanged();
                    MoveNextCommand?.RaiseCanExecuteChanged();
                    SaveSettings();
                }
            }
        }

        public bool IsDarkTheme
        {
            get => ThemeManager.Theme == CrystalThemeVariant.Dark;
            set
            {
                var targetTheme = value ? CrystalThemeVariant.Dark : CrystalThemeVariant.Light;
                if (ThemeManager.Theme == targetTheme)
                    return;

                ThemeManager.SetTheme(targetTheme);
            }
        }

        private void OnThemeChanged(object? sender, CrystalThemeChangedEventArgs e)
        {
            RaisePropertyChanged(nameof(IsDarkTheme));
            SaveSettings();
        }

        #endregion Properties

        #region Commands

        public DelegateCommand HomeCommand { get; }
        public DelegateCommand MovePrevCommand { get; }
        public DelegateCommand MoveNextCommand { get; }

        #endregion Commands

        // Round-20 F20-UXW-06: theme + page persistence for the demo shell.
        // Test-only settings seam (round-23 F23-QA-02): the shell golden points this at a
        // temp file so rendering never reads or writes the developer's real demo settings.
        internal static string? SettingsFilePathOverride { get; set; }

        private static string SettingsFilePath => SettingsFilePathOverride ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Crystal.UI.Demo", "settings.json");

        private sealed record DemoShellSettings(bool IsDarkTheme, int SelectedIndex);

        private static DemoShellSettings LoadSettings()
        {
            try
            {
                var path = SettingsFilePath;
                if (File.Exists(path))
                {
                    var saved = JsonSerializer.Deserialize<DemoShellSettings>(File.ReadAllText(path));
                    if (saved is not null)
                        return saved;
                }
            }
            catch
            {
                // A broken settings file must never block the demo.
            }

            return new DemoShellSettings(false, 0);
        }

        private void SaveSettings()
        {
            try
            {
                var path = SettingsFilePath;
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, JsonSerializer.Serialize(
                    new DemoShellSettings(ThemeManager.Theme == CrystalThemeVariant.Dark, SelectedIndex)));
            }
            catch
            {
                // Persistence is a convenience, never a startup or exit risk.
            }
        }

        private IEnumerable<DemoItem> GenerateDemoItems()
        {
            yield return CreatePage<ActionbarView>("Actionbar", "Actionbar", "A pop-up panel of context and batch actions with a selection counter, an appearance animation and closing by the Esc key.");
            yield return CreatePage<BadgeView, BadgeViewModel>("Badge", "Badge", "Compact status indicators and notification counters. Support a standalone mode (Badge), a wrapper (Badged) and attached properties through AdornerLayer (BadgeAssist).");
            yield return CreatePage<BannerView, BannerViewModel>("Banner", "Banner", "Information bars and system notifications with semantic colors, fill variants (Subtle, Filled, Outline), two layout types (Inline, Stacked), an action slot and closing.");
            yield return CreatePage<ButtonView>("Button", "Button", "Action buttons and toggles supporting semantic styles, the size grid and icon settings through ButtonAssist.");
            yield return CreatePage<CardView>("Card", "Card", "Surface container for grouping related content. Supports Header, Body and Footer sections, optional dividers, corner radius control (UniformCornerRadius), clipping of children to the outline (ClipContent) and elevation levels (ElevationAssist).");
            yield return CreatePage<ColorsView, ColorsViewModel>("Colors", "Colors", "The Crystal.UI color token system: semantic brushes, markup extensions PaletteBrush / DisplayPaletteBrush and adaptive palette scales for light and dark themes.");
            yield return CreatePage<DataGridView, DataGridViewModel>("DataGrid", "DataGrid", "Table with recycling virtualization, one-click editing (EnableEditBoxAssist), a built-in card header and footer, density modes (Density) and loading/empty data states.");
            yield return CreatePage<DialogHostView, DialogHostViewModel>("DialogHost", "DialogHost", "Modal container for showing dialogs over content. Supports routed commands OpenDialogCommand / CloseDialogCommand, the ready-made DialogHostControl and the asynchronous DialogHost.Show() call.");
            yield return CreatePage<DividerView>("Divider", "Divider", "Horizontal and vertical divider aligned to physical pixels, with support for text, icons, chips (Chip) and section headers.");
            yield return CreatePage<DrawerHostView>("DrawerHost", "DrawerHost", "Container of slide-out panels on all four sides (Left, Top, Right, Bottom). Supports a dimmed modal mode (Modal), a pushing mode (Standard) and built-in control commands.");
            yield return CreatePage<ElementCardView>("ElementCard", "ElementCard", "Plugin composite: a model element card — a header with name and type, semantic tags, parameters and actions in the footer (Card + Tag + Badge + Button).");
            yield return CreatePage<ExpanderView>("Expander", "Expander", "Collapsible content containers with smooth expand animation, icon and description support, header actions and automatic accordion grouping.");
            yield return CreatePage<GroupBoxView>("GroupBox", "GroupBox", "Container for logical grouping of content. Extended through GroupBoxAssist: supports an icon, a description, an action block (HeaderAction), a header divider and corner radius settings.");
            yield return CreatePage<InputView>("Input", "Input", "A unified input system of TextBox, PasswordBox and ComboBox: surface variants, sizes, icons, prefixes/suffixes, built-in search and semantic validation.");
            yield return CreatePage<ListViewView>("ListView", "ListView", "Lists and grid views (GridView) with a navigation selection indicator, item customization through ListViewAssist / ListViewItemAssist and built-in virtualization.");
            yield return CreatePage<MenuView>("Menu", "Menu", "Horizontal menu bars and context menus with nested levels, item descriptions, keyboard badges (Kbd), group headers and destructive actions.");
            yield return CreatePage<ModelBrowserView, ModelBrowserViewModel>("ModelBrowser", "ModelBrowser", "Plugin composite: the model browser — a category tree with cascading checkboxes and counters, search and a selection summary (Card + TextBox + TreeView + Tag).");
            yield return CreatePage<PackIconView, PackIconViewModel>("PackIcon", "PackIcon", "Lucide vector icons with lazy geometry caching (PackIcon), a markup extension ({PackIcon}) and semantic background containers (PackIconContainer).");
            yield return CreatePage<ProgressBarView, ProgressBarViewModel>("ProgressBar", "ProgressBar", "Linear and circular progress indicators, waiting spinners and a composite ProgressControl with a header, percentages and a cancel button.");
            yield return CreatePage<RulesEditorView, RulesEditorViewModel>("RulesEditor", "RulesEditor", "Plugin composite: a validation rules editor — enable switches, severity as a tag, adding and removing rules (Card + ListView + CheckBox Switch + Tag + Button).");
            yield return CreatePage<ScrollViewerView>("ScrollViewer", "ScrollViewer", "Customizable scroll container and ScrollBar with support for Overlay/Docked modes, auto-hide, edge dividers, horizontal scrolling with Shift+Wheel and scroll chaining control.");
            yield return CreatePage<SnackbarView, SnackbarViewModel>("Snackbar", "Snackbar", "Pop-up notifications (Toast / Snackbar) with message queue support (SnackbarMessageQueue), pause on hover, 4 surface styles and 7 semantic statuses.", ScrollBarVisibility.Disabled, ScrollBarVisibility.Disabled);
            yield return CreatePage<TabView, TabViewModel>("Tab", "Tab", "Navigation tabs supporting appearance variants (Underlined, Segmented, Pills), icons, counters, overflow scrolling and closing (including the middle mouse button).");
            yield return CreatePage<TagView>("Tag", "Tag", "Compact labels, status indicators and interactive chips (Filter / Action / Dismissible Chips) with 4 visual variants, 9 color schemes and extra content slots.");
            yield return CreatePage<TokensView, TokensViewModel>("Tokens", "Tokens", "Base design system constants: semantic surfaces and statuses, typography, spacing scale, control heights and a dynamic corner radius scale.");
            yield return CreatePage<ToggleView>("Toggle", "Toggle", "Selection and state toggling elements: standard checkboxes (CheckBox), switches (Crystal.SwitchCheckBox), radio buttons (RadioButton) and card selectors (CrystalCardRadioButton).");
            yield return CreatePage<ToolTipView>("ToolTip", "ToolTip", "Tooltips with compact (Compact) and rich (Rich) modes, hotkey badges (Shortcut), headers, icons and precise positioning through ToolTipAssist.");
            yield return CreatePage<TreeViewView, TreeViewViewModel>("TreeView", "TreeView", "Hierarchical tree with nesting guide lines, smooth expand animation, state icons, cascading checkboxes and two-way SelectedItem binding.");
            yield return CreatePage<WindowView, WindowViewModel>("Window", "Window", "Modal CrystalDialog and CrystalErrorDialog windows, the DialogHost overlay container, and control of the built-in Banner and Snackbar in CrystalWindow.");
        }

        private DemoItem CreatePage<TView>(
            string name,
            string? title = null,
            string? description = null,
            ScrollBarVisibility horizontalScrollBarVisibilityRequirement = ScrollBarVisibility.Disabled,
            ScrollBarVisibility verticalScrollBarVisibilityRequirement = ScrollBarVisibility.Auto)
            where TView : FrameworkElement
        {
            return new DemoItem(
                name,
                title,
                () => ActivatorUtilities.GetServiceOrCreateInstance<TView>(_services),
                description,
                horizontalScrollBarVisibilityRequirement,
                verticalScrollBarVisibilityRequirement);
        }

        private DemoItem CreatePage<TView, TViewModel>(
            string name,
            string? title = null,
            string? description = null,
            ScrollBarVisibility horizontalScrollBarVisibilityRequirement = ScrollBarVisibility.Disabled,
            ScrollBarVisibility verticalScrollBarVisibilityRequirement = ScrollBarVisibility.Auto)
            where TView : FrameworkElement
            where TViewModel : class
        {
            return new DemoItem(
                name,
                title, () =>
                {
                    var view = ActivatorUtilities.GetServiceOrCreateInstance<TView>(_services);
                    view.DataContext = ActivatorUtilities.GetServiceOrCreateInstance<TViewModel>(_services);

                    return view;
                },
                description,
                horizontalScrollBarVisibilityRequirement,
                verticalScrollBarVisibilityRequirement);
        }
    }
}