using System;
using System.Collections.ObjectModel;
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
        _timer.Interval = TimeSpan.FromSeconds(Random.Shared.Next(5, 15));
        BirdModel bird = new BirdModel();
        _birds.Add(bird);
        bird.ToPoint(_tree.GetRandomPoint());
    }

    public TreeModel Tree => _tree;

    public ObservableCollection<BirdModel> Birds => _birds;

    public FeedingTroughModel Trough => _trough;
}