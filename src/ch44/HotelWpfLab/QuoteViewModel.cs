using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
namespace HotelWpfLab;
public sealed class QuoteViewModel : INotifyPropertyChanged
{
    public string Nights { get; set; } = "3";
    public string Rate { get; set; } = "125";
    private string _result = "Enter a stay and calculate.";
    public string Result
    {
        get => _result;
        private set
        {
            _result = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(Result)));
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    public ICommand Calculate { get; }
    public QuoteViewModel()
    {
        Calculate = new RelayCommand(UpdateQuote);
    }
    private void UpdateQuote()
    {
        if (!int.TryParse(Nights, out int n) || n <= 0 ||
            !decimal.TryParse(Rate, NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal r) ||
            r < 0 || r > 1000000m || n > 3650)
        {
            Result = "Enter 1-3650 nights and a valid rate.";
            return;
        }
        Result = $"Total: USD {Quote(n, r):N2}";
    }
    public static decimal Quote(int n, decimal r) =>
        decimal.Round(n * r * (n >= 7 ? 0.90m : 1m), 2);
}

public sealed class RelayCommand : ICommand
{
    private readonly Action _execute;
    public RelayCommand(Action execute) => _execute = execute;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute();
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }
}
