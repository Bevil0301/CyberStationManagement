using System;
using System.Drawing;
using System.Windows.Forms;
using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace CyberStationManagement.Forms
{
    /// <summary>
    /// Form thêm mới hoặc chỉnh sửa thông tin khách hàng.
    /// Nếu customer == null => chế độ THÊM, ngược lại => chế độ SỬA.
    /// </summary>
    public partial class frmAddEditCustomer : Form
    {
        private readonly CustomerBLL _customerBLL;
        private readonly Customer _customer;   // null = thêm mới
        private readonly bool _isEditMode;

        public frmAddEditCustomer(CustomerBLL bll, Customer customer)
        {
            InitializeComponent();
            _customerBLL = bll;
            _customer = customer;
            _isEditMode = (customer != null);
            InitCustomUI();
        }

        // ================================================================
        // KHỞI TẠO UI
        // ================================================================
        private void InitCustomUI()
        {
            this.Text = _isEditMode ? "Chỉnh sửa khách hàng" : "Thêm khách hàng mới";
            lblTitle.Text = _isEditMode ? "CHỈNH SỬA KHÁCH HÀNG" : "THÊM KHÁCH HÀNG MỚI";

            // Ẩn/hiện các trường chỉ dùng khi thêm mới
            pnlLoginInfo.Visible = !_isEditMode;

            if (_isEditMode)
            {
                // Điền sẵn dữ liệu
                txtFullName.Text = _customer.FullName;
                txtPhone.Text = _customer.PhoneNumber;
                txtEmail.Text = _customer.Email;
                txtCode.Text = _customer.CustomerCode;
                txtCode.ReadOnly = true;
            }
            else
            {
                // Sinh mã tự động
                txtCode.Text = _customerBLL.GenerateNextCode();
                txtCode.ReadOnly = true;
            }
        }

        // ================================================================
        // SỰ KIỆN LƯU
        // ================================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_isEditMode)
                SaveEdit();
            else
                SaveAdd();
        }

        private void SaveAdd()
        {
            var c = new Customer
            {
                CustomerCode = txtCode.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            var (ok, msg) = _customerBLL.Add(c, username, password);
            if (ok)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveEdit()
        {
            _customer.FullName = txtFullName.Text.Trim();
            _customer.PhoneNumber = txtPhone.Text.Trim();
            _customer.Email = txtEmail.Text.Trim();

            var (ok, msg) = _customerBLL.Update(_customer);
            if (ok)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lblFullName_Click(object sender, EventArgs e)
        {

        }
    }
}