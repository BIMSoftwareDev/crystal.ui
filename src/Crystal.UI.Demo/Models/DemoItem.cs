using Prism.Mvvm;
using System.Windows.Controls;

namespace Crystal.UI.Demo.Models
{
    public class DemoItem(
        string name,
        string? title,
        Func<object> contentFactory,
        string? description = null,
        ScrollBarVisibility horizontalScrollBarVisibilityRequirement = ScrollBarVisibility.Disabled,
        ScrollBarVisibility verticalScrollBarVisibilityRequirement = ScrollBarVisibility.Auto)
        : BindableBase
    {
        private object? _content;
        private ScrollBarVisibility _horizontalScrollBarVisibilityRequirement = horizontalScrollBarVisibilityRequirement;
        private ScrollBarVisibility _verticalScrollBarVisibilityRequirement = verticalScrollBarVisibilityRequirement;

        public string Name { get; } = name;
        public string? Title { get; } = title ?? name;
        public string? Description { get; } = description;
        public object? Content => _content ??= contentFactory();

        /// <summary>Drops the cached page content (round-20 F20-UXW-05): the next read
        /// re-creates the view and its ViewModel. Navigation without invalidation keeps
        /// the cached instance and its state, as before.</summary>
        public void InvalidateContent() => _content = null;

        public ScrollBarVisibility HorizontalScrollBarVisibilityRequirement
        {
            get => _horizontalScrollBarVisibilityRequirement;
            set => SetProperty(ref _horizontalScrollBarVisibilityRequirement, value);
        }

        public ScrollBarVisibility VerticalScrollBarVisibilityRequirement
        {
            get => _verticalScrollBarVisibilityRequirement;
            set => SetProperty(ref _verticalScrollBarVisibilityRequirement, value);
        }
    }
}