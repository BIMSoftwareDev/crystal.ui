using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Demo
{
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnSelectedItemChanged(object sender, DependencyPropertyChangedEventArgs e)
            => MainScrollViewer.ScrollToHome();

        private void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var dependencyObject = Mouse.Captured as DependencyObject;

            while (dependencyObject != null)
            {
                if (dependencyObject is ScrollBar)
                    return;

                dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
            }

            MenuToggleButton.IsChecked = false;
        }

        private void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainWindowViewModel viewModel && viewModel.SelectedItem is { } current)
            {
                viewModel.SelectedItem = null;
                viewModel.SelectedItem = current;
            }
        }

        private void OnDocumentationClick(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(DocumentationUrl) { UseShellExecute = true });
        }

        private const string DocumentationUrl = "https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/README.md";
    }
}