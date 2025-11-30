using System;
using System.Collections.ObjectModel;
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

    public MainWindowViewModel()
    {
        _tree = new TreeModel();
        _trough = new FeedingTroughModel();
        _timer = new DispatcherTimer();
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _timer.Interval = TimeSpan.FromSeconds(Random.Shared.Next(1, 3));
        BirdModel bird = new BirdModel(new Point(-100, -100), _tree.GetRandomPoint(), _trough.GetRandomPoint());
        _birds.Add(bird);
    }

    public TreeModel Tree => _tree;

    public ObservableCollection<BirdModel> Birds => _birds;

    public FeedingTroughModel Trough => _trough;
}