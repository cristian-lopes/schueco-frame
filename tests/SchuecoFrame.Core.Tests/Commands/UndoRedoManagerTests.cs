using SchuecoFrame.Core.Commands;

namespace SchuecoFrame.Core.Tests.Commands;

public class UndoRedoManagerTests
{
    private sealed class CounterCommand(List<int> state, int value) : IUndoableCommand
    {
        public string Description => $"Add {value}";
        public void Execute() => state.Add(value);
        public void Undo() => state.Remove(value);
    }

    private sealed class FailingCommand : IUndoableCommand
    {
        public string Description => "Fail";
        public void Execute() => throw new InvalidOperationException();
        public void Undo() { }
    }

    private readonly List<int> _state = [];
    private readonly UndoRedoManager _manager = new();

    [Fact]
    public void Initially_nothing_to_undo_or_redo()
    {
        Assert.False(_manager.CanUndo);
        Assert.False(_manager.CanRedo);
        Assert.False(_manager.Undo());
        Assert.False(_manager.Redo());
    }

    [Fact]
    public void Execute_undo_redo_roundtrip()
    {
        _manager.Execute(new CounterCommand(_state, 1));
        _manager.Execute(new CounterCommand(_state, 2));
        Assert.Equal([1, 2], _state);
        Assert.Equal("Add 2", _manager.UndoDescription);

        _manager.Undo();
        Assert.Equal([1], _state);
        Assert.Equal("Add 2", _manager.RedoDescription);

        _manager.Undo();
        Assert.Empty(_state);

        _manager.Redo();
        _manager.Redo();
        Assert.Equal([1, 2], _state);
        Assert.False(_manager.CanRedo);
    }

    [Fact]
    public void New_command_clears_redo_history()
    {
        _manager.Execute(new CounterCommand(_state, 1));
        _manager.Undo();
        _manager.Execute(new CounterCommand(_state, 2));
        Assert.False(_manager.CanRedo);
        Assert.Equal([2], _state);
    }

    [Fact]
    public void Failing_command_is_not_recorded()
    {
        _manager.Execute(new CounterCommand(_state, 1));
        _manager.Undo();
        Assert.Throws<InvalidOperationException>(() => _manager.Execute(new FailingCommand()));
        Assert.False(_manager.CanUndo);
        Assert.True(_manager.CanRedo); // redo history untouched by a failed command
    }

    [Fact]
    public void Capacity_drops_oldest_steps()
    {
        var manager = new UndoRedoManager(capacity: 2);
        manager.Execute(new CounterCommand(_state, 1));
        manager.Execute(new CounterCommand(_state, 2));
        manager.Execute(new CounterCommand(_state, 3));
        Assert.Equal(2, manager.UndoCount);
        manager.Undo();
        manager.Undo();
        Assert.False(manager.CanUndo);
        Assert.Equal([1], _state);
    }

    [Fact]
    public void StateChanged_is_raised_on_every_change()
    {
        var count = 0;
        _manager.StateChanged += (_, _) => count++;
        _manager.Execute(new CounterCommand(_state, 1));
        _manager.Undo();
        _manager.Redo();
        _manager.Clear();
        Assert.Equal(4, count);
    }

    private sealed class SumCommand(List<int> state, int value) : IMergeableCommand
    {
        public int Value { get; private set; } = value;
        public string Description => $"Sum {Value}";
        public void Execute() => state.Add(Value);
        public void Undo() => state.RemoveAll(_ => true);
        public bool TryMerge(IUndoableCommand next)
        {
            if (next is not SumCommand other) return false;
            Value += other.Value;
            return true;
        }
    }

    [Fact]
    public void Mergeable_command_absorbs_the_next_one_only_when_asked()
    {
        _manager.Execute(new SumCommand(_state, 1));
        _manager.Execute(new SumCommand(_state, 2), mergeWithPrevious: true);
        _manager.Execute(new SumCommand(_state, 3), mergeWithPrevious: false);

        Assert.Equal(2, _manager.UndoCount);
        _manager.Undo();
        Assert.Equal("Sum 3", _manager.RedoDescription);
        Assert.Equal("Sum 3", _manager.UndoDescription);
    }

    [Fact]
    public void Merge_is_refused_by_incompatible_commands()
    {
        _manager.Execute(new SumCommand(_state, 1));
        _manager.Execute(new CounterCommand(_state, 5), mergeWithPrevious: true);
        Assert.Equal(2, _manager.UndoCount);
    }
}
