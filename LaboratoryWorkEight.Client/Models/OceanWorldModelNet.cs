using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class OceanWorldModelNet : ReactiveObject
{
    private readonly BathyscapheClient _bathyscapheClient;
    private BathyscapheModelNet _selectedBathyscaphe;

    public OceanWorldModelNet(BathyscapheClient bathyscapheClient)
    {
        _bathyscapheClient = bathyscapheClient;
        _bathyscapheClient.SetExeQuery(ExeQuery);
        _selectedBathyscaphe = new BathyscapheModelNet(bathyscapheClient);
    }

    public double Deep
    {
        get => 0; //_bounds.Height;
        set { _bathyscapheClient.SendAsync(4, value); }
    }

    public BathyscapheModelNet SelectedBathyscaphe
    {
        get => _selectedBathyscaphe;
        private set => this.RaiseAndSetIfChanged(ref _selectedBathyscaphe, value);
    }

    public void AddBathyscaphe()
    {
        _bathyscapheClient.SendAsync(1);
    }

    public void SelectNext()
    {
        _bathyscapheClient.SendAsync(3);
    }

    public void Select(int i)
    {
        _bathyscapheClient.SendAsync(2, i);
    }

    private void ExeQuery(int code, params double[] arguments)
    {
        Dispatcher.UIThread.Invoke(() =>
        {
            switch (code)
            {
                case 1:
                    SelectedBathyscaphe.Deep = arguments[0];
                    break;
                case 2:
                    SelectedBathyscaphe.InstantaneousSpeed = arguments[0];
                    break;
                case 3:
                    break;
            }
        });
    }
}