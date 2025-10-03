using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo.DrawObject;

public class FreeLayoutDrawnObject : LayoutDrawnObject
{
    private readonly List<Point> _listOfPoints;

    public FreeLayoutDrawnObject(Point start, int thickness, Color color, DashStyle dashStyle) : base(thickness, color,
        dashStyle)
    {
        _listOfPoints = new List<Point>();
        _listOfPoints.Add(start);
    }

    public override void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        DrawPoints(_listOfPoints, Color, Thickness, DashStyle, graphics, clipRectangle);
    }

    public override bool Includes(Point point)
    {
        return _listOfPoints.Exists(p => PointUtils.IsPointNear(point, p));
    }

    private void DrawPoints(List<Point> points, Color color, int thickness, DashStyle dashStyle, Graphics graphics,
        Rectangle clipRectangle)
    {
        Pen pen = new Pen(color, thickness)
        {
            DashStyle = dashStyle
        };
        
        if (points.Count < 2)
        {
            graphics.FillEllipse(pen.Brush, PointUtils.CalculateRectangle(points.FirstOrDefault(new Point(0, 0)), thickness));
        }
        else
        {
            graphics.DrawCurve(pen, points.ToArray());
        }
    }

    public void AddPoint(Point point)
    {
        _listOfPoints.Add(point);
    }

    public override FreeDrawnObject Create()
    {
        return new FreeDrawnObject(_listOfPoints, Thickness, Color, DashStyle, DrawPoints);
    }
}