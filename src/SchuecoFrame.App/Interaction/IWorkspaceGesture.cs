using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.App.Interaction;

/// <summary>
/// A mouse interaction that starts on mouse-down and ends on mouse-up (rubber-band selection,
/// and in the next steps move and resize).
/// <para>
/// Each gesture is a small object with its own state, so the workspace control only routes mouse
/// events to the active gesture instead of growing a big state machine of flags.
/// </para>
/// </summary>
internal interface IWorkspaceGesture
{
    /// <summary>Called on mouse move, only after the pointer has moved past the system drag threshold.</summary>
    void Drag(Point2D world);

    /// <summary>Called on mouse-up. <paramref name="dragged"/> is false for a simple click.</summary>
    void Complete(Point2D world, bool dragged);

    /// <summary>Called when the gesture is aborted (Escape, mouse capture lost). Must restore the previous state.</summary>
    void Cancel();

    /// <summary>Draws transient feedback (e.g. the rubber band) on top of the shapes.</summary>
    void Paint(Graphics g, Viewport viewport)
    {
    }
}
