using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo.DrawObject;

public class FreeDrawnObject : DrawnObject
{
    private List<Point> _points;

    public FreeDrawnObject()
    {
    }

    public FreeDrawnObject(Point startPoint, int thickness, Color color, DashStyle dashStyle) : 
        base(thickness, color, dashStyle)
    {
        _points = new List<Point>();
        _points.Add(startPoint);
    }

    public List<Point> Points
    {
        get => _points;
        set => _points = value;
    }

    public override void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        ShapeGallery.DrawPoints(_points, Color, Thickness, DashStyle, graphics, clipRectangle);
    }

    public override bool Includes(Point point)
    {
        return _points.Exists(p => PointUtils.IsPointNear(point, p));
    }

    public void AddPoint(Point point)
    {
        _points.Add(point);
    }
}