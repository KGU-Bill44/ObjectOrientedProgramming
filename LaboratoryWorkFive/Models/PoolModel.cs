using System;
using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class PoolModel : BaseModel
{
    private double _maximumVolumeOfWater;
    private double _currentVolumeOfWater;
    private object _rootObject;

    public PoolModel(double maximumVolumeOfWater, double currentVolumeOfWater)
    {
        _maximumVolumeOfWater = maximumVolumeOfWater;
        _currentVolumeOfWater = currentVolumeOfWater;
        _rootObject = new object();
    }

    public double MaximumVolumeOfWater
    {
        get => _maximumVolumeOfWater;
        set
        {
            lock (_rootObject)
            {
                this.RaiseAndSetIfChanged(ref _maximumVolumeOfWater, Math.Max(0, value));
            }
        }
    }

    public double CurrentVolumeOfWater
    {
        get => _currentVolumeOfWater;
        set
        {
            lock (_rootObject)
            {
                this.RaiseAndSetIfChanged(ref _currentVolumeOfWater, Math.Clamp(value, 0, MaximumVolumeOfWater));
            }
        }
    }
}