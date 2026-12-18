namespace Crystal.UI.Controls
{
    /// <summary>
    /// Window that reacts to modal windows shown on top of it (dimming).
    /// </summary>
    public interface IModalHost
    {
        /// <summary>
        /// Enters modal mode. Disposing the result exits it. Supports nesting.
        /// </summary>
        IDisposable EnterModal();
    }
}