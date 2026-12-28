using System;
using System.Windows.Input;
using Crystal.UI.Controls;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-20 F20-CMP-09: RelayCommand.Execute honors CanExecute for direct
/// callers, and RaiseCanExecuteChanged requeries bound controls.</summary>
public class RelayCommandTests
{
    [Fact]
    public void Execute_does_not_run_when_can_execute_is_false()
    {
        var executions = 0;
        var command = new RelayCommand(_ => executions++, _ => false);

        command.Execute(null);

        Assert.Equal(0, executions);
    }

    [Fact]
    public void Execute_runs_when_can_execute_is_true_or_absent()
    {
        var executions = 0;
        new RelayCommand(_ => executions++).Execute(null);
        new RelayCommand(_ => executions++, _ => true).Execute(null);

        Assert.Equal(2, executions);
    }

    [Fact]
    public void Raise_can_execute_changed_requeries()
    {
        StaRunner.Run(() =>
        {
            var raised = 0;
            EventHandler handler = (_, _) => raised++;
            CommandManager.RequerySuggested += handler;
            try
            {
                new RelayCommand(_ => { }).RaiseCanExecuteChanged();
                Assert.True(raised >= 1, "RaiseCanExecuteChanged must invalidate the global requery");
            }
            finally
            {
                CommandManager.RequerySuggested -= handler;
            }
        });
    }
}
