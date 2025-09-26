using System.Drawing.Drawing2D;
using static LaboratoryWorkTwo.ShapeGallery;

namespace LaboratoryWorkTwo;

public class DrawnObject : IDrawable
{
    private readonly Point _startPoint;
    private readonly Point _endPoint;
    private readonly int _thickness;
    private readonly Color _color;
    private readonly DashStyle _dashStyle;
    private readonly DrawShape _drawShape;

    public DrawnObject(Point startPoint, Point endPoint, int thickness, Color color, DashStyle dashStyle, DrawShape drawShape)
    {
        _startPoint = startPoint;
        _endPoint = endPoint;
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
        _drawShape = drawShape;
    }

    public void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        _drawShape.Invoke(graphics, PointUtils.CalculateRectangle(_startPoint, _endPoint), new Pen(_color, _thickness) { DashStyle = _dashStyle });
    }
}