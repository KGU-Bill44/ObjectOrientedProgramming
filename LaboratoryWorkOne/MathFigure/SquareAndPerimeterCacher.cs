namespace LaboratoryWorkOne.MathFigure;

public class SquareAndPerimeterCacher
{
    private bool isSquareCacheStage;
    private bool isPerimeterCacheStage;

    private double saveSquare;
    private double savePerimeter;

    public void ResetStage()
    {
        isPerimeterCacheStage = isSquareCacheStage = false;
    }

    public double GetCacheOrCalculateSquare(Func<double> newValueGetter)
    {
        if (isSquareCacheStage)
        {
            return saveSquare;
        }

        return saveSquare = newValueGetter.Invoke();
    }
    
    public double GetCacheOrCalculatePerimeter(Func<double> newValueGetter)
    {
        if (isPerimeterCacheStage)
        {
            return savePerimeter;
        }

        return savePerimeter = newValueGetter.Invoke();
    }
}