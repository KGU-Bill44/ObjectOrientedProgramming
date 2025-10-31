using System;
using Avalonia.Controls;
using Avalonia.Input;
using LaboratoryWorkFour.ViewModels;

namespace LaboratoryWorkFour.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is MainWindowViewModel typicalContext)
        {
            _viewModel = typicalContext;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_viewModel?.OceanWorldModel?.SelectedBathyscaphe == null) return;
        switch (e.Key)
        {
            case Key.W:
            case Key.Up:
                _viewModel.OceanWorldModel.SelectedBathyscaphe.Ascent();
                break;
            case Key.A:
            case Key.Left:
                _viewModel.OceanWorldModel.SelectedBathyscaphe.Left();
                break;
            case Key.S:
            case Key.Down:
                _viewModel.OceanWorldModel.SelectedBathyscaphe.Diving();
                break;
            case Key.D:
            case Key.Right:
                _viewModel.OceanWorldModel.SelectedBathyscaphe.Right();
                break;
        }
    }
}