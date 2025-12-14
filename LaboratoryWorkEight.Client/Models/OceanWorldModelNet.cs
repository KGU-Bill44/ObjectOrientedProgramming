using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class OceanWorldModelNet : ReactiveObject
{
    private BathyscapheModelNet _selectedBathyscaphe;

    public OceanWorldModelNet()
    {
        App.Current.MainSocket.SetExeQuery(ExeQuery);
        _selectedBathyscaphe = new BathyscapheModelNet();
    }

    public double Deep
    {
        get => 0; //_bounds.Height;
        set { App.Current.MainSocket.Send(4, value); }
    }

    public BathyscapheModelNet SelectedBathyscaphe
    {
        get => _selectedBathyscaphe;
        private set => this.RaiseAndSetIfChanged(ref _selectedBathyscaphe, value);
    }

    public void AddBathyscaphe()
    {
        App.Current.MainSocket.Send(1);
    }

    public void SelectNext()
    {
        App.Current.MainSocket.Send(3);
    }

    public void Select(int i)
    {
        App.Current.MainSocket.Send(2, i);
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
                    App.Current.ToConnect();
                    break;
            }
        });
    }
}