using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo;

public class DrawnObject : IDrawable
{
    private readonly Point _startPoint;
    private readonly Point _endPoint;
    private readonly int _thickness;
    private readonly Color _color;
    private readonly DashStyle _dashStyle;

    public DrawnObject(Point startPoint, Point endPoint, int thickness, Color color, DashStyle dashStyle)
    {
        _startPoint = startPoint;
        _endPoint = endPoint;
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
    }


    public void OnDraw(Graphics graphics, Rectangle clipRectangle)
    {
        throw new NotImplementedException();
    }
}