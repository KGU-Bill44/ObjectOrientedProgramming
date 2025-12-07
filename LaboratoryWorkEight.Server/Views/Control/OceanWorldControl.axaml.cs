using System;
using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Input;
using LaboratoryWorkEight.Server.Models;

namespace LaboratoryWorkEight.Server.Views.Control;

public partial class OceanWorldControl : UserControl
{
    private OceanWorldModel _viewModel;
    
    public OceanWorldControl()
    {
        InitializeComponent();
    }
    
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is OceanWorldModel typicalContext)
        {
            if (_viewModel != null)
            {
                _viewModel.Bathyscaphes.CollectionChanged -= BathyscaphesOnCollectionChanged;
            }
            _viewModel = typicalContext;
            _viewModel.Bathyscaphes.CollectionChanged += BathyscaphesOnCollectionChanged;
        }
    }

    private void BathyscaphesOnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            Focus();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_viewModel?.SelectedBathyscaphe == null) return;
        switch (e.Key)
        {
            case Key.W:
            case Key.Up:
                _viewModel.SelectedBathyscaphe.Ascent();
                break;
            case Key.A:
            case Key.Left:
                _viewModel.SelectedBathyscaphe.Left();
                break;
            case Key.S:
            case Key.Down:
                _viewModel.SelectedBathyscaphe.Diving();
                break;
            case Key.D:
            case Key.Right:
                _viewModel.SelectedBathyscaphe.Right();
                break;
        }
    }
}