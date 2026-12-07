using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Tests.Document;

public class ShapeDocumentTests
{
    [Fact]
    public void Add_and_remove_raise_collection_events_with_index()
    {
        var doc = new ShapeDocument();
        var events = new List<(ShapeCollectionChange, int)>();
        doc.ShapesChanged += (_, e) => events.Add((e.Change, e.Index));
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new RectangleShape("B", 0, 0, 10, 10);

        doc.Add(a);
        doc.Add(b);
        var removedIndex = doc.Remove(a);

        Assert.Equal(0, removedIndex);
        Assert.Equal([(ShapeCollectionChange.Added, 0), (ShapeCollectionChange.Added, 1), (ShapeCollectionChange.Removed, 0)], events);
        Assert.Equal([b], doc.Shapes);
    }

    [Fact]
    public void Removing_unknown_shape_returns_minus_one()
    {
        var doc = new ShapeDocument();
        Assert.Equal(-1, doc.Remove(new CircleShape("C", 0, 0, 1)));
    }

    [Fact]
    public void Adding_the_same_shape_twice_throws()
    {
        var doc = new ShapeDocument();
        var a = new RectangleShape("A", 0, 0, 10, 10);
        doc.Add(a);
        Assert.Throws<InvalidOperationException>(() => doc.Add(a));
    }

    [Fact]
    public void Shape_property_changes_are_forwarded_only_while_shape_is_in_document()
    {
        var doc = new ShapeDocument();
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var names = new List<string?>();
        doc.ShapePropertyChanged += (_, e) => names.Add(e.PropertyName);

        doc.Add(a);
        a.Name = "Renamed";
        doc.Remove(a);
        a.Name = "Ignored";

        Assert.Equal(["Name"], names);
    }

    [Fact]
    public void HitTest_returns_topmost_shape()
    {
        var doc = new ShapeDocument();
        var bottom = new RectangleShape("Bottom", 0, 0, 100, 100);
        var top = new CircleShape("Top", 50, 50, 10);
        doc.Add(bottom);
        doc.Add(top);

        Assert.Same(top, doc.HitTest(new Point2D(50, 50)));
        Assert.Same(bottom, doc.HitTest(new Point2D(5, 5)));
        Assert.Null(doc.HitTest(new Point2D(500, 500)));
    }

    [Fact]
    public void GenerateName_counts_per_kind_and_never_reuses_numbers()
    {
        var doc = new ShapeDocument();
        Assert.Equal("Rectangle 1", doc.GenerateName(ShapeKind.Rectangle));
        Assert.Equal("Circle 1", doc.GenerateName(ShapeKind.Circle));
        Assert.Equal("Rectangle 2", doc.GenerateName(ShapeKind.Rectangle));
    }

    [Fact]
    public void ShapesIntersecting_finds_shapes_touching_area()
    {
        var doc = new ShapeDocument();
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new RectangleShape("B", 100, 100, 10, 10);
        doc.Add(a);
        doc.Add(b);
        Assert.Equal([a], doc.ShapesIntersecting(new Rect2D(5, 5, 20, 20)));
    }
}
