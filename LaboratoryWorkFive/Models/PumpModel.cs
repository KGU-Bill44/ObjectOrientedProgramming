using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class PumpModel : BackgroundModel
{
    private PoolModel _pool;
    private double _waterPumpingCapacity;
    private bool _isEnable;
    private bool _hasPower;

    public PumpModel(PoolModel pool, double waterPumpingCapacity)
    {
        _pool = pool;
        _pool.Empty += (_, _) => IsEnable = false;
        _pool.OverflowHasBegun += (_, _) => IsEnable = true;
        WaterPumpingCapacity = waterPumpingCapacity;
        HasPower = true;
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
            EnablePump(value, _hasPower);
            this.RaiseAndSetIfChanged(ref _isEnable, value);
        }
    }

    public bool HasPower
    {
        get => _hasPower;
        set
        {
            if (!value) Stop();
            else
            {
                EnablePump(_isEnable, value);
            }
            this.RaiseAndSetIfChanged(ref _hasPower, value);
        }
    }

    private void EnablePump(bool isEnable, bool hasPower)
    {
        if (!hasPower) return;
        if (isEnable)
        {
            this.Start();
        }
        else
        {
            this.Stop();
        }
    }

    protected override void Work(double deltaTime)
    {
        _pool.CurrentVolumeOfWater -= (WaterPumpingCapacity * deltaTime);
    }
}