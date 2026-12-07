using Microsoft.Extensions.Time.Testing;
using SchuecoFrame.Core.Commands;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Geometry;

namespace SchuecoFrame.Core.Tests.Editing;

public class NudgeTests
{
    private readonly FakeTimeProvider _clock = new();
    private readonly DrawingEditor _editor;

    public NudgeTests() => _editor = new DrawingEditor(timeProvider: _clock);

    [Fact]
    public void Nudge_moves_the_selection()
    {
        var rect = _editor.CreateRectangle(new Point2D(100, 100));
        var start = rect.Position;

        Assert.True(_editor.Nudge(new Vector2D(1, 0)));
        Assert.Equal(start + new Vector2D(1, 0), rect.Position);
    }

    [Fact]
    public void Nudge_without_selection_does_nothing()
    {
        _editor.CreateRectangle(new Point2D(100, 100));
        _editor.Selection.Clear();
        Assert.False(_editor.Nudge(new Vector2D(1, 0)));
        Assert.Equal(1, _editor.History.UndoCount);
    }

    [Fact]
    public void Rapid_nudges_are_merged_into_one_undo_step()
    {
        var rect = _editor.CreateRectangle(new Point2D(100, 100));
        var start = rect.Position;

        for (var i = 0; i < 10; i++)
        {
            _editor.Nudge(new Vector2D(1, 0));
            _clock.Advance(TimeSpan.FromMilliseconds(50));
        }
        _editor.Nudge(new Vector2D(0, 10));

        Assert.Equal(start + new Vector2D(10, 10), rect.Position);
        Assert.Equal(2, _editor.History.UndoCount); // create + one merged move

        _editor.Undo();
        Assert.Equal(start, rect.Position);

        _editor.Redo();
        Assert.Equal(start + new Vector2D(10, 10), rect.Position);
    }

    [Fact]
    public void Nudges_separated_by_a_pause_are_separate_steps()
    {
        var rect = _editor.CreateRectangle(new Point2D(100, 100));
        var start = rect.Position;

        _editor.Nudge(new Vector2D(1, 0));
        _clock.Advance(DrawingEditor.NudgeMergeWindow + TimeSpan.FromMilliseconds(1));
        _editor.Nudge(new Vector2D(1, 0));

        Assert.Equal(3, _editor.History.UndoCount);
        _editor.Undo();
        Assert.Equal(start + new Vector2D(1, 0), rect.Position);
    }

    [Fact]
    public void Nudge_after_another_command_starts_a_new_step()
    {
        var rect = _editor.CreateRectangle(new Point2D(100, 100));
        _editor.Nudge(new Vector2D(1, 0));
        _editor.Execute(new ChangePropertyCommand(rect, nameof(rect.Width), rect.Width, 200.0));
        _editor.Nudge(new Vector2D(1, 0));

        Assert.Equal(4, _editor.History.UndoCount);
    }

    [Fact]
    public void Nudge_after_undo_does_not_merge_into_the_undone_step()
    {
        var rect = _editor.CreateRectangle(new Point2D(100, 100));
        var start = rect.Position;
        _editor.Nudge(new Vector2D(5, 0));
        _editor.Undo();
        _editor.Nudge(new Vector2D(0, 5));

        Assert.Equal(start + new Vector2D(0, 5), rect.Position);
        _editor.Undo();
        Assert.Equal(start, rect.Position);
    }

    [Fact]
    public void Changing_the_selection_starts_a_new_step()
    {
        var a = _editor.CreateRectangle(new Point2D(100, 100));
        var b = _editor.CreateCircle(new Point2D(400, 400));
        _editor.Selection.Select(a);
        _editor.Nudge(new Vector2D(1, 0));
        _editor.Selection.Select(b);
        _editor.Nudge(new Vector2D(1, 0));

        Assert.Equal(4, _editor.History.UndoCount);
    }

    [Fact]
    public void SelectAll_selects_every_shape()
    {
        var a = _editor.CreateRectangle(new Point2D(100, 100));
        var b = _editor.CreateCircle(new Point2D(400, 400));
        _editor.Selection.Clear();
        _editor.SelectAll();
        Assert.Equal([a, b], _editor.Selection.SelectedShapes);
    }
}
