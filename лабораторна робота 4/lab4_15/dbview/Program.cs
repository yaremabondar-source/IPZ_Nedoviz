using System.Text;
using Microsoft.Data.Sqlite;

// Переглядач бази app.db лаби 4: таблиці в консолі, оновлення кожні 2 с.
// Записи, які з'явилися після запуску переглядача, позначаються «НОВЕ».
Console.OutputEncoding = Encoding.UTF8;
var dbPath = Path.GetFullPath(args.Length > 0 ? args[0] : Path.Combine("lab4_15", "server", "app.db"));
if (!File.Exists(dbPath))
{
    Console.WriteLine($"Файл бази не знайдено: {dbPath}");
    return 1;
}

var cs = new SqliteConnectionStringBuilder { DataSource = dbPath, Mode = SqliteOpenMode.ReadOnly, Cache = SqliteCacheMode.Private }.ToString();
long startTicket = Scalar(cs, "SELECT IFNULL(MAX(Id),0) FROM Tickets");
long startFlight = Scalar(cs, "SELECT IFNULL(MAX(Id),0) FROM Flights");
long startClass = Scalar(cs, "SELECT IFNULL(MAX(Id),0) FROM TicketClasses");

while (true)
{
    var sb = new StringBuilder();
    try
    {
        using var con = new SqliteConnection(cs);
        con.Open();
        sb.AppendLine($"БАЗА ДАНИХ ЛАБИ 4: {dbPath}");
        sb.AppendLine($"Оновлено: {DateTime.Now:HH:mm:ss}  (оновлюється кожні 2 с; вихід – Ctrl+C)");
        sb.AppendLine();
        sb.AppendLine($"Рядків у таблицях:  Flights = {Count(con, "Flights")},  TicketClasses = {Count(con, "TicketClasses")},  Tickets = {Count(con, "Tickets")}");
        sb.AppendLine();

        sb.AppendLine("ТАБЛИЦЯ Tickets (квитки) – останні 15 записів:");
        Table(sb, con,
            @"SELECT t.Id, t.FlightId, f.Departure || ' → ' || f.Arrival, tc.ClassName, t.PassengerName,
                     t.Status, substr(t.CreatedAt,1,19), IFNULL(substr(t.ReservedUntil,1,19),'—'), tc.AvailableSeats || ' з ' || tc.TotalSeats
              FROM Tickets t JOIN Flights f ON f.Id = t.FlightId JOIN TicketClasses tc ON tc.Id = t.TicketClassId
              ORDER BY t.Id DESC LIMIT 15",
            new[] { "Id", "FlightId", "Рейс", "Клас", "Пасажир", "Status", "CreatedAt", "ReservedUntil", "Вільно місць" },
            startTicket);

        sb.AppendLine();
        sb.AppendLine("ТАБЛИЦЯ Flights (рейси) – останні 5 записів:");
        Table(sb, con,
            "SELECT Id, Departure, Arrival, substr(DepartureAt,1,16), FlightTimeMinutes FROM Flights ORDER BY Id DESC LIMIT 5",
            new[] { "Id", "Departure", "Arrival", "DepartureAt", "FlightTimeMinutes" }, startFlight);

        sb.AppendLine();
        sb.AppendLine("ТАБЛИЦЯ TicketClasses (класи квитків) – останні 5 записів:");
        Table(sb, con,
            "SELECT Id, FlightId, ClassName, Price, TotalSeats, AvailableSeats FROM TicketClasses ORDER BY Id DESC LIMIT 5",
            new[] { "Id", "FlightId", "ClassName", "Price", "TotalSeats", "AvailableSeats" }, startClass);
    }
    catch (SqliteException ex)
    {
        sb.AppendLine($"База зайнята або недоступна, повтор через 2 с ({ex.Message})");
    }

    Console.Clear();
    Console.Write(sb.ToString());
    Thread.Sleep(2000);
}

static long Scalar(string cs, string sql)
{
    using var con = new SqliteConnection(cs);
    con.Open();
    using var cmd = con.CreateCommand();
    cmd.CommandText = sql;
    return Convert.ToInt64(cmd.ExecuteScalar());
}

static long Count(SqliteConnection con, string table)
{
    using var cmd = con.CreateCommand();
    cmd.CommandText = $"SELECT COUNT(*) FROM {table}";
    return Convert.ToInt64(cmd.ExecuteScalar());
}

// Друкує результат запиту рамкою; рядки з Id більшим за стартовий позначає «НОВЕ».
static void Table(StringBuilder sb, SqliteConnection con, string sql, string[] headers, long startId)
{
    var rows = new List<string[]>();
    using (var cmd = con.CreateCommand())
    {
        cmd.CommandText = sql;
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var row = new string[headers.Length + 1];
            for (int i = 0; i < headers.Length; i++) row[i + 1] = r.IsDBNull(i) ? "—" : Convert.ToString(r.GetValue(i), System.Globalization.CultureInfo.InvariantCulture) ?? "";
            row[0] = long.TryParse(row[1], out var id) && id > startId ? "НОВЕ" : "";
            rows.Add(row);
        }
    }

    var head = new[] { "" }.Concat(headers).ToArray();
    var widths = head.Select((h, i) => Math.Max(h.Length, rows.Count == 0 ? 0 : rows.Max(x => x[i].Length))).ToArray();
    string Line(string[] cells) => "| " + string.Join(" | ", cells.Select((c, i) => c.PadRight(widths[i]))) + " |";
    var border = "+" + string.Join("+", widths.Select(w => new string('-', w + 2))) + "+";
    sb.AppendLine(border);
    sb.AppendLine(Line(head));
    sb.AppendLine(border);
    foreach (var row in rows) sb.AppendLine(Line(row));
    if (rows.Count == 0) sb.AppendLine("| (порожньо)");
    sb.AppendLine(border);
}
