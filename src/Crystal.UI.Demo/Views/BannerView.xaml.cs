using System.Windows;

namespace Crystal.UI.Demo.Views
{
    public partial class BannerView
    {
        public BannerView()
        {
            InitializeComponent();
        }

        // Round-20 F20-UXW-03: the showcase actions give visible feedback instead
        // of being dead buttons; the banner content reports what just happened.
        private void OnBannerRefreshClick(object sender, RoutedEventArgs e)
            => SdkUpdateBanner.Content = "Checked just now \u2014 the update includes rendering fixes and memory consumption optimizations.";

        private void OnBannerDetailsClick(object sender, RoutedEventArgs e)
            => SdkUpdateBanner.Content = "The update includes rendering fixes and memory consumption optimizations. Changelog: rendering, memory, accessibility.";
    }
}