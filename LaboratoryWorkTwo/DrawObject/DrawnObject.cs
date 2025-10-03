using System.Drawing.Drawing2D;
using System.Xml.Serialization;

namespace LaboratoryWorkTwo.DrawObject;

[XmlInclude(typeof(ShapeDrawnObject)), XmlInclude(typeof(FreeDrawnObject))]
public abstract class DrawnObject : IDrawable
{
    private int _thickness;
    private Color _color;
    private DashStyle _dashStyle;

    public DrawnObject()
    {
    }

    protected DrawnObject(int thickness, Color color, DashStyle dashStyle)
    {
        _thickness = thickness;
        _color = color;
        _dashStyle = dashStyle;
    }

    [XmlElement(IsNullable = false)]
    public int Thickness
    {
        get => _thickness;
        set => _thickness = value;
    }

    [XmlIgnore]
    public Color Color
    {
        get => _color;
        set => _color = value;
    }

    [XmlElement(IsNullable = false)]
    public int ColorInt
    {
        get => _color.ToArgb();
        set => _color = Color.FromArgb(value);
    }

    [XmlElement(IsNullable = false)]
    public DashStyle DashStyle
    {
        get => _dashStyle;
        set => _dashStyle = value;
    }

    public abstract void OnDraw(Graphics graphics, Rectangle clipRectangle);
    public abstract bool Includes(Point point);
}