using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheModelNet : ReactiveObject
{
    private OceanWorldModelNet _ocean;
    private double _instantaneousSpeed;
    private double _deep;

    public double InstantaneousSpeed
    {
        get => _instantaneousSpeed;
        set => this.RaiseAndSetIfChanged(ref _instantaneousSpeed, value);
    }

    public double Deep
    {
        get => _deep;
        set => this.RaiseAndSetIfChanged(ref _deep, value);
    }

    public void Ascent()
    {
        App.Current.MainSocket.Send(5, -1);
    }

    public void Diving()
    {
        App.Current.MainSocket.Send(5, 1);
    }

    public void Left()
    {
        App.Current.MainSocket.Send(6, -1);
    }

    public void Right()
    {
        App.Current.MainSocket.Send(6, 1);
    }
}