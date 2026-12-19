using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties of <c>TextBlock</c>.</summary>
    public static class TextBlockAssist
    {
        #region Property AutoToolTip

        /// <summary>Identifies the <c>AutoToolTip</c> attached property.</summary>
        public static readonly DependencyProperty AutoToolTipProperty
            = DependencyProperty.RegisterAttached("AutoToolTip", typeof(bool), typeof(TextBlockAssist), new PropertyMetadata(false, OnAutoToolTipChanged));

        /// <summary>Sets the value of the <c>AutoToolTip</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAutoToolTip(DependencyObject element, bool value) => element.SetValue(AutoToolTipProperty, value);

        /// <summary>Gets the value of the <c>AutoToolTip</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetAutoToolTip(DependencyObject element) => (bool)element.GetValue(AutoToolTipProperty);

        private static void OnAutoToolTipChanged(DependencyObject element, DependencyPropertyChangedEventArgs args)
        {
            if (!(element is TextBlock textBlock))
            {
                return;
            }

            if (Equals(args.NewValue, true))
            {
                textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
                UpdateToolTip(textBlock);
                textBlock.SizeChanged += UpdateToolTipOnSizeChanged;
            }
            else
            {
                textBlock.SizeChanged -= UpdateToolTipOnSizeChanged;
            }
        }

        private static void UpdateToolTipOnSizeChanged(object sender, SizeChangedEventArgs args) => UpdateToolTip((TextBlock)sender);

        private static void UpdateToolTip(TextBlock textBlock)
        {
            textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

            ToolTipService.SetToolTip(textBlock,
                textBlock.TextWrapping == TextWrapping.NoWrap
                && textBlock.TextTrimming != TextTrimming.None
                && textBlock.ActualWidth < textBlock.DesiredSize.Width
                    ? textBlock.Text
                    : null);
        }

        #endregion Property AutoToolTip
    }
}