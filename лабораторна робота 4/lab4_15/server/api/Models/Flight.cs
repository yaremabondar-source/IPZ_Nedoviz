namespace lab4_15.Server.api.Models;

public class Flight
{
    public int Id { get; set; }
    public string Departure { get; set; } = "";
    public string Arrival { get; set; } = "";
    public DateTime DepartureAt { get; set; }
    public int FlightTimeMinutes { get; set; }

    public List<TicketClass> TicketClasses { get; set; } = new();
}
