namespace LaboratoryWorkOne.MathFigure;

public class Rectangle : Shape
{
    private double _width;
    private double _height;
    
    public double Width
    {
        get => _width;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref _width, value);
            ResetStage();
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            SignificantNumber.SetPositiveValueOrZero(ref _height, value); 
            ResetStage();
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
    
    public double Semiperimeter()
    {
        return _width + _height;
    }

    protected override double CalculateSquare()
    {
        return _width * _height;
    }

    protected override double CalculatePerimeter()
    {
        return Semiperimeter() * 2;
    }

    public override string GetName()
    {
        return "Rectangle";
    }
}