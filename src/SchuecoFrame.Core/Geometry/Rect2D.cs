namespace SchuecoFrame.Core.Geometry;

/// <summary>
/// Immutable axis-aligned rectangle (X/Y = top-left corner, Y axis grows downwards like the screen).
/// </summary>
public readonly record struct Rect2D(double X, double Y, double Width, double Height)
{
    public double Left => X;
    public double Top => Y;
    public double Right => X + Width;
    public double Bottom => Y + Height;
    public Point2D TopLeft => new(X, Y);
    public Point2D Center => new(X + Width / 2, Y + Height / 2);

    public static Rect2D FromCorners(Point2D a, Point2D b) =>
        new(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    public bool Contains(Point2D p) => p.X >= Left && p.X <= Right && p.Y >= Top && p.Y <= Bottom;

    public bool IntersectsWith(Rect2D other) =>
        other.Left <= Right && other.Right >= Left && other.Top <= Bottom && other.Bottom >= Top;

    public Rect2D Inflate(double amount) =>
        new(X - amount, Y - amount, Width + 2 * amount, Height + 2 * amount);

    public Rect2D Offset(Vector2D v) => this with { X = X + v.X, Y = Y + v.Y };

    public static Rect2D Union(Rect2D a, Rect2D b) =>
        FromCorners(new Point2D(Math.Min(a.Left, b.Left), Math.Min(a.Top, b.Top)),
                    new Point2D(Math.Max(a.Right, b.Right), Math.Max(a.Bottom, b.Bottom)));
}
