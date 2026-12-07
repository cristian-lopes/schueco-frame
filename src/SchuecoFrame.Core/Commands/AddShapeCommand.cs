using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Commands;

/// <summary>Adds a shape to the document (create object, paste).</summary>
public sealed class AddShapeCommand(ShapeDocument document, Shape shape) : IUndoableCommand
{
    private readonly ShapeDocument _document = document ?? throw new ArgumentNullException(nameof(document));

    public Shape Shape { get; } = shape ?? throw new ArgumentNullException(nameof(shape));

    public string Description => $"Create {Shape.Name}";

    public void Execute()
    {
        if (!_document.Contains(Shape)) _document.Add(Shape);
    }

    public void Undo() => _document.Remove(Shape);
}
