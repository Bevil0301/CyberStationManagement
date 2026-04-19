using BLL;
using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmOpenSession : Form
    {
        private readonly Computer _pc;
        private int? _customerId = null;

        private readonly ComputerBLL _computerBLL = new ComputerBLL(new ComputerDAL());
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        private readonly SessionDAL _sessionDAL = new SessionDAL();

        public frmOpenSession(Computer pc)
        {
            InitializeComponent();
            _pc = pc;
        }

        private void frmOpenSession_Load(object sender, EventArgs e)
        {
            lblComputerInfo.Text = string.Format(
                "{0}  ·  Khu {1}  ·  Giá: {2:N0}đ/giờ",
                _pc.ComputerCode, _pc.AreaName, _pc.PricePerHour);
            lblCustomerName.Text = "";
            lblBalance.Text = "";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string code = txtCustomerCode.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(code))
            {
                lblCustomerName.Text = "";
                lblBalance.Text = "";
                _customerId = null;
                return;
            }

            var customer = _customerBLL.GetCustomerByCode(code);
            if (customer == null)
            {
                lblCustomerName.Text = "Không tìm thấy khách hàng!";
                lblCustomerName.ForeColor = System.Drawing.Color.Red;
                lblBalance.Text = "";
                _customerId = null;
                return;
            }

            _customerId = customer.CustomerID;
            lblCustomerName.Text = $"{customer.FullName}  [{customer.MembershipLevel}]";
            lblCustomerName.ForeColor = System.Drawing.Color.Green;
            lblBalance.Text = $"Số dư: {customer.Balance:N0}đ";
        }

        private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnFind_Click(sender, e);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCustomerCode.Text) && _customerId == null)
            {
                MessageBox.Show("Vui lòng nhấn Tìm KH trước!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ FIX BUG: Luôn truyền NULL cho StaffID
            // Sessions.StaffID là FK → Staff, không phải FK → Users
            // Admin đăng nhập có UserID=1 nhưng không có record trong bảng Staff
            // => truyền NULL thay vì UserID để tránh FK_Sessions_Staff violation
            int? staffId = null;

            try
            {
                int sessionId = _sessionDAL.OpenSession(
                    _pc.ComputerID, _customerId, staffId, _pc.PricePerHour);

                _computerBLL.UpdateComputerStatus(_pc.ComputerID, "InUse");

                MessageBox.Show(
                    $"Mở phiên thành công!\nMáy: {_pc.ComputerCode}\nMã phiên: #{sessionId}",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở máy: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}