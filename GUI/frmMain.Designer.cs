

namespace TESTDOAN
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnSignout = new System.Windows.Forms.Button();
            this.pnlControls = new System.Windows.Forms.Panel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabelCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelLastSync = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSyncStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.progressBarLeakCheck = new System.Windows.Forms.ProgressBar();
            this.progressBarSync = new System.Windows.Forms.ProgressBar();
            this.btnCheckAllLeaks = new System.Windows.Forms.Button();
            this.btnViewActivityLog = new System.Windows.Forms.Button();
            this.btnInactiveAccounts = new System.Windows.Forms.Button();
            this.btnSyncCloud = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.timerMenu = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnSettings = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.pnlControls.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccounts.Location = new System.Drawing.Point(101, 24);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.RowHeadersWidth = 51;
            this.dgvAccounts.RowTemplate.Height = 28;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Size = new System.Drawing.Size(1056, 533);
            this.dgvAccounts.TabIndex = 0;
            this.dgvAccounts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAccounts_CellContentClick);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(25, 40);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 45);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "➕ THÊM MỚI";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Brown;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(101, 271);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(99, 45);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "📤 Export";
            this.btnExport.UseVisualStyleBackColor = false;
            // 
            // btnSignout
            // 
            this.btnSignout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnSignout.FlatAppearance.BorderSize = 0;
            this.btnSignout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSignout.ForeColor = System.Drawing.Color.White;
            this.btnSignout.Location = new System.Drawing.Point(25, 468);
            this.btnSignout.Name = "btnSignout";
            this.btnSignout.Size = new System.Drawing.Size(130, 45);
            this.btnSignout.TabIndex = 2;
            this.btnSignout.Text = "➡️ ĐĂNG XUẤT";
            this.btnSignout.UseVisualStyleBackColor = false;
            // 
            // pnlControls
            // 
            this.pnlControls.BackColor = System.Drawing.Color.Silver;
            this.pnlControls.Controls.Add(this.btnAdd);
            this.pnlControls.Controls.Add(this.btnSignout);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlControls.Location = new System.Drawing.Point(1152, 24);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(180, 533);
            this.pnlControls.TabIndex = 1;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelCount,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabelLastSync,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabelTime,
            this.toolStripStatusLabel3,
            this.lblSyncStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 557);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1332, 25);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabelCount
            // 
            this.toolStripStatusLabelCount.Name = "toolStripStatusLabelCount";
            this.toolStripStatusLabelCount.Size = new System.Drawing.Size(40, 20);
            this.toolStripStatusLabelCount.Text = "Count";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(10, 20);
            this.toolStripStatusLabel1.Text = "|";
            // 
            // toolStripStatusLabelLastSync
            // 
            this.toolStripStatusLabelLastSync.Image = ((System.Drawing.Image)(resources.GetObject("toolStripStatusLabelLastSync.Image")));
            this.toolStripStatusLabelLastSync.Name = "toolStripStatusLabelLastSync";
            this.toolStripStatusLabelLastSync.Size = new System.Drawing.Size(73, 20);
            this.toolStripStatusLabelLastSync.Text = "LastSync";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(10, 20);
            this.toolStripStatusLabel2.Text = "|";
            // 
            // toolStripStatusLabelTime
            // 
            this.toolStripStatusLabelTime.Name = "toolStripStatusLabelTime";
            this.toolStripStatusLabelTime.Size = new System.Drawing.Size(34, 20);
            this.toolStripStatusLabelTime.Text = "Time";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(10, 20);
            this.toolStripStatusLabel3.Text = "|";
            // 
            // lblSyncStatus
            // 
            this.lblSyncStatus.Name = "lblSyncStatus";
            this.lblSyncStatus.Size = new System.Drawing.Size(0, 20);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelMenu.Controls.Add(this.btnSettings);
            this.panelMenu.Controls.Add(this.progressBarLeakCheck);
            this.panelMenu.Controls.Add(this.progressBarSync);
            this.panelMenu.Controls.Add(this.btnCheckAllLeaks);
            this.panelMenu.Controls.Add(this.btnViewActivityLog);
            this.panelMenu.Controls.Add(this.btnInactiveAccounts);
            this.panelMenu.Controls.Add(this.btnSyncCloud);
            this.panelMenu.Controls.Add(this.btnImport);
            this.panelMenu.Controls.Add(this.btnExport);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 24);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 533);
            this.panelMenu.TabIndex = 3;
            // 
            // progressBarLeakCheck
            // 
            this.progressBarLeakCheck.Location = new System.Drawing.Point(12, 137);
            this.progressBarLeakCheck.MarqueeAnimationSpeed = 30;
            this.progressBarLeakCheck.Name = "progressBarLeakCheck";
            this.progressBarLeakCheck.Size = new System.Drawing.Size(173, 13);
            this.progressBarLeakCheck.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarLeakCheck.TabIndex = 4;
            this.progressBarLeakCheck.Visible = false;
            // 
            // progressBarSync
            // 
            this.progressBarSync.Location = new System.Drawing.Point(3, 367);
            this.progressBarSync.MarqueeAnimationSpeed = 30;
            this.progressBarSync.Name = "progressBarSync";
            this.progressBarSync.Size = new System.Drawing.Size(194, 23);
            this.progressBarSync.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarSync.TabIndex = 4;
            this.progressBarSync.Visible = false;
            // 
            // btnCheckAllLeaks
            // 
            this.btnCheckAllLeaks.Location = new System.Drawing.Point(12, 107);
            this.btnCheckAllLeaks.Name = "btnCheckAllLeaks";
            this.btnCheckAllLeaks.Size = new System.Drawing.Size(173, 33);
            this.btnCheckAllLeaks.TabIndex = 3;
            this.btnCheckAllLeaks.Text = "Kiểm tra mật khẩu";
            this.btnCheckAllLeaks.UseVisualStyleBackColor = true;
            this.btnCheckAllLeaks.Click += new System.EventHandler(this.btnCheckAllLeaks_Click);
            // 
            // btnViewActivityLog
            // 
            this.btnViewActivityLog.Location = new System.Drawing.Point(12, 68);
            this.btnViewActivityLog.Name = "btnViewActivityLog";
            this.btnViewActivityLog.Size = new System.Drawing.Size(173, 33);
            this.btnViewActivityLog.TabIndex = 3;
            this.btnViewActivityLog.Text = "Lịch sử hoạt động";
            this.btnViewActivityLog.UseVisualStyleBackColor = true;
            this.btnViewActivityLog.Click += new System.EventHandler(this.btnActivityLog_Click);
            // 
            // btnInactiveAccounts
            // 
            this.btnInactiveAccounts.Location = new System.Drawing.Point(12, 29);
            this.btnInactiveAccounts.Name = "btnInactiveAccounts";
            this.btnInactiveAccounts.Size = new System.Drawing.Size(173, 33);
            this.btnInactiveAccounts.TabIndex = 3;
            this.btnInactiveAccounts.Text = "Cảnh báo tài khoản";
            this.btnInactiveAccounts.UseVisualStyleBackColor = true;
            this.btnInactiveAccounts.Click += new System.EventHandler(this.btnInactiveAccounts_Click);
            // 
            // btnSyncCloud
            // 
            this.btnSyncCloud.Location = new System.Drawing.Point(36, 338);
            this.btnSyncCloud.Name = "btnSyncCloud";
            this.btnSyncCloud.Size = new System.Drawing.Size(130, 23);
            this.btnSyncCloud.TabIndex = 2;
            this.btnSyncCloud.Text = "☁️ Đồng Bộ Cloud";
            this.btnSyncCloud.UseVisualStyleBackColor = true;
            this.btnSyncCloud.Click += new System.EventHandler(this.btnSyncCloud_Click);
            // 
            // btnImport
            // 
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(0, 271);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(101, 45);
            this.btnImport.TabIndex = 1;
            this.btnImport.Text = "📥 Import";
            this.btnImport.UseVisualStyleBackColor = false;
            // 
            // timerMenu
            // 
            this.timerMenu.Enabled = true;
            this.timerMenu.Interval = 10;
            this.timerMenu.Tick += new System.EventHandler(this.timerMenu_Tick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1378, 630);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1332, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(30, 20);
            this.toolStripMenuItem1.Text = "☰";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(110, 480);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(75, 23);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "Cài đặt";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.BtnSettings_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1332, 582);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.dgvAccounts);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(818, 497);
            this.Name = "frmMain";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🔐 Quản Lý Tài Khoản Cá Nhân";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.pnlControls.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnSignout;
        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelCount;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Timer timerMenu;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTime;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnSyncCloud;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelLastSync;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.Button btnInactiveAccounts;
        private System.Windows.Forms.Button btnViewActivityLog;
        private System.Windows.Forms.ProgressBar progressBarSync;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel lblSyncStatus;
        private System.Windows.Forms.Button btnCheckAllLeaks;
        private System.Windows.Forms.ProgressBar progressBarLeakCheck;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.Button btnSettings;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}