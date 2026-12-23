using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using lab3_15_panel.Request;

namespace lab3_15_panel.Infrastructure;

/// <summary>
/// Сесія панелі: логін користувача, під яким відкрито цю панель.
/// Логін додається до кожного запиту, тому сервер бачить, хто і в якому вікні що натискає.
/// </summary>
public static class Session
{
    public static string? Login { get; set; }

    public static bool IsLoggedIn => !string.IsNullOrEmpty(Login);

    /// <summary>Назва вікна, з якого зараз працює користувач (лише в UI-потоці).</summary>
    public static string? ActiveWindowTitle()
    {
        var app = Application.Current;
        if (app == null || !app.Dispatcher.CheckAccess()) return null;
        var active = app.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        return active?.Title;
    }

    /// <summary>Підписує всі кнопки панелі: кожне натискання передається на сервер для журналу.</summary>
    public static void TrackButtonClicks()
    {
        EventManager.RegisterClassHandler(typeof(ButtonBase), ButtonBase.ClickEvent, new RoutedEventHandler(OnAnyButtonClick));
    }

    private static void OnAnyButtonClick(object sender, RoutedEventArgs e)
    {
        if (!IsLoggedIn || sender is not ButtonBase button) return;
        var text = button.Content switch
        {
            string s => s,
            TextBlock tb => tb.Text,
            _ => button.Name
        };
        var window = Window.GetWindow(button)?.Title ?? "";
        _ = NetworkClient.SendQuietAsync(new { command = "click", button = text, panel = window });
    }
}
