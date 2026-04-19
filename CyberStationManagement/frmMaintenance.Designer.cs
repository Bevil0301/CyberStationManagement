namespace CyberStationManagement.Forms
{
    partial class frmMaintenance
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblStatFilter = new System.Windows.Forms.Label();
            this.cboComputer = new System.Windows.Forms.ComboBox();
            this.lblPcFilter = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnStartWork = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCostReport = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvMaintenance = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlTop.Controls.Add(this.lblCount);
            this.pnlTop.Controls.Add(this.cboStatusFilter);
            this.pnlTop.Controls.Add(this.lblStatFilter);
            this.pnlTop.Controls.Add(this.cboComputer);
            this.pnlTop.Controls.Add(this.lblPcFilter);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(681, 52);
            this.pnlTop.TabIndex = 2;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor = System.Drawing.Color.Gray;
            this.lblCount.Location = new System.Drawing.Point(540, 16);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(45, 15);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "Tổng: 0";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboStatusFilter.Location = new System.Drawing.Point(394, 13);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(130, 25);
            this.cboStatusFilter.TabIndex = 1;
            this.cboStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cboStatusFilter_SelectedIndexChanged);
            // 
            // lblStatFilter
            // 
            this.lblStatFilter.AutoSize = true;
            this.lblStatFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatFilter.Location = new System.Drawing.Point(322, 16);
            this.lblStatFilter.Name = "lblStatFilter";
            this.lblStatFilter.Size = new System.Drawing.Size(69, 17);
            this.lblStatFilter.TabIndex = 2;
            this.lblStatFilter.Text = "Trạng thái:";
            // 
            // cboComputer
            // 
            this.cboComputer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboComputer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboComputer.Location = new System.Drawing.Point(70, 13);
            this.cboComputer.Name = "cboComputer";
            this.cboComputer.Size = new System.Drawing.Size(240, 25);
            this.cboComputer.TabIndex = 3;
            // 
            // lblPcFilter
            // 
            this.lblPcFilter.AutoSize = true;
            this.lblPcFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPcFilter.Location = new System.Drawing.Point(10, 16);
            this.lblPcFilter.Name = "lblPcFilter";
            this.lblPcFilter.Size = new System.Drawing.Size(61, 17);
            this.lblPcFilter.TabIndex = 4;
            this.lblPcFilter.Text = "Máy tính:";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlToolbar.Controls.Add(this.btnCreate);
            this.pnlToolbar.Controls.Add(this.btnStartWork);
            this.pnlToolbar.Controls.Add(this.btnComplete);
            this.pnlToolbar.Controls.Add(this.btnDelete);
            this.pnlToolbar.Controls.Add(this.btnCostReport);
            this.pnlToolbar.Controls.Add(this.btnRefresh);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 52);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(681, 50);
            this.pnlToolbar.TabIndex = 1;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(8, 8);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(120, 32);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Tạo bảo trì";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnStartWork
            // 
            this.btnStartWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnStartWork.FlatAppearance.BorderSize = 0;
            this.btnStartWork.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartWork.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStartWork.ForeColor = System.Drawing.Color.White;
            this.btnStartWork.Location = new System.Drawing.Point(136, 8);
            this.btnStartWork.Name = "btnStartWork";
            this.btnStartWork.Size = new System.Drawing.Size(100, 32);
            this.btnStartWork.TabIndex = 1;
            this.btnStartWork.Text = "Bắt đầu";
            this.btnStartWork.UseVisualStyleBackColor = false;
            this.btnStartWork.Click += new System.EventHandler(this.btnStartWork_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnComplete.FlatAppearance.BorderSize = 0;
            this.btnComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnComplete.ForeColor = System.Drawing.Color.White;
            this.btnComplete.Location = new System.Drawing.Point(244, 8);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(110, 32);
            this.btnComplete.TabIndex = 2;
            this.btnComplete.Text = "Hoàn thành";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(362, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 32);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCostReport
            // 
            this.btnCostReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnCostReport.FlatAppearance.BorderSize = 0;
            this.btnCostReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCostReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCostReport.ForeColor = System.Drawing.Color.White;
            this.btnCostReport.Location = new System.Drawing.Point(450, 8);
            this.btnCostReport.Name = "btnCostReport";
            this.btnCostReport.Size = new System.Drawing.Size(110, 32);
            this.btnCostReport.TabIndex = 4;
            this.btnCostReport.Text = "Báo cáo CP";
            this.btnCostReport.UseVisualStyleBackColor = false;
            this.btnCostReport.Click += new System.EventHandler(this.btnCostReport_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(568, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 32);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvMaintenance
            // 
            this.dgvMaintenance.AllowUserToAddRows = false;
            this.dgvMaintenance.AllowUserToDeleteRows = false;
            this.dgvMaintenance.BackgroundColor = System.Drawing.Color.White;
            this.dgvMaintenance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMaintenance.Location = new System.Drawing.Point(0, 102);
            this.dgvMaintenance.Name = "dgvMaintenance";
            this.dgvMaintenance.ReadOnly = true;
            this.dgvMaintenance.RowHeadersVisible = false;
            this.dgvMaintenance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaintenance.Size = new System.Drawing.Size(681, 256);
            this.dgvMaintenance.TabIndex = 0;
            // 
            // frmMaintenance
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(681, 358);
            this.Controls.Add(this.dgvMaintenance);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmMaintenance";
            this.Text = "Quản lý bảo trì máy tính";
            this.Load += new System.EventHandler(this.frmMaintenance_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop, pnlToolbar;
        private System.Windows.Forms.Label lblPcFilter, lblStatFilter, lblCount;
        private System.Windows.Forms.ComboBox cboComputer, cboStatusFilter;
        private System.Windows.Forms.Button btnCreate, btnStartWork, btnComplete;
        private System.Windows.Forms.Button btnDelete, btnCostReport, btnRefresh;
        private System.Windows.Forms.DataGridView dgvMaintenance;
    }
}