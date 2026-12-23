using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Додавання квитків до авіарейсу»: команда addticketclass.</summary>
public static class AddTicketClassRequest
{
    public static async Task<TicketClassDto> Send(int flightId, string className, int quantity, decimal price)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "addticketclass", flightId = flightId, className = className, quantity = quantity, price = price
        });
        return NetworkClient.Read<TicketClassDto>(data);
    }
}
