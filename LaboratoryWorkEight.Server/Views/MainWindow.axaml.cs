using Avalonia.Controls;
using Avalonia.Interactivity;
using LaboratoryWorkEight.Server.ViewModels;

namespace LaboratoryWorkEight.Server.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel _context;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextEndUpdate()
    {
        if (DataContext is MainWindowViewModel context)
        {
            _context = context;
        }
    }

    private void OpenInfoAboutServer(object sender, RoutedEventArgs e)
    {
        InfoWindow infoWindow = new InfoWindow(_context.Server);
        infoWindow.ShowDialog(this);
    }
}