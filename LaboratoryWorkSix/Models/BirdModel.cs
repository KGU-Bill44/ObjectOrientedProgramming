using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class BirdModel : ReactiveObject
{
    private double _x;
    private double _y;

    private double _speed = 10;
    private double _delay = 2000;

    public BirdModel()
    {
        _x = 0;
        _y = 0;
        //Task.Run(() => )
    }

    public double X
    {
        get => _x;
        set => this.RaiseAndSetIfChanged(ref _x, value);
    }

    public double Y
    {
        get => _y;
        set => this.RaiseAndSetIfChanged(ref _y, value);
    }

    public void ToPoint(Point to)
    {
        X = to.X;
        Y = to.Y;
    }
}