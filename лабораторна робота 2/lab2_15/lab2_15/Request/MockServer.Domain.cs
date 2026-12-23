using lab2_15.Entity;
using lab2_15.Infrastructure;

namespace lab2_15.Request;

public static partial class MockServer
{
    public static readonly string[] ClassNames = { "Економ", "Бізнес", "Перший клас" };
    private static readonly TimeSpan ReservationLifetime = TimeSpan.FromMinutes(10);

    private class MockFlight
    {
        public int Id;
        public string Departure = "";
        public string Arrival = "";
        public DateTime DepartureAt;
        public int FlightTimeMinutes;
    }

    private class MockTicketClass
    {
        public int Id;
        public int FlightId;
        public string ClassName = "";
        public decimal Price;
        public int TotalSeats;
        public int AvailableSeats;
    }

    private class MockTicket
    {
        public int Id;
        public int FlightId;
        public int TicketClassId;
        public string PassengerName = "";
        public string Status = "";
        public DateTime? ReservedUntil;
    }

    private static readonly List<MockFlight> Flights = new();
    private static readonly List<MockTicketClass> TicketClasses = new();
    private static readonly List<MockTicket> Tickets = new();

    static partial void InitDomain()
    {
        var anchor = DateTime.Now.Date;
        var fid = 1; var tcid = 1;
        foreach (var (departure, arrival, dayOffset, time, flightTime) in MockData.Flights)
        {
            var t = TimeSpan.Parse(time);
            var flight = new MockFlight { Id = fid++, Departure = departure, Arrival = arrival, DepartureAt = anchor.AddDays(dayOffset) + t, FlightTimeMinutes = flightTime };
            Flights.Add(flight);
            TicketClasses.Add(new MockTicketClass { Id = tcid++, FlightId = flight.Id, ClassName = "Економ", Price = 1500 + flightTime * 3, TotalSeats = 30, AvailableSeats = 26 });
            TicketClasses.Add(new MockTicketClass { Id = tcid++, FlightId = flight.Id, ClassName = "Бізнес", Price = 4000 + flightTime * 8, TotalSeats = 10, AvailableSeats = 9 });
        }
    }

    public static FlightDto AddFlight(string departure, string arrival, DateTime departureAt, int flightTimeMinutes)
    {
        ValidateFlight(departure, arrival, departureAt, flightTimeMinutes);
        if (Flights.Any(f => f.Departure == departure && f.Arrival == arrival && f.DepartureAt == departureAt))
            throw new ApiException("CONFLICT", "Такий авіарейс уже існує.");

        var flight = new MockFlight { Id = Flights.Count == 0 ? 1 : Flights.Max(f => f.Id) + 1, Departure = departure, Arrival = arrival, DepartureAt = departureAt, FlightTimeMinutes = flightTimeMinutes };
        Flights.Add(flight);
        return ToDto(flight);
    }

    public static TicketClassDto AddTicketClass(int flightId, string className, int quantity, decimal price)
    {
        if (!ClassNames.Contains(className)) throw new ApiException("VALIDATION", $"Клас квитків має бути одним з: {string.Join(", ", ClassNames)}.");
        if (quantity <= 0) throw new ApiException("VALIDATION", "Кількість квитків має бути більшою за нуль.");
        if (price <= 0) throw new ApiException("VALIDATION", "Ціна має бути більшою за нуль.");
        FindFlight(flightId);
        if (TicketClasses.Any(t => t.FlightId == flightId && t.ClassName == className))
            throw new ApiException("CONFLICT", "Для цього авіарейсу вже додано квитки такого класу.");

        var tc = new MockTicketClass { Id = TicketClasses.Count == 0 ? 1 : TicketClasses.Max(t => t.Id) + 1, FlightId = flightId, ClassName = className, Price = price, TotalSeats = quantity, AvailableSeats = quantity };
        TicketClasses.Add(tc);
        return ToDto(tc);
    }

    public static List<FlightDto> SearchFlights(string departure, string arrival, DateTime? date)
    {
        var q = Flights.AsEnumerable();
        if (departure.Length > 0) q = q.Where(f => f.Departure == departure);
        if (arrival.Length > 0) q = q.Where(f => f.Arrival == arrival);
        if (date.HasValue) q = q.Where(f => f.DepartureAt.Date == date.Value.Date);
        return q.OrderBy(f => f.DepartureAt).Select(ToDto).ToList();
    }

    public static FlightDetailsDto FlightDetails(int flightId)
    {
        ReleaseExpired();
        var f = FindFlight(flightId);
        var dto = new FlightDetailsDto { Id = f.Id, Departure = f.Departure, Arrival = f.Arrival, DepartureAt = f.DepartureAt.ToString("s"), FlightTimeMinutes = f.FlightTimeMinutes };
        dto.TicketClasses = TicketClasses.Where(t => t.FlightId == flightId).Select(ToDto).ToList();
        return dto;
    }

    public static FlightDto UpdateFlight(int flightId, string departure, string arrival, DateTime departureAt, int flightTimeMinutes)
    {
        ValidateFlight(departure, arrival, departureAt, flightTimeMinutes);
        var f = FindFlight(flightId);
        f.Departure = departure; f.Arrival = arrival; f.DepartureAt = departureAt; f.FlightTimeMinutes = flightTimeMinutes;
        return ToDto(f);
    }

