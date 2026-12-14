using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public class DialogSession
    {
        internal DialogSession(DialogHost owner)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }

        private readonly DialogHost _owner;

        internal object? CloseParameter { get; set; }

        public bool IsEnded { get; internal set; }

        public object? Content => _owner.DialogContent;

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

        public void Close() => Close(null);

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