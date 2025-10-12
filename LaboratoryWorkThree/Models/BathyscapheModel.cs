using System.Numerics;
using ReactiveUI;

namespace LaboratoryWorkThree.Models;

public class BathyscapheModel : ReactiveObject
{
    private Vector2 _position;
    private int _deep;
    private Vector2 _trajectoryOfMovement;
    private int _speed;

    public BathyscapheModel()
    {
        _trajectoryOfMovement = Vector2.Zero;
        _speed = 30;
    }

    public Vector2 Position
    {
        get => _position;
        private set => this.RaiseAndSetIfChanged(ref _position, value);
    }

    public void Ascent()
    {
        _trajectoryOfMovement += Vector2.UnitY;
    }

    public void Diving()
    {
        _trajectoryOfMovement -= Vector2.UnitY;
    }

    public void Left()
    {
        _trajectoryOfMovement -= Vector2.UnitX;
    }

    public void Right()
    {
        _trajectoryOfMovement += Vector2.UnitX;
    }

    public void Update(float deltaTime)
    {
        Position = _position + _trajectoryOfMovement * deltaTime * _speed;
    }
}