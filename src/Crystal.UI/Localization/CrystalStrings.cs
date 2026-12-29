using System.Globalization;
using System.Resources;

namespace Crystal.UI.Localization;

/// <summary>
/// Library UI strings. The neutral resource is English (<c>Resources/Strings.resx</c>);
/// the other 20 supported languages are supplied by <c>Strings.&lt;culture&gt;.resx</c> satellites.
/// The language is chosen from <see cref="CultureInfo.CurrentUICulture"/>; if you override
/// the language in the application, the strings are picked up on the next read of a property.
/// Numbers, percents, dates and search folding follow <see cref="CultureInfo.CurrentCulture"/>
/// (or the binding culture), so set CurrentCulture to the same culture for a single-locale UI;
/// see docs/LOCALIZATION.md, Choosing the language (round-21 F21-I18N-02).
/// Values already captured into a template or a coerced dependency-property default are not
/// re-read on an idle culture switch (round-14 accepted freeze; see docs/LOCALIZATION.md).
/// </summary>
public static class CrystalStrings
{
    private const string _resourceBaseName = "Crystal.UI.Resources.Strings";
    private static readonly ResourceManager _resources = new(_resourceBaseName, typeof(CrystalStrings).Assembly);

    internal static string Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("CrystalStrings key must not be null or whitespace.", nameof(key));

        var value = _resources.GetString(key, CultureInfo.CurrentUICulture);
        if (value is null)
        {
            // A missing neutral key is a programming error (property/key mismatch), not a
            // user-facing state: fail loud in every configuration (round-16 F16-I18N-03)
            // instead of leaking the key name to end users and screen readers in Release
            // builds. LocalizationTests pin every property value against the neutral key set.
            throw new InvalidOperationException(
                $"Crystal.UI: no neutral resource for key '{key}'; the property/key pairing is a programming error (LocalizationTests pin every property against the neutral key set).");
        }

        return value;
    }

    /// <summary>Format of the "N selected" line in the Actionbar: <c>Selected: {0}</c>.</summary>
    public static string ActionbarSelectionFormat => Get("Actionbar.SelectionFormat");

    /// <summary>Tooltip of the "close" button in the Actionbar.</summary>
    public static string ActionbarCloseButtonToolTip => Get("Actionbar.CloseButtonToolTip");

    /// <summary>Automation name of the Banner close button ("Close banner").</summary>
    public static string BannerClose => Get("Banner.Close");

    /// <summary>Automation-name format joining a banner header and content ("{0}: {1}").</summary>
    public static string BannerNameFormat => Get("Banner.NameFormat");

    /// <summary>Placeholder of the search box in the drop-down list.</summary>
    public static string ComboBoxSearchHint => Get("ComboBox.SearchHint");
    /// <summary>Automation name of the ComboBox search text box ("Search").</summary>
    public static string ComboBoxSearchTextBox => Get("ComboBox.SearchTextBox");


    /// <summary>Text shown when the filter found no items.</summary>
    public static string ComboBoxNotFoundText => Get("ComboBox.NotFoundText");

    /// <summary>Confirm button of the dialog ("Accept").</summary>
    public static string DialogAccept => Get("Dialog.Accept");

    /// <summary>Gets the same string as <see cref="DialogAccept"/> (obsolete alias, removal in 2.0).</summary>
    [System.Obsolete("Use DialogAccept instead. Removal in 2.0.")]
    public static string DialogConfirm => DialogAccept;

    /// <summary>Reject button of the dialog ("No").</summary>
    public static string DialogReject => Get("Dialog.Reject");

    /// <summary>Cancel button of the dialog ("Cancel").</summary>
    public static string DialogCancel => Get("Dialog.Cancel");


    /// <summary>Close button of the error dialog ("Close").</summary>
    public static string DialogClose => Get("Dialog.Close");
    /// <summary>Text of the snackbar close command ("Close snackbar").</summary>
    public static string SnackbarCloseCommand => Get("Snackbar.CloseCommand");

    /// <summary>Fallback automation name for a rail item without a label or a meaningful icon name: <c>Navigation item {0} of {1}</c> (round-13 F13-A11Y-01).</summary>
    public static string NavigationRailItem => Get("Navigation.RailItem");

    /// <summary>Title of the error dialog ("Error").</summary>
    public static string DialogErrorTitle => Get("Dialog.ErrorTitle");

    /// <summary>Copy confirmation ("Copied").</summary>
    public static string DialogCopied => Get("Dialog.Copied");

    /// <summary>Copy-text button in the dialog ("Copy text").</summary>
    public static string DialogCopyText => Get("Dialog.CopyText");

    /// <summary>Gets the same string as <see cref="DialogCopyText"/> (obsolete alias, removal in 2.0).</summary>
    [System.Obsolete("Use DialogCopyText instead. Removal in 2.0.")]
    public static string DialogCopyTextToolTip => DialogCopyText;

    /// <summary>Gets the same string as <see cref="DialogCopyText"/> (obsolete alias, removal in 2.0).</summary>
    [System.Obsolete("Use DialogCopyText instead. Removal in 2.0.")]
    public static string DialogCopyDetails => DialogCopyText;


    /// <summary>Text of the empty DataGrid table.</summary>
    public static string DataGridEmptyText => Get("DataGrid.EmptyText");

    /// <summary>Gets the localized "select all" name of the DataGrid corner button.</summary>
    public static string DataGridSelectAll => Get("DataGrid.SelectAll");

    /// <summary>Cancel button in the progress indicator.</summary>
    public static string ProgressCancel => Get("Progress.Cancel");

    /// <summary>Tooltip of the pin toggle in the window header while the window is not kept on top ("Keep on top").</summary>
    public static string WindowPinToolTip => Get("Window.PinToolTip");

    /// <summary>Tooltip of the pin toggle in the window header while the window is kept on top ("Remove from top").</summary>
    public static string WindowUnpinToolTip => Get("Window.UnpinToolTip");

    /// <summary>Stable screen-reader name of the pin toggle in the window header ("Pin window"), in both topmost states.</summary>
    public static string WindowPinName => Get("Window.PinName");

    /// <summary>Screen-reader name of the clear button inside a text input ("Clear").</summary>
    public static string ControlClear => Get("Control.Clear");

    /// <summary>Screen-reader name of the clear button of the ComboBox search box ("Clear search").</summary>
    public static string ComboBoxClearSearch => Get("ComboBox.ClearSearch");
    /// <summary>Default automation name of the icon-only PopupBox toggle ("More actions").</summary>
    public static string PopupBoxMoreActions => Get("PopupBox.MoreActions");


    /// <summary>Screen-reader name of the password reveal button ("Show password").</summary>
    public static string PasswordBoxShowPassword => Get("PasswordBox.ShowPassword");
    /// <summary>Screen-reader name of the password reveal button ("Hide password").</summary>
    public static string PasswordBoxHidePassword => Get("PasswordBox.HidePassword");

    /// <summary>Screen-reader name of the close button of a snackbar message ("Dismiss"). Retained for source compatibility: the snackbar close button speaks <see cref="SnackbarCloseCommand" />, and this property is scheduled for removal in 2.0 (round-20 F20-I18N-01).</summary>
    [System.Obsolete("Use SnackbarCloseCommand instead. Removal in 2.0.")]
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

    /// <summary>Gets the format of the text box character counter ("{0} / {1}": current length, maximum length).</summary>
    public static string TextBoxCharacterCounterFormat => Get("TextBox.CharacterCounterFormat");
}
