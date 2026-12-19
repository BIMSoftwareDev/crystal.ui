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
        /// <summary>
        /// Identifies the <c>ExpandDirection</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ExpandDirectionProperty =
            DependencyProperty.Register(
                nameof(ExpandDirection),
                typeof(ExpandDirection),
                typeof(ExpanderHeaderToggleButton),
                new PropertyMetadata(ExpandDirection.Down));

        /// <summary>
        /// Gets or sets the direction in which the expander content unfolds. Default is <c>ExpandDirection.Down</c>.
        /// </summary>
        public ExpandDirection ExpandDirection
        {
            get => (ExpandDirection)GetValue(ExpandDirectionProperty);
            set => SetValue(ExpandDirectionProperty, value);
        }

        /// <summary>
        /// Identifies the <c>TogglePlacement</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty TogglePlacementProperty =
            DependencyProperty.Register(
                nameof(TogglePlacement),
                typeof(ExpanderTogglePlacement),
                typeof(ExpanderHeaderToggleButton),
                new PropertyMetadata(ExpanderTogglePlacement.Right));

        /// <summary>
        /// Gets or sets the side of the header on which the toggle arrow is placed. Default is <c>ExpanderTogglePlacement.Right</c>.
        /// </summary>
        public ExpanderTogglePlacement TogglePlacement
        {
            get => (ExpanderTogglePlacement)GetValue(TogglePlacementProperty);
            set => SetValue(TogglePlacementProperty, value);
        }

        /// <summary>
        /// Ignores a left mouse button press that comes from an interactive element nested inside the header; otherwise toggles the expander as usual.
        /// </summary>
        /// <param name="e">The event data that describes the mouse button press.</param>
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (IsFromNestedInteractiveElement(e.OriginalSource as DependencyObject))
                return;

            base.OnMouseLeftButtonDown(e);
        }

        /// <summary>
        /// Ignores key presses that come from an interactive element nested inside the header; otherwise handles the key as usual.
        /// </summary>
        /// <param name="e">The event data that describes the key press.</param>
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