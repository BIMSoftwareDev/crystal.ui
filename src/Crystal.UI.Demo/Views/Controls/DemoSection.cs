// Project: Crystal.UI.Demo (Demo)
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Demo.Views.Controls
{
    public class DemoSection : ContentControl
    {
        static DemoSection()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DemoSection),
                new FrameworkPropertyMetadata(typeof(DemoSection)));
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(DemoSection),
                new PropertyMetadata(null));

        public string? Title
        {
            get => (string?)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register(
                nameof(Description),
                typeof(string),
                typeof(DemoSection),
                new PropertyMetadata(null));

        public string? Description
        {
            get => (string?)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        public static readonly DependencyProperty HeaderContentProperty =
            DependencyProperty.Register(
                nameof(HeaderContent),
                typeof(object),
                typeof(DemoSection),
                new PropertyMetadata(null));

        public object? HeaderContent
        {
            get => GetValue(HeaderContentProperty);
            set => SetValue(HeaderContentProperty, value);
        }

        public static readonly DependencyProperty PreviewBackgroundProperty =
            DependencyProperty.Register(
                nameof(PreviewBackground),
                typeof(Brush),
                typeof(DemoSection),
                new PropertyMetadata(null));

        public Brush? PreviewBackground
        {
            get => (Brush?)GetValue(PreviewBackgroundProperty);
            set => SetValue(PreviewBackgroundProperty, value);
        }
    }
}