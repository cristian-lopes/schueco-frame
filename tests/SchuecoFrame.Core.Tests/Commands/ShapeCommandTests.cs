using SchuecoFrame.Core.Commands;
using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Tests.Commands;

public class ShapeCommandTests
{
    private readonly ShapeDocument _doc = new();
    private readonly UndoRedoManager _history = new();

    [Fact]
    public void Create_object_can_be_undone_and_redone()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);

        _history.Execute(new AddShapeCommand(_doc, rect));
        Assert.Equal([rect], _doc.Shapes);

        _history.Undo();
        Assert.Empty(_doc.Shapes);

        _history.Redo();
        Assert.Equal([rect], _doc.Shapes);
        Assert.Equal("Create R", _history.UndoDescription);
    }

    [Fact]
    public void Delete_restores_original_order_on_undo()
    {
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new CircleShape("B", 0, 0, 10);
        var c = new RectangleShape("C", 0, 0, 10, 10);
        var d = new CircleShape("D", 0, 0, 10);
        foreach (var s in new Shape[] { a, b, c, d }) _doc.Add(s);

        // Deliberately pass the shapes out of order.
        _history.Execute(new DeleteShapesCommand(_doc, [d, b]));
        Assert.Equal([a, c], _doc.Shapes);

        _history.Undo();
        Assert.Equal([a, b, c, d], _doc.Shapes);

        _history.Redo();
        Assert.Equal([a, c], _doc.Shapes);
    }

    [Fact]
    public void Move_can_be_recorded_after_live_drag()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        _doc.Add(rect);

        // Simulates the workspace: the shape is moved live while dragging...
        var start = rect.Position;
        rect.Position = new Point2D(30, 40);
        // ...and the command is recorded on mouse-up (Execute is idempotent).
        _history.Execute(new MoveShapesCommand(rect, start, rect.Position));
        Assert.Equal(new Point2D(30, 40), rect.Position);

        _history.Undo();
        Assert.Equal(new Point2D(0, 0), rect.Position);

        _history.Redo();
        Assert.Equal(new Point2D(30, 40), rect.Position);
    }

    [Fact]
    public void Move_by_offset_moves_every_shape()
    {
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new CircleShape("B", 100, 100, 10);

        _history.Execute(MoveShapesCommand.By([a, b], new Vector2D(5, -5)));
        Assert.Equal(new Point2D(5, -5), a.Position);
        Assert.Equal(new Point2D(105, 95), b.Position);

        _history.Undo();
        Assert.Equal(new Point2D(0, 0), a.Position);
        Assert.Equal(new Point2D(100, 100), b.Position);
    }

    [Fact]
    public void Resize_restores_previous_bounds()
    {
        var circle = new CircleShape("C", 50, 50, 10);
        var before = circle.Bounds;

        _history.Execute(new ResizeShapeCommand(circle, before, new Rect2D(0, 0, 60, 60)));
        Assert.Equal(30, circle.Radius);

        _history.Undo();
        Assert.Equal(before, circle.Bounds);
        Assert.Equal(10, circle.Radius);
    }

    [Theory]
    [InlineData("Width", 10.0, 25.0)]
    [InlineData("X", 0.0, -12.5)]
    [InlineData("Name", "R", "Renamed")]
    public void Change_property_can_be_undone(string property, object oldValue, object newValue)
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        var prop = typeof(RectangleShape).GetProperty(property)!;

        _history.Execute(new ChangePropertyCommand(rect, property, oldValue, newValue));
        Assert.Equal(newValue, prop.GetValue(rect));

        _history.Undo();
        Assert.Equal(oldValue, prop.GetValue(rect));
    }

    [Fact]
    public void Change_property_converts_compatible_values()
    {
        var circle = new CircleShape("C", 0, 0, 10);
        _history.Execute(new ChangePropertyCommand(circle, nameof(CircleShape.Radius), 10, "20"));
        Assert.Equal(20, circle.Radius);
    }

    [Fact]
    public void Change_property_rejects_unknown_or_read_only_properties()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        Assert.Throws<ArgumentException>(() => new ChangePropertyCommand(rect, "Radius", 1, 2));
        Assert.Throws<ArgumentException>(() => new ChangePropertyCommand(rect, nameof(Shape.Id), Guid.NewGuid(), Guid.NewGuid()));
        Assert.Throws<ArgumentException>(() => new ChangePropertyCommand(rect, nameof(RectangleShape.Width), 1, "abc"));
    }

    [Fact]
    public void Change_property_with_invalid_value_surfaces_validation_error_and_is_not_recorded()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _history.Execute(new ChangePropertyCommand(rect, nameof(RectangleShape.Width), 10, -1)));
        Assert.Equal(10, rect.Width);
        Assert.False(_history.CanUndo);
    }

    [Fact]
    public void Composite_undoes_children_in_reverse_order()
    {
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new CircleShape("B", 0, 0, 10);

        _history.Execute(new CompositeCommand("Paste 2 objects",
            [new AddShapeCommand(_doc, a), new AddShapeCommand(_doc, b)]));
        Assert.Equal([a, b], _doc.Shapes);

        _history.Undo();
        Assert.Empty(_doc.Shapes);
        Assert.Equal("Paste 2 objects", _history.RedoDescription);
    }

    [Fact]
    public void Composite_rolls_back_when_a_child_fails()
    {
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var rect = new RectangleShape("R", 0, 0, 10, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => _history.Execute(new CompositeCommand("Bad",
            [new AddShapeCommand(_doc, a), new ChangePropertyCommand(rect, nameof(RectangleShape.Width), 10, 0)])));

        Assert.Empty(_doc.Shapes);
        Assert.False(_history.CanUndo);
    }

    [Fact]
    public void Rename_description_keeps_the_original_name()
    {
        var rect = new RectangleShape("Door", 0, 0, 10, 10);
        _history.Execute(new ChangePropertyCommand(rect, nameof(Shape.Name), "Door", "Window"));
        Assert.Equal("Change Name of Door", _history.UndoDescription);
    }

    [Fact]
    public void Move_merges_only_continuous_moves_of_the_same_shapes()
    {
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new RectangleShape("B", 0, 0, 10, 10);
        var first = new MoveShapesCommand(a, new Point2D(0, 0), new Point2D(1, 0));

        Assert.False(first.TryMerge(new MoveShapesCommand(b, new Point2D(0, 0), new Point2D(1, 0))));  // other shape
        Assert.False(first.TryMerge(new MoveShapesCommand(a, new Point2D(5, 5), new Point2D(6, 5))));  // not continuous
        Assert.True(first.TryMerge(new MoveShapesCommand(a, new Point2D(1, 0), new Point2D(2, 3))));

        Assert.Equal(new ShapeMove(a, new Point2D(0, 0), new Point2D(2, 3)), Assert.Single(first.Moves));
    }
}
