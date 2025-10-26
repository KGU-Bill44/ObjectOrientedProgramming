using System;
using Avalonia.Controls;
using Avalonia.Input;
using LaboratoryWorkFour.Models;

namespace LaboratoryWorkFour.Views.Control;

public partial class BathyscapheControl : UserControl
{
    private BathyscapheModel _model;

    public BathyscapheControl()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        if (DataContext is BathyscapheModel bathyscaphe)
            _model = bathyscaphe;
        base.OnDataContextChanged(e);
    }

    protected override void OnGotFocus(GotFocusEventArgs e)
    {
        _model.Select();
        base.OnGotFocus(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        switch (e.Key)
        {
            case Key.W:
            case Key.Up:
                _model.Ascent();
                break;
            case Key.A:
            case Key.Left:
                _model.Left();
                break;
            case Key.S:
            case Key.Down:
                _model.Diving();
                break;
            case Key.D:
            case Key.Right:
                _model.Right();
                break;
        }
    }
}