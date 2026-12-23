using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Купівля авіаквитків» (лаб. 2 – мок).</summary>
public static class BuyTicketRequest
{
    public static Task<TicketDto> Send(int flightId, int ticketClassId, string passengerName) =>
        MockServer.Run(() => MockServer.BuyTicket(flightId, ticketClassId, passengerName));
}
