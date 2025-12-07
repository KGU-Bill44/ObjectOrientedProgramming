using System;
using Avalonia.Controls;
using Avalonia.Input;
using LaboratoryWorkEight.Server.Models;

namespace LaboratoryWorkEight.Server.Views.Control;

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
}