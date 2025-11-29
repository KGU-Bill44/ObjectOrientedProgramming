using System;
using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class TreeModel : ReactiveObject
{
    private Rect _bounds;

    public Rect Bounds
    {
        get => _bounds;
        set => this.RaiseAndSetIfChanged(ref _bounds, value);
    }

    public Point GetRandomPoint()
    {
        Rect aria = new Rect(_bounds.Center, new Size()).Inflate(40);
        return new Point(Random.Shared.NextDouble() * aria.Width + aria.X,
            Random.Shared.NextDouble() * aria.Height + aria.Y);
    }
}