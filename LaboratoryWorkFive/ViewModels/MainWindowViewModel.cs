using LaboratoryWorkFive.Models;

namespace LaboratoryWorkFive.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private PoolModel _pool;
    private InletPipeModel _pipe;

    public MainWindowViewModel()
    {
        _pool = new PoolModel(100, 50);
        _pipe = new InletPipeModel(_pool);
    }

    public PoolModel Pool => _pool;

    public InletPipeModel Pipe => _pipe;
}