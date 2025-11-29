using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class BirdModel : ReactiveObject
{
    private int _x;
    private int _y;

    private double _speed = 10;
    private double _delay = 2000;

    public BirdModel()
    {
        _x = 0;
        _y = 0;
    }

    public int X
    {
        get => _x;
        set => this.RaiseAndSetIfChanged(ref _x, value);
    }

    public int Y
    {
        get => _y;
        set => this.RaiseAndSetIfChanged(ref _y, value);
    }
}