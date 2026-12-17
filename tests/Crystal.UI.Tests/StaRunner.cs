using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Tests;

/// <summary>Гоняет действие на STA-потоке с живым WPF Dispatcher — без него WPF-типы не создаются.</summary>
internal static class StaRunner
{
    private static readonly Lazy<Dispatcher> _dispatcher = new(Start, LazyThreadSafetyMode.ExecutionAndPublication);

    public static void Run(Action action)
    {
        var dispatcher = _dispatcher.Value;
        Exception? error = null;

        dispatcher.Invoke(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });

        if (error is not null)
            ExceptionDispatchInfo.Capture(error).Throw();
    }

    private static Dispatcher Start()
    {
        var ready = new ManualResetEventSlim();
        Dispatcher? dispatcher = null;

        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
            dispatcher = Dispatcher.CurrentDispatcher;

            // Одно Application на процесс, как App.xaml в реальном WPF-приложении:
            // без Application.Current WPF не ищет implicit-стили в ресурсах приложения
            // (ShouldLookupImplicitStyles), и контрол с DefaultStyleKey (например Tag) падает
            // на ThemeStyle из Themes/Generic.xaml, где Style задаёт OverridesDefaultStyle.
            if (System.Windows.Application.Current is null)
                _ = new System.Windows.Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };

            ready.Set();
            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = "Crystal.UI.Tests STA"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        ready.Wait();
        return dispatcher!;
    }
}
