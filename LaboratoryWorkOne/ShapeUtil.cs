using LaboratoryWorkOne.MathFigure;

namespace LaboratoryWorkOne;

public static class ShapeUtil
{
    private static readonly Random Random = new Random();
    
    public static Shape CreateRandomFigureBtType(int type)
    {
        Shape someShape = null;
        
        switch (type)
        {
            case 0:
                someShape = new Circle(GetRandomNumber());
                break;
            case 1:
                someShape = new Triangle(GetRandomNumber(), GetRandomNumber());
                break;
            case 2:
                someShape = new Rectangle(GetRandomNumber(), GetRandomNumber());
                break;
        }

        return someShape;
    }

    private static double GetRandomNumber()
    {
        return Random.Next(10, 100);
    }
}