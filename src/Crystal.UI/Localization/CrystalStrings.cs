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

    internal static string Get(string key) =>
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

    /// <summary>Screen-reader name of the clear button inside a text input ("Clear").</summary>
    public static string ControlClear => Get("Control.Clear");

    /// <summary>Screen-reader name of the clear button of the ComboBox search box ("Clear search").</summary>
    public static string ComboBoxClearSearch => Get("ComboBox.ClearSearch");

    /// <summary>Screen-reader name of the copy-details button of a dialog ("Copy details").</summary>
    public static string DialogCopyDetails => Get("Dialog.CopyDetails");

    /// <summary>Screen-reader name of the password reveal button ("Show password").</summary>
    public static string PasswordBoxShowPassword => Get("PasswordBox.ShowPassword");

    /// <summary>Screen-reader name of the close button of a snackbar message ("Dismiss").</summary>
    public static string SnackbarDismiss => Get("Snackbar.Dismiss");

    /// <summary>Screen-reader name of the close button of a tab ("Close tab").</summary>
    public static string TabCloseTab => Get("Tab.CloseTab");

    /// <summary>Screen-reader name of the scroll-backwards button of the tab strip ("Scroll tabs backward").</summary>
    public static string TabScrollBackward => Get("Tab.ScrollBackward");

    /// <summary>Screen-reader name of the scroll-forwards button of the tab strip ("Scroll tabs forward").</summary>
    public static string TabScrollForward => Get("Tab.ScrollForward");

    /// <summary>Screen-reader name of the add-tab button of the tab strip ("New tab").</summary>
    public static string TabNewTab => Get("Tab.NewTab");

    /// <summary>Screen-reader name of the minimize button of the window header ("Minimize").</summary>
    public static string WindowMinimize => Get("Window.Minimize");

    /// <summary>Screen-reader name of the maximize button of the window header ("Maximize").</summary>
    public static string WindowMaximize => Get("Window.Maximize");

    /// <summary>Screen-reader name of the restore button of the window header ("Restore").</summary>
    public static string WindowRestore => Get("Window.Restore");

    /// <summary>Screen-reader name of the close button of the window header ("Close window").</summary>
    public static string WindowClose => Get("Window.Close");

    /// <summary>Screen-reader name of the close button of a Tag ("Remove").</summary>
    public static string TagRemove => Get("Tag.Remove");
}
