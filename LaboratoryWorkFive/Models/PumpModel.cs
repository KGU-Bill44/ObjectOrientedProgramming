using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class PumpModel : BackgroundModel
{
    private PoolModel _pool;
    private double _waterPumpingCapacity;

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
        get => this.IsCancel;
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

            this.RaisePropertyChanged();
        }
    }

    protected override void Work()
    {
        _pool.CurrentVolumeOfWater -= WaterPumpingCapacity;
    }
}