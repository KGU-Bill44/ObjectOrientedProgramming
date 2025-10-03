using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo.DrawObject
{
    public static class ShapeGallery
    {
        public delegate void DrawShape(Graphics graphics, Point start, Point end, Pen pen);

        public static readonly Dictionary<DrawShape, string> DelegateName = typeof(ShapeGallery).GetMethods()
            .Where(m => m.GetParameters().Length == 4 &&
                        m.GetParameters()[0].ParameterType == typeof(Graphics) &&
                        m.GetParameters()[1].ParameterType == typeof(Point) &&
                        m.GetParameters()[2].ParameterType == typeof(Point) &&
                        m.GetParameters()[3].ParameterType == typeof(Pen) &&
                        m.ReturnType == typeof(void))
            .ToDictionary(m => Delegate.CreateDelegate(typeof(DrawShape), m) as DrawShape, m => m.Name);

        public static readonly Dictionary<string, DrawShape> NameDelegate =
            DelegateName.ToDictionary(n => n.Value, n => n.Key);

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

        public static void DrawPoints(List<Point> points, Color color, int thickness, DashStyle dashStyle,
            Graphics graphics,
            Rectangle clipRectangle)
        {
            Pen pen = new Pen(color, thickness)
            {
                DashStyle = dashStyle
            };

            if (points.Count < 2)
            {
                graphics.FillEllipse(pen.Brush,
                    PointUtils.CalculateRectangle(points.FirstOrDefault(new Point(0, 0)), thickness));
            }
            else
            {
                graphics.DrawCurve(pen, points.ToArray());
            }
        }
    }
}