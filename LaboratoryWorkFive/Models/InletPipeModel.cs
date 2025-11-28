using System;
using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class InletPipeModel : BackgroundModel
{
    private readonly PoolModel _pool;
    private double _waterSupplyCapacity;
    private double _minWaterSupplyCapacity;
    private double _maxWaterSupplyCapacity;
    private bool _isEnable;

    public InletPipeModel(PoolModel pool)
    {
        _pool = pool;
        _minWaterSupplyCapacity = 1;
        _maxWaterSupplyCapacity = 100;
        WaterSupplyCapacity = _minWaterSupplyCapacity;
    }

    public double WaterSupplyCapacity
    {
        get => _waterSupplyCapacity;
        set => this.RaiseAndSetIfChanged(ref _waterSupplyCapacity,
            Math.Clamp(value, _minWaterSupplyCapacity, _maxWaterSupplyCapacity));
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

    protected override void Work(double deltaTime)
    {
        _pool.CurrentVolumeOfWater += (WaterSupplyCapacity * deltaTime);
    }
}