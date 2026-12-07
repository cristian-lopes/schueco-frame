using SchuecoFrame.Core.Commands;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// Drags a resize handle of a single selected shape. Live preview while dragging, one
/// <see cref="ResizeShapeCommand"/> on mouse-up, original bounds restored on cancel.
/// </summary>
internal sealed class ResizeGesture : IWorkspaceGesture
{
    private readonly DrawingEditor _editor;
    private readonly Shape _shape;
    private readonly ResizeHandle _handle;
    private readonly Rect2D _original;
    private readonly Vector2D _grabOffset;

    public ResizeGesture(DrawingEditor editor, Shape shape, ResizeHandle handle, Point2D grabPoint)
    {
        _editor = editor;
        _shape = shape;
        _handle = handle;
        _original = shape.Bounds;
        // The user rarely grabs the exact center of the handle; keep that offset so the edge does not jump.
        _grabOffset = grabPoint - ResizeHandles.PositionOf(_original, handle);
    }

    public ResizeHandle Handle => _handle;

    public void Drag(Point2D world)
    {
        var bounds = ResizeHandles.Resize(_original, _handle, world - _grabOffset, ResizeHandles.KeepsSquare(_shape));
        _shape.SetBounds(bounds);
    }

    public void Complete(Point2D world, bool dragged)
    {
        if (!dragged) return;
        Drag(world);
        if (_shape.Bounds != _original)
            _editor.Execute(new ResizeShapeCommand(_shape, _original, _shape.Bounds));
    }

    public void Cancel() => _shape.SetBounds(_original);
}
