namespace LaboratoryWorkOne.MathFigure;

public abstract class Shape
{
    private double _square;
    private double _perimeter;

    protected Shape()
    {
        _square = 0;
        _perimeter = 0;
    }

    public double Square()
    {
        return _square;
    }

    public double Perimeter()
    {
        return _perimeter;
    }

    protected void ResetStage()
    {
        _square = CalculateSquare();
        _perimeter = CalculatePerimeter();
    }

    protected abstract double CalculatePerimeter();
    protected abstract double CalculateSquare();
    
    public abstract string GetName();
}