using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo.DrawObject;

public abstract class LayoutDrawnObject : IDrawable
{
    private readonly int _thickness;
    private readonly Color _color;
    private readonly DashStyle _dashStyle;

    protected LayoutDrawnObject(int thickness, Color color, DashStyle dashStyle)
    {
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
    }

    protected int Thickness => _thickness;
    protected Color Color => _color;
    protected DashStyle DashStyle => _dashStyle;

    public abstract void OnDraw(Graphics graphics, Rectangle clipRectangle);
    public abstract bool Includes(Point point);
    public abstract DrawnObject Create();
}