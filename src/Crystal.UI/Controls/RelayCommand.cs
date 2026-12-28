using System.Windows.Input;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a command that forwards execution and the check whether it can execute to the given delegates; the change notifications are taken from <c>CommandManager</c>.</summary>
    public class RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null) : ICommand
    {
        /// <summary>Occurs when the command manager suggests that the availability of the command may have changed.</summary>
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        /// <summary>Returns a value indicating whether the command can execute for the given parameter, which is true when no check was given.</summary>
        /// <param name="parameter">The command parameter passed by the bound control.</param>
        public bool CanExecute(object? parameter) => canExecute == null || canExecute(parameter);

        /// <summary>Invokes the execute delegate with the given parameter when the command can execute for it (round-20 F20-CMP-09).</summary>
        /// <param name="parameter">The command parameter passed by the bound control.</param>
        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
            {
                execute(parameter);
            }
        }

        /// <summary>Raises <c>CanExecuteChanged</c> through the global requery, so availability changes made outside input events reach bound controls (round-20 F20-CMP-09).</summary>
        public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
    }
}