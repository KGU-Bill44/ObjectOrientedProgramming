using System.ComponentModel;

namespace LaboratoryWorkFive.Models;

public abstract class BackgroundModel : BaseModel
{
    private BackgroundWorker _worker;

    public BackgroundModel()
    {
        _worker = new BackgroundWorker();
        _worker.WorkerSupportsCancellation = true;
        _worker.DoWork += InnerWork;
    }

    protected bool IsCancel => _worker.CancellationPending;

    private void InnerWork(object? sender, DoWorkEventArgs e)
    {
        while (!_worker.CancellationPending)
        {
            Work();
        }
    }

    public void Stop() => _worker.CancelAsync();
    public void Start() => _worker.RunWorkerAsync();

    protected abstract void Work();
}