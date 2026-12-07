using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Rendering;

/// <summary>Draws the resize handles of a selected shape (constant on-screen size).</summary>
internal sealed class HandleRenderer : IDisposable
{
    /// <summary>Handle square size in screen pixels.</summary>
    public const float Size = 8f;

    private readonly SolidBrush _fill = new(Color.White);
    private readonly Pen _border = new(Color.FromArgb(0, 120, 215), 1.5f);

    public void Draw(Graphics g, Shape shape, Viewport viewport)
    {
        foreach (var handle in ResizeHandles.For(shape))
        {
            var p = viewport.WorldToScreen(ResizeHandles.PositionOf(shape.Bounds, handle));
            var rect = new RectangleF((float)p.X - Size / 2, (float)p.Y - Size / 2, Size, Size);
            g.FillRectangle(_fill, rect);
            g.DrawRectangle(_border, rect.X, rect.Y, rect.Width, rect.Height);
        }
    }

    public static Cursor CursorFor(ResizeHandle handle) => handle switch
    {
        ResizeHandle.TopLeft or ResizeHandle.BottomRight => Cursors.SizeNWSE,
        ResizeHandle.TopRight or ResizeHandle.BottomLeft => Cursors.SizeNESW,
        ResizeHandle.Top or ResizeHandle.Bottom => Cursors.SizeNS,
        _ => Cursors.SizeWE,
    };

    public void Dispose()
    {
        _fill.Dispose();
        _border.Dispose();
    }
}
