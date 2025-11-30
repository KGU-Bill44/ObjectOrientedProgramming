using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using LaboratoryWorkSix.Models;

namespace LaboratoryWorkSix.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private TreeModel _tree;
    private FeedingTroughModel _trough;
    private ObservableCollection<BirdModel> _birds = new ObservableCollection<BirdModel>();
    private DispatcherTimer _timer;
    private bool _isStopKillBirds = false;
    private readonly Task _cleanupTask;

    public MainWindowViewModel()
    {
        _tree = new TreeModel();
        _trough = new FeedingTroughModel();
        _timer = new DispatcherTimer();
        _timer.Tick += OnTick;
        _timer.Start();
        _cleanupTask = CreateKillBirdsTask();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _timer.Interval = TimeSpan.FromSeconds(Random.Shared.Next(1, 3));
        BirdModel bird = new BirdModel(new Point(-100, -100), _tree.GetRandomPoint(), _trough.GetRandomPoint());
        _birds.Add(bird);
    }
    
    private Task CreateKillBirdsTask()
    {
        return Task.Run(() =>
        {
            while (!_isStopKillBirds || _birds.Count > 0)
            {
                if (_birds.Count <= 0) continue;
                int indexOfCompleted = Task.WaitAny(_birds.Select(b => b.FlightTask).ToArray());
                Dispatcher.UIThread.Invoke(() => _birds.RemoveAt(indexOfCompleted));
            }
        });
    }

    public TreeModel Tree => _tree;

    public ObservableCollection<BirdModel> Birds => _birds;

    public FeedingTroughModel Trough => _trough;

    public void CanselAll()
    {
        _timer.Stop();
        _isStopKillBirds = true;
        _cleanupTask.Wait();
    }
}