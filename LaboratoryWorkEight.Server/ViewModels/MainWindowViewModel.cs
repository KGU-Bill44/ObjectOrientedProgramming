using LaboratoryWorkEight.Server.Models;
using ReactiveUI;

namespace LaboratoryWorkEight.Server.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private OceanWorldModel _oceanWorldModel;

    public MainWindowViewModel()
    {
        _oceanWorldModel = new OceanWorldModel();
        App.Current.Server.Start();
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