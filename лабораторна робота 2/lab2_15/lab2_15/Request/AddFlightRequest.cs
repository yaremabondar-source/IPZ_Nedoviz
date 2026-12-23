using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Додавання авіарейсу» (лаб. 2 – мок).</summary>
public static class AddFlightRequest
{
    public static Task<FlightDto> Send(string departure, string arrival, DateTime departureAt, int flightTimeMinutes) =>
        MockServer.Run(() => MockServer.AddFlight(departure, arrival, departureAt, flightTimeMinutes));
}
