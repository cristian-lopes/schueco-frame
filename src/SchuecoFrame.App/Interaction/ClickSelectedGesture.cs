using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// Mouse-down on a shape that is already part of a multi-selection. The decision is deferred to
/// mouse-up: a plain click narrows the selection to that shape (standard editor behavior), while a
/// drag will move the whole selection (step 6).
/// </summary>
internal sealed class ClickSelectedGesture(DrawingEditor editor, Shape shape) : IWorkspaceGesture
{
    public void Drag(Point2D world)
    {
    }

    public void Complete(Point2D world, bool dragged)
    {
        if (!dragged) editor.Selection.Select(shape);
    }

    public void Cancel()
    {
    }
}
