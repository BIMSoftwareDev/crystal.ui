using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    public static partial class TabAssist
    {
        #region Tab Closing & Add Tab

        public static readonly DependencyProperty AreTabsClosableProperty =
            DependencyProperty.RegisterAttached(
                "AreTabsClosable",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetAreTabsClosable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AreTabsClosableProperty);
        }

        public static void SetAreTabsClosable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AreTabsClosableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseButtonDisplayProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonDisplay",
                typeof(TabCloseButtonDisplay),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(TabCloseButtonDisplay.Always));

        public static TabCloseButtonDisplay GetCloseButtonDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TabCloseButtonDisplay)element.GetValue(CloseButtonDisplayProperty);
        }

        public static void SetCloseButtonDisplay(DependencyObject element, TabCloseButtonDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseButtonDisplayProperty, value);
        }

        public static readonly DependencyProperty CloseOnMiddleClickProperty =
            DependencyProperty.RegisterAttached(
                "CloseOnMiddleClick",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetCloseOnMiddleClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(CloseOnMiddleClickProperty);
        }

        public static void SetCloseOnMiddleClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseOnMiddleClickProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty AutoRemoveOnCloseProperty =
            DependencyProperty.RegisterAttached(
                "AutoRemoveOnClose",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetAutoRemoveOnClose(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AutoRemoveOnCloseProperty);
        }

        public static void SetAutoRemoveOnClose(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AutoRemoveOnCloseProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommand",
                typeof(ICommand),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCloseCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CloseCommandProperty);
        }

        public static void SetCloseCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CanUserAddTabProperty =
            DependencyProperty.RegisterAttached(
                "CanUserAddTab",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetCanUserAddTab(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(CanUserAddTabProperty);
        }

        public static void SetCanUserAddTab(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CanUserAddTabProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty AddTabCommandProperty =
            DependencyProperty.RegisterAttached(
                "AddTabCommand",
                typeof(ICommand),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static ICommand? GetAddTabCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(AddTabCommandProperty);
        }

        public static void SetAddTabCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabCommandProperty, value);
        }

        public static readonly DependencyProperty AddTabCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "AddTabCommandParameter",
                typeof(object),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static object? GetAddTabCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(AddTabCommandParameterProperty);
        }

        public static void SetAddTabCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabCommandParameterProperty, value);
        }

        public static readonly DependencyProperty AddTabToolTipProperty =
            DependencyProperty.RegisterAttached(
                "AddTabToolTip",
                typeof(object),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static object? GetAddTabToolTip(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(AddTabToolTipProperty);
        }

        public static void SetAddTabToolTip(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabToolTipProperty, value);
        }

        #endregion Tab Closing & Add Tab

    }
}
