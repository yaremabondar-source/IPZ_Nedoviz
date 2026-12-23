using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Бронювання авіаквитків» (лаб. 2 – мок).</summary>
public static class ReserveTicketRequest
{
    public static Task<TicketDto> Send(int flightId, int ticketClassId, string passengerName) =>
        MockServer.Run(() => MockServer.ReserveTicket(flightId, ticketClassId, passengerName));
}
