using System.Windows.Input;
using LaboratoryWorkFour.Models;
using ReactiveUI;

namespace LaboratoryWorkFour.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private OceanWorldModel _oceanWorldModel;
    private ICommand _addBathyscapheCommand;
    private BathyscapheElementControlModel _elementControl;

    public MainWindowViewModel()
    {
        _oceanWorldModel = new OceanWorldModel();
        AddBathyscapheCommand = ReactiveCommand.Create(_oceanWorldModel.AddBathyscaphe);
        BathyscapheElementControl = new BathyscapheElementControlModel(_oceanWorldModel);
    }

    public OceanWorldModel OceanWorldModel
    {
        get => _oceanWorldModel;
        private set => this.RaiseAndSetIfChanged(ref _oceanWorldModel, value);
    }

    public BathyscapheElementControlModel BathyscapheElementControl
    {
        get => _elementControl;
        private set => this.RaiseAndSetIfChanged(ref _elementControl, value);
    }

    public ICommand AddBathyscapheCommand
    {
        get => _addBathyscapheCommand;
        private set => this.RaiseAndSetIfChanged(ref _addBathyscapheCommand, value);
    }

    protected override void Update(double deltaTime)
    {
        _oceanWorldModel.Update(deltaTime);
    }
}