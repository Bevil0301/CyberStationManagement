

    // ── Designer ─────────────────────────────────────────────────────────────────
    namespace CyberStationManagement.Forms
    {
        partial class frmShiftManagement
        {
            private System.ComponentModel.IContainer components = null;
            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null)) components.Dispose();
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
            this.lblStaffName = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblMon = new System.Windows.Forms.Label();
            this.numMonth = new System.Windows.Forms.NumericUpDown();
            this.lblYr = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvShifts = new System.Windows.Forms.DataGridView();
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.lblSN = new System.Windows.Forms.Label();
            this.cboShiftName = new System.Windows.Forms.ComboBox();
            this.lblWD = new System.Windows.Forms.Label();
            this.dtpWorkDate = new System.Windows.Forms.DateTimePicker();
            this.lblSS = new System.Windows.Forms.Label();
            this.txtShiftStart = new System.Windows.Forms.TextBox();
            this.lblSE = new System.Windows.Forms.Label();
            this.txtShiftEnd = new System.Windows.Forms.TextBox();
            this.btnAddShift = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShifts)).BeginInit();
            this.pnlAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStaffName
            // 
            this.lblStaffName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblStaffName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStaffName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStaffName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.lblStaffName.Location = new System.Drawing.Point(0, 0);
            this.lblStaffName.Name = "lblStaffName";
            this.lblStaffName.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblStaffName.Size = new System.Drawing.Size(720, 30);
            this.lblStaffName.TabIndex = 3;
            this.lblStaffName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlFilter.Controls.Add(this.lblMon);
            this.pnlFilter.Controls.Add(this.numMonth);
            this.pnlFilter.Controls.Add(this.lblYr);
            this.pnlFilter.Controls.Add(this.numYear);
            this.pnlFilter.Controls.Add(this.btnLoad);
            this.pnlFilter.Controls.Add(this.lblSummary);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 30);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(720, 46);
            this.pnlFilter.TabIndex = 2;
            // 
            // lblMon
            // 
            this.lblMon.AutoSize = true;
            this.lblMon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMon.Location = new System.Drawing.Point(8, 14);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(47, 17);
            this.lblMon.TabIndex = 0;
            this.lblMon.Text = "Tháng:";
            // 
            // numMonth
            // 
            this.numMonth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numMonth.Location = new System.Drawing.Point(60, 10);
            this.numMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMonth.Name = "numMonth";
            this.numMonth.Size = new System.Drawing.Size(50, 25);
            this.numMonth.TabIndex = 1;
            this.numMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblYr
            // 
            this.lblYr.AutoSize = true;
            this.lblYr.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblYr.Location = new System.Drawing.Point(120, 14);
            this.lblYr.Name = "lblYr";
            this.lblYr.Size = new System.Drawing.Size(39, 17);
            this.lblYr.TabIndex = 2;
            this.lblYr.Text = "Năm:";
            // 
            // numYear
            // 
            this.numYear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numYear.Location = new System.Drawing.Point(165, 10);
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
            this.numYear.Size = new System.Drawing.Size(75, 25);
            this.numYear.TabIndex = 3;
            this.numYear.Value = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(138)))), ((int)(((byte)(221)))));
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(246, 9);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(80, 28);
            this.btnLoad.TabIndex = 4;
            this.btnLoad.Text = "Xem";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblSummary.Location = new System.Drawing.Point(340, 14);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(0, 17);
            this.lblSummary.TabIndex = 5;
            // 
            // dgvShifts
            // 
            this.dgvShifts.AllowUserToAddRows = false;
            this.dgvShifts.AllowUserToDeleteRows = false;
            this.dgvShifts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvShifts.BackgroundColor = System.Drawing.Color.White;
            this.dgvShifts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvShifts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvShifts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvShifts.Location = new System.Drawing.Point(0, 76);
            this.dgvShifts.Name = "dgvShifts";
            this.dgvShifts.ReadOnly = true;
            this.dgvShifts.RowHeadersVisible = false;
            this.dgvShifts.Size = new System.Drawing.Size(720, 338);
            this.dgvShifts.TabIndex = 0;
            // 
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlAdd.Controls.Add(this.lblSN);
            this.pnlAdd.Controls.Add(this.cboShiftName);
            this.pnlAdd.Controls.Add(this.lblWD);
            this.pnlAdd.Controls.Add(this.dtpWorkDate);
            this.pnlAdd.Controls.Add(this.lblSS);
            this.pnlAdd.Controls.Add(this.txtShiftStart);
            this.pnlAdd.Controls.Add(this.lblSE);
            this.pnlAdd.Controls.Add(this.txtShiftEnd);
            this.pnlAdd.Controls.Add(this.btnAddShift);
            this.pnlAdd.Controls.Add(this.btnClose);
            this.pnlAdd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAdd.Location = new System.Drawing.Point(0, 414);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(720, 86);
            this.pnlAdd.TabIndex = 1;
            // 
            // lblSN
            // 
            this.lblSN.AutoSize = true;
            this.lblSN.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSN.Location = new System.Drawing.Point(8, 10);
            this.lblSN.Name = "lblSN";
            this.lblSN.Size = new System.Drawing.Size(48, 17);
            this.lblSN.TabIndex = 0;
            this.lblSN.Text = "Tên ca:";
            // 
            // cboShiftName
            // 
            this.cboShiftName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShiftName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboShiftName.Location = new System.Drawing.Point(60, 7);
            this.cboShiftName.Name = "cboShiftName";
            this.cboShiftName.Size = new System.Drawing.Size(110, 25);
            this.cboShiftName.TabIndex = 1;
            // 
            // lblWD
            // 
            this.lblWD.AutoSize = true;
            this.lblWD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblWD.Location = new System.Drawing.Point(180, 10);
            this.lblWD.Name = "lblWD";
            this.lblWD.Size = new System.Drawing.Size(42, 17);
            this.lblWD.TabIndex = 2;
            this.lblWD.Text = "Ngày:";
            // 
            // dtpWorkDate
            // 
            this.dtpWorkDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpWorkDate.Location = new System.Drawing.Point(218, 7);
            this.dtpWorkDate.Name = "dtpWorkDate";
            this.dtpWorkDate.Size = new System.Drawing.Size(110, 20);
            this.dtpWorkDate.TabIndex = 3;
            // 
            // lblSS
            // 
            this.lblSS.AutoSize = true;
            this.lblSS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSS.Location = new System.Drawing.Point(8, 44);
            this.lblSS.Name = "lblSS";
            this.lblSS.Size = new System.Drawing.Size(55, 17);
            this.lblSS.TabIndex = 4;
            this.lblSS.Text = "Bắt đầu:";
            // 
            // txtShiftStart
            // 
            this.txtShiftStart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtShiftStart.Location = new System.Drawing.Point(68, 41);
            this.txtShiftStart.Name = "txtShiftStart";
            this.txtShiftStart.Size = new System.Drawing.Size(70, 25);
            this.txtShiftStart.TabIndex = 5;
            // 
            // lblSE
            // 
            this.lblSE.AutoSize = true;
            this.lblSE.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSE.Location = new System.Drawing.Point(150, 44);
            this.lblSE.Name = "lblSE";
            this.lblSE.Size = new System.Drawing.Size(58, 17);
            this.lblSE.TabIndex = 6;
            this.lblSE.Text = "Kết thúc:";
            // 
            // txtShiftEnd
            // 
            this.txtShiftEnd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtShiftEnd.Location = new System.Drawing.Point(216, 41);
            this.txtShiftEnd.Name = "txtShiftEnd";
            this.txtShiftEnd.Size = new System.Drawing.Size(70, 25);
            this.txtShiftEnd.TabIndex = 7;
            // 
            // btnAddShift
            // 
            this.btnAddShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddShift.FlatAppearance.BorderSize = 0;
            this.btnAddShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddShift.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddShift.ForeColor = System.Drawing.Color.White;
            this.btnAddShift.Location = new System.Drawing.Point(300, 41);
            this.btnAddShift.Name = "btnAddShift";
            this.btnAddShift.Size = new System.Drawing.Size(100, 30);
            this.btnAddShift.TabIndex = 8;
            this.btnAddShift.Text = "Thêm ca";
            this.btnAddShift.UseVisualStyleBackColor = false;
            this.btnAddShift.Click += new System.EventHandler(this.btnAddShift_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(414, 41);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 30);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShiftManagement
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 500);
            this.Controls.Add(this.dgvShifts);
            this.Controls.Add(this.pnlAdd);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.lblStaffName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmShiftManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShifts)).EndInit();
            this.pnlAdd.ResumeLayout(false);
            this.pnlAdd.PerformLayout();
            this.ResumeLayout(false);

            }

            private System.Windows.Forms.Label lblStaffName, lblMon, lblYr, lblSummary;
            private System.Windows.Forms.Label lblSN, lblWD, lblSS, lblSE;
            private System.Windows.Forms.Panel pnlFilter, pnlAdd;
            private System.Windows.Forms.NumericUpDown numMonth, numYear;
            private System.Windows.Forms.Button btnLoad, btnAddShift, btnClose;
            private System.Windows.Forms.DataGridView dgvShifts;
            private System.Windows.Forms.ComboBox cboShiftName;
            private System.Windows.Forms.DateTimePicker dtpWorkDate;
            private System.Windows.Forms.TextBox txtShiftStart, txtShiftEnd;
        }
    }