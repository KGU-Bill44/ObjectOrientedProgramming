using Avalonia.Controls;
using Avalonia.Interactivity;
using LaboratoryWorkFive.Models;

namespace LaboratoryWorkFive.Views.Control;

public partial class PumpControl : UserControl
{
    public PumpControl()
    {
        InitializeComponent();
    }

    private void OnClickPumpPower(object? sender, RoutedEventArgs e)
    {
        if (DataContext is PumpModel pump)
        {
            pump.HasPower = !pump.HasPower;
        }
    }
}