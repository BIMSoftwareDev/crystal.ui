namespace Crystal.UI.Controls
{
    /// <summary>Severity level of a dialog, which selects its status icon and accent color.</summary>
    public enum DialogLevelType
    {
        /// <summary>No severity level: the dialog shows no status icon and no accent color.</summary>
        None,
        /// <summary>Informational dialog, shown with the info banner icon and accent.</summary>
        Info,
        /// <summary>Error dialog, shown with the error banner icon and accent.</summary>
        Error,
        /// <summary>Warning dialog, shown with the warning banner icon and accent.</summary>
        Warning,
        /// <summary>Success dialog, shown with the success banner icon and accent.</summary>
        Success,
    }

    /// <summary>Visual style of the accept button of a dialog.</summary>
    public enum AcceptButtonType
    {
        /// <summary>Neutral accept button in the primary accent.</summary>
        Default = 0,
        /// <summary>Destructive accept button in the danger accent, for actions that remove data.</summary>
        Destructive = 1
    }
}