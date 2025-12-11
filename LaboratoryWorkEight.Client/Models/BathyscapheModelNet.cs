using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheModelNet : ReactiveObject
{
    private readonly BathyscapheClient _bathyscapheClient;
    private OceanWorldModelNet _ocean;
    private double _instantaneousSpeed;
    private double _deep;

    public BathyscapheModelNet(BathyscapheClient bathyscapheClient)
    {
        _bathyscapheClient = bathyscapheClient;
    }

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
        _bathyscapheClient.SendAsync(5, -1);
    }

    public void Diving()
    {
        _bathyscapheClient.SendAsync(5, 1);
    }

    public void Left()
    {
        _bathyscapheClient.SendAsync(6, -1);
    }

    public void Right()
    {
        _bathyscapheClient.SendAsync(6, 1);
    }
}