# Schüco Frame

A simple Windows desktop editor for 2D geometric shapes. You can create rectangles and circles on a workspace, then select, move, resize, edit and delete them. Every change can be undone.

## Features

- Create rectangles and circles from the toolbar.
- Select objects with a click, with Ctrl + Click (multi-selection), by dragging a selection area, or in the object list.
- Move objects by dragging them or with the arrow keys.
- Resize objects with the handles around the selection. Circles always stay round.
- Edit name, position and size in the Properties panel. The workspace updates immediately.
- Object list kept in sync with the workspace, in both directions.
- Undo / redo for create, move, resize, property changes and delete.
- Optional background grid.

### Mouse and keyboard

| Action | Result |
|---|---|
| Click / Ctrl + Click | Select / add or remove from selection |
| Drag on empty space | Select every object touched by the area |
| Drag an object / a handle | Move / resize |
| Arrow keys (Shift = 10 units) | Move the selection |
| Delete | Delete the selection |
| Ctrl + Z / Ctrl + Y | Undo / redo |
| Ctrl + A | Select all |
| Esc | Cancel the current drag or clear the selection |
| F1 | About |

## Getting started

Requirements: Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/SchuecoFrame.App    # start the application
dotnet test                                  # run the unit tests
```

Or open `SchuecoFrame.slnx` in Visual Studio and start `SchuecoFrame.App`.

## Architecture

- **.NET 10**, C#, nullable reference types enabled, builds with no warnings.
- **Windows Forms** desktop application. The brief suggested WPF; Windows Forms was chosen because the workspace is drawn by a custom control (GDI+), which gives full control over drawing and hit testing, and because the built-in `PropertyGrid` covers the properties panel. The UI layer is kept thin, so it could be replaced by WPF without changing the core.

### Projects

| Project | Type | Responsibility |
|---|---|---|
| `SchuecoFrame.Core` | Class library | Shapes, document, selection, undo/redo and editing rules. No UI dependency. |
| `SchuecoFrame.App` | Windows Forms app | Main window, workspace control, rendering, mouse and keyboard input. |
| `SchuecoFrame.Core.Tests` | xUnit tests | Unit tests for the core (91 tests). |

### Patterns

- **Command pattern for undo/redo.** Every change is a command (`AddShapeCommand`, `MoveShapesCommand`, `ResizeShapeCommand`, `ChangePropertyCommand`, `DeleteShapesCommand`) with `Execute` and `Undo`, managed by an `UndoRedoManager` with an undo stack and a redo stack. Commands store the old and new values, so a drag can update the shape live and be recorded as one step when the mouse is released.
- **Observer.** Shapes implement `INotifyPropertyChanged`, and the document and selection raise events. The workspace, the object list and the properties panel only listen to these events, so they always show the same state without knowing about each other.
- **Thin view / MVP-style separation.** The closest description is MVP: the form forwards user actions to `DrawingEditor` (an application service in the core) and refreshes itself from model events. No editing logic lives in the forms.
- **Adapter.** The properties panel edits small adapter classes instead of the shapes directly. The adapters turn each edit into a command, so property changes are undoable.

### Good practices

- Core independent from the UI, so the editing logic is fully unit tested.
- Validation inside the domain (for example, sizes must be at least 1). Invalid values are rejected and not recorded in the history.
- Small immutable value types (`Point2D`, `Rect2D`) for geometry.
- Coordinates are kept in world units and converted to screen units in one place (`Viewport`).
- Injected clock (`TimeProvider`) so time-based behavior is testable.
- Consistent code style through `.editorconfig`.

## Known limitations

- Drawings are not saved to a file.
- The properties panel edits one object at a time.

---

Developed by [Cristian Lopes](https://cristianlopes.net) &nbsp;<img src="https://flagcdn.com/20x15/de.png" width="20" height="15" alt="Germany"> <img src="https://flagcdn.com/20x15/pt.png" width="20" height="15" alt="Portugal"> <img src="https://flagcdn.com/20x15/br.png" width="20" height="15" alt="Brazil">
