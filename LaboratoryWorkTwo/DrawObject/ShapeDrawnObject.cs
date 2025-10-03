using System.Drawing.Drawing2D;
using System.Xml.Serialization;
using static LaboratoryWorkTwo.DrawObject.ShapeGallery;

namespace LaboratoryWorkTwo.DrawObject;

public class ShapeDrawnObject : DrawnObject
{
    private Point _startPoint;
    private Point _endPoint;
    private DrawShape _drawShape;

    public ShapeDrawnObject()
    {
    }
    
    public ShapeDrawnObject(Point startPoint, Point endPoint, int thickness, Color color, DashStyle dashStyle,
        DrawShape drawShape)
        : base(thickness, color, dashStyle)
    {
        _startPoint = startPoint;
        _endPoint = endPoint;
        _drawShape = drawShape;
    }

    [XmlElement(IsNullable = false)]
    public Point StartPoint
    {
        get => _startPoint;
        set => _startPoint = value;
    }
    
    [XmlElement(IsNullable = false)]
    public Point EndPoint
    {
        get => _endPoint;
        set => _endPoint = value;
    }

    [XmlElement(IsNullable = false)]
    public string ShapeName
    {
        get => DelegateName[_drawShape];
        set => _drawShape = NameDelegate[value];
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