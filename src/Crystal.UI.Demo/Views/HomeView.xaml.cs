using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Demo.Views
{
    public partial class HomeView
    {
        private const string _gitHubPlaceholderUrl = "https://github.com/BIMSoftwareDev/crystal.ui";
        private const string _nuGetInstallCommand = "dotnet add package BIMSoftwareDev.Crystal.UI";

        private const string _appXamlSnippet =
            """
            <Application x:Class="Crystal.UI.Demo.App"
                         xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         xmlns:crystal="http://schemas.crystalui.dev/xaml">
                <Application.Resources>
                    <ResourceDictionary>
                        <ResourceDictionary.MergedDictionaries>
                            <crystal:CrystalTheme Theme="Light"
                                                  BaseRadius="6"
                                                  IncludeControls="True" />
                        </ResourceDictionary.MergedDictionaries>
                    </ResourceDictionary>
                </Application.Resources>
            </Application>
            """;

        private readonly DispatcherTimer _copyResetTimer;

        public HomeView()
        {
            InitializeComponent();

            QuickStartEditor.Text = _appXamlSnippet;

            _copyResetTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1.6)
            };
            _copyResetTimer.Tick += (_, _) =>
            {
                _copyResetTimer.Stop();
                NuGetButtonText.Text = _nuGetInstallCommand;
            };
        }

        private void OnOpenGitHubClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(_gitHubPlaceholderUrl)
                {
                    UseShellExecute = true
                });
            }
            catch
            {
                // Ignore a shell failure in isolated environments
            }
        }

        private void OnCopyNuGetClick(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(_nuGetInstallCommand);
            NuGetButtonText.Text = "Copied to the clipboard!";
            _copyResetTimer.Stop();
            _copyResetTimer.Start();
        }

        private void OnCopyAppXamlClick(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(_appXamlSnippet);
        }
    }
}