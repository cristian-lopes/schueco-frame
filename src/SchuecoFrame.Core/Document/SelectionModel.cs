using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Document;

/// <summary>
/// Holds the current selection of a <see cref="ShapeDocument"/>.
/// <para>
/// It is the single place where selection lives: the workspace, the object list and the property
/// panel all write to it and listen to <see cref="SelectionChanged"/>, which keeps them in sync
/// without the views knowing about each other.
/// </para>
/// Selection is UI state, so it is intentionally <b>not</b> part of undo/redo.
/// </summary>
public sealed class SelectionModel
{
    private readonly ShapeDocument _document;
    private readonly List<Shape> _selected = [];

    public SelectionModel(ShapeDocument document)
    {
        _document = document ?? throw new ArgumentNullException(nameof(document));
        _document.ShapesChanged += OnShapesChanged;
    }

    public event EventHandler? SelectionChanged;

    /// <summary>Selected shapes, in the order they were selected.</summary>
    public IReadOnlyList<Shape> SelectedShapes => _selected;

    /// <summary>The most recently selected shape (shown in the property panel), or null.</summary>
    public Shape? Primary => _selected.Count > 0 ? _selected[^1] : null;

    public int Count => _selected.Count;

    public bool IsEmpty => _selected.Count == 0;

    public bool IsSelected(Shape shape) => _selected.Contains(shape);

    /// <summary>Replaces the selection with a single shape (or clears it when null).</summary>
    public void Select(Shape? shape) => SelectMany(shape is null ? [] : [shape]);

    /// <summary>Replaces the selection with the given shapes.</summary>
    public void SelectMany(IEnumerable<Shape> shapes)
    {
        var newSelection = shapes.Distinct().ToList();
        foreach (var shape in newSelection) EnsureInDocument(shape);
        if (newSelection.SequenceEqual(_selected)) return;

        _selected.Clear();
        _selected.AddRange(newSelection);
        OnSelectionChanged();
    }

    /// <summary>Adds the shape to the selection, or removes it if already selected (Ctrl+Click).</summary>
    public void Toggle(Shape shape)
    {
        EnsureInDocument(shape);
        if (!_selected.Remove(shape)) _selected.Add(shape);
        OnSelectionChanged();
    }

    public void Clear()
    {
        if (_selected.Count == 0) return;
        _selected.Clear();
        OnSelectionChanged();
    }

    private void EnsureInDocument(Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        if (!_document.Contains(shape))
            throw new InvalidOperationException($"Shape '{shape.Name}' is not part of the document.");
    }

    // A shape that leaves the document (delete, undo of create) can no longer be selected.
    private void OnShapesChanged(object? sender, ShapeCollectionChangedEventArgs e)
    {
        if (e.Change == ShapeCollectionChange.Removed && _selected.Remove(e.Shape))
            OnSelectionChanged();
    }

    private void OnSelectionChanged() => SelectionChanged?.Invoke(this, EventArgs.Empty);
}
