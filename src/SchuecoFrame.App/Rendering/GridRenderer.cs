using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.App.Rendering;

/// <summary>Draws the background grid (minor lines + a major line every <see cref="MajorEvery"/> cells).</summary>
internal sealed class GridRenderer : IDisposable
{
    private const int MajorEvery = 5;
    private const double MinPixelSpacing = 8; // below this the grid becomes noise, so cells are merged

    private readonly Pen _minorPen = new(Color.FromArgb(236, 238, 241));
    private readonly Pen _majorPen = new(Color.FromArgb(218, 221, 226));
    private readonly Pen _axisPen = new(Color.FromArgb(190, 195, 202));

    public void Draw(Graphics g, Viewport viewport, Size clientSize, double gridSize)
    {
        var step = gridSize;
        while (step * viewport.Zoom < MinPixelSpacing) step *= MajorEvery;

        var visible = viewport.ScreenToWorld(new Rect2D(0, 0, clientSize.Width, clientSize.Height));

        var firstX = (long)Math.Floor(visible.Left / step);
        var lastX = (long)Math.Ceiling(visible.Right / step);
        for (var i = firstX; i <= lastX; i++)
        {
            var x = (float)viewport.WorldToScreen(new Point2D(i * step, 0)).X;
            g.DrawLine(PenFor(i), x, 0, x, clientSize.Height);
        }

        var firstY = (long)Math.Floor(visible.Top / step);
        var lastY = (long)Math.Ceiling(visible.Bottom / step);
        for (var i = firstY; i <= lastY; i++)
        {
            var y = (float)viewport.WorldToScreen(new Point2D(0, i * step)).Y;
            g.DrawLine(PenFor(i), 0, y, clientSize.Width, y);
        }
    }

    private Pen PenFor(long index) => index == 0 ? _axisPen : index % MajorEvery == 0 ? _majorPen : _minorPen;

    public void Dispose()
    {
        _minorPen.Dispose();
        _majorPen.Dispose();
        _axisPen.Dispose();
    }
}
