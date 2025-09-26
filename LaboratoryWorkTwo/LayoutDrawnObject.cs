using System.Drawing.Drawing2D;
using static LaboratoryWorkTwo.ShapeGallery;

namespace LaboratoryWorkTwo;

public class LayoutDrawnObject : IDrawable
{
    private readonly Point _startPoint;
    private Point _endPoint;
    private readonly int _thickness;
    private readonly Color _color;
    private readonly DashStyle _dashStyle;
    private readonly DrawShape _drawShape;

    public LayoutDrawnObject(Point startPoint, Point endPoint, int thickness, Color color, DashStyle dashStyle, DrawShape selected)
    {
        _startPoint = startPoint;
        _endPoint = endPoint;
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
        _drawShape = selected;
    }

    public Point EndPoint
    {
        set => _endPoint = value;
    }

    public void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        _drawShape.Invoke(graphics, PointUtils.CalculateRectangle(_startPoint, _endPoint), new Pen(_color, _thickness) { DashStyle = _dashStyle });
    }

    public DrawnObject Create()
    {
        return new DrawnObject(_startPoint, _endPoint, _thickness, _color, _dashStyle, _drawShape);
    }
}