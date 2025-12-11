using System;
using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheModelNet : ReactiveObject
{
    private readonly BathyscapheClient _bathyscapheClient;
    private OceanWorldModel _ocean;
    private double _instantaneousSpeed;
    public double _deep;

    public BathyscapheModelNet(BathyscapheClient bathyscapheClient)
    {
        _bathyscapheClient = bathyscapheClient;
    }

    public double InstantaneousSpeed
    {
        get => _instantaneousSpeed;
        set => _instantaneousSpeed = value;
    }

    public double Deep
    {
        get => _deep;
        set => _deep = value;
    }

    public void Ascent()
    {
        _bathyscapheClient.SendAsync(5, -Vector.UnitY);
    }

    public void Diving()
    {
        _bathyscapheClient.SendAsync(5, Vector.UnitY);
    }

    public void Left()
    {
        _bathyscapheClient.SendAsync(6, -Vector.UnitX);
    }

    public void Right()
    {
        _bathyscapheClient.SendAsync(6, Vector.UnitX);
    }
}