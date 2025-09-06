namespace LaboratoryWorkOne.MathFigure;

public class Triangle : Shape
{
    private double _height;
    private double _bottom;

    public double Height
    {
        get => _height;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref _height, value);
            ResetStage();
        }
    }

    public double Bottom
    {
        get => _bottom;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref _bottom, value);
            ResetStage();
        }
    }

    public Triangle() : this(0, 0)
    {
    }

    public Triangle(double height, double bottom)
    {
        Height = height;
        Bottom = bottom;
    }

    protected override double CalculateSquare()
    {
        return _bottom * _height / 2;
    }

    protected override double CalculatePerimeter()
    {
        return _bottom + 2 * Math.Sqrt(Math.Pow(_bottom / 2, 2) + _height * _height);
    }

    public override string GetName()
    {
        return "Triangle";
    }
}