using System.Windows.Input;
using LaboratoryWorkEight.Client.Models;
using ReactiveUI;

namespace LaboratoryWorkEight.Client.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private readonly BathyscapheClient _bathyscapheClient;
    private OceanWorldModel _oceanWorldModel;
    private ICommand _addBathyscapheCommand;
    private ICommand _plusDeepCommand;
    private ICommand _minusDeepCommand;
    private BathyscapheElementControlModel _elementControl;

    public MainWindowViewModel(BathyscapheClient bathyscapheClient)
    {
        _bathyscapheClient = bathyscapheClient;

        _oceanWorldModel = new OceanWorldModel();
        _oceanWorldModel.AddBathyscaphe();
        _oceanWorldModel.Bathyscaphes[0].Select();

        AddBathyscapheCommand = ReactiveCommand.Create(_oceanWorldModel.AddBathyscaphe);
        PlusDeepCommand = ReactiveCommand.Create(() => _oceanWorldModel.Deep += 10);
        MinusDeepCommand = ReactiveCommand.Create(() => _oceanWorldModel.Deep -= 10);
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

    public ICommand PlusDeepCommand
    {
        get => _plusDeepCommand;
        private set => this.RaiseAndSetIfChanged(ref _plusDeepCommand, value);
    }

    public ICommand MinusDeepCommand
    {
        get => _minusDeepCommand;
        private set => this.RaiseAndSetIfChanged(ref _minusDeepCommand, value);
    }

    protected override void Update(double deltaTime)
    {
        _oceanWorldModel.Update(deltaTime);
    }
}