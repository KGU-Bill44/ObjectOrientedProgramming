namespace LaboratoryWorkTwo
{
    public static class ShapeGallery
    {
        public static void DrawElipse(Graphics graphics, Rectangle bounds, Pen pen)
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
