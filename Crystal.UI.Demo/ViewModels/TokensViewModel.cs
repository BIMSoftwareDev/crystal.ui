using Crystal.UI.Theming;
using Prism.Commands;
using Prism.Mvvm;
using System.Windows;

namespace Crystal.UI.Demo.ViewModels
{
    public class TokensViewModel : BindableBase
    {
        public TokensViewModel()
        {
            var crystalTheme = GetCrystalTheme();
            if (crystalTheme is not null)
                _baseRadius = crystalTheme.BaseRadius;

            SetRadiusCommand = new DelegateCommand<double?>(r =>
            {
                if (r.HasValue)
                    BaseRadius = r.Value;
            });
        }

        private double _baseRadius = CrystalTheme.DefaultBaseRadius;

        public double BaseRadius
        {
            get => _baseRadius;
            set
            {
                if (SetProperty(ref _baseRadius, value))
                {
                    var theme = GetCrystalTheme();
                    if (theme is not null)
                        theme.BaseRadius = value;
                }
            }
        }

        public DelegateCommand<double?> SetRadiusCommand { get; }

        private static CrystalTheme? GetCrystalTheme()
        {
            if (Application.Current?.Resources is null)
                return null;

            if (Application.Current.Resources is CrystalTheme rootTheme)
                return rootTheme;

            return Application.Current.Resources.MergedDictionaries
                .OfType<CrystalTheme>()
                .FirstOrDefault();
        }
    }
}