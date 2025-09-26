namespace LaboratoryWorkTwo
{
    public static class ShapeGallery
    {
        public delegate void DrawShape(Graphics graphics, Rectangle bounds, Pen pen);

        public static void DrawEllipse(Graphics graphics, Rectangle bounds, Pen pen)
        {
            graphics.DrawEllipse(pen, bounds);
        }

        public static void DrawRectangle(Graphics graphics, Rectangle bounds, Pen pen)
        {
            graphics.DrawRectangle(pen, bounds);
        }
        public static void DrawLine(Graphics graphics, Rectangle bounds, Pen pen)
        {
            graphics.DrawLine(pen, bounds.Location, Point.Add(bounds.Location, bounds.Size));
        }

        public static void DrawPoint(Graphics graphics, Rectangle bounds, Pen pen)
        {
            graphics.FillEllipse(pen.Brush, bounds);
        }
    }
}
