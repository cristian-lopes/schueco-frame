using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.Core.Tests.Geometry;

public class ViewportTests
{
    [Fact]
    public void Default_viewport_is_identity()
    {
        var vp = new Viewport();
        Assert.Equal(new Point2D(10, 20), vp.WorldToScreen(new Point2D(10, 20)));
    }

    [Fact]
    public void World_and_screen_conversions_are_inverse()
    {
        var vp = new Viewport();
        vp.PanBy(new Vector2D(100, 50));
        vp.ZoomAt(new Point2D(0, 0), 2);
        var world = new Point2D(13, -7);
        var back = vp.ScreenToWorld(vp.WorldToScreen(world));
        Assert.Equal(world.X, back.X, 9);
        Assert.Equal(world.Y, back.Y, 9);
    }

    [Fact]
    public void ZoomAt_keeps_point_under_cursor_fixed()
    {
        var vp = new Viewport();
        var anchor = new Point2D(200, 150);
        var worldUnderCursor = vp.ScreenToWorld(anchor);

        vp.ZoomAt(anchor, 2.5);

        var after = vp.WorldToScreen(worldUnderCursor);
        Assert.Equal(anchor.X, after.X, 9);
        Assert.Equal(anchor.Y, after.Y, 9);
        Assert.Equal(2.5, vp.Zoom);
    }

    [Fact]
    public void Zoom_is_clamped()
    {
        var vp = new Viewport();
        vp.ZoomAt(Point2D.Origin, 1000);
        Assert.Equal(Viewport.MaxZoom, vp.Zoom);
        vp.ZoomAt(Point2D.Origin, 0.00001);
        Assert.Equal(Viewport.MinZoom, vp.Zoom);
    }

    [Fact]
    public void Changed_is_raised_only_on_real_changes()
    {
        var vp = new Viewport();
        var count = 0;
        vp.Changed += (_, _) => count++;
        vp.PanBy(Vector2D.Zero);
        vp.Reset();
        vp.PanBy(new Vector2D(1, 0));
        vp.Reset();
        Assert.Equal(2, count);
    }

    [Fact]
    public void Rect_conversion_scales_size()
    {
        var vp = new Viewport();
        vp.ZoomAt(Point2D.Origin, 2);
        Assert.Equal(new Rect2D(20, 40, 60, 80), vp.WorldToScreen(new Rect2D(10, 20, 30, 40)));
        Assert.Equal(5, vp.ScreenToWorldLength(10));
    }
}
