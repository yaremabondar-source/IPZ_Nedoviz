using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Бронювання авіаквитків»: команда reserveticket.</summary>
public static class ReserveTicketRequest
{
    public static async Task<TicketDto> Send(int flightId, int ticketClassId, string passengerName)
    {
        var data = await NetworkClient.SendAsync(new { command = "reserveticket", flightId = flightId, ticketClassId = ticketClassId, passengerName = passengerName });
        return NetworkClient.Read<TicketDto>(data);
    }
}
