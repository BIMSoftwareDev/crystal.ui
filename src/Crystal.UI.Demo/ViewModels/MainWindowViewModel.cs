using Crystal.UI.Demo.Models;
using Crystal.UI.Demo.Views;
using Crystal.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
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

            DemoItems =
            [
                CreatePage<HomeView>("Home"),
                .. GenerateDemoItems(),
            ];

            HomeCommand = new DelegateCommand(() => SelectedIndex = 0);
            MovePrevCommand = new DelegateCommand(() => SelectedIndex--, () => SelectedIndex > 0);
            MoveNextCommand = new DelegateCommand(() => SelectedIndex++, () => SelectedIndex < DemoItems.Count - 1);

            if (DemoItems.Count > 0)
                SelectedItem = DemoItems.First();
        }

        #region Поля

        private readonly IServiceProvider _services;
        private DemoItem? _selectedItem;
        private int _selectedIndex;

        #endregion Поля

        #region Свойства

        public ObservableCollection<DemoItem> DemoItems { get; }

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
        }

        #endregion Свойства

        #region Команды

        public DelegateCommand HomeCommand { get; }
        public DelegateCommand MovePrevCommand { get; }
        public DelegateCommand MoveNextCommand { get; }

        #endregion Команды

        private IEnumerable<DemoItem> GenerateDemoItems()
        {
            yield return CreatePage<ActionbarView>("Actionbar", "Actionbar", "Всплывающая панель контекстных и пакетных действий со счётчиком выбора, анимацией появления и закрытием по клавише Esc.");
            yield return CreatePage<BadgeView, BadgeViewModel>("Badge", "Badge", "Компактные индикаторы статуса и счётчики уведомлений. Поддерживают автономный режим (Badge), обёртку (Badged) и прикрепляемые свойства через AdornerLayer (BadgeAssist).");
            yield return CreatePage<BannerView, BannerViewModel>("Banner", "Banner", "Информационные полосы и системные уведомления с поддержкой семантических цветов, вариантов заливки (Subtle, Filled, Outline), двух типов вёрстки (Inline, Stacked), слота действий и закрытия.");
            yield return CreatePage<ButtonView>("Button", "Button", "Кнопки действий и переключатели с поддержкой семантических стилей, размерной сетки и настройки иконок через ButtonAssist.");
            yield return CreatePage<CardView>("Card", "Card", "Контейнер поверхности для группировки связанного контента. Поддерживает секции Header, Body и Footer, опциональные разделители, управление скруглением (UniformCornerRadius), обрезку вложений по контуру (ClipContent) и уровни тени (ElevationAssist).");
            yield return CreatePage<ColorsView, ColorsViewModel>("Colors", "Colors", "Система цветовых токенов Crystal UI: семантические кисти, расширения разметки PaletteBrush / DisplayPaletteBrush и адаптивные шкалы палитры для светлой и тёмной тем.");
            yield return CreatePage<DataGridView, DataGridViewModel>("DataGrid", "DataGrid", "Таблица с Recycling-виртуализацией, редактированием в 1 клик (EnableEditBoxAssist), встроенной шапкой и подвалом карточки, режимами плотности (Density) и состояниями загрузки/пустых данных.");
            yield return CreatePage<DialogHostView, DialogHostViewModel>("DialogHost", "DialogHost", "Модальный контейнер для отображения диалогов поверх контента. Поддерживает маршрутизируемые команды OpenDialogCommand / CloseDialogCommand, готовый контрол DialogHostControl и асинхронный вызов DialogHost.Show().");
            yield return CreatePage<DividerView>("Divider", "Divider", "Горизонтальный и вертикальный разделитель с выравниванием по физическим пикселям, поддержкой текста, иконок, капсул (Chip) и заголовков секций.");
            yield return CreatePage<DrawerHostView>("DrawerHost", "DrawerHost", "Контейнер выдвижных панелей по четырём сторонам (Left, Top, Right, Bottom). Поддерживает модальный режим с затемнением (Modal), сдвигающий режим (Standard) и встроенные команды управления.");
            yield return CreatePage<ElementCardView>("ElementCard", "ElementCard", "Композит для плагина: карточка элемента модели — шапка с именем и типом, семантические теги, параметры и действия в подвале (Card + Tag + Badge + Button).");
            yield return CreatePage<ExpanderView>("Expander", "Expander", "Сворачиваемые контейнеры контента с плавной анимацией раскрытия, поддержкой иконок, описаний, действий в шапке и автоматической группировкой в аккордеон.");
            yield return CreatePage<GroupBoxView>("GroupBox", "GroupBox", "Контейнер для логической группировки контента. Расширяется через GroupBoxAssist: поддерживает иконку, описание, блок действий (HeaderAction), разделитель шапки и настройку скруглений.");
            yield return CreatePage<InputView>("Input", "Input", "Единая система полей ввода TextBox, PasswordBox и ComboBox: варианты поверхностей, размеры, иконки, префиксы/суффиксы, встроенный поиск и семантическая валидация.");
            yield return CreatePage<ListViewView>("ListView", "ListView", "Списки и табличные представления (GridView) с поддержкой навигационного индикатора выбора, кастомизацией элементов через ListViewAssist / ListViewItemAssist и встроенной виртуализацией.");
            yield return CreatePage<MenuView>("Menu", "Menu", "Горизонтальные панели меню и контекстные меню с поддержкой вложенных уровней, описаний пунктов, клавиатурных бейджей (Kbd), заголовков групп и деструктивных действий.");
            yield return CreatePage<ModelBrowserView, ModelBrowserViewModel>("ModelBrowser", "ModelBrowser", "Композит для плагина: браузер модели — дерево категорий с каскадными чекбоксами и счётчиками, поиск и сводка отбора (Card + TextBox + TreeView + Tag).");
            yield return CreatePage<PackIconView, PackIconViewModel>("PackIcon", "PackIcon", "Векторные иконки Lucide с ленивым кэшированием геометрии (PackIcon), расширением разметки ({PackIcon}) и семантическими контейнерами-подложками (PackIconContainer).");
            yield return CreatePage<ProgressBarView, ProgressBarViewModel>("ProgressBar", "ProgressBar", "Линейные и круговые индикаторы выполнения, спиннеры ожидания и составной компонент ProgressControl с заголовком, процентами и кнопкой отмены.");
            yield return CreatePage<RulesEditorView, RulesEditorViewModel>("RulesEditor", "RulesEditor", "Композит для плагина: редактор правил проверки — тумблеры включения, серьёзность тегом, добавление и удаление правил (Card + ListView + CheckBox Switch + Tag + Button).");
            yield return CreatePage<ScrollViewerView>("ScrollViewer", "ScrollViewer", "Кастомизируемый контейнер прокрутки и полосы ScrollBar с поддержкой режимов Overlay/Docked, автоскрытия, разделителей границ, горизонтального скролла Shift+Wheel и управления цепочкой прокрутки.");
            yield return CreatePage<SnackbarView, SnackbarViewModel>("Snackbar", "Snackbar", "Всплывающие уведомления (Toast / Snackbar) с поддержкой очереди сообщений SnackbarMessageQueue, паузы при наведении курсора, 4 стилей поверхности и 7 семантических статусов.", ScrollBarVisibility.Disabled, ScrollBarVisibility.Disabled);
            yield return CreatePage<TabView, TabViewModel>("Tab", "Tab", "Навигационные вкладки с поддержкой вариантов оформления (Underlined, Segmented, Pills), иконок, счётчиков, прокрутки переполнения и закрытия (включая среднюю кнопку мыши).");
            yield return CreatePage<TagView>("Tag", "Tag", "Компактные метки, статусные индикаторы и интерактивные чипы (Filter / Action / Dismissible Chips) с поддержкой 4 визуальных вариантов, 9 цветовых схем и дополнительных слотов контента.");
            yield return CreatePage<TokensView, TokensViewModel>("Tokens", "Tokens", "Базовые константы дизайн-системы: семантические поверхности и статусы, типографика, шкала отступов, высоты контролов и динамическая шкала скруглений.");
            yield return CreatePage<ToggleView>("Toggle", "Toggle", "Элементы выбора и переключения состояний: стандартные флажки (CheckBox), тумблеры (Crystal.SwitchCheckBox), радиокнопки (RadioButton) и карточные селекторы (CrystalCardRadioButton).");
            yield return CreatePage<ToolTipView>("ToolTip", "ToolTip", "Всплывающие подсказки с поддержкой компактного (Compact) и расширенного (Rich) режимов, бейджей горячих клавиш (Shortcut), заголовков, иконок и точного позиционирования через ToolTipAssist.");
            yield return CreatePage<TreeViewView, TreeViewViewModel>("TreeView", "TreeView", "Иерархическое дерево с направляющими линиями вложенности, плавной анимацией раскрытия, иконками состояний, каскадными чекбоксами и двусторонней привязкой SelectedItem.");
            yield return CreatePage<WindowView, WindowViewModel>("Window", "Window", "Модальные окна CrystalDialog и CrystalErrorDialog, оверлейный контейнер DialogHost, а также управление встроенным Banner и Snackbar в CrystalWindow.");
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