using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Tests.Shapes;

public class ShapeTests
{
    [Fact]
    public void New_shapes_get_unique_ids()
    {
        var a = new RectangleShape("A", 0, 0, 10, 10);
        var b = new RectangleShape("B", 0, 0, 10, 10);
        Assert.NotEqual(Guid.Empty, a.Id);
        Assert.NotEqual(a.Id, b.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Invalid_sizes_are_rejected(double size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RectangleShape("R", 0, 0, size, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CircleShape("C", 0, 0, size));
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        Assert.Throws<ArgumentOutOfRangeException>(() => rect.Height = size);
        Assert.Equal(10, rect.Height);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_is_rejected(string name)
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        Assert.Throws<ArgumentException>(() => rect.Name = name);
        Assert.Equal("R", rect.Name);
    }

    [Fact]
    public void Rectangle_bounds_use_top_left_anchor()
    {
        var rect = new RectangleShape("R", 10, 20, 30, 40);
        Assert.Equal(new Rect2D(10, 20, 30, 40), rect.Bounds);
    }

    [Fact]
    public void Circle_bounds_use_center_anchor()
    {
        var circle = new CircleShape("C", 50, 50, 10);
        Assert.Equal(new Rect2D(40, 40, 20, 20), circle.Bounds);
    }

    [Theory]
    [InlineData(10, 20, true)]   // corner
    [InlineData(25, 35, true)]   // inside
    [InlineData(40, 60, true)]   // opposite corner
    [InlineData(41, 35, false)]  // right outside
    [InlineData(9, 20, false)]   // left outside
    public void Rectangle_hit_test(double x, double y, bool expected) =>
        Assert.Equal(expected, new RectangleShape("R", 10, 20, 30, 40).HitTest(new Point2D(x, y)));

    [Theory]
    [InlineData(50, 50, true)]   // center
    [InlineData(60, 50, true)]   // on the edge
    [InlineData(58, 58, false)]  // inside bounding box but outside the circle
    public void Circle_hit_test_uses_real_circle_not_bounding_box(double x, double y, bool expected) =>
        Assert.Equal(expected, new CircleShape("C", 50, 50, 10).HitTest(new Point2D(x, y)));

    [Fact]
    public void Hit_test_tolerance_extends_the_area()
    {
        var circle = new CircleShape("C", 0, 0, 10);
        Assert.False(circle.HitTest(new Point2D(12, 0)));
        Assert.True(circle.HitTest(new Point2D(12, 0), tolerance: 3));
    }

    [Fact]
    public void Changing_a_property_raises_property_changed_and_bounds_changed()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        var raised = new List<string?>();
        rect.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        rect.Width = 20;
        rect.X = 5;

        Assert.Equal(["Width", "Bounds", "X", "Bounds"], raised);
    }

    [Fact]
    public void Setting_the_same_value_does_not_raise_property_changed()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        var count = 0;
        rect.PropertyChanged += (_, _) => count++;
        rect.Width = 10;
        Assert.Equal(0, count);
    }

    [Fact]
    public void Rectangle_SetBounds_applies_all_values()
    {
        var rect = new RectangleShape("R", 0, 0, 10, 10);
        rect.SetBounds(new Rect2D(5, 6, 70, 80));
        Assert.Equal(new Rect2D(5, 6, 70, 80), rect.Bounds);
    }

    [Fact]
    public void Rectangle_SetBounds_with_invalid_size_leaves_shape_unchanged()
    {
        var rect = new RectangleShape("R", 1, 2, 10, 10);
        Assert.Throws<ArgumentOutOfRangeException>(() => rect.SetBounds(new Rect2D(50, 50, 0, 10)));
        Assert.Equal(new Rect2D(1, 2, 10, 10), rect.Bounds);
    }

    [Fact]
    public void Circle_SetBounds_fits_largest_circle_centered()
    {
        var circle = new CircleShape("C", 0, 0, 5);
        circle.SetBounds(new Rect2D(0, 0, 100, 40));
        Assert.Equal(20, circle.Radius);
        Assert.Equal(new Point2D(50, 20), circle.Center);
    }

    [Fact]
    public void Duplicate_copies_values_with_new_id()
    {
        var original = new CircleShape("C", 1, 2, 3);
        var copy = Assert.IsType<CircleShape>(original.Duplicate());
        Assert.NotEqual(original.Id, copy.Id);
        Assert.Equal((original.Name, original.X, original.Y, original.Radius), (copy.Name, copy.X, copy.Y, copy.Radius));
    }
}
