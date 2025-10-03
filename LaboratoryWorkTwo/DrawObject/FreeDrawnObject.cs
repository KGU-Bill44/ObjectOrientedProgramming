using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo.DrawObject;

public class FreeDrawnObject : DrawnObject
{
    private List<Point> _points;
    private Action<List<Point>, Color, int, DashStyle, Graphics, Rectangle> _drawPoints;

    public FreeDrawnObject(List<Point> points, int thickness, Color color, DashStyle dashStyle,
        Action<List<Point>, Color, int, DashStyle, Graphics, Rectangle> drawPoints) : base(thickness,
        color, dashStyle)
    {
        _points = points;
        _drawPoints = drawPoints;
    }

    public override void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        _drawPoints.Invoke(_points, Color, Thickness, DashStyle, graphics, clipRectangle);
    }

    public override bool Includes(Point point)
    {
        return _points.Exists(p => PointUtils.IsPointNear(point, p));
    }
}