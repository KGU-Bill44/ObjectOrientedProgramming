using System.Windows.Input;
using LaboratoryWorkEight.Client.Models;
using ReactiveUI;

namespace LaboratoryWorkEight.Client.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly BathyscapheClient _bathyscapheClient;
    private OceanWorldModelNet _oceanWorldModelNet;
    private ICommand _addBathyscapheCommand;
    private ICommand _plusDeepCommand;
    private ICommand _minusDeepCommand;
    private BathyscapheElementControlModel _elementControl;

    public MainWindowViewModel(BathyscapheClient bathyscapheClient)
    {
        _bathyscapheClient = bathyscapheClient;

        _oceanWorldModelNet = new OceanWorldModelNet(_bathyscapheClient);
        _oceanWorldModelNet.AddBathyscaphe();
        _oceanWorldModelNet.Select(0);

        AddBathyscapheCommand = ReactiveCommand.Create(_oceanWorldModelNet.AddBathyscaphe);
        PlusDeepCommand = ReactiveCommand.Create(() => _oceanWorldModelNet.Deep += 10);
        MinusDeepCommand = ReactiveCommand.Create(() => _oceanWorldModelNet.Deep -= 10);
        BathyscapheElementControl = new BathyscapheElementControlModel(_oceanWorldModelNet);
    }

    public OceanWorldModelNet OceanWorldModelNet
    {
        get => _oceanWorldModelNet;
        private set => this.RaiseAndSetIfChanged(ref _oceanWorldModelNet, value);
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
}