using System;
using System.Threading;
using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class FeedingTroughModel : ReactiveObject
{
    static readonly Semaphore semaphore = new Semaphore(3, 3);

    private Rect _bounds;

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
}