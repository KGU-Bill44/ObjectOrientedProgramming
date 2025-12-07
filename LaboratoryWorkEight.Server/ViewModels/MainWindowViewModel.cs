using LaboratoryWorkEight.Server.Models;
using ReactiveUI;

namespace LaboratoryWorkEight.Server.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private OceanWorldModel _oceanWorldModel;

    public MainWindowViewModel()
    {
        _oceanWorldModel = new OceanWorldModel();
        _oceanWorldModel.AddBathyscaphe();
        _oceanWorldModel.Bathyscaphes[0].Select();
    }

    public OceanWorldModel OceanWorldModel
    {
        get => _oceanWorldModel;
        private set => this.RaiseAndSetIfChanged(ref _oceanWorldModel, value);
    }

    protected override void Update(double deltaTime)
    {
        _oceanWorldModel.Update(deltaTime);
    }
}