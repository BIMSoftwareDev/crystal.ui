using System.Windows;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converts <c>true</c> to <c>Collapsed</c> and <c>false</c> to <c>Visible</c>, the inverse of the usual boolean to visibility conversion.
    /// </summary>
    public sealed class InverseBooleanToVisibilityConverter() : BooleanConverter<Visibility>(Visibility.Collapsed, Visibility.Visible);
}