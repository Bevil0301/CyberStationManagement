namespace CyberStationManagement.Forms
{
    partial class frmTopUp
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.lblNameLbl = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblCodeLbl = new System.Windows.Forms.Label();
            this.lblCustomerCode = new System.Windows.Forms.Label();
            this.lblBalanceLbl = new System.Windows.Forms.Label();
            this.lblCurrentBalance = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblAmountLbl = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.btnQ50 = new System.Windows.Forms.Button();
            this.btnQ100 = new System.Windows.Forms.Button();
            this.btnQ200 = new System.Windows.Forms.Button();
            this.btnQ500 = new System.Windows.Forms.Button();
            this.lblBonus = new System.Windows.Forms.Label();
            this.lblNewBalanceLbl = new System.Windows.Forms.Label();
            this.lblNewBalance = new System.Windows.Forms.Label();
            this.lblPaymentLbl = new System.Windows.Forms.Label();
            this.cboPayment = new System.Windows.Forms.ComboBox();
            this.lblNoteLbl = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(460, 50);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(460, 50);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "NẠP TIỀN TÀI KHOẢN";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInfo
            // 
            this.pnlInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(240)))));
            this.pnlInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInfo.Controls.Add(this.lblNameLbl);
            this.pnlInfo.Controls.Add(this.lblCustomerName);
            this.pnlInfo.Controls.Add(this.lblCodeLbl);
            this.pnlInfo.Controls.Add(this.lblCustomerCode);
            this.pnlInfo.Controls.Add(this.lblBalanceLbl);
            this.pnlInfo.Controls.Add(this.lblCurrentBalance);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInfo.Location = new System.Drawing.Point(0, 50);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(460, 82);
            this.pnlInfo.TabIndex = 1;
            // 
            // lblNameLbl
            // 
            this.lblNameLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNameLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblNameLbl.Location = new System.Drawing.Point(14, 8);
            this.lblNameLbl.Name = "lblNameLbl";
            this.lblNameLbl.Size = new System.Drawing.Size(120, 20);
            this.lblNameLbl.TabIndex = 0;
            this.lblNameLbl.Text = "Khách hàng:";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.Location = new System.Drawing.Point(140, 8);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(280, 20);
            this.lblCustomerName.TabIndex = 1;
            this.lblCustomerName.Text = "—";
            // 
            // lblCodeLbl
            // 
            this.lblCodeLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCodeLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblCodeLbl.Location = new System.Drawing.Point(14, 32);
            this.lblCodeLbl.Name = "lblCodeLbl";
            this.lblCodeLbl.Size = new System.Drawing.Size(120, 20);
            this.lblCodeLbl.TabIndex = 2;
            this.lblCodeLbl.Text = "Mã KH:";
            // 
            // lblCustomerCode
            // 
            this.lblCustomerCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerCode.Location = new System.Drawing.Point(140, 32);
            this.lblCustomerCode.Name = "lblCustomerCode";
            this.lblCustomerCode.Size = new System.Drawing.Size(280, 20);
            this.lblCustomerCode.TabIndex = 3;
            this.lblCustomerCode.Text = "—";
            // 
            // lblBalanceLbl
            // 
            this.lblBalanceLbl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBalanceLbl.ForeColor = System.Drawing.Color.Gray;
            this.lblBalanceLbl.Location = new System.Drawing.Point(14, 56);
            this.lblBalanceLbl.Name = "lblBalanceLbl";
            this.lblBalanceLbl.Size = new System.Drawing.Size(120, 20);
            this.lblBalanceLbl.TabIndex = 4;
            this.lblBalanceLbl.Text = "Số dư hiện tại:";
            // 
            // lblCurrentBalance
            // 
            this.lblCurrentBalance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentBalance.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblCurrentBalance.Location = new System.Drawing.Point(140, 56);
            this.lblCurrentBalance.Name = "lblCurrentBalance";
            this.lblCurrentBalance.Size = new System.Drawing.Size(280, 20);
            this.lblCurrentBalance.TabIndex = 5;
            this.lblCurrentBalance.Text = "0 đ";
            // 
            // pnlForm
            // 
            this.pnlForm.Controls.Add(this.lblAmountLbl);
            this.pnlForm.Controls.Add(this.numAmount);
            this.pnlForm.Controls.Add(this.btnQ50);
            this.pnlForm.Controls.Add(this.btnQ100);
            this.pnlForm.Controls.Add(this.btnQ200);
            this.pnlForm.Controls.Add(this.btnQ500);
            this.pnlForm.Controls.Add(this.lblBonus);
            this.pnlForm.Controls.Add(this.lblNewBalanceLbl);
            this.pnlForm.Controls.Add(this.lblNewBalance);
            this.pnlForm.Controls.Add(this.lblPaymentLbl);
            this.pnlForm.Controls.Add(this.cboPayment);
            this.pnlForm.Controls.Add(this.lblNoteLbl);
            this.pnlForm.Controls.Add(this.txtNote);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlForm.Location = new System.Drawing.Point(0, 132);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(460, 230);
            this.pnlForm.TabIndex = 0;
            // 
            // lblAmountLbl
            // 
            this.lblAmountLbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAmountLbl.Location = new System.Drawing.Point(14, 12);
            this.lblAmountLbl.Name = "lblAmountLbl";
            this.lblAmountLbl.Size = new System.Drawing.Size(130, 22);
            this.lblAmountLbl.TabIndex = 0;
            this.lblAmountLbl.Text = "Số tiền nạp (đ):";
            // 
            // numAmount
            // 
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.numAmount.Location = new System.Drawing.Point(150, 10);
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(200, 27);
            this.numAmount.TabIndex = 1;
            this.numAmount.ValueChanged += new System.EventHandler(this.numAmount_ValueChanged);
            // 
            // btnQ50
            // 
            this.btnQ50.BackColor = System.Drawing.Color.White;
            this.btnQ50.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQ50.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQ50.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ50.Location = new System.Drawing.Point(14, 44);
            this.btnQ50.Name = "btnQ50";
            this.btnQ50.Size = new System.Drawing.Size(72, 30);
            this.btnQ50.TabIndex = 2;
            this.btnQ50.Tag = "50000";
            this.btnQ50.Text = "50k";
            this.btnQ50.UseVisualStyleBackColor = false;
            this.btnQ50.Click += new System.EventHandler(this.btnQuick_Click);
            // 
            // btnQ100
            // 
            this.btnQ100.BackColor = System.Drawing.Color.White;
            this.btnQ100.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQ100.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQ100.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ100.Location = new System.Drawing.Point(94, 44);
            this.btnQ100.Name = "btnQ100";
            this.btnQ100.Size = new System.Drawing.Size(72, 30);
            this.btnQ100.TabIndex = 3;
            this.btnQ100.Tag = "100000";
            this.btnQ100.Text = "100k";
            this.btnQ100.UseVisualStyleBackColor = false;
            this.btnQ100.Click += new System.EventHandler(this.btnQuick_Click);
            // 
            // btnQ200
            // 
            this.btnQ200.BackColor = System.Drawing.Color.White;
            this.btnQ200.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ200.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQ200.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQ200.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ200.Location = new System.Drawing.Point(174, 44);
            this.btnQ200.Name = "btnQ200";
            this.btnQ200.Size = new System.Drawing.Size(72, 30);
            this.btnQ200.TabIndex = 4;
            this.btnQ200.Tag = "200000";
            this.btnQ200.Text = "200k";
            this.btnQ200.UseVisualStyleBackColor = false;
            this.btnQ200.Click += new System.EventHandler(this.btnQuick_Click);
            // 
            // btnQ500
            // 
            this.btnQ500.BackColor = System.Drawing.Color.White;
            this.btnQ500.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ500.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQ500.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQ500.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnQ500.Location = new System.Drawing.Point(254, 44);
            this.btnQ500.Name = "btnQ500";
            this.btnQ500.Size = new System.Drawing.Size(72, 30);
            this.btnQ500.TabIndex = 5;
            this.btnQ500.Tag = "500000";
            this.btnQ500.Text = "500k";
            this.btnQ500.UseVisualStyleBackColor = false;
            this.btnQ500.Click += new System.EventHandler(this.btnQuick_Click);
            // 
            // lblBonus
            // 
            this.lblBonus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblBonus.Location = new System.Drawing.Point(14, 84);
            this.lblBonus.Name = "lblBonus";
            this.lblBonus.Size = new System.Drawing.Size(400, 22);
            this.lblBonus.TabIndex = 6;
            // 
            // lblNewBalanceLbl
            // 
            this.lblNewBalanceLbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewBalanceLbl.Location = new System.Drawing.Point(14, 114);
            this.lblNewBalanceLbl.Name = "lblNewBalanceLbl";
            this.lblNewBalanceLbl.Size = new System.Drawing.Size(130, 22);
            this.lblNewBalanceLbl.TabIndex = 7;
            this.lblNewBalanceLbl.Text = "Số dư sau nạp:";
            // 
            // lblNewBalance
            // 
            this.lblNewBalance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewBalance.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblNewBalance.Location = new System.Drawing.Point(150, 114);
            this.lblNewBalance.Name = "lblNewBalance";
            this.lblNewBalance.Size = new System.Drawing.Size(200, 22);
            this.lblNewBalance.TabIndex = 8;
            this.lblNewBalance.Text = "0 đ";
            // 
            // lblPaymentLbl
            // 
            this.lblPaymentLbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPaymentLbl.Location = new System.Drawing.Point(14, 146);
            this.lblPaymentLbl.Name = "lblPaymentLbl";
            this.lblPaymentLbl.Size = new System.Drawing.Size(130, 22);
            this.lblPaymentLbl.TabIndex = 9;
            this.lblPaymentLbl.Text = "Hình thức TT:";
            // 
            // cboPayment
            // 
            this.cboPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPayment.Location = new System.Drawing.Point(150, 144);
            this.cboPayment.Name = "cboPayment";
            this.cboPayment.Size = new System.Drawing.Size(180, 25);
            this.cboPayment.TabIndex = 10;
            // 
            // lblNoteLbl
            // 
            this.lblNoteLbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNoteLbl.Location = new System.Drawing.Point(14, 182);
            this.lblNoteLbl.Name = "lblNoteLbl";
            this.lblNoteLbl.Size = new System.Drawing.Size(130, 22);
            this.lblNoteLbl.TabIndex = 11;
            this.lblNoteLbl.Text = "Ghi chú:";
            // 
            // txtNote
            // 
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNote.Location = new System.Drawing.Point(150, 180);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(240, 25);
            this.txtNote.TabIndex = 12;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlFooter.Controls.Add(this.btnConfirm);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 376);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(460, 54);
            this.pnlFooter.TabIndex = 3;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(80, 10);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(140, 34);
            this.btnConfirm.TabIndex = 0;
            this.btnConfirm.Text = "Xác nhận nạp";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(234, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 34);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Huỷ";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmTopUp
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 430);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTopUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nạp tiền";
            this.pnlHeader.ResumeLayout(false);
            this.pnlInfo.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblNameLbl, lblCustomerName;
        private System.Windows.Forms.Label lblCodeLbl, lblCustomerCode;
        private System.Windows.Forms.Label lblBalanceLbl, lblCurrentBalance;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblAmountLbl;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Button btnQ50, btnQ100, btnQ200, btnQ500;
        private System.Windows.Forms.Label lblBonus;
        private System.Windows.Forms.Label lblNewBalanceLbl, lblNewBalance;
        private System.Windows.Forms.Label lblPaymentLbl;
        private System.Windows.Forms.ComboBox cboPayment;
        private System.Windows.Forms.Label lblNoteLbl;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnConfirm, btnCancel;
    }
}