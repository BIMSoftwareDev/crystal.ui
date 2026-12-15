namespace Crystal.UI.Controls
{
    /// <summary>
    /// Окно, которое реагирует на показ модальных окон поверх себя (затемнение).
    /// </summary>
    public interface IModalHost
    {
        /// <summary>
        /// Входит в модальный режим. Dispose результата — выход. Поддерживает вложенность.
        /// </summary>
        IDisposable EnterModal();
    }
}