using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// Decides what a left mouse-down in the workspace means and returns the gesture to run, if any.
/// <list type="bullet">
///   <item>On a resize handle of the selected shape: resize.</item>
///   <item>Click on a shape: selects it and starts a move.</item>
///   <item>Ctrl+Click on a shape: adds it to / removes it from the selection.</item>
///   <item>Click on a shape already in the selection: moves the whole selection (a plain click narrows it).</item>
///   <item>Click on empty space: clears the selection (unless Ctrl) and starts a rubber band.</item>
/// </list>
/// </summary>
internal static class SelectTool
{
    public static IWorkspaceGesture? MouseDown(DrawingEditor editor, Point2D world, double hitTolerance, bool ctrl,
        (Shape Shape, ResizeHandle Handle)? handleHit)
    {
        var selection = editor.Selection;

        if (handleHit is { } h && !ctrl)
            return new ResizeGesture(editor, h.Shape, h.Handle, world);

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
            return new MoveGesture(editor, world, narrowToOnClick: selection.Count > 1 ? hit : null);

        selection.Select(hit);
        return new MoveGesture(editor, world, narrowToOnClick: null);
    }
}
