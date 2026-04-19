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
        private readonly Computer    _pc;
        private int?                 _customerId = null;
        private readonly ComputerBLL _computerBLL;
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        private readonly SessionDAL  _sessionDAL  = new SessionDAL();

        public frmOpenSession(Computer pc)
        {
            InitializeComponent();
            _pc          = pc;
            _computerBLL = new ComputerBLL(new ComputerDAL());
        }

        private void frmOpenSession_Load(object sender, EventArgs e)
        {
            lblComputerInfo.Text = string.Format(
                "{0}  Â·  Khu {1}  Â·  Gia: {2:N0}d/gio",
                _pc.ComputerCode, _pc.AreaName, _pc.PricePerHour);
            lblCustomerName.Text = "";
            lblBalance.Text      = "";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string code = txtCustomerCode.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(code))
            {
                lblCustomerName.Text = "";
                lblBalance.Text      = "";
                _customerId          = null;
                return;
            }

            var customer = _customerBLL.GetCustomerByCode(code);
            if (customer == null)
            {
                lblCustomerName.Text      = "Khong tim thay khach hang!";
                lblCustomerName.ForeColor = System.Drawing.Color.Red;
                lblBalance.Text           = "";
                _customerId               = null;
                return;
            }

            _customerId               = customer.CustomerID;
            lblCustomerName.Text      = $"{customer.FullName}  [{customer.MembershipLevel}]";
            lblCustomerName.ForeColor = System.Drawing.Color.Green;
            lblBalance.Text           = $"So du: {customer.Balance:N0}d";
        }

        private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnFind_Click(sender, e);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCustomerCode.Text) && _customerId == null)
            {
                MessageBox.Show("Vui long nhan Tim KH truoc!",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int sessionId = _sessionDAL.OpenSession(
                    _pc.ComputerID, _customerId, null, _pc.PricePerHour);

                _computerBLL.UpdateComputerStatus(_pc.ComputerID, "InUse");

                MessageBox.Show(
                    $"Mo phien thanh cong!\nMay: {_pc.ComputerCode}\nMa phien: #{sessionId}",
                    "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khi mo may: " + ex.Message,
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
