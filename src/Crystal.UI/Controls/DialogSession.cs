using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Handle of a dialog that can be shown: lets the dialog content be swapped and closes the dialog with a result.</summary>
    public sealed class DialogSession
    {
        internal DialogSession(DialogHost owner)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }

        private readonly DialogHost _owner;

        internal object? CloseParameter { get; set; }

        /// <summary>Whether the dialog has already been closed; a closed session accepts neither content updates nor closing.</summary>
        public bool IsEnded { get; internal set; }

        /// <summary>Content currently shown inside the dialog.</summary>
        public object? Content => _owner.DialogContent;

        /// <summary>Replaces the content of the dialog while it is being shown.</summary>
        /// <param name="content">The content to show in the dialog.</param>
        public void UpdateContent(object? content)
        {
            if (IsEnded)
            {
                throw new InvalidOperationException("Dialog session has ended.");
            }

            _owner.AssertTargetableContent();
            _owner.DialogContent = content;
            _owner.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(_owner.FocusPopup));
        }

        /// <summary>Closes the dialog without a result.</summary>
        public void Close() => Close(null);

        /// <summary>Closes the dialog and hands the given result to whoever awaited it.</summary>
        /// <param name="parameter">The result handed to whoever awaited the dialog.</param>
        public void Close(object? parameter)
        {
            if (IsEnded)
            {
                throw new InvalidOperationException("Dialog session has ended.");
            }

            _owner.InternalClose(parameter);
        }
    }
}