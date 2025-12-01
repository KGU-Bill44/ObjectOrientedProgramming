using System;
using System.Threading;
using Avalonia;
using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class FeedingTroughModel : ReactiveObject
{
    static readonly Semaphore semaphore = new Semaphore(3, 3);

    private Rect _bounds;
    private int _countBirds;

    public int CountBirds
    {
        get => _countBirds;
        private set
        {
            lock (this)
            {
                this.RaiseAndSetIfChanged(ref _countBirds, value);
                Dispatcher.UIThread.Invoke(() => this.RaisePropertyChanged());
            }
        }
    }

    public Rect Bounds
    {
        get => _bounds;
        set => this.RaiseAndSetIfChanged(ref _bounds, value);
    }

    public static Semaphore Semaphore => semaphore;

    public Point GetRandomPoint()
    {
        Rect aria = new Rect(_bounds.Center, new Size()).Inflate(40);
        return new Point(Random.Shared.NextDouble() * aria.Width + aria.X,
            Random.Shared.NextDouble() * aria.Height + aria.Y);
    }

    public void Sit(BirdModel bird)
    {
        CountBirds++;
        bird.ToPoint(GetRandomPoint());
    }

    public void Fly(BirdModel bird)
    {
        CountBirds--;
    }
}