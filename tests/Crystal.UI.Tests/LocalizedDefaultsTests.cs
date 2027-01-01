using System.Globalization;
using System.Windows.Controls;
using Crystal.UI.Controls;
using Crystal.UI.Localization;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// The localized defaults (dialog captions, title, progress cancel text, action bar texts, the ComboBox search
/// hint and not-found text, the DataGrid empty text) are resolved when the control is created, not when the
/// library's types are initialized: a culture change made after the types were touched still reaches the next
/// dialog, dialog host, progress control, action bar, ComboBox and DataGrid.
/// </summary>
public class LocalizedDefaultsTests
{
    [Fact]
    public void Localized_defaults_follow_a_culture_change_made_after_the_types_are_initialized()
    {
        StaRunner.Run(() =>
        {
            var initial = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = new CultureInfo("en-US");

                // Touch every type (and its dependency property metadata) under English.
                _ = CrystalDialogBase.AcceptButtonLabelProperty;
                _ = CrystalDialogBase.RejectButtonLabelProperty;
                _ = CrystalDialogBase.CancelButtonLabelProperty;
                _ = CrystalErrorDialog.TitleProperty;
                _ = DialogHostControlBase.AcceptButtonLabelProperty;
                _ = DialogHostControlBase.RejectButtonLabelProperty;
                _ = DialogHostControlBase.CancelButtonLabelProperty;
                _ = ProgressControl.CancelButtonContentProperty;
                _ = Actionbar.SelectionStringFormatProperty;
                _ = Actionbar.CloseButtonToolTipProperty;
                _ = DataGridAssist.EmptyTextProperty;
                _ = ComboBoxAssist.SearchHintProperty;
                _ = ComboBoxAssist.NotFoundTextProperty;

                CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
                Assert.NotEqual("Accept", CrystalStrings.DialogAccept);

                var dialog = new CrystalDialog();
                var errorDialog = new CrystalErrorDialog();
                try
                {
                    Assert.Equal(CrystalStrings.DialogAccept, dialog.AcceptButtonLabel);
                    Assert.Equal(CrystalStrings.DialogReject, dialog.RejectButtonLabel);
                    Assert.Equal(CrystalStrings.DialogCancel, dialog.CancelButtonLabel);

                    Assert.Equal(CrystalStrings.DialogErrorTitle, errorDialog.Title);

                    // Round-28 F28-CMP-02: a whitespace-only title takes the localized
                    // default on every entry point (constructor and assignment), like ""/null.
                    var whitespaceDialog = new CrystalErrorDialog(" ", "message");
                    try
                    {
                        Assert.Equal(CrystalStrings.DialogErrorTitle, whitespaceDialog.Title);
                    }
                    finally
                    {
                        whitespaceDialog.Close();
                    }

                    errorDialog.Title = " ";
                    Assert.Equal(CrystalStrings.DialogErrorTitle, errorDialog.Title);
                    Assert.Equal(CrystalStrings.DialogClose, errorDialog.AcceptButtonLabel);
                    Assert.Equal(CrystalStrings.DialogReject, errorDialog.RejectButtonLabel);

                    // A null assigned by the application is coerced to the current culture's text as well.
                    dialog.AcceptButtonLabel = null;
                    Assert.Equal(CrystalStrings.DialogAccept, dialog.AcceptButtonLabel);
                }
                finally
                {
                    dialog.Close();
                    errorDialog.Close();
                }

                var host = new DialogHostControl();
                Assert.Equal(CrystalStrings.DialogAccept, host.AcceptButtonLabel);
                Assert.Equal(CrystalStrings.DialogReject, host.RejectButtonLabel);
                Assert.Equal(CrystalStrings.DialogCancel, host.CancelButtonLabel);

                var progress = new ProgressControl();

                // Round-12 F12-CMP-13: the DP default is null ("localized default", resolved
                // at the template part in the current culture) instead of a coerced string
                // frozen at construction time.
                Assert.Null(progress.CancelButtonContent);

                var actionbar = new Actionbar();
                Assert.Equal(CrystalStrings.ActionbarSelectionFormat, actionbar.SelectionStringFormat);
                Assert.Equal(CrystalStrings.ActionbarCloseButtonToolTip, actionbar.CloseButtonToolTip);

                var comboBox = new ComboBox();
                Assert.Equal(CrystalStrings.ComboBoxSearchHint, ComboBoxAssist.GetSearchHint(comboBox));
                Assert.Equal(CrystalStrings.ComboBoxNotFoundText, ComboBoxAssist.GetNotFoundText(comboBox));

                var grid = new DataGrid();
                Assert.Equal(CrystalStrings.DataGridEmptyText, DataGridAssist.GetEmptyText(grid));
            }
            finally
            {
                CultureInfo.CurrentUICulture = initial;
            }
        });
    }
}
