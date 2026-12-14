using System;
using System.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Параметры показа всплывающего уведомления в <see cref="SnackbarMessageQueue"/>.
    /// </summary>
    public sealed class SnackbarOptions
    {
        public SnackbarOptions(SnackbarKind kind = SnackbarKind.Default)
        {
            Kind = kind;
            Promote = kind is SnackbarKind.Error or SnackbarKind.Persistent;

            if (kind is SnackbarKind.Persistent or SnackbarKind.Loading)
            {
                Duration = Timeout.InfiniteTimeSpan;
            }

            if (kind == SnackbarKind.Persistent)
            {
                IsClosable = true;
            }
        }

        /// <summary>Семантический тип уведомления.</summary>
        public SnackbarKind Kind { get; set; }

        /// <summary>Необязательное переопределение визуального режима (Surface / Inverted / Subtle / Filled).</summary>
        public SnackbarAppearance? Appearance { get; set; }

        /// <summary>Необязательное переопределение позиции появления для конкретного сообщения.</summary>
        public SnackbarPlacement? Placement { get; set; }

        /// <summary>Необязательное переопределение оси выезда для конкретного сообщения.</summary>
        public SnackbarSlideDirection? SlideDirection { get; set; }

        /// <summary>Необязательный заголовок уведомления (верхняя полужирная строка в стиле shadcn ToastTitle).</summary>
        public object? Title { get; set; }

        /// <summary>Контент кнопки действия (например, «Отменить» или «Подробнее»).</summary>
        public object? ActionContent { get; set; }

        /// <summary>Обработчик нажатия на кнопку действия.</summary>
        public Action<object?>? ActionHandler { get; set; }

        /// <summary>Аргумент, передаваемый в <see cref="ActionHandler"/>.</summary>
        public object? ActionArgument { get; set; }

        /// <summary>Необязательное переопределение расположения кнопки действия.</summary>
        public SnackbarActionButtonPlacementMode? ActionPlacement { get; set; }

        /// <summary>Поместить сообщение в начало очереди перед обычными сообщениями.</summary>
        public bool Promote { get; set; }

        /// <summary>Всегда показывать сообщение, игнорируя фильтрацию дубликатов очереди.</summary>
        public bool AlwaysShow { get; set; }

        /// <summary>Показывать ли кнопку закрытия (крестик). Если <see langword="null"/> — берется настройка <see cref="Snackbar.IsClosable"/>.</summary>
        public bool? IsClosable { get; set; }

        /// <summary>Показывать ли иконку статуса. Если <see langword="null"/> — включается автоматически для статусных видов и при заданном <see cref="IconKind"/>.</summary>
        public bool? ShowIcon { get; set; }

        /// <summary>Пользовательская иконка <see cref="PackIconKind"/> вместо стандартной векторной иконки статуса.</summary>
        public PackIconKind? IconKind { get; set; }

        /// <summary>Затемнять и блокировать фон под уведомлением на время показа.</summary>
        public bool FadeBackground { get; set; }

        /// <summary>
        /// Длительность показа. <see langword="null"/> — длительность очереди по умолчанию;
        /// <see cref="Timeout.InfiniteTimeSpan"/> или <see cref="TimeSpan.MaxValue"/> — до ручного закрытия.
        /// </summary>
        public TimeSpan? Duration { get; set; }

        public SnackbarOptions WithAction(object actionContent, Action actionHandler)
        {
            if (actionContent is null)
                throw new ArgumentNullException(nameof(actionContent));

            if (actionHandler is null)
                throw new ArgumentNullException(nameof(actionHandler));

            ActionContent = actionContent;
            ActionHandler = _ => actionHandler();
            ActionArgument = null;
            return this;
        }

        public SnackbarOptions WithAction<TArgument>(object actionContent, Action<TArgument?> actionHandler, TArgument? argument)
        {
            if (actionContent is null)
                throw new ArgumentNullException(nameof(actionContent));

            if (actionHandler is null)
                throw new ArgumentNullException(nameof(actionHandler));

            ActionContent = actionContent;
            ActionHandler = raw => actionHandler(raw is TArgument typed ? typed : default);
            ActionArgument = argument;
            return this;
        }
    }
}