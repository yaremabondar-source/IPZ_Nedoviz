using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Купівля авіаквитків»: команда buyticket.</summary>
public static class BuyTicketRequest
{
    public static async Task<TicketDto> Send(int flightId, int ticketClassId, string passengerName)
    {
        var data = await NetworkClient.SendAsync(new { command = "buyticket", flightId = flightId, ticketClassId = ticketClassId, passengerName = passengerName });
        return NetworkClient.Read<TicketDto>(data);
    }
}
