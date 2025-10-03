using System.Drawing.Drawing2D;
using static LaboratoryWorkTwo.DrawObject.ShapeGallery;

namespace LaboratoryWorkTwo.DrawObject;

public class ShapeObject : DrawnObject
{
    private readonly Point _startPoint;
    private readonly Point _endPoint;
    private readonly DrawShape _drawShape;

    public ShapeObject(Point startPoint, Point endPoint, int thickness, Color color, DashStyle dashStyle,
        DrawShape drawShape)
        : base(thickness, color, dashStyle)
    {
        _startPoint = startPoint;
        _endPoint = endPoint;
        _drawShape = drawShape;
    }

    public override void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        _drawShape.Invoke(graphics, _startPoint, _endPoint, new Pen(Color, Thickness) { DashStyle = DashStyle });
    }

    public override bool Includes(Point point)
    {
        return PointUtils.CalculateRectangle(_startPoint, _endPoint).Contains(point);
    }
}