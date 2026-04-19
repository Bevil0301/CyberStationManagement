using System;
using System.Drawing;
using System.Windows.Forms;
using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace CyberStationManagement.Forms
{
    public partial class frmAddEditStaff : Form
    {
        private readonly StaffBLL _staffBLL;
        private readonly StaffModel _staff;
        private readonly bool _isEditMode;

        public frmAddEditStaff(StaffBLL bll, StaffModel staff)
        {
            InitializeComponent();
            _staffBLL = bll;
            _staff = staff;
            _isEditMode = (staff != null);
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            lblTitle.Text = _isEditMode ? "CHỈNH SỬA NHÂN VIÊN" : "THÊM NHÂN VIÊN MỚI";
            this.Text = _isEditMode ? "Chỉnh sửa nhân viên" : "Thêm nhân viên mới";
            pnlLoginInfo.Visible = !_isEditMode;

            cboContract.Items.AddRange(new[] { "FullTime", "PartTime", "Probation" });
            cboContract.SelectedIndex = 0;
            dtpHireDate.Value = DateTime.Today;

            if (_isEditMode)
            {
                txtCode.Text = _staff.StaffCode;
                txtCode.ReadOnly = true;
                txtFullName.Text = _staff.FullName;
                txtPhone.Text = _staff.PhoneNumber;
                txtEmail.Text = _staff.Email;
                txtPosition.Text = _staff.Position;
                numSalary.Value = _staff.BaseSalary;
                dtpHireDate.Value = _staff.HireDate;
                cboContract.Text = _staff.ContractType;
                chkActive.Checked = _staff.IsActive;
            }
            else
            {
                txtCode.Text = _staffBLL.GenerateCode();
                txtCode.ReadOnly = true;
                chkActive.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_isEditMode) SaveEdit(); else SaveAdd();
        }

        private void SaveAdd()
        {
            var st = new StaffModel
            {
                StaffCode = txtCode.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                BaseSalary = numSalary.Value,
                HireDate = dtpHireDate.Value,
                ContractType = cboContract.Text,
                IsActive = chkActive.Checked
            };
            var (ok, msg) = _staffBLL.Add(st, txtUsername.Text.Trim(), txtPassword.Text);
            Show(ok, msg);
        }

        private void SaveEdit()
        {
            _staff.FullName = txtFullName.Text.Trim();
            _staff.PhoneNumber = txtPhone.Text.Trim();
            _staff.Email = txtEmail.Text.Trim();
            _staff.Position = txtPosition.Text.Trim();
            _staff.BaseSalary = numSalary.Value;
            _staff.HireDate = dtpHireDate.Value;
            _staff.ContractType = cboContract.Text;
            _staff.IsActive = chkActive.Checked;
            var (ok, msg) = _staffBLL.Update(_staff);
            Show(ok, msg);
        }

        private void Show(bool ok, string msg)
        {
            if (ok)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkActive_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}