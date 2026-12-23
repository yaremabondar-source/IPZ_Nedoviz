using lab2_15.Entity;

namespace lab2_15.Request;

/// <summary>Сценарій «Додавання квитків до авіарейсу» (лаб. 2 – мок).</summary>
public static class AddTicketClassRequest
{
    public static Task<TicketClassDto> Send(int flightId, string className, int quantity, decimal price) =>
        MockServer.Run(() => MockServer.AddTicketClass(flightId, className, quantity, price));
}
