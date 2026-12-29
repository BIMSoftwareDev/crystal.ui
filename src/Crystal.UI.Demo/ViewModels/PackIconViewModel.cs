using Prism.Commands;
using Prism.Mvvm;
using System.Diagnostics;

namespace Crystal.UI.Demo.ViewModels
{
    public class PackIconViewModel : BindableBase
    {
        private string _openStatus = string.Empty;

        public string OpenStatus
        {
            get => _openStatus;
            private set => SetProperty(ref _openStatus, value);
        }

        public DelegateCommand OpenLucideWebsiteCommand { get; }

        public PackIconViewModel()
        {
            OpenLucideWebsiteCommand = new DelegateCommand(OpenLucideWebsite);
        }

        private void OpenLucideWebsite()
        {
            // Round-21 F21-UXW-06: a missing browser association must not crash the demo.
            try
            {
                Process.Start(new ProcessStartInfo("https://lucide.dev/icons")
                {
                    UseShellExecute = true
                });
                OpenStatus = string.Empty;
            }
            catch
            {
                OpenStatus = "Could not open the Lucide website in a browser.";
            }
        }
    }
}