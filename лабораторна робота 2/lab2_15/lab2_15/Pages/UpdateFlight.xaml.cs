using System.Windows;
using lab2_15.Entity;
using lab2_15.Infrastructure;
using lab2_15.Request;

namespace lab2_15;

public partial class UpdateFlight : Window
{
    public FlightFormViewModel Vm { get; } = new();
    private readonly int _flightId;

    public UpdateFlight(FlightDto flight)
    {
        InitializeComponent();
        DataContext = Vm;
        _flightId = flight.Id;
        Vm.Departure = flight.Departure;
        Vm.Arrival = flight.Arrival;
        var at = DateTime.Parse(flight.DepartureAt);
        Vm.Date = at.ToString("yyyy-MM-dd");
        Vm.Time = at.ToString("HH:mm");
        Vm.FlightTime = flight.FlightTimeMinutes.ToString();
    }

    private async void SaveClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = Vm.Validate(out var departureAt, out var flightTime);
        if (Vm.ErrorText.Length > 0) return;

        Vm.IsBusy = true;
        try
        {
            await UpdateFlightRequest.Send(_flightId, Vm.Departure.Trim(), Vm.Arrival.Trim(), departureAt, flightTime);
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "оновити авіарейс", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
