using System;
using LaboratoryWorkThree.Models;
using ReactiveUI;

namespace LaboratoryWorkThree.ViewModels;

public class MainWindowViewModel : GameLoopViewModel
{
    private OceanWorldModel _oceanWorldModel;

    public MainWindowViewModel()
    {
        _oceanWorldModel = new OceanWorldModel();
    }

    public OceanWorldModel OceanWorldModel
    {
        get => _oceanWorldModel;
        private set => this.RaiseAndSetIfChanged(ref _oceanWorldModel, value);
    }

    protected override void Update(float deltaTime)
    {
        _oceanWorldModel.Update(deltaTime);
    }
}