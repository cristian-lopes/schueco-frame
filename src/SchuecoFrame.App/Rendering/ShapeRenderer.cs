using System.Drawing.Drawing2D;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Rendering;

internal enum ShapeVisualState
{
    Normal,
    Hovered,
    Selected,
}

/// <summary>
/// Draws shapes with GDI+. Shapes are converted to screen coordinates first (instead of setting a
/// scale transform on the Graphics) so that stroke widths, labels and handles keep a constant
/// on-screen size at every zoom level.
/// </summary>
internal sealed class ShapeRenderer : IDisposable
{
    private static readonly Color RectangleFill = Color.FromArgb(70, 66, 133, 244);
    private static readonly Color CircleFill = Color.FromArgb(70, 52, 168, 83);
    private static readonly Color Stroke = Color.FromArgb(60, 64, 67);
    private static readonly Color Accent = Color.FromArgb(0, 120, 215);
    private static readonly Color Hover = Color.FromArgb(150, 0, 120, 215);

    private readonly SolidBrush _rectangleBrush = new(RectangleFill);
    private readonly SolidBrush _circleBrush = new(CircleFill);
    private readonly Pen _strokePen = new(Stroke, 1.5f);
    private readonly Pen _hoverPen = new(Hover, 2f);
    private readonly Pen _selectedPen = new(Accent, 2.5f);
    private readonly Pen _selectionBoundsPen = new(Accent, 1f) { DashStyle = DashStyle.Dash };
    private readonly SolidBrush _labelBrush = new(Color.FromArgb(32, 33, 36));
    private readonly StringFormat _centered = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

    public void Draw(Graphics g, Shape shape, Viewport viewport, ShapeVisualState state, Font font)
    {
        var bounds = ToRectangleF(viewport.WorldToScreen(shape.Bounds));
        var pen = state switch
        {
            ShapeVisualState.Selected => _selectedPen,
            ShapeVisualState.Hovered => _hoverPen,
            _ => _strokePen,
        };

        switch (shape)
        {
            case RectangleShape:
                g.FillRectangle(_rectangleBrush, bounds);
                g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                break;
            case CircleShape:
                g.FillEllipse(_circleBrush, bounds);
                g.DrawEllipse(pen, bounds);
                break;
            default:
                throw new NotSupportedException($"No renderer for {shape.GetType().Name}.");
        }

        if (state == ShapeVisualState.Selected)
        {
            var outline = RectangleF.Inflate(bounds, 3, 3);
            g.DrawRectangle(_selectionBoundsPen, outline.X, outline.Y, outline.Width, outline.Height);
        }

        // Label only when there is room for it.
        if (bounds.Width > 40 && bounds.Height > font.Height)
            g.DrawString(shape.Name, font, _labelBrush, bounds, _centered);
    }

    public static RectangleF ToRectangleF(Rect2D r) => new((float)r.X, (float)r.Y, (float)r.Width, (float)r.Height);

    public void Dispose()
    {
        _rectangleBrush.Dispose();
        _circleBrush.Dispose();
        _strokePen.Dispose();
        _hoverPen.Dispose();
        _selectedPen.Dispose();
        _selectionBoundsPen.Dispose();
        _labelBrush.Dispose();
        _centered.Dispose();
    }
}
