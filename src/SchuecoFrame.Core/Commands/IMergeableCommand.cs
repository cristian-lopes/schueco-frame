namespace SchuecoFrame.Core.Commands;

/// <summary>
/// A command that can absorb a following command of the same kind, so that a burst of small
/// changes (e.g. holding an arrow key) becomes a single undo step.
/// </summary>
public interface IMergeableCommand : IUndoableCommand
{
    /// <summary>
    /// Tries to absorb <paramref name="next"/> (which has already been executed). Returns false
    /// when the commands are not compatible; in that case this command must stay unchanged.
    /// </summary>
    bool TryMerge(IUndoableCommand next);
}
