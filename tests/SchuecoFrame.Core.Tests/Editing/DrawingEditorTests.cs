using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.Core.Tests.Editing;

public class DrawingEditorTests
{
    private readonly DrawingEditor _editor = new();

    [Fact]
    public void CreateRectangle_centers_shape_adds_and_selects_it()
    {
        var rect = _editor.CreateRectangle(new Point2D(200, 100));

        Assert.Equal(new Point2D(200, 100), rect.Bounds.Center);
        Assert.Equal("Rectangle 1", rect.Name);
        Assert.Equal([rect], _editor.Document.Shapes);
        Assert.Same(rect, _editor.Selection.Primary);
        Assert.Equal("Create Rectangle 1", _editor.History.UndoDescription);
    }

    [Fact]
    public void CreateCircle_uses_center_as_position()
    {
        var circle = _editor.CreateCircle(new Point2D(50, 60));
        Assert.Equal(new Point2D(50, 60), circle.Center);
        Assert.Equal(DrawingEditor.DefaultCircleRadius, circle.Radius);
    }

    [Fact]
    public void Creating_twice_at_same_spot_cascades_the_second_shape()
    {
        var first = _editor.CreateRectangle(new Point2D(100, 100));
        var second = _editor.CreateCircle(new Point2D(100, 100));

        Assert.Equal(new Point2D(100, 100), first.Bounds.Center);
        Assert.Equal(new Point2D(100 + DrawingEditor.CascadeStep, 100 + DrawingEditor.CascadeStep), second.Center);
    }

    [Fact]
    public void Undo_create_removes_shape_and_its_selection()
    {
        _editor.CreateRectangle(new Point2D(0, 0));
        _editor.Undo();
        Assert.Empty(_editor.Document.Shapes);
        Assert.True(_editor.Selection.IsEmpty);
    }

    [Fact]
    public void DeleteSelection_removes_all_selected_as_one_step()
    {
        var a = _editor.CreateRectangle(new Point2D(0, 0));
        var b = _editor.CreateCircle(new Point2D(300, 300));
        var c = _editor.CreateCircle(new Point2D(600, 600));
        _editor.Selection.SelectMany([a, c]);

        Assert.True(_editor.DeleteSelection());
        Assert.Equal([b], _editor.Document.Shapes);

        _editor.Undo();
        Assert.Equal([a, b, c], _editor.Document.Shapes);
    }

    [Fact]
    public void DeleteSelection_with_empty_selection_does_nothing()
    {
        _editor.CreateRectangle(new Point2D(0, 0));
        _editor.Selection.Clear();
        Assert.False(_editor.DeleteSelection());
        Assert.Equal(1, _editor.History.UndoCount);
    }

    [Fact]
    public void New_shapes_are_placed_on_whole_units()
    {
        var rect = _editor.CreateRectangle(new Point2D(386.5, 375.4));
        Assert.Equal(new Point2D(327, 335), rect.Position); // center rounded to (387, 375)
        var circle = _editor.CreateCircle(new Point2D(10.2, 10.7));
        Assert.Equal(new Point2D(10, 11), circle.Center);
    }
}
