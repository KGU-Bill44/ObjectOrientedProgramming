using System;
using Avalonia.Threading;

namespace LaboratoryWorkEight.Server.ViewModels;

public abstract class GameLoopViewModel : ViewModelBase
{
    private DispatcherTimer _timer;
    private DateTime _lastFrameTime;

    public GameLoopViewModel()
    {
        _timer = new DispatcherTimer();
        _timer.Tick += Tick;
        _lastFrameTime = DateTime.Now;
        _timer.Start();
    }

    private void Tick(object? sender, EventArgs e)
    {
        DateTime currentFrame = DateTime.Now;
        double deltaTime = (currentFrame - _lastFrameTime).TotalSeconds;
        _lastFrameTime = currentFrame;
        Update(deltaTime);
    }

    protected abstract void Update(double deltaTime);
}