namespace Crystal.UI.Controls
{
    public interface IHintProxy : IDisposable
    {
        bool IsLoaded { get; }

        bool IsVisible { get; }

        bool IsEmpty();

        bool IsFocused();

        event EventHandler? ContentChanged;

        event EventHandler? IsVisibleChanged;

        event EventHandler? Loaded;

        event EventHandler? FocusedChanged;
    }
}