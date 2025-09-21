using System.Drawing.Drawing2D;
using System.Text;

namespace LaboratoryWorkTwo;

public partial class MainWindow : Form
{
    private List<LineImpl> _lines;
    private LineImpl _selectLine;

    public MainWindow()
    {
        InitializeComponent();
        _lines = new List<LineImpl>();
        _canvasOwner.CreateGraphics();

        _thicknessSelector.Items.AddRange([1, -1]);
        _thicknessSelector.SelectedIndex = 0;
        _thicknessSelector.ComboBox.DrawMode = DrawMode.OwnerDrawFixed;
        _thicknessSelector.ComboBox.DrawItem += ThicknessSelectorOnDrawItem;

        colorSelector.ComboBox.DrawMode = DrawMode.OwnerDrawFixed;
        colorSelector.ComboBox.DrawItem += ColorSelectorOnDrawItem;
        colorSelector.Items.AddRange([Color.Black, Color.Magenta, Color.Sienna, Color.Aqua]);
        colorSelector.SelectedIndex = 0;

        _styleSelector.Items.AddRange(Enum.GetValues(typeof(DashStyle)).Cast<object>().ToArray());
        _styleSelector.ComboBox.DrawMode = DrawMode.OwnerDrawFixed;
        _styleSelector.ComboBox.DrawItem += StyleSelectorOnDrawItem;
        _styleSelector.SelectedIndex = 0;
    }

    private void ThicknessSelectorOnDrawItem(object sender, DrawItemEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            
            if (e.Index == comboBox.Items.Count - 1)
            {
                e.Graphics.DrawString("Другой", e.Font, Brushes.Black, e.Bounds.Width / 4, e.Bounds.Height / 4);
            }
            else
            {
                Pen penBounds = new Pen(Color.Black, 1);
                e.Graphics.DrawRectangle(penBounds, e.Bounds);
                int heightOfLine = e.Bounds.Height / 2;
                int deltaSideOfLine = e.Bounds.Width / 4;
                Pen pen = new Pen(Color.Black, (int)comboBox.Items[e.Index]);
                e.Graphics.DrawLine(pen, e.Bounds.Left + deltaSideOfLine, e.Bounds.Top + heightOfLine,
                    e.Bounds.Right - deltaSideOfLine, e.Bounds.Top + heightOfLine);
            } 
        }
    }

    private void ColorSelectorOnDrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            Color color = (Color)comboBox.Items[e.Index];
            Brush brush = new SolidBrush(color);
            e.Graphics.FillRectangle(brush, e.Bounds);
        }
    }

    private void StyleSelectorOnDrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            Pen penBounds = new Pen(Color.Black, 1);
            e.Graphics.DrawRectangle(penBounds, e.Bounds);
            int heightOfLine = e.Bounds.Height / 2;
            int deltaSideOfLine = e.Bounds.Width / 4;
            Pen pen = new Pen(Color.Black, 1);
            pen.DashStyle = (DashStyle)comboBox.Items[e.Index];

            e.Graphics.DrawLine(pen, e.Bounds.Left + deltaSideOfLine, e.Bounds.Top + heightOfLine,
                e.Bounds.Right - deltaSideOfLine, e.Bounds.Top + heightOfLine);
        }
    }

    private void CanvasOwnerPaint(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        foreach (LineImpl line in _lines)
        {
            using (Pen pen = new Pen(line.Color, line.Width))
            {
                pen.DashStyle = line.DashStyle;
                e.Graphics.DrawLine(pen, line.StartPoint, line.EndPoint);

                if (line.Mode == SelectMode.Edit)
                {
                    line.Rectangles.ForEach(r => e.Graphics.DrawEllipse(pen, r));
                }
            }
        }
    }

    private void CanvasOwnerMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }
        
        if (_selectLine != null)
        {
            if (_selectLine.Mode == SelectMode.Create)
            {
                _selectLine.Mode = SelectMode.None;
                _selectLine = null;
                _canvasOwner.Invalidate();
            }
            else if (_selectLine.Mode == SelectMode.Edit && _selectLine.SelectEnd != Rectangle.Empty)
            {
                _selectLine.Mode = SelectMode.None;
                _selectLine = null;
                _canvasOwner.Invalidate();
            }
        }
    }

    private void CanvasOwnerMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }
        
        LineImpl impl = _lines.Find(l => IsPointOnLine(e.Location, l.StartPoint, l.EndPoint));

        if (impl != null)
        {
            if (_selectLine == null)
            {
                _selectLine = impl;
                _selectLine.Mode = SelectMode.Edit;
            }
            else if (_selectLine != impl)
            {
                _selectLine.Mode = SelectMode.None;
                _selectLine = impl;
                _selectLine.Mode = SelectMode.Edit;
                _selectLine.SelectReactIfPointOnEnds(e.Location);
                _canvasOwner.Invalidate();
            }
            else
            {
                _selectLine.SelectReactIfPointOnEnds(e.Location);
                _canvasOwner.Invalidate();
            }
        }
        else
        {
            if (_selectLine != null)
            {
                _selectLine.Mode = SelectMode.None;
            }

            if (colorSelector.SelectedItem != null
                && _thicknessSelector.SelectedItem != null
                && _styleSelector.SelectedItem != null)
            {
                _selectLine = new LineImpl(
                    e.Location, e.Location,
                    (Color)colorSelector.SelectedItem,
                    (int)_thicknessSelector.SelectedItem,
                    (DashStyle)_styleSelector.SelectedItem
                );
                _lines.Add(_selectLine);
            }
            else
            {
                _selectLine = null;
            }
        }

        _canvasOwner.Invalidate();
    }

    private void CanvasOwnerMouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }
        
        if (_selectLine != null)
        {
            if (_selectLine.Mode == SelectMode.Create)
            {
                _selectLine.EndPoint = e.Location;
                _canvasOwner.Invalidate();
            }
            else if (_selectLine.Mode == SelectMode.Edit)
            {
                if (_selectLine.SelectEnd != Rectangle.Empty)
                {
                    _selectLine.SetEditPoint(e.Location);
                    _canvasOwner.Invalidate();
                }
            }
        }
    }

    private bool IsPointOnLine(Point point, Point start, Point end)
    {
        float distance = PointToLineDistance(point, start, end);
        float buffer = 5;

        return distance < buffer;
    }


    private float PointToLineDistance(Point point, Point start, Point end)
    {
        double area = Math.Abs((start.X - point.X) * (end.Y - point.Y) - (start.Y - point.Y) * (end.X - point.X));
        double lineLength = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));

        if (lineLength == 0)
        {
            return DistanceBetweenPoints(point, start);
        }

        return (float)(area / lineLength);
    }

    private float DistanceBetweenPoints(Point a, Point b)
    {
        return (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.KeyCode == Keys.Delete
            && _selectLine?.Mode == SelectMode.Edit
            && _selectLine.SelectEnd == Rectangle.Empty)
        {
            _lines.Remove(_selectLine);
            _selectLine.Mode = SelectMode.None;
            _selectLine = null;
            _canvasOwner.Invalidate();
        }
    }

    private void SaveButtonClick(object sender, EventArgs e)
    {
        SaveFileDialog folderDialog = new SaveFileDialog();
        folderDialog.ShowHiddenFiles = true;
        folderDialog.Filter = "| *.txt";
        DialogResult result = folderDialog.ShowDialog();

        if (result == DialogResult.OK)
        {
            try
            {
                using (StreamWriter stream = new StreamWriter(folderDialog.OpenFile(), Encoding.Default))
                {
                    stream.Write(string.Join('\n', _lines));
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка");
            }
        }
    }

    private void LoadButtonClick(object sender, EventArgs e)
    {
        OpenFileDialog folderDialog = new OpenFileDialog();
        folderDialog.ShowHiddenFiles = true;
        folderDialog.Filter = "| *.txt";
        DialogResult result = folderDialog.ShowDialog();

        List<LineImpl> backupLines = new List<LineImpl>(_lines);

        if (result == DialogResult.OK)
        {
            try
            {
                using (StreamReader stream = new StreamReader(folderDialog.OpenFile(), Encoding.Default))
                {
                    string[] s = stream.ReadToEnd().Split('\n',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    _lines = s.ToList().ConvertAll(LineImpl.CreateLineByFormat);
                }

                _canvasOwner.Invalidate();
            }
            catch (Exception exception)
            {
                _lines = backupLines;
                MessageBox.Show(exception.Message, "Ошибка");
            }
        }
    }

    private void ClearButtonOnClick(object? sender, EventArgs e)
    {
        _lines.Clear();
        if (_selectLine != null)
        {
            _selectLine.Mode = SelectMode.None;
            _selectLine = null;
        }

        _canvasOwner.Invalidate();
    }
}