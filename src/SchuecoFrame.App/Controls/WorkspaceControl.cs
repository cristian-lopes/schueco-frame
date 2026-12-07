using System.ComponentModel;
using System.Drawing.Drawing2D;
using SchuecoFrame.App.Interaction;
using SchuecoFrame.App.Rendering;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Controls;

/// <summary>
/// The drawing area. A custom-painted control (GDI+) that renders the editor's document and
/// translates mouse input into editor operations. It holds no document state of its own: it
/// observes the models and repaints when they change.
/// </summary>
public sealed class WorkspaceControl : Control
{
    /// <summary>Hit-test tolerance in screen pixels (constant regardless of zoom).</summary>
    private const double HitTolerancePixels = 3;

    private readonly ShapeRenderer _shapeRenderer = new();
    private readonly GridRenderer _gridRenderer = new();
    private DrawingEditor? _editor;
    private double _gridSize = 20;
    private bool _showGrid = true;

    private IWorkspaceGesture? _gesture;
    private Point _gestureStartScreen;
    private bool _gestureDragging;
    private Shape? _hovered;

    public WorkspaceControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = Color.White;
        AccessibleName = "Workspace";
        AccessibleRole = AccessibleRole.Client;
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
            CancelGesture();
            if (_editor is not null) Unsubscribe(_editor);
            _editor = value;
            _hovered = null;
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

    private double HitTolerance => Viewport.ScreenToWorldLength(HitTolerancePixels);

    // ---- Painting -----------------------------------------------------------------------------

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
            _shapeRenderer.Draw(g, shape, Viewport, VisualStateOf(shape), Font);

        _gesture?.Paint(g, Viewport);
    }

    private ShapeVisualState VisualStateOf(Shape shape) =>
        _editor!.Selection.IsSelected(shape) ? ShapeVisualState.Selected
        : ReferenceEquals(shape, _hovered) && _gesture is null ? ShapeVisualState.Hovered
        : ShapeVisualState.Normal;

    // ---- Mouse --------------------------------------------------------------------------------

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        base.OnMouseDown(e);
        if (_editor is null || e.Button != MouseButtons.Left || _gesture is not null) return;

        var ctrl = (ModifierKeys & Keys.Control) != 0;
        _gesture = SelectTool.MouseDown(_editor, ToWorld(e.Location), HitTolerance, ctrl);
        _gestureStartScreen = e.Location;
        _gestureDragging = false;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var world = ToWorld(e.Location);
        WorldMouseMove?.Invoke(this, new WorldPointEventArgs(world));

        if (_gesture is not null)
        {
            if (!_gestureDragging && IsBeyondDragThreshold(e.Location)) _gestureDragging = true;
            if (_gestureDragging)
            {
                _gesture.Drag(world);
                Invalidate();
            }
            return;
        }

        SetHovered(_editor?.Document.HitTest(world, HitTolerance));
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_gesture is null || e.Button != MouseButtons.Left) return;

        var gesture = _gesture;
        _gesture = null; // cleared first: Complete may raise events that repaint the control
        gesture.Complete(ToWorld(e.Location), _gestureDragging);
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetHovered(null);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        // Capture is lost when another window steals the mouse (Alt+Tab, a dialog...).
        if (!Capture) CancelGesture();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape && _gesture is not null)
        {
            CancelGesture();
            e.Handled = true;
        }
    }

    private void CancelGesture()
    {
        if (_gesture is null) return;
        var gesture = _gesture;
        _gesture = null;
        gesture.Cancel();
        Invalidate();
    }

    private bool IsBeyondDragThreshold(Point location)
    {
        var drag = SystemInformation.DragSize;
        return Math.Abs(location.X - _gestureStartScreen.X) > drag.Width / 2
            || Math.Abs(location.Y - _gestureStartScreen.Y) > drag.Height / 2;
    }

    private void SetHovered(Shape? shape)
    {
        if (ReferenceEquals(_hovered, shape)) return;
        _hovered = shape;
        Invalidate();
    }

    private Point2D ToWorld(Point screen) => Viewport.ScreenToWorld(new Point2D(screen.X, screen.Y));

    // ---- Model observation --------------------------------------------------------------------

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
        editor.Document.ShapesChanged += OnShapesChanged;
        editor.Document.ShapePropertyChanged += OnModelChanged;
        editor.Selection.SelectionChanged += OnModelChanged;
    }

    private void Unsubscribe(DrawingEditor editor)
    {
        editor.Document.ShapesChanged -= OnShapesChanged;
        editor.Document.ShapePropertyChanged -= OnModelChanged;
        editor.Selection.SelectionChanged -= OnModelChanged;
    }

    private void OnShapesChanged(object? sender, Core.Document.ShapeCollectionChangedEventArgs e)
    {
        if (ReferenceEquals(e.Shape, _hovered)) _hovered = null;
        Invalidate();
    }

    private void OnModelChanged(object? sender, EventArgs e) => Invalidate();
}

public sealed class WorldPointEventArgs(Point2D point) : EventArgs
{
    public Point2D Point { get; } = point;
}
