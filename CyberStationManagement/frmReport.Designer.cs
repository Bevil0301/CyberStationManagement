namespace CyberStationManagement.Forms
{
    partial class frmReport
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabReport = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.pnlKpiCards = new System.Windows.Forms.Panel();
            this.btnRefreshKpi = new System.Windows.Forms.Button();
            this.lblKpiDate = new System.Windows.Forms.Label();
            this.tabDaily = new System.Windows.Forms.TabPage();
            this.dgvDaily = new System.Windows.Forms.DataGridView();
            this.pnlDailyFilter = new System.Windows.Forms.Panel();
            this.lblDailyFrom = new System.Windows.Forms.Label();
            this.dtpDailyFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDailyTo = new System.Windows.Forms.Label();
            this.dtpDailyTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoadDaily = new System.Windows.Forms.Button();
            this.btnExportDaily = new System.Windows.Forms.Button();
            this.lblDailyCount = new System.Windows.Forms.Label();
            this.tabMonthly = new System.Windows.Forms.TabPage();
            this.dgvMonthly = new System.Windows.Forms.DataGridView();
            this.pnlMonthlyFilter = new System.Windows.Forms.Panel();
            this.lblYear = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.btnLoadMonthly = new System.Windows.Forms.Button();
            this.btnExportMonthly = new System.Windows.Forms.Button();
            this.tabProducts = new System.Windows.Forms.TabPage();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.pnlProdFilter = new System.Windows.Forms.Panel();
            this.lblProdFrom = new System.Windows.Forms.Label();
            this.dtpProdFrom = new System.Windows.Forms.DateTimePicker();
            this.lblProdTo = new System.Windows.Forms.Label();
            this.dtpProdTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoadProducts = new System.Windows.Forms.Button();
            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.dgvTopCustomers = new System.Windows.Forms.DataGridView();
            this.pnlCustFilter = new System.Windows.Forms.Panel();
            this.lblCustFrom = new System.Windows.Forms.Label();
            this.dtpCustFrom = new System.Windows.Forms.DateTimePicker();
            this.lblCustTo = new System.Windows.Forms.Label();
            this.dtpCustTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoadCustomers = new System.Windows.Forms.Button();
            this.tabSessions = new System.Windows.Forms.TabPage();
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.pnlSessionFilter = new System.Windows.Forms.Panel();
            this.lblSessionFrom = new System.Windows.Forms.Label();
            this.dtpSessionFrom = new System.Windows.Forms.DateTimePicker();
            this.lblSessionTo = new System.Windows.Forms.Label();
            this.dtpSessionTo = new System.Windows.Forms.DateTimePicker();
            this.txtSessionKw = new System.Windows.Forms.TextBox();
            this.btnSearchSession = new System.Windows.Forms.Button();
            this.btnExportSession = new System.Windows.Forms.Button();
            this.lblSessionCount = new System.Windows.Forms.Label();
            this.lblKpi0 = new System.Windows.Forms.Label();
            this.lblKpi1 = new System.Windows.Forms.Label();
            this.lblKpi2 = new System.Windows.Forms.Label();
            this.lblKpi3 = new System.Windows.Forms.Label();
            this.lblKpi4 = new System.Windows.Forms.Label();
            this.lblKpi5 = new System.Windows.Forms.Label();
            this.lblKpi6 = new System.Windows.Forms.Label();
            this.lblKpi7 = new System.Windows.Forms.Label();
            this.tabReport.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.tabDaily.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaily)).BeginInit();
            this.pnlDailyFilter.SuspendLayout();
            this.tabMonthly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonthly)).BeginInit();
            this.pnlMonthlyFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            this.tabProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlProdFilter.SuspendLayout();
            this.tabCustomers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopCustomers)).BeginInit();
            this.pnlCustFilter.SuspendLayout();
            this.tabSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.pnlSessionFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabReport
            // 
            this.tabReport.Controls.Add(this.tabDashboard);
            this.tabReport.Controls.Add(this.tabDaily);
            this.tabReport.Controls.Add(this.tabMonthly);
            this.tabReport.Controls.Add(this.tabProducts);
            this.tabReport.Controls.Add(this.tabCustomers);
            this.tabReport.Controls.Add(this.tabSessions);
            this.tabReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabReport.Location = new System.Drawing.Point(0, 0);
            this.tabReport.Name = "tabReport";
            this.tabReport.SelectedIndex = 0;
            this.tabReport.Size = new System.Drawing.Size(1028, 331);
            this.tabReport.TabIndex = 0;
            this.tabReport.SelectedIndexChanged += new System.EventHandler(this.tabReport_SelectedIndexChanged);
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabDashboard.Controls.Add(this.pnlKpiCards);
            this.tabDashboard.Controls.Add(this.btnRefreshKpi);
            this.tabDashboard.Controls.Add(this.lblKpiDate);
            this.tabDashboard.Location = new System.Drawing.Point(4, 26);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Size = new System.Drawing.Size(1020, 301);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Dashboard";
            // 
            // pnlKpiCards
            // 
            this.pnlKpiCards.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKpiCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.pnlKpiCards.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiCards.Name = "pnlKpiCards";
            this.pnlKpiCards.Size = new System.Drawing.Size(1920, 220);
            this.pnlKpiCards.TabIndex = 0;
            // 
            // btnRefreshKpi
            // 
            this.btnRefreshKpi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnRefreshKpi.FlatAppearance.BorderSize = 0;
            this.btnRefreshKpi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshKpi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefreshKpi.ForeColor = System.Drawing.Color.White;
            this.btnRefreshKpi.Location = new System.Drawing.Point(14, 236);
            this.btnRefreshKpi.Name = "btnRefreshKpi";
            this.btnRefreshKpi.Size = new System.Drawing.Size(110, 32);
            this.btnRefreshKpi.TabIndex = 1;
            this.btnRefreshKpi.Text = "Cap nhat";
            this.btnRefreshKpi.UseVisualStyleBackColor = false;
            this.btnRefreshKpi.Click += new System.EventHandler(this.btnRefreshKpi_Click);
            // 
            // lblKpiDate
            // 
            this.lblKpiDate.AutoSize = true;
            this.lblKpiDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKpiDate.ForeColor = System.Drawing.Color.Gray;
            this.lblKpiDate.Location = new System.Drawing.Point(140, 242);
            this.lblKpiDate.Name = "lblKpiDate";
            this.lblKpiDate.Size = new System.Drawing.Size(0, 15);
            this.lblKpiDate.TabIndex = 2;
            // 
            // tabDaily
            // 
            this.tabDaily.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabDaily.Controls.Add(this.dgvDaily);
            this.tabDaily.Controls.Add(this.pnlDailyFilter);
            this.tabDaily.Location = new System.Drawing.Point(4, 26);
            this.tabDaily.Name = "tabDaily";
            this.tabDaily.Size = new System.Drawing.Size(192, 70);
            this.tabDaily.TabIndex = 1;
            this.tabDaily.Text = "DT Ngay";
            // 
            // dgvDaily
            // 
            this.dgvDaily.AllowUserToAddRows = false;
            this.dgvDaily.AllowUserToDeleteRows = false;
            this.dgvDaily.BackgroundColor = System.Drawing.Color.White;
            this.dgvDaily.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDaily.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDaily.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvDaily.Location = new System.Drawing.Point(0, 50);
            this.dgvDaily.Name = "dgvDaily";
            this.dgvDaily.ReadOnly = true;
            this.dgvDaily.RowHeadersVisible = false;
            this.dgvDaily.RowTemplate.Height = 30;
            this.dgvDaily.Size = new System.Drawing.Size(192, 20);
            this.dgvDaily.TabIndex = 0;
            // 
            // pnlDailyFilter
            // 
            this.pnlDailyFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlDailyFilter.Controls.Add(this.lblDailyFrom);
            this.pnlDailyFilter.Controls.Add(this.dtpDailyFrom);
            this.pnlDailyFilter.Controls.Add(this.lblDailyTo);
            this.pnlDailyFilter.Controls.Add(this.dtpDailyTo);
            this.pnlDailyFilter.Controls.Add(this.btnLoadDaily);
            this.pnlDailyFilter.Controls.Add(this.btnExportDaily);
            this.pnlDailyFilter.Controls.Add(this.lblDailyCount);
            this.pnlDailyFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDailyFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlDailyFilter.Name = "pnlDailyFilter";
            this.pnlDailyFilter.Size = new System.Drawing.Size(192, 50);
            this.pnlDailyFilter.TabIndex = 1;
            // 
            // lblDailyFrom
            // 
            this.lblDailyFrom.AutoSize = true;
            this.lblDailyFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDailyFrom.Location = new System.Drawing.Point(10, 15);
            this.lblDailyFrom.Name = "lblDailyFrom";
            this.lblDailyFrom.Size = new System.Drawing.Size(57, 17);
            this.lblDailyFrom.TabIndex = 0;
            this.lblDailyFrom.Text = "Tu ngay:";
            // 
            // dtpDailyFrom
            // 
            this.dtpDailyFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDailyFrom.Location = new System.Drawing.Point(74, 11);
            this.dtpDailyFrom.Name = "dtpDailyFrom";
            this.dtpDailyFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpDailyFrom.TabIndex = 1;
            this.dtpDailyFrom.Value = new System.DateTime(2026, 3, 18, 0, 0, 0, 0);
            // 
            // lblDailyTo
            // 
            this.lblDailyTo.AutoSize = true;
            this.lblDailyTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDailyTo.Location = new System.Drawing.Point(214, 15);
            this.lblDailyTo.Name = "lblDailyTo";
            this.lblDailyTo.Size = new System.Drawing.Size(33, 17);
            this.lblDailyTo.TabIndex = 2;
            this.lblDailyTo.Text = "den:";
            // 
            // dtpDailyTo
            // 
            this.dtpDailyTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDailyTo.Location = new System.Drawing.Point(246, 11);
            this.dtpDailyTo.Name = "dtpDailyTo";
            this.dtpDailyTo.Size = new System.Drawing.Size(130, 25);
            this.dtpDailyTo.TabIndex = 3;
            this.dtpDailyTo.Value = new System.DateTime(2026, 4, 18, 0, 0, 0, 0);
            // 
            // btnLoadDaily
            // 
            this.btnLoadDaily.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnLoadDaily.FlatAppearance.BorderSize = 0;
            this.btnLoadDaily.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadDaily.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadDaily.ForeColor = System.Drawing.Color.White;
            this.btnLoadDaily.Location = new System.Drawing.Point(388, 10);
            this.btnLoadDaily.Name = "btnLoadDaily";
            this.btnLoadDaily.Size = new System.Drawing.Size(80, 30);
            this.btnLoadDaily.TabIndex = 4;
            this.btnLoadDaily.Text = "Xem";
            this.btnLoadDaily.UseVisualStyleBackColor = false;
            this.btnLoadDaily.Click += new System.EventHandler(this.btnLoadDaily_Click);
            // 
            // btnExportDaily
            // 
            this.btnExportDaily.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnExportDaily.FlatAppearance.BorderSize = 0;
            this.btnExportDaily.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportDaily.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportDaily.ForeColor = System.Drawing.Color.White;
            this.btnExportDaily.Location = new System.Drawing.Point(478, 10);
            this.btnExportDaily.Name = "btnExportDaily";
            this.btnExportDaily.Size = new System.Drawing.Size(90, 30);
            this.btnExportDaily.TabIndex = 5;
            this.btnExportDaily.Text = "Xuat CSV";
            this.btnExportDaily.UseVisualStyleBackColor = false;
            this.btnExportDaily.Click += new System.EventHandler(this.btnExportDaily_Click);
            // 
            // lblDailyCount
            // 
            this.lblDailyCount.AutoSize = true;
            this.lblDailyCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDailyCount.ForeColor = System.Drawing.Color.Gray;
            this.lblDailyCount.Location = new System.Drawing.Point(580, 16);
            this.lblDailyCount.Name = "lblDailyCount";
            this.lblDailyCount.Size = new System.Drawing.Size(0, 15);
            this.lblDailyCount.TabIndex = 6;
            // 
            // tabMonthly
            // 
            this.tabMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabMonthly.Controls.Add(this.dgvMonthly);
            this.tabMonthly.Controls.Add(this.pnlMonthlyFilter);
            this.tabMonthly.Location = new System.Drawing.Point(4, 26);
            this.tabMonthly.Name = "tabMonthly";
            this.tabMonthly.Size = new System.Drawing.Size(192, 70);
            this.tabMonthly.TabIndex = 2;
            this.tabMonthly.Text = "DT Thang";
            // 
            // dgvMonthly
            // 
            this.dgvMonthly.AllowUserToAddRows = false;
            this.dgvMonthly.AllowUserToDeleteRows = false;
            this.dgvMonthly.BackgroundColor = System.Drawing.Color.White;
            this.dgvMonthly.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMonthly.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMonthly.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvMonthly.Location = new System.Drawing.Point(0, 50);
            this.dgvMonthly.Name = "dgvMonthly";
            this.dgvMonthly.ReadOnly = true;
            this.dgvMonthly.RowHeadersVisible = false;
            this.dgvMonthly.RowTemplate.Height = 30;
            this.dgvMonthly.Size = new System.Drawing.Size(192, 20);
            this.dgvMonthly.TabIndex = 0;
            // 
            // pnlMonthlyFilter
            // 
            this.pnlMonthlyFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlMonthlyFilter.Controls.Add(this.lblYear);
            this.pnlMonthlyFilter.Controls.Add(this.numYear);
            this.pnlMonthlyFilter.Controls.Add(this.btnLoadMonthly);
            this.pnlMonthlyFilter.Controls.Add(this.btnExportMonthly);
            this.pnlMonthlyFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMonthlyFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlMonthlyFilter.Name = "pnlMonthlyFilter";
            this.pnlMonthlyFilter.Size = new System.Drawing.Size(192, 50);
            this.pnlMonthlyFilter.TabIndex = 1;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblYear.Location = new System.Drawing.Point(10, 15);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(39, 17);
            this.lblYear.TabIndex = 0;
            this.lblYear.Text = "Nam:";
            // 
            // numYear
            // 
            this.numYear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numYear.Location = new System.Drawing.Point(50, 11);
            this.numYear.Maximum = new decimal(new int[] {
            2099,
            0,
            0,
            0});
            this.numYear.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.numYear.Name = "numYear";
            this.numYear.Size = new System.Drawing.Size(90, 25);
            this.numYear.TabIndex = 1;
            this.numYear.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // btnLoadMonthly
            // 
            this.btnLoadMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnLoadMonthly.FlatAppearance.BorderSize = 0;
            this.btnLoadMonthly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadMonthly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadMonthly.ForeColor = System.Drawing.Color.White;
            this.btnLoadMonthly.Location = new System.Drawing.Point(152, 10);
            this.btnLoadMonthly.Name = "btnLoadMonthly";
            this.btnLoadMonthly.Size = new System.Drawing.Size(80, 30);
            this.btnLoadMonthly.TabIndex = 2;
            this.btnLoadMonthly.Text = "Xem";
            this.btnLoadMonthly.UseVisualStyleBackColor = false;
            this.btnLoadMonthly.Click += new System.EventHandler(this.btnLoadMonthly_Click);
            // 
            // btnExportMonthly
            // 
            this.btnExportMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnExportMonthly.FlatAppearance.BorderSize = 0;
            this.btnExportMonthly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportMonthly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportMonthly.ForeColor = System.Drawing.Color.White;
            this.btnExportMonthly.Location = new System.Drawing.Point(244, 10);
            this.btnExportMonthly.Name = "btnExportMonthly";
            this.btnExportMonthly.Size = new System.Drawing.Size(90, 30);
            this.btnExportMonthly.TabIndex = 3;
            this.btnExportMonthly.Text = "Xuat CSV";
            this.btnExportMonthly.UseVisualStyleBackColor = false;
            this.btnExportMonthly.Click += new System.EventHandler(this.btnExportMonthly_Click);
            // 
            // tabProducts
            // 
            this.tabProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabProducts.Controls.Add(this.dgvProducts);
            this.tabProducts.Controls.Add(this.pnlProdFilter);
            this.tabProducts.Location = new System.Drawing.Point(4, 26);
            this.tabProducts.Name = "tabProducts";
            this.tabProducts.Size = new System.Drawing.Size(192, 70);
            this.tabProducts.TabIndex = 3;
            this.tabProducts.Text = "Top SP";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvProducts.Location = new System.Drawing.Point(0, 50);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowTemplate.Height = 30;
            this.dgvProducts.Size = new System.Drawing.Size(192, 20);
            this.dgvProducts.TabIndex = 0;
            // 
            // pnlProdFilter
            // 
            this.pnlProdFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlProdFilter.Controls.Add(this.lblProdFrom);
            this.pnlProdFilter.Controls.Add(this.dtpProdFrom);
            this.pnlProdFilter.Controls.Add(this.lblProdTo);
            this.pnlProdFilter.Controls.Add(this.dtpProdTo);
            this.pnlProdFilter.Controls.Add(this.btnLoadProducts);
            this.pnlProdFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProdFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlProdFilter.Name = "pnlProdFilter";
            this.pnlProdFilter.Size = new System.Drawing.Size(192, 50);
            this.pnlProdFilter.TabIndex = 1;
            // 
            // lblProdFrom
            // 
            this.lblProdFrom.AutoSize = true;
            this.lblProdFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProdFrom.Location = new System.Drawing.Point(10, 15);
            this.lblProdFrom.Name = "lblProdFrom";
            this.lblProdFrom.Size = new System.Drawing.Size(57, 17);
            this.lblProdFrom.TabIndex = 0;
            this.lblProdFrom.Text = "Tu ngay:";
            // 
            // dtpProdFrom
            // 
            this.dtpProdFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpProdFrom.Location = new System.Drawing.Point(74, 11);
            this.dtpProdFrom.Name = "dtpProdFrom";
            this.dtpProdFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpProdFrom.TabIndex = 1;
            this.dtpProdFrom.Value = new System.DateTime(2026, 3, 18, 0, 0, 0, 0);
            // 
            // lblProdTo
            // 
            this.lblProdTo.AutoSize = true;
            this.lblProdTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProdTo.Location = new System.Drawing.Point(214, 15);
            this.lblProdTo.Name = "lblProdTo";
            this.lblProdTo.Size = new System.Drawing.Size(33, 17);
            this.lblProdTo.TabIndex = 2;
            this.lblProdTo.Text = "den:";
            // 
            // dtpProdTo
            // 
            this.dtpProdTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpProdTo.Location = new System.Drawing.Point(246, 11);
            this.dtpProdTo.Name = "dtpProdTo";
            this.dtpProdTo.Size = new System.Drawing.Size(130, 25);
            this.dtpProdTo.TabIndex = 3;
            this.dtpProdTo.Value = new System.DateTime(2026, 4, 18, 0, 0, 0, 0);
            // 
            // btnLoadProducts
            // 
            this.btnLoadProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnLoadProducts.FlatAppearance.BorderSize = 0;
            this.btnLoadProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadProducts.ForeColor = System.Drawing.Color.White;
            this.btnLoadProducts.Location = new System.Drawing.Point(388, 10);
            this.btnLoadProducts.Name = "btnLoadProducts";
            this.btnLoadProducts.Size = new System.Drawing.Size(80, 30);
            this.btnLoadProducts.TabIndex = 4;
            this.btnLoadProducts.Text = "Xem";
            this.btnLoadProducts.UseVisualStyleBackColor = false;
            this.btnLoadProducts.Click += new System.EventHandler(this.btnLoadProducts_Click);
            // 
            // tabCustomers
            // 
            this.tabCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabCustomers.Controls.Add(this.dgvTopCustomers);
            this.tabCustomers.Controls.Add(this.pnlCustFilter);
            this.tabCustomers.Location = new System.Drawing.Point(4, 26);
            this.tabCustomers.Name = "tabCustomers";
            this.tabCustomers.Size = new System.Drawing.Size(192, 70);
            this.tabCustomers.TabIndex = 4;
            this.tabCustomers.Text = "Top KH";
            // 
            // dgvTopCustomers
            // 
            this.dgvTopCustomers.AllowUserToAddRows = false;
            this.dgvTopCustomers.AllowUserToDeleteRows = false;
            this.dgvTopCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopCustomers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvTopCustomers.Location = new System.Drawing.Point(0, 50);
            this.dgvTopCustomers.Name = "dgvTopCustomers";
            this.dgvTopCustomers.ReadOnly = true;
            this.dgvTopCustomers.RowHeadersVisible = false;
            this.dgvTopCustomers.RowTemplate.Height = 30;
            this.dgvTopCustomers.Size = new System.Drawing.Size(192, 20);
            this.dgvTopCustomers.TabIndex = 0;
            // 
            // pnlCustFilter
            // 
            this.pnlCustFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlCustFilter.Controls.Add(this.lblCustFrom);
            this.pnlCustFilter.Controls.Add(this.dtpCustFrom);
            this.pnlCustFilter.Controls.Add(this.lblCustTo);
            this.pnlCustFilter.Controls.Add(this.dtpCustTo);
            this.pnlCustFilter.Controls.Add(this.btnLoadCustomers);
            this.pnlCustFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlCustFilter.Name = "pnlCustFilter";
            this.pnlCustFilter.Size = new System.Drawing.Size(192, 50);
            this.pnlCustFilter.TabIndex = 1;
            // 
            // lblCustFrom
            // 
            this.lblCustFrom.AutoSize = true;
            this.lblCustFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCustFrom.Location = new System.Drawing.Point(10, 15);
            this.lblCustFrom.Name = "lblCustFrom";
            this.lblCustFrom.Size = new System.Drawing.Size(57, 17);
            this.lblCustFrom.TabIndex = 0;
            this.lblCustFrom.Text = "Tu ngay:";
            // 
            // dtpCustFrom
            // 
            this.dtpCustFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCustFrom.Location = new System.Drawing.Point(74, 11);
            this.dtpCustFrom.Name = "dtpCustFrom";
            this.dtpCustFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpCustFrom.TabIndex = 1;
            this.dtpCustFrom.Value = new System.DateTime(2026, 3, 18, 0, 0, 0, 0);
            // 
            // lblCustTo
            // 
            this.lblCustTo.AutoSize = true;
            this.lblCustTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCustTo.Location = new System.Drawing.Point(214, 15);
            this.lblCustTo.Name = "lblCustTo";
            this.lblCustTo.Size = new System.Drawing.Size(33, 17);
            this.lblCustTo.TabIndex = 2;
            this.lblCustTo.Text = "den:";
            // 
            // dtpCustTo
            // 
            this.dtpCustTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCustTo.Location = new System.Drawing.Point(246, 11);
            this.dtpCustTo.Name = "dtpCustTo";
            this.dtpCustTo.Size = new System.Drawing.Size(130, 25);
            this.dtpCustTo.TabIndex = 3;
            this.dtpCustTo.Value = new System.DateTime(2026, 4, 18, 0, 0, 0, 0);
            // 
            // btnLoadCustomers
            // 
            this.btnLoadCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnLoadCustomers.FlatAppearance.BorderSize = 0;
            this.btnLoadCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadCustomers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadCustomers.ForeColor = System.Drawing.Color.White;
            this.btnLoadCustomers.Location = new System.Drawing.Point(388, 10);
            this.btnLoadCustomers.Name = "btnLoadCustomers";
            this.btnLoadCustomers.Size = new System.Drawing.Size(80, 30);
            this.btnLoadCustomers.TabIndex = 4;
            this.btnLoadCustomers.Text = "Xem";
            this.btnLoadCustomers.UseVisualStyleBackColor = false;
            this.btnLoadCustomers.Click += new System.EventHandler(this.btnLoadCustomers_Click);
            // 
            // tabSessions
            // 
            this.tabSessions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.tabSessions.Controls.Add(this.dgvSessions);
            this.tabSessions.Controls.Add(this.pnlSessionFilter);
            this.tabSessions.Location = new System.Drawing.Point(4, 26);
            this.tabSessions.Name = "tabSessions";
            this.tabSessions.Size = new System.Drawing.Size(192, 70);
            this.tabSessions.TabIndex = 5;
            this.tabSessions.Text = "Tim phien";
            // 
            // dgvSessions
            // 
            this.dgvSessions.AllowUserToAddRows = false;
            this.dgvSessions.AllowUserToDeleteRows = false;
            this.dgvSessions.BackgroundColor = System.Drawing.Color.White;
            this.dgvSessions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSessions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSessions.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvSessions.Location = new System.Drawing.Point(0, 50);
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.ReadOnly = true;
            this.dgvSessions.RowHeadersVisible = false;
            this.dgvSessions.RowTemplate.Height = 30;
            this.dgvSessions.Size = new System.Drawing.Size(192, 20);
            this.dgvSessions.TabIndex = 0;
            // 
            // pnlSessionFilter
            // 
            this.pnlSessionFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlSessionFilter.Controls.Add(this.lblSessionFrom);
            this.pnlSessionFilter.Controls.Add(this.dtpSessionFrom);
            this.pnlSessionFilter.Controls.Add(this.lblSessionTo);
            this.pnlSessionFilter.Controls.Add(this.dtpSessionTo);
            this.pnlSessionFilter.Controls.Add(this.txtSessionKw);
            this.pnlSessionFilter.Controls.Add(this.btnSearchSession);
            this.pnlSessionFilter.Controls.Add(this.btnExportSession);
            this.pnlSessionFilter.Controls.Add(this.lblSessionCount);
            this.pnlSessionFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSessionFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlSessionFilter.Name = "pnlSessionFilter";
            this.pnlSessionFilter.Size = new System.Drawing.Size(192, 50);
            this.pnlSessionFilter.TabIndex = 1;
            // 
            // lblSessionFrom
            // 
            this.lblSessionFrom.AutoSize = true;
            this.lblSessionFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSessionFrom.Location = new System.Drawing.Point(10, 15);
            this.lblSessionFrom.Name = "lblSessionFrom";
            this.lblSessionFrom.Size = new System.Drawing.Size(57, 17);
            this.lblSessionFrom.TabIndex = 0;
            this.lblSessionFrom.Text = "Tu ngay:";
            // 
            // dtpSessionFrom
            // 
            this.dtpSessionFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSessionFrom.Location = new System.Drawing.Point(74, 11);
            this.dtpSessionFrom.Name = "dtpSessionFrom";
            this.dtpSessionFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpSessionFrom.TabIndex = 1;
            this.dtpSessionFrom.Value = new System.DateTime(2026, 3, 18, 0, 0, 0, 0);
            // 
            // lblSessionTo
            // 
            this.lblSessionTo.AutoSize = true;
            this.lblSessionTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSessionTo.Location = new System.Drawing.Point(214, 15);
            this.lblSessionTo.Name = "lblSessionTo";
            this.lblSessionTo.Size = new System.Drawing.Size(33, 17);
            this.lblSessionTo.TabIndex = 2;
            this.lblSessionTo.Text = "den:";
            // 
            // dtpSessionTo
            // 
            this.dtpSessionTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSessionTo.Location = new System.Drawing.Point(246, 11);
            this.dtpSessionTo.Name = "dtpSessionTo";
            this.dtpSessionTo.Size = new System.Drawing.Size(130, 25);
            this.dtpSessionTo.TabIndex = 3;
            this.dtpSessionTo.Value = new System.DateTime(2026, 4, 18, 0, 0, 0, 0);
            // 
            // txtSessionKw
            // 
            this.txtSessionKw.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSessionKw.Location = new System.Drawing.Point(388, 12);
            this.txtSessionKw.Name = "txtSessionKw";
            this.txtSessionKw.Size = new System.Drawing.Size(140, 24);
            this.txtSessionKw.TabIndex = 4;
            // 
            // btnSearchSession
            // 
            this.btnSearchSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnSearchSession.FlatAppearance.BorderSize = 0;
            this.btnSearchSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchSession.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchSession.ForeColor = System.Drawing.Color.White;
            this.btnSearchSession.Location = new System.Drawing.Point(538, 10);
            this.btnSearchSession.Name = "btnSearchSession";
            this.btnSearchSession.Size = new System.Drawing.Size(70, 30);
            this.btnSearchSession.TabIndex = 5;
            this.btnSearchSession.Text = "Tim";
            this.btnSearchSession.UseVisualStyleBackColor = false;
            this.btnSearchSession.Click += new System.EventHandler(this.btnSearchSession_Click);
            // 
            // btnExportSession
            // 
            this.btnExportSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnExportSession.FlatAppearance.BorderSize = 0;
            this.btnExportSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportSession.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportSession.ForeColor = System.Drawing.Color.White;
            this.btnExportSession.Location = new System.Drawing.Point(618, 10);
            this.btnExportSession.Name = "btnExportSession";
            this.btnExportSession.Size = new System.Drawing.Size(90, 30);
            this.btnExportSession.TabIndex = 6;
            this.btnExportSession.Text = "Xuat CSV";
            this.btnExportSession.UseVisualStyleBackColor = false;
            this.btnExportSession.Click += new System.EventHandler(this.btnExportSession_Click);
            // 
            // lblSessionCount
            // 
            this.lblSessionCount.AutoSize = true;
            this.lblSessionCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSessionCount.ForeColor = System.Drawing.Color.Gray;
            this.lblSessionCount.Location = new System.Drawing.Point(720, 16);
            this.lblSessionCount.Name = "lblSessionCount";
            this.lblSessionCount.Size = new System.Drawing.Size(0, 15);
            this.lblSessionCount.TabIndex = 7;
            // 
            // lblKpi0
            // 
            this.lblKpi0.Location = new System.Drawing.Point(0, 0);
            this.lblKpi0.Name = "lblKpi0";
            this.lblKpi0.Size = new System.Drawing.Size(100, 23);
            this.lblKpi0.TabIndex = 0;
            // 
            // lblKpi1
            // 
            this.lblKpi1.Location = new System.Drawing.Point(0, 0);
            this.lblKpi1.Name = "lblKpi1";
            this.lblKpi1.Size = new System.Drawing.Size(100, 23);
            this.lblKpi1.TabIndex = 0;
            // 
            // lblKpi2
            // 
            this.lblKpi2.Location = new System.Drawing.Point(0, 0);
            this.lblKpi2.Name = "lblKpi2";
            this.lblKpi2.Size = new System.Drawing.Size(100, 23);
            this.lblKpi2.TabIndex = 0;
            // 
            // lblKpi3
            // 
            this.lblKpi3.Location = new System.Drawing.Point(0, 0);
            this.lblKpi3.Name = "lblKpi3";
            this.lblKpi3.Size = new System.Drawing.Size(100, 23);
            this.lblKpi3.TabIndex = 0;
            // 
            // lblKpi4
            // 
            this.lblKpi4.Location = new System.Drawing.Point(0, 0);
            this.lblKpi4.Name = "lblKpi4";
            this.lblKpi4.Size = new System.Drawing.Size(100, 23);
            this.lblKpi4.TabIndex = 0;
            // 
            // lblKpi5
            // 
            this.lblKpi5.Location = new System.Drawing.Point(0, 0);
            this.lblKpi5.Name = "lblKpi5";
            this.lblKpi5.Size = new System.Drawing.Size(100, 23);
            this.lblKpi5.TabIndex = 0;
            // 
            // lblKpi6
            // 
            this.lblKpi6.Location = new System.Drawing.Point(0, 0);
            this.lblKpi6.Name = "lblKpi6";
            this.lblKpi6.Size = new System.Drawing.Size(100, 23);
            this.lblKpi6.TabIndex = 0;
            // 
            // lblKpi7
            // 
            this.lblKpi7.Location = new System.Drawing.Point(0, 0);
            this.lblKpi7.Name = "lblKpi7";
            this.lblKpi7.Size = new System.Drawing.Size(100, 23);
            this.lblKpi7.TabIndex = 0;
            // 
            // frmReport
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1028, 331);
            this.Controls.Add(this.tabReport);
            this.Name = "frmReport";
            this.Text = "Bao cao thong ke";
            this.Load += new System.EventHandler(this.frmReport_Load);
            this.tabReport.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.tabDashboard.PerformLayout();
            this.tabDaily.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaily)).EndInit();
            this.pnlDailyFilter.ResumeLayout(false);
            this.pnlDailyFilter.PerformLayout();
            this.tabMonthly.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonthly)).EndInit();
            this.pnlMonthlyFilter.ResumeLayout(false);
            this.pnlMonthlyFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            this.tabProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlProdFilter.ResumeLayout(false);
            this.pnlProdFilter.PerformLayout();
            this.tabCustomers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopCustomers)).EndInit();
            this.pnlCustFilter.ResumeLayout(false);
            this.pnlCustFilter.PerformLayout();
            this.tabSessions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.pnlSessionFilter.ResumeLayout(false);
            this.pnlSessionFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabReport;
        private System.Windows.Forms.TabPage tabDashboard, tabDaily, tabMonthly, tabProducts, tabCustomers, tabSessions;
        private System.Windows.Forms.Panel pnlKpiCards;
        private System.Windows.Forms.Label lblKpi0, lblKpi1, lblKpi2, lblKpi3, lblKpi4, lblKpi5, lblKpi6, lblKpi7;
        private System.Windows.Forms.Button btnRefreshKpi;
        private System.Windows.Forms.Label lblKpiDate;
        private System.Windows.Forms.Panel pnlDailyFilter;
        private System.Windows.Forms.Label lblDailyFrom, lblDailyTo, lblDailyCount;
        private System.Windows.Forms.DateTimePicker dtpDailyFrom, dtpDailyTo;
        private System.Windows.Forms.Button btnLoadDaily, btnExportDaily;
        private System.Windows.Forms.DataGridView dgvDaily;
        private System.Windows.Forms.Panel pnlMonthlyFilter;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Button btnLoadMonthly, btnExportMonthly;
        private System.Windows.Forms.DataGridView dgvMonthly;
        private System.Windows.Forms.Panel pnlProdFilter;
        private System.Windows.Forms.Label lblProdFrom, lblProdTo;
        private System.Windows.Forms.DateTimePicker dtpProdFrom, dtpProdTo;
        private System.Windows.Forms.Button btnLoadProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel pnlCustFilter;
        private System.Windows.Forms.Label lblCustFrom, lblCustTo;
        private System.Windows.Forms.DateTimePicker dtpCustFrom, dtpCustTo;
        private System.Windows.Forms.Button btnLoadCustomers;
        private System.Windows.Forms.DataGridView dgvTopCustomers;
        private System.Windows.Forms.Panel pnlSessionFilter;
        private System.Windows.Forms.Label lblSessionFrom, lblSessionTo, lblSessionCount;
        private System.Windows.Forms.DateTimePicker dtpSessionFrom, dtpSessionTo;
        private System.Windows.Forms.TextBox txtSessionKw;
        private System.Windows.Forms.Button btnSearchSession, btnExportSession;
        private System.Windows.Forms.DataGridView dgvSessions;
    }
}