using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Commands;

/// <summary>
/// Interactive resize through the selection handles, expressed as a change of bounding box.
/// Works for every shape type through <see cref="Shape.SetBounds"/>.
/// </summary>
public sealed class ResizeShapeCommand(Shape shape, Rect2D oldBounds, Rect2D newBounds) : IUndoableCommand
{
    public Shape Shape { get; } = shape ?? throw new ArgumentNullException(nameof(shape));
    public Rect2D OldBounds { get; } = oldBounds;
    public Rect2D NewBounds { get; } = newBounds;

    public string Description => $"Resize {Shape.Name}";

    public void Execute() => Shape.SetBounds(NewBounds);

    public void Undo() => Shape.SetBounds(OldBounds);
}
