using Crystal.UI.Controls;
using System.Runtime.CompilerServices;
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

        private static readonly ConditionalWeakTable<FrameworkElement, ToolTipFallback> _toolTipFallbacks = new();

        private sealed class ToolTipFallback
        {
            public object? OriginalToolTip;
            public bool Captured;
            public DispatcherTimer RestoreTimer { get; } = new() { Interval = TimeSpan.FromSeconds(3.0) };
        }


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

        // Round-20 F20-UXW-07: one feedback path for shell actions (window snackbar).
        // Round-24 F24-UXW-02: without a CrystalWindow shell the message lands on the
        // triggering element as a tooltip instead of vanishing silently.
        private void ShowDemoFeedback(string message, FrameworkElement? source = null)
        {
            if ((Window.GetWindow(this) as CrystalWindow) is { } window)
            {
                window.ShowSnackbar(message);
                return;
            }

            if (source is not null)
            {
                // Round-25 F25-UXW-03: keep the element own ToolTip safe across the
                // fallback: remember it once and restore it after the feedback shows,
                // instead of overwriting it permanently (Browse button shape).
                var holder = _toolTipFallbacks.GetValue(source, static _ => new ToolTipFallback());
                if (!holder.Captured)
                {
                    holder.OriginalToolTip = source.ToolTip;
                    holder.Captured = true;
                }

                source.ToolTip = message;
                holder.RestoreTimer.Stop();
                holder.RestoreTimer.Tick -= RestoreToolTip;
                holder.RestoreTimer.Tick += RestoreToolTip;
                holder.RestoreTimer.Start();

                void RestoreToolTip(object? sender, EventArgs e)
                {
                    holder.RestoreTimer.Stop();
                    holder.RestoreTimer.Tick -= RestoreToolTip;
                    source.ToolTip = holder.OriginalToolTip;
                }
            }
        }

        // Round-22 F22-UXW-04: the landing page links into the catalogue by opening
        // the shell drawer. Round-23 F23-UXW-04: drive the drawer from the shell
        // view model (the DataContext inherited here, or on the host window) instead
        // of visual-tree spelunking, and fail visibly like the sibling hero actions
        // when no shell view model is reachable (standalone host, round-24 F24-UXW-02).
        private void OnBrowseComponentsClick(object sender, RoutedEventArgs e)
        {
            var viewModel = DataContext as Crystal.UI.Demo.ViewModels.MainWindowViewModel
                ?? Window.GetWindow(this)?.DataContext as Crystal.UI.Demo.ViewModels.MainWindowViewModel;
            if (viewModel is not null)
            {
                viewModel.IsDrawerOpen = true;
                return;
            }

            ShowDemoFeedback("Navigation drawer unavailable in this host.", sender as FrameworkElement);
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
                ShowDemoFeedback("Could not open GitHub in a browser.", sender as FrameworkElement);
            }
        }

        private void OnCopyNuGetClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(_nuGetInstallCommand);
            }
            catch
            {
                ShowDemoFeedback("The clipboard is unavailable right now.", sender as FrameworkElement);
                return;
            }

            NuGetButtonText.Text = "Copied to the clipboard!";
            _copyResetTimer.Stop();
            _copyResetTimer.Start();
        }

        private void OnCopyAppXamlClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(_appXamlSnippet);
            }
            catch
            {
                ShowDemoFeedback("The clipboard is unavailable right now.", sender as FrameworkElement);
                return;
            }

            ShowDemoFeedback("App.xaml snippet copied to the clipboard.", sender as FrameworkElement);
        }
    }
}