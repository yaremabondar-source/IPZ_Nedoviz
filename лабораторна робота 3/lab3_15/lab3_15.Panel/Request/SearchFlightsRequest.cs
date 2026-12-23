using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Пошук авіарейсу»: команда searchflights.</summary>
public static class SearchFlightsRequest
{
    public static async Task<List<FlightDto>> Send(string departure, string arrival, DateTime? date)
    {
        var data = await NetworkClient.SendAsync(new { command = "searchflights", departure = departure, arrival = arrival, date = date?.ToString("s") ?? "" });
        return NetworkClient.Read<List<FlightDto>>(data.GetProperty("flights"));
    }
}
