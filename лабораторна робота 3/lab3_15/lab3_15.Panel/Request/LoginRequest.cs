namespace lab3_15_panel.Request;

/// <summary>Вхід і вихід з панелі: команди login і logout.</summary>
public static class LoginRequest
{
    public static async Task Send(string login, string password)
    {
        await NetworkClient.SendAsync(new { command = "login", login = login, password = password });
    }

    /// <summary>Повідомляє сервер, що панель закрито (не чекає довше 1,5 с і не кидає помилок).</summary>
    public static void Logout()
    {
        try
        {
            Task.Run(() => NetworkClient.SendQuietAsync(new { command = "logout" })).Wait(1500);
        }
        catch (Exception)
        {
            // панель закривається – помилки вже нікому показувати
        }
    }
}
