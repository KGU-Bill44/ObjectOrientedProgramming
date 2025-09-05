namespace LaboratoryWorkOne.MathFigure;

public class Rectangle : Shape
{
    private double width;
    private double height;
    
    public double Width
    {
        get => width;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref width, value);
            Cacher.ResetStage();
        }
    }

    public double Height
    {
        get => height;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref height, value); 
            Cacher.ResetStage();
        }
    }

    public Rectangle() : this(0, 0)
    {
    }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    private double SquareInner()
    {
        return width * height;
    }

    public override double Square()
    {
        return Cacher.GetCacheOrCalculateSquare(SquareInner);
    }

    public double Semiperimeter()
    {
        return width + height;
    }

    public double PerimeterInner()
    {
        return Semiperimeter() * 2;
    }
    
    public override double Perimeter()
    {
        return Cacher.GetCacheOrCalculatePerimeter(PerimeterInner);
    }

    public override string GetName()
    {
        return "Rectangle";
    }
}