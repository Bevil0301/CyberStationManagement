namespace CyberStationManagement.Forms
{
    partial class frmCustomers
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
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnTopUp = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnToggleLock = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblDetailCodeLbl = new System.Windows.Forms.Label();
            this.lblDetailCode = new System.Windows.Forms.Label();
            this.lblDetailNameLbl = new System.Windows.Forms.Label();
            this.lblDetailName = new System.Windows.Forms.Label();
            this.lblDetailPhoneLbl = new System.Windows.Forms.Label();
            this.lblDetailPhone = new System.Windows.Forms.Label();
            this.lblDetailEmailLbl = new System.Windows.Forms.Label();
            this.lblDetailEmail = new System.Windows.Forms.Label();
            this.lblDetailBalanceLbl = new System.Windows.Forms.Label();
            this.lblDetailBalance = new System.Windows.Forms.Label();
            this.lblDetailLevelLbl = new System.Windows.Forms.Label();
            this.lblDetailLevel = new System.Windows.Forms.Label();
            this.lblDetailSpentLbl = new System.Windows.Forms.Label();
            this.lblDetailSpent = new System.Windows.Forms.Label();
            this.lblDetailPointsLbl = new System.Windows.Forms.Label();
            this.lblDetailPoints = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlTop.Controls.Add(this.lblCount);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1021, 54);
            this.pnlTop.TabIndex = 2;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor = System.Drawing.Color.Gray;
            this.lblCount.Location = new System.Drawing.Point(390, 18);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(45, 15);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "Tổng: 0";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(298, 13);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(70, 28);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(10, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(280, 25);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.btnEdit);
            this.pnlToolbar.Controls.Add(this.btnDelete);
            this.pnlToolbar.Controls.Add(this.btnTopUp);
            this.pnlToolbar.Controls.Add(this.btnHistory);
            this.pnlToolbar.Controls.Add(this.btnToggleLock);
            this.pnlToolbar.Controls.Add(this.btnRefresh);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 54);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1021, 55);
            this.pnlToolbar.TabIndex = 1;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(10, 8);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 32);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(120, 8);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 32);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(230, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Xoá";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnTopUp
            // 
            this.btnTopUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnTopUp.FlatAppearance.BorderSize = 0;
            this.btnTopUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopUp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTopUp.ForeColor = System.Drawing.Color.White;
            this.btnTopUp.Location = new System.Drawing.Point(340, 8);
            this.btnTopUp.Name = "btnTopUp";
            this.btnTopUp.Size = new System.Drawing.Size(110, 32);
            this.btnTopUp.TabIndex = 3;
            this.btnTopUp.Text = "Nạp tiền";
            this.btnTopUp.UseVisualStyleBackColor = false;
            this.btnTopUp.Click += new System.EventHandler(this.btnTopUp_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(460, 8);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(120, 32);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "Lịch sử nạp";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnToggleLock
            // 
            this.btnToggleLock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(16)))), ((int)(((byte)(242)))));
            this.btnToggleLock.FlatAppearance.BorderSize = 0;
            this.btnToggleLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleLock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToggleLock.ForeColor = System.Drawing.Color.White;
            this.btnToggleLock.Location = new System.Drawing.Point(590, 8);
            this.btnToggleLock.Name = "btnToggleLock";
            this.btnToggleLock.Size = new System.Drawing.Size(110, 32);
            this.btnToggleLock.TabIndex = 5;
            this.btnToggleLock.Text = "Khoá/Mở";
            this.btnToggleLock.UseVisualStyleBackColor = false;
            this.btnToggleLock.Click += new System.EventHandler(this.btnToggleLock_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(710, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.dgvCustomers);
            this.pnlMain.Controls.Add(this.pnlDetail);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 109);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1021, 512);
            this.pnlMain.TabIndex = 0;
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvCustomers.Location = new System.Drawing.Point(0, 0);
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(801, 512);
            this.dgvCustomers.TabIndex = 0;
            this.dgvCustomers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellDoubleClick);
            this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
            // 
            // pnlDetail
            // 
            this.pnlDetail.BackColor = System.Drawing.Color.White;
            this.pnlDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.lblDetailTitle);
            this.pnlDetail.Controls.Add(this.lblDetailCodeLbl);
            this.pnlDetail.Controls.Add(this.lblDetailBalance);
            this.pnlDetail.Controls.Add(this.lblDetailBalanceLbl);
            this.pnlDetail.Controls.Add(this.lblDetailCode);
            this.pnlDetail.Controls.Add(this.lblDetailLevelLbl);
            this.pnlDetail.Controls.Add(this.lblDetailEmail);
            this.pnlDetail.Controls.Add(this.lblDetailNameLbl);
            this.pnlDetail.Controls.Add(this.lblDetailLevel);
            this.pnlDetail.Controls.Add(this.lblDetailPoints);
            this.pnlDetail.Controls.Add(this.lblDetailEmailLbl);
            this.pnlDetail.Controls.Add(this.lblDetailName);
            this.pnlDetail.Controls.Add(this.lblDetailSpentLbl);
            this.pnlDetail.Controls.Add(this.lblDetailPointsLbl);
            this.pnlDetail.Controls.Add(this.lblDetailPhone);
            this.pnlDetail.Controls.Add(this.lblDetailPhoneLbl);
            this.pnlDetail.Controls.Add(this.lblDetailSpent);
            this.pnlDetail.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetail.Location = new System.Drawing.Point(801, 0);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(220, 512);
            this.pnlDetail.TabIndex = 1;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.lblDetailTitle.Location = new System.Drawing.Point(15, 107);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(200, 20);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "CHI TIẾT KHÁCH HÀNG";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDetailCodeLbl
            // 
            this.lblDetailCodeLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailCodeLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailCodeLbl.Location = new System.Drawing.Point(15, 145);
            this.lblDetailCodeLbl.Name = "lblDetailCodeLbl";
            this.lblDetailCodeLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailCodeLbl.TabIndex = 1;
            this.lblDetailCodeLbl.Text = "Mã KH:";
            // 
            // lblDetailCode
            // 
            this.lblDetailCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailCode.Location = new System.Drawing.Point(87, 145);
            this.lblDetailCode.Name = "lblDetailCode";
            this.lblDetailCode.Size = new System.Drawing.Size(130, 20);
            this.lblDetailCode.TabIndex = 2;
            this.lblDetailCode.Text = "—";
            // 
            // lblDetailNameLbl
            // 
            this.lblDetailNameLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailNameLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailNameLbl.Location = new System.Drawing.Point(15, 173);
            this.lblDetailNameLbl.Name = "lblDetailNameLbl";
            this.lblDetailNameLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailNameLbl.TabIndex = 3;
            this.lblDetailNameLbl.Text = "Họ tên:";
            // 
            // lblDetailName
            // 
            this.lblDetailName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailName.Location = new System.Drawing.Point(87, 173);
            this.lblDetailName.Name = "lblDetailName";
            this.lblDetailName.Size = new System.Drawing.Size(130, 20);
            this.lblDetailName.TabIndex = 4;
            this.lblDetailName.Text = "—";
            // 
            // lblDetailPhoneLbl
            // 
            this.lblDetailPhoneLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailPhoneLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailPhoneLbl.Location = new System.Drawing.Point(15, 201);
            this.lblDetailPhoneLbl.Name = "lblDetailPhoneLbl";
            this.lblDetailPhoneLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailPhoneLbl.TabIndex = 5;
            this.lblDetailPhoneLbl.Text = "SĐT:";
            // 
            // lblDetailPhone
            // 
            this.lblDetailPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailPhone.Location = new System.Drawing.Point(87, 201);
            this.lblDetailPhone.Name = "lblDetailPhone";
            this.lblDetailPhone.Size = new System.Drawing.Size(130, 20);
            this.lblDetailPhone.TabIndex = 6;
            this.lblDetailPhone.Text = "—";
            // 
            // lblDetailEmailLbl
            // 
            this.lblDetailEmailLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailEmailLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailEmailLbl.Location = new System.Drawing.Point(15, 229);
            this.lblDetailEmailLbl.Name = "lblDetailEmailLbl";
            this.lblDetailEmailLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailEmailLbl.TabIndex = 7;
            this.lblDetailEmailLbl.Text = "Email:";
            // 
            // lblDetailEmail
            // 
            this.lblDetailEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailEmail.Location = new System.Drawing.Point(87, 229);
            this.lblDetailEmail.Name = "lblDetailEmail";
            this.lblDetailEmail.Size = new System.Drawing.Size(130, 20);
            this.lblDetailEmail.TabIndex = 8;
            this.lblDetailEmail.Text = "—";
            // 
            // lblDetailBalanceLbl
            // 
            this.lblDetailBalanceLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailBalanceLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailBalanceLbl.Location = new System.Drawing.Point(15, 273);
            this.lblDetailBalanceLbl.Name = "lblDetailBalanceLbl";
            this.lblDetailBalanceLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailBalanceLbl.TabIndex = 9;
            this.lblDetailBalanceLbl.Text = "Số dư:";
            // 
            // lblDetailBalance
            // 
            this.lblDetailBalance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetailBalance.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblDetailBalance.Location = new System.Drawing.Point(87, 273);
            this.lblDetailBalance.Name = "lblDetailBalance";
            this.lblDetailBalance.Size = new System.Drawing.Size(130, 20);
            this.lblDetailBalance.TabIndex = 10;
            this.lblDetailBalance.Text = "—";
            // 
            // lblDetailLevelLbl
            // 
            this.lblDetailLevelLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailLevelLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailLevelLbl.Location = new System.Drawing.Point(15, 301);
            this.lblDetailLevelLbl.Name = "lblDetailLevelLbl";
            this.lblDetailLevelLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailLevelLbl.TabIndex = 11;
            this.lblDetailLevelLbl.Text = "Hàng:";
            // 
            // lblDetailLevel
            // 
            this.lblDetailLevel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailLevel.Location = new System.Drawing.Point(87, 301);
            this.lblDetailLevel.Name = "lblDetailLevel";
            this.lblDetailLevel.Size = new System.Drawing.Size(130, 20);
            this.lblDetailLevel.TabIndex = 12;
            this.lblDetailLevel.Text = "—";
            // 
            // lblDetailSpentLbl
            // 
            this.lblDetailSpentLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailSpentLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailSpentLbl.Location = new System.Drawing.Point(15, 329);
            this.lblDetailSpentLbl.Name = "lblDetailSpentLbl";
            this.lblDetailSpentLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailSpentLbl.TabIndex = 13;
            this.lblDetailSpentLbl.Text = "Tổng chi:";
            // 
            // lblDetailSpent
            // 
            this.lblDetailSpent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailSpent.Location = new System.Drawing.Point(87, 329);
            this.lblDetailSpent.Name = "lblDetailSpent";
            this.lblDetailSpent.Size = new System.Drawing.Size(130, 20);
            this.lblDetailSpent.TabIndex = 14;
            this.lblDetailSpent.Text = "—";
            // 
            // lblDetailPointsLbl
            // 
            this.lblDetailPointsLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailPointsLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblDetailPointsLbl.Location = new System.Drawing.Point(15, 357);
            this.lblDetailPointsLbl.Name = "lblDetailPointsLbl";
            this.lblDetailPointsLbl.Size = new System.Drawing.Size(70, 20);
            this.lblDetailPointsLbl.TabIndex = 15;
            this.lblDetailPointsLbl.Text = "Điểm:";
            // 
            // lblDetailPoints
            // 
            this.lblDetailPoints.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailPoints.Location = new System.Drawing.Point(87, 357);
            this.lblDetailPoints.Name = "lblDetailPoints";
            this.lblDetailPoints.Size = new System.Drawing.Size(130, 20);
            this.lblDetailPoints.TabIndex = 16;
            this.lblDetailPoints.Text = "—";
            // 
            // frmCustomers
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1021, 621);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmCustomers";
            this.Text = "Quản lý khách hàng";
            this.Load += new System.EventHandler(this.frmCustomers_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlDetail.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnTopUp;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnToggleLock;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailCodeLbl;
        private System.Windows.Forms.Label lblDetailCode;
        private System.Windows.Forms.Label lblDetailNameLbl;
        private System.Windows.Forms.Label lblDetailName;
        private System.Windows.Forms.Label lblDetailPhoneLbl;
        private System.Windows.Forms.Label lblDetailPhone;
        private System.Windows.Forms.Label lblDetailEmailLbl;
        private System.Windows.Forms.Label lblDetailEmail;
        private System.Windows.Forms.Label lblDetailBalanceLbl;
        private System.Windows.Forms.Label lblDetailBalance;
        private System.Windows.Forms.Label lblDetailLevelLbl;
        private System.Windows.Forms.Label lblDetailLevel;
        private System.Windows.Forms.Label lblDetailSpentLbl;
        private System.Windows.Forms.Label lblDetailSpent;
        private System.Windows.Forms.Label lblDetailPointsLbl;
        private System.Windows.Forms.Label lblDetailPoints;
    }
}