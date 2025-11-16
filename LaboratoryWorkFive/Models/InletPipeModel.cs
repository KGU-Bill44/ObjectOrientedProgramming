using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class InletPipeModel : BackgroundModel
{
    private readonly PoolModel _pool;
    private double _waterSupplyCapacity;

    public InletPipeModel(PoolModel pool)
    {
        _pool = pool;
    }

    public double WaterSupplyCapacity
    {
        get => _waterSupplyCapacity;
        set => this.RaiseAndSetIfChanged(ref _waterSupplyCapacity, value);
    }

    protected override void Work()
    {
        _pool.CurrentVolumeOfWater += WaterSupplyCapacity;
    }
}