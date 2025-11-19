using System.Collections.ObjectModel;
using System.Windows.Input;
using LaboratoryWorkFive.Models;
using ReactiveUI;

namespace LaboratoryWorkFive.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private PoolModel _pool;
    private InletPipeModel _pipe;
    private ObservableCollection<PumpModel> _pumps;
    private PumpModel _selectPump;

    public MainWindowViewModel()
    {
        _pool = new PoolModel(2000, 0);
        _pipe = new InletPipeModel(_pool);
        _pumps = new ObservableCollection<PumpModel>();
        for (int i = 0; i < 5; i++)
        {
            AddPump();
        }
        
        SelectPump = _pumps[0];

        ResetPump = ReactiveCommand.Create(() =>
        {
            if (_selectPump != null) _selectPump.HasPower = !_selectPump.HasPower;
        });
        ResetPipe = ReactiveCommand.Create(() => _pipe.IsEnable = !_pipe.IsEnable);
    }

    public PoolModel Pool => _pool;

    public InletPipeModel Pipe => _pipe;

    public ObservableCollection<PumpModel> Pumps => _pumps;

    public ICommand ResetPump { get; }
    public ICommand ResetPipe { get; }

    public PumpModel SelectPump
    {
        get => _selectPump;
        set => this.RaiseAndSetIfChanged(ref _selectPump, value);
    }

    private void AddPump()
    {
        _pumps.Add(new PumpModel(_pool, 20));
    }
}