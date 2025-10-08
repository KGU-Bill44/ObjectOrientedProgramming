namespace LaboratoryWorkTwo;

partial class MainWindow
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
        _mainTable = new TableLayoutPanel();
        _controlsPanel = new ToolStrip();
        _loadButton = new ToolStripButton();
        _saveButton = new ToolStripButton();
        _toolStripSeparator1 = new ToolStripSeparator();
        _styleSelector = new ToolStripComboBox();
        toolStripSeparator3 = new ToolStripSeparator();
        _colorSelector = new ToolStripComboBox();
        _colorInput = new ToolStripButton();
        toolStripSeparator2 = new ToolStripSeparator();
        _thicknessSelector = new ToolStripComboBox();
        toolStripSeparator1 = new ToolStripSeparator();
        _shapeSelector = new ToolStripComboBox();
        toolStripSeparator4 = new ToolStripSeparator();
        pointerDrawer = new ToolStripButton();
        eraser = new ToolStripButton();
        toolStripSeparator5 = new ToolStripSeparator();
        _clearCanvas = new ToolStripButton();
        _canvasOwner = new PictureBox();
        openFolderDialog = new OpenFileDialog();
        saveFolderDialog = new SaveFileDialog();
        colorDialog = new ColorDialog();
        _mainTable.SuspendLayout();
        _controlsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_canvasOwner).BeginInit();
        SuspendLayout();
        // 
        // _mainTable
        // 
        _mainTable.ColumnCount = 1;
        _mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _mainTable.Controls.Add(_controlsPanel, 0, 0);
        _mainTable.Controls.Add(_canvasOwner, 0, 1);
        _mainTable.Dock = DockStyle.Fill;
        _mainTable.Location = new Point(0, 0);
        _mainTable.Margin = new Padding(0);
        _mainTable.Name = "_mainTable";
        _mainTable.RowCount = 2;
        _mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 4F));
        _mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 96F));
        _mainTable.Size = new Size(1143, 1062);
        _mainTable.TabIndex = 0;
        // 
        // _controlsPanel
        // 
        _controlsPanel.Dock = DockStyle.Fill;
        _controlsPanel.ImageScalingSize = new Size(24, 24);
        _controlsPanel.Items.AddRange(new ToolStripItem[] { _loadButton, _saveButton, _toolStripSeparator1, _styleSelector, toolStripSeparator3, _colorSelector, _colorInput, toolStripSeparator2, _thicknessSelector, toolStripSeparator1, _shapeSelector, toolStripSeparator4, pointerDrawer, eraser, toolStripSeparator5, _clearCanvas });
        _controlsPanel.Location = new Point(0, 0);
        _controlsPanel.Name = "_controlsPanel";
        _controlsPanel.Padding = new Padding(0, 0, 3, 0);
        _controlsPanel.Size = new Size(1143, 42);
        _controlsPanel.TabIndex = 0;
        _controlsPanel.Text = "controlsPanel";
        // 
        // _loadButton
        // 
        _loadButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        _loadButton.Name = "_loadButton";
        _loadButton.Size = new Size(96, 37);
        _loadButton.Text = "Загрузить";
        _loadButton.Click += LoadFromFile;
        // 
        // _saveButton
        // 
        _saveButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        _saveButton.Name = "_saveButton";
        _saveButton.Size = new Size(102, 37);
        _saveButton.Text = "Сохранить";
        _saveButton.Click += SaveToFile;
        // 
        // _toolStripSeparator1
        // 
        _toolStripSeparator1.Name = "_toolStripSeparator1";
        _toolStripSeparator1.Size = new Size(6, 42);
        // 
        // _styleSelector
        // 
        _styleSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _styleSelector.Name = "_styleSelector";
        _styleSelector.Size = new Size(105, 42);
        // 
        // toolStripSeparator3
        // 
        toolStripSeparator3.Name = "toolStripSeparator3";
        toolStripSeparator3.Size = new Size(6, 42);
        // 
        // _colorSelector
        // 
        _colorSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _colorSelector.Name = "_colorSelector";
        _colorSelector.Size = new Size(105, 42);
        // 
        // _colorInput
        // 
        _colorInput.DisplayStyle = ToolStripItemDisplayStyle.Image;
        _colorInput.Image = (Image)resources.GetObject("_colorInput.Image");
        _colorInput.ImageTransparentColor = Color.Magenta;
        _colorInput.Name = "_colorInput";
        _colorInput.Size = new Size(34, 37);
        _colorInput.Text = "Выбрать цвет";
        _colorInput.ToolTipText = "Выбрать цвет";
        _colorInput.Click += HandleColorSelectorClick;
        // 
        // toolStripSeparator2
        // 
        toolStripSeparator2.Name = "toolStripSeparator2";
        toolStripSeparator2.Size = new Size(6, 42);
        // 
        // _thicknessSelector
        // 
        _thicknessSelector.Name = "_thicknessSelector";
        _thicknessSelector.Size = new Size(105, 42);
        _thicknessSelector.Tag = "";
        _thicknessSelector.KeyDown += HandleThicknessSelectorKeyDown;
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(6, 42);
        // 
        // _shapeSelector
        // 
        _shapeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _shapeSelector.Name = "_shapeSelector";
        _shapeSelector.Size = new Size(105, 42);
        _shapeSelector.Tag = "Shape";
        _shapeSelector.Click += OnChangeMode;
        // 
        // toolStripSeparator4
        // 
        toolStripSeparator4.Name = "toolStripSeparator4";
        toolStripSeparator4.Size = new Size(6, 42);
        // 
        // pointerDrawer
        // 
        pointerDrawer.DisplayStyle = ToolStripItemDisplayStyle.Image;
        pointerDrawer.Image = (Image)resources.GetObject("pointerDrawer.Image");
        pointerDrawer.ImageTransparentColor = Color.Magenta;
        pointerDrawer.Name = "pointerDrawer";
        pointerDrawer.Size = new Size(34, 37);
        pointerDrawer.Tag = "FreeDrawing";
        pointerDrawer.Text = "Режим ручки";
        pointerDrawer.Click += OnChangeMode;
        // 
        // eraser
        // 
        eraser.DisplayStyle = ToolStripItemDisplayStyle.Image;
        eraser.Image = (Image)resources.GetObject("eraser.Image");
        eraser.ImageTransparentColor = Color.Magenta;
        eraser.Name = "eraser";
        eraser.Size = new Size(34, 37);
        eraser.Tag = "Eraser";
        eraser.Text = "Ластик";
        eraser.Click += OnChangeMode;
        // 
        // toolStripSeparator5
        // 
        toolStripSeparator5.Name = "toolStripSeparator5";
        toolStripSeparator5.Size = new Size(6, 42);
        // 
        // _clearCanvas
        // 
        _clearCanvas.DisplayStyle = ToolStripItemDisplayStyle.Text;
        _clearCanvas.Image = (Image)resources.GetObject("_clearCanvas.Image");
        _clearCanvas.ImageTransparentColor = Color.Magenta;
        _clearCanvas.Name = "_clearCanvas";
        _clearCanvas.Size = new Size(139, 37);
        _clearCanvas.Text = "Очистить холст";
        _clearCanvas.ToolTipText = "Очистить холст";
        _clearCanvas.Click += ClearCanvasClick;
        // 
        // _canvasOwner
        // 
        _canvasOwner.BackColor = SystemColors.Control;
        _canvasOwner.Dock = DockStyle.Fill;
        _canvasOwner.Location = new Point(0, 42);
        _canvasOwner.Margin = new Padding(0);
        _canvasOwner.Name = "_canvasOwner";
        _canvasOwner.Size = new Size(1143, 1020);
        _canvasOwner.TabIndex = 1;
        _canvasOwner.TabStop = false;
        _canvasOwner.Click += CanvasClick;
        _canvasOwner.Paint += RedrawCanvas;
        _canvasOwner.MouseDown += HandleCanvasMouseDown;
        _canvasOwner.MouseMove += HandleCanvasMouseMove;
        _canvasOwner.MouseUp += HandleCanvasMouseUp;
        _canvasOwner.PreviewKeyDown += CanvasKeyDown;
        // 
        // openFolderDialog
        // 
        openFolderDialog.FileName = "openFileDialog";
        openFolderDialog.Filter = "| *.xml";
        openFolderDialog.ShowHiddenFiles = true;
        // 
        // saveFolderDialog
        // 
        saveFolderDialog.Filter = "| *.xml";
        saveFolderDialog.ShowHiddenFiles = true;
        // 
        // MainWindow
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.InactiveCaption;
        ClientSize = new Size(1143, 1062);
        Controls.Add(_mainTable);
        Margin = new Padding(4, 5, 4, 5);
        MinimumSize = new Size(696, 594);
        Name = "MainWindow";
        Text = "Рисунки";
        _mainTable.ResumeLayout(false);
        _mainTable.PerformLayout();
        _controlsPanel.ResumeLayout(false);
        _controlsPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_canvasOwner).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel _mainTable;
    private PictureBox _canvasOwner;
    private ToolStrip _controlsPanel;
    private ToolStripButton _loadButton;
    private ToolStripButton _saveButton;
    private ToolStripSeparator _toolStripSeparator1;
    private ToolStripComboBox _styleSelector;
    private ToolStripSeparator toolStripSeparator3;
    private ToolStripComboBox _colorSelector;
    private ToolStripSeparator toolStripSeparator2;
    private ToolStripComboBox _thicknessSelector;
    private OpenFileDialog openFolderDialog;
    private SaveFileDialog saveFolderDialog;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripComboBox _shapeSelector;
    private ToolStripButton _colorInput;
    private ColorDialog colorDialog;
    private ToolStripSeparator toolStripSeparator4;
    private ToolStripButton pointerDrawer;
    private ToolStripButton eraser;
    private ToolStripSeparator toolStripSeparator5;
    private ToolStripButton _clearCanvas;
}