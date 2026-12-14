using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class CrystalWindowCommandsItem : ContentControl
    {
        static CrystalWindowCommandsItem() => DefaultStyleKeyProperty.OverrideMetadata(typeof(CrystalWindowCommandsItem), new FrameworkPropertyMetadata(typeof(CrystalWindowCommandsItem)));
    }
}