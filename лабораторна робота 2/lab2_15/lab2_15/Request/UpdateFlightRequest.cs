using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Оновлення інформації про авіарейс» (лаб. 2 – мок).</summary>
public static class UpdateFlightRequest
{
    public static Task<FlightDto> Send(int flightId, string departure, string arrival, DateTime departureAt, int flightTimeMinutes) =>
        MockServer.Run(() => MockServer.UpdateFlight(flightId, departure, arrival, departureAt, flightTimeMinutes));
}
