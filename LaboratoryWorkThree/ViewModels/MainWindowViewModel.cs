using System.Collections.ObjectModel;
using LaboratoryWorkThree.Models;
using ReactiveUI;

namespace LaboratoryWorkThree.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private ObservableCollection<BathyscapheModel> _bathyscaphes;

    public MainWindowViewModel()
    {
        Bathyscaphes = new ObservableCollection<BathyscapheModel>();
    }

    public ObservableCollection<BathyscapheModel> Bathyscaphes
    {
        get => _bathyscaphes;
        private set => this.RaiseAndSetIfChanged(ref _bathyscaphes, value);
    }

    protected override void Update(float deltaTime)
    {
        foreach (var bathyscapheModel in _bathyscaphes)
        {
            bathyscapheModel.Update(deltaTime);
        }
    }
}