using System.Windows;

namespace Crystal.UI.Converters
{
    /// <summary>Converts <c>true</c> to <c>Visibility.Visible</c> and <c>false</c> to <c>Visibility.Collapsed</c>.</summary>
    public sealed class BooleanToVisibilityConverter() : BooleanConverter<Visibility>(Visibility.Visible, Visibility.Collapsed);
}