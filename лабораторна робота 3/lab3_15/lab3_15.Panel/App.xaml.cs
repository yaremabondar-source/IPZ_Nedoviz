using System.Windows;
using System.Windows.Threading;
using lab3_15_panel.Infrastructure;
using lab3_15_panel.Request;

namespace lab3_15_panel;

public partial class App : Application
{
    public App()
    {
        // Остання лінія захисту: жодна помилка не повинна «валити» програму мовчки.
        DispatcherUnhandledException += OnUnhandledException;
        // Кожне натискання кнопки після входу передається на сервер і видно в його терміналі.
        Session.TrackButtonClicks();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (Session.IsLoggedIn) LoginRequest.Logout();
        base.OnExit(e);
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        ErrorHelper.Show(e.Exception, "виконати дію");
        e.Handled = true;
    }
}
