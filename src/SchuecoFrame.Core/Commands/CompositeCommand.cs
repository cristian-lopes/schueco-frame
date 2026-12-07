namespace SchuecoFrame.Core.Commands;

/// <summary>
/// Groups several commands into a single undo step (multi-selection operations, paste of many objects...).
/// Undo runs the children in reverse order.
/// </summary>
public sealed class CompositeCommand : IUndoableCommand
{
    private readonly List<IUndoableCommand> _commands;

    public CompositeCommand(string description, IEnumerable<IUndoableCommand> commands)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        Description = description;
        _commands = commands?.ToList() ?? throw new ArgumentNullException(nameof(commands));
    }

    public string Description { get; }

    public IReadOnlyList<IUndoableCommand> Commands => _commands;

    public void Execute()
    {
        var executed = 0;
        try
        {
            foreach (var c in _commands)
            {
                c.Execute();
                executed++;
            }
        }
        catch
        {
            // Roll back the children that already ran, so a failure leaves the document unchanged.
            for (var i = executed - 1; i >= 0; i--) _commands[i].Undo();
            throw;
        }
    }

    public void Undo()
    {
        for (var i = _commands.Count - 1; i >= 0; i--) _commands[i].Undo();
    }
}
