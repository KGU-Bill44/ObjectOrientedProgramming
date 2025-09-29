using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo;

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

    private void DrawPoints(List<Point> points, Color color, int thickness, DashStyle dashStyle, Graphics graphics,
        Rectangle clipRectangle)
    {
        Pen pen = new Pen(color, thickness)
        {
            DashStyle = dashStyle
        };
        
        if (_listOfPoints.Count < 2)
        {
            graphics.FillEllipse(pen.Brush, PointUtils.CalculateRectangle(_listOfPoints.FirstOrDefault(new Point(0, 0)), thickness));
        }
        else
        {
            graphics.DrawCurve(pen, _listOfPoints.ToArray());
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