namespace SchuecoFrame.Core.Commands;

/// <summary>
/// A reversible change to the document (Command pattern).
/// <para>
/// Commands store <b>absolute</b> before/after state instead of deltas. That makes
/// <see cref="Execute"/> idempotent, which is what allows interactive gestures (dragging, typing in the
/// property panel) to change the model live and only record the command when the gesture ends:
/// executing it again simply re-applies the final state.
/// </para>
/// </summary>
public interface IUndoableCommand
{
    /// <summary>Human readable description, e.g. "Move Rectangle 1" (shown as "Undo Move Rectangle 1").</summary>
    string Description { get; }

    void Execute();

    void Undo();
}
