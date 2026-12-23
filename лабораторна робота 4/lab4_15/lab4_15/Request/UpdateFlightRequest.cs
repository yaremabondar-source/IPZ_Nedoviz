using lab4_15.Entity;

namespace lab4_15.Request;

/// <summary>Сценарій «Оновлення інформації про авіарейс»: команда updateflight.</summary>
public static class UpdateFlightRequest
{
    public static async Task<FlightDto> Send(int flightId, string departure, string arrival, DateTime departureAt, int flightTimeMinutes)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "updateflight", flightId = flightId, departure = departure, arrival = arrival, date = departureAt.ToString("s"), flightTime = flightTimeMinutes
        });
        return NetworkClient.Read<FlightDto>(data);
    }
}
