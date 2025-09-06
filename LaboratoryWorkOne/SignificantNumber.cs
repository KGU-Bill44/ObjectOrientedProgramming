namespace LaboratoryWorkOne;

public static class SignificantNumber
{
    public static void SetPositiveValueOrZero(ref double field, double value)
    {
        field = 0;
        if (value > 0)
        {
            field = value;
        }
    }
}