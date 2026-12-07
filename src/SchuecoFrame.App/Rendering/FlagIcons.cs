using System.Drawing.Drawing2D;

namespace SchuecoFrame.App.Rendering;

/// <summary>
/// Small flag icons drawn with GDI+ at the requested pixel height, so they stay crisp at any DPI
/// and no image assets are needed. Proportions follow the official aspect ratios; details are
/// simplified to what is readable at text-line height.
/// </summary>
internal static class FlagIcons
{
    private static readonly Color Outline = Color.FromArgb(90, 0, 0, 0);

    /// <summary>Germany, 3:5 - black, red, gold horizontal bands.</summary>
    public static Bitmap Germany(int height) => Draw(height, 5.0 / 3.0, (g, w, h) =>
    {
        var band = h / 3f;
        using var black = new SolidBrush(Color.FromArgb(0, 0, 0));
        using var red = new SolidBrush(Color.FromArgb(221, 0, 0));
        using var gold = new SolidBrush(Color.FromArgb(255, 206, 0));
        g.FillRectangle(black, 0, 0, w, band);
        g.FillRectangle(red, 0, band, w, band);
        g.FillRectangle(gold, 0, 2 * band, w, h - 2 * band);
    });

    /// <summary>Portugal, 2:3 - green (2/5) and red (3/5) with the armillary sphere on the border.</summary>
    public static Bitmap Portugal(int height) => Draw(height, 3.0 / 2.0, (g, w, h) =>
    {
        var split = w * 2f / 5f;
        using var green = new SolidBrush(Color.FromArgb(0, 102, 0));
        using var red = new SolidBrush(Color.FromArgb(255, 0, 0));
        using var yellow = new SolidBrush(Color.FromArgb(255, 204, 0));
        using var white = new SolidBrush(Color.White);
        g.FillRectangle(green, 0, 0, split, h);
        g.FillRectangle(red, split, 0, w - split, h);

        var d = h * 0.55f;
        g.FillEllipse(yellow, split - d / 2, (h - d) / 2, d, d);
        var s = d * 0.45f; // shield
        g.FillRectangle(white, split - s / 2, (h - s) / 2, s, s);
    });

    /// <summary>Brazil, 7:10 - green field, yellow rhombus, blue globe.</summary>
    public static Bitmap Brazil(int height) => Draw(height, 10.0 / 7.0, (g, w, h) =>
    {
        using var green = new SolidBrush(Color.FromArgb(0, 156, 59));
        using var yellow = new SolidBrush(Color.FromArgb(255, 223, 0));
        using var blue = new SolidBrush(Color.FromArgb(0, 39, 118));
        g.FillRectangle(green, 0, 0, w, h);

        var mx = w * 0.085f;
        var my = h * 0.12f;
        g.FillPolygon(yellow, new[]
        {
            new PointF(w / 2f, my), new PointF(w - mx, h / 2f), new PointF(w / 2f, h - my), new PointF(mx, h / 2f),
        });

        var d = h * 0.5f;
        g.FillEllipse(blue, (w - d) / 2, (h - d) / 2, d, d);
    });

    private static Bitmap Draw(int height, double aspect, Action<Graphics, float, float> paint)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 4);
        var width = (int)Math.Round(height * aspect);
        var bitmap = new Bitmap(width, height);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        paint(g, width, height);

        // Thin outline so light colors do not blend into the status bar.
        g.SmoothingMode = SmoothingMode.None;
        using var pen = new Pen(Outline);
        g.DrawRectangle(pen, 0, 0, width - 1, height - 1);
        return bitmap;
    }
}
