using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Tests.Document;

public class SelectionModelTests
{
    private readonly ShapeDocument _doc = new();
    private readonly SelectionModel _selection;
    private readonly RectangleShape _a = new("A", 0, 0, 10, 10);
    private readonly CircleShape _b = new("B", 0, 0, 10);
    private int _changes;

    public SelectionModelTests()
    {
        _doc.Add(_a);
        _doc.Add(_b);
        _selection = new SelectionModel(_doc);
        _selection.SelectionChanged += (_, _) => _changes++;
    }

    [Fact]
    public void Select_replaces_selection_and_sets_primary()
    {
        _selection.Select(_a);
        _selection.Select(_b);
        Assert.Equal([_b], _selection.SelectedShapes);
        Assert.Same(_b, _selection.Primary);
        Assert.Equal(2, _changes);
    }

    [Fact]
    public void Selecting_the_same_shape_again_does_not_raise_event()
    {
        // Important to avoid feedback loops between the list and the workspace.
        _selection.Select(_a);
        _selection.Select(_a);
        Assert.Equal(1, _changes);
    }

    [Fact]
    public void Toggle_adds_and_removes()
    {
        _selection.Select(_a);
        _selection.Toggle(_b);
        Assert.Equal([_a, _b], _selection.SelectedShapes);
        _selection.Toggle(_a);
        Assert.Equal([_b], _selection.SelectedShapes);
    }

    [Fact]
    public void Select_null_clears()
    {
        _selection.Select(_a);
        _selection.Select(null);
        Assert.True(_selection.IsEmpty);
        Assert.Null(_selection.Primary);
    }

    [Fact]
    public void Removing_a_selected_shape_from_document_deselects_it()
    {
        _selection.SelectMany([_a, _b]);
        _doc.Remove(_a);
        Assert.Equal([_b], _selection.SelectedShapes);
    }

    [Fact]
    public void Selecting_a_shape_outside_the_document_throws()
    {
        Assert.Throws<InvalidOperationException>(() => _selection.Select(new CircleShape("X", 0, 0, 1)));
    }
}
