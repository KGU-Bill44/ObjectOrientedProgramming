using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkSix.Models;

public class BirdModel : ReactiveObject
{
    private double _x;
    private double _y;

    private List<Point> _path;

    private double _speed = 10;
    private double _delay = 2000;

    public BirdModel(params Point[] path)
    {
        _path = new List<Point>(path);
        Point start = _path.First();
        X = start.X;
        Y = start.X;
        Task.Run(() =>
        {
            ToPoint(_path[1], false);
            FeedingTroughModel.Semaphore.WaitOne();
            ToPoint(_path[2], false);
            Thread.Sleep(Random.Shared.Next(5000, 10000));
            ToPoint(_path[1], false);
            FeedingTroughModel.Semaphore.Release();
            ToPoint(_path[0], false);
        });
    }

    public double X
    {
        get => _x;
        private set
        {
            this.RaiseAndSetIfChanged(ref _x, value);
            Dispatcher.UIThread.Invoke(() => this.RaisePropertyChanged());
        }
    }

    public double Y
    {
        get => _y;
        private set
        {
            this.RaiseAndSetIfChanged(ref _y, value);
            Dispatcher.UIThread.Invoke(() => this.RaisePropertyChanged());
        }
    }

    private void ToPoint(Point to, bool stop = true)
    {
        X = to.X;
        Y = to.Y;
        if (stop)
            Thread.Sleep(4000);
    }
}