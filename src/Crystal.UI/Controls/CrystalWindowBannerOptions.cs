using System.Windows;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    /// <summary>Describes the banner a <c>CrystalWindow</c> shows with its <c>ShowBanner</c> methods.</summary>
    public sealed class CrystalWindowBannerOptions
    {
        /// <summary>Gets or sets the content of the banner header, shown as its title.</summary>
        public object? Header { get; set; }
        /// <summary>Gets or sets the content of the banner body.</summary>
        public object? Content { get; set; }
        /// <summary>Gets or sets the color of the banner; <c>BannerColor.Info</c> by default.</summary>
        public BannerColor Color { get; set; } = BannerColor.Info;
        /// <summary>Gets or sets the visual variant of the banner; subtle by default.</summary>
        public BannerVariant Variant { get; set; } = BannerVariant.Subtle;
        /// <summary>Gets or sets the size of the banner; the default size by default.</summary>
        public BannerSize Size { get; set; } = BannerSize.Default;
        /// <summary>Gets or sets the layout of the banner, inline or stacked; inline by default.</summary>
        public BannerLayout Layout { get; set; } = BannerLayout.Inline;
        /// <summary>Gets or sets the icon shown in the banner, overriding the default icon of the chosen color.</summary>
        public PackIconKind? IconKind { get; set; }
        /// <summary>Gets or sets a value indicating whether the banner shows an icon; enabled by default.</summary>
        public bool ShowIcon { get; set; } = true;
        /// <summary>Gets or sets a value indicating whether the banner shows a close button; enabled by default.</summary>
        public bool IsClosable { get; set; } = true;
        /// <summary>Gets or sets the content of the action area of the banner.</summary>
        public object? ActionContent { get; set; }
        /// <summary>Gets or sets the template used to show the action content of the banner.</summary>
        public DataTemplate? ActionContentTemplate { get; set; }
        /// <summary>Gets or sets the command invoked when the close button of the banner is clicked.</summary>
        public ICommand? CloseCommand { get; set; }
        /// <summary>Gets or sets the parameter passed to the close command of the banner.</summary>
        public object? CloseCommandParameter { get; set; }
        /// <summary>Gets or sets the callback invoked after the banner has been closed.</summary>
        public Action? OnClosed { get; set; }
    }
}