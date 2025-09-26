namespace LaboratoryWorkTwo
{
    public static class ShapeGallery
    {
        public delegate void DrawShape(Graphics graphics, Point start, Point end, Pen pen);

        public static void DrawEllipse(Graphics graphics, Point start, Point end, Pen pen)
        {
            graphics.DrawEllipse(pen, PointUtils.CalculateRectangle(start, end));
        }

        public static void DrawRectangle(Graphics graphics, Point start, Point end, Pen pen)
        {
            graphics.DrawRectangle(pen, PointUtils.CalculateRectangle(start, end));
        }
        public static void DrawLine(Graphics graphics, Point start, Point end, Pen pen)
        {
            graphics.DrawLine(pen, start, end);
        }

        public static void DrawPoint(Graphics graphics, Point start, Point end, Pen pen)
        {
            graphics.FillEllipse(pen.Brush, PointUtils.CalculateRectangle(start, end));
        }
    }
}
