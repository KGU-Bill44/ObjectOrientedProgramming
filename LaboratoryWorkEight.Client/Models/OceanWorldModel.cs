using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class OceanWorldModel : ReactiveObject
{
    private readonly BathyscapheClient _bathyscapheClient;
    private BathyscapheModelNet _selectedBathyscaphe;
    private bool _deepNotSet;

    public OceanWorldModel(BathyscapheClient bathyscapheClient)
    {
        _bathyscapheClient = bathyscapheClient;
        _deepNotSet = true;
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
}