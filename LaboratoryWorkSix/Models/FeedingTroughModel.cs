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
}