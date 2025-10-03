using System.Drawing.Drawing2D;
using System.Xml.Serialization;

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

    [XmlElement(IsNullable = false)]
    public List<Point> Points
    {
        get => _points;
        set => _points = value;
    }

    public override void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        Pen pen = new Pen(Color, Thickness)
        {
            DashStyle = DashStyle
        };

        if (Points.Count < 2)
        {
            graphics.FillEllipse(pen.Brush,
                PointUtils.CalculateRectangle(Points.FirstOrDefault(new Point(0, 0)), Thickness));
        }
        else
        {
            graphics.DrawCurve(pen, Points.ToArray());
        }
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