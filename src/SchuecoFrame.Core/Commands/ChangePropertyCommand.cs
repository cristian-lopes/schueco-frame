using System.Reflection;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.Core.Commands;

/// <summary>
/// Changes a single property of a shape (e.g. from the property panel).
/// <para>
/// It is generic by property name so that any editable property of any shape type is undoable
/// without a dedicated command class. The property is resolved and the values are type-checked
/// in the constructor, so an invalid command fails early instead of during undo.
/// </para>
/// </summary>
public sealed class ChangePropertyCommand : IUndoableCommand
{
    private readonly PropertyInfo _property;

    public ChangePropertyCommand(Shape shape, string propertyName, object? oldValue, object? newValue)
    {
        Shape = shape ?? throw new ArgumentNullException(nameof(shape));
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);

        _property = shape.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)
            ?? throw new ArgumentException($"{shape.GetType().Name} has no property '{propertyName}'.", nameof(propertyName));
        if (!_property.CanWrite || _property.SetMethod?.IsPublic != true)
            throw new ArgumentException($"Property '{propertyName}' is read-only.", nameof(propertyName));

        OldValue = Coerce(oldValue, nameof(oldValue));
        NewValue = Coerce(newValue, nameof(newValue));

        // Captured now: after a rename, the description must still show the name the user knew.
        Description = $"Change {_property.Name} of {shape.Name}";
    }

    public Shape Shape { get; }
    public string PropertyName => _property.Name;
    public object? OldValue { get; }
    public object? NewValue { get; }

    public string Description { get; }

    public void Execute() => SetValue(NewValue);

    public void Undo() => SetValue(OldValue);

    private void SetValue(object? value)
    {
        try
        {
            _property.SetValue(Shape, value);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // Surface the shape's own validation error (e.g. ArgumentOutOfRangeException) instead of the reflection wrapper.
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(ex.InnerException);
        }
    }

    private object? Coerce(object? value, string paramName)
    {
        var type = _property.PropertyType;
        if (value is null)
        {
            return !type.IsValueType || Nullable.GetUnderlyingType(type) is not null
                ? null
                : throw new ArgumentException($"Property '{_property.Name}' does not accept null.", paramName);
        }
        if (type.IsInstanceOfType(value)) return value;
        try
        {
            return Convert.ChangeType(value, Nullable.GetUnderlyingType(type) ?? type, System.Globalization.CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
        {
            throw new ArgumentException($"Value '{value}' is not valid for property '{_property.Name}' ({type.Name}).", paramName, ex);
        }
    }
}
