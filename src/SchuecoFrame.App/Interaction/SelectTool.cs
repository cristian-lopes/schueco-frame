using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// Decides what a left mouse-down in the workspace means and returns the gesture to run, if any.
/// <list type="bullet">
///   <item>Click on a shape: selects it.</item>
///   <item>Ctrl+Click on a shape: adds it to / removes it from the selection.</item>
///   <item>Click on a shape already in the selection: keeps the selection until mouse-up.</item>
///   <item>Click on empty space: clears the selection (unless Ctrl) and starts a rubber band.</item>
/// </list>
/// </summary>
internal static class SelectTool
{
    public static IWorkspaceGesture? MouseDown(DrawingEditor editor, Point2D world, double hitTolerance, bool ctrl)
    {
        var selection = editor.Selection;
        var hit = editor.Document.HitTest(world, hitTolerance);

        if (hit is null)
        {
            if (!ctrl) selection.Clear();
            return new RubberBandGesture(editor, world, additive: ctrl);
        }

        if (ctrl)
        {
            selection.Toggle(hit);
            return null;
        }

        if (selection.IsSelected(hit))
            return new ClickSelectedGesture(editor, hit);

        selection.Select(hit);
        return null;
    }
}
