using System.Windows.Input;
using LaboratoryWorkThree.Models;
using ReactiveUI;

namespace LaboratoryWorkThree.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private OceanWorldModel _oceanWorldModel;
    private ICommand _addBathyscapheCommand;

    public MainWindowViewModel()
    {
        _oceanWorldModel = new OceanWorldModel();
        AddBathyscapheCommand = ReactiveCommand.Create(_oceanWorldModel.AddBathyscaphe);
    }

    public OceanWorldModel OceanWorldModel
    {
        get => _oceanWorldModel;
        private set => this.RaiseAndSetIfChanged(ref _oceanWorldModel, value);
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