using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Перегляд інформації про авіарейс» (лаб. 2 – мок).</summary>
public static class FlightDetailsRequest
{
    public static Task<FlightDetailsDto> Send(int flightId) =>
        MockServer.Run(() => MockServer.FlightDetails(flightId));
}
