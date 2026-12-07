using System.ComponentModel;
using System.Drawing.Drawing2D;
using SchuecoFrame.App.Rendering;
using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.App.Controls;

/// <summary>
/// The drawing area. A custom-painted control (GDI+) that renders the editor's document and
/// translates mouse input into editor operations. It holds no document state of its own: it
/// observes the models and repaints when they change.
/// </summary>
public sealed class WorkspaceControl : Control
{
    private readonly ShapeRenderer _shapeRenderer = new();
    private readonly GridRenderer _gridRenderer = new();
    private DrawingEditor? _editor;
    private double _gridSize = 20;
    private bool _showGrid = true;

    public WorkspaceControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = Color.White;
        Viewport.Changed += (_, _) => Invalidate();
    }

    /// <summary>Raised when the mouse moves over the workspace, with the position in world coordinates.</summary>
    public event EventHandler<WorldPointEventArgs>? WorldMouseMove;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DrawingEditor? Editor
    {
        get => _editor;
        set
        {
            if (ReferenceEquals(_editor, value)) return;
            if (_editor is not null) Unsubscribe(_editor);
            _editor = value;
            if (_editor is not null) Subscribe(_editor);
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Viewport Viewport { get; } = new();

    /// <summary>Grid cell size in world units.</summary>
    [Category("Workspace")]
    [DefaultValue(20.0)]
    public double GridSize
    {
        get => _gridSize;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1.0);
            _gridSize = value;
            Invalidate();
        }
    }

    [Category("Workspace")]
    [DefaultValue(true)]
    public bool ShowGrid
    {
        get => _showGrid;
        set
        {
            _showGrid = value;
            Invalidate();
        }
    }

    /// <summary>World coordinates of the center of the visible area (where new objects are created).</summary>
    [Browsable(false)]
    public Point2D VisibleCenter => Viewport.ScreenToWorld(new Point2D(ClientSize.Width / 2.0, ClientSize.Height / 2.0));

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;

        if (_showGrid) _gridRenderer.Draw(g, Viewport, ClientSize, _gridSize);
        if (_editor is null) return;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // List order is Z-order: first drawn is at the bottom.
        foreach (var shape in _editor.Document.Shapes)
            _shapeRenderer.Draw(g, shape, Viewport, _editor.Selection.IsSelected(shape), Font);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        WorldMouseMove?.Invoke(this, new WorldPointEventArgs(Viewport.ScreenToWorld(new Point2D(e.X, e.Y))));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Editor = null;
            _shapeRenderer.Dispose();
            _gridRenderer.Dispose();
        }
        base.Dispose(disposing);
    }

    private void Subscribe(DrawingEditor editor)
    {
        editor.Document.ShapesChanged += OnModelChanged;
        editor.Document.ShapePropertyChanged += OnModelChanged;
        editor.Selection.SelectionChanged += OnModelChanged;
    }

    private void Unsubscribe(DrawingEditor editor)
    {
        editor.Document.ShapesChanged -= OnModelChanged;
        editor.Document.ShapePropertyChanged -= OnModelChanged;
        editor.Selection.SelectionChanged -= OnModelChanged;
    }

    private void OnModelChanged(object? sender, EventArgs e) => Invalidate();
}

public sealed class WorldPointEventArgs(Point2D point) : EventArgs
{
    public Point2D Point { get; } = point;
}
