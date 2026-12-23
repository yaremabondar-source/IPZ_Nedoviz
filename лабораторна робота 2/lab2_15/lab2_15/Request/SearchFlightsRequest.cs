using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Пошук авіарейсу» (лаб. 2 – мок).</summary>
public static class SearchFlightsRequest
{
    public static Task<List<FlightDto>> Send(string departure, string arrival, DateTime? date) =>
        MockServer.Run(() => MockServer.SearchFlights(departure, arrival, date));
}
