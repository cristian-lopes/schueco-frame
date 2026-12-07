using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Commands;

/// <summary>
/// Removes one or more shapes. Undo re-inserts each shape at its original index,
/// so the Z-order and the order in the object list are restored exactly.
/// </summary>
public sealed class DeleteShapesCommand : IUndoableCommand
{
    private readonly ShapeDocument _document;
    private readonly List<Shape> _shapes;
    private List<(Shape Shape, int Index)> _removed = [];

    public DeleteShapesCommand(ShapeDocument document, IEnumerable<Shape> shapes)
    {
        _document = document ?? throw new ArgumentNullException(nameof(document));
        _shapes = shapes?.Distinct().ToList() ?? throw new ArgumentNullException(nameof(shapes));
        if (_shapes.Count == 0) throw new ArgumentException("At least one shape is required.", nameof(shapes));
    }

    public IReadOnlyList<Shape> Shapes => _shapes;

    public string Description => _shapes.Count == 1 ? $"Delete {_shapes[0].Name}" : $"Delete {_shapes.Count} objects";

    public void Execute()
    {
        // Remember original indices (ascending) so Undo can rebuild the exact order.
        _removed = _shapes
            .Select(s => (Shape: s, Index: _document.IndexOf(s)))
            .Where(x => x.Index >= 0)
            .OrderBy(x => x.Index)
            .ToList();

        // Remove from the end so the remembered indices stay valid.
        for (var i = _removed.Count - 1; i >= 0; i--) _document.Remove(_removed[i].Shape);
    }

    public void Undo()
    {
        // Inserting in ascending order puts every shape back at its original index.
        foreach (var (shape, index) in _removed) _document.Insert(index, shape);
    }
}
