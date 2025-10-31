using System;
using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkFour.Models;

public class BathyscapheModel : ReactiveObject, IUpdatable
{
    private OceanWorldModel _ocean;
    private Vector _trajectoryOfMovement;
    private Rect _bounds;
    private int _speed;
    private bool _isSelected;

    public BathyscapheModel(Vector position, OceanWorldModel ocean)
    {
        _speed = 30;
        Bounds = new Rect(position.X, position.Y, 0, 0).Inflate(new Thickness(75, 50));
        TrajectoryOfMovement = Vector.Zero;
        _ocean = ocean;
    }

    public Rect Bounds
    {
        get => _bounds;
        private set
        {
            this.RaiseAndSetIfChanged(ref _bounds, value);
            this.RaisePropertyChanged(nameof(Deep));
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        private set => this.RaiseAndSetIfChanged(ref _isSelected, value);
    }

    public int Speed
    {
        get => _speed;
        set => this.RaiseAndSetIfChanged(ref _speed, Math.Max(0, value));
    }

    public double Deep
    {
        get => _bounds.Y;
        set
        {
            this.RaiseAndSetIfChanged(
                ref _bounds,
                _bounds.WithY(Math.Clamp(value, _ocean.Bounds.Y, _ocean.Bounds.Bottom - _bounds.Height)));
            this.RaisePropertyChanged(nameof(Bounds));
        }
    }

    public Vector TrajectoryOfMovement
    {
        get => _trajectoryOfMovement;
        private set => this.RaiseAndSetIfChanged(ref _trajectoryOfMovement, value);
    }

    public void Ascent()
    {
        TrajectoryOfMovement -= Vector.UnitY;
    }

    public void Diving()
    {
        TrajectoryOfMovement += Vector.UnitY;
    }

    public void Left()
    {
        TrajectoryOfMovement -= Vector.UnitX;
    }

    public void Right()
    {
        TrajectoryOfMovement += Vector.UnitX;
    }

    public void Select()
    {
        IsSelected = true;
    }

    public void UnSelect()
    {
        IsSelected = false;
    }

    public void Update(double deltaTime)
    {
        Rect newBounds = new Rect(Bounds.Position + TrajectoryOfMovement * deltaTime * _speed, Bounds.Size);
        if (_ocean.Bounds.Contains(newBounds))
        {
            Bounds = newBounds;
        }
        else
        {
            TrajectoryOfMovement = Vector.Zero;
        }
    }

    public void FixRegion()
    {
        Rect boundsOfRegion = _ocean.Bounds;
        if (boundsOfRegion.Contains(_bounds)) return;
        Bounds = new Rect(
            Math.Clamp(Bounds.X, boundsOfRegion.X, boundsOfRegion.Right - Bounds.Width),
            Math.Clamp(Bounds.Y, boundsOfRegion.Y, boundsOfRegion.Bottom - Bounds.Height),
            Bounds.Width, Bounds.Height);
    }
}