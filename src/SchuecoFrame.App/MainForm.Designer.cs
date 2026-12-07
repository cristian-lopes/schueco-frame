namespace SchuecoFrame.App
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            toolStrip = new ToolStrip();
            btnRectangle = new ToolStripButton();
            btnCircle = new ToolStripButton();
            sepCreate = new ToolStripSeparator();
            btnDelete = new ToolStripButton();
            sepEdit = new ToolStripSeparator();
            btnUndo = new ToolStripButton();
            btnRedo = new ToolStripButton();
            sepHistory = new ToolStripSeparator();
            btnGrid = new ToolStripButton();
            btnAbout = new ToolStripButton();
            statusStrip = new StatusStrip();
            lblPosition = new ToolStripStatusLabel();
            lblSelection = new ToolStripStatusLabel();
            lblObjectCount = new ToolStripStatusLabel();
            lblZoom = new ToolStripStatusLabel();
            lblPoweredBy = new ToolStripStatusLabel();
            lnkAuthor = new ToolStripStatusLabel();
            lblFlagGermany = new ToolStripStatusLabel();
            lblFlagPortugal = new ToolStripStatusLabel();
            lblFlagBrazil = new ToolStripStatusLabel();
            splitMain = new SplitContainer();
            lstObjects = new ListBox();
            lblObjectsHeader = new Label();
            splitRight = new SplitContainer();
            workspace = new SchuecoFrame.App.Controls.WorkspaceControl();
            propertyGrid = new PropertyGrid();
            lblPropertiesHeader = new Label();
            toolStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitRight).BeginInit();
            splitRight.Panel1.SuspendLayout();
            splitRight.Panel2.SuspendLayout();
            splitRight.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip
            // 
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.ImageScalingSize = new Size(20, 20);
            toolStrip.Items.AddRange(new ToolStripItem[] { btnRectangle, btnCircle, sepCreate, btnDelete, sepEdit, btnUndo, btnRedo, sepHistory, btnGrid, btnAbout });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Padding = new Padding(6, 2, 6, 2);
            toolStrip.Size = new Size(1280, 29);
            toolStrip.TabIndex = 0;
            // 
            // btnRectangle
            // 
            btnRectangle.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(88, 22);
            btnRectangle.Text = "▭  Rectangle";
            btnRectangle.ToolTipText = "Create a new rectangle";
            btnRectangle.Click += BtnRectangle_Click;
            // 
            // btnCircle
            // 
            btnCircle.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(64, 22);
            btnCircle.Text = "◯  Circle";
            btnCircle.ToolTipText = "Create a new circle";
            btnCircle.Click += BtnCircle_Click;
            // 
            // sepCreate
            // 
            sepCreate.Name = "sepCreate";
            sepCreate.Size = new Size(6, 25);
            // 
            // btnDelete
            // 
            btnDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(64, 22);
            btnDelete.Text = "✕  Delete";
            btnDelete.ToolTipText = "Delete the selected objects (Del)";
            btnDelete.Click += BtnDelete_Click;
            // 
            // sepEdit
            // 
            sepEdit.Name = "sepEdit";
            sepEdit.Size = new Size(6, 25);
            // 
            // btnUndo
            // 
            btnUndo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(58, 22);
            btnUndo.Text = "↶  Undo";
            btnUndo.Click += BtnUndo_Click;
            // 
            // btnRedo
            // 
            btnRedo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRedo.Name = "btnRedo";
            btnRedo.Size = new Size(56, 22);
            btnRedo.Text = "↷  Redo";
            btnRedo.Click += BtnRedo_Click;
            // 
            // sepHistory
            // 
            sepHistory.Name = "sepHistory";
            sepHistory.Size = new Size(6, 25);
            // 
            // btnGrid
            // 
            btnGrid.Checked = true;
            btnGrid.CheckOnClick = true;
            btnGrid.CheckState = CheckState.Checked;
            btnGrid.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnGrid.Name = "btnGrid";
            btnGrid.Size = new Size(48, 22);
            btnGrid.Text = "#  Grid";
            btnGrid.ToolTipText = "Show or hide the grid";
            btnGrid.CheckedChanged += BtnGrid_CheckedChanged;
            // 
            // btnAbout
            // 
            btnAbout.Alignment = ToolStripItemAlignment.Right;
            btnAbout.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(56, 22);
            btnAbout.Text = "ⓘ  About";
            btnAbout.ToolTipText = "About this application (F1)";
            btnAbout.Click += BtnAbout_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblPosition, lblSelection, lblObjectCount, lblZoom, lblPoweredBy, lnkAuthor, lblFlagGermany, lblFlagPortugal, lblFlagBrazil });
            statusStrip.ShowItemToolTips = true;
            statusStrip.Location = new Point(0, 778);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1280, 22);
            statusStrip.TabIndex = 2;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = false;
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(140, 17);
            lblPosition.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSelection
            // 
            lblSelection.Name = "lblSelection";
            lblSelection.Size = new Size(1000, 17);
            lblSelection.Spring = true;
            lblSelection.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblObjectCount
            // 
            lblObjectCount.Name = "lblObjectCount";
            lblObjectCount.Size = new Size(60, 17);
            // 
            // lblZoom
            // 
            lblZoom.Name = "lblZoom";
            lblZoom.Size = new Size(65, 17);
            // 
            // lblPoweredBy
            // 
            lblPoweredBy.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblPoweredBy.BorderStyle = Border3DStyle.Etched;
            lblPoweredBy.ForeColor = SystemColors.GrayText;
            lblPoweredBy.Margin = new Padding(8, 3, 0, 2);
            lblPoweredBy.Name = "lblPoweredBy";
            lblPoweredBy.Padding = new Padding(6, 0, 0, 0);
            lblPoweredBy.Size = new Size(72, 17);
            lblPoweredBy.Text = "powered by";
            // 
            // lnkAuthor
            // 
            lnkAuthor.IsLink = true;
            lnkAuthor.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkAuthor.Margin = new Padding(0, 3, 2, 2);
            lnkAuthor.Name = "lnkAuthor";
            lnkAuthor.Size = new Size(85, 17);
            lnkAuthor.Text = "Cristian Lopes";
            lnkAuthor.ToolTipText = "https://cristianlopes.net";
            lnkAuthor.Click += LnkAuthor_Click;
            // 
            // lblFlagGermany
            // 
            lblFlagGermany.DisplayStyle = ToolStripItemDisplayStyle.Image;
            lblFlagGermany.ImageScaling = ToolStripItemImageScaling.None;
            lblFlagGermany.Margin = new Padding(2, 3, 0, 2);
            lblFlagGermany.Name = "lblFlagGermany";
            lblFlagGermany.Size = new Size(18, 17);
            lblFlagGermany.ToolTipText = "Deutschland";
            // 
            // lblFlagPortugal
            // 
            lblFlagPortugal.DisplayStyle = ToolStripItemDisplayStyle.Image;
            lblFlagPortugal.ImageScaling = ToolStripItemImageScaling.None;
            lblFlagPortugal.Margin = new Padding(2, 3, 0, 2);
            lblFlagPortugal.Name = "lblFlagPortugal";
            lblFlagPortugal.Size = new Size(16, 17);
            lblFlagPortugal.ToolTipText = "Portugal";
            // 
            // lblFlagBrazil
            // 
            lblFlagBrazil.DisplayStyle = ToolStripItemDisplayStyle.Image;
            lblFlagBrazil.ImageScaling = ToolStripItemImageScaling.None;
            lblFlagBrazil.Margin = new Padding(2, 3, 4, 2);
            lblFlagBrazil.Name = "lblFlagBrazil";
            lblFlagBrazil.Size = new Size(16, 17);
            lblFlagBrazil.ToolTipText = "Brasil";
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 29);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(lstObjects);
            splitMain.Panel1.Controls.Add(lblObjectsHeader);
            splitMain.Panel1MinSize = 150;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(splitRight);
            splitMain.Size = new Size(1280, 749);
            splitMain.SplitterDistance = 220;
            splitMain.TabIndex = 1;
            // 
            // lstObjects
            // 
            lstObjects.BorderStyle = BorderStyle.None;
            lstObjects.Dock = DockStyle.Fill;
            lstObjects.IntegralHeight = false;
            lstObjects.Location = new Point(0, 28);
            lstObjects.Name = "lstObjects";
            lstObjects.SelectionMode = SelectionMode.MultiExtended;
            lstObjects.Size = new Size(220, 721);
            lstObjects.TabIndex = 1;
            lstObjects.SelectedIndexChanged += LstObjects_SelectedIndexChanged;
            // 
            // lblObjectsHeader
            // 
            lblObjectsHeader.Dock = DockStyle.Top;
            lblObjectsHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObjectsHeader.Location = new Point(0, 0);
            lblObjectsHeader.Name = "lblObjectsHeader";
            lblObjectsHeader.Padding = new Padding(6, 0, 0, 0);
            lblObjectsHeader.Size = new Size(220, 28);
            lblObjectsHeader.TabIndex = 0;
            lblObjectsHeader.Text = "Objects";
            lblObjectsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // splitRight
            // 
            splitRight.Dock = DockStyle.Fill;
            splitRight.FixedPanel = FixedPanel.Panel2;
            splitRight.Location = new Point(0, 0);
            splitRight.Name = "splitRight";
            // 
            // splitRight.Panel1
            // 
            splitRight.Panel1.Controls.Add(workspace);
            splitRight.Panel1MinSize = 200;
            // 
            // splitRight.Panel2
            // 
            splitRight.Panel2.Controls.Add(propertyGrid);
            splitRight.Panel2.Controls.Add(lblPropertiesHeader);
            splitRight.Panel2MinSize = 200;
            splitRight.Size = new Size(1056, 749);
            splitRight.SplitterDistance = 772;
            splitRight.TabIndex = 0;
            // 
            // workspace
            // 
            workspace.Dock = DockStyle.Fill;
            workspace.Location = new Point(0, 0);
            workspace.Name = "workspace";
            workspace.Size = new Size(772, 749);
            workspace.TabIndex = 0;
            workspace.WorldMouseMove += Workspace_WorldMouseMove;
            // 
            // propertyGrid
            // 
            propertyGrid.Dock = DockStyle.Fill;
            propertyGrid.Location = new Point(0, 28);
            propertyGrid.Name = "propertyGrid";
            propertyGrid.PropertySort = PropertySort.Categorized;
            propertyGrid.Size = new Size(280, 721);
            propertyGrid.TabIndex = 1;
            propertyGrid.ToolbarVisible = false;
            // 
            // lblPropertiesHeader
            // 
            lblPropertiesHeader.Dock = DockStyle.Top;
            lblPropertiesHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPropertiesHeader.Location = new Point(0, 0);
            lblPropertiesHeader.Name = "lblPropertiesHeader";
            lblPropertiesHeader.Padding = new Padding(6, 0, 0, 0);
            lblPropertiesHeader.Size = new Size(280, 28);
            lblPropertiesHeader.TabIndex = 0;
            lblPropertiesHeader.Text = "Properties";
            lblPropertiesHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 800);
            Controls.Add(splitMain);
            Controls.Add(statusStrip);
            Controls.Add(toolStrip);
            MinimumSize = new Size(800, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Schueco Frame";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            splitRight.Panel1.ResumeLayout(false);
            splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitRight).EndInit();
            splitRight.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip;
        private ToolStripButton btnRectangle;
        private ToolStripButton btnCircle;
        private ToolStripSeparator sepCreate;
        private ToolStripButton btnDelete;
        private ToolStripSeparator sepEdit;
        private ToolStripButton btnUndo;
        private ToolStripButton btnRedo;
        private ToolStripSeparator sepHistory;
        private ToolStripButton btnGrid;
        private ToolStripButton btnAbout;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblPosition;
        private ToolStripStatusLabel lblSelection;
        private ToolStripStatusLabel lblObjectCount;
        private ToolStripStatusLabel lblZoom;
        private ToolStripStatusLabel lblPoweredBy;
        private ToolStripStatusLabel lnkAuthor;
        private ToolStripStatusLabel lblFlagGermany;
        private ToolStripStatusLabel lblFlagPortugal;
        private ToolStripStatusLabel lblFlagBrazil;
        private SplitContainer splitMain;
        private ListBox lstObjects;
        private Label lblObjectsHeader;
        private SplitContainer splitRight;
        private SchuecoFrame.App.Controls.WorkspaceControl workspace;
        private PropertyGrid propertyGrid;
        private Label lblPropertiesHeader;
    }
}
