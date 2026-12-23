using lab4_15.Entity;

namespace lab4_15.Request;

/// <summary>Сценарій «Перегляд інформації про авіарейс»: команда flightdetails.</summary>
public static class FlightDetailsRequest
{
    public static async Task<FlightDetailsDto> Send(int flightId)
    {
        var data = await NetworkClient.SendAsync(new { command = "flightdetails", flightId = flightId });
        return NetworkClient.Read<FlightDetailsDto>(data);
    }
}
