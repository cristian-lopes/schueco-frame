using System.Drawing.Drawing2D;
using SchuecoFrame.App.Rendering;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// Drag on an empty area: selects every shape touched by the rectangle.
/// With Ctrl the shapes are added to the current selection.
/// </summary>
internal sealed class RubberBandGesture(DrawingEditor editor, Point2D start, bool additive) : IWorkspaceGesture
{
    private static readonly Color Fill = Color.FromArgb(40, 0, 120, 215);
    private static readonly Color Border = Color.FromArgb(0, 120, 215);

    private Point2D? _current;

    private Rect2D Area => Rect2D.FromCorners(start, _current ?? start);

    public void Drag(Point2D world) => _current = world;

    public void Complete(Point2D world, bool dragged)
    {
        if (!dragged) return; // simple click on empty space: selection was already cleared on mouse-down

        _current = world;
        var found = editor.Document.ShapesIntersecting(Area);
        editor.Selection.SelectMany(additive ? editor.Selection.SelectedShapes.Concat(found) : found);
    }

    public void Cancel() => _current = null;

    public void Paint(Graphics g, Viewport viewport)
    {
        if (_current is null) return;
        var rect = ShapeRenderer.ToRectangleF(viewport.WorldToScreen(Area));
        using var brush = new SolidBrush(Fill);
        using var pen = new Pen(Border) { DashStyle = DashStyle.Dash };
        g.FillRectangle(brush, rect);
        g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
    }
}
