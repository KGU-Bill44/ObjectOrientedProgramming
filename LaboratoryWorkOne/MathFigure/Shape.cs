namespace LaboratoryWorkOne.MathFigure;

public abstract class Shape
{
    protected SquareAndPerimeterCacher Cacher { get; }

    public Shape()
    {
        Cacher = new SquareAndPerimeterCacher();
    }

    public abstract double Square();
    public abstract double Perimeter();
    public abstract string GetName();
}