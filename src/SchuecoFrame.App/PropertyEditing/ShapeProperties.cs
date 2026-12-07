using System.ComponentModel;
using SchuecoFrame.Core.Commands;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App.PropertyEditing;

/// <summary>
/// What the property panel (PropertyGrid) edits: an adapter around a <see cref="Shape"/>.
/// <para>
/// Why an adapter instead of giving the Shape to the PropertyGrid directly:
/// <list type="bullet">
///   <item>every setter goes through a <see cref="ChangePropertyCommand"/>, so each edit is undoable
///         without hooking PropertyGrid events;</item>
///   <item>presentation metadata (categories, display names, descriptions, read-only Id) stays in
///         the UI layer and the Core remains free of UI concerns;</item>
///   <item>only the properties the user should edit are exposed (no Bounds, Position...).</item>
/// </list>
/// </para>
/// Invalid values are rejected by the shape's own validation; the PropertyGrid shows the error
/// message and nothing is recorded in the history.
/// </summary>
public abstract class ShapeProperties
{
    private const string General = "General";
    protected const string PositionCategory = "Position";
    protected const string SizeCategory = "Size";

    private readonly DrawingEditor _editor;

    protected ShapeProperties(DrawingEditor editor, Shape shape)
    {
        _editor = editor;
        Shape = shape;
    }

    public static ShapeProperties For(DrawingEditor editor, Shape shape) => shape switch
    {
        RectangleShape rectangle => new RectangleProperties(editor, rectangle),
        CircleShape circle => new CircleProperties(editor, circle),
        _ => throw new NotSupportedException($"No property adapter for {shape.GetType().Name}."),
    };

    [Browsable(false)]
    public Shape Shape { get; }

    [Category(General)]
    [DisplayName("ID")]
    [Description("Unique identifier of the object (read-only).")]
    public Guid Id => Shape.Id;

    [Category(General)]
    [DisplayName("Type")]
    [Description("Kind of geometric object.")]
    public string Kind => Shape.Kind.ToString();

    [Category(General)]
    [Description("Display name of the object, shown in the object list and in the workspace.")]
    public string Name
    {
        get => Shape.Name;
        set => Change(nameof(Shape.Name), Shape.Name, value);
    }

    [Category(PositionCategory)]
    [Description("Horizontal position.")]
    public virtual double X
    {
        get => Shape.X;
        set => Change(nameof(Shape.X), Shape.X, value);
    }

    [Category(PositionCategory)]
    [Description("Vertical position.")]
    public virtual double Y
    {
        get => Shape.Y;
        set => Change(nameof(Shape.Y), Shape.Y, value);
    }

    /// <summary>Records the change as an undoable command. No-op edits do not create history entries.</summary>
    protected void Change<T>(string propertyName, T currentValue, T newValue)
    {
        if (EqualityComparer<T>.Default.Equals(currentValue, newValue)) return;
        _editor.Execute(new ChangePropertyCommand(Shape, propertyName, currentValue, newValue));
    }
}

public sealed class RectangleProperties(DrawingEditor editor, RectangleShape rectangle) : ShapeProperties(editor, rectangle)
{
    [Description("X of the top-left corner.")]
    public override double X
    {
        get => base.X;
        set => base.X = value;
    }

    [Description("Y of the top-left corner.")]
    public override double Y
    {
        get => base.Y;
        set => base.Y = value;
    }

    [Category(SizeCategory)]
    [Description("Width of the rectangle (minimum 1).")]
    public double Width
    {
        get => rectangle.Width;
        set => Change(nameof(RectangleShape.Width), rectangle.Width, value);
    }

    [Category(SizeCategory)]
    [Description("Height of the rectangle (minimum 1).")]
    public double Height
    {
        get => rectangle.Height;
        set => Change(nameof(RectangleShape.Height), rectangle.Height, value);
    }
}

public sealed class CircleProperties(DrawingEditor editor, CircleShape circle) : ShapeProperties(editor, circle)
{
    [Description("X of the center of the circle.")]
    public override double X
    {
        get => base.X;
        set => base.X = value;
    }

    [Description("Y of the center of the circle.")]
    public override double Y
    {
        get => base.Y;
        set => base.Y = value;
    }

    [Category(SizeCategory)]
    [Description("Radius of the circle (minimum 1).")]
    public double Radius
    {
        get => circle.Radius;
        set => Change(nameof(CircleShape.Radius), circle.Radius, value);
    }
}
