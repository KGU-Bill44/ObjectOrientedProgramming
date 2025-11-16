using System.Collections.ObjectModel;
using LaboratoryWorkFive.Models;

namespace LaboratoryWorkFive.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private PoolModel _pool;
    private InletPipeModel _pipe;
    private ObservableCollection<PumpModel> _pumps;

    public MainWindowViewModel()
    {
        _pool = new PoolModel(2000, 0);
        _pipe = new InletPipeModel(_pool);
        _pumps = new ObservableCollection<PumpModel>();
        for (int i = 0; i < 5; i++)
        {
            AddPump();
        }
    }

    private void AddPump()
    {
        _pumps.Add(new PumpModel(_pool, 20));
    }

    public PoolModel Pool => _pool;

    public InletPipeModel Pipe => _pipe;

    public ObservableCollection<PumpModel> Pumps => _pumps;
}