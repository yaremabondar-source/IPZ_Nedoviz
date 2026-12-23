using lab2_15.Infrastructure;

namespace lab2_15.Request;

/// <summary>
/// Лаба 2: «сервер» у пам'яті – мережі й БД немає. Правила й тексти помилок такі самі, як у справжньому сервері (лаба 3).
/// Без облікових записів – діаграми лаби 1 не містять сценарію входу. AIR_MOCK_DOWN=1 імітує недоступний сервер.
/// Доменні методи додавати в цей самий клас (partial) у MockServer.Domain.cs.
/// </summary>
public static partial class MockServer
{
    private const int LatencyMs = 150;
    private static readonly object Sync = new();

    static partial void InitDomain();

    static MockServer()
    {
        InitDomain();
    }

    /// <summary>Імітація відповіді сервера: затримка (видно індикатор) + можливий збій «мережі».</summary>
    public static async Task<T> Run<T>(Func<T> action)
    {
        await Task.Delay(LatencyMs);
        if (Environment.GetEnvironmentVariable("AIR_MOCK_DOWN") == "1")
            throw new ApiException("SERVER_UNAVAILABLE", "Не вдалося підключитися до сервера. Запустіть серверну частину.");
        T result;
        lock (Sync)
        {
            result = action();
        }

        return await Task.FromResult(result);
    }
}
