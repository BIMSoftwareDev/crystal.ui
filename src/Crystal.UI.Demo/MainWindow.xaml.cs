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
            // Round-23 F23-QA-02: a closed window detaches its view model from the static
            // ThemeChanged persistence handler so the process does not accumulate writers.
            Unloaded += (_, _) =>
            {
                if (DataContext is ViewModels.MainWindowViewModel viewModel)
                    viewModel.DetachThemeChanged();
            };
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
                current.InvalidateContent(); // round-20 F20-UXW-05: Refresh really recreates the page
                viewModel.SelectedItem = null;
                viewModel.SelectedItem = current;
            }
        }

        private void OnDocumentationClick(object sender, RoutedEventArgs e)
        {
            // Round-20 F20-UXW-07: a missing browser association must not take the
            // demo down; report through the window snackbar like the other actions.
            try
            {
                Process.Start(new ProcessStartInfo(DocumentationUrl) { UseShellExecute = true });
            }
            catch
            {
                ShowSnackbar("Could not open the documentation in a browser.");
            }
        }

        private const string DocumentationUrl = "https://github.com/BIMSoftwareDev/crystal.ui/blob/main/docs/README.md";
    }
}