namespace SchuecoFrame.Core.Geometry;

/// <summary>
/// Immutable 2D point in world (document) coordinates.
/// The Core deliberately does not depend on System.Drawing so that it stays UI-framework agnostic.
/// </summary>
public readonly record struct Point2D(double X, double Y)
{
    public static readonly Point2D Origin = new(0, 0);

    public static Point2D operator +(Point2D p, Vector2D v) => new(p.X + v.X, p.Y + v.Y);
    public static Point2D operator -(Point2D p, Vector2D v) => new(p.X - v.X, p.Y - v.Y);
    public static Vector2D operator -(Point2D a, Point2D b) => new(a.X - b.X, a.Y - b.Y);

    public double DistanceTo(Point2D other) => (this - other).Length;
}

/// <summary>Immutable 2D displacement.</summary>
public readonly record struct Vector2D(double X, double Y)
{
    public static readonly Vector2D Zero = new(0, 0);

    public double Length => Math.Sqrt(X * X + Y * Y);

    public static Vector2D operator *(Vector2D v, double factor) => new(v.X * factor, v.Y * factor);
}
