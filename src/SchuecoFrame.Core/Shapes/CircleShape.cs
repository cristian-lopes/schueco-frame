using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.Core.Shapes;

/// <summary>
/// Circle. <see cref="Shape.X"/>/<see cref="Shape.Y"/> is the <b>center</b>, which is the natural
/// definition for a circle and makes editing the radius keep the circle in place.
/// </summary>
public sealed class CircleShape : Shape
{
    private double _radius;

    public CircleShape(string name, double centerX, double centerY, double radius)
        : this(Guid.NewGuid(), name, centerX, centerY, radius)
    {
    }

    public CircleShape(Guid id, string name, double centerX, double centerY, double radius)
        : base(id, name, centerX, centerY)
    {
        _radius = ValidateSize(radius, nameof(radius));
    }

    public override ShapeKind Kind => ShapeKind.Circle;

    public double Radius
    {
        get => _radius;
        set
        {
            if (SetField(ref _radius, ValidateSize(value, nameof(Radius)))) OnPropertyChanged(nameof(Bounds));
        }
    }

    public Point2D Center => Position;

    public override Rect2D Bounds => new(X - _radius, Y - _radius, 2 * _radius, 2 * _radius);

    public override bool HitTest(Point2D point, double tolerance = 0) =>
        point.DistanceTo(Center) <= _radius + tolerance;

    /// <summary>Fits the largest circle into <paramref name="bounds"/>, centered in it.</summary>
    public override void SetBounds(Rect2D bounds)
    {
        var radius = ValidateSize(Math.Min(bounds.Width, bounds.Height) / 2, nameof(bounds));
        Position = bounds.Center;
        Radius = radius;
    }

    public override Shape Duplicate() => new CircleShape(Name, X, Y, _radius);
}
