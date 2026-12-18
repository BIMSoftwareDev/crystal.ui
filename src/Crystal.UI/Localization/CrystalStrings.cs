using System.Globalization;
using System.Resources;

namespace Crystal.UI.Localization;

/// <summary>
/// Строки интерфейса библиотеки. Нейтральный ресурс — русский (поведение по умолчанию
/// сохранено), английский поставляется сателлитом <c>Resources/Strings.en.resx</c>.
/// Язык выбирается по <see cref="CultureInfo.CurrentUICulture"/>; если переопределить
/// язык в приложении, строки подхватятся при следующем чтении свойства.
/// </summary>
public static class CrystalStrings
{
    private const string _resourceBaseName = "Crystal.UI.Resources.Strings";
    private static readonly ResourceManager _resources = new(_resourceBaseName, typeof(CrystalStrings).Assembly);

    private static string Get(string key) =>
        _resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    /// <summary>Формат строки «выбрано N» в Actionbar: <c>Выбрано: {0}</c>.</summary>
    public static string ActionbarSelectionFormat => Get("Actionbar.SelectionFormat");

    /// <summary>Подсказка кнопки «закрыть» в Actionbar.</summary>
    public static string ActionbarCloseButtonToolTip => Get("Actionbar.CloseButtonToolTip");

    /// <summary>Подсказка строки поиска в выпадающем списке.</summary>
    public static string ComboBoxSearchHint => Get("ComboBox.SearchHint");

    /// <summary>Текст, когда фильтр не нашёл ни одного элемента.</summary>
    public static string ComboBoxNotFoundText => Get("ComboBox.NotFoundText");

    /// <summary>Кнопка подтверждения диалога («Принять»).</summary>
    public static string DialogAccept => Get("Dialog.Accept");

    /// <summary>Кнопка отклонения диалога («Нет»).</summary>
    public static string DialogReject => Get("Dialog.Reject");

    /// <summary>Кнопка отмены диалога («Отмена»).</summary>
    public static string DialogCancel => Get("Dialog.Cancel");

    /// <summary>Кнопка подтверждения в диалоге подтверждения («Подтвердить»).</summary>
    public static string DialogConfirm => Get("Dialog.Confirm");

    /// <summary>Кнопка закрытия диалога ошибки («Закрыть»).</summary>
    public static string DialogClose => Get("Dialog.Close");

    /// <summary>Заголовок диалога ошибки («Ошибка»).</summary>
    public static string DialogErrorTitle => Get("Dialog.ErrorTitle");

    /// <summary>Подтверждение копирования («Скопировано»).</summary>
    public static string DialogCopied => Get("Dialog.Copied");

    /// <summary>Кнопка копирования текста в диалоге («Копировать текст»).</summary>
    public static string DialogCopyText => Get("Dialog.CopyText");

    /// <summary>Подсказка кнопки копирования («Скопировать текст»).</summary>
    public static string DialogCopyTextToolTip => Get("Dialog.CopyText.ToolTip");

    /// <summary>Текст пустой таблицы DataGrid.</summary>
    public static string DataGridEmptyText => Get("DataGrid.EmptyText");

    /// <summary>Кнопка отмены в индикаторе прогресса.</summary>
    public static string ProgressCancel => Get("Progress.Cancel");
}
