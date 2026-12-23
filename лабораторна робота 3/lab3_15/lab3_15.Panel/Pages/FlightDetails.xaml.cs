using System.Windows;
using System.Windows.Controls;
using lab3_15_panel.Entity;
using lab3_15_panel.Infrastructure;
using lab3_15_panel.Request;

namespace lab3_15_panel;

public partial class FlightDetails : Window
{
    public FlightDetailsViewModel Vm { get; } = new();
    private readonly int _flightId;
    private FlightDto _flight = new();

    public FlightDetails(int flightId)
    {
        InitializeComponent();
        DataContext = Vm;
        _flightId = flightId;
        Vm.NewClassName = Vm.ClassOptions[0];
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Vm.IsBusy = true;
        try
        {
            var f = await FlightDetailsRequest.Send(_flightId);
            _flight = new FlightDto { Id = f.Id, Departure = f.Departure, Arrival = f.Arrival, DepartureAt = f.DepartureAt, FlightTimeMinutes = f.FlightTimeMinutes };
            Vm.Load(f);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити інформацію про авіарейс", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void EditClick(object sender, RoutedEventArgs e)
    {
        var edit = new UpdateFlight(_flight) { Owner = this };
        edit.ShowDialog();
        _ = LoadAsync();
    }

    private async void BuyClick(object sender, RoutedEventArgs e) => await PurchaseAsync((TicketClassDto)((Button)sender).Tag, reserve: false);

    private async void ReserveClick(object sender, RoutedEventArgs e) => await PurchaseAsync((TicketClassDto)((Button)sender).Tag, reserve: true);

    private async Task PurchaseAsync(TicketClassDto ticketClass, bool reserve)
    {
        if (Vm.PassengerName.Trim().Length < 3)
        {
            Vm.ErrorText = "Введіть ім'я пасажира (щонайменше 3 символи).";
            return;
        }

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            if (reserve) await ReserveTicketRequest.Send(_flightId, ticketClass.Id, Vm.PassengerName.Trim());
            else await BuyTicketRequest.Send(_flightId, ticketClass.Id, Vm.PassengerName.Trim());
            MessageBox.Show(this, reserve ? "Квиток заброньовано на 10 хвилин." : "Квиток успішно куплено.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, reserve ? "забронювати квиток" : "купити квиток", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void AddClassClick(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(Vm.NewQuantity, out var quantity) || quantity <= 0)
        {
            Vm.ErrorText = "Кількість має бути додатним цілим числом.";
            return;
        }
        if (!decimal.TryParse(Vm.NewPrice, out var price) || price <= 0)
        {
            Vm.ErrorText = "Ціна має бути додатним числом.";
            return;
        }

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            await AddTicketClassRequest.Send(_flightId, Vm.NewClassName, quantity, price);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "додати клас квитків", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
