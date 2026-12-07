using System.ComponentModel;
using System.Drawing.Drawing2D;
using SchuecoFrame.App.Interaction;
using SchuecoFrame.App.Rendering;
using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Controls;

/// <summary>
/// The drawing area. A custom-painted control (GDI+) that renders the editor's document and
/// translates mouse input into editor operations through gestures. It holds no document state of
/// its own: it observes the models and repaints when they change.
/// </summary>
public sealed class WorkspaceControl : Control
{
    /// <summary>Hit-test tolerance for shapes, in screen pixels (constant regardless of zoom).</summary>
    private const double HitTolerancePixels = 3;

    /// <summary>Grab radius around a handle center, in screen pixels (a bit larger than the drawn square).</summary>
    private const double HandleGrabPixels = HandleRenderer.Size / 2 + 2;

    private readonly ShapeRenderer _shapeRenderer = new();
    private readonly HandleRenderer _handleRenderer = new();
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

    /// <summary>Resize handles are only offered for a single selected shape.</summary>
    private Shape? HandleOwner => _editor?.Selection.Count == 1 ? _editor.Selection.Primary : null;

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

        if (HandleOwner is { } owner && _gesture is not MoveGesture)
            _handleRenderer.Draw(g, owner, Viewport);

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
        _gesture = SelectTool.MouseDown(_editor, ToWorld(e.Location), HitTolerance, ctrl, HitTestHandle(e.Location));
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

        UpdateHoverAndCursor(e.Location, world);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_gesture is null || e.Button != MouseButtons.Left) return;

        var gesture = _gesture;
        _gesture = null; // cleared first: Complete may raise events that repaint the control
        gesture.Complete(ToWorld(e.Location), _gestureDragging);
        UpdateHoverAndCursor(e.Location, ToWorld(e.Location));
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

    // ---- Keyboard -----------------------------------------------------------------------------

    /// <summary>Nudge distance in world units for an arrow key (with Shift: <see cref="LargeNudge"/>).</summary>
    private const double SmallNudge = 1;
    private const double LargeNudge = 10;

    /// <summary>True while a mouse gesture (move, resize, rubber band) is in progress.</summary>
    [Browsable(false)]
    public bool IsInteracting => _gesture is not null;

    /// <summary>
    /// Arrow keys are handled here (and not in OnKeyDown) because otherwise WinForms uses them for
    /// focus navigation between controls before the workspace ever sees them.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (_editor is not null && _gesture is null && NudgeOffset(keyData) is { } offset)
        {
            _editor.Nudge(offset);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode != Keys.Escape) return;

        // Escape first aborts a running gesture; pressed again, it clears the selection.
        if (_gesture is not null) CancelGesture();
        else _editor?.Selection.Clear();
        e.Handled = true;
    }

    private static Vector2D? NudgeOffset(Keys keyData)
    {
        var step = (keyData & Keys.Modifiers) == Keys.Shift ? LargeNudge : SmallNudge;
        if ((keyData & Keys.Modifiers) is not (Keys.None or Keys.Shift)) return null;

        return (keyData & Keys.KeyCode) switch
        {
            Keys.Left => new Vector2D(-step, 0),
            Keys.Right => new Vector2D(step, 0),
            Keys.Up => new Vector2D(0, -step),
            Keys.Down => new Vector2D(0, step),
            _ => null,
        };
    }

    private void CancelGesture()
    {
        if (_gesture is null) return;
        var gesture = _gesture;
        _gesture = null;
        gesture.Cancel();
        Invalidate();
    }

    private void UpdateHoverAndCursor(Point screen, Point2D world)
    {
        if (HitTestHandle(screen) is { } h)
        {
            SetHovered(null);
            Cursor = HandleRenderer.CursorFor(h.Handle);
            return;
        }

        var hit = _editor?.Document.HitTest(world, HitTolerance);
        SetHovered(hit);
        Cursor = hit is null ? Cursors.Default : Cursors.SizeAll;
    }

    private (Shape Shape, ResizeHandle Handle)? HitTestHandle(Point screen)
    {
        if (HandleOwner is not { } shape) return null;
        var pointer = new Point2D(screen.X, screen.Y);
        foreach (var handle in ResizeHandles.For(shape))
        {
            var center = Viewport.WorldToScreen(ResizeHandles.PositionOf(shape.Bounds, handle));
            if (Math.Abs(pointer.X - center.X) <= HandleGrabPixels && Math.Abs(pointer.Y - center.Y) <= HandleGrabPixels)
                return (shape, handle);
        }
        return null;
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
            _handleRenderer.Dispose();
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

    private void OnShapesChanged(object? sender, ShapeCollectionChangedEventArgs e)
    {
        // A shape removed while being dragged (e.g. undo through a shortcut) invalidates the gesture.
        CancelGesture();
        if (ReferenceEquals(e.Shape, _hovered)) _hovered = null;
        Invalidate();
    }

    private void OnModelChanged(object? sender, EventArgs e) => Invalidate();
}

public sealed class WorldPointEventArgs(Point2D point) : EventArgs
{
    public Point2D Point { get; } = point;
}
