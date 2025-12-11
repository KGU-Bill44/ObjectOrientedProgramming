using LaboratoryWorkEight.Server.Models;
using ReactiveUI;

namespace LaboratoryWorkEight.Server.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private OceanWorldModel _oceanWorldModel;
    private BathyscapheServer _server;

    public MainWindowViewModel()
    {
        _oceanWorldModel = new OceanWorldModel();
        /*
        _oceanWorldModel.AddBathyscaphe();
        _oceanWorldModel.Bathyscaphes[0].Select();
        */

        _server = new BathyscapheServer(_oceanWorldModel.ExeQuery);
        _oceanWorldModel.BathyscapheServer = _server;
        _server.Listen();
    }

    public OceanWorldModel OceanWorldModel
    {
        get => _oceanWorldModel;
        private set => this.RaiseAndSetIfChanged(ref _oceanWorldModel, value);
    }

    public BathyscapheServer Server => _server;

    protected override void Update(double deltaTime)
    {
        _oceanWorldModel.Update(deltaTime);
    }
}