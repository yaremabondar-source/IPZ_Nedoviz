using lab4_15.Server.api.Models;
using lab4_15.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_15.Server.api.Services;

public class FlightService
{
    private readonly AppDbContext _db;

    public FlightService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Flight> AddAsync(string departure, string arrival, DateTime departureAt, int flightTimeMinutes, CancellationToken ct)
    {
        Validate(departure, arrival, departureAt, flightTimeMinutes);
        if (await _db.Flights.AnyAsync(f => f.Departure == departure && f.Arrival == arrival && f.DepartureAt == departureAt, ct))
            throw new AppException("CONFLICT", "Такий авіарейс уже існує.");

        var flight = new Flight { Departure = departure, Arrival = arrival, DepartureAt = departureAt, FlightTimeMinutes = flightTimeMinutes };
        _db.Flights.Add(flight);
        await _db.SaveChangesAsync(ct);
        return flight;
    }

    public async Task<Flight> UpdateAsync(int id, string departure, string arrival, DateTime departureAt, int flightTimeMinutes, CancellationToken ct)
    {
        Validate(departure, arrival, departureAt, flightTimeMinutes);
        var flight = await _db.Flights.FirstOrDefaultAsync(f => f.Id == id, ct)
                     ?? throw new AppException("NOT_FOUND", "Авіарейс не знайдено.");
        flight.Departure = departure;
        flight.Arrival = arrival;
        flight.DepartureAt = departureAt;
        flight.FlightTimeMinutes = flightTimeMinutes;
        await _db.SaveChangesAsync(ct);
        return flight;
    }

    /// <summary>Пошук авіарейсу за пунктами вильоту/прильоту; дата – необов'язковий фільтр (той самий день).</summary>
    public async Task<List<Flight>> SearchAsync(string departure, string arrival, DateTime? date, CancellationToken ct)
    {
        var q = _db.Flights.AsQueryable();
        if (departure.Length > 0) q = q.Where(f => f.Departure == departure);
        if (arrival.Length > 0) q = q.Where(f => f.Arrival == arrival);
        if (date.HasValue) q = q.Where(f => f.DepartureAt.Date == date.Value.Date);
        return await q.OrderBy(f => f.DepartureAt).ToListAsync(ct);
    }

    public async Task<Flight> DetailsAsync(int id, CancellationToken ct) =>
        await _db.Flights.Include(f => f.TicketClasses).FirstOrDefaultAsync(f => f.Id == id, ct)
        ?? throw new AppException("NOT_FOUND", "Авіарейс не знайдено.");

    /// <summary>Прямі рейси, якщо є; інакше маршрути з однією пересадкою, відсортовані за сумарним часом польоту.</summary>
    public async Task<(bool direct, List<List<Flight>> routes)> FindRoutesAsync(string departure, string arrival, DateTime date, CancellationToken ct)
    {
        if (departure.Length == 0 || arrival.Length == 0) throw new AppException("VALIDATION", "Вкажіть пункти вильоту й прильоту.");
        if (departure.Equals(arrival, StringComparison.OrdinalIgnoreCase)) throw new AppException("VALIDATION", "Пункт вильоту не може збігатися з пунктом прильоту.");

        var flights = await _db.Flights.Where(f => f.DepartureAt.Date == date.Date).ToListAsync(ct);
        var direct = flights.Where(f => f.Departure == departure && f.Arrival == arrival).OrderBy(f => f.FlightTimeMinutes).ToList();
        if (direct.Count > 0) return (true, new List<List<Flight>> { direct });

        var routes = new List<List<Flight>>();
        foreach (var first in flights.Where(f => f.Departure == departure))
        {
            foreach (var second in flights.Where(f => f.Departure == first.Arrival && f.Arrival == arrival && f.DepartureAt > first.DepartureAt.AddMinutes(first.FlightTimeMinutes)))
                routes.Add(new List<Flight> { first, second });
        }
        return (false, routes.OrderBy(r => r.Sum(f => f.FlightTimeMinutes)).ToList());
    }

    private static void Validate(string departure, string arrival, DateTime departureAt, int flightTimeMinutes)
    {
        if (departure.Length < 3) throw new AppException("VALIDATION", "Пункт вильоту має містити щонайменше 3 символи.");
        if (arrival.Length < 3) throw new AppException("VALIDATION", "Пункт прильоту має містити щонайменше 3 символи.");
        if (departure.Equals(arrival, StringComparison.OrdinalIgnoreCase)) throw new AppException("VALIDATION", "Пункт вильоту не може збігатися з пунктом прильоту.");
        if (departureAt <= DateTime.Now) throw new AppException("VALIDATION", "Дата й час вильоту мають бути в майбутньому.");
        if (flightTimeMinutes <= 0 || flightTimeMinutes > 1440) throw new AppException("VALIDATION", "Тривалість польоту має бути від 1 до 1440 хвилин.");
    }
}
