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
            this.SuspendLayout();

            // lblComputerInfo
            this.lblComputerInfo.AutoSize = false;
            this.lblComputerInfo.BackColor = System.Drawing.Color.FromArgb(232, 244, 253);
            this.lblComputerInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblComputerInfo.ForeColor = System.Drawing.Color.FromArgb(4, 44, 83);
            this.lblComputerInfo.Location = new System.Drawing.Point(12, 12);
            this.lblComputerInfo.Size = new System.Drawing.Size(390, 36);
            this.lblComputerInfo.Text = "";
            this.lblComputerInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblComputerInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblKHLabel
            this.lblKHLabel.AutoSize = true;
            this.lblKHLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKHLabel.Location = new System.Drawing.Point(12, 64);
            this.lblKHLabel.Text = "Mã khách hàng (bỏ trống = vãng lai):";

            // txtCustomerCode
            this.txtCustomerCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerCode.Location = new System.Drawing.Point(12, 84);
            this.txtCustomerCode.Size = new System.Drawing.Size(280, 26);
            this.txtCustomerCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerCode_KeyDown);

            // btnFind
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFind.Location = new System.Drawing.Point(302, 83);
            this.btnFind.Size = new System.Drawing.Size(100, 28);
            this.btnFind.Text = "Tìm KH";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);

            // lblTenLabel
            this.lblTenLabel.AutoSize = true;
            this.lblTenLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenLabel.Location = new System.Drawing.Point(12, 124);
            this.lblTenLabel.Text = "Tên khách hàng:";

            // lblCustomerName
            this.lblCustomerName.AutoSize = false;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomerName.ForeColor = System.Drawing.Color.Green;
            this.lblCustomerName.Location = new System.Drawing.Point(12, 144);
            this.lblCustomerName.Size = new System.Drawing.Size(390, 24);
            this.lblCustomerName.Text = "";

            // lblSoDuLabel
            this.lblSoDuLabel.AutoSize = true;
            this.lblSoDuLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoDuLabel.Location = new System.Drawing.Point(12, 176);
            this.lblSoDuLabel.Text = "Số dư tài khoản:";

            // lblBalance
            this.lblBalance.AutoSize = false;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(21, 87, 36);
            this.lblBalance.Location = new System.Drawing.Point(12, 196);
            this.lblBalance.Size = new System.Drawing.Size(390, 24);
            this.lblBalance.Text = "";

            // Divider (dùng Label ngang)
            var divider = new System.Windows.Forms.Label();
            divider.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            divider.Location = new System.Drawing.Point(12, 232);
            divider.Size = new System.Drawing.Size(390, 2);

            // btnCancel
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(200, 244);
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnConfirm
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.Location = new System.Drawing.Point(300, 244);
            this.btnConfirm.Size = new System.Drawing.Size(102, 32);
            this.btnConfirm.Text = "Xác nhận mở phiên";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(420, 295);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblComputerInfo, this.lblKHLabel, this.txtCustomerCode,
                this.btnFind, this.lblTenLabel, this.lblCustomerName,
                this.lblSoDuLabel, this.lblBalance, divider,
                this.btnCancel, this.btnConfirm
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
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
    }
}