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
}