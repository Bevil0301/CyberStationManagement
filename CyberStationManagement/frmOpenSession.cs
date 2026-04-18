using BLL;
using CyberStationManagement.BLL; // Thêm using này
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmOpenSession : Form
    {
        private readonly Computer _pc;
        private int? _customerId = null;

        // ✅ KHAI BÁO BLL: Thay thế các lệnh gọi static
        private readonly ComputerBLL _computerBLL = new ComputerBLL(new ComputerDAL());
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        // Nếu bạn chưa tạo SessionBLL, có thể dùng trực tiếp SessionDAL instance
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

            // ✅ SỬA: Chuyển logic tìm kiếm khách hàng vào CustomerBLL hoặc dùng GetByCode
            // Ở đây tôi gọi thông qua _customerBLL để đúng chuẩn 3 lớp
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
            lblCustomerName.Text = string.Format("{0}  [{1}]",
                customer.FullName, customer.MembershipLevel);
            lblCustomerName.ForeColor = System.Drawing.Color.Green;
            lblBalance.Text = string.Format("Số dư: {0:N0}đ", customer.Balance);
        }

        private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnFind_Click(sender, e);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu nhập mã mà chưa nhấn tìm kiếm thành công
            if (!string.IsNullOrWhiteSpace(txtCustomerCode.Text) && _customerId == null)
            {
                MessageBox.Show("Vui lòng nhấn Tìm KH trước!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy StaffID từ phiên đăng nhập hiện tại của quản lý
            int staffId = SessionManager.CurrentUser != null ? SessionManager.CurrentUser.UserID : 0;

            try
            {
                // ✅ SỬA LỖI STATIC: Gọi qua instance thay vì lớp
                int sessionId = _sessionDAL.OpenSession(
                    _pc.ComputerID, _customerId, staffId, _pc.PricePerHour);

                // Cập nhật trạng thái máy sang 'InUse' (Đang sử dụng)
                _computerBLL.UpdateComputerStatus(_pc.ComputerID, "InUse");

                MessageBox.Show(
                    string.Format("Mở phiên thành công!\nMáy: {0}\nMã phiên: #{1}",
                        _pc.ComputerCode, sessionId),
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở máy: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}