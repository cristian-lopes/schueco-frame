using System.Reflection;
using SchuecoFrame.App.Rendering;

namespace SchuecoFrame.App;

/// <summary>
/// "About" dialog for end users: what the application is, what it can do and how to use it.
/// The layout (header, scrollable body, footer) comes from the designer; the body is built from
/// small content blocks so the text is easy to maintain and scales with the system DPI.
/// </summary>
public partial class AboutForm : Form
{
    private static readonly Color HeadingColor = Color.FromArgb(0, 90, 158);
    private static readonly Color KeyBackColor = Color.FromArgb(243, 245, 248);

    private readonly List<IDisposable> _ownedResources = [];
    private Font? _headingFont;
    private Font? _keyFont;

    public AboutForm()
    {
        InitializeComponent();

        var product = Application.ProductName ?? "Schueco Frame";
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        Text = $"About {product}";
        lblTitle.Text = product;
        lblVersion.Text = version is null ? string.Empty : $"Version {version.ToString(3)}";

        // Only the name is the link: "Developed by [Cristian Lopes]".
        lnkAuthor.Text = $"Developed by {ExternalLinks.AuthorName}";
        lnkAuthor.LinkArea = new LinkArea(lnkAuthor.Text.Length - ExternalLinks.AuthorName.Length, ExternalLinks.AuthorName.Length);

        Disposed += (_, _) => _ownedResources.ForEach(r => r.Dispose());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Built on load, after the form was scaled to the current DPI, so widths are final.
        _headingFont = Own(new Font(Font.FontFamily, Font.Size + 2.5f, FontStyle.Bold));
        _keyFont = Own(new Font(Font, FontStyle.Bold));

        BuildContent();
        AddFlags();
    }

    private void BuildContent()
    {
        pnlBody.SuspendLayout();

        AddHeading("What is it?", first: true);
        AddParagraph(
            "Schueco Frame is a lightweight desktop editor for drawing and arranging simple geometric " +
            "shapes on a two-dimensional workspace. Create rectangles and circles, place them precisely, " +
            "adjust their size and properties, and experiment freely: every change can be undone.");

        AddHeading("Features");
        AddBullets(
            "Create rectangles and circles with one click on the toolbar.",
            "Select objects with the mouse, in the Objects list, or by dragging a selection area.",
            "Move objects by dragging them or with the arrow keys.",
            "Resize objects with the handles around the selection. Circles always stay round.",
            "Edit name, position and size in the Properties panel. The workspace updates immediately.",
            "See all objects in the Objects list, always in sync with the workspace.",
            "Undo and redo every change: creating, moving, resizing, editing and deleting.",
            "Show or hide a background grid to help with alignment.");

        AddHeading("Mouse and keyboard");
        AddShortcutTable(
            ("Click", "Select an object"),
            ("Ctrl + Click", "Add an object to the selection, or remove it"),
            ("Drag on empty space", "Select every object touched by the area"),
            ("Drag an object", "Move the selected objects"),
            ("Drag a handle", "Resize the selected object"),
            ("Arrow keys", "Move the selection by 1 unit (with Shift: 10 units)"),
            ("Delete", "Delete the selected objects"),
            ("Ctrl + Z", "Undo"),
            ("Ctrl + Y", "Redo"),
            ("Ctrl + A", "Select all objects"),
            ("Esc", "Cancel the current drag, or clear the selection"),
            ("F1", "Show this window"));

        AddHeading("Good to know");
        AddBullets(
            "The position (X, Y) of a rectangle is its top-left corner; the position of a circle is its center.",
            "Width, height and radius must be at least 1. Invalid values are rejected and the previous value is kept.",
            "The Properties panel edits one object at a time. To change several objects together, select them and move them with the mouse or the arrow keys.",
            "Drawings are not saved to a file: they exist while the application is open.");

        // FlowLayoutPanel ignores its bottom padding when computing the scroll range,
        // so a spacer keeps the last line from ending flush against the footer.
        pnlBody.Controls.Add(new Panel { Size = new Size(1, LogicalToDeviceUnits(16)), Margin = Padding.Empty });

        pnlBody.ResumeLayout(true);
    }

    // ---- Content blocks -----------------------------------------------------------------------

    /// <summary>Usable width inside the body, leaving room for the vertical scroll bar.</summary>
    private int ContentWidth => pnlBody.ClientSize.Width - pnlBody.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth;

    private void AddHeading(string text, bool first = false) => pnlBody.Controls.Add(new Label
    {
        Text = text,
        AutoSize = true,
        Font = _headingFont,
        ForeColor = HeadingColor,
        Margin = new Padding(0, first ? 0 : LogicalToDeviceUnits(16), 0, LogicalToDeviceUnits(6)),
    });

    private void AddParagraph(string text) => pnlBody.Controls.Add(WrappingLabel(text, ContentWidth));

    private void AddBullets(params string[] items)
    {
        var bulletWidth = LogicalToDeviceUnits(18);
        var table = NewTable(ContentWidth, bulletWidth);
        foreach (var item in items)
        {
            table.Controls.Add(new Label { Text = "•", AutoSize = true, Margin = new Padding(LogicalToDeviceUnits(4), 0, 0, LogicalToDeviceUnits(4)) });
            table.Controls.Add(WrappingLabel(item, ContentWidth - bulletWidth, bottom: LogicalToDeviceUnits(4)));
        }
        pnlBody.Controls.Add(table);
    }

    private void AddShortcutTable(params (string Keys, string Action)[] rows)
    {
        var keysWidth = LogicalToDeviceUnits(170);
        var table = NewTable(ContentWidth, keysWidth);
        var cellPadding = new Padding(LogicalToDeviceUnits(6), LogicalToDeviceUnits(4), LogicalToDeviceUnits(6), LogicalToDeviceUnits(4));

        for (var i = 0; i < rows.Count(); i++)
        {
            var back = i % 2 == 0 ? KeyBackColor : Color.White;
            table.Controls.Add(new Label
            {
                Text = rows[i].Keys,
                Font = _keyFont,
                AutoSize = false,
                Dock = DockStyle.Fill,
                BackColor = back,
                Padding = cellPadding,
                Margin = Padding.Empty,
                TextAlign = ContentAlignment.MiddleLeft,
            });
            var action = WrappingLabel(rows[i].Action, ContentWidth - keysWidth);
            action.BackColor = back;
            action.Padding = cellPadding;
            action.Margin = Padding.Empty;
            action.Dock = DockStyle.Fill;
            table.Controls.Add(action);
        }
        pnlBody.Controls.Add(table);
    }

    private static TableLayoutPanel NewTable(int width, int firstColumnWidth)
    {
        var table = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = width,
            Margin = Padding.Empty,
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, firstColumnWidth));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, width - firstColumnWidth));
        return table;
    }

    private static Label WrappingLabel(string text, int maxWidth, int bottom = 0) => new()
    {
        Text = text,
        AutoSize = true,
        MaximumSize = new Size(maxWidth, 0),
        Margin = new Padding(0, 0, 0, bottom),
    };

    // ---- Footer ---------------------------------------------------------------------------------

    private void AddFlags()
    {
        var height = Math.Max(8, (int)Math.Round(lnkAuthor.Font.Height * 0.72));
        foreach (var (flag, name) in new[]
                 {
                     (FlagIcons.Germany(height), "Deutschland"),
                     (FlagIcons.Portugal(height), "Portugal"),
                     (FlagIcons.Brazil(height), "Brasil"),
                 })
        {
            Own(flag);
            var box = new PictureBox
            {
                Image = flag,
                SizeMode = PictureBoxSizeMode.AutoSize,
                Margin = new Padding(LogicalToDeviceUnits(3), (lnkAuthor.Height - height) / 2 + lnkAuthor.Margin.Top, 0, 0),
                AccessibleName = name,
            };
            flowCredit.Controls.Add(box);
        }
    }

    private void LnkAuthor_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) =>
        ExternalLinks.Open(this, ExternalLinks.AuthorUrl);

    private T Own<T>(T resource) where T : IDisposable
    {
        _ownedResources.Add(resource);
        return resource;
    }
}
