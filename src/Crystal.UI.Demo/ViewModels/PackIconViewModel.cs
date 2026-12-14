using Prism.Commands;
using Prism.Mvvm;
using System.Diagnostics;

namespace Crystal.UI.Demo.ViewModels
{
    public class PackIconViewModel : BindableBase
    {
        public DelegateCommand OpenLucideWebsiteCommand { get; } = new(OpenLucideWebsite);

        private static void OpenLucideWebsite()
        {
            Process.Start(new ProcessStartInfo("https://lucide.dev/icons")
            {
                UseShellExecute = true
            });
        }
    }
}