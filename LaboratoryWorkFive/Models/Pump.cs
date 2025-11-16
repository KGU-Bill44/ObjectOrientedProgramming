using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class Pump : BackgroundModel
{
    private PoolModel _pool;
    private double _waterPumpingCapacity;

    public Pump(PoolModel pool)
    {
        _pool = pool;
    }

    public double WaterPumpingCapacity
    {
        get => _waterPumpingCapacity;
        set => this.RaiseAndSetIfChanged(ref _waterPumpingCapacity, value);
    }

    protected override void Work()
    {
        _pool.CurrentVolumeOfWater -= WaterPumpingCapacity;
    }
}