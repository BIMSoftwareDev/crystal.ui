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

    private sealed class State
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

    public static WindowPlacement For(string windowKey) => new(windowKey);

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

    private void Save(Window window)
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

        try
        {
            var all = ReadAll();
            all[_key] = state;

            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, JsonSerializer.Serialize(all, _json));
        }
        catch (Exception)
        {
            // Window position is not a critical setting: a write error is not shown.
        }
    }

    private State? LoadState()
    {
        var all = ReadAll();
        return all.TryGetValue(_key, out var state) ? state : null;
    }

    private Dictionary<string, State> ReadAll()
    {
        try
        {
            if (!File.Exists(_path))
                return new Dictionary<string, State>();

            return JsonSerializer.Deserialize<Dictionary<string, State>>(File.ReadAllText(_path), _json)
                   ?? new Dictionary<string, State>();
        }
        catch (Exception)
        {
            return new Dictionary<string, State>();
        }
    }
}
