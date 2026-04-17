using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;

namespace CyberStationManagement.Forms
{
    public partial class frmOpenSession : Form
    {
        private readonly Computer _pc;
        private int? _customerId = null;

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
            lblBalance.Text      = "";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string code = txtCustomerCode.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(code))
            {
                lblCustomerName.Text      = "";
                lblBalance.Text           = "";
                _customerId               = null;
                return;
            }

            var dt = DatabaseHelper.ExecuteQuery(
                @"SELECT c.CustomerID, u.FullName, c.Balance, c.MembershipLevel
                  FROM Customers c
                  JOIN Users u ON c.UserID = u.UserID
                  WHERE c.CustomerCode = @code",
                new[] { new SqlParameter("@code", code) });

            if (dt.Rows.Count == 0)
            {
                lblCustomerName.Text      = "Không tìm thấy khách hàng!";
                lblCustomerName.ForeColor = System.Drawing.Color.Red;
                lblBalance.Text           = "";
                _customerId               = null;
                return;
            }

            var r = dt.Rows[0];
            _customerId               = (int)r["CustomerID"];
            lblCustomerName.Text      = string.Format("{0}  [{1}]",
                r["FullName"], r["MembershipLevel"]);
            lblCustomerName.ForeColor = System.Drawing.Color.Green;
            lblBalance.Text           = string.Format("Số dư: {0:N0}đ",
                (decimal)r["Balance"]);
        }

        private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnFind_Click(sender, e);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCustomerCode.Text) && _customerId == null)
            {
                MessageBox.Show("Vui lòng nhấn Tìm KH trước!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int staffId = SessionManager.CurrentUser.UserID;

            int sessionId = SessionDAL.OpenSession(
                _pc.ComputerID, _customerId, staffId, _pc.PricePerHour);

            ComputerDAL.UpdateStatus(_pc.ComputerID, "InUse");

            MessageBox.Show(
                string.Format("Mở phiên thành công!\nMáy: {0}\nMã phiên: #{1}",
                    _pc.ComputerCode, sessionId),
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}