using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Пошук найефективнішого маршруту» (лаб. 2 – мок).</summary>
public static class FindRoutesRequest
{
    public static Task<RoutesResultDto> Send(string departure, string arrival, DateTime date) =>
        MockServer.Run(() => MockServer.FindRoutes(departure, arrival, date));
}
