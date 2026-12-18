using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a multiline text box that wraps its text and can be resized by dragging one of its edges.</summary>
    public class ResizableTextBox : TextBox
    {
        /// <summary>Identifies the <c>ResizeDirection</c> dependency property.</summary>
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

        /// <summary>Gets or sets the edge, or the corner, by which the text box can be resized; both edges by default.</summary>
        public ResizeDirection ResizeDirection
        {
            get => (ResizeDirection)GetValue(ResizeDirectionProperty);
            set => SetValue(ResizeDirectionProperty, value);
        }
    }
}