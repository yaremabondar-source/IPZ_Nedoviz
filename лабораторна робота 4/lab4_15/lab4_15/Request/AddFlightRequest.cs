using lab4_15.Entity;

namespace lab4_15.Request;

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
