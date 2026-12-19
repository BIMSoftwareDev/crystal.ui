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
    /// <summary>
    /// TabAssist part with the attached properties of closing and adding tabs: the closable flag, the close button
    /// display, middle click closing, the close command and the add tab button.
    /// </summary>
    public static partial class TabAssist
    {
        #region Tab Closing & Add Tab

        /// <summary>Identifies the attached property that says whether the tabs of the control can be closed. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty AreTabsClosableProperty =
            DependencyProperty.RegisterAttached(
                "AreTabsClosable",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets whether the tabs of the control can be closed.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetAreTabsClosable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AreTabsClosableProperty);
        }

        /// <summary>Sets whether the tabs of the control can be closed.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAreTabsClosable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AreTabsClosableProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that says when the close button of a tab is visible. Default is <c>Always</c>.</summary>
        public static readonly DependencyProperty CloseButtonDisplayProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonDisplay",
                typeof(TabCloseButtonDisplay),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(TabCloseButtonDisplay.Always));

        /// <summary>Gets when the close button of a tab is visible.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static TabCloseButtonDisplay GetCloseButtonDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TabCloseButtonDisplay)element.GetValue(CloseButtonDisplayProperty);
        }

        /// <summary>Sets when the close button of a tab is visible.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCloseButtonDisplay(DependencyObject element, TabCloseButtonDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseButtonDisplayProperty, value);
        }

        /// <summary>Identifies the attached property that says whether a middle click closes the tab. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty CloseOnMiddleClickProperty =
            DependencyProperty.RegisterAttached(
                "CloseOnMiddleClick",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether a middle click closes the tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetCloseOnMiddleClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(CloseOnMiddleClickProperty);
        }

        /// <summary>Sets whether a middle click closes the tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCloseOnMiddleClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseOnMiddleClickProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that says whether a closed tab is removed from the control when no close command is set. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty AutoRemoveOnCloseProperty =
            DependencyProperty.RegisterAttached(
                "AutoRemoveOnClose",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether a closed tab is removed from the control when no close command is set.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetAutoRemoveOnClose(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AutoRemoveOnCloseProperty);
        }

        /// <summary>Sets whether a closed tab is removed from the control when no close command is set.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAutoRemoveOnClose(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AutoRemoveOnCloseProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that holds the command run when a tab is closed.</summary>
        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommand",
                typeof(ICommand),
                typeof(TabAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the command run when a tab is closed.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ICommand? GetCloseCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CloseCommandProperty);
        }

        /// <summary>Sets the command run when a tab is closed.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCloseCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandProperty, value);
        }

        /// <summary>Identifies the attached property that says whether the add tab button is shown. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty CanUserAddTabProperty =
            DependencyProperty.RegisterAttached(
                "CanUserAddTab",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets whether the add tab button is shown.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetCanUserAddTab(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(CanUserAddTabProperty);
        }

        /// <summary>Sets whether the add tab button is shown.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCanUserAddTab(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CanUserAddTabProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that holds the command run by the add tab button.</summary>
        public static readonly DependencyProperty AddTabCommandProperty =
            DependencyProperty.RegisterAttached(
                "AddTabCommand",
                typeof(ICommand),
                typeof(TabAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the command run by the add tab button.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ICommand? GetAddTabCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(AddTabCommandProperty);
        }

        /// <summary>Sets the command run by the add tab button.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAddTabCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabCommandProperty, value);
        }

        /// <summary>Identifies the attached property that holds the parameter passed to the add tab command.</summary>
        public static readonly DependencyProperty AddTabCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "AddTabCommandParameter",
                typeof(object),
                typeof(TabAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the parameter passed to the add tab command.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetAddTabCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(AddTabCommandParameterProperty);
        }

        /// <summary>Sets the parameter passed to the add tab command.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAddTabCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabCommandParameterProperty, value);
        }

        /// <summary>Identifies the attached property that holds the tooltip of the add tab button.</summary>
        public static readonly DependencyProperty AddTabToolTipProperty =
            DependencyProperty.RegisterAttached(
                "AddTabToolTip",
                typeof(object),
                typeof(TabAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the tooltip of the add tab button.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetAddTabToolTip(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(AddTabToolTipProperty);
        }

        /// <summary>Sets the tooltip of the add tab button.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAddTabToolTip(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabToolTipProperty, value);
        }

        #endregion Tab Closing & Add Tab

    }
}
