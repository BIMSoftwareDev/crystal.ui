using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace CrystalRevitPlugin;

/// <summary>
/// Stores the plugin window positions and sizes between Revit sessions —
/// in %LOCALAPPDATA%\CrystalRevitPlugin\window-state.json.
/// </summary>
public sealed class WindowPlacement
{
    private static readonly JsonSerializerOptions _json = new() { WriteIndented = true };

    internal sealed class State
    {
        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public bool Maximized { get; set; }
    }

    private readonly string _key;
    private readonly string _path;

    private WindowPlacement(string key)
    {
        _key = key;

        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CrystalRevitPlugin");

        _path = Path.Combine(dir, "window-state.json");
    }

    internal WindowPlacement(string directory, string key)
    {
        _key = key;
        _path = Path.Combine(directory, "window-state.json");
    }

    public static WindowPlacement For(string windowKey) => new(windowKey);

    /// <summary>Writes <paramref name="contents"/> via a same-directory temp file and an
    /// atomic replace (round-15 F15-CON-03): a concurrent reader never sees a truncated
    /// file, and a crashed writer leaves the previous state intact.</summary>
    internal static void WriteAllTextAtomic(string path, string contents)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, contents);
        if (File.Exists(path))
        {
            File.Replace(temp, path, null);
        }
        else
        {
            File.Move(temp, path);
        }
    }

    /// <summary>Restore the window position. Call before showing (before Show / ShowDialog).</summary>
    public void Restore(Window window)
    {
        var state = LoadState();
        if (state is null)
            return;

        // The window may be left off-screen (a monitor was disconnected) — then we centre it.
        var virtualScreen = new Rect(
            SystemParameters.VirtualScreenLeft,
            SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenWidth,
            SystemParameters.VirtualScreenHeight);

        var saved = new Rect(state.Left, state.Top, state.Width, state.Height);
        if (!virtualScreen.IntersectsWith(saved) || saved.Width < 200 || saved.Height < 150)
            return;

        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = state.Left;
        window.Top = state.Top;
        window.Width = state.Width;
        window.Height = state.Height;

        if (state.Maximized)
            window.WindowState = WindowState.Maximized;
    }

    /// <summary>Save the window position on close.</summary>
    public void Track(Window window)
    {
        window.Closing += (_, _) => Save(window);
    }

    internal void Save(Window window)
    {
        // For a maximized window Left/Top/Width/Height are the screen bounds, not its normal ones.
        var bounds = window.WindowState == WindowState.Normal
            ? new Rect(window.Left, window.Top, window.Width, window.Height)
            : window.RestoreBounds;

        var state = new State
        {
            Left = bounds.Left,
            Top = bounds.Top,
            Width = bounds.Width,
            Height = bounds.Height,
            Maximized = window.WindowState == WindowState.Maximized,
        };

        // Read-modify-write the shared file, retrying once on a sharing violation
        // (round-15 F15-CON-03): another Revit process of the same user may hold it
        // briefly. Failures are traced, never silent.
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                var all = ReadAll();
                all[_key] = state;

                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                WriteAllTextAtomic(_path, JsonSerializer.Serialize(all, _json));
                return;
            }
            catch (IOException ex) when (attempt == 0)
            {
                Trace.TraceWarning($"Saving the window position {_path} hit a sharing violation; retrying once: {ex.Message}");
            }
            catch (Exception ex)
            {
                Trace.TraceWarning($"Saving the window position {_path} failed: {ex.Message}");
                return;
            }
        }
    }


    private State? LoadState()
    {
        var all = ReadAll();
        return all.TryGetValue(_key, out var state) ? state : null;
    }

    /// <summary>Preserves an unreadable state file as <c>window-state.json.bak</c> and
    /// traces the loss (round-15 F15-CON-03): a corrupt or half-written file must never
    /// silently wipe every other window key on the next save.</summary>
    private void PreserveUnreadableFile(Exception ex)
    {
        try
        {
            File.Copy(_path, _path + ".bak", overwrite: true);
        }
        catch (Exception)
        {
            // Preserving the file is best effort; the trace below is the diagnostic.
        }

        Trace.TraceWarning($"Window placement state {_path} could not be read; the unreadable file was preserved as .bak: {ex.Message}");
    }

    internal Dictionary<string, State> ReadAll()
    {
        try
        {
            if (!File.Exists(_path))
                return new Dictionary<string, State>();

            return JsonSerializer.Deserialize<Dictionary<string, State>>(File.ReadAllText(_path), _json)
                   ?? new Dictionary<string, State>();
        }
        catch (Exception ex)
        {
            PreserveUnreadableFile(ex);
            return new Dictionary<string, State>();
        }
    }
}
