using System.Collections.ObjectModel;
using ReactiveUI;

namespace LaboratoryWorkThree.Models;

public class OceanWorldModel : ReactiveObject, IUpdatable
{
    private ObservableCollection<BathyscapheModel> _bathyscaphes;
    
    public OceanWorldModel()
    {
        Bathyscaphes = new ObservableCollection<BathyscapheModel>();
    }

    public ObservableCollection<BathyscapheModel> Bathyscaphes
    {
        get => _bathyscaphes;
        private set => this.RaiseAndSetIfChanged(ref _bathyscaphes, value);
    }
    
    public void Update(float deltaTime)
    {
        foreach (var bathyscapheModel in _bathyscaphes)
        {
            bathyscapheModel.Update(deltaTime);
        }
    }
}