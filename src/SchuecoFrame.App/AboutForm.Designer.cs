namespace SchuecoFrame.App
{
    partial class AboutForm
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
            pnlHeader = new Panel();
            lblVersion = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblHeaderLine = new Label();
            pnlBody = new FlowLayoutPanel();
            lblFooterLine = new Label();
            pnlFooter = new Panel();
            flowCredit = new FlowLayoutPanel();
            lnkAuthor = new LinkLabel();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            flowCredit.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblVersion);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(600, 88);
            pnlHeader.TabIndex = 0;
            // 
            // lblVersion
            // 
            lblVersion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVersion.ForeColor = Color.FromArgb(110, 110, 110);
            lblVersion.Location = new Point(440, 26);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(138, 20);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version 1.0.0";
            lblVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblSubtitle.Location = new Point(24, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(269, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "A simple editor for 2D geometric shapes";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(176, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Schueco Frame";
            // 
            // lblHeaderLine
            // 
            lblHeaderLine.BackColor = Color.FromArgb(225, 225, 225);
            lblHeaderLine.Dock = DockStyle.Top;
            lblHeaderLine.Location = new Point(0, 88);
            lblHeaderLine.Name = "lblHeaderLine";
            lblHeaderLine.Size = new Size(600, 1);
            lblHeaderLine.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.AutoScroll = true;
            pnlBody.BackColor = Color.White;
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.FlowDirection = FlowDirection.TopDown;
            pnlBody.Location = new Point(0, 89);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(22, 10, 22, 16);
            pnlBody.Size = new Size(600, 494);
            pnlBody.TabIndex = 2;
            pnlBody.WrapContents = false;
            // 
            // lblFooterLine
            // 
            lblFooterLine.BackColor = Color.FromArgb(225, 225, 225);
            lblFooterLine.Dock = DockStyle.Bottom;
            lblFooterLine.Location = new Point(0, 583);
            lblFooterLine.Name = "lblFooterLine";
            lblFooterLine.Size = new Size(600, 1);
            lblFooterLine.TabIndex = 3;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(flowCredit);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 584);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(600, 56);
            pnlFooter.TabIndex = 4;
            // 
            // flowCredit
            // 
            flowCredit.Anchor = AnchorStyles.Left;
            flowCredit.AutoSize = true;
            flowCredit.Controls.Add(lnkAuthor);
            flowCredit.Location = new Point(20, 17);
            flowCredit.Name = "flowCredit";
            flowCredit.Size = new Size(170, 21);
            flowCredit.TabIndex = 1;
            flowCredit.WrapContents = false;
            // 
            // lnkAuthor
            // 
            lnkAuthor.AutoSize = true;
            lnkAuthor.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkAuthor.Location = new Point(3, 3);
            lnkAuthor.Margin = new Padding(3, 3, 4, 3);
            lnkAuthor.Name = "lnkAuthor";
            lnkAuthor.Size = new Size(163, 15);
            lnkAuthor.TabIndex = 0;
            lnkAuthor.TabStop = true;
            lnkAuthor.Text = "Developed by Cristian Lopes";
            lnkAuthor.LinkClicked += LnkAuthor_LinkClicked;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.OK;
            btnClose.Location = new Point(490, 13);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 30);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // AboutForm
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(600, 640);
            Controls.Add(pnlBody);
            Controls.Add(lblFooterLine);
            Controls.Add(lblHeaderLine);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "About Schueco Frame";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            flowCredit.ResumeLayout(false);
            flowCredit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblVersion;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblHeaderLine;
        private FlowLayoutPanel pnlBody;
        private Label lblFooterLine;
        private Panel pnlFooter;
        private FlowLayoutPanel flowCredit;
        private LinkLabel lnkAuthor;
        private Button btnClose;
    }
}
