using SchuecoFrame.Core.Commands;
using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Editing;

/// <summary>
/// Application service of the editor: owns the document, the selection and the undo history,
/// and exposes the user-level operations (create, delete, undo, redo...).
/// <para>
/// The UI only translates user input into calls on this class and observes the models' events.
/// All editing rules therefore live here, in a UI-agnostic and unit-tested place.
/// </para>
/// </summary>
public sealed class DrawingEditor
{
    public const double DefaultRectangleWidth = 120;
    public const double DefaultRectangleHeight = 80;
    public const double DefaultCircleRadius = 50;

    /// <summary>Offset applied when a new object would be created exactly on top of another one.</summary>
    public const double CascadeStep = 20;

    public DrawingEditor(int undoCapacity = 200)
    {
        Document = new ShapeDocument();
        Selection = new SelectionModel(Document);
        History = new UndoRedoManager(undoCapacity);
    }

    public ShapeDocument Document { get; }

    public SelectionModel Selection { get; }

    public UndoRedoManager History { get; }

    /// <summary>Creates a rectangle with default size centered at <paramref name="center"/> and selects it.</summary>
    public RectangleShape CreateRectangle(Point2D center)
    {
        var c = FindFreeCenter(center);
        var shape = new RectangleShape(
            Document.GenerateName(ShapeKind.Rectangle),
            c.X - DefaultRectangleWidth / 2, c.Y - DefaultRectangleHeight / 2,
            DefaultRectangleWidth, DefaultRectangleHeight);
        AddAndSelect(shape);
        return shape;
    }

    /// <summary>Creates a circle with default radius centered at <paramref name="center"/> and selects it.</summary>
    public CircleShape CreateCircle(Point2D center)
    {
        var c = FindFreeCenter(center);
        var shape = new CircleShape(Document.GenerateName(ShapeKind.Circle), c.X, c.Y, DefaultCircleRadius);
        AddAndSelect(shape);
        return shape;
    }

    /// <summary>Deletes every selected shape as a single undo step. Returns false when nothing is selected.</summary>
    public bool DeleteSelection()
    {
        if (Selection.IsEmpty) return false;
        History.Execute(new DeleteShapesCommand(Document, Selection.SelectedShapes.ToList()));
        return true;
    }

    public void Execute(IUndoableCommand command) => History.Execute(command);

    public bool Undo() => History.Undo();

    public bool Redo() => History.Redo();

    private void AddAndSelect(Shape shape)
    {
        History.Execute(new AddShapeCommand(Document, shape));
        Selection.Select(shape);
    }

    /// <summary>
    /// Rounds the desired center to whole units and avoids stacking new objects exactly on top of
    /// each other (clicking "Rectangle" twice would otherwise look like nothing happened):
    /// cascades diagonally until the spot is free.
    /// </summary>
    private Point2D FindFreeCenter(Point2D desired)
    {
        // New objects start on whole units: the property panel then shows clean values (e.g. 326, not 325.5).
        var candidate = new Point2D(
            Math.Round(desired.X, MidpointRounding.AwayFromZero),
            Math.Round(desired.Y, MidpointRounding.AwayFromZero));
        for (var i = 0; i < 100 && IsCenterTaken(candidate); i++)
            candidate += new Vector2D(CascadeStep, CascadeStep);
        return candidate;
    }

    private bool IsCenterTaken(Point2D center) =>
        Document.Shapes.Any(s => s.Bounds.Center.DistanceTo(center) < 0.5);
}
