using System;
using System.Threading;
using Avalonia;
using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class FeedingTroughModel : ReactiveObject
{
    private Rect _bounds;
    private int _countBirds;
    private int _lastSemaphoreCapacity;
    private Semaphore _semaphore;

    public FeedingTroughModel()
    {
        _lastSemaphoreCapacity = 3;
        _semaphore = new Semaphore(_lastSemaphoreCapacity, _lastSemaphoreCapacity);
    }

    public int CountBirds
    {
        get => _countBirds;
        private set
        {
            this.RaiseAndSetIfChanged(ref _countBirds, value);
            Dispatcher.UIThread.Invoke(() => this.RaisePropertyChanged());
        }
    }

    public Rect Bounds
    {
        get => _bounds;
        set => this.RaiseAndSetIfChanged(ref _bounds, value);
    }

    public Semaphore Semaphore => _semaphore;

    public Point GetRandomPoint()
    {
        Rect aria = new Rect(_bounds.Center, new Size()).Inflate(40);
        return new Point(Random.Shared.NextDouble() * aria.Width + aria.X,
            Random.Shared.NextDouble() * aria.Height + aria.Y);
    }

    public void Sit(BirdModel bird)
    {
        lock (this)
        {
            CountBirds++;
        }

        bird.ToPoint(GetRandomPoint());
    }

    public void Fly(BirdModel bird)
    {
        lock (this)
        {
            CountBirds--;
        }
    }

    public int SemaphoreCapacity
    {
        get => _lastSemaphoreCapacity;
        set
        {
            this._lastSemaphoreCapacity = Math.Clamp(value, 3, 7);
            lock (this)
            {
                _semaphore = new Semaphore(_lastSemaphoreCapacity, _lastSemaphoreCapacity);
            }

            this.RaisePropertyChanged();
        }
    }
}