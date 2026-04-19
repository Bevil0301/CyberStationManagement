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
            this.div = new System.Windows.Forms.Label();
            this.div2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMayLabel
            // 
            this.lblMayLabel.AutoSize = true;
            this.lblMayLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMayLabel.Location = new System.Drawing.Point(12, 14);
            this.lblMayLabel.Name = "lblMayLabel";
            this.lblMayLabel.Size = new System.Drawing.Size(33, 15);
            this.lblMayLabel.TabIndex = 0;
            this.lblMayLabel.Text = "Máy:";
            // 
            // lblComputer
            // 
            this.lblComputer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblComputer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(46)))));
            this.lblComputer.Location = new System.Drawing.Point(60, 14);
            this.lblComputer.Name = "lblComputer";
            this.lblComputer.Size = new System.Drawing.Size(300, 20);
            this.lblComputer.TabIndex = 1;
            // 
            // lblKHLabel
            // 
            this.lblKHLabel.AutoSize = true;
            this.lblKHLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKHLabel.Location = new System.Drawing.Point(12, 40);
            this.lblKHLabel.Name = "lblKHLabel";
            this.lblKHLabel.Size = new System.Drawing.Size(74, 15);
            this.lblKHLabel.TabIndex = 2;
            this.lblKHLabel.Text = "Khách hàng:";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomer.Location = new System.Drawing.Point(100, 40);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(260, 20);
            this.lblCustomer.TabIndex = 3;
            // 
            // lblTimerLabel
            // 
            this.lblTimerLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTimerLabel.ForeColor = System.Drawing.Color.Teal;
            this.lblTimerLabel.Location = new System.Drawing.Point(12, 74);
            this.lblTimerLabel.Name = "lblTimerLabel";
            this.lblTimerLabel.Size = new System.Drawing.Size(360, 18);
            this.lblTimerLabel.TabIndex = 4;
            this.lblTimerLabel.Text = "Thời gian sử dụng";
            this.lblTimerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTimer
            // 
            this.lblTimer.Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(46)))));
            this.lblTimer.Location = new System.Drawing.Point(12, 94);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(360, 48);
            this.lblTimer.TabIndex = 5;
            this.lblTimer.Text = "0:00:00";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCFLabel
            // 
            this.lblCFLabel.AutoSize = true;
            this.lblCFLabel.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCFLabel.Location = new System.Drawing.Point(12, 162);
            this.lblCFLabel.Name = "lblCFLabel";
            this.lblCFLabel.Size = new System.Drawing.Size(80, 17);
            this.lblCFLabel.TabIndex = 7;
            this.lblCFLabel.Text = "Tiền máy:";
            // 
            // lblComputerFee
            // 
            this.lblComputerFee.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblComputerFee.Location = new System.Drawing.Point(260, 162);
            this.lblComputerFee.Name = "lblComputerFee";
            this.lblComputerFee.Size = new System.Drawing.Size(112, 18);
            this.lblComputerFee.TabIndex = 8;
            this.lblComputerFee.Text = "0đ";
            this.lblComputerFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFFLabel
            // 
            this.lblFFLabel.AutoSize = true;
            this.lblFFLabel.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblFFLabel.Location = new System.Drawing.Point(12, 188);
            this.lblFFLabel.Name = "lblFFLabel";
            this.lblFFLabel.Size = new System.Drawing.Size(112, 17);
            this.lblFFLabel.TabIndex = 9;
            this.lblFFLabel.Text = "Đồ ăn / uống:";
            // 
            // lblFoodFee
            // 
            this.lblFoodFee.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblFoodFee.Location = new System.Drawing.Point(260, 188);
            this.lblFoodFee.Name = "lblFoodFee";
            this.lblFoodFee.Size = new System.Drawing.Size(112, 18);
            this.lblFoodFee.TabIndex = 10;
            this.lblFoodFee.Text = "0đ";
            this.lblFoodFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalLabel
            // 
            this.lblTotalLabel.AutoSize = true;
            this.lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalLabel.Location = new System.Drawing.Point(12, 222);
            this.lblTotalLabel.Name = "lblTotalLabel";
            this.lblTotalLabel.Size = new System.Drawing.Size(130, 20);
            this.lblTotalLabel.TabIndex = 12;
            this.lblTotalLabel.Text = "Tổng thanh toán:";
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.Crimson;
            this.lblTotal.Location = new System.Drawing.Point(180, 218);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(192, 30);
            this.lblTotal.TabIndex = 13;
            this.lblTotal.Text = "0đ";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnCash
            // 
            this.btnCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCash.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnCash.ForeColor = System.Drawing.Color.White;
            this.btnCash.Location = new System.Drawing.Point(188, 262);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(89, 32);
            this.btnCash.TabIndex = 15;
            this.btnCash.Text = "Tiền mặt";
            this.btnCash.UseVisualStyleBackColor = false;
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            // 
            // btnBalance
            // 
            this.btnBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBalance.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnBalance.ForeColor = System.Drawing.Color.White;
            this.btnBalance.Location = new System.Drawing.Point(283, 262);
            this.btnBalance.Name = "btnBalance";
            this.btnBalance.Size = new System.Drawing.Size(89, 32);
            this.btnBalance.TabIndex = 16;
            this.btnBalance.Text = "Số dư TK";
            this.btnBalance.UseVisualStyleBackColor = false;
            this.btnBalance.Click += new System.EventHandler(this.btnBalance_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(12, 262);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 32);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // div
            // 
            this.div.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.div.Location = new System.Drawing.Point(12, 150);
            this.div.Name = "div";
            this.div.Size = new System.Drawing.Size(360, 2);
            this.div.TabIndex = 6;
            // 
            // div2
            // 
            this.div2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.div2.Location = new System.Drawing.Point(12, 214);
            this.div2.Name = "div2";
            this.div2.Size = new System.Drawing.Size(360, 2);
            this.div2.TabIndex = 11;
            // 
            // frmCloseSession
            // 
            this.ClientSize = new System.Drawing.Size(394, 333);
            this.Controls.Add(this.lblMayLabel);
            this.Controls.Add(this.lblComputer);
            this.Controls.Add(this.lblKHLabel);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.lblTimerLabel);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.div);
            this.Controls.Add(this.lblCFLabel);
            this.Controls.Add(this.lblComputerFee);
            this.Controls.Add(this.lblFFLabel);
            this.Controls.Add(this.lblFoodFee);
            this.Controls.Add(this.div2);
            this.Controls.Add(this.lblTotalLabel);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCash);
            this.Controls.Add(this.btnBalance);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCloseSession";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kết thúc phiên & Thanh toán";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmCloseSession_FormClosing);
            this.Load += new System.EventHandler(this.frmCloseSession_Load);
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
        private System.Windows.Forms.Label div;
        private System.Windows.Forms.Label div2;
    }
}