namespace lab4_15.Server.api.Models;

public enum TicketStatus { Reserved, Purchased, Cancelled }

public class Ticket
{
    public int Id { get; set; }
    public int FlightId { get; set; }
    public int TicketClassId { get; set; }
    public string PassengerName { get; set; } = "";
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReservedUntil { get; set; }

    public Flight Flight { get; set; } = null!;
    public TicketClass TicketClass { get; set; } = null!;
}
