namespace lab4_15.Server.api.Models;

public class TicketClass
{
    public int Id { get; set; }
    public int FlightId { get; set; }
    public string ClassName { get; set; } = "";
    public decimal Price { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }

    public Flight Flight { get; set; } = null!;
}
