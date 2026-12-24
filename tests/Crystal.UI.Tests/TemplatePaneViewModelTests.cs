#if CRYSTAL_GOLDENS // the net8-only compilation unit: TemplateHost is referenced on net8.0-windows alone
using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Execution-level facts for the template pane ViewModel validation (round-11 F11-CON-01:
/// the inverted finite check shipped in the 1.13.0/1.14.0 templates because no test ever
/// executed the validation). The pure rules themselves are pinned by the plain-net8.0
/// suite in tests/Crystal.UI.LogicTests; these facts pin the ViewModel wiring
/// (validation gate, normalized display, fail-fast collect) on windows-latest.
/// </summary>
public class TemplatePaneViewModelTests
{
    [Fact]
    public void Valid_tolerance_passes_validation_and_is_shown_back_normalized()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = "10.50" };

            Assert.True(viewModel.TryValidateInput());
            Assert.Equal("10.5", viewModel.Tolerance);
            Assert.Equal(10.5, viewModel.CaptureInput().Tolerance);
        });
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-1")]
    [InlineData("not-a-number")]
    public void Invalid_tolerance_fails_validation(string tolerance)
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = tolerance };

            Assert.False(viewModel.TryValidateInput());
            Assert.Equal("Invalid tolerance", viewModel.Status);
        });
    }

    [Fact]
    public void CaptureInput_throws_for_an_unvalidated_invalid_tolerance()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = "NaN" };

            Assert.Throws<InvalidOperationException>(() => viewModel.CaptureInput());
        });
    }
}
#endif
