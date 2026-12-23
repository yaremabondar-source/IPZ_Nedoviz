namespace lab3_15_panel.Entity;

public class FlightDto
{
    public int Id { get; set; }
    public string Departure { get; set; } = "";
    public string Arrival { get; set; } = "";
    public string DepartureAt { get; set; } = "";
    public int FlightTimeMinutes { get; set; }
}

public class TicketClassDto
{
    public int Id { get; set; }
    public int FlightId { get; set; }
    public string ClassName { get; set; } = "";
    public decimal Price { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
}

public class FlightDetailsDto : FlightDto
{
    public List<TicketClassDto> TicketClasses { get; set; } = new();
}

public class TicketDto
{
    public int Id { get; set; }
    public int FlightId { get; set; }
    public int TicketClassId { get; set; }
    public string PassengerName { get; set; } = "";
    public string Status { get; set; } = "";
    public string? ReservedUntil { get; set; }
}

public class RouteDto
{
    public int TotalMinutes { get; set; }
    public List<FlightDto> Flights { get; set; } = new();
}

public class RoutesResultDto
{
    public bool Direct { get; set; }
    public List<RouteDto> Routes { get; set; } = new();
}
