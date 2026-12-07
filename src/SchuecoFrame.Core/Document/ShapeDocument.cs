using System.ComponentModel;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Document;

/// <summary>
/// The model of a drawing: an ordered collection of shapes (list order = Z-order, last is on top).
/// <para>
/// It is the single source of truth that every view observes. Mutations are meant to go through
/// commands (see <c>SchuecoFrame.Core.Commands</c>) so that they can be undone.
/// </para>
/// </summary>
public sealed class ShapeDocument
{
    private readonly List<Shape> _shapes = [];
    private readonly Dictionary<ShapeKind, int> _nameCounters = [];

    /// <summary>Raised after a shape was added to or removed from the document.</summary>
    public event EventHandler<ShapeCollectionChangedEventArgs>? ShapesChanged;

    /// <summary>Raised when a property of any shape contained in the document changes.</summary>
    public event EventHandler<ShapePropertyChangedEventArgs>? ShapePropertyChanged;

    public IReadOnlyList<Shape> Shapes => _shapes;

    public int Count => _shapes.Count;

    public bool Contains(Shape shape) => _shapes.Contains(shape);

    public int IndexOf(Shape shape) => _shapes.IndexOf(shape);

    public Shape? FindById(Guid id) => _shapes.Find(s => s.Id == id);

    public void Add(Shape shape) => Insert(_shapes.Count, shape);

    public void Insert(int index, Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, _shapes.Count);
        if (FindById(shape.Id) is not null)
            throw new InvalidOperationException($"A shape with id {shape.Id} is already part of the document.");

        _shapes.Insert(index, shape);
        shape.PropertyChanged += OnShapePropertyChanged;
        ShapesChanged?.Invoke(this, new ShapeCollectionChangedEventArgs(ShapeCollectionChange.Added, shape, index));
    }

    /// <summary>Removes the shape and returns the index it had, or -1 if it was not part of the document.</summary>
    public int Remove(Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        var index = _shapes.IndexOf(shape);
        if (index < 0) return -1;

        _shapes.RemoveAt(index);
        shape.PropertyChanged -= OnShapePropertyChanged;
        ShapesChanged?.Invoke(this, new ShapeCollectionChangedEventArgs(ShapeCollectionChange.Removed, shape, index));
        return index;
    }

    /// <summary>Returns the top-most shape under <paramref name="point"/>, or null.</summary>
    public Shape? HitTest(Point2D point, double tolerance = 0)
    {
        for (var i = _shapes.Count - 1; i >= 0; i--)
        {
            if (_shapes[i].HitTest(point, tolerance)) return _shapes[i];
        }
        return null;
    }

    /// <summary>Returns all shapes whose bounds intersect <paramref name="area"/> (for rubber-band selection).</summary>
    public IEnumerable<Shape> ShapesIntersecting(Rect2D area) => _shapes.Where(s => s.Bounds.IntersectsWith(area));

    /// <summary>
    /// Generates a default, human-friendly name such as "Rectangle 3". Counters never go back,
    /// so names stay unique even after deletions (the Id remains the real identity).
    /// </summary>
    public string GenerateName(ShapeKind kind)
    {
        var next = _nameCounters.GetValueOrDefault(kind) + 1;
        _nameCounters[kind] = next;
        return $"{kind} {next}";
    }

    private void OnShapePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Shape shape)
            ShapePropertyChanged?.Invoke(this, new ShapePropertyChangedEventArgs(shape, e.PropertyName));
    }
}

public enum ShapeCollectionChange
{
    Added,
    Removed,
}

public sealed class ShapeCollectionChangedEventArgs(ShapeCollectionChange change, Shape shape, int index) : EventArgs
{
    public ShapeCollectionChange Change { get; } = change;
    public Shape Shape { get; } = shape;
    public int Index { get; } = index;
}

public sealed class ShapePropertyChangedEventArgs(Shape shape, string? propertyName) : EventArgs
{
    public Shape Shape { get; } = shape;
    public string? PropertyName { get; } = propertyName;
}
