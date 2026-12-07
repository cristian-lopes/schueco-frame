namespace SchuecoFrame.Core.Geometry;

/// <summary>
/// Maps world (document) coordinates to screen (control) coordinates:
/// <c>screen = world * Zoom + Offset</c>.
/// <para>
/// Shapes are always stored in world units; only the view knows about zoom and pan. Keeping this
/// mapping in one place from day one is what makes zoom/pan, grid snapping and hit testing at any
/// zoom level straightforward.
/// </para>
/// </summary>
public sealed class Viewport
{
    public const double MinZoom = 0.1;
    public const double MaxZoom = 10.0;

    public event EventHandler? Changed;

    public double Zoom { get; private set; } = 1.0;

    /// <summary>Screen position of the world origin.</summary>
    public Vector2D Offset { get; private set; } = Vector2D.Zero;

    public Point2D WorldToScreen(Point2D world) => new(world.X * Zoom + Offset.X, world.Y * Zoom + Offset.Y);

    public Point2D ScreenToWorld(Point2D screen) => new((screen.X - Offset.X) / Zoom, (screen.Y - Offset.Y) / Zoom);

    public Rect2D WorldToScreen(Rect2D world) =>
        new(world.X * Zoom + Offset.X, world.Y * Zoom + Offset.Y, world.Width * Zoom, world.Height * Zoom);

    public Rect2D ScreenToWorld(Rect2D screen) =>
        new((screen.X - Offset.X) / Zoom, (screen.Y - Offset.Y) / Zoom, screen.Width / Zoom, screen.Height / Zoom);

    /// <summary>Converts a length in screen pixels to world units (e.g. hit-test tolerance).</summary>
    public double ScreenToWorldLength(double pixels) => pixels / Zoom;

    public void PanBy(Vector2D screenDelta)
    {
        if (screenDelta == Vector2D.Zero) return;
        Offset = new Vector2D(Offset.X + screenDelta.X, Offset.Y + screenDelta.Y);
        OnChanged();
    }

    /// <summary>Zooms by <paramref name="factor"/> keeping the world point under <paramref name="screenAnchor"/> fixed (zoom to cursor).</summary>
    public void ZoomAt(Point2D screenAnchor, double factor)
    {
        if (!double.IsFinite(factor) || factor <= 0) throw new ArgumentOutOfRangeException(nameof(factor));
        var newZoom = Math.Clamp(Zoom * factor, MinZoom, MaxZoom);
        if (newZoom == Zoom) return;

        var worldAnchor = ScreenToWorld(screenAnchor);
        Zoom = newZoom;
        Offset = new Vector2D(screenAnchor.X - worldAnchor.X * Zoom, screenAnchor.Y - worldAnchor.Y * Zoom);
        OnChanged();
    }

    public void Reset()
    {
        if (Zoom == 1.0 && Offset == Vector2D.Zero) return;
        Zoom = 1.0;
        Offset = Vector2D.Zero;
        OnChanged();
    }

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);
}
