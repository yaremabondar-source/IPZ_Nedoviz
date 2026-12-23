using lab4_15.Server.api.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_15.Server.api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<TicketClass> TicketClasses => Set<TicketClass>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<TicketClass>(e => e.HasOne(x => x.Flight).WithMany(x => x.TicketClasses).HasForeignKey(x => x.FlightId));
        b.Entity<Ticket>(e =>
        {
            e.HasOne(x => x.Flight).WithMany().HasForeignKey(x => x.FlightId);
            e.HasOne(x => x.TicketClass).WithMany().HasForeignKey(x => x.TicketClassId);
            e.Property(x => x.Status).HasConversion<string>();
        });
    }
}
