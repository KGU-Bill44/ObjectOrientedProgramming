using System.Collections.ObjectModel;
using Avalonia;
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
        set
        {
            this.RaiseAndSetIfChanged(ref _bounds, value);
            foreach (var bathyscaphe in _bathyscaphes)
            {
                bathyscaphe.FixRegion();
            }
        }
    }

    public void Update(double deltaTime)
    {
        foreach (var bathyscaphe in _bathyscaphes)
        {
            bathyscaphe.Update(deltaTime);
        }
    }

    public void AddBathyscaphe()
    {
        _bathyscaphes.Add(new BathyscapheModel(_bounds.Center, this));
    }
}