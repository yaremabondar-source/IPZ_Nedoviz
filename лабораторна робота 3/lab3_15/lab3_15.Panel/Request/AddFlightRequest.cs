using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Додавання авіарейсу»: команда addflight.</summary>
public static class AddFlightRequest
{
    public static async Task<FlightDto> Send(string departure, string arrival, DateTime departureAt, int flightTimeMinutes)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "addflight", departure = departure, arrival = arrival, date = departureAt.ToString("s"), flightTime = flightTimeMinutes
        });
        return NetworkClient.Read<FlightDto>(data);
    }
}
