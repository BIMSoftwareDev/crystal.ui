namespace Crystal.UI.Controls
{
    /// <summary>
    /// Семантический тип всплывающего уведомления.
    /// </summary>
    public enum SnackbarKind
    {
        /// <summary>Нейтральное уведомление без статусного акцента.</summary>
        Default = 0,

        /// <summary>Информационное сообщение (синий акцент).</summary>
        Info = 1,

        /// <summary>Успешное действие (зеленый акцент).</summary>
        Success = 2,

        /// <summary>Предупреждение (янтарный/желтый акцент).</summary>
        Warning = 3,

        /// <summary>Ошибка (красный акцент, продвигается в начало очереди по умолчанию).</summary>
        Error = 4,

        /// <summary>Фоновая операция с анимированным индикатором загрузки (не закрывается по таймеру по умолчанию).</summary>
        Loading = 5,

        /// <summary>Уведомление, остающееся на экране до ручного закрытия.</summary>
        Persistent = 6
    }

    /// <summary>
    /// Визуальный стиль оформления поверхности <see cref="Snackbar"/>.
    /// </summary>
    public enum SnackbarAppearance
    {
        /// <summary>Карточка Popover с тонкой рамкой и цветной иконкой статуса (стиль shadcn/ui).</summary>
        Surface = 0,

        /// <summary>Контрастная инверсная поверхность (темная в Light-теме, светлая в Dark-теме).</summary>
        Inverted = 1,

        /// <summary>Мягкая тонированная подложка в цвет статуса.</summary>
        Subtle = 2,

        /// <summary>Насыщенная акцентная заливка в цвет статуса.</summary>
        Filled = 3
    }

    /// <summary>
    /// Позиция размещения <see cref="Snackbar"/> внутри контейнера.
    /// </summary>
    public enum SnackbarPlacement
    {
        BottomCenter = 0,
        BottomRight = 1,
        BottomLeft = 2,
        TopCenter = 3,
        TopRight = 4,
        TopLeft = 5,
        Center = 6
    }

    /// <summary>
    /// Ось выезда и скрытия <see cref="Snackbar"/>.
    /// </summary>
    public enum SnackbarSlideDirection
    {
        /// <summary>
        /// Автоматически от ближайшего края: TopCenter — сверху, BottomCenter — снизу,
        /// *Right — справа, *Left — слева, Center — мягкое масштабирование со сдвигом.
        /// </summary>
        Auto = 0,

        /// <summary>Всегда по вертикали (верхние позиции — сверху вниз, нижние — снизу вверх).</summary>
        Vertical = 1,

        /// <summary>Всегда по горизонтали (левые позиции — слева, остальные — справа).</summary>
        Horizontal = 2
    }

    /// <summary>
    /// Режим размещения кнопки действия внутри сообщения.
    /// </summary>
    public enum SnackbarActionButtonPlacementMode
    {
        /// <summary>Автоматически: в одну строку для коротких сообщений и на отдельной строке для объемных.</summary>
        Auto = 0,

        /// <summary>Всегда в одну строку справа от текста.</summary>
        Inline = 1,

        /// <summary>Всегда на отдельной нижней строке.</summary>
        SeparateLine = 2
    }
}