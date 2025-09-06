namespace LaboratoryWorkOne.MathFigure;

public class Circle : Shape
{
    private double _radius;

    public double Radius
    {
        get => _radius;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref _radius, value);
            ResetStage();
        }
    }

    public Circle() : this(0)
    {
    }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double Diameter()
    {
        return 2 * _radius;
    }

    protected override double CalculateSquare()
    {
        return Math.PI * _radius * _radius;
    }

    protected override double CalculatePerimeter()
    {
        return Diameter() * Math.PI;
    }

    public override string GetName()
    {
        return "Circle";
    }
}