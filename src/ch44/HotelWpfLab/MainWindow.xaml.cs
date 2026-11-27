using System.Windows;
namespace HotelWpfLab;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new QuoteViewModel();
    }
}
