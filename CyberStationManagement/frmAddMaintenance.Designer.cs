namespace CyberStationManagement.Forms
{
    
    // ── Designer ─────────────────────────────────────────────────────────
    partial class frmAddMaintenance
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblPcInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.lblTypeL = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lblIssueL = new System.Windows.Forms.Label();
            this.txtIssue = new System.Windows.Forms.TextBox();
            this.lblCostL = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.lblNoteL = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.pnlHeader.Controls.Add(this.lblPcInfo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(487, 64);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblPcInfo
            // 
            this.lblPcInfo.AutoSize = true;
            this.lblPcInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPcInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblPcInfo.Location = new System.Drawing.Point(14, 34);
            this.lblPcInfo.Name = "lblPcInfo";
            this.lblPcInfo.Size = new System.Drawing.Size(0, 15);
            this.lblPcInfo.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(219, 23);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "TẠO YÊU CẦU BẢO TRÌ";
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.lblTypeL);
            this.pnlBody.Controls.Add(this.cboType);
            this.pnlBody.Controls.Add(this.lblIssueL);
            this.pnlBody.Controls.Add(this.txtIssue);
            this.pnlBody.Controls.Add(this.lblCostL);
            this.pnlBody.Controls.Add(this.numCost);
            this.pnlBody.Controls.Add(this.lblNoteL);
            this.pnlBody.Controls.Add(this.txtNote);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 64);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(487, 220);
            this.pnlBody.TabIndex = 0;
            // 
            // lblTypeL
            // 
            this.lblTypeL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblTypeL.Location = new System.Drawing.Point(14, 13);
            this.lblTypeL.Name = "lblTypeL";
            this.lblTypeL.Size = new System.Drawing.Size(120, 22);
            this.lblTypeL.TabIndex = 0;
            this.lblTypeL.Text = "Loại bảo trì:";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.cboType.Location = new System.Drawing.Point(151, 11);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(180, 23);
            this.cboType.TabIndex = 1;
            // 
            // lblIssueL
            // 
            this.lblIssueL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblIssueL.Location = new System.Drawing.Point(14, 50);
            this.lblIssueL.Name = "lblIssueL";
            this.lblIssueL.Size = new System.Drawing.Size(120, 22);
            this.lblIssueL.TabIndex = 2;
            this.lblIssueL.Text = "Mô tả vấn đề:";
            // 
            // txtIssue
            // 
            this.txtIssue.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtIssue.Location = new System.Drawing.Point(151, 47);
            this.txtIssue.Multiline = true;
            this.txtIssue.Name = "txtIssue";
            this.txtIssue.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtIssue.Size = new System.Drawing.Size(280, 60);
            this.txtIssue.TabIndex = 3;
            // 
            // lblCostL
            // 
            this.lblCostL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCostL.Location = new System.Drawing.Point(14, 122);
            this.lblCostL.Name = "lblCostL";
            this.lblCostL.Size = new System.Drawing.Size(140, 22);
            this.lblCostL.TabIndex = 4;
            this.lblCostL.Text = "Chi phí dự kiến:";
            // 
            // numCost
            // 
            this.numCost.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.numCost.Location = new System.Drawing.Point(151, 119);
            this.numCost.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numCost.Name = "numCost";
            this.numCost.Size = new System.Drawing.Size(180, 23);
            this.numCost.TabIndex = 5;
            this.numCost.ThousandsSeparator = true;
            // 
            // lblNoteL
            // 
            this.lblNoteL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblNoteL.Location = new System.Drawing.Point(14, 160);
            this.lblNoteL.Name = "lblNoteL";
            this.lblNoteL.Size = new System.Drawing.Size(120, 22);
            this.lblNoteL.TabIndex = 6;
            this.lblNoteL.Text = "Ghi chú:";
            // 
            // txtNote
            // 
            this.txtNote.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtNote.Location = new System.Drawing.Point(151, 157);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(280, 50);
            this.txtNote.TabIndex = 7;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 296);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(487, 54);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(111, 8);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 34);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Tạo yêu cầu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(255, 8);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmAddMaintenance
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(487, 350);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddMaintenance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo bảo trì";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader, pnlBody, pnlFooter;
        private System.Windows.Forms.Label lblTitle, lblPcInfo, lblTypeL, lblIssueL, lblCostL, lblNoteL;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.TextBox txtIssue, txtNote;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.Button btnSave, btnCancel;
    }
}