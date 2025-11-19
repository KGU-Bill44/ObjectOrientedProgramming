using System;
using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkFive.Models;

public class PoolModel : BaseModel
{
    private double _maximumVolumeOfWater;
    private double _currentVolumeOfWater;
    private object _rootObject;

    public EventHandler<EventArgs> OverflowHasBegun = delegate { };
    public EventHandler<EventArgs> Empty = delegate { };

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
                if (_maximumVolumeOfWater < _currentVolumeOfWater)
                {
                    CurrentVolumeOfWater = _maximumVolumeOfWater;
                }
            }
        }
    }

    public double CurrentVolumeOfWater
    {
        get
        {
            lock (_rootObject)
            {
                return _currentVolumeOfWater;
            }
        }
        set
        {
            lock (_rootObject)
            {
                this.RaiseAndSetIfChanged(ref _currentVolumeOfWater, Math.Clamp(value, 0, MaximumVolumeOfWater));
                if (_currentVolumeOfWater > 0.75 * _maximumVolumeOfWater)
                {
                    Dispatcher.UIThread.Invoke(() => OverflowHasBegun.Invoke(this, EventArgs.Empty));
                }

                if (_currentVolumeOfWater == 0)
                {
                    Dispatcher.UIThread.Invoke(() => Empty.Invoke(this, EventArgs.Empty));
                }
            }
        }
    }
}