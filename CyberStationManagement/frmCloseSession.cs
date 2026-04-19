using BLL;
using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmCloseSession : Form
    {
        private readonly Computer    _pc;
        private Session              _session;
        private System.Windows.Forms.Timer _ticker;
        private decimal              _total = 0;

        private readonly ComputerBLL _computerBLL;
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        private readonly SessionDAL  _sessionDAL  = new SessionDAL();

        public frmCloseSession(Computer pc)
        {
            InitializeComponent();
            _pc          = pc;
            _computerBLL = new ComputerBLL(new ComputerDAL());
        }

        private void frmCloseSession_Load(object sender, EventArgs e)
        {
            LoadSession();
            SetupTimer();
        }

        private void LoadSession()
        {
            var sessions = _sessionDAL.GetActiveSessions();
            foreach (var s in sessions)
            {
                if (s.ComputerID == _pc.ComputerID) { _session = s; break; }
            }

            if (_session == null)
            {
                MessageBox.Show("Khong tim thay phien dang hoat dong!",
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblComputer.Text = $"{_pc.ComputerCode}  Â·  {_pc.AreaName}";
            lblCustomer.Text = string.IsNullOrEmpty(_session.CustomerName)
                ? "Khach vang lai" : _session.CustomerName;
            UpdateSummary();
        }

        private void SetupTimer()
        {
            _ticker          = new System.Windows.Forms.Timer();
            _ticker.Interval = 1000;
            _ticker.Tick    += (s, e) => UpdateSummary();
            _ticker.Start();
        }

        private void UpdateSummary()
        {
            if (_session == null) return;
            var dur = DateTime.Now - _session.StartTime;
            lblTimer.Text       = dur.ToString(@"h\:mm\:ss");
            decimal compFee     = _session.CurrentAmount;
            decimal foodFee     = _sessionDAL.GetFoodTotal(_session.SessionID);
            _total              = compFee + foodFee;
            lblComputerFee.Text = $"{compFee:N0}d";
            lblFoodFee.Text     = $"{foodFee:N0}d";
            lblTotal.Text       = $"{_total:N0}d";
        }

        private void Pay(string method)
        {
            _ticker.Stop();

            if (method == "Balance" && _session.CustomerID.HasValue)
            {
                var customer = _customerBLL.GetCustomerByID(_session.CustomerID.Value);
                if (customer == null || customer.Balance < _total)
                {
                    MessageBox.Show(
                        $"So du khong du!\nSo du: {customer?.Balance ?? 0:N0}d\nCan: {_total:N0}d",
                        "Khong du tien", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _ticker.Start();
                    return;
                }
                _customerBLL.DeductBalance(_session.CustomerID.Value, _total);
            }

            _sessionDAL.CloseSession(_session.SessionID, _total, method);
            _computerBLL.UpdateComputerStatus(_pc.ComputerID, "Available");

            decimal food = _sessionDAL.GetFoodTotal(_session.SessionID);
            CreateInvoice(_session, food, method);

            MessageBox.Show($"Thanh toan thanh cong!\nTong: {_total:N0}d",
                "Hoan tat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CreateInvoice(Session s, decimal foodFee, string method)
        {
            DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO Invoices
                    (InvoiceCode,SessionID,CustomerID,StaffID,ComputerFee,FoodFee,
                     TotalAmount,FinalAmount,PaymentMethod,IsPaid,InvoiceTime)
                  VALUES(@code,@sid,@cid,NULL,@cf,@ff,@tot,@tot,@pay,1,GETDATE())",
                new SqlParameter[] {
                    new SqlParameter("@code", "HD"+DateTime.Now.ToString("yyyyMMddHHmmss")),
                    new SqlParameter("@sid",  s.SessionID),
                    new SqlParameter("@cid",  s.CustomerID.HasValue ? (object)s.CustomerID.Value : System.DBNull.Value),
                    new SqlParameter("@cf",   s.CurrentAmount),
                    new SqlParameter("@ff",   foodFee),
                    new SqlParameter("@tot",  _total),
                    new SqlParameter("@pay",  method)
                });
        }

        private void btnCash_Click(object sender, EventArgs e)    => Pay("Cash");

        private void btnBalance_Click(object sender, EventArgs e)
        {
            if (!_session.CustomerID.HasValue)
            {
                MessageBox.Show("Khach vang lai khong co tai khoan so du!",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Pay("Balance");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _ticker?.Stop();
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmCloseSession_FormClosing(object sender, FormClosingEventArgs e)
            => _ticker?.Stop();
    }
}
