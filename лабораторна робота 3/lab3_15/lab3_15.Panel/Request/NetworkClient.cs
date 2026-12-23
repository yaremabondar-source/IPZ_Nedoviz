using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using lab3_15_panel.Infrastructure;

namespace lab3_15_panel.Request;

/// <summary>
/// Єдина точка спілкування з сервером по TCP: один запит = одне з'єднання (JSON + '\n'), відповідь – JSON.
/// Ніколи не блокує інтерфейс (async), має таймаут і перетворює всі збої на ApiException зі зрозумілим текстом.
/// </summary>
public static class NetworkClient
{
    private const int MaxResponseBytes = 4 * 1024 * 1024;

    public static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Надсилає запит; повертає елемент "data" відповіді (або весь корінь, якщо data немає).</summary>
    public static async Task<JsonElement> SendAsync(object request)
    {
        // До кожного запиту додаємо логін і назву вікна, щоб сервер бачив, хто і де працює.
        var json = JsonSerializer.SerializeToNode(request) as JsonObject ?? new JsonObject();
        if (Session.IsLoggedIn && !json.ContainsKey("user")) json["user"] = Session.Login;
        if (!json.ContainsKey("panel") && Session.ActiveWindowTitle() is { } title) json["panel"] = title;

        using var cts = new CancellationTokenSource(AppConfig.TimeoutMs);
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(AppConfig.Host, AppConfig.Port, cts.Token);
            using var stream = client.GetStream();

            var payload = Encoding.UTF8.GetBytes(json.ToJsonString() + "\n");
            await stream.WriteAsync(payload, cts.Token);

            using var ms = new MemoryStream();
            var buffer = new byte[4096];
            int n;
            while ((n = await stream.ReadAsync(buffer, cts.Token)) > 0)
            {
                ms.Write(buffer, 0, n);
                if (ms.Length > MaxResponseBytes) throw new ApiException("TOO_LARGE", "Відповідь сервера завелика.");
            }

            if (ms.Length == 0)
                throw new ApiException("BAD_RESPONSE", "Сервер закрив з'єднання без відповіді.");

            using var doc = JsonDocument.Parse(ms.ToArray());
            var root = doc.RootElement.Clone();
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("success", out var ok))
                throw new ApiException("BAD_RESPONSE", "Сервер надіслав некоректну відповідь.");

            if (ok.ValueKind == JsonValueKind.True)
                return root.TryGetProperty("data", out var data) && data.ValueKind != JsonValueKind.Null ? data.Clone() : root;

            var code = root.TryGetProperty("code", out var c) ? c.GetString() ?? "ERROR" : "ERROR";
            var message = root.TryGetProperty("message", out var m) ? m.GetString() : null;
            throw new ApiException(code, string.IsNullOrWhiteSpace(message) ? "Сервер повернув помилку." : message);
        }
        catch (OperationCanceledException)
        {
            throw new ApiException("TIMEOUT", $"Сервер не відповів за {AppConfig.TimeoutMs / 1000.0:0.#} с. Перевірте, що серверну частину запущено.");
        }
        catch (SocketException)
        {
            throw new ApiException("SERVER_UNAVAILABLE", $"Не вдалося підключитися до сервера {AppConfig.Host}:{AppConfig.Port}. Запустіть серверну частину.");
        }
        catch (IOException)
        {
            throw new ApiException("CONNECTION_LOST", "З'єднання з сервером перервано. Спробуйте ще раз.");
        }
        catch (JsonException)
        {
            throw new ApiException("BAD_RESPONSE", "Сервер надіслав некоректну відповідь.");
        }
    }

    /// <summary>Службовий запит (журнал кліків, вихід): помилки ігноруються, щоб не заважати користувачу.</summary>
    public static async Task SendQuietAsync(object request)
    {
        try
        {
            await SendAsync(request);
        }
        catch (Exception)
        {
            // журнал дій не критичний для роботи панелі
        }
    }

    /// <summary>Перетворює data у типізований об'єкт.</summary>
    public static T Read<T>(JsonElement data)
    {
        try
        {
            return data.Deserialize<T>(JsonOptions) ?? throw new ApiException("BAD_RESPONSE", "Сервер надіслав порожню відповідь.");
        }
        catch (JsonException)
        {
            throw new ApiException("BAD_RESPONSE", "Сервер надіслав відповідь у невідомому форматі.");
        }
    }
}
