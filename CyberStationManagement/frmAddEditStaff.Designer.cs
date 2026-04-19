namespace CyberStationManagement.Forms
{
    partial class frmAddEditStaff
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
            this.pnlBody = new System.Windows.Forms.Panel();
            this.lblCodeL = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblNameL = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPhoneL = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmailL = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPosL = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblSalL = new System.Windows.Forms.Label();
            this.numSalary = new System.Windows.Forms.NumericUpDown();
            this.lblHireL = new System.Windows.Forms.Label();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.lblCtL = new System.Windows.Forms.Label();
            this.cboContract = new System.Windows.Forms.ComboBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.pnlLoginInfo = new System.Windows.Forms.Panel();
            this.lblLoginHdr = new System.Windows.Forms.Label();
            this.lblUserL = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassL = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).BeginInit();
            this.pnlLoginInfo.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(459, 50);
            this.pnlHeader.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(459, 50);
            this.label1.TabIndex = 1;
            this.label1.Text = "THÊM NHÂN VIÊN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(459, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.lblCodeL);
            this.pnlBody.Controls.Add(this.txtCode);
            this.pnlBody.Controls.Add(this.lblNameL);
            this.pnlBody.Controls.Add(this.txtFullName);
            this.pnlBody.Controls.Add(this.lblPhoneL);
            this.pnlBody.Controls.Add(this.txtPhone);
            this.pnlBody.Controls.Add(this.lblEmailL);
            this.pnlBody.Controls.Add(this.txtEmail);
            this.pnlBody.Controls.Add(this.lblPosL);
            this.pnlBody.Controls.Add(this.txtPosition);
            this.pnlBody.Controls.Add(this.lblSalL);
            this.pnlBody.Controls.Add(this.numSalary);
            this.pnlBody.Controls.Add(this.lblHireL);
            this.pnlBody.Controls.Add(this.dtpHireDate);
            this.pnlBody.Controls.Add(this.lblCtL);
            this.pnlBody.Controls.Add(this.cboContract);
            this.pnlBody.Controls.Add(this.chkActive);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 50);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(459, 310);
            this.pnlBody.TabIndex = 1;
            // 
            // lblCodeL
            // 
            this.lblCodeL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCodeL.Location = new System.Drawing.Point(14, 13);
            this.lblCodeL.Name = "lblCodeL";
            this.lblCodeL.Size = new System.Drawing.Size(120, 22);
            this.lblCodeL.TabIndex = 0;
            this.lblCodeL.Text = "Mã NV:";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtCode.Location = new System.Drawing.Point(140, 10);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(290, 23);
            this.txtCode.TabIndex = 1;
            // 
            // lblNameL
            // 
            this.lblNameL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameL.Location = new System.Drawing.Point(14, 49);
            this.lblNameL.Name = "lblNameL";
            this.lblNameL.Size = new System.Drawing.Size(120, 22);
            this.lblNameL.TabIndex = 2;
            this.lblNameL.Text = "Họ và tên:";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtFullName.Location = new System.Drawing.Point(140, 46);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(290, 23);
            this.txtFullName.TabIndex = 3;
            // 
            // lblPhoneL
            // 
            this.lblPhoneL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhoneL.Location = new System.Drawing.Point(14, 85);
            this.lblPhoneL.Name = "lblPhoneL";
            this.lblPhoneL.Size = new System.Drawing.Size(120, 22);
            this.lblPhoneL.TabIndex = 4;
            this.lblPhoneL.Text = "Điện thoại:";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtPhone.Location = new System.Drawing.Point(140, 82);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(290, 23);
            this.txtPhone.TabIndex = 5;
            // 
            // lblEmailL
            // 
            this.lblEmailL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmailL.Location = new System.Drawing.Point(14, 121);
            this.lblEmailL.Name = "lblEmailL";
            this.lblEmailL.Size = new System.Drawing.Size(120, 22);
            this.lblEmailL.TabIndex = 6;
            this.lblEmailL.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtEmail.Location = new System.Drawing.Point(140, 118);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(290, 23);
            this.txtEmail.TabIndex = 7;
            // 
            // lblPosL
            // 
            this.lblPosL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblPosL.Location = new System.Drawing.Point(14, 157);
            this.lblPosL.Name = "lblPosL";
            this.lblPosL.Size = new System.Drawing.Size(120, 22);
            this.lblPosL.TabIndex = 8;
            this.lblPosL.Text = "Chức vụ:";
            // 
            // txtPosition
            // 
            this.txtPosition.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtPosition.Location = new System.Drawing.Point(140, 154);
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(290, 23);
            this.txtPosition.TabIndex = 9;
            // 
            // lblSalL
            // 
            this.lblSalL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblSalL.Location = new System.Drawing.Point(14, 193);
            this.lblSalL.Name = "lblSalL";
            this.lblSalL.Size = new System.Drawing.Size(120, 22);
            this.lblSalL.TabIndex = 10;
            this.lblSalL.Text = "Lương cơ bản:";
            // 
            // numSalary
            // 
            this.numSalary.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.numSalary.Location = new System.Drawing.Point(140, 190);
            this.numSalary.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numSalary.Name = "numSalary";
            this.numSalary.Size = new System.Drawing.Size(180, 23);
            this.numSalary.TabIndex = 11;
            this.numSalary.ThousandsSeparator = true;
            // 
            // lblHireL
            // 
            this.lblHireL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblHireL.Location = new System.Drawing.Point(14, 229);
            this.lblHireL.Name = "lblHireL";
            this.lblHireL.Size = new System.Drawing.Size(120, 22);
            this.lblHireL.TabIndex = 12;
            this.lblHireL.Text = "Ngày vào làm:";
            // 
            // dtpHireDate
            // 
            this.dtpHireDate.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHireDate.Location = new System.Drawing.Point(140, 226);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(180, 23);
            this.dtpHireDate.TabIndex = 13;
            // 
            // lblCtL
            // 
            this.lblCtL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblCtL.Location = new System.Drawing.Point(14, 261);
            this.lblCtL.Name = "lblCtL";
            this.lblCtL.Size = new System.Drawing.Size(120, 22);
            this.lblCtL.TabIndex = 14;
            this.lblCtL.Text = "Loại hợp đồng:";
            // 
            // cboContract
            // 
            this.cboContract.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboContract.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.cboContract.Location = new System.Drawing.Point(140, 258);
            this.cboContract.Name = "cboContract";
            this.cboContract.Size = new System.Drawing.Size(180, 23);
            this.cboContract.TabIndex = 15;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.chkActive.Location = new System.Drawing.Point(141, 286);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(131, 21);
            this.chkActive.TabIndex = 16;
            this.chkActive.Text = "Đang làm việc";
            this.chkActive.CheckedChanged += new System.EventHandler(this.chkActive_CheckedChanged);
            // 
            // pnlLoginInfo
            // 
            this.pnlLoginInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.pnlLoginInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoginInfo.Controls.Add(this.lblLoginHdr);
            this.pnlLoginInfo.Controls.Add(this.lblUserL);
            this.pnlLoginInfo.Controls.Add(this.txtUsername);
            this.pnlLoginInfo.Controls.Add(this.lblPassL);
            this.pnlLoginInfo.Controls.Add(this.txtPassword);
            this.pnlLoginInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoginInfo.Location = new System.Drawing.Point(0, 360);
            this.pnlLoginInfo.Name = "pnlLoginInfo";
            this.pnlLoginInfo.Size = new System.Drawing.Size(459, 157);
            this.pnlLoginInfo.TabIndex = 0;
            // 
            // lblLoginHdr
            // 
            this.lblLoginHdr.AutoSize = true;
            this.lblLoginHdr.Font = new System.Drawing.Font("Consolas", 13F, System.Drawing.FontStyle.Bold);
            this.lblLoginHdr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.lblLoginHdr.Location = new System.Drawing.Point(11, 2);
            this.lblLoginHdr.Name = "lblLoginHdr";
            this.lblLoginHdr.Size = new System.Drawing.Size(200, 22);
            this.lblLoginHdr.TabIndex = 0;
            this.lblLoginHdr.Text = "THÔNG TIN ĐĂNG NHẬP";
            // 
            // lblUserL
            // 
            this.lblUserL.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserL.Location = new System.Drawing.Point(14, 37);
            this.lblUserL.Name = "lblUserL";
            this.lblUserL.Size = new System.Drawing.Size(120, 22);
            this.lblUserL.TabIndex = 1;
            this.lblUserL.Text = "Tên đăng nhập:";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtUsername.Location = new System.Drawing.Point(140, 34);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(290, 23);
            this.txtUsername.TabIndex = 2;
            // 
            // lblPassL
            // 
            this.lblPassL.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassL.Location = new System.Drawing.Point(14, 70);
            this.lblPassL.Name = "lblPassL";
            this.lblPassL.Size = new System.Drawing.Size(131, 57);
            this.lblPassL.TabIndex = 3;
            this.lblPassL.Text = "Mật khẩu:     (tối thiếu 6 chữ)";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtPassword.Location = new System.Drawing.Point(140, 70);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(290, 23);
            this.txtPassword.TabIndex = 4;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 523);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(459, 54);
            this.pnlFooter.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Consolas", 13F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(110, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Red;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Consolas", 13F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(234, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 34);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmAddEditStaff
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(459, 577);
            this.Controls.Add(this.pnlLoginInfo);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditStaff";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhân viên";
            this.pnlHeader.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).EndInit();
            this.pnlLoginInfo.ResumeLayout(false);
            this.pnlLoginInfo.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader, pnlBody, pnlLoginInfo, pnlFooter;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCodeL, lblNameL, lblPhoneL, lblEmailL, lblPosL;
        private System.Windows.Forms.Label lblSalL, lblHireL, lblCtL;
        private System.Windows.Forms.Label lblLoginHdr, lblUserL, lblPassL;
        private System.Windows.Forms.TextBox txtCode, txtFullName, txtPhone, txtEmail, txtPosition;
        private System.Windows.Forms.TextBox txtUsername, txtPassword;
        private System.Windows.Forms.NumericUpDown numSalary;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.ComboBox cboContract;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Button btnSave, btnCancel;
        private System.Windows.Forms.Label label1;
    }
}