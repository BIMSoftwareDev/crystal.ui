using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Header button of <see cref="Expander"/> that isolates clicks and keyboard input
    /// in nested interactive elements inside the header and the action slot.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class ExpanderHeaderToggleButton : ToggleButton
    {
        public static readonly DependencyProperty ExpandDirectionProperty =
            DependencyProperty.Register(
                nameof(ExpandDirection),
                typeof(ExpandDirection),
                typeof(ExpanderHeaderToggleButton),
                new PropertyMetadata(ExpandDirection.Down));

        public ExpandDirection ExpandDirection
        {
            get => (ExpandDirection)GetValue(ExpandDirectionProperty);
            set => SetValue(ExpandDirectionProperty, value);
        }

        public static readonly DependencyProperty TogglePlacementProperty =
            DependencyProperty.Register(
                nameof(TogglePlacement),
                typeof(ExpanderTogglePlacement),
                typeof(ExpanderHeaderToggleButton),
                new PropertyMetadata(ExpanderTogglePlacement.Right));

        public ExpanderTogglePlacement TogglePlacement
        {
            get => (ExpanderTogglePlacement)GetValue(TogglePlacementProperty);
            set => SetValue(TogglePlacementProperty, value);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (IsFromNestedInteractiveElement(e.OriginalSource as DependencyObject))
                return;

            base.OnMouseLeftButtonDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!ReferenceEquals(e.OriginalSource, this)
                && IsFromNestedInteractiveElement(e.OriginalSource as DependencyObject))
            {
                return;
            }

            base.OnKeyDown(e);
        }

        private bool IsFromNestedInteractiveElement(DependencyObject? source)
        {
            var current = source;
            while (current is not null && !ReferenceEquals(current, this))
            {
                if (current is ButtonBase or TextBoxBase or PasswordBox or Selector or Slider
                    or Tag { IsInteractive: true })
                {
                    return true;
                }

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }
    }
}