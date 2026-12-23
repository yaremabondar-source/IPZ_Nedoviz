using lab4_15.Server.api.Models;
using lab4_15.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_15.Server.api.Services;

public class TicketClassService
{
    public static readonly string[] ClassNames = { "Економ", "Бізнес", "Перший клас" };

    private readonly AppDbContext _db;

    public TicketClassService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Додавання квитків до авіарейсу: кількість, ціна та клас.</summary>
    public async Task<TicketClass> AddAsync(int flightId, string className, int quantity, decimal price, CancellationToken ct)
    {
        if (!ClassNames.Contains(className)) throw new AppException("VALIDATION", $"Клас квитків має бути одним з: {string.Join(", ", ClassNames)}.");
        if (quantity <= 0) throw new AppException("VALIDATION", "Кількість квитків має бути більшою за нуль.");
        if (price <= 0) throw new AppException("VALIDATION", "Ціна має бути більшою за нуль.");
        if (!await _db.Flights.AnyAsync(f => f.Id == flightId, ct)) throw new AppException("NOT_FOUND", "Авіарейс не знайдено.");
        if (await _db.TicketClasses.AnyAsync(t => t.FlightId == flightId && t.ClassName == className, ct))
            throw new AppException("CONFLICT", "Для цього авіарейсу вже додано квитки такого класу.");

        var tc = new TicketClass { FlightId = flightId, ClassName = className, Price = price, TotalSeats = quantity, AvailableSeats = quantity };
        _db.TicketClasses.Add(tc);
        await _db.SaveChangesAsync(ct);
        return tc;
    }
}
