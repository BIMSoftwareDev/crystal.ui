using Crystal.UI.Controls;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// The header pin toggle: <c>ShowPinButton</c> is opt-in and the toggle is bound to <c>Window.Topmost</c>.
/// </summary>
public class CrystalWindowHeaderTests
{
    [Fact]
    public void ShowPinButton_is_off_by_default_and_can_be_enabled()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            try
            {
                Assert.False(window.ShowPinButton);
                Assert.False(window.Topmost);

                window.ShowPinButton = true;
                Assert.True(window.ShowPinButton);

                window.Topmost = true;
                Assert.True(window.Topmost);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
