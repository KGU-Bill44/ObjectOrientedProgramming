using System.Numerics;
using Avalonia;

namespace LaboratoryWorkThree.Util;

public static class VectorPointConvert
{
    public static Vector2 ToVector2(this Point point)
    {
        return new Vector2((float)point.X, (float)point.Y);
    }
}