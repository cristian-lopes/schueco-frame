using System.ComponentModel;
using System.Runtime.CompilerServices;
using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.Core.Shapes;

/// <summary>
/// Base class of every geometric object in a document.
/// <para>
/// Shapes are plain observable models: they validate their own invariants and raise
/// <see cref="PropertyChanged"/> so that any view (workspace, list, property panel) can refresh immediately.
/// They know nothing about rendering, selection or undo/redo.
/// </para>
/// </summary>
public abstract class Shape : INotifyPropertyChanged
{
    /// <summary>Smallest allowed size (width, height, radius) in world units.</summary>
    public const double MinimumSize = 1.0;

    private string _name;
    private double _x;
    private double _y;

    protected Shape(Guid id, string name, double x, double y)
    {
        if (id == Guid.Empty) throw new ArgumentException("Id must not be empty.", nameof(id));
        Id = id;
        _name = ValidateName(name);
        _x = ValidateFinite(x, nameof(x));
        _y = ValidateFinite(y, nameof(y));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Immutable unique identifier.</summary>
    public Guid Id { get; }

    public abstract ShapeKind Kind { get; }

    public string Name
    {
        get => _name;
        set => SetField(ref _name, ValidateName(value));
    }

    /// <summary>Horizontal anchor position. Its meaning (corner or center) is defined by each concrete shape.</summary>
    public double X
    {
        get => _x;
        set
        {
            if (SetField(ref _x, ValidateFinite(value, nameof(X)))) OnPropertyChanged(nameof(Bounds));
        }
    }

    /// <summary>Vertical anchor position. Its meaning (corner or center) is defined by each concrete shape.</summary>
    public double Y
    {
        get => _y;
        set
        {
            if (SetField(ref _y, ValidateFinite(value, nameof(Y)))) OnPropertyChanged(nameof(Bounds));
        }
    }

    /// <summary>Anchor point (<see cref="X"/>, <see cref="Y"/>) as a single value.</summary>
    public Point2D Position
    {
        get => new(_x, _y);
        set
        {
            X = value.X;
            Y = value.Y;
        }
    }

    /// <summary>Axis-aligned bounding box in world coordinates.</summary>
    public abstract Rect2D Bounds { get; }

    /// <summary>Returns true when <paramref name="point"/> lies on the shape (with an optional tolerance in world units).</summary>
    public abstract bool HitTest(Point2D point, double tolerance = 0);

    /// <summary>
    /// Fits the shape into the given bounding box. Used by interactive resizing so that the
    /// workspace can resize any shape in a uniform way. Concrete shapes decide how to fit.
    /// </summary>
    public abstract void SetBounds(Rect2D bounds);

    /// <summary>Creates a deep copy with a brand new <see cref="Id"/> (used for copy &amp; paste).</summary>
    public abstract Shape Duplicate();

    public override string ToString() => $"{Name} ({Kind})";

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected static double ValidateFinite(double value, string paramName) =>
        double.IsFinite(value) ? value : throw new ArgumentOutOfRangeException(paramName, value, "Value must be a finite number.");

    protected static double ValidateSize(double value, string paramName)
    {
        ValidateFinite(value, paramName);
        if (value < MinimumSize)
            throw new ArgumentOutOfRangeException(paramName, value, $"Value must be at least {MinimumSize}.");
        return value;
    }

    private static string ValidateName(string? name) =>
        string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name must not be empty.", nameof(Name)) : name.Trim();
}
