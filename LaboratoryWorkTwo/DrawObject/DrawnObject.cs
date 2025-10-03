using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo.DrawObject;

public abstract class DrawnObject : IDrawable
{
    private readonly int _thickness;
    private readonly Color _color;
    private readonly DashStyle _dashStyle;

    protected DrawnObject(int thickness, Color color, DashStyle dashStyle)
    {
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
    }

    public int Thickness => _thickness;
    public Color Color => _color;
    public DashStyle DashStyle => _dashStyle;

    public abstract void OnDraw(Graphics graphics, Rectangle clipRectangle);
    public abstract bool Includes(Point point);
}