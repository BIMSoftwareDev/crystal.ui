using System.Windows;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    public sealed class CrystalWindowBannerOptions
    {
        public object? Header { get; set; }
        public object? Content { get; set; }
        public BannerColor Color { get; set; } = BannerColor.Info;
        public BannerVariant Variant { get; set; } = BannerVariant.Subtle;
        public BannerSize Size { get; set; } = BannerSize.Default;
        public BannerLayout Layout { get; set; } = BannerLayout.Inline;
        public PackIconKind? IconKind { get; set; }
        public bool ShowIcon { get; set; } = true;
        public bool IsClosable { get; set; } = true;
        public object? ActionContent { get; set; }
        public DataTemplate? ActionContentTemplate { get; set; }
        public ICommand? CloseCommand { get; set; }
        public object? CloseCommandParameter { get; set; }
        public Action? OnClosed { get; set; }
    }
}