namespace LaboratoryWorkTwo
{
    public static class PointUtils
    {
        public static bool IsPointNear(Point point, Point neighborhoodPoint)
        {
            double distance = CalculateDistanceBetweenPoints(point, neighborhoodPoint);
            double buffer = 5;

            return distance < buffer;
        }

        public static void CalculateCenterRectangle(Rectangle bounds, Size size, out Rectangle result)
        {
            int halfOfHeight = CalculateHalf(bounds.Height);
            int halfOfWidth = CalculateHalf(bounds.Width);
            Size halfOfSize = size / 2;
            result = new Rectangle(halfOfWidth - halfOfSize.Width, halfOfHeight - halfOfSize.Height, size.Width, size.Width);
        }

        public static Rectangle Clip(Rectangle bounds, int size)
        {
            return new Rectangle(bounds.Location, new Size(bounds.Size.Width - size, bounds.Height - size));
        }

        public static double CalculateDistanceBetweenPoints(Point first, Point second)
        {
            return Math.Sqrt(Math.Pow(first.X - second.X, 2) + Math.Pow(first.Y - second.Y, 2));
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

        public static Rectangle CalculateRectangle(Point firstPoint, Point secondPoint)
        {
            int x = Math.Min(firstPoint.X, secondPoint.X);
            int y = Math.Min(firstPoint.Y, secondPoint.Y);
            int width = Math.Abs(firstPoint.X - secondPoint.X);
            int height = Math.Abs(firstPoint.Y - secondPoint.Y);
            return new Rectangle(x, y, width, height);
        }
        
        public static Rectangle CalculateRectangle(Point firstPoint, int thickness)
        {
            int halfThickness = CalculateHalf(thickness);
            return new Rectangle(firstPoint.X - halfThickness, firstPoint.Y - halfThickness, thickness, thickness);
        }
    }
}
