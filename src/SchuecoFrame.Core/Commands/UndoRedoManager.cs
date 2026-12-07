namespace SchuecoFrame.Core.Commands;

/// <summary>
/// Executes commands and keeps the undo/redo history (two stacks).
/// Executing a new command clears the redo history, as in every mainstream editor.
/// </summary>
public sealed class UndoRedoManager
{
    private readonly LinkedList<IUndoableCommand> _undo = new(); // last = most recent
    private readonly Stack<IUndoableCommand> _redo = new();

    /// <param name="capacity">Maximum number of undo steps kept (0 = unlimited). Oldest steps are dropped first.</param>
    public UndoRedoManager(int capacity = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        Capacity = capacity;
    }

    /// <summary>Raised whenever <see cref="CanUndo"/>, <see cref="CanRedo"/> or the descriptions may have changed.</summary>
    public event EventHandler? StateChanged;

    public int Capacity { get; }

    public bool CanUndo => _undo.Count > 0;

    public bool CanRedo => _redo.Count > 0;

    public string? UndoDescription => _undo.Last?.Value.Description;

    public string? RedoDescription => _redo.TryPeek(out var c) ? c.Description : null;

    public int UndoCount => _undo.Count;

    public int RedoCount => _redo.Count;

    /// <summary>
    /// Executes the command and records it. If <see cref="IUndoableCommand.Execute"/> throws,
    /// nothing is recorded and the exception propagates.
    /// </summary>
    public void Execute(IUndoableCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        command.Execute();

        _undo.AddLast(command);
        if (Capacity > 0 && _undo.Count > Capacity) _undo.RemoveFirst();
        _redo.Clear();
        OnStateChanged();
    }

    public bool Undo()
    {
        if (_undo.Last is not { } node) return false;
        node.Value.Undo();
        _undo.RemoveLast();
        _redo.Push(node.Value);
        OnStateChanged();
        return true;
    }

    public bool Redo()
    {
        if (!_redo.TryPeek(out var command)) return false;
        command.Execute();
        _redo.Pop();
        _undo.AddLast(command);
        OnStateChanged();
        return true;
    }

    public void Clear()
    {
        _undo.Clear();
        _redo.Clear();
        OnStateChanged();
    }

    private void OnStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}
