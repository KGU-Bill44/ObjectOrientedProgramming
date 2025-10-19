using System.Collections.ObjectModel;
using Avalonia;
using LaboratoryWorkThree.Util;
using ReactiveUI;

namespace LaboratoryWorkThree.Models;

public class OceanWorldModel : ReactiveObject, IUpdatable
{
    private ObservableCollection<BathyscapheModel> _bathyscaphes;
    private Rect _bounds;

    public OceanWorldModel()
    {
        Bathyscaphes = new ObservableCollection<BathyscapheModel>();
    }

    public ObservableCollection<BathyscapheModel> Bathyscaphes
    {
        get => _bathyscaphes;
        private set => this.RaiseAndSetIfChanged(ref _bathyscaphes, value);
    }

    public Rect Bounds
    {
        get => _bounds;
        set => this.RaiseAndSetIfChanged(ref _bounds, value);
    }

    public void Update(float deltaTime)
    {
        foreach (var bathyscapheModel in _bathyscaphes)
        {
            bathyscapheModel.Update(deltaTime);
        }
    }

    public void AddBathyscaphe()
    {
        _bathyscaphes.Add(new BathyscapheModel(_bounds.Center.ToVector2()));
    }
}