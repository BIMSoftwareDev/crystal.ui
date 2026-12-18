using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a container for a group of commands shown in the header area of a <c>CrystalWindow</c>.</summary>
    public class CrystalWindowCommandsItem : ContentControl
    {
        static CrystalWindowCommandsItem() => DefaultStyleKeyProperty.OverrideMetadata(typeof(CrystalWindowCommandsItem), new FrameworkPropertyMetadata(typeof(CrystalWindowCommandsItem)));
    }
}