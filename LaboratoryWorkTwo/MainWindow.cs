using System.Drawing.Drawing2D;

namespace LaboratoryWorkTwo;

public partial class MainWindow : Form
{
    private List<DrawnObject> _drawnObjects;
    private LayoutDrawnObject _creatingObject;
    private Pen BlackPan = new Pen(Color.Black, 1);
    private delegate void DrawShape(Graphics graphics, Rectangle bounds, Pen pen);

    public MainWindow()
    {
        InitializeComponent();
        _drawnObjects = new List<DrawnObject>();
        _canvasOwner.CreateGraphics();

        SetupCustomComboBox(_thicknessSelector, [1], DrawThicknessSelectorItem);
        SetupCustomComboBox(_colorSelector, [Color.Black], DrawColorSelectorItem);
        SetupCustomComboBox(_styleSelector, Enum.GetValues(typeof(DashStyle)).Cast<object>().ToArray(), DrawLineStyleSelectorItem);
        SetupCustomComboBox(_shapeSelector, [ShapeGallery.DrawElipse, ShapeGallery.DrawLine, ShapeGallery.DrawRectangle, ShapeGallery.DrawPoint], DrawShapeSelectorItem);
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
        if (sender is not ComboBox comboBox) return;
        e.Graphics.DrawRectangle(BlackPan, e.Bounds);
        DrawCenteredLinePreview(e.Graphics, e.Bounds, (int)comboBox.Items[e.Index]);
    }

    private void DrawCenteredLinePreview(Graphics graphics, Rectangle bounds, int size)
    {
        PointUtils.CalculateHorizontalCenterLinePoints(bounds, out Point start, out Point end);
        Pen pen = new Pen(Color.Black, size);
        graphics.DrawLine(pen, start, end);
    }

    private void DrawColorSelectorItem(object sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox comboBox) return;
        Color color = (Color)comboBox.Items[e.Index];
        Brush brush = new SolidBrush(color);
        e.Graphics.FillRectangle(brush, e.Bounds);
    }

    private void DrawLineStyleSelectorItem(object sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox comboBox) return;
        e.Graphics.DrawRectangle(BlackPan, e.Bounds);
        DrawLineCenter(e.Graphics, e.Bounds, (DashStyle)comboBox.Items[e.Index]);
    }

    private void DrawLineCenter(Graphics graphics, Rectangle bounds, DashStyle style)
    {
        PointUtils.CalculateHorizontalCenterLinePoints(bounds, out Point start, out Point end);
        Pen pen = new Pen(Color.Black, 1) { DashStyle = style };
        graphics.DrawLine(pen, start, end);
    }

    private void DrawShapeSelectorItem(object sender, DrawItemEventArgs e)
    {
        (_shapeSelector.Items[e.Index] as DrawShape).Invoke(e.Graphics, e.Bounds, BlackPan);
    }

    private void RedrawCanvas(object sender, PaintEventArgs e)
    {
        //e.Graphics.Clear(Color.White);
        //_drawnObjects.ForEach(obj => obj.OnDraw(e.Graphics, e.ClipRectangle));
        //_creatingObject?.OnDraw(e.Graphics, e.ClipRectangle);
    }

    private void HandleCanvasMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _drawnObjects.Add(_creatingObject.Create());
            _creatingObject = null;
        }
    }

    private void HandleCanvasMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _creatingObject = new LayoutDrawnObject(e.Location, e.Location,
                (int)_thicknessSelector.SelectedItem,
                (Color)_colorSelector.SelectedItem,
                (DashStyle)_styleSelector.SelectedItem);
        }
    }

    private void HandleCanvasMouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _creatingObject.EndPoint = e.Location;
            _canvasOwner.Invalidate();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
    }

    private void SaveLinesToFile(object sender, EventArgs e)
    {

    }

    private void LoadLinesFromFile(object sender, EventArgs e)
    {

    }

    private void HandleColorSelectorClick(object sender, EventArgs e)
    {
        if (colorDialog.ShowDialog() == DialogResult.OK)
        {
            int addedColorIndex = _colorSelector.Items.Add(colorDialog.Color);
            _colorSelector.SelectedIndex = addedColorIndex;
            ActiveControl = null;
        }
    }

    private void HandleThicknessSelectorKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            if (int.TryParse(_thicknessSelector.Text, out int someInt))
            {
                _thicknessSelector.SelectedIndex = _thicknessSelector.Items.Add(someInt);
                ActiveControl = null;
            }
        }
    }
}