using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace Crystal.UI.Internal
{
    /// <summary>
    /// The single clipboard-write policy of the library: another process may hold the clipboard
    /// briefly (RDP, a clipboard manager), so a write retries a few times before giving up
    /// (round-7 F7-ARCH-09; previously each dialog rolled its own copy of this).
    /// </summary>
    internal static class ClipboardCopy
    {
        /// <summary>One write attempt. <see langword="true"/> when the text is on the clipboard.</summary>
        internal static bool TrySetOnce(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            try
            {
                Clipboard.SetDataObject(text, copy: true);
                return true;
            }
            catch (Exception ex) when (ex is COMException or ExternalException)
            {
                return false;
            }
        }

        /// <summary>Up to five attempts, 20 ms apart; traces an error when the clipboard stays busy.</summary>
        internal static bool TrySetWithRetry(string? text)
        {
            for (var attempt = 0; attempt < 5; attempt++)
            {
                if (TrySetOnce(text))
                    return true;

                if (attempt < 4)
                    Thread.Sleep(20);
            }

            Trace.TraceError("Crystal.UI: clipboard stayed busy after retries; the text was not copied.");
            return false;
        }
    }
}
