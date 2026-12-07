using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Tests.Editing;

public class ResizeHandlesTests
{
    private static readonly Rect2D Box = new(100, 100, 200, 100); // right = 300, bottom = 200

    [Fact]
    public void Rectangles_get_eight_handles_and_circles_four_corners()
    {
        Assert.Equal(8, ResizeHandles.For(new RectangleShape("R", 0, 0, 10, 10)).Count);
        Assert.Equal(
            [ResizeHandle.TopLeft, ResizeHandle.TopRight, ResizeHandle.BottomRight, ResizeHandle.BottomLeft],
            ResizeHandles.For(new CircleShape("C", 0, 0, 10)));
    }

    [Theory]
    [InlineData(ResizeHandle.TopLeft, 100, 100)]
    [InlineData(ResizeHandle.Top, 200, 100)]
    [InlineData(ResizeHandle.Right, 300, 150)]
    [InlineData(ResizeHandle.BottomLeft, 100, 200)]
    public void PositionOf_places_handles_on_the_bounds(ResizeHandle handle, double x, double y) =>
        Assert.Equal(new Point2D(x, y), ResizeHandles.PositionOf(Box, handle));

    [Fact]
    public void Corner_handle_moves_two_edges_and_anchors_the_opposite_corner()
    {
        var r = ResizeHandles.Resize(Box, ResizeHandle.BottomRight, new Point2D(350, 260));
        Assert.Equal(new Rect2D(100, 100, 250, 160), r);

        r = ResizeHandles.Resize(Box, ResizeHandle.TopLeft, new Point2D(50, 80));
        Assert.Equal(new Rect2D(50, 80, 250, 120), r);
    }

    [Fact]
    public void Edge_handle_moves_only_its_edge()
    {
        var r = ResizeHandles.Resize(Box, ResizeHandle.Left, new Point2D(150, 999));
        Assert.Equal(new Rect2D(150, 100, 150, 100), r);
    }

    [Fact]
    public void Crossing_the_opposite_edge_clamps_to_minimum_size_instead_of_flipping()
    {
        var r = ResizeHandles.Resize(Box, ResizeHandle.Right, new Point2D(0, 150), minSize: 5);
        Assert.Equal(new Rect2D(100, 100, 5, 100), r);

        r = ResizeHandles.Resize(Box, ResizeHandle.TopLeft, new Point2D(1000, 1000), minSize: 5);
        Assert.Equal(new Rect2D(295, 195, 5, 5), r);
    }

    [Fact]
    public void KeepSquare_uses_the_larger_side_from_the_anchored_corner()
    {
        var square = new Rect2D(100, 100, 100, 100);
        var r = ResizeHandles.Resize(square, ResizeHandle.TopLeft, new Point2D(80, 40), keepSquare: true);
        // width 120, height 160 -> side 160, anchored at bottom-right (200, 200)
        Assert.Equal(new Rect2D(40, 40, 160, 160), r);
    }

    [Fact]
    public void Circle_resized_through_square_bounds_keeps_opposite_side_anchored()
    {
        var circle = new CircleShape("C", 150, 150, 50); // bounds 100..200
        var r = ResizeHandles.Resize(circle.Bounds, ResizeHandle.BottomRight, new Point2D(300, 250), keepSquare: true);
        circle.SetBounds(r);
        Assert.Equal(100, circle.Radius);
        Assert.Equal(new Point2D(200, 200), circle.Center);
    }
}
