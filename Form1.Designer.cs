namespace SocialOrganizer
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
            lblFolderPrompt = new Label();
            lblStatus = new Label();
            txtFolderPath = new TextBox();
            btnBrowseFolder = new Button();
            btnStartOrganize = new Button();
            lstFiles = new ListBox();
            progressBarScan = new ProgressBar();
            lblProgressPercentage = new Label();
            bgWorkerScanner = new System.ComponentModel.BackgroundWorker();
            SuspendLayout();
            // 
            // lblFolderPrompt
            // 
            lblFolderPrompt.AutoSize = true;
            lblFolderPrompt.Location = new Point(60, 79);
            lblFolderPrompt.Name = "lblFolderPrompt";
            lblFolderPrompt.Size = new Size(136, 20);
            lblFolderPrompt.TabIndex = 0;
            lblFolderPrompt.Text = "Folder to Organize:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(223, 268);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status:";
            // 
            // txtFolderPath
            // 
            txtFolderPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFolderPath.Location = new Point(223, 79);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.ReadOnly = true;
            txtFolderPath.Size = new Size(470, 27);
            txtFolderPath.TabIndex = 1;
            // 
            // btnBrowseFolder
            // 
            btnBrowseFolder.Location = new Point(797, 83);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Size = new Size(182, 29);
            btnBrowseFolder.TabIndex = 2;
            btnBrowseFolder.Text = "Browse";
            btnBrowseFolder.UseVisualStyleBackColor = true;
            btnBrowseFolder.Click += btnBrowseFolder_Click;
            // 
            // btnStartOrganize
            // 
            btnStartOrganize.Location = new Point(796, 139);
            btnStartOrganize.Name = "btnStartOrganize";
            btnStartOrganize.Size = new Size(183, 29);
            btnStartOrganize.TabIndex = 3;
            btnStartOrganize.Text = "Start Scan & Organize";
            btnStartOrganize.UseVisualStyleBackColor = true;
            btnStartOrganize.Click += btnStartOrganize_Click;
            // 
            // lstFiles
            // 
            lstFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstFiles.FormattingEnabled = true;
            lstFiles.Location = new Point(223, 139);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(470, 104);
            lstFiles.TabIndex = 4;
            // 
            // progressBarScan
            // 
            progressBarScan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBarScan.Location = new Point(223, 236);
            progressBarScan.Name = "progressBarScan";
            progressBarScan.Size = new Size(470, 29);
            progressBarScan.TabIndex = 5;
            // 
            // lblProgressPercentage
            // 
            lblProgressPercentage.AutoSize = true;
            lblProgressPercentage.Location = new Point(699, 245);
            lblProgressPercentage.Name = "lblProgressPercentage";
            lblProgressPercentage.Size = new Size(29, 20);
            lblProgressPercentage.TabIndex = 0;
            lblProgressPercentage.Text = "0%";
            lblProgressPercentage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bgWorkerScanner
            // 
            bgWorkerScanner.WorkerReportsProgress = true;
            bgWorkerScanner.WorkerSupportsCancellation = true;
            bgWorkerScanner.DoWork += bgWorkerScanner_DoWork;
            bgWorkerScanner.ProgressChanged += bgWorkerScanner_ProgressChanged;
            bgWorkerScanner.RunWorkerCompleted += bgWorkerScanner_RunWorkerCompleted;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1011, 583);
            Controls.Add(progressBarScan);
            Controls.Add(lstFiles);
            Controls.Add(btnStartOrganize);
            Controls.Add(btnBrowseFolder);
            Controls.Add(txtFolderPath);
            Controls.Add(lblProgressPercentage);
            Controls.Add(lblStatus);
            Controls.Add(lblFolderPrompt);
            Name = "MainForm";
            Text = "Smart Media Organizer";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFolderPrompt;
        private Label lblStatus;
        private TextBox txtFolderPath;
        private Button btnBrowseFolder;
        private Button btnStartOrganize;
        private ListBox lstFiles;
        private ProgressBar progressBarScan;
        private Label lblProgressPercentage;
        private System.ComponentModel.BackgroundWorker bgWorkerScanner;
    }
}
