using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo;

public class LayoutDrawnObject : IDrawable
{
    private readonly Point _startPoint;
    private Point _endPoint;
    private readonly int _thickness;
    private readonly Color _color;
    private readonly DashStyle _dashStyle;

    public LayoutDrawnObject(Point startPoint, Point endPoint, int thickness, Color color, DashStyle dashStyle)
    {
        _startPoint = startPoint;
        _endPoint = endPoint;
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
    }

    public Point EndPoint
    {
        set => _endPoint = value;
    }

    public void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        
    }

    public DrawnObject Create()
    {
        return new DrawnObject(_startPoint, _endPoint, _thickness, _color, _dashStyle);
    }
}