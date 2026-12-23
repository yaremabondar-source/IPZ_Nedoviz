using lab4_15.Entity;

namespace lab4_15.Request;

/// <summary>Сценарій «Пошук авіарейсу»: команда searchflights.</summary>
public static class SearchFlightsRequest
{
    public static async Task<List<FlightDto>> Send(string departure, string arrival, DateTime? date)
    {
        var data = await NetworkClient.SendAsync(new { command = "searchflights", departure = departure, arrival = arrival, date = date?.ToString("s") ?? "" });
        return NetworkClient.Read<List<FlightDto>>(data.GetProperty("flights"));
    }
}
