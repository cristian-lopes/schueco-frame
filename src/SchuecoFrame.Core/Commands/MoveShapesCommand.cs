using SchuecoFrame.Core.Geometry;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Commands;

/// <summary>
/// Moves one or more shapes. Positions are absolute (from/to), so a drag in the workspace can
/// move the shapes live and record a single command on mouse-up.
/// Consecutive moves of the same shapes can be merged (keyboard nudging).
/// </summary>
public sealed class MoveShapesCommand : IMergeableCommand
{
    private readonly List<ShapeMove> _moves;

    public MoveShapesCommand(IEnumerable<ShapeMove> moves)
    {
        _moves = moves?.ToList() ?? throw new ArgumentNullException(nameof(moves));
        if (_moves.Count == 0) throw new ArgumentException("At least one move is required.", nameof(moves));
    }

    public MoveShapesCommand(Shape shape, Point2D from, Point2D to) : this([new ShapeMove(shape, from, to)])
    {
    }

    /// <summary>Convenience factory: moves all shapes by the same offset from their current positions.</summary>
    public static MoveShapesCommand By(IEnumerable<Shape> shapes, Vector2D offset) =>
        new(shapes.Select(s => new ShapeMove(s, s.Position, s.Position + offset)));

    public IReadOnlyList<ShapeMove> Moves => _moves;

    public string Description => _moves.Count == 1 ? $"Move {_moves[0].Shape.Name}" : $"Move {_moves.Count} objects";

    public void Execute()
    {
        foreach (var m in _moves) m.Shape.Position = m.To;
    }

    public void Undo()
    {
        foreach (var m in _moves) m.Shape.Position = m.From;
    }

    /// <summary>
    /// Merges a following move of exactly the same shapes that continues where this one ended:
    /// the result goes from this command's origins to the other command's destinations.
    /// </summary>
    public bool TryMerge(IUndoableCommand next)
    {
        if (next is not MoveShapesCommand other || other._moves.Count != _moves.Count) return false;

        for (var i = 0; i < _moves.Count; i++)
        {
            if (!ReferenceEquals(_moves[i].Shape, other._moves[i].Shape) || _moves[i].To != other._moves[i].From)
                return false;
        }

        for (var i = 0; i < _moves.Count; i++)
            _moves[i] = _moves[i] with { To = other._moves[i].To };
        return true;
    }
}

public sealed record ShapeMove(Shape Shape, Point2D From, Point2D To);
