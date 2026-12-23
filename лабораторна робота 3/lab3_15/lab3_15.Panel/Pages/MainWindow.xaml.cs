using System.Globalization;
using System.Windows;
using System.Windows.Input;
using lab3_15_panel.Entity;
using lab3_15_panel.Infrastructure;
using lab3_15_panel.Request;

namespace lab3_15_panel;

public partial class MainWindow : Window
{
    public SearchFlightsViewModel Vm { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = Vm;
        Title = $"{Title} — панель: {Session.Login}";
        Loaded += async (_, _) => await SearchAsync();
    }

    private async void SearchClick(object sender, RoutedEventArgs e) => await SearchAsync();

    private async Task SearchAsync()
    {
        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            DateTime? date = null;
            if (Vm.Date.Trim().Length > 0)
            {
                if (!DateTime.TryParse(Vm.Date.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                {
                    Vm.ErrorText = "Некоректна дата.";
                    return;
                }
                date = d;
            }

            var flights = await SearchFlightsRequest.Send(Vm.Departure.Trim(), Vm.Arrival.Trim(), date);
            Vm.Flights.Clear();
            foreach (var f in flights) Vm.Flights.Add(f);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "виконати пошук авіарейсів", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void Grid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grid.SelectedItem is not FlightDto flight) return;
        var details = new FlightDetails(flight.Id) { Owner = this };
        details.ShowDialog();
        _ = SearchAsync();
    }

    private void AddFlightClick(object sender, RoutedEventArgs e)
    {
        var add = new AddFlight { Owner = this };
        add.ShowDialog();
        _ = SearchAsync();
    }

    private void RoutesClick(object sender, RoutedEventArgs e)
    {
        var routes = new FindRoutes { Owner = this };
        routes.ShowDialog();
    }
}
