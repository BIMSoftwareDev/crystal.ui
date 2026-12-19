using System.Globalization;
using System.Resources;

namespace Crystal.UI.Localization;

/// <summary>
/// Library UI strings. The neutral resource is English (<c>Resources/Strings.resx</c>),
/// and Russian is supplied by the <c>Resources/Strings.ru.resx</c> satellite.
/// The language is chosen from <see cref="CultureInfo.CurrentUICulture"/>; if you override
/// the language in the application, the strings are picked up on the next read of a property.
/// </summary>
public static class CrystalStrings
{
    private const string _resourceBaseName = "Crystal.UI.Resources.Strings";
    private static readonly ResourceManager _resources = new(_resourceBaseName, typeof(CrystalStrings).Assembly);

    private static string Get(string key) =>
        _resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    /// <summary>Format of the "N selected" line in the Actionbar: <c>Selected: {0}</c>.</summary>
    public static string ActionbarSelectionFormat => Get("Actionbar.SelectionFormat");

    /// <summary>Tooltip of the "close" button in the Actionbar.</summary>
    public static string ActionbarCloseButtonToolTip => Get("Actionbar.CloseButtonToolTip");

    /// <summary>Placeholder of the search box in the drop-down list.</summary>
    public static string ComboBoxSearchHint => Get("ComboBox.SearchHint");

    /// <summary>Text shown when the filter found no items.</summary>
    public static string ComboBoxNotFoundText => Get("ComboBox.NotFoundText");

    /// <summary>Confirm button of the dialog ("OK").</summary>
    public static string DialogAccept => Get("Dialog.Accept");

    /// <summary>Reject button of the dialog ("No").</summary>
    public static string DialogReject => Get("Dialog.Reject");

    /// <summary>Cancel button of the dialog ("Cancel").</summary>
    public static string DialogCancel => Get("Dialog.Cancel");

    /// <summary>Confirm button in the confirmation dialog ("Confirm").</summary>
    public static string DialogConfirm => Get("Dialog.Confirm");

    /// <summary>Close button of the error dialog ("Close").</summary>
    public static string DialogClose => Get("Dialog.Close");

    /// <summary>Title of the error dialog ("Error").</summary>
    public static string DialogErrorTitle => Get("Dialog.ErrorTitle");

    /// <summary>Copy confirmation ("Copied").</summary>
    public static string DialogCopied => Get("Dialog.Copied");

    /// <summary>Copy-text button in the dialog ("Copy text").</summary>
    public static string DialogCopyText => Get("Dialog.CopyText");

    /// <summary>Tooltip of the copy button ("Copy text").</summary>
    public static string DialogCopyTextToolTip => Get("Dialog.CopyText.ToolTip");

    /// <summary>Text of the empty DataGrid table.</summary>
    public static string DataGridEmptyText => Get("DataGrid.EmptyText");

    /// <summary>Cancel button in the progress indicator.</summary>
    public static string ProgressCancel => Get("Progress.Cancel");

    /// <summary>Tooltip of the pin toggle in the window header while the window is not kept on top ("Keep the window on top").</summary>
    public static string WindowPinToolTip => Get("Window.PinToolTip");

    /// <summary>Tooltip of the pin toggle in the window header while the window is kept on top ("Stop keeping the window on top").</summary>
    public static string WindowUnpinToolTip => Get("Window.UnpinToolTip");
}
