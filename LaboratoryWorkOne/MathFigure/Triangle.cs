namespace LaboratoryWorkOne.MathFigure;

public class Triangle : Shape
{
    private double height;
    private double bottom;

    public double Height
    {
        get => height;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref height, value);
            Cacher.ResetStage();
        }
    }

    public double Bottom
    {
        get => bottom;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref bottom, value);
            Cacher.ResetStage();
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

    public double SquareInner()
    {
        return bottom * height / 2;
    }

    public double PerimeterInner()
    {
        return bottom + 2 * Math.Sqrt(Math.Pow(bottom / 2, 2) + height * height);
    }

    public override double Square()
    {
        return Cacher.GetCacheOrCalculateSquare(SquareInner);
    }

    public override double Perimeter()
    {
        return Cacher.GetCacheOrCalculatePerimeter(PerimeterInner);
    }

    public override string GetName()
    {
        return "Triangle";
    }
}