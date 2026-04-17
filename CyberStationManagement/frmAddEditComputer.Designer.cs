namespace CyberStationManagement.Forms
{
    partial class frmAddEditComputer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.cboArea = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblCPU = new System.Windows.Forms.Label();
            this.txtCPU = new System.Windows.Forms.TextBox();
            this.lblRAM = new System.Windows.Forms.Label();
            this.txtRAM = new System.Windows.Forms.TextBox();
            this.lblGPU = new System.Windows.Forms.Label();
            this.txtGPU = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            int lx = 14, tx = 130, w = 240, rh = 30, gap = 36;

            // Row helper
            void Row(System.Windows.Forms.Label l, System.Windows.Forms.Control c, int y)
            {
                l.AutoSize = true;
                l.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                l.Location = new System.Drawing.Point(lx, y + 6);
                c.Font = new System.Drawing.Font("Segoe UI", 9.5F);
                c.Location = new System.Drawing.Point(tx, y);
                c.Size = new System.Drawing.Size(w, rh);
            }

            Row(this.lblCode, this.txtCode, 12); this.lblCode.Text = "Mã máy *";
            Row(this.lblArea, this.cboArea, 12 + gap); this.lblArea.Text = "Khu vực *";
            Row(this.lblPrice, this.txtPrice, 12 + gap * 2); this.lblPrice.Text = "Giá / giờ *";
            Row(this.lblCPU, this.txtCPU, 12 + gap * 3); this.lblCPU.Text = "CPU";
            Row(this.lblRAM, this.txtRAM, 12 + gap * 4); this.lblRAM.Text = "RAM";
            Row(this.lblGPU, this.txtGPU, 12 + gap * 5); this.lblGPU.Text = "GPU";
            Row(this.lblNote, this.txtNote, 12 + gap * 6); this.lblNote.Text = "Ghi chú";

            this.cboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtNote.Multiline = true;
            this.txtNote.Size = new System.Drawing.Size(w, 54);
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // divider
            var div = new System.Windows.Forms.Label();
            div.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            div.Location = new System.Drawing.Point(lx, 12 + gap * 7 + 8);
            div.Size = new System.Drawing.Size(356, 2);

            // btnCancel
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(200, 12 + gap * 7 + 18);
            this.btnCancel.Size = new System.Drawing.Size(72, 30);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(280, 12 + gap * 7 + 18);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.ClientSize = new System.Drawing.Size(390, 12 + gap * 7 + 60);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCode, this.txtCode, this.lblArea, this.cboArea,
                this.lblPrice, this.txtPrice, this.lblCPU, this.txtCPU,
                this.lblRAM, this.txtRAM, this.lblGPU, this.txtGPU,
                this.lblNote, this.txtNote, div, this.btnCancel, this.btnSave
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm / Sửa máy tính";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblCode, lblArea, lblPrice;
        private System.Windows.Forms.Label lblCPU, lblRAM, lblGPU, lblNote;
        private System.Windows.Forms.TextBox txtCode, txtPrice;
        private System.Windows.Forms.TextBox txtCPU, txtRAM, txtGPU, txtNote;
        private System.Windows.Forms.ComboBox cboArea;
        private System.Windows.Forms.Button btnSave, btnCancel;
    }
}