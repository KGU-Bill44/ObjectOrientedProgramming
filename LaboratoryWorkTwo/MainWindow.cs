using System.Drawing.Drawing2D;
using System.Text;

namespace LaboratoryWorkTwo;

public partial class MainWindow : Form
{
    private List<LineImpl> _lines;
    private LineImpl _selectLine;
    private Pen BlackPan = new Pen(Color.Black, 1);

    public MainWindow()
    {
        InitializeComponent();
        _lines = new List<LineImpl>();
        _canvasOwner.CreateGraphics();

        SetupCustomComboBox(_thicknessSelector, [1], DrawThicknessSelectorItem);
        SetupCustomComboBox(_colorSelector, [Color.Black], DrawColorSelectorItem);
        SetupCustomComboBox(_styleSelector, Enum.GetValues(typeof(DashStyle)).Cast<object>().ToArray(), DrawLineStyleSelectorItem);
    }

    private void SetupCustomComboBox(ToolStripComboBox toolStrip, object[] items, DrawItemEventHandler handler)
    {
        toolStrip.Items.AddRange(items);
        toolStrip.ComboBox.DrawMode = DrawMode.OwnerDrawFixed;
        toolStrip.ComboBox.DrawItem += handler;
        toolStrip.ComboBox.SelectedIndex = 0;
    }

    private void DrawThicknessSelectorItem(object sender, DrawItemEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            e.Graphics.DrawRectangle(BlackPan, e.Bounds);
            DrawCenteredLinePreview(e.Graphics, e.Bounds, (int)comboBox.Items[e.Index]);
        }
    }

    private void DrawCenteredLinePreview(Graphics graphics, Rectangle bounds, int size)
    {
        PointUtils.CalculateHorizontalCenterLinePoints(bounds, out Point start, out Point end);
        Pen pen = new Pen(Color.Black, size);
        graphics.DrawLine(pen, start, end);
    }

    private void DrawLineCenter(Graphics graphics, Rectangle bounds, DashStyle style)
    {
        PointUtils.CalculateHorizontalCenterLinePoints(bounds, out Point start, out Point end);
        Pen pen = new Pen(Color.Black, 1) { DashStyle = style };
        graphics.DrawLine(pen, start, end);
    }

    private void DrawColorSelectorItem(object sender, DrawItemEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            Color color = (Color)comboBox.Items[e.Index];
            Brush brush = new SolidBrush(color);
            e.Graphics.FillRectangle(brush, e.Bounds);
        }
    }

    private void DrawLineStyleSelectorItem(object sender, DrawItemEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            e.Graphics.DrawRectangle(BlackPan, e.Bounds);
            DrawLineCenter(e.Graphics, e.Bounds, (DashStyle)comboBox.Items[e.Index]);
        }
    }

    private void RedrawCanvas(object sender, PaintEventArgs e)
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

    private void HandleCanvasMouseUp(object sender, MouseEventArgs e)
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

    private void HandleCanvasMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        LineImpl impl = _lines.Find(l => PointUtils.IsPointNearLine(e.Location, l.StartPoint, l.EndPoint));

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

            if (_colorSelector.SelectedItem != null
                && _thicknessSelector.SelectedItem != null
                && _styleSelector.SelectedItem != null)
            {
                _selectLine = new LineImpl(
                    e.Location, e.Location,
                    (Color)_colorSelector.SelectedItem,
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

    private void HandleCanvasMouseMove(object sender, MouseEventArgs e)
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

    private void SaveLinesToFile(object sender, EventArgs e)
    {
        if (saveFolderDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using (StreamWriter stream = new StreamWriter(saveFolderDialog.OpenFile(), Encoding.Default))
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

    private void LoadLinesFromFile(object sender, EventArgs e)
    {
        List<LineImpl> backupLines = new List<LineImpl>(_lines);
        if (openFolderDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using (StreamReader stream = new StreamReader(openFolderDialog.OpenFile(), Encoding.Default))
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

    private void ClearCanvas(object sender, EventArgs e)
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