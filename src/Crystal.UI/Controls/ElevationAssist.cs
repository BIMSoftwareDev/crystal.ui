using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Effects;

namespace Crystal.UI.Controls
{
    public enum Elevation
    {
        None,
        Small,
        Medium,
        Large,
        Huge
    }

    internal static class ElevationInfo
    {
        private static readonly IDictionary<Elevation, DropShadowEffect?> _shadowsDictionary;

        static ElevationInfo()
        {
            const string shadowsUri = "pack://application:,,,/Crystal.UI;component/Themes/Tokens/Shadows.xaml";

            var resourceDictionary = new ResourceDictionary
            {
                Source = new Uri(shadowsUri, UriKind.Absolute)
            };

            _shadowsDictionary = new Dictionary<Elevation, DropShadowEffect?>
            {
                { Elevation.None, null },
                { Elevation.Small, resourceDictionary["Crystal.Shadow.Sm"] as DropShadowEffect },
                { Elevation.Medium, resourceDictionary["Crystal.Shadow.Md"] as DropShadowEffect },
                { Elevation.Large, resourceDictionary["Crystal.Shadow.Lg"] as DropShadowEffect },
                { Elevation.Huge, resourceDictionary["Crystal.Shadow.Xl"] as DropShadowEffect },
            };
        }

        public static DropShadowEffect? GetDropShadow(Elevation elevation) => _shadowsDictionary[elevation];
    }

    public static class ElevationAssist
    {
        #region Elevation

        public static readonly DependencyProperty ElevationProperty
            = DependencyProperty.RegisterAttached("Elevation", typeof(Elevation), typeof(ElevationAssist),
                new FrameworkPropertyMetadata(default(Elevation), FrameworkPropertyMetadataOptions.AffectsRender));

        public static void SetElevation(DependencyObject element, Elevation value) => element.SetValue(ElevationProperty, value);

        public static Elevation GetElevation(DependencyObject element) => (Elevation)element.GetValue(ElevationProperty);

        #endregion Elevation

        public static DropShadowEffect? GetDropShadow(Elevation elevation) => ElevationInfo.GetDropShadow(elevation);
    }

    public class ElevationMarginConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Elevation elevation && elevation != Elevation.None)
            {
                return new Thickness(ElevationInfo.GetDropShadow(elevation)!.BlurRadius);
            }

            return new Thickness(0);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ElevationRadiusConverter : IValueConverter
    {
        public double Multiplier { get; set; } = 1.0;

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Elevation elevation && elevation != Elevation.None)
            {
                return ElevationInfo.GetDropShadow(elevation)!.BlurRadius * Multiplier;
            }

            return 0;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}