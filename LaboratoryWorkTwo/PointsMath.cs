namespace LaboratoryWorkTwo
{
    public static class PointsMath
    {
        public static bool IsPointOnLine(Point point, Point start, Point end)
        {
            float distance = PointToLineDistance(point, start, end);
            float buffer = 5;

            return distance < buffer;
        }


        public static float PointToLineDistance(Point point, Point start, Point end)
        {
            double area = Math.Abs((start.X - point.X) * (end.Y - point.Y) - (start.Y - point.Y) * (end.X - point.X));
            double lineLength = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));

            if (lineLength == 0)
            {
                return DistanceBetweenPoints(point, start);
            }

            return (float)(area / lineLength);
        }

        public static float DistanceBetweenPoints(Point a, Point b)
        {
            return (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
        }
    }
}
