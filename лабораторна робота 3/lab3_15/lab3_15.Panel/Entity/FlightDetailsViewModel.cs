using System.Collections.ObjectModel;

namespace lab3_15_panel.Entity;

public class FlightDetailsViewModel : BindableBase
{
    private string _route = "";
    private string _schedule = "";
    private string _passengerName = "";
    private string _newClassName = "";
    private string _newQuantity = "";
    private string _newPrice = "";
    private string _errorText = "";
    private bool _isBusy;

    public string Route
    {
        get => _route;
        set => Set(ref _route, value);
    }

    public string Schedule
    {
        get => _schedule;
        set => Set(ref _schedule, value);
    }

    public string PassengerName
    {
        get => _passengerName;
        set => Set(ref _passengerName, value);
    }

    public string NewClassName
    {
        get => _newClassName;
        set => Set(ref _newClassName, value);
    }

    public string NewQuantity
    {
        get => _newQuantity;
        set => Set(ref _newQuantity, value);
    }

    public string NewPrice
    {
        get => _newPrice;
        set => Set(ref _newPrice, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => Set(ref _isBusy, value);
    }

    public string[] ClassOptions { get; } = { "Економ", "Бізнес", "Перший клас" };

    public ObservableCollection<TicketClassDto> TicketClasses { get; } = new();

    public void Load(FlightDetailsDto f)
    {
        Route = $"{f.Departure} → {f.Arrival}";
        Schedule = $"Виліт: {f.DepartureAt}, тривалість: {f.FlightTimeMinutes} хв";
        TicketClasses.Clear();
        foreach (var tc in f.TicketClasses) TicketClasses.Add(tc);
    }
}
