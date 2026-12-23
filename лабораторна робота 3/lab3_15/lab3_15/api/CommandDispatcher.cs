using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using lab3_15.api.Models;
using lab3_15.api.Protocol;
using lab3_15.api.Services;
using Microsoft.EntityFrameworkCore;

namespace lab3_15.api;

/// <summary>Розбирає JSON-запит, викликає потрібний сервіс і завжди повертає JSON-відповідь.
/// Панелі клієнта входять за логіном (облікові записи – у розділі Users файла appsettings.json);
/// кожен запит містить поля user і panel, тому в терміналі сервера видно, хто і в якому вікні що робить.</summary>
public class CommandDispatcher
{
    private readonly ILogger<CommandDispatcher> _logger;
    private readonly IConfiguration _config;

    /// <summary>Скільки панелей зараз відкрито під кожним логіном.</summary>
    private readonly ConcurrentDictionary<string, int> _online = new(StringComparer.OrdinalIgnoreCase);

    public CommandDispatcher(ILogger<CommandDispatcher> logger, IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    public async Task<string> HandleAsync(string json, IServiceProvider services, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        string command = "?";
        string who = "";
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
                who = Who(req);
                command = req.Command;
                var reply = await ExecuteAsync(command, req, services, ct);
                if (command is not ("click" or "login" or "logout"))
                    _logger.LogInformation("{Who} {Command} → OK ({Ms} мс)", who, command, sw.ElapsedMilliseconds);
                return reply;
            }
        }
        catch (AppException ex)
        {
            _logger.LogWarning("{Who} {Command} → {Code}: {Message}", who, command, ex.Code, ex.Message);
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

            case "login":
            {
                var login = req.String("login", 50);
                var password = req.String("password", 100);
                var expected = _config[$"Users:{login}"];
                if (expected == null || expected != password)
                    throw new AppException("AUTH_FAILED", "Невірний логін або пароль.");
                var panels = _online.AddOrUpdate(login, 1, (_, n) => n + 1);
                _logger.LogInformation("[{Login}] увійшов у панель (відкрито панелей цього користувача: {Panels}, усього користувачів онлайн: {Users})",
                    login, panels, _online.Count(p => p.Value > 0));
                return Responses.Ok(new { login }, "Вхід виконано.");
            }

            case "logout":
            {
                var login = req.OptString("user") ?? "гість";
                _online.AddOrUpdate(login, 0, (_, n) => Math.Max(0, n - 1));
                _logger.LogInformation("[{Login}] закрив панель", login);
                return Responses.Ok(new { });
            }

            case "click":
            {
                var button = req.OptString("button") ?? "?";
                _logger.LogInformation("{Who} натиснув «{Button}»", Who(req), button);
                return Responses.Ok(new { });
            }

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

    /// <summary>Підпис для журналу: [логін | вікно панелі].</summary>
    private static string Who(Req req)
    {
        var user = req.OptString("user");
        var panel = req.OptString("panel");
        if (string.IsNullOrWhiteSpace(user)) user = "гість";
        return string.IsNullOrWhiteSpace(panel) ? $"[{user}]" : $"[{user} | {panel}]";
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
