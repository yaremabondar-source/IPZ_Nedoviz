using System.Windows;
using lab3_15_panel.Entity;
using lab3_15_panel.Infrastructure;
using lab3_15_panel.Request;

namespace lab3_15_panel;

public partial class AddFlight : Window
{
    public FlightFormViewModel Vm { get; } = new();

    public AddFlight()
    {
        InitializeComponent();
        DataContext = Vm;
        Vm.Date = DateTime.Now.AddDays(3).ToString("yyyy-MM-dd");
        Vm.Time = "09:00";
    }

    private async void AddClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = Vm.Validate(out var departureAt, out var flightTime);
        if (Vm.ErrorText.Length > 0) return;

        Vm.IsBusy = true;
        try
        {
            await AddFlightRequest.Send(Vm.Departure.Trim(), Vm.Arrival.Trim(), departureAt, flightTime);
            MessageBox.Show(this, "Авіарейс успішно додано.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "додати авіарейс", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