    public static TicketDto BuyTicket(int flightId, int ticketClassId, string passengerName)
    {
        ReleaseExpired();
        TakeSeat(flightId, ticketClassId, passengerName);
        var ticket = new MockTicket { Id = Tickets.Count == 0 ? 1 : Tickets.Max(t => t.Id) + 1, FlightId = flightId, TicketClassId = ticketClassId, PassengerName = passengerName, Status = "Purchased" };
        Tickets.Add(ticket);
        return ToDto(ticket);
    }

    public static TicketDto ReserveTicket(int flightId, int ticketClassId, string passengerName)
    {
        ReleaseExpired();
        TakeSeat(flightId, ticketClassId, passengerName);
        var ticket = new MockTicket
        {
            Id = Tickets.Count == 0 ? 1 : Tickets.Max(t => t.Id) + 1, FlightId = flightId, TicketClassId = ticketClassId,
            PassengerName = passengerName, Status = "Reserved", ReservedUntil = DateTime.Now + ReservationLifetime
        };
        Tickets.Add(ticket);
        return ToDto(ticket);
    }

    public static RoutesResultDto FindRoutes(string departure, string arrival, DateTime date)
    {
        if (departure.Length == 0 || arrival.Length == 0) throw new ApiException("VALIDATION", "Вкажіть пункти вильоту й прильоту.");
        if (departure.Equals(arrival, StringComparison.OrdinalIgnoreCase)) throw new ApiException("VALIDATION", "Пункт вильоту не може збігатися з пунктом прильоту.");

        var dayFlights = Flights.Where(f => f.DepartureAt.Date == date.Date).ToList();
        var direct = dayFlights.Where(f => f.Departure == departure && f.Arrival == arrival).OrderBy(f => f.FlightTimeMinutes).ToList();
        if (direct.Count > 0)
            return new RoutesResultDto { Direct = true, Routes = new List<RouteDto> { new() { TotalMinutes = direct[0].FlightTimeMinutes, Flights = direct.Select(ToDto).ToList() } } };

        var routes = new List<RouteDto>();
        foreach (var first in dayFlights.Where(f => f.Departure == departure))
            foreach (var second in dayFlights.Where(f => f.Departure == first.Arrival && f.Arrival == arrival && f.DepartureAt > first.DepartureAt.AddMinutes(first.FlightTimeMinutes)))
                routes.Add(new RouteDto { TotalMinutes = first.FlightTimeMinutes + second.FlightTimeMinutes, Flights = new List<FlightDto> { ToDto(first), ToDto(second) } });

        return new RoutesResultDto { Direct = false, Routes = routes.OrderBy(r => r.TotalMinutes).ToList() };
    }

    private static void ReleaseExpired()
    {
        var now = DateTime.Now;
        foreach (var t in Tickets.Where(t => t.Status == "Reserved" && t.ReservedUntil != null && t.ReservedUntil <= now))
        {
            t.Status = "Cancelled";
            var tc = TicketClasses.FirstOrDefault(x => x.Id == t.TicketClassId);
            if (tc != null) tc.AvailableSeats += 1;
        }
    }

    private static MockTicketClass TakeSeat(int flightId, int ticketClassId, string passengerName)
    {
        if (passengerName.Length < 3) throw new ApiException("VALIDATION", "Ім'я пасажира має містити щонайменше 3 символи.");
        var tc = TicketClasses.FirstOrDefault(t => t.Id == ticketClassId && t.FlightId == flightId)
                 ?? throw new ApiException("NOT_FOUND", "Клас квитків для цього авіарейсу не знайдено.");
        if (tc.AvailableSeats <= 0) throw new ApiException("CONFLICT", "Вільних місць цього класу немає.");
        tc.AvailableSeats -= 1;
        return tc;
    }

    private static MockFlight FindFlight(int id) =>
        Flights.FirstOrDefault(f => f.Id == id) ?? throw new ApiException("NOT_FOUND", "Авіарейс не знайдено.");

    private static void ValidateFlight(string departure, string arrival, DateTime departureAt, int flightTimeMinutes)
    {
        if (departure.Length < 3) throw new ApiException("VALIDATION", "Пункт вильоту має містити щонайменше 3 символи.");
        if (arrival.Length < 3) throw new ApiException("VALIDATION", "Пункт прильоту має містити щонайменше 3 символи.");
        if (departure.Equals(arrival, StringComparison.OrdinalIgnoreCase)) throw new ApiException("VALIDATION", "Пункт вильоту не може збігатися з пунктом прильоту.");
        if (departureAt <= DateTime.Now) throw new ApiException("VALIDATION", "Дата й час вильоту мають бути в майбутньому.");
        if (flightTimeMinutes <= 0 || flightTimeMinutes > 1440) throw new ApiException("VALIDATION", "Тривалість польоту має бути від 1 до 1440 хвилин.");
    }

    private static FlightDto ToDto(MockFlight f) =>
        new() { Id = f.Id, Departure = f.Departure, Arrival = f.Arrival, DepartureAt = f.DepartureAt.ToString("s"), FlightTimeMinutes = f.FlightTimeMinutes };

    private static TicketClassDto ToDto(MockTicketClass t) =>
        new() { Id = t.Id, FlightId = t.FlightId, ClassName = t.ClassName, Price = t.Price, TotalSeats = t.TotalSeats, AvailableSeats = t.AvailableSeats };

    private static TicketDto ToDto(MockTicket t) =>
        new() { Id = t.Id, FlightId = t.FlightId, TicketClassId = t.TicketClassId, PassengerName = t.PassengerName, Status = t.Status, ReservedUntil = t.ReservedUntil?.ToString("s") };
}
