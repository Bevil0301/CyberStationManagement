namespace CyberStationManagement.Forms
{
    partial class frmCloseSession
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblMayLabel = new System.Windows.Forms.Label();
            this.lblComputer = new System.Windows.Forms.Label();
            this.lblKHLabel = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblTimerLabel = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblCFLabel = new System.Windows.Forms.Label();
            this.lblComputerFee = new System.Windows.Forms.Label();
            this.lblFFLabel = new System.Windows.Forms.Label();
            this.lblFoodFee = new System.Windows.Forms.Label();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCash = new System.Windows.Forms.Button();
            this.btnBalance = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblMayLabel
            this.lblMayLabel.AutoSize = true;
            this.lblMayLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMayLabel.Location = new System.Drawing.Point(12, 14);
            this.lblMayLabel.Text = "Máy:";

            // lblComputer
            this.lblComputer.AutoSize = false;
            this.lblComputer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblComputer.ForeColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.lblComputer.Location = new System.Drawing.Point(60, 14);
            this.lblComputer.Size = new System.Drawing.Size(300, 20);
            this.lblComputer.Text = "";

            // lblKHLabel
            this.lblKHLabel.AutoSize = true;
            this.lblKHLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKHLabel.Location = new System.Drawing.Point(12, 40);
            this.lblKHLabel.Text = "Khách hàng:";

            // lblCustomer
            this.lblCustomer.AutoSize = false;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomer.Location = new System.Drawing.Point(100, 40);
            this.lblCustomer.Size = new System.Drawing.Size(260, 20);
            this.lblCustomer.Text = "";

            // lblTimerLabel
            this.lblTimerLabel.AutoSize = false;
            this.lblTimerLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTimerLabel.ForeColor = System.Drawing.Color.Gray;
            this.lblTimerLabel.Location = new System.Drawing.Point(12, 74);
            this.lblTimerLabel.Size = new System.Drawing.Size(360, 18);
            this.lblTimerLabel.Text = "Thời gian sử dụng";
            this.lblTimerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblTimer
            this.lblTimer.AutoSize = false;
            this.lblTimer.Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.lblTimer.Location = new System.Drawing.Point(12, 94);
            this.lblTimer.Size = new System.Drawing.Size(360, 48);
            this.lblTimer.Text = "0:00:00";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // divider
            var div = new System.Windows.Forms.Label();
            div.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            div.Location = new System.Drawing.Point(12, 150);
            div.Size = new System.Drawing.Size(360, 2);

            // lblCFLabel
            this.lblCFLabel.AutoSize = true;
            this.lblCFLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCFLabel.Location = new System.Drawing.Point(12, 162);
            this.lblCFLabel.Text = "Tiền máy:";

            // lblComputerFee
            this.lblComputerFee.AutoSize = false;
            this.lblComputerFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblComputerFee.Location = new System.Drawing.Point(260, 162);
            this.lblComputerFee.Size = new System.Drawing.Size(112, 18);
            this.lblComputerFee.Text = "0đ";
            this.lblComputerFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblFFLabel
            this.lblFFLabel.AutoSize = true;
            this.lblFFLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFFLabel.Location = new System.Drawing.Point(12, 188);
            this.lblFFLabel.Text = "Đồ ăn / uống:";

            // lblFoodFee
            this.lblFoodFee.AutoSize = false;
            this.lblFoodFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFoodFee.Location = new System.Drawing.Point(260, 188);
            this.lblFoodFee.Size = new System.Drawing.Size(112, 18);
            this.lblFoodFee.Text = "0đ";
            this.lblFoodFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // divider 2
            var div2 = new System.Windows.Forms.Label();
            div2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            div2.Location = new System.Drawing.Point(12, 214);
            div2.Size = new System.Drawing.Size(360, 2);

            // lblTotalLabel
            this.lblTotalLabel.AutoSize = true;
            this.lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalLabel.Location = new System.Drawing.Point(12, 222);
            this.lblTotalLabel.Text = "Tổng thanh toán:";

            // lblTotal
            this.lblTotal.AutoSize = false;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.Crimson;
            this.lblTotal.Location = new System.Drawing.Point(180, 218);
            this.lblTotal.Size = new System.Drawing.Size(192, 30);
            this.lblTotal.Text = "0đ";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // btnCancel
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(12, 262);
            this.btnCancel.Size = new System.Drawing.Size(80, 32);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnCash
            this.btnCash.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCash.ForeColor = System.Drawing.Color.White;
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCash.Location = new System.Drawing.Point(224, 262);
            this.btnCash.Size = new System.Drawing.Size(70, 32);
            this.btnCash.Text = "Tiền mặt";
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);

            // btnBalance
            this.btnBalance.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBalance.ForeColor = System.Drawing.Color.White;
            this.btnBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBalance.Location = new System.Drawing.Point(302, 262);
            this.btnBalance.Size = new System.Drawing.Size(70, 32);
            this.btnBalance.Text = "Số dư TK";
            this.btnBalance.Click += new System.EventHandler(this.btnBalance_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(384, 308);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMayLabel, this.lblComputer,
                this.lblKHLabel,  this.lblCustomer,
                this.lblTimerLabel, this.lblTimer,
                div,
                this.lblCFLabel,  this.lblComputerFee,
                this.lblFFLabel,  this.lblFoodFee,
                div2,
                this.lblTotalLabel, this.lblTotal,
                this.btnCancel, this.btnCash, this.btnBalance
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kết thúc phiên & Thanh toán";
            this.Load += new System.EventHandler(this.frmCloseSession_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmCloseSession_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblMayLabel;
        private System.Windows.Forms.Label lblComputer;
        private System.Windows.Forms.Label lblKHLabel;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblTimerLabel;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblCFLabel;
        private System.Windows.Forms.Label lblComputerFee;
        private System.Windows.Forms.Label lblFFLabel;
        private System.Windows.Forms.Label lblFoodFee;
        private System.Windows.Forms.Label lblTotalLabel;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCash;
        private System.Windows.Forms.Button btnBalance;
        private System.Windows.Forms.Button btnCancel;
    }
}