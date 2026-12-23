using lab4_15.Server.api.Models;
using lab4_15.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_15.Server.api.Services;

public class TicketService
{
    private static readonly TimeSpan ReservationLifetime = TimeSpan.FromMinutes(10);

    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Ticket> BuyAsync(int flightId, int ticketClassId, string passengerName, CancellationToken ct)
    {
        await ReleaseExpiredAsync(ct);
        var tc = await TakeSeat(flightId, ticketClassId, passengerName, ct);
        var ticket = new Ticket
        {
            FlightId = flightId, TicketClassId = ticketClassId, PassengerName = passengerName,
            Status = TicketStatus.Purchased, CreatedAt = DateTime.Now
        };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);
        return ticket;
    }

    public async Task<Ticket> ReserveAsync(int flightId, int ticketClassId, string passengerName, CancellationToken ct)
    {
        await ReleaseExpiredAsync(ct);
        var tc = await TakeSeat(flightId, ticketClassId, passengerName, ct);
        var now = DateTime.Now;
        var ticket = new Ticket
        {
            FlightId = flightId, TicketClassId = ticketClassId, PassengerName = passengerName,
            Status = TicketStatus.Reserved, CreatedAt = now, ReservedUntil = now + ReservationLifetime
        };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);
        return ticket;
    }

    /// <summary>Знімає прострочені бронювання й повертає місця в продаж.</summary>
    public async Task ReleaseExpiredAsync(CancellationToken ct)
    {
        var now = DateTime.Now;
        var expired = await _db.Tickets.Include(t => t.TicketClass)
            .Where(t => t.Status == TicketStatus.Reserved && t.ReservedUntil != null && t.ReservedUntil <= now)
            .ToListAsync(ct);
        if (expired.Count == 0) return;
        foreach (var t in expired)
        {
            t.Status = TicketStatus.Cancelled;
            t.TicketClass.AvailableSeats += 1;
        }
        await _db.SaveChangesAsync(ct);
    }

    private async Task<TicketClass> TakeSeat(int flightId, int ticketClassId, string passengerName, CancellationToken ct)
    {
        if (passengerName.Length < 3) throw new AppException("VALIDATION", "Ім'я пасажира має містити щонайменше 3 символи.");
        var tc = await _db.TicketClasses.FirstOrDefaultAsync(t => t.Id == ticketClassId && t.FlightId == flightId, ct)
                 ?? throw new AppException("NOT_FOUND", "Клас квитків для цього авіарейсу не знайдено.");
        if (tc.AvailableSeats <= 0) throw new AppException("CONFLICT", "Вільних місць цього класу немає.");
        tc.AvailableSeats -= 1;
        return tc;
    }
}
