using System.Windows;

namespace Crystal.UI.Converters
{
    public sealed class InverseBooleanToVisibilityConverter() : BooleanConverter<Visibility>(Visibility.Collapsed, Visibility.Visible);
}