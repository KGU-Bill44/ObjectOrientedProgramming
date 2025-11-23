using System;
using System.ComponentModel;
using System.Threading;

namespace LaboratoryWorkFive.Models;

public abstract class BackgroundModel : BaseModel
{
    private BackgroundWorker _worker;
    private DateTime _lastFrameTime;
    private static double _timeScale = 1;

    public BackgroundModel()
    {
        _worker = new BackgroundWorker();
        _worker.WorkerSupportsCancellation = true;
        _worker.DoWork += InnerWork;
    }

    public static double TimeScale
    {
        get => _timeScale;
        set => _timeScale = Math.Max(0, value);
    }

    private void InnerWork(object? sender, DoWorkEventArgs e)
    {
        _lastFrameTime = DateTime.Now;
        while (!_worker.CancellationPending)
        {
            DateTime currentFrameTime = DateTime.Now;
            double deltaTime = (currentFrameTime - _lastFrameTime).TotalSeconds;
            Work(deltaTime * TimeScale);
            _lastFrameTime = currentFrameTime;

            Thread.Sleep(16);
        }
    }

    public void Stop()
    {
        if (_worker.IsBusy)
            _worker.CancelAsync();
    }

    public void Start()
    {
        if (_worker.IsBusy) return;
        _worker.RunWorkerAsync();
    }

    protected abstract void Work(double deltaTime);
}