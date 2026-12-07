using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.Core.Shapes;

/// <summary>Axis-aligned rectangle. <see cref="Shape.X"/>/<see cref="Shape.Y"/> is the top-left corner.</summary>
public sealed class RectangleShape : Shape
{
    private double _width;
    private double _height;

    public RectangleShape(string name, double x, double y, double width, double height)
        : this(Guid.NewGuid(), name, x, y, width, height)
    {
    }

    public RectangleShape(Guid id, string name, double x, double y, double width, double height)
        : base(id, name, x, y)
    {
        _width = ValidateSize(width, nameof(width));
        _height = ValidateSize(height, nameof(height));
    }

    public override ShapeKind Kind => ShapeKind.Rectangle;

    public double Width
    {
        get => _width;
        set
        {
            if (SetField(ref _width, ValidateSize(value, nameof(Width)))) OnPropertyChanged(nameof(Bounds));
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            if (SetField(ref _height, ValidateSize(value, nameof(Height)))) OnPropertyChanged(nameof(Bounds));
        }
    }

    public override Rect2D Bounds => new(X, Y, _width, _height);

    public override bool HitTest(Point2D point, double tolerance = 0) => Bounds.Inflate(tolerance).Contains(point);

    public override void SetBounds(Rect2D bounds)
    {
        // Validate everything before mutating, so a failure leaves the shape untouched.
        ValidateSize(bounds.Width, nameof(bounds));
        ValidateSize(bounds.Height, nameof(bounds));
        Position = bounds.TopLeft;
        Width = bounds.Width;
        Height = bounds.Height;
    }

    public override Shape Duplicate() => new RectangleShape(Name, X, Y, _width, _height);
}
