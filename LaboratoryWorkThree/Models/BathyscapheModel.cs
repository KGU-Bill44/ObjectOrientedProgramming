using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkThree.Models;

public class BathyscapheModel : ReactiveObject, IUpdatable
{
    private OceanWorldModel _ocean;
    private Vector _trajectoryOfMovement;
    private Rect _bounds;
    private int _speed;

    public BathyscapheModel(Vector position, OceanWorldModel ocean)
    {
        _speed = 30;
        Bounds = new Rect(position.X, position.Y, 150, 100);
        _trajectoryOfMovement = Vector.Zero;
        _ocean = ocean;
    }

    public Rect Bounds
    {
        get => _bounds;
        private set => this.RaiseAndSetIfChanged(ref _bounds, value);
    }

    public void Ascent()
    {
        _trajectoryOfMovement += Vector.UnitY;
    }

    public void Diving()
    {
        _trajectoryOfMovement -= Vector.UnitY;
    }

    public void Left()
    {
        _trajectoryOfMovement -= Vector.UnitX;
    }

    public void Right()
    {
        _trajectoryOfMovement += Vector.UnitX;
    }

    public void Update(double deltaTime)
    {
        Rect newBounds = new Rect(Bounds.Position + _trajectoryOfMovement * deltaTime * _speed, Bounds.Size) ;
        if (_ocean.Bounds.Contains(newBounds))
        {
            Bounds = newBounds;
        }
        else
        {
            _trajectoryOfMovement = Vector.Zero;
        }
    }
}