using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using lab4_15.Server.api.Models;
using lab4_15.Server.api.Protocol;
using lab4_15.Server.api.Services;
using Microsoft.EntityFrameworkCore;

namespace lab4_15.Server.api;

/// <summary>Розбирає JSON-запит, викликає потрібний сервіс і завжди повертає JSON-відповідь. Без облікових записів –
/// система бронювання квитків працює без авторизації (діаграми лаби 1 не містять сценарію входу).</summary>
public class CommandDispatcher
{
    private readonly ILogger<CommandDispatcher> _logger;

    public CommandDispatcher(ILogger<CommandDispatcher> logger)
    {
        _logger = logger;
    }

    public async Task<string> HandleAsync(string json, IServiceProvider services, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        string command = "?";
        try
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new AppException("BAD_JSON", "Порожній запит: очікується JSON-об'єкт.");

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON.");
            }

            using (doc)
            {
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON-об'єкт.");

                var req = new Req(doc.RootElement);
                command = req.Command;
                var reply = await ExecuteAsync(command, req, services, ct);
                _logger.LogInformation("{Command} → OK ({Ms} мс)", command, sw.ElapsedMilliseconds);
                return reply;
            }
        }
        catch (AppException ex)
        {
            _logger.LogWarning("{Command} → {Code}: {Message}", command, ex.Code, ex.Message);
            return Responses.Fail(ex.Code, ex.Message);
        }
        catch (OperationCanceledException)
        {
            throw; // таймаут/зупинку обробляє TcpServer
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "{Command}: помилка запису в БД", command);
            return Responses.Fail("DB_ERROR", "Не вдалося зберегти дані в базі. Спробуйте ще раз.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Command}: непередбачена помилка", command);
            return Responses.Fail("INTERNAL", "Внутрішня помилка сервера. Спробуйте пізніше.");
        }
    }

    private async Task<string> ExecuteAsync(string command, Req req, IServiceProvider sp, CancellationToken ct)
    {
        switch (command)
        {
            case "ping":
                return Responses.Ok(new { time = DateTime.Now.ToString("s") });

            case "addflight":
            {
                var f = await sp.GetRequiredService<FlightService>().AddAsync(
                    req.String("departure", 60), req.String("arrival", 60), ParseDate(req.String("date", 40)), req.Int("flightTime"), ct);
                return Responses.Ok(ToDto(f), "Авіарейс успішно додано.");
            }
            case "addticketclass":
            {
                var tc = await sp.GetRequiredService<TicketClassService>().AddAsync(
                    req.Int("flightId"), req.String("className", 30), req.Int("quantity"), req.Decimal("price"), ct);
                return Responses.Ok(ToDto(tc), "Квитки успішно додано до авіарейсу.");
            }
            case "searchflights":
            {
                DateTime? date = req.OptString("date") is { Length: > 0 } d ? ParseDate(d) : null;
                var flights = await sp.GetRequiredService<FlightService>().SearchAsync(
                    req.String("departure", 60, allowEmpty: true), req.String("arrival", 60, allowEmpty: true), date, ct);
                return Responses.Ok(new { total = flights.Count, flights = flights.Select(ToDto) });
            }
            case "flightdetails":
            {
                await sp.GetRequiredService<TicketService>().ReleaseExpiredAsync(ct);
                var f = await sp.GetRequiredService<FlightService>().DetailsAsync(req.Int("flightId"), ct);
                return Responses.Ok(new
                {
                    f.Id, f.Departure, f.Arrival, departureAt = f.DepartureAt.ToString("s"), f.FlightTimeMinutes,
                    ticketClasses = f.TicketClasses.Select(ToDto)
                });
            }
            case "updateflight":
            {
                var f = await sp.GetRequiredService<FlightService>().UpdateAsync(
                    req.Int("flightId"), req.String("departure", 60), req.String("arrival", 60), ParseDate(req.String("date", 40)), req.Int("flightTime"), ct);
                return Responses.Ok(ToDto(f), "Авіарейс успішно оновлено.");
            }
            case "buyticket":
            {
                var t = await sp.GetRequiredService<TicketService>().BuyAsync(
                    req.Int("flightId"), req.Int("ticketClassId"), req.String("passengerName", 100), ct);
                return Responses.Ok(ToDto(t), "Квиток успішно куплено.");
            }
            case "reserveticket":
            {
                var t = await sp.GetRequiredService<TicketService>().ReserveAsync(
                    req.Int("flightId"), req.Int("ticketClassId"), req.String("passengerName", 100), ct);
                return Responses.Ok(ToDto(t), "Квиток успішно заброньовано на 10 хвилин.");
            }
            case "findroutes":
            {
                var (direct, routes) = await sp.GetRequiredService<FlightService>().FindRoutesAsync(
                    req.String("departure", 60), req.String("arrival", 60), ParseDate(req.String("date", 40)), ct);
                return Responses.Ok(new
                {
                    direct,
                    routes = routes.Select(r => new { totalMinutes = r.Sum(f => f.FlightTimeMinutes), flights = r.Select(ToDto) })
                });
            }

            default:
                throw new AppException("UNKNOWN_COMMAND", $"Невідома команда '{command}'.");
        }
    }

    private static DateTime ParseDate(string s)
    {
        if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            throw new AppException("INVALID_FIELD", "Поле 'date' має бути коректною датою й часом.");
        return t;
    }

    private static object ToDto(Flight f) => new
        { f.Id, f.Departure, f.Arrival, departureAt = f.DepartureAt.ToString("s"), f.FlightTimeMinutes };

    private static object ToDto(TicketClass tc) => new
        { tc.Id, tc.FlightId, tc.ClassName, tc.Price, tc.TotalSeats, tc.AvailableSeats };

    private static object ToDto(Ticket t) => new
        { t.Id, t.FlightId, t.TicketClassId, t.PassengerName, status = t.Status.ToString(), reservedUntil = t.ReservedUntil?.ToString("s") };
}
