using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Вид встроенного индикатора раскрытия <see cref="Expander"/>.
    /// </summary>
    public enum ExpanderToggleKind
    {
        /// <summary>Поворачивающийся шеврон.</summary>
        Chevron = 0,

        /// <summary>Плавная смена значков Plus / Minus.</summary>
        PlusMinus = 1,

        /// <summary>Без индикатора.</summary>
        None = 2
    }

    /// <summary>
    /// Расположение индикатора раскрытия в горизонтальной шапке <see cref="Expander"/>.
    /// </summary>
    public enum ExpanderTogglePlacement
    {
        /// <summary>Прижат к правому краю шапки (по умолчанию).</summary>
        Right = 0,

        /// <summary>Слева перед иконкой и заголовком (стиль дерева / инспектора свойств).</summary>
        Left = 1,

        /// <summary>Сразу после текста заголовка.</summary>
        Inline = 2
    }

    /// <summary>
    /// Присоединённые свойства для настройки внешнего вида, слотов шапки, анимации и группировки <see cref="Expander"/>.
    /// </summary>
    public static partial class ExpanderAssist
    {
        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly Thickness _defaultHorizontalHeaderPadding = new(12, 8, 12, 8);
        private static readonly Thickness _defaultVerticalHeaderPadding = new(8, 12, 8, 12);
        private static readonly Duration _defaultAnimationDuration = new(TimeSpan.FromMilliseconds(200));

        [ThreadStatic]
        private static Dictionary<string, List<WeakReference<Expander>>>? _accordionGroups;



    }
}