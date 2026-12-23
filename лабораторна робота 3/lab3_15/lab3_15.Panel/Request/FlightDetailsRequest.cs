using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Перегляд інформації про авіарейс»: команда flightdetails.</summary>
public static class FlightDetailsRequest
{
    public static async Task<FlightDetailsDto> Send(int flightId)
    {
        var data = await NetworkClient.SendAsync(new { command = "flightdetails", flightId = flightId });
        return NetworkClient.Read<FlightDetailsDto>(data);
    }
}
