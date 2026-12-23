using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;

[assembly: InternalsVisibleTo("Crystal.UI.Tests")]

[assembly: ThemeInfo(
        ResourceDictionaryLocation.None,
        ResourceDictionaryLocation.SourceAssembly)]
[assembly: XmlnsPrefix("http://schemas.crystalui.dev/xaml", "crystal")]
[assembly: XmlnsDefinition("http://schemas.crystalui.dev/xaml", "Crystal.UI")]
[assembly: XmlnsDefinition("http://schemas.crystalui.dev/xaml", "Crystal.UI.Theming")]
[assembly: XmlnsDefinition("http://schemas.crystalui.dev/xaml", "Crystal.UI.Windows")]
[assembly: XmlnsDefinition("http://schemas.crystalui.dev/xaml", "Crystal.UI.Controls")]
[assembly: XmlnsDefinition("http://schemas.crystalui.dev/xaml", "Crystal.UI.Converters")]
[assembly: XmlnsDefinition("http://schemas.crystalui.dev/xaml", "Crystal.UI.Localization")]