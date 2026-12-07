using SchuecoFrame.Core.Commands;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// Drags the whole selection. Shapes move live while dragging (immediate feedback) and a single
/// <see cref="MoveShapesCommand"/> is recorded on mouse-up, so one drag = one undo step.
/// </summary>
internal sealed class MoveGesture : IWorkspaceGesture
{
    private readonly DrawingEditor _editor;
    private readonly Point2D _start;
    private readonly Shape? _narrowToOnClick;
    private readonly List<(Shape Shape, Point2D Position)> _origins;

    /// <param name="narrowToOnClick">
    /// When the gesture started on a shape that was already part of a multi-selection, a simple click
    /// (no drag) narrows the selection to that shape. Deciding on mouse-up is what allows dragging a
    /// multi-selection by any of its shapes.
    /// </param>
    public MoveGesture(DrawingEditor editor, Point2D start, Shape? narrowToOnClick)
    {
        _editor = editor;
        _start = start;
        _narrowToOnClick = narrowToOnClick;
        _origins = editor.Selection.SelectedShapes.Select(s => (s, s.Position)).ToList();
    }

    public void Drag(Point2D world)
    {
        var delta = world - _start;
        foreach (var (shape, origin) in _origins) shape.Position = origin + delta;
    }

    public void Complete(Point2D world, bool dragged)
    {
        if (!dragged)
        {
            if (_narrowToOnClick is not null) _editor.Selection.Select(_narrowToOnClick);
            return;
        }

        Drag(world);
        var moves = _origins
            .Where(o => o.Shape.Position != o.Position)
            .Select(o => new ShapeMove(o.Shape, o.Position, o.Shape.Position))
            .ToList();

        // The shapes already are at their final position; Execute is idempotent and just records the step.
        if (moves.Count > 0) _editor.Execute(new MoveShapesCommand(moves));
    }

    public void Cancel()
    {
        foreach (var (shape, origin) in _origins) shape.Position = origin;
    }
}
