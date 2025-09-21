using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

namespace LaboratoryWorkTwo;

public class LineImpl
{
    private static readonly Regex FormatLine = new Regex("\\{ \\(-?[\\d]{1,}, -?[\\d]{1,}\\) \\(-?[\\d]{1,}, -?[\\d]{1,}\\) -?\\d* \\d .*\\}");
    private static readonly Regex PointRegex = new Regex("\\(-?[\\d]{1,}, -?[\\d]{1,}\\)");

    public static LineImpl CreateLineByFormat(string anyString)
    {
        if (!FormatLine.IsMatch(anyString))
        {
            throw new FormatException("Строка не соответствует формату описание точки. Нужный формат: " +
                "{ (X, Y) (X, Y) argbInt Width Style}");
        }

        string[] split = anyString.Split(' ');

        List<Point> points = PointRegex.Matches(anyString).Select(m =>
        {
            string[] coordinete = m.Value.Substring(1, m.Length - 2).Split(", ");
            return new Point(int.Parse(coordinete[0]), int.Parse(coordinete[1]));
        }).ToList();

        int intArgb = int.Parse(split[5]);
        int width = int.Parse(split[6]);
        DashStyle style = Enum.Parse<DashStyle>(split[7][..^1]);
        
        return new LineImpl(points[0], points[1], Color.FromArgb(intArgb),width, style);
    }



    private readonly List<Rectangle> _rectangles;
    private SelectMode _selectMode;

    public Point StartPoint { get; set; }
    public Point EndPoint { get; set; }
    public Color Color { get; set; }
    public float Width { get; set; }
    public DashStyle DashStyle { get; set; }
    public Rectangle SelectEnd { get; set; }

    public SelectMode Mode
    {
        get => _selectMode;
        set
        {
            _rectangles.Clear();

            if (value == SelectMode.Edit)
            {
                _rectangles.Add(new Rectangle(StartPoint.X - 2, StartPoint.Y - 2, 4, 4));
                _rectangles.Add(new Rectangle(EndPoint.X - 2, EndPoint.Y - 2, 4, 4));
            }
            else
            {
                SelectEnd = Rectangle.Empty;
            }

            _selectMode = value;
        }
    }

    public List<Rectangle> Rectangles => _rectangles;

    public LineImpl(Point startPoint, Point endPoint, Color color, float width, DashStyle dashStyle, SelectMode mode)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
        Color = color;
        Width = width;
        DashStyle = dashStyle;
        _rectangles = new List<Rectangle>();
        Mode = mode;
    }

    public LineImpl(Point startPoint, Point endPoint, Color color, float width, DashStyle dashStyle) : this(startPoint, endPoint, color, width, dashStyle, SelectMode.Create)
    {
    }

    internal void SelectReactIfPointOnEnds(Point location)
    {
        SelectEnd = _rectangles.FirstOrDefault(rect => rect.Contains(location), Rectangle.Empty);
    }

    internal void SetEditPoint(Point location)
    {
        Rectangle newRect = new Rectangle(location.X - 2, location.Y - 2, 4, 4);

        if (SelectEnd.Contains(EndPoint))
        {
            EndPoint = location;
            _rectangles[1] = newRect;
        }
        else
        {
            StartPoint = location;
            _rectangles[0] = newRect;
        }

        SelectEnd = newRect;
    }

    public override string ToString()
    {
        return $"{{ ({StartPoint.X}, {StartPoint.Y}) ({EndPoint.X}, {EndPoint.Y}) {Color.ToArgb()} {Width} {Enum.GetName(DashStyle)}}}";
    }
}

public enum SelectMode
{
    None,
    Edit,
    Create
}