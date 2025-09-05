namespace LaboratoryWorkOne.MathFigure;

public class Circle : Shape
{
    private double radius;

    public double Radius
    {
        get => radius;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref radius, value);
            Cacher.ResetStage();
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
        return 2 * radius;
    }

    public double SquareInner()
    {
        return Math.PI * radius * radius;
    }

    public double PerimeterInner()
    {
        return Diameter() * Math.PI;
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
        return "Сircle";
    }
}