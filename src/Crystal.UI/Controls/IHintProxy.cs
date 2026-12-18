namespace Crystal.UI.Controls
{
    /// <summary>Exposes the state of a text input control that the hint and label layer of its template observes.</summary>
    public interface IHintProxy : IDisposable
    {
        /// <summary>Gets a value indicating whether the control has been loaded into the visual tree.</summary>
        bool IsLoaded { get; }

        /// <summary>Gets a value indicating whether the control is visible.</summary>
        bool IsVisible { get; }

        /// <summary>Returns a value indicating whether the text of the control is empty.</summary>
        bool IsEmpty();

        /// <summary>Returns a value indicating whether the control has the keyboard focus.</summary>
        bool IsFocused();

        /// <summary>Occurs when the text of the control changes.</summary>
        event EventHandler? ContentChanged;

        /// <summary>Occurs when the visibility of the control changes.</summary>
        event EventHandler? IsVisibleChanged;

        /// <summary>Occurs when the control has been loaded into the visual tree.</summary>
        event EventHandler? Loaded;

        /// <summary>Occurs when the keyboard focus of the control changes.</summary>
        event EventHandler? FocusedChanged;
    }
}