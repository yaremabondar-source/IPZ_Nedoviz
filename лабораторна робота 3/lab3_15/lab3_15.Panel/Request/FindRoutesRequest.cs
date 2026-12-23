using lab3_15_panel.Entity;

namespace lab3_15_panel.Request;

/// <summary>Сценарій «Пошук найефективнішого маршруту»: команда findroutes.</summary>
public static class FindRoutesRequest
{
    public static async Task<RoutesResultDto> Send(string departure, string arrival, DateTime date)
    {
        var data = await NetworkClient.SendAsync(new { command = "findroutes", departure = departure, arrival = arrival, date = date.ToString("s") });
        return NetworkClient.Read<RoutesResultDto>(data);
    }
}
