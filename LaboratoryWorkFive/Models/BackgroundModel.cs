using System;
using System.ComponentModel;

namespace LaboratoryWorkFive.Models;

public abstract class BackgroundModel : BaseModel
{
    private BackgroundWorker _worker;
    private DateTime lastFrameTime;

    public BackgroundModel()
    {
        _worker = new BackgroundWorker();
        _worker.WorkerSupportsCancellation = true;
        _worker.DoWork += InnerWork;
        lastFrameTime = DateTime.Now;
    }

    private void InnerWork(object? sender, DoWorkEventArgs e)
    {
        while (!_worker.CancellationPending)
        {
            DateTime currentFrameTime = DateTime.Now;
            double deltaTime = (currentFrameTime - lastFrameTime).TotalSeconds;
            Work(deltaTime);
            lastFrameTime = currentFrameTime;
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