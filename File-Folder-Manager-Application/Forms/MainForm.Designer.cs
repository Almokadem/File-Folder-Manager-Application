namespace File_Folder_Manager_Application.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button1 = new Button();
            btnSearch = new Button();
            btnBrowse = new Button();
            txtSearch = new TextBox();
            txtPath = new TextBox();
            label2 = new Label();
            label1 = new Label();
            statusStrip1 = new StatusStrip();
            panel2 = new Panel();
            pnlBottom = new Panel();
            grpLog = new GroupBox();
            btnClearLog = new Button();
            rtbLog = new RichTextBox();
            grpFileDetails = new GroupBox();
            lblFileDetails = new Label();
            lvFiles = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            grpQuickAccess = new GroupBox();
            lstQuickAccess = new ListBox();
            grpOperations = new GroupBox();
            groupBox1 = new GroupBox();
            pbOperation = new ProgressBar();
            lblThreadInfo = new Label();
            btnDriveInfo = new Button();
            btnOpen = new Button();
            btnWrite = new Button();
            btnDelete = new Button();
            btnCreateFile = new Button();
            btnSearchFiles = new Button();
            btnCopyMove = new Button();
            btnRead = new Button();
            btnCreateFolder = new Button();
            lblCreate = new Label();
            lblDelete = new Label();
            lblOpen = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlBottom.SuspendLayout();
            grpLog.SuspendLayout();
            grpFileDetails.SuspendLayout();
            grpQuickAccess.SuspendLayout();
            grpOperations.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(btnBrowse);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(txtPath);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1182, 115);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSlateGray;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12.16366F);
            button1.ForeColor = Color.Goldenrod;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(30, 30);
            button1.TabIndex = 3;
            button1.Text = "★";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1062, 53);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 26);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(640, 52);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(86, 26);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(852, 53);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(189, 26);
            txtSearch.TabIndex = 1;
            // 
            // txtPath
            // 
            txtPath.Location = new Point(147, 52);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(473, 26);
            txtPath.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(790, 57);
            label2.Name = "label2";
            label2.Size = new Size(56, 19);
            label2.TabIndex = 0;
            label2.Text = "Search :";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(97, 55);
            label1.Name = "label1";
            label1.Size = new Size(44, 19);
            label1.TabIndex = 0;
            label1.Text = "Path :";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(18, 18);
            statusStrip1.Location = new Point(0, 686);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1182, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // panel2
            // 
            panel2.Controls.Add(pnlBottom);
            panel2.Controls.Add(lvFiles);
            panel2.Controls.Add(grpQuickAccess);
            panel2.Controls.Add(grpOperations);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 115);
            panel2.Name = "panel2";
            panel2.Size = new Size(1182, 571);
            panel2.TabIndex = 2;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(grpLog);
            pnlBottom.Controls.Add(grpFileDetails);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(180, 411);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(742, 160);
            pnlBottom.TabIndex = 3;
            // 
            // grpLog
            // 
            grpLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpLog.Controls.Add(btnClearLog);
            grpLog.Controls.Add(rtbLog);
            grpLog.Location = new Point(247, 0);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(495, 160);
            grpLog.TabIndex = 1;
            grpLog.TabStop = false;
            grpLog.Text = "Operations Log";
            // 
            // btnClearLog
            // 
            btnClearLog.Location = new Point(403, -8);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(86, 26);
            btnClearLog.TabIndex = 2;
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // rtbLog
            // 
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Location = new Point(3, 22);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(489, 135);
            rtbLog.TabIndex = 0;
            rtbLog.Text = "";
            // 
            // grpFileDetails
            // 
            grpFileDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpFileDetails.Controls.Add(lblFileDetails);
            grpFileDetails.Location = new Point(0, 0);
            grpFileDetails.Name = "grpFileDetails";
            grpFileDetails.Size = new Size(247, 160);
            grpFileDetails.TabIndex = 0;
            grpFileDetails.TabStop = false;
            grpFileDetails.Text = "File Details";
            // 
            // lblFileDetails
            // 
            lblFileDetails.AutoSize = true;
            lblFileDetails.Dock = DockStyle.Fill;
            lblFileDetails.Location = new Point(3, 22);
            lblFileDetails.Name = "lblFileDetails";
            lblFileDetails.Size = new Size(176, 19);
            lblFileDetails.TabIndex = 0;
            lblFileDetails.Text = "Select a file to view details...\r\n";
            // 
            // lvFiles
            // 
            lvFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvFiles.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            lvFiles.FullRowSelect = true;
            lvFiles.GridLines = true;
            lvFiles.Location = new Point(180, 0);
            lvFiles.Name = "lvFiles";
            lvFiles.Size = new Size(742, 400);
            lvFiles.TabIndex = 2;
            lvFiles.UseCompatibleStateImageBehavior = false;
            lvFiles.View = View.Details;
            lvFiles.SelectedIndexChanged += lvFiles_SelectedIndexChanged;
            lvFiles.DoubleClick += lvFiles_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Name";
            columnHeader1.Width = 250;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Type";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Size";
            columnHeader3.TextAlign = HorizontalAlignment.Right;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Modified Date";
            columnHeader4.Width = 160;
            // 
            // grpQuickAccess
            // 
            grpQuickAccess.Controls.Add(lstQuickAccess);
            grpQuickAccess.Dock = DockStyle.Left;
            grpQuickAccess.Location = new Point(0, 0);
            grpQuickAccess.Name = "grpQuickAccess";
            grpQuickAccess.Size = new Size(180, 571);
            grpQuickAccess.TabIndex = 1;
            grpQuickAccess.TabStop = false;
            grpQuickAccess.Text = "Quick Access";
            // 
            // lstQuickAccess
            // 
            lstQuickAccess.Dock = DockStyle.Fill;
            lstQuickAccess.FormattingEnabled = true;
            lstQuickAccess.Location = new Point(3, 22);
            lstQuickAccess.Name = "lstQuickAccess";
            lstQuickAccess.Size = new Size(174, 546);
            lstQuickAccess.TabIndex = 0;
            lstQuickAccess.SelectedIndexChanged += lstQuickAccess_SelectedIndexChanged;
            // 
            // grpOperations
            // 
            grpOperations.Controls.Add(groupBox1);
            grpOperations.Controls.Add(btnDriveInfo);
            grpOperations.Controls.Add(btnOpen);
            grpOperations.Controls.Add(btnWrite);
            grpOperations.Controls.Add(btnDelete);
            grpOperations.Controls.Add(btnCreateFile);
            grpOperations.Controls.Add(btnSearchFiles);
            grpOperations.Controls.Add(btnCopyMove);
            grpOperations.Controls.Add(btnRead);
            grpOperations.Controls.Add(btnCreateFolder);
            grpOperations.Dock = DockStyle.Right;
            grpOperations.Location = new Point(922, 0);
            grpOperations.Name = "grpOperations";
            grpOperations.Size = new Size(260, 571);
            grpOperations.TabIndex = 0;
            grpOperations.TabStop = false;
            grpOperations.Text = "Operations";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblOpen);
            groupBox1.Controls.Add(lblDelete);
            groupBox1.Controls.Add(lblCreate);
            groupBox1.Controls.Add(pbOperation);
            groupBox1.Controls.Add(lblThreadInfo);
            groupBox1.Location = new Point(6, 347);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(248, 218);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Current Operation";
            // 
            // pbOperation
            // 
            pbOperation.Location = new Point(24, 52);
            pbOperation.Name = "pbOperation";
            pbOperation.Size = new Size(210, 23);
            pbOperation.Style = ProgressBarStyle.Continuous;
            pbOperation.TabIndex = 1;
            // 
            // lblThreadInfo
            // 
            lblThreadInfo.Location = new Point(9, 100);
            lblThreadInfo.Name = "lblThreadInfo";
            lblThreadInfo.Size = new Size(220, 40);
            lblThreadInfo.TabIndex = 0;
            lblThreadInfo.Text = "Running in: Idle";
            // 
            // btnDriveInfo
            // 
            btnDriveInfo.Location = new Point(23, 274);
            btnDriveInfo.Name = "btnDriveInfo";
            btnDriveInfo.Size = new Size(231, 43);
            btnDriveInfo.TabIndex = 1;
            btnDriveInfo.Text = "Get Drive Info";
            btnDriveInfo.UseVisualStyleBackColor = true;
            btnDriveInfo.Click += btnDriveInfo_Click;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(23, 215);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(110, 38);
            btnOpen.TabIndex = 0;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnWrite
            // 
            btnWrite.Location = new Point(23, 162);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(110, 38);
            btnWrite.TabIndex = 0;
            btnWrite.Text = "Write File";
            btnWrite.UseVisualStyleBackColor = true;
            btnWrite.Click += btnWrite_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(23, 108);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCreateFile
            // 
            btnCreateFile.Location = new Point(23, 55);
            btnCreateFile.Name = "btnCreateFile";
            btnCreateFile.Size = new Size(110, 38);
            btnCreateFile.TabIndex = 0;
            btnCreateFile.Text = "Create File";
            btnCreateFile.UseVisualStyleBackColor = true;
            btnCreateFile.Click += btnCreateFile_Click;
            // 
            // btnSearchFiles
            // 
            btnSearchFiles.Location = new Point(144, 215);
            btnSearchFiles.Name = "btnSearchFiles";
            btnSearchFiles.Size = new Size(110, 38);
            btnSearchFiles.TabIndex = 0;
            btnSearchFiles.Text = "Search Files";
            btnSearchFiles.UseVisualStyleBackColor = true;
            btnSearchFiles.Click += btnSearchFiles_Click;
            // 
            // btnCopyMove
            // 
            btnCopyMove.Location = new Point(144, 162);
            btnCopyMove.Name = "btnCopyMove";
            btnCopyMove.Size = new Size(110, 38);
            btnCopyMove.TabIndex = 0;
            btnCopyMove.Text = "Copy / Move";
            btnCopyMove.UseVisualStyleBackColor = true;
            btnCopyMove.Click += btnCopyMove_Click;
            // 
            // btnRead
            // 
            btnRead.Location = new Point(144, 108);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(110, 38);
            btnRead.TabIndex = 0;
            btnRead.Text = "Read File";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnCreateFolder
            // 
            btnCreateFolder.Location = new Point(144, 55);
            btnCreateFolder.Name = "btnCreateFolder";
            btnCreateFolder.Size = new Size(110, 38);
            btnCreateFolder.TabIndex = 0;
            btnCreateFolder.Text = "Create Folder";
            btnCreateFolder.UseVisualStyleBackColor = true;
            btnCreateFolder.Click += btnCreateFolder_Click;
            // 
            // lblCreate
            // 
            lblCreate.AutoSize = true;
            lblCreate.Location = new Point(9, 140);
            lblCreate.Name = "lblCreate";
            lblCreate.Size = new Size(72, 19);
            lblCreate.TabIndex = 2;
            lblCreate.Text = "Created: 0";
            lblCreate.Click += lblCounters_Click;
            // 
            // lblDelete
            // 
            lblDelete.AutoSize = true;
            lblDelete.Location = new Point(10, 168);
            lblDelete.Name = "lblDelete";
            lblDelete.Size = new Size(71, 19);
            lblDelete.TabIndex = 3;
            lblDelete.Text = "Deleted: 0";
            lblDelete.Click += lblDelete_Click;
            // 
            // lblOpen
            // 
            lblOpen.AutoSize = true;
            lblOpen.Location = new Point(8, 196);
            lblOpen.Name = "lblOpen";
            lblOpen.Size = new Size(73, 19);
            lblOpen.TabIndex = 4;
            lblOpen.Text = "Opened: 0";
            lblOpen.Click += lblOpen_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 708);
            Controls.Add(panel2);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            grpLog.ResumeLayout(false);
            grpFileDetails.ResumeLayout(false);
            grpFileDetails.PerformLayout();
            grpQuickAccess.ResumeLayout(false);
            grpOperations.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Panel panel1;
        private StatusStrip statusStrip1;
        private Panel panel2;
        private Button btnBrowse;
        private TextBox txtPath;
        private Label label1;
        private Label label2;
        private Button btnSearch;
        private TextBox txtSearch;
        private GroupBox grpQuickAccess;
        private GroupBox grpOperations;
        private ListView lvFiles;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private Panel pnlBottom;
        private GroupBox grpFileDetails;
        private GroupBox grpLog;
        private RichTextBox rtbLog;
        private Button btnOpen;
        private Button btnWrite;
        private Button btnDelete;
        private Button btnCreateFile;
        private Button btnSearchFiles;
        private Button btnCopyMove;
        private Button btnRead;
        private Button btnCreateFolder;
        private Button btnDriveInfo;
        private GroupBox groupBox1;
        private Button btnClearLog;
        private ProgressBar pbOperation;
        private Label lblThreadInfo;
        private Label lblFileDetails;
        private ListBox lstQuickAccess;
        private Button button1;
        private Label lblCreate;
        private Label lblOpen;
        private Label lblDelete;
    }
}

