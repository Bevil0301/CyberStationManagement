namespace CyberStationManagement.Forms
{
    partial class frmOpenSession
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblComputerInfo = new System.Windows.Forms.Label();
            this.lblKHLabel = new System.Windows.Forms.Label();
            this.txtCustomerCode = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblTenLabel = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblSoDuLabel = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.divider = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblComputerInfo
            // 
            this.lblComputerInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(253)))));
            this.lblComputerInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblComputerInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblComputerInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(44)))), ((int)(((byte)(83)))));
            this.lblComputerInfo.Location = new System.Drawing.Point(12, 12);
            this.lblComputerInfo.Name = "lblComputerInfo";
            this.lblComputerInfo.Size = new System.Drawing.Size(390, 36);
            this.lblComputerInfo.TabIndex = 0;
            this.lblComputerInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKHLabel
            // 
            this.lblKHLabel.AutoSize = true;
            this.lblKHLabel.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.lblKHLabel.Location = new System.Drawing.Point(12, 64);
            this.lblKHLabel.Name = "lblKHLabel";
            this.lblKHLabel.Size = new System.Drawing.Size(259, 14);
            this.lblKHLabel.TabIndex = 1;
            this.lblKHLabel.Text = "Mã khách hàng (bỏ trống = vãng lai):";
            // 
            // txtCustomerCode
            // 
            this.txtCustomerCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerCode.Location = new System.Drawing.Point(12, 84);
            this.txtCustomerCode.Name = "txtCustomerCode";
            this.txtCustomerCode.Size = new System.Drawing.Size(280, 25);
            this.txtCustomerCode.TabIndex = 2;
            this.txtCustomerCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerCode_KeyDown);
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(302, 83);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(100, 28);
            this.btnFind.TabIndex = 3;
            this.btnFind.Text = "Tìm KH";
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lblTenLabel
            // 
            this.lblTenLabel.AutoSize = true;
            this.lblTenLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenLabel.Location = new System.Drawing.Point(12, 124);
            this.lblTenLabel.Name = "lblTenLabel";
            this.lblTenLabel.Size = new System.Drawing.Size(96, 15);
            this.lblTenLabel.TabIndex = 4;
            this.lblTenLabel.Text = "Tên khách hàng:";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomerName.ForeColor = System.Drawing.Color.Green;
            this.lblCustomerName.Location = new System.Drawing.Point(12, 144);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(390, 24);
            this.lblCustomerName.TabIndex = 5;
            // 
            // lblSoDuLabel
            // 
            this.lblSoDuLabel.AutoSize = true;
            this.lblSoDuLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoDuLabel.Location = new System.Drawing.Point(12, 176);
            this.lblSoDuLabel.Name = "lblSoDuLabel";
            this.lblSoDuLabel.Size = new System.Drawing.Size(96, 15);
            this.lblSoDuLabel.TabIndex = 6;
            this.lblSoDuLabel.Text = "Số dư tài khoản:";
            // 
            // lblBalance
            // 
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(87)))), ((int)(((byte)(36)))));
            this.lblBalance.Location = new System.Drawing.Point(12, 196);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(390, 24);
            this.lblBalance.TabIndex = 7;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(268, 244);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(134, 32);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "Xác nhận mở phiên";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(172, 244);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // divider
            // 
            this.divider.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.divider.Location = new System.Drawing.Point(12, 232);
            this.divider.Name = "divider";
            this.divider.Size = new System.Drawing.Size(390, 2);
            this.divider.TabIndex = 8;
            // 
            // frmOpenSession
            // 
            this.ClientSize = new System.Drawing.Size(420, 295);
            this.Controls.Add(this.lblComputerInfo);
            this.Controls.Add(this.lblKHLabel);
            this.Controls.Add(this.txtCustomerCode);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.lblTenLabel);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.lblSoDuLabel);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.divider);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmOpenSession";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mở phiên sử dụng máy";
            this.Load += new System.EventHandler(this.frmOpenSession_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblComputerInfo;
        private System.Windows.Forms.Label lblKHLabel;
        private System.Windows.Forms.TextBox txtCustomerCode;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblTenLabel;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblSoDuLabel;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label divider;
    }
}