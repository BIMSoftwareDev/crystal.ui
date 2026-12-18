using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Tests;

/// <summary>Runs an action on an STA thread with a live WPF Dispatcher — without it WPF types cannot be created.</summary>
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

            // One Application per process, like App.xaml in a real WPF application:
            // without Application.Current WPF does not look up implicit styles in the application resources
            // (ShouldLookupImplicitStyles), and a control with a DefaultStyleKey (Tag, for example) falls back
            // to the ThemeStyle from Themes/Generic.xaml, where the Style sets OverridesDefaultStyle.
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
