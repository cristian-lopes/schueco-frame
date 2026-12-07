using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Editing;

/// <summary>The grips drawn around a selected shape.</summary>
public enum ResizeHandle
{
    TopLeft,
    Top,
    TopRight,
    Right,
    BottomRight,
    Bottom,
    BottomLeft,
    Left,
}

/// <summary>
/// Pure geometry of interactive resizing, kept in the Core so it is unit-tested and independent
/// of how the handles are drawn.
/// </summary>
public static class ResizeHandles
{
    private static readonly ResizeHandle[] All = Enum.GetValues<ResizeHandle>();
    private static readonly ResizeHandle[] Corners =
        [ResizeHandle.TopLeft, ResizeHandle.TopRight, ResizeHandle.BottomRight, ResizeHandle.BottomLeft];

    /// <summary>
    /// Handles available for a shape. Circles only get corner handles: an edge handle would change
    /// width or height alone, which has no meaning for a circle.
    /// </summary>
    public static IReadOnlyList<ResizeHandle> For(Shape shape) => shape is CircleShape ? Corners : All;

    /// <summary>True for shapes that must stay square while resizing (circles).</summary>
    public static bool KeepsSquare(Shape shape) => shape is CircleShape;

    /// <summary>Position of a handle on a bounding box.</summary>
    public static Point2D PositionOf(Rect2D bounds, ResizeHandle handle) => handle switch
    {
        ResizeHandle.TopLeft => new(bounds.Left, bounds.Top),
        ResizeHandle.Top => new(bounds.Center.X, bounds.Top),
        ResizeHandle.TopRight => new(bounds.Right, bounds.Top),
        ResizeHandle.Right => new(bounds.Right, bounds.Center.Y),
        ResizeHandle.BottomRight => new(bounds.Right, bounds.Bottom),
        ResizeHandle.Bottom => new(bounds.Center.X, bounds.Bottom),
        ResizeHandle.BottomLeft => new(bounds.Left, bounds.Bottom),
        ResizeHandle.Left => new(bounds.Left, bounds.Center.Y),
        _ => throw new ArgumentOutOfRangeException(nameof(handle)),
    };

    /// <summary>
    /// Computes the new bounds when <paramref name="handle"/> is dragged to <paramref name="pointer"/>.
    /// The opposite side/corner stays anchored. Sizes are clamped to <paramref name="minSize"/>
    /// instead of flipping the shape when the pointer crosses the opposite edge.
    /// With <paramref name="keepSquare"/>, the larger of width/height wins (used for circles).
    /// </summary>
    public static Rect2D Resize(Rect2D original, ResizeHandle handle, Point2D pointer, bool keepSquare = false,
        double minSize = Shape.MinimumSize)
    {
        var (movesLeft, movesRight, movesTop, movesBottom) = EdgesOf(handle);
        double left = original.Left, right = original.Right, top = original.Top, bottom = original.Bottom;

        if (movesLeft) left = Math.Min(pointer.X, right - minSize);
        if (movesRight) right = Math.Max(pointer.X, left + minSize);
        if (movesTop) top = Math.Min(pointer.Y, bottom - minSize);
        if (movesBottom) bottom = Math.Max(pointer.Y, top + minSize);

        if (keepSquare)
        {
            var side = Math.Max(right - left, bottom - top);
            // Grow from the anchored (opposite) side. For an edge handle the other axis stays centered.
            if (movesLeft) left = right - side;
            else if (movesRight) right = left + side;
            else
            {
                var cx = original.Center.X;
                left = cx - side / 2;
                right = cx + side / 2;
            }

            if (movesTop) top = bottom - side;
            else if (movesBottom) bottom = top + side;
            else
            {
                var cy = original.Center.Y;
                top = cy - side / 2;
                bottom = cy + side / 2;
            }
        }

        return new Rect2D(left, top, right - left, bottom - top);
    }

    private static (bool Left, bool Right, bool Top, bool Bottom) EdgesOf(ResizeHandle handle) => handle switch
    {
        ResizeHandle.TopLeft => (true, false, true, false),
        ResizeHandle.Top => (false, false, true, false),
        ResizeHandle.TopRight => (false, true, true, false),
        ResizeHandle.Right => (false, true, false, false),
        ResizeHandle.BottomRight => (false, true, false, true),
        ResizeHandle.Bottom => (false, false, false, true),
        ResizeHandle.BottomLeft => (true, false, false, true),
        ResizeHandle.Left => (true, false, false, false),
        _ => throw new ArgumentOutOfRangeException(nameof(handle)),
    };
}
