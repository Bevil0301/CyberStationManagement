namespace CyberStationManagement.Forms
{
    partial class frmAddEditProduct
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblCodeLbl = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblNameLbl = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCatLbl = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblCostLbl = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.lblSaleLbl = new System.Windows.Forms.Label();
            this.numSale = new System.Windows.Forms.NumericUpDown();
            this.lblProfit = new System.Windows.Forms.Label();
            this.lblStockLbl = new System.Windows.Forms.Label();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.lblMinStockLbl = new System.Windows.Forms.Label();
            this.numMinStock = new System.Windows.Forms.NumericUpDown();
            this.lblUnitLbl = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.lblImageTitle = new System.Windows.Forms.Label();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.lblImageName = new System.Windows.Forms.Label();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.btnRemoveImage = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinStock)).BeginInit();
            this.pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(590, 50);
            this.pnlHeader.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Consolas", 17F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(590, 50);
            this.label1.TabIndex = 1;
            this.label1.Text = "THÊM SẢN PHẨM MỚI";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(590, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlForm);
            this.pnlMain.Controls.Add(this.pnlImage);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 50);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(590, 368);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlForm
            // 
            this.pnlForm.Controls.Add(this.lblCodeLbl);
            this.pnlForm.Controls.Add(this.txtCode);
            this.pnlForm.Controls.Add(this.lblNameLbl);
            this.pnlForm.Controls.Add(this.txtName);
            this.pnlForm.Controls.Add(this.lblCatLbl);
            this.pnlForm.Controls.Add(this.cboCategory);
            this.pnlForm.Controls.Add(this.lblCostLbl);
            this.pnlForm.Controls.Add(this.numCost);
            this.pnlForm.Controls.Add(this.lblSaleLbl);
            this.pnlForm.Controls.Add(this.numSale);
            this.pnlForm.Controls.Add(this.lblProfit);
            this.pnlForm.Controls.Add(this.lblStockLbl);
            this.pnlForm.Controls.Add(this.numStock);
            this.pnlForm.Controls.Add(this.lblMinStockLbl);
            this.pnlForm.Controls.Add(this.numMinStock);
            this.pnlForm.Controls.Add(this.lblUnitLbl);
            this.pnlForm.Controls.Add(this.txtUnit);
            this.pnlForm.Controls.Add(this.chkAvailable);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.Location = new System.Drawing.Point(0, 0);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new System.Windows.Forms.Padding(10, 8, 8, 0);
            this.pnlForm.Size = new System.Drawing.Size(390, 368);
            this.pnlForm.TabIndex = 0;
            // 
            // lblCodeLbl
            // 
            this.lblCodeLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCodeLbl.Location = new System.Drawing.Point(14, 13);
            this.lblCodeLbl.Name = "lblCodeLbl";
            this.lblCodeLbl.Size = new System.Drawing.Size(110, 22);
            this.lblCodeLbl.TabIndex = 0;
            this.lblCodeLbl.Text = "Ma SP:";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtCode.Location = new System.Drawing.Point(130, 10);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(230, 23);
            this.txtCode.TabIndex = 1;
            // 
            // lblNameLbl
            // 
            this.lblNameLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameLbl.Location = new System.Drawing.Point(14, 49);
            this.lblNameLbl.Name = "lblNameLbl";
            this.lblNameLbl.Size = new System.Drawing.Size(126, 22);
            this.lblNameLbl.TabIndex = 2;
            this.lblNameLbl.Text = "Tên sản phẩm:";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtName.Location = new System.Drawing.Point(130, 46);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(230, 23);
            this.txtName.TabIndex = 3;
            // 
            // lblCatLbl
            // 
            this.lblCatLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatLbl.Location = new System.Drawing.Point(14, 85);
            this.lblCatLbl.Name = "lblCatLbl";
            this.lblCatLbl.Size = new System.Drawing.Size(110, 22);
            this.lblCatLbl.TabIndex = 4;
            this.lblCatLbl.Text = "Danh mục:";
            // 
            // cboCategory
            // 
            this.cboCategory.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.cboCategory.Location = new System.Drawing.Point(130, 82);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(230, 23);
            this.cboCategory.TabIndex = 5;
            // 
            // lblCostLbl
            // 
            this.lblCostLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCostLbl.Location = new System.Drawing.Point(14, 121);
            this.lblCostLbl.Name = "lblCostLbl";
            this.lblCostLbl.Size = new System.Drawing.Size(110, 22);
            this.lblCostLbl.TabIndex = 6;
            this.lblCostLbl.Text = "Giá vốn (đ):";
            // 
            // numCost
            // 
            this.numCost.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.numCost.Location = new System.Drawing.Point(130, 118);
            this.numCost.Maximum = new decimal(new int[] {
            50000000,
            0,
            0,
            0});
            this.numCost.Name = "numCost";
            this.numCost.Size = new System.Drawing.Size(180, 23);
            this.numCost.TabIndex = 7;
            this.numCost.ThousandsSeparator = true;
            this.numCost.ValueChanged += new System.EventHandler(this.numCost_ValueChanged);
            // 
            // lblSaleLbl
            // 
            this.lblSaleLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblSaleLbl.Location = new System.Drawing.Point(14, 157);
            this.lblSaleLbl.Name = "lblSaleLbl";
            this.lblSaleLbl.Size = new System.Drawing.Size(110, 22);
            this.lblSaleLbl.TabIndex = 8;
            this.lblSaleLbl.Text = "Giá bán (đ):";
            // 
            // numSale
            // 
            this.numSale.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.numSale.Location = new System.Drawing.Point(130, 154);
            this.numSale.Maximum = new decimal(new int[] {
            50000000,
            0,
            0,
            0});
            this.numSale.Name = "numSale";
            this.numSale.Size = new System.Drawing.Size(180, 23);
            this.numSale.TabIndex = 9;
            this.numSale.ThousandsSeparator = true;
            this.numSale.ValueChanged += new System.EventHandler(this.numSale_ValueChanged);
            // 
            // lblProfit
            // 
            this.lblProfit.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Italic);
            this.lblProfit.Location = new System.Drawing.Point(130, 190);
            this.lblProfit.Name = "lblProfit";
            this.lblProfit.Size = new System.Drawing.Size(230, 22);
            this.lblProfit.TabIndex = 10;
            this.lblProfit.Text = "Lợi nhuận: 0đ";
            // 
            // lblStockLbl
            // 
            this.lblStockLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblStockLbl.Location = new System.Drawing.Point(14, 221);
            this.lblStockLbl.Name = "lblStockLbl";
            this.lblStockLbl.Size = new System.Drawing.Size(110, 22);
            this.lblStockLbl.TabIndex = 11;
            this.lblStockLbl.Text = "Tồn kho:";
            // 
            // numStock
            // 
            this.numStock.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.numStock.Location = new System.Drawing.Point(130, 218);
            this.numStock.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numStock.Name = "numStock";
            this.numStock.Size = new System.Drawing.Size(130, 23);
            this.numStock.TabIndex = 12;
            // 
            // lblMinStockLbl
            // 
            this.lblMinStockLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblMinStockLbl.Location = new System.Drawing.Point(12, 257);
            this.lblMinStockLbl.Name = "lblMinStockLbl";
            this.lblMinStockLbl.Size = new System.Drawing.Size(112, 22);
            this.lblMinStockLbl.TabIndex = 13;
            this.lblMinStockLbl.Text = "Cảnh báo tồn:";
            // 
            // numMinStock
            // 
            this.numMinStock.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.numMinStock.Location = new System.Drawing.Point(130, 254);
            this.numMinStock.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMinStock.Name = "numMinStock";
            this.numMinStock.Size = new System.Drawing.Size(130, 23);
            this.numMinStock.TabIndex = 14;
            // 
            // lblUnitLbl
            // 
            this.lblUnitLbl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnitLbl.Location = new System.Drawing.Point(14, 293);
            this.lblUnitLbl.Name = "lblUnitLbl";
            this.lblUnitLbl.Size = new System.Drawing.Size(110, 22);
            this.lblUnitLbl.TabIndex = 15;
            this.lblUnitLbl.Text = "Đơn vị:";
            // 
            // txtUnit
            // 
            this.txtUnit.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtUnit.Location = new System.Drawing.Point(130, 290);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(130, 23);
            this.txtUnit.TabIndex = 16;
            // 
            // chkAvailable
            // 
            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.chkAvailable.Location = new System.Drawing.Point(130, 328);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.Size = new System.Drawing.Size(91, 21);
            this.chkAvailable.TabIndex = 17;
            this.chkAvailable.Text = "Đăng bán";
            // 
            // pnlImage
            // 
            this.pnlImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.pnlImage.Controls.Add(this.lblImageTitle);
            this.pnlImage.Controls.Add(this.pbPreview);
            this.pnlImage.Controls.Add(this.lblImageName);
            this.pnlImage.Controls.Add(this.btnBrowseImage);
            this.pnlImage.Controls.Add(this.btnRemoveImage);
            this.pnlImage.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlImage.Location = new System.Drawing.Point(390, 0);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Padding = new System.Windows.Forms.Padding(12);
            this.pnlImage.Size = new System.Drawing.Size(200, 368);
            this.pnlImage.TabIndex = 1;
            // 
            // lblImageTitle
            // 
            this.lblImageTitle.AutoSize = true;
            this.lblImageTitle.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblImageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.lblImageTitle.Location = new System.Drawing.Point(12, 12);
            this.lblImageTitle.Name = "lblImageTitle";
            this.lblImageTitle.Size = new System.Drawing.Size(117, 19);
            this.lblImageTitle.TabIndex = 0;
            this.lblImageTitle.Text = "ẢNH SẢN PHẨM";
            // 
            // pbPreview
            // 
            this.pbPreview.BackColor = System.Drawing.Color.White;
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(12, 36);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(176, 176);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPreview.TabIndex = 1;
            this.pbPreview.TabStop = false;
            // 
            // lblImageName
            // 
            this.lblImageName.AutoEllipsis = true;
            this.lblImageName.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.lblImageName.ForeColor = System.Drawing.Color.Gray;
            this.lblImageName.Location = new System.Drawing.Point(12, 220);
            this.lblImageName.Name = "lblImageName";
            this.lblImageName.Size = new System.Drawing.Size(176, 36);
            this.lblImageName.TabIndex = 2;
            this.lblImageName.Text = "Chưa có ảnh";
            this.lblImageName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnBrowseImage
            // 
            this.btnBrowseImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnBrowseImage.FlatAppearance.BorderSize = 0;
            this.btnBrowseImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseImage.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnBrowseImage.ForeColor = System.Drawing.Color.White;
            this.btnBrowseImage.Location = new System.Drawing.Point(12, 262);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(176, 32);
            this.btnBrowseImage.TabIndex = 3;
            this.btnBrowseImage.Text = "Chọn ảnh....";
            this.btnBrowseImage.UseVisualStyleBackColor = false;
            this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);
            // 
            // btnRemoveImage
            // 
            this.btnRemoveImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnRemoveImage.FlatAppearance.BorderSize = 0;
            this.btnRemoveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveImage.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnRemoveImage.ForeColor = System.Drawing.Color.White;
            this.btnRemoveImage.Location = new System.Drawing.Point(12, 302);
            this.btnRemoveImage.Name = "btnRemoveImage";
            this.btnRemoveImage.Size = new System.Drawing.Size(176, 28);
            this.btnRemoveImage.TabIndex = 4;
            this.btnRemoveImage.Text = "Xoá ảnh";
            this.btnRemoveImage.UseVisualStyleBackColor = false;
            this.btnRemoveImage.Click += new System.EventHandler(this.btnRemoveImage_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 418);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(590, 54);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(140, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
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
            this.btnCancel.Location = new System.Drawing.Point(264, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Huỷ";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmAddEditProduct
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(590, 472);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditProduct";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "San pham";
            this.pnlHeader.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinStock)).EndInit();
            this.pnlImage.ResumeLayout(false);
            this.pnlImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader, pnlMain, pnlForm, pnlImage, pnlFooter;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCodeLbl, lblNameLbl, lblCatLbl, lblCostLbl;
        private System.Windows.Forms.Label lblSaleLbl, lblProfit, lblStockLbl, lblMinStockLbl, lblUnitLbl;
        private System.Windows.Forms.TextBox txtCode, txtName, txtUnit;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.NumericUpDown numCost, numSale, numStock, numMinStock;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Label lblImageTitle, lblImageName;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Button btnBrowseImage, btnRemoveImage;
        private System.Windows.Forms.Button btnSave, btnCancel;
        private System.Windows.Forms.Label label1;
    }
}