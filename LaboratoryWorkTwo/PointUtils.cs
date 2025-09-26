namespace LaboratoryWorkTwo
{
    public static class PointUtils
    {
        public static bool IsPointNearLine(Point point, Point start, Point end)
        {
            float distance = CalculateDistanceBetweenPoints(point, start, end);
            float buffer = 5;

            return distance < buffer;
        }

        public static float CalculateDistanceBetweenPoints(Point point, Point start, Point end)
        {
            double area = Math.Abs((start.X - point.X) * (end.Y - point.Y) - (start.Y - point.Y) * (end.X - point.X));
            double lineLength = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));

            if (lineLength == 0)
            {
                return CalculateDistanceBetweenPoints(point, start);
            }

            return (float)(area / lineLength);
        }

        public static void CalculateCenterRectangle(Rectangle bounds, Size size, out Rectangle result)
        {
            int halfOfHeight = CalculateHalf(bounds.Height);
            int halfOfWidth = CalculateHalf(bounds.Width);
            Size halfOfSize = size / 2;
            result = new Rectangle(halfOfWidth - halfOfSize.Width, halfOfHeight - halfOfSize.Height, size.Width, size.Width);
        }

        public static float CalculateDistanceBetweenPoints(Point first, Point second)
        {
            return (float)Math.Sqrt(Math.Pow(first.X - second.X, 2) + Math.Pow(first.Y - second.Y, 2));
        }

        public static void CalculateHorizontalCenterLinePoints(Rectangle bounds, out Point start, out Point end)
        {
            int heightOfLine = CalculateHalf(bounds.Height);
            int deltaSideOfLine = CalculateQuarter(bounds.Width);
            start = new Point(bounds.Left + deltaSideOfLine, bounds.Top + heightOfLine);
            end = new Point(bounds.Right - deltaSideOfLine, bounds.Top + heightOfLine);
        }

        public static int CalculateQuarter(int interval)
        {
            return interval / 4;
        }
        public static int CalculateHalf(int interval)
        {
            return interval / 2;
        }

        public static Rectangle CalculateRectangle(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);
            return new Rectangle(x, y, width, height);
        }
    }
}
