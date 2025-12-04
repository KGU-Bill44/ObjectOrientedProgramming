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
    private Semaphore _semaphore;

    public BirdModel(Point startPoint, TreeModel tree, FeedingTroughModel trough, int minFeedTime, int maxFeedTime)
    {
        _semaphore = trough.Semaphore;
        ToPoint(startPoint);
        FlightTask = Task.Run(() =>
        {
            tree.Sit(this);
            
            while (true)
            {
                _semaphore.WaitOne();
                if (_semaphore != trough.Semaphore)
                {
                    _semaphore.Release();
                    _semaphore = trough.Semaphore;
                }
                else
                {
                    break;
                }
            }

            tree.Fly(this);
            trough.Sit(this);
            Thread.Sleep(Random.Shared.Next(minFeedTime * 1000, maxFeedTime * 1000));
            trough.Fly(this);
            _semaphore.Release();
            ToPoint(startPoint);
            Thread.Sleep(4000);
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

    public Task FlightTask { get; }

    public void ToPoint(Point to)
    {
        X = to.X;
        Y = to.Y;
    }
}