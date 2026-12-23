using System.Globalization;
using System.Windows;
using lab4_15.Entity;
using lab4_15.Infrastructure;
using lab4_15.Request;

namespace lab4_15;

public partial class FindRoutes : Window
{
    public FindRoutesViewModel Vm { get; } = new();

    public FindRoutes()
    {
        InitializeComponent();
        DataContext = Vm;
        Vm.Date = DateTime.Now.AddDays(3).ToString("yyyy-MM-dd");
    }

    private async void SearchClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = "";
        Vm.ResultText = "";
        Vm.Routes.Clear();

        if (!DateTime.TryParse(Vm.Date.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            Vm.ErrorText = "Некоректна дата.";
            return;
        }

        Vm.IsBusy = true;
        try
        {
            var result = await FindRoutesRequest.Send(Vm.Departure.Trim(), Vm.Arrival.Trim(), date);
            if (result.Routes.Count == 0)
            {
                Vm.ResultText = "Маршрутів на цю дату не знайдено.";
            }
            else
            {
                Vm.ResultText = result.Direct ? "Знайдено прямий рейс:" : "Прямого рейсу немає; маршрути з пересадкою (за зростанням часу польоту):";
                foreach (var r in result.Routes)
                {
                    var legs = string.Join(" → ", r.Flights.Select(f => $"{f.Departure}→{f.Arrival} ({f.DepartureAt}, {f.FlightTimeMinutes} хв)"));
                    Vm.Routes.Add($"Разом {r.TotalMinutes} хв: {legs}");
                }
            }
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "знайти маршрут", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
