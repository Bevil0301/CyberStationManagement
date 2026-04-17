using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;

namespace CyberStationManagement.Forms
{
    public partial class frmCloseSession : Form
    {
        private readonly Computer _pc;
        private Session _session;
        private System.Windows.Forms.Timer _ticker;
        private decimal _total = 0;

        // ✅ Constructor PHẢI có tham số Computer pc
        public frmCloseSession(Computer pc)
        {
            InitializeComponent();
            _pc = pc;
        }

        private void frmCloseSession_Load(object sender, EventArgs e)
        {
            LoadSession();
            SetupTimer();
        }

        private void LoadSession()
        {
            var sessions = SessionDAL.GetActiveSessions();
            foreach (var s in sessions)
            {
                if (s.ComputerID == _pc.ComputerID)
                {
                    _session = s;
                    break;
                }
            }

            if (_session == null)
            {
                MessageBox.Show("Không tìm thấy phiên đang hoạt động!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblComputer.Text = string.Format("{0}  ·  {1}",
                _pc.ComputerCode, _pc.AreaName);
            lblCustomer.Text = string.IsNullOrEmpty(_session.CustomerName)
                ? "Khách vãng lai" : _session.CustomerName;

            UpdateSummary();
        }

        private void SetupTimer()
        {
            _ticker = new System.Windows.Forms.Timer();
            _ticker.Interval = 1000;
            _ticker.Tick += (s, e) => UpdateSummary();
            _ticker.Start();
        }

        private void UpdateSummary()
        {
            if (_session == null) return;
            var dur = DateTime.Now - _session.StartTime;
            lblTimer.Text = dur.ToString(@"h\:mm\:ss");
            decimal compFee = _session.CurrentAmount;
            decimal foodFee = SessionDAL.GetFoodTotal(_session.SessionID);
            _total = compFee + foodFee;
            lblComputerFee.Text = string.Format("{0:N0}đ", compFee);
            lblFoodFee.Text = string.Format("{0:N0}đ", foodFee);
            lblTotal.Text = string.Format("{0:N0}đ", _total);
        }

        private void Pay(string method)
        {
            _ticker.Stop();

            if (method == "Balance" && _session.CustomerID.HasValue)
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT Balance FROM Customers WHERE CustomerID = @id",
                    new[] { new SqlParameter("@id", _session.CustomerID.Value) });

                decimal balance = (decimal)dt.Rows[0]["Balance"];
                if (balance < _total)
                {
                    MessageBox.Show(
                        string.Format("Số dư không đủ!\nSố dư: {0:N0}đ\nCần: {1:N0}đ",
                            balance, _total),
                        "Không đủ tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _ticker.Start();
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE Customers SET Balance = Balance - @amt,
                      TotalSpent = TotalSpent + @amt WHERE CustomerID = @id",
                    new SqlParameter[] {
                        new SqlParameter("@amt", _total),
                        new SqlParameter("@id",  _session.CustomerID.Value)
                    });
            }

            SessionDAL.CloseSession(_session.SessionID, _total, method);
            ComputerDAL.UpdateStatus(_pc.ComputerID, "Available");

            decimal food = SessionDAL.GetFoodTotal(_session.SessionID);
            DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO Invoices
                  (InvoiceCode,SessionID,CustomerID,StaffID,
                   ComputerFee,FoodFee,TotalAmount,FinalAmount,
                   PaymentMethod,IsPaid,InvoiceTime)
                  VALUES(@code,@sid,@cid,@stf,
                         @cf,@ff,@tot,@tot,@pay,1,GETDATE())",
                new SqlParameter[] {
                    new SqlParameter("@code", "HD"+DateTime.Now.ToString("yyyyMMddHHmmss")),
                    new SqlParameter("@sid",  _session.SessionID),
                    new SqlParameter("@cid",  _session.CustomerID.HasValue
                        ? (object)_session.CustomerID.Value : DBNull.Value),
                    new SqlParameter("@stf",  SessionManager.CurrentUser != null
                        ? (object)SessionManager.CurrentUser.UserID : DBNull.Value),
                    new SqlParameter("@cf",   _session.CurrentAmount),
                    new SqlParameter("@ff",   food),
                    new SqlParameter("@tot",  _total),
                    new SqlParameter("@pay",  method)
                });

            MessageBox.Show(string.Format("Thanh toán thành công!\nTổng: {0:N0}đ", _total),
                "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCash_Click(object sender, EventArgs e) => Pay("Cash");

        private void btnBalance_Click(object sender, EventArgs e)
        {
            if (!_session.CustomerID.HasValue)
            {
                MessageBox.Show("Khách vãng lai không có tài khoản số dư!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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