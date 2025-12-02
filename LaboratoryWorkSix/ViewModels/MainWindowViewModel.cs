using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using LaboratoryWorkSix.Models;
using ReactiveUI;

namespace LaboratoryWorkSix.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private TreeModel _tree;
    private FeedingTroughModel _trough;
    private ObservableCollection<BirdModel> _birds = new ObservableCollection<BirdModel>();
    private DispatcherTimer _timer;
    private bool _isStopKillBirds = false;
    private readonly Task _cleanupTask;
    private int _intervalMaxSecond;
    private int _intervalMinSecond;
    private int _minFeedTime;
    private int _maxFeedTime;

    public MainWindowViewModel()
    {
        _tree = new TreeModel();
        _trough = new FeedingTroughModel();
        _timer = new DispatcherTimer();
        _timer.Tick += OnTick;
        _timer.Start();
        _cleanupTask = CreateKillBirdsTask();
        IntervalMaxSecond = 3;
        IntervalMinSecond = 1;
        MaxFeedTime = 10;
        MinFeedTime = 5;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _timer.Interval = TimeSpan.FromSeconds(Random.Shared.Next(IntervalMinSecond, IntervalMaxSecond));
        BirdModel bird = new BirdModel(new Point(-100, -100), _tree, _trough, MinFeedTime, MaxFeedTime);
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

    public int IntervalMinSecond
    {
        get => _intervalMinSecond;
        set => this.RaiseAndSetIfChanged(ref _intervalMinSecond, Math.Clamp(value, 0, IntervalMaxSecond));
    }

    public int IntervalMaxSecond
    {
        get => _intervalMaxSecond;
        set => this.RaiseAndSetIfChanged(ref _intervalMaxSecond, Math.Max(value, IntervalMinSecond));
    }

    public int MinFeedTime
    {
        get => _minFeedTime;
        set => this.RaiseAndSetIfChanged(ref _minFeedTime, Math.Clamp(value, 3, MaxFeedTime));
    }

    public int MaxFeedTime
    {
        get => _maxFeedTime;
        set => this.RaiseAndSetIfChanged(ref _maxFeedTime, Math.Max(value, MinFeedTime));
    }
}