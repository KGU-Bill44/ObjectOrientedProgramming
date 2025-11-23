using System;
using Avalonia.Controls;
using LaboratoryWorkFive.Models;

namespace LaboratoryWorkFive.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void NumericUpDownOnValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        BackgroundModel.TimeScale = Convert.ToDouble(e.NewValue);
    }
}