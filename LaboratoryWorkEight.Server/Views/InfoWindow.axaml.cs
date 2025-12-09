using Avalonia.Controls;
using LaboratoryWorkEight.Server.Models;

namespace LaboratoryWorkEight.Server.Views;

public partial class InfoWindow : Window
{
    public InfoWindow(BathyscapheServer contextServer)
    {
        InitializeComponent();
        DataContext = contextServer;
    }
}