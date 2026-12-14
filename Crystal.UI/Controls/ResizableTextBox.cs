using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class ResizableTextBox : TextBox
    {
        public static readonly DependencyProperty ResizeDirectionProperty =
            TextBoxAssist.ResizeDirectionProperty.AddOwner(
                typeof(ResizableTextBox),
                new FrameworkPropertyMetadata(ResizeDirection.Both));

        static ResizableTextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(ResizableTextBox),
                new FrameworkPropertyMetadata(typeof(ResizableTextBox)));

            AcceptsReturnProperty.OverrideMetadata(
                typeof(ResizableTextBox),
                new FrameworkPropertyMetadata(true));

            TextWrappingProperty.OverrideMetadata(
                typeof(ResizableTextBox),
                new FrameworkPropertyMetadata(TextWrapping.Wrap));
        }

        public ResizeDirection ResizeDirection
        {
            get => (ResizeDirection)GetValue(ResizeDirectionProperty);
            set => SetValue(ResizeDirectionProperty, value);
        }
    }
}