using System.Windows.Input;
using ReactiveUI;

namespace LaboratoryWorkFour.Models;

public class BathyscapheElementControlModel
{
    private OceanWorldModel _ocean;
    private ICommand _ascentCommand;
    private ICommand _divingCommand;
    private ICommand _leftCommand;
    private ICommand _rightCommand;
    private ICommand _nextCommand;

    public BathyscapheElementControlModel(OceanWorldModel ocean)
    {
        _ocean = ocean;
        _ascentCommand = ReactiveCommand.Create(() => ocean.SelectedBathyscaphe?.Ascent());
        _divingCommand = ReactiveCommand.Create(() => ocean.SelectedBathyscaphe?.Diving());
        _leftCommand = ReactiveCommand.Create(() => ocean.SelectedBathyscaphe?.Left());
        _rightCommand = ReactiveCommand.Create(() => ocean.SelectedBathyscaphe?.Right());
        _nextCommand = ReactiveCommand.Create(() => ocean.SelectNext());
    }

    public ICommand AscentCommand => _ascentCommand;
    public ICommand DivingCommand => _divingCommand;
    public ICommand LeftCommand => _leftCommand;
    public ICommand RightCommand => _rightCommand;
    public OceanWorldModel Ocean => _ocean;
    public ICommand NextCommand => _nextCommand;
}