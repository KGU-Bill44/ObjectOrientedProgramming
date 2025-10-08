using System.Drawing.Drawing2D;
using LaboratoryWorkTwo.DrawObject;
using LaboratoryWorkTwo.Serialization;
using static LaboratoryWorkTwo.DrawObject.ShapeGallery;

namespace LaboratoryWorkTwo;

public partial class MainWindow : Form
{
    private LinkedList<DrawnObject> _drawnObjects;
    private DrawnObject _creatingObject;
    private Pen BlackPan = new Pen(Color.Black, 1);
    private DrawingToolMode _drawToolMode;

    public MainWindow()
    {
        InitializeComponent();
        _drawnObjects = new LinkedList<DrawnObject>();
        _canvasOwner.CreateGraphics();

        SetupCustomComboBox(_thicknessSelector, [1], DrawThicknessSelectorItem);
        SetupCustomComboBox(_colorSelector, [Color.Black], DrawColorSelectorItem);
        SetupCustomComboBox(_styleSelector, Enum.GetValues(typeof(DashStyle)).Cast<object>().ToArray(),
            DrawLineStyleSelectorItem);
        SetupCustomComboBox(_shapeSelector, (DrawShape[])[DrawEllipse, DrawLine, DrawRectangle],
            DrawShapeSelectorItem);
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
        e.Graphics.DrawRectangle(BlackPan, PointUtils.Clip(e.Bounds, 1));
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
        e.Graphics.DrawRectangle(BlackPan, PointUtils.Clip(e.Bounds, 1));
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
        e.Graphics.DrawRectangle(BlackPan, PointUtils.Clip(e.Bounds, 1));
        PointUtils.CalculateCenterRectangle(e.Bounds, new Size(12, 12), out Rectangle prototype);
        prototype.Offset(new Point(0, e.Bounds.Y));
        (_shapeSelector.Items[e.Index] as DrawShape).Invoke(e.Graphics, prototype.Location,
            Point.Add(prototype.Location, prototype.Size), BlackPan);
    }

    private void RedrawCanvas(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        foreach (DrawnObject item in _drawnObjects)
        {
            item.OnDraw(e.Graphics, e.ClipRectangle);
        }

        _creatingObject?.OnDraw(e.Graphics, e.ClipRectangle);
    }

    private void HandleCanvasMouseUp(object sender, MouseEventArgs e)
    {
        if (_drawToolMode == DrawingToolMode.Eraser ||
            e.Button != MouseButtons.Left ||
            _creatingObject == null) return;
        _drawnObjects.AddLast(_creatingObject);
        _creatingObject = null;
    }

    private void HandleCanvasMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            switch (_drawToolMode)
            {
                case DrawingToolMode.Shape:
                    _creatingObject = new ShapeDrawnObject(e.Location, e.Location,
                        (int)_thicknessSelector.SelectedItem,
                        (Color)_colorSelector.SelectedItem,
                        (DashStyle)_styleSelector.SelectedItem, (DrawShape)_shapeSelector.SelectedItem);
                    break;
                case DrawingToolMode.Eraser:
                    RemoveImageByLocation(e.Location);
                    break;
                case DrawingToolMode.FreeDrawing:
                    _creatingObject = new FreeDrawnObject(e.Location,
                        (int)_thicknessSelector.SelectedItem,
                        (Color)_colorSelector.SelectedItem,
                        (DashStyle)_styleSelector.SelectedItem);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _canvasOwner.Invalidate();
        }
    }

    private void HandleCanvasMouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            if (_drawToolMode == DrawingToolMode.Eraser)
            {
                RemoveImageByLocation(e.Location);
            }
            else
            {
                switch (_creatingObject)
                {
                    case ShapeDrawnObject creatingObject:
                        creatingObject.EndPoint = e.Location;
                        break;
                    case FreeDrawnObject creatingObject:
                        creatingObject.AddPoint(e.Location);
                        break;
                }
            }

            _canvasOwner.Invalidate();
        }
    }
    private void CanvasKeyDown(object sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyData == (Keys.Control | Keys.Z))
        {
            UndoLastShape();
        }
    }

    private void SaveToFile(object sender, EventArgs e)
    {
        if (saveFolderDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                SerializationHelper.Serialize(saveFolderDialog.FileName, _drawnObjects);
            }
            catch (Exception)
            {
                MessageBox.Show("Произошла ошибка при записи файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void LoadFromFile(object sender, EventArgs e)
    {
        if (openFolderDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _drawnObjects = SerializationHelper.Deserialize(openFolderDialog.FileName);
                _canvasOwner.Invalidate();
            }
            catch (Exception)
            {
                MessageBox.Show("Произошла ошибка при чтении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void HandleColorSelectorClick(object sender, EventArgs e)
    {
        if (colorDialog.ShowDialog() == DialogResult.OK)
        {
            int indexOfSelectColor = _colorSelector.Items.IndexOf(colorDialog.Color);
            if (indexOfSelectColor == -1)
            {
                indexOfSelectColor = _colorSelector.Items.Add(colorDialog.Color);
            }
            _colorSelector.SelectedIndex = indexOfSelectColor;
        }
    }

    private void HandleThicknessSelectorKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            if (int.TryParse(_thicknessSelector.Text, out int someInt))
            {
                someInt = Math.Clamp(someInt, 1, 15);
                int indexOfValue = _thicknessSelector.Items.IndexOf(someInt);
                _thicknessSelector.SelectedIndex =
                    indexOfValue != -1 ? indexOfValue : _thicknessSelector.Items.Add(someInt);
            }
        }
    }

    private void UndoLastShape()
    {
        if (_drawnObjects.Any())
        {
            _drawnObjects.RemoveLast();
            _canvasOwner.Invalidate();
        }
    }

    private void OnChangeMode(object sender, EventArgs e)
    {
        ToolStripItem item = sender as ToolStripItem;
        _drawToolMode = (DrawingToolMode)Enum.Parse(typeof(DrawingToolMode), (string)(item).Tag);

        pointerDrawer.BackColor = SystemColors.Window;
        eraser.BackColor = SystemColors.Window;
        _shapeSelector.BackColor = SystemColors.Window;

        switch (_drawToolMode)
        {
            case DrawingToolMode.FreeDrawing:
                pointerDrawer.BackColor = SystemColors.ActiveCaption;
                break;
            case DrawingToolMode.Eraser:
                eraser.BackColor = SystemColors.ActiveCaption;
                break;
            case DrawingToolMode.Shape:
                _shapeSelector.BackColor = SystemColors.ActiveCaption;
                break;
        }
    }

    private void RemoveImageByLocation(Point point)
    {
        DrawnObject @do = _drawnObjects.FirstOrDefault(@do => @do.Includes(point), null);
        _drawnObjects.Remove(@do);
    }

    private void CanvasClick(object sender, EventArgs e)
    {
        (sender as PictureBox).Focus();
    }

    private void ClearCanvasClick(object sender, EventArgs e)
    {
        _drawnObjects.Clear();
        _canvasOwner.Invalidate();
    }
}