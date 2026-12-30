using Crystal.UI.Theming;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using ShowMeTheXAML;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml;

namespace Crystal.UI.Demo
{
    public static class XamlDisplayEx
    {
        private static readonly object _trueBox = true;
        private static readonly object _falseBox = false;

        private static readonly FontFamily _fallbackMonoFont = new("Cascadia Mono, JetBrains Mono, Consolas, Courier New");

        private static IHighlightingDefinition? _sLightHighlighting;
        private static IHighlightingDefinition? _sDarkHighlighting;

        public static ICommand CopyXamlCommand { get; } = new CopyXamlCommandImpl();

        static XamlDisplayEx()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(XamlDisplay),
                new CommandBinding(ApplicationCommands.Copy, OnCopyApplicationCommandExecuted, OnCopyApplicationCommandCanExecute));
        }

        #region Attached Properties (Layout & Card Metadata)

        public static readonly DependencyProperty ButtonDockProperty =
            DependencyProperty.RegisterAttached(
                "ButtonDock",
                typeof(Dock),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(Dock.Right));

        public static void SetButtonDock(DependencyObject element, Dock value)
            => element.SetValue(ButtonDockProperty, value);

        public static Dock GetButtonDock(DependencyObject element)
            => (Dock)element.GetValue(ButtonDockProperty);

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.RegisterAttached(
                "Header",
                typeof(string),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(null));

        public static void SetHeader(DependencyObject element, string? value)
            => element.SetValue(HeaderProperty, value);

        public static string? GetHeader(DependencyObject element)
            => (string?)element.GetValue(HeaderProperty);

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(string),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(null));

        public static void SetDescription(DependencyObject element, string? value)
            => element.SetValue(DescriptionProperty, value);

        public static string? GetDescription(DependencyObject element)
            => (string?)element.GetValue(DescriptionProperty);

        public static readonly DependencyProperty IsCodeExpandedProperty =
            DependencyProperty.RegisterAttached(
                "IsCodeExpanded",
                typeof(bool),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(_falseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static void SetIsCodeExpanded(DependencyObject element, bool value)
            => element.SetValue(IsCodeExpandedProperty, value ? _trueBox : _falseBox);

        public static bool GetIsCodeExpanded(DependencyObject element)
            => (bool)element.GetValue(IsCodeExpandedProperty);

        public static readonly DependencyProperty PreviewPaddingProperty =
            DependencyProperty.RegisterAttached(
                "PreviewPadding",
                typeof(Thickness),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(new Thickness(24.0)));

        public static void SetPreviewPadding(DependencyObject element, Thickness value)
            => element.SetValue(PreviewPaddingProperty, value);

        public static Thickness GetPreviewPadding(DependencyObject element)
            => (Thickness)element.GetValue(PreviewPaddingProperty);

        public static readonly DependencyProperty WordWrapProperty =
            DependencyProperty.RegisterAttached(
                "WordWrap",
                typeof(bool),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(_falseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static void SetWordWrap(DependencyObject element, bool value)
            => element.SetValue(WordWrapProperty, value ? _trueBox : _falseBox);

        public static bool GetWordWrap(DependencyObject element)
            => (bool)element.GetValue(WordWrapProperty);

        public static readonly DependencyProperty ShowLineNumbersProperty =
            DependencyProperty.RegisterAttached(
                "ShowLineNumbers",
                typeof(bool),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(_falseBox));

        public static void SetShowLineNumbers(DependencyObject element, bool value)
            => element.SetValue(ShowLineNumbersProperty, value ? _trueBox : _falseBox);

        public static bool GetShowLineNumbers(DependencyObject element)
            => (bool)element.GetValue(ShowLineNumbersProperty);

        #endregion Attached Properties (Layout & Card Metadata)

        #region Copy State & Clipboard Feedback

        private static readonly DependencyPropertyKey _isCopiedPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsCopied",
                typeof(bool),
                typeof(XamlDisplayEx),
                new FrameworkPropertyMetadata(_falseBox));

        public static readonly DependencyProperty IsCopiedProperty = _isCopiedPropertyKey.DependencyProperty;

        public static bool GetIsCopied(DependencyObject element)
            => (bool)element.GetValue(IsCopiedProperty);

        private static readonly DependencyProperty _copyResetTimerProperty =
            DependencyProperty.RegisterAttached(
                "_copyResetTimer",
                typeof(DispatcherTimer),
                typeof(XamlDisplayEx),
                new PropertyMetadata(null));

        // Round-23 F23-UXW-06: the owner's real ToolTip, snapshot on the first copy
        // feedback and restored when the reset timer fires or the owner unloads.
        private static readonly DependencyProperty _savedToolTipProperty =
            DependencyProperty.RegisterAttached(
                "_savedToolTip",
                typeof(object),
                typeof(XamlDisplayEx),
                new PropertyMetadata(null));

        private const string _copyFailedText = "Copy failed — the clipboard is unavailable right now.";

        public static bool CopyFromDisplay(XamlDisplay? display)
        {
            if (display is null || string.IsNullOrEmpty(display.Xaml))
                return false;

            if (!TrySetClipboardText(display.Xaml))
                return false;

            TriggerCopiedVisualFeedback(display);
            return true;
        }

        private static void OnCopyApplicationCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            var text = e.Parameter as string ?? (sender as XamlDisplay)?.Xaml;
            e.CanExecute = !string.IsNullOrEmpty(text);
            e.Handled = true;
        }

        private static void OnCopyApplicationCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is XamlDisplay display)
            {
                if (!CopyFromDisplay(display))
                    TriggerCopyFailedVisualFeedback(display);
                e.Handled = true;
            }
            else if (e.Parameter is string rawXaml && !string.IsNullOrEmpty(rawXaml))
            {
                // Round-22 F22-UXW-06: the raw-string branch reports failure like
                // the display branch above (sender is the invoking element here).
                // Round-23 F23-UXW-06: success raises the copied feedback on that
                // same element too, instead of only reporting failures.
                if (sender is FrameworkElement owner)
                {
                    if (TrySetClipboardText(rawXaml))
                        TriggerCopiedVisualFeedback(owner);
                    else
                        TriggerCopyFailedVisualFeedback(owner);
                }
                e.Handled = true;
            }
        }

        // Round-21 F21-UXW-06: a failed copy surfaces a tooltip instead of silently
        // doing nothing (the copied checkmark must never appear for a failed copy).
        private static void TriggerCopyFailedVisualFeedback(FrameworkElement owner)
        {
            SaveOriginalToolTip(owner);
            owner.ToolTip = _copyFailedText;

            var timer = EnsureCopyResetTimer(owner);
            timer.Stop();
            timer.Start();
        }

        private static void TriggerCopiedVisualFeedback(FrameworkElement owner)
        {
            SaveOriginalToolTip(owner);
            owner.SetValue(_isCopiedPropertyKey, _trueBox);
            owner.ToolTip = null;

            var timer = EnsureCopyResetTimer(owner);
            timer.Stop();
            timer.Start();
        }

        // Round-23 F23-UXW-06: the save/restore helpers behind the two feedback
        // paths above. The first feedback on an owner snapshots its real ToolTip;
        // the reset timer (or the unload hook) restores it, so neither the failure
        // text nor the cleared tooltip outlives the feedback that replaced it.
        private static void SaveOriginalToolTip(FrameworkElement owner)
        {
            if (owner.GetValue(_savedToolTipProperty) is null
                && !string.Equals(owner.ToolTip as string, _copyFailedText, StringComparison.Ordinal))
                owner.SetValue(_savedToolTipProperty, owner.ToolTip);
        }

        private static void RestoreSavedToolTip(FrameworkElement owner)
        {
            owner.ToolTip = owner.GetValue(_savedToolTipProperty);
            owner.SetValue(_savedToolTipProperty, null);
        }

        private static DispatcherTimer EnsureCopyResetTimer(FrameworkElement owner)
        {
            if (owner.GetValue(_copyResetTimerProperty) is not DispatcherTimer timer)
            {
                timer = new DispatcherTimer(DispatcherPriority.Background, owner.Dispatcher)
                {
                    Interval = TimeSpan.FromMilliseconds(1500)
                };

                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    owner.SetValue(_isCopiedPropertyKey, _falseBox);
                    RestoreSavedToolTip(owner);
                };

                owner.Unloaded += OnCopiedOwnerUnloaded;
                owner.SetValue(_copyResetTimerProperty, timer);
            }

            return timer;
        }

        private static void OnCopiedOwnerUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement owner &&
                owner.GetValue(_copyResetTimerProperty) is DispatcherTimer timer)
            {
                timer.Stop();
                owner.SetValue(_isCopiedPropertyKey, _falseBox);
                RestoreSavedToolTip(owner);
            }
        }

        private static bool TrySetClipboardText(string text)
        {
            // Protection against a short Win32 clipboard lock (CLIPBRD_E_CANT_OPEN)
            for (var attempt = 0; attempt < 4; attempt++)
            {
                try
                {
                    Clipboard.SetDataObject(text, copy: true);
                    return true;
                }
                catch (ExternalException)
                {
                    Thread.Sleep(15);
                }
            }

            return false;
        }

        private sealed class CopyXamlCommandImpl : ICommand
        {
            public event EventHandler? CanExecuteChanged
            {
                add { }
                remove { }
            }

            public bool CanExecute(object? parameter) => parameter switch
            {
                XamlDisplay display => !string.IsNullOrEmpty(display.Xaml),
                string text => !string.IsNullOrEmpty(text),
                _ => true
            };

            public void Execute(object? parameter)
            {
                switch (parameter)
                {
                    case XamlDisplay display:
                        if (!CopyFromDisplay(display))
                            TriggerCopyFailedVisualFeedback(display);
                        break;

                    case string text when !string.IsNullOrEmpty(text):
                        // Round-22 F22-UXW-06: this branch has no invoking element to
                        // attach the failure tooltip to, so a failed copy still cannot
                        // show the copied feedback - CopyFromDisplay's display path
                        // remains the reporting route; the silent result is accepted
                        // here because TriggerCopyFailedVisualFeedback needs an owner.
                        TrySetClipboardText(text);
                        break;
                }
            }
        }

        #endregion Copy State & Clipboard Feedback

        #region Smart AvalonEdit Integration & Adaptive Syntax Theme

        public static readonly DependencyProperty EnableSmartEditorProperty =
            DependencyProperty.RegisterAttached(
                "EnableSmartEditor",
                typeof(bool),
                typeof(XamlDisplayEx),
                new PropertyMetadata(_falseBox, OnEnableSmartEditorChanged));

        public static void SetEnableSmartEditor(DependencyObject element, bool value)
            => element.SetValue(EnableSmartEditorProperty, value ? _trueBox : _falseBox);

        public static bool GetEnableSmartEditor(DependencyObject element)
            => (bool)element.GetValue(EnableSmartEditorProperty);

        private static void OnEnableSmartEditorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TextEditor editor)
                return;

            editor.Loaded -= OnEditorLoaded;
            editor.Unloaded -= OnEditorUnloaded;
            editor.PreviewMouseWheel -= OnEditorPreviewMouseWheel;

            if ((bool)e.NewValue)
            {
                ConfigureReadOnlyEditor(editor);
                editor.Loaded += OnEditorLoaded;
                editor.Unloaded += OnEditorUnloaded;
                editor.PreviewMouseWheel += OnEditorPreviewMouseWheel;

                if (editor.IsLoaded)
                    AttachThemeSubscriptionAndApply(editor);
            }
            else
            {
                DetachThemeSubscription(editor);
            }
        }

        private static void ConfigureReadOnlyEditor(TextEditor editor)
        {
            editor.Options.EnableHyperlinks = false;
            editor.Options.EnableEmailHyperlinks = false;
            editor.Options.EnableTextDragDrop = false;
            editor.Options.AllowScrollBelowDocument = false;
            editor.Options.HighlightCurrentLine = false;

            // Hide the blinking caret in ReadOnly mode while keeping mouse selection and Ctrl+C
            editor.TextArea.Caret.CaretBrush = Brushes.Transparent;
            editor.TextArea.SelectionBorder = null;
            editor.TextArea.SelectionCornerRadius = 3.0;
            // null keeps the syntax highlight colors inside the selected text block
            editor.TextArea.SelectionForeground = null;
        }

        private static void OnEditorLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is TextEditor editor)
                AttachThemeSubscriptionAndApply(editor);
        }

        private static void OnEditorUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is TextEditor editor)
                DetachThemeSubscription(editor);
        }

        private static readonly DependencyProperty _themeHandlerProperty =
            DependencyProperty.RegisterAttached(
                "_themeHandler",
                typeof(EventHandler<CrystalThemeChangedEventArgs>),
                typeof(XamlDisplayEx),
                new PropertyMetadata(null));

        private static void AttachThemeSubscriptionAndApply(TextEditor editor)
        {
            if (editor.GetValue(_themeHandlerProperty) is null)
            {
                EventHandler<CrystalThemeChangedEventArgs> handler = (_, _) => ApplyEditorTheme(editor);
                editor.SetValue(_themeHandlerProperty, handler);
                ThemeManager.ThemeChanged += handler;
            }

            ApplyEditorTheme(editor);
        }

        private static void DetachThemeSubscription(TextEditor editor)
        {
            if (editor.GetValue(_themeHandlerProperty) is EventHandler<CrystalThemeChangedEventArgs> handler)
            {
                ThemeManager.ThemeChanged -= handler;
                editor.ClearValue(_themeHandlerProperty);
            }
        }

        private static void ApplyEditorTheme(TextEditor editor)
        {
            editor.SetResourceReference(Control.ForegroundProperty, "Crystal.Brush.Foreground");
            editor.SetResourceReference(TextEditor.LineNumbersForegroundProperty, "Crystal.Brush.Pale.Foreground");

            var monoFont = editor.TryFindResource("XamlDisplay.Font.Mono") as FontFamily ?? _fallbackMonoFont;
            editor.FontFamily = monoFont;

            var accentColor = TryGetColor(editor, "Crystal.Brush.Ring", Color.FromRgb(0x09, 0x69, 0xDA));
            var selectionBrush = new SolidColorBrush(Color.FromArgb(0x38, accentColor.R, accentColor.G, accentColor.B));
            selectionBrush.Freeze();
            editor.TextArea.SelectionBrush = selectionBrush;

            var isDark = ThemeManager.Theme == CrystalThemeVariant.Dark;
            ref var cacheSlot = ref (isDark ? ref _sDarkHighlighting : ref _sLightHighlighting);
            cacheSlot ??= BuildCrystalXamlHighlighting(editor, isDark);

            editor.SyntaxHighlighting = cacheSlot;
        }

        private static void OnEditorPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Handled || sender is not TextEditor editor || Keyboard.Modifiers != ModifierKeys.None)
                return;

            var innerScroll = FindDescendantScrollViewer(editor);
            if (innerScroll is null)
                return;

            var canScrollDown = e.Delta < 0 && innerScroll.VerticalOffset < innerScroll.ScrollableHeight;
            var canScrollUp = e.Delta > 0 && innerScroll.VerticalOffset > 0.0;

            if (canScrollDown || canScrollUp)
                return;

            // Bubble the scroll up to the parent page when the editor has nothing left to scroll or has hit its edge
            if (VisualTreeHelper.GetParent(editor) is UIElement parent)
            {
                e.Handled = true;
                var routedArgs = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                {
                    RoutedEvent = UIElement.MouseWheelEvent,
                    Source = editor
                };
                parent.RaiseEvent(routedArgs);
            }
        }

        private static ScrollViewer? FindDescendantScrollViewer(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is ScrollViewer sv)
                    return sv;

                var nested = FindDescendantScrollViewer(child);
                if (nested is not null)
                    return nested;
            }

            return null;
        }

        private static IHighlightingDefinition? BuildCrystalXamlHighlighting(FrameworkElement context, bool isDark)
        {
            try
            {
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null
                };

                using var stringReader = new StringReader(_crystalXamlXshd);
                using var xmlReader = XmlReader.Create(stringReader, settings);
                var definition = HighlightingLoader.Load(xmlReader, HighlightingManager.Instance);

                // Allow colors from the semantic Crystal.Brush.* tokens with fallbacks along the Primer/Crystal scale
                var comment = TryGetColor(context, "Crystal.Brush.Muted.Foreground",
                    isDark ? Color.FromRgb(0x8B, 0x94, 0x9E) : Color.FromRgb(0x59, 0x63, 0x6E));
                var delimiter = TryGetColor(context, "Crystal.Brush.Pale.Foreground",
                    isDark ? Color.FromRgb(0x65, 0x6C, 0x76) : Color.FromRgb(0x81, 0x8B, 0x98));
                var tag = TryGetColor(context, "Crystal.Brush.Tag.Success.Foreground",
                    isDark ? Color.FromRgb(0x3F, 0xB9, 0x50) : Color.FromRgb(0x11, 0x63, 0x29));
                var attrName = TryGetColor(context, "Crystal.Brush.Tag.Primary.Foreground",
                    isDark ? Color.FromRgb(0x79, 0xC0, 0xFF) : Color.FromRgb(0x05, 0x50, 0xAE));
                var attrValue = isDark
                    ? TryGetPaletteColor(context, "Crystal.Palette.Blue.1", Color.FromRgb(0xA5, 0xD6, 0xFF))
                    : TryGetPaletteColor(context, "Crystal.Palette.Blue.8", Color.FromRgb(0x0A, 0x30, 0x69));
                var markupKeyword = TryGetColor(context, "Crystal.Brush.Tag.Done.Foreground",
                    isDark ? Color.FromRgb(0xD2, 0xA8, 0xFF) : Color.FromRgb(0x66, 0x39, 0xBA));
                var markupParam = TryGetColor(context, "Crystal.Brush.Tag.Orange.Foreground",
                    isDark ? Color.FromRgb(0xFF, 0xA6, 0x57) : Color.FromRgb(0x95, 0x38, 0x00));

                ConfigureHighlightColor(definition, "Comment", comment, FontStyles.Italic);
                ConfigureHighlightColor(definition, "CData", comment);
                ConfigureHighlightColor(definition, "DocType", delimiter);
                ConfigureHighlightColor(definition, "XmlDeclaration", delimiter);
                ConfigureHighlightColor(definition, "TagDelimiter", delimiter);
                ConfigureHighlightColor(definition, "XmlTag", tag);
                ConfigureHighlightColor(definition, "AttributeName", attrName);
                ConfigureHighlightColor(definition, "AttributeValue", attrValue);
                ConfigureHighlightColor(definition, "MarkupBrace", markupKeyword);
                ConfigureHighlightColor(definition, "MarkupKeyword", markupKeyword);
                ConfigureHighlightColor(definition, "MarkupParameter", markupParam);
                ConfigureHighlightColor(definition, "Entity", markupParam);

                return definition;
            }
            catch
            {
                return HighlightingManager.Instance.GetDefinition("XML");
            }
        }

        private static void ConfigureHighlightColor(
            IHighlightingDefinition definition,
            string name,
            Color color,
            FontStyle? fontStyle = null)
        {
            var named = definition.GetNamedColor(name);
            if (named is null)
                return;

            named.Foreground = new SimpleHighlightingBrush(color);
            if (fontStyle.HasValue)
                named.FontStyle = fontStyle.Value;
        }

        private static Color TryGetColor(FrameworkElement context, string brushKey, Color fallback)
        {
            if (context.TryFindResource(brushKey) is SolidColorBrush scb)
                return scb.Color;

            if (Application.Current?.TryFindResource(brushKey) is SolidColorBrush appScb)
                return appScb.Color;

            return fallback;
        }

        private static Color TryGetPaletteColor(FrameworkElement context, string colorKey, Color fallback)
        {
            if (context.TryFindResource(colorKey) is Color c)
                return c;

            if (Application.Current?.TryFindResource(colorKey) is Color appColor)
                return appColor;

            return fallback;
        }

        private const string _crystalXamlXshd = @"<?xml version=""1.0"" encoding=""utf-8""?>
<SyntaxDefinition name=""CrystalXAML"" extensions="".xaml;.xml"" xmlns=""http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008"">
    <Color name=""Comment"" />
    <Color name=""CData"" />
    <Color name=""DocType"" />
    <Color name=""XmlDeclaration"" />
    <Color name=""TagDelimiter"" />
    <Color name=""XmlTag"" />
    <Color name=""AttributeName"" />
    <Color name=""AttributeValue"" />
    <Color name=""MarkupBrace"" />
    <Color name=""MarkupKeyword"" />
    <Color name=""MarkupParameter"" />
    <Color name=""Entity"" />

    <RuleSet>
        <Span color=""Comment"" multiline=""true"">
            <Begin>&lt;!--</Begin>
            <End>--&gt;</End>
        </Span>
        <Span color=""CData"" multiline=""true"">
            <Begin>&lt;!\[CDATA\[</Begin>
            <End>\]\]&gt;</End>
        </Span>
        <Span color=""DocType"" multiline=""true"">
            <Begin>&lt;!DOCTYPE</Begin>
            <End>&gt;</End>
        </Span>
        <Span color=""XmlDeclaration"" multiline=""true"">
            <Begin>&lt;\?</Begin>
            <End>\?&gt;</End>
        </Span>
        <Span multiline=""true"" ruleSet=""TagSet"">
            <Begin color=""TagDelimiter"">&lt;/?(?=[\w:])</Begin>
            <End color=""TagDelimiter"">/?&gt;</End>
        </Span>
        <Rule color=""Entity"">&amp;[\w\d\#]+;</Rule>
    </RuleSet>

    <RuleSet name=""TagSet"">
        <Rule color=""AttributeName"">[\w:\.\-]+(?=\s*=)</Rule>
        <Rule color=""XmlTag"">[\w:\.\-]+</Rule>

        <Span color=""AttributeValue"" ruleSet=""DoubleQuotedValueSet"" multiline=""true"">
            <Begin>""</Begin>
            <End>""</End>
        </Span>
        <Span color=""AttributeValue"" ruleSet=""SingleQuotedValueSet"" multiline=""true"">
            <Begin>'</Begin>
            <End>'</End>
        </Span>
    </RuleSet>

    <RuleSet name=""DoubleQuotedValueSet"">
        <Span ruleSet=""MarkupExtensionSet"" multiline=""true"">
            <Begin color=""MarkupBrace"">\{</Begin>
            <End color=""MarkupBrace"">\}</End>
        </Span>
    </RuleSet>

    <RuleSet name=""SingleQuotedValueSet"">
        <Span ruleSet=""MarkupExtensionSet"" multiline=""true"">
            <Begin color=""MarkupBrace"">\{</Begin>
            <End color=""MarkupBrace"">\}</End>
        </Span>
    </RuleSet>

    <RuleSet name=""MarkupExtensionSet"">
        <Span ruleSet=""MarkupExtensionSet"" multiline=""true"">
            <Begin color=""MarkupBrace"">\{</Begin>
            <End color=""MarkupBrace"">\}</End>
        </Span>
        <Keywords color=""MarkupKeyword"">
            <Word>Binding</Word>
            <Word>TemplateBinding</Word>
            <Word>StaticResource</Word>
            <Word>DynamicResource</Word>
            <Word>RelativeSource</Word>
            <Word>MultiBinding</Word>
            <Word>PriorityBinding</Word>
        </Keywords>
        <Rule color=""MarkupKeyword"">x:(?:Type|Static|Null|Array|Reference|Key|Name)\b</Rule>
        <Rule color=""AttributeName"">\b[\w\.]+(?=\s*=)</Rule>
        <Rule color=""MarkupParameter"">[^,\}\s=""']+</Rule>
    </RuleSet>
</SyntaxDefinition>";

        #endregion Smart AvalonEdit Integration & Adaptive Syntax Theme
    }
}