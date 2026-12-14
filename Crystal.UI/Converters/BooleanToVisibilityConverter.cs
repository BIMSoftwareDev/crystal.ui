using System.Windows;

namespace Crystal.UI.Converters
{
    public sealed class BooleanToVisibilityConverter() : BooleanConverter<Visibility>(Visibility.Visible, Visibility.Collapsed);
}