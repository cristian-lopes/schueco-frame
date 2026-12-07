using SchuecoFrame.App.Controls;
using SchuecoFrame.App.PropertyEditing;
using SchuecoFrame.Core.Document;
using SchuecoFrame.Core.Editing;
using SchuecoFrame.Core.Shapes;

namespace SchuecoFrame.App;

/// <summary>
/// Main window. It is a thin view: user actions are forwarded to <see cref="DrawingEditor"/>,
/// and the UI is refreshed from the model events. No editing logic lives here.
/// </summary>
public partial class MainForm : Form
{
    private readonly DrawingEditor _editor = new();

    /// <summary>
    /// True while the form itself is pushing state between the selection model and the list,
    /// so that the resulting ListBox/SelectionModel events are not echoed back (no feedback loop).
    /// </summary>
    private bool _syncingSelection;

    private bool _propertyRefreshPending;

    public MainForm()
    {
        InitializeComponent();

        workspace.Editor = _editor;
        workspace.Viewport.Changed += (_, _) => UpdateZoomStatus();

        _editor.Document.ShapesChanged += Document_ShapesChanged;
        _editor.Document.ShapePropertyChanged += Document_ShapePropertyChanged;
        _editor.Selection.SelectionChanged += Selection_SelectionChanged;
        _editor.History.StateChanged += (_, _) => UpdateHistoryState();

        UpdateHistoryState();
        UpdateSelectionState();
        UpdatePropertyPanel();
        UpdateObjectCount();
        UpdateZoomStatus();

        // Keyboard shortcuts (arrows, Escape) target the workspace right from the start.
        ActiveControl = workspace;

        UpdateFlagIcons();
    }

    // ---- Footer credit -------------------------------------------------------------------

    private const string AuthorUrl = "https://cristianlopes.net";

    private void LnkAuthor_Click(object? sender, EventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(AuthorUrl) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(this, $"Could not open {AuthorUrl}.\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        UpdateFlagIcons(); // fonts were rescaled: regenerate the flags at the new line height
    }

    /// <summary>Draws the flags at roughly the cap height of the status bar text, so they sit on the text line.</summary>
    private void UpdateFlagIcons()
    {
        var height = Math.Max(8, (int)Math.Round(statusStrip.Font.Height * 0.72));
        SetFlag(lblFlagGermany, Rendering.FlagIcons.Germany(height));
        SetFlag(lblFlagPortugal, Rendering.FlagIcons.Portugal(height));
        SetFlag(lblFlagBrazil, Rendering.FlagIcons.Brazil(height));

        static void SetFlag(ToolStripStatusLabel label, Bitmap flag)
        {
            var old = label.Image;
            label.Image = flag;
            old?.Dispose();
        }
    }

    // ---- Keyboard shortcuts --------------------------------------------------------------

    /// <summary>
    /// Application-wide shortcuts. They are disabled while the property panel has the focus, so that
    /// text editing there keeps its own Ctrl+Z, Ctrl+A and Delete, and during a mouse gesture, so
    /// that the document cannot change under a drag.
    /// Arrow keys and Escape are handled by the workspace itself.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!propertyGrid.ContainsFocus && !workspace.IsInteracting)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.Z:
                    _editor.Undo();
                    return true;
                case Keys.Control | Keys.Y:
                case Keys.Control | Keys.Shift | Keys.Z:
                    _editor.Redo();
                    return true;
                case Keys.Control | Keys.A:
                    _editor.SelectAll();
                    return true;
                case Keys.Delete:
                    _editor.DeleteSelection();
                    return true;
            }
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ---- Toolbar -------------------------------------------------------------------------

    private void BtnRectangle_Click(object? sender, EventArgs e) => _editor.CreateRectangle(workspace.VisibleCenter);

    private void BtnCircle_Click(object? sender, EventArgs e) => _editor.CreateCircle(workspace.VisibleCenter);

    private void BtnDelete_Click(object? sender, EventArgs e) => _editor.DeleteSelection();

    private void BtnUndo_Click(object? sender, EventArgs e) => _editor.Undo();

    private void BtnRedo_Click(object? sender, EventArgs e) => _editor.Redo();

    private void BtnGrid_CheckedChanged(object? sender, EventArgs e) => workspace.ShowGrid = btnGrid.Checked;

    // ---- Model -> object list ------------------------------------------------------------

    private void Document_ShapesChanged(object? sender, ShapeCollectionChangedEventArgs e)
    {
        // The list mirrors the document order, so the event index maps 1:1 to the list index.
        RunSyncingSelection(() =>
        {
            if (e.Change == ShapeCollectionChange.Added)
                lstObjects.Items.Insert(e.Index, e.Shape);
            else
                lstObjects.Items.RemoveAt(e.Index);
        });

        UpdateObjectCount();
    }

    private void Document_ShapePropertyChanged(object? sender, ShapePropertyChangedEventArgs e)
    {
        // The panel must reflect changes made elsewhere too (dragging, resizing, undo/redo).
        if (propertyGrid.SelectedObject is ShapeProperties shown && ReferenceEquals(shown.Shape, e.Shape))
            SchedulePropertyGridRefresh();

        if (e.PropertyName != nameof(Shape.Name)) return;

        // ListBox caches item text; re-assigning the item forces it to call ToString() again.
        // Re-assigning also drops the item's selected state, so it is restored afterwards.
        var index = _editor.Document.IndexOf(e.Shape);
        if (index >= 0)
        {
            RunSyncingSelection(() =>
            {
                lstObjects.Items[index] = e.Shape;
                lstObjects.SetSelected(index, _editor.Selection.IsSelected(e.Shape));
            });
        }
        UpdateSelectionState();
    }

    // ---- Selection sync: model <-> list ----------------------------------------------------

    private void Selection_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_syncingSelection) RunSyncingSelection(PushSelectionToList);
        UpdateSelectionState();
        UpdatePropertyPanel();
    }

    // ---- Property panel ------------------------------------------------------------------

    /// <summary>
    /// The panel edits exactly one object. For a multi-selection it stays empty: editing a shared
    /// X on several objects would need one composite undo step, which PropertyGrid does not expose
    /// a clean hook for (documented as a possible improvement).
    /// </summary>
    private void UpdatePropertyPanel()
    {
        var selection = _editor.Selection;
        var target = selection.Count == 1 ? selection.Primary : null;

        if (propertyGrid.SelectedObject is ShapeProperties shown && ReferenceEquals(shown.Shape, target)) return;

        propertyGrid.SelectedObject = target is null ? null : ShapeProperties.For(_editor, target);
        lblPropertiesHeader.Text = selection.Count switch
        {
            0 => "Properties",
            1 => $"Properties: {target!.Kind}",
            _ => $"Properties: {selection.Count} objects (select one to edit)",
        };
    }

    /// <summary>
    /// Coalesces refreshes: while dragging, a shape raises many change notifications per frame,
    /// but the grid only needs to be refreshed once per message loop iteration.
    /// </summary>
    private void SchedulePropertyGridRefresh()
    {
        if (_propertyRefreshPending || !IsHandleCreated) return;
        _propertyRefreshPending = true;
        BeginInvoke(() =>
        {
            _propertyRefreshPending = false;
            propertyGrid.Refresh();
        });
    }

    private void LstObjects_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_syncingSelection) return;
        RunSyncingSelection(() => _editor.Selection.SelectMany(lstObjects.SelectedItems.Cast<Shape>()));
    }

    private void PushSelectionToList()
    {
        lstObjects.BeginUpdate();
        try
        {
            // List indices (not document indices) on purpose: during a delete, the selection model is
            // notified before this form, so the list may still contain the shape being removed.
            lstObjects.ClearSelected();
            foreach (var shape in _editor.Selection.SelectedShapes)
            {
                var index = lstObjects.Items.IndexOf(shape);
                if (index >= 0) lstObjects.SetSelected(index, true);
            }

            // Make sure the primary selected object is visible in the list.
            if (_editor.Selection.Primary is { } primary)
                EnsureListItemVisible(lstObjects.Items.IndexOf(primary));
        }
        finally
        {
            lstObjects.EndUpdate();
        }
    }

    private void EnsureListItemVisible(int index)
    {
        if (index < 0 || lstObjects.ItemHeight <= 0) return;
        var visibleCount = Math.Max(1, lstObjects.ClientSize.Height / lstObjects.ItemHeight);
        if (index < lstObjects.TopIndex)
            lstObjects.TopIndex = index;
        else if (index >= lstObjects.TopIndex + visibleCount)
            lstObjects.TopIndex = index - visibleCount + 1;
    }

    private void RunSyncingSelection(Action action)
    {
        var wasSyncing = _syncingSelection;
        _syncingSelection = true;
        try
        {
            action();
        }
        finally
        {
            _syncingSelection = wasSyncing;
        }
    }

    // ---- Status / command state ----------------------------------------------------------

    private void UpdateHistoryState()
    {
        var history = _editor.History;
        btnUndo.Enabled = history.CanUndo;
        btnRedo.Enabled = history.CanRedo;
        btnUndo.ToolTipText = history.CanUndo ? $"Undo {history.UndoDescription} (Ctrl+Z)" : "Nothing to undo";
        btnRedo.ToolTipText = history.CanRedo ? $"Redo {history.RedoDescription} (Ctrl+Y)" : "Nothing to redo";
    }

    private void UpdateSelectionState()
    {
        var selection = _editor.Selection;
        btnDelete.Enabled = !selection.IsEmpty;
        lblSelection.Text = selection.Count switch
        {
            0 => "No selection",
            1 => $"Selected: {selection.Primary}",
            _ => $"{selection.Count} objects selected",
        };
    }

    private void UpdateObjectCount() =>
        lblObjectCount.Text = _editor.Document.Count == 1 ? "1 object" : $"{_editor.Document.Count} objects";

    private void UpdateZoomStatus() => lblZoom.Text = $"Zoom {workspace.Viewport.Zoom:P0}";

    private void Workspace_WorldMouseMove(object? sender, WorldPointEventArgs e) =>
        lblPosition.Text = $"X: {e.Point.X:0}   Y: {e.Point.Y:0}";
}
