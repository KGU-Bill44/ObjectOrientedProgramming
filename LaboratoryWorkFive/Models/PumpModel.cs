using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class PumpModel : BackgroundModel
{
    private PoolModel _pool;
    private double _waterPumpingCapacity;
    private bool _isEnable;

    public PumpModel(PoolModel pool, double waterPumpingCapacity)
    {
        _pool = pool;
        WaterPumpingCapacity = waterPumpingCapacity;
    }

    public double WaterPumpingCapacity
    {
        get => _waterPumpingCapacity;
        set => this.RaiseAndSetIfChanged(ref _waterPumpingCapacity, value);
    }

    public bool IsEnable
    {
        get => this._isEnable;
        set
        {
            if (value)
            {
                this.Start();
            }
            else
            {
                this.Stop();
            }

            this.RaiseAndSetIfChanged(ref _isEnable, value);
        }
    }

    protected override void Work()
    {
        _pool.CurrentVolumeOfWater -= WaterPumpingCapacity;
    }
}