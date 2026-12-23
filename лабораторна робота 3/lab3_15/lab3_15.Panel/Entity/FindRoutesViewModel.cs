using System.Collections.ObjectModel;

namespace lab3_15_panel.Entity;

public class FindRoutesViewModel : BindableBase
{
    private string _departure = "";
    private string _arrival = "";
    private string _date = "";
    private string _resultText = "";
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

    public string ResultText
    {
        get => _resultText;
        set => Set(ref _resultText, value);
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

    public ObservableCollection<string> Routes { get; } = new();
}
