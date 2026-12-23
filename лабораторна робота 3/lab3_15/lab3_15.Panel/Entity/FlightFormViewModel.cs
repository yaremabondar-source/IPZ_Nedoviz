using System.Globalization;

namespace lab3_15_panel.Entity;

public class FlightFormViewModel : BindableBase
{
    private string _departure = "";
    private string _arrival = "";
    private string _date = "";
    private string _time = "";
    private string _flightTime = "";
    private string _errorText = "";
    private bool _isBusy;

    public string Departure
    {
        get => _departure;
        set => Set(ref _departure, value);
    }

    public string Arrival
    {
        get => _arrival;
        set => Set(ref _arrival, value);
    }

    public string Date
    {
        get => _date;
        set => Set(ref _date, value);
    }

    public string Time
    {
        get => _time;
        set => Set(ref _time, value);
    }

    public string FlightTime
    {
        get => _flightTime;
        set => Set(ref _flightTime, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (Set(ref _isBusy, value)) OnPropertyChanged(nameof(IsIdle));
        }
    }

    public bool IsIdle => !IsBusy;

    /// <summary>Ті самі перевірки, що й на сервері – помилка видна одразу, без зайвого запиту.</summary>
    public string Validate(out DateTime departureAt, out int flightTimeMinutes)
    {
        departureAt = default;
        flightTimeMinutes = 0;
        if (Departure.Trim().Length < 3) return "Пункт вильоту має містити щонайменше 3 символи.";
        if (Arrival.Trim().Length < 3) return "Пункт прильоту має містити щонайменше 3 символи.";
        if (Departure.Trim().Equals(Arrival.Trim(), StringComparison.OrdinalIgnoreCase)) return "Пункт вильоту не може збігатися з пунктом прильоту.";
        if (!DateTime.TryParse($"{Date.Trim()} {Time.Trim()}", CultureInfo.InvariantCulture, DateTimeStyles.None, out departureAt))
            return "Введіть коректні дату й час вильоту (напр. 2026-10-01 14:30).";
        if (departureAt <= DateTime.Now) return "Дата й час вильоту мають бути в майбутньому.";
        if (!int.TryParse(FlightTime, out flightTimeMinutes) || flightTimeMinutes <= 0 || flightTimeMinutes > 1440)
            return "Тривалість польоту має бути цілим числом від 1 до 1440 хвилин.";
        return "";
    }
}
