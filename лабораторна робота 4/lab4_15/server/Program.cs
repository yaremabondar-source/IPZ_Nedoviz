using lab4_15.Server;
using lab4_15.Server.api;
using lab4_15.Server.api.Services;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

var dbPath = Path.GetFullPath(builder.Configuration["Database:Path"] ?? "app.db");
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped<FlightService>();
builder.Services.AddScoped<TicketClassService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddSingleton<CommandDispatcher>();
builder.Services.AddSingleton<TcpServer>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

// Створення таблиць, якщо файлу БД ще немає
var logger = host.Services.GetRequiredService<ILogger<Program>>();
try
{
    using var scope = host.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    logger.LogInformation("База даних: {Path} (авіарейсів: {Flights})", dbPath, db.Flights.Count());
}
catch (Exception ex)
{
    logger.LogCritical(ex, "Не вдалося відкрити базу даних '{Path}': {Message}. Перевірте права доступу до папки.", dbPath, ex.Message);
    return 1;
}

await host.RunAsync();
return Environment.ExitCode;
