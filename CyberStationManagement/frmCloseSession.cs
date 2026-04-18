using BLL;
using CyberStationManagement.BLL; // Đảm bảo có using này
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmCloseSession : Form
    {
        private readonly Computer _pc;
        private Session _session;
        private System.Windows.Forms.Timer _ticker;
        private decimal _total = 0;

        // ✅ KHAI BÁO BLL: Để gọi các hàm không còn là static
        private readonly ComputerBLL _computerBLL = new ComputerBLL(new ComputerDAL());
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        // Giả sử bạn đã tạo SessionBLL, nếu chưa có thể gọi thẳng SessionDAL instance
        private readonly SessionDAL _sessionDAL = new SessionDAL();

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
            // ✅ SỬA: Gọi qua instance _sessionDAL thay vì static
            var sessions = _sessionDAL.GetActiveSessions();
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
            // ✅ SỬA: Gọi qua instance
            decimal foodFee = _sessionDAL.GetFoodTotal(_session.SessionID);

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
                // ✅ SỬA: Nên đưa logic kiểm tra số dư và trừ tiền vào CustomerBLL
                // Ở đây tôi sửa tạm để hết lỗi static gọi DatabaseHelper
                var customer = _customerBLL.GetCustomerByID(_session.CustomerID.Value);

                if (customer == null || customer.Balance < _total)
                {
                    MessageBox.Show(
                        string.Format("Số dư không đủ!\nSố dư: {0:N0}đ\nCần: {1:N0}đ",
                            customer?.Balance ?? 0, _total),
                        "Không đủ tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _ticker.Start();
                    return;
                }

                // Gọi hàm trừ tiền trong BLL (Bạn cần viết hàm này trong CustomerBLL)
                _customerBLL.DeductBalance(_session.CustomerID.Value, _total);
            }

            // ✅ SỬA LỖI STATIC: Gọi qua các instance BLL/DAL
            _sessionDAL.CloseSession(_session.SessionID, _total, method);
            _computerBLL.UpdateComputerStatus(_pc.ComputerID, "Available");

            decimal food = _sessionDAL.GetFoodTotal(_session.SessionID);

            // Logic tạo hóa đơn (Invoices) nên được đưa vào một InvoiceDAL hoặc SessionDAL
            CreateInvoice(_session, food, method);

            MessageBox.Show(string.Format("Thanh toán thành công!\nTổng: {0:N0}đ", _total),
                "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CreateInvoice(Session s, decimal foodFee, string method)
        {
            // Tạm thời dùng DatabaseHelper ở đây, nhưng đúng chuẩn nên nằm trong DAL
            DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO Invoices (InvoiceCode,SessionID,CustomerID,StaffID,ComputerFee,FoodFee,TotalAmount,FinalAmount,PaymentMethod,IsPaid,InvoiceTime)
                  VALUES(@code,@sid,@cid,@stf,@cf,@ff,@tot,@tot,@pay,1,GETDATE())",
                new SqlParameter[] {
                    new SqlParameter("@code", "HD"+DateTime.Now.ToString("yyyyMMddHHmmss")),
                    new SqlParameter("@sid",  s.SessionID),
                    new SqlParameter("@cid",  s.CustomerID.HasValue ? (object)s.CustomerID.Value : DBNull.Value),
                    new SqlParameter("@stf",  SessionManager.CurrentUser != null ? (object)SessionManager.CurrentUser.UserID : DBNull.Value),
                    new SqlParameter("@cf",   s.CurrentAmount),
                    new SqlParameter("@ff",   foodFee),
                    new SqlParameter("@tot",  _total),
                    new SqlParameter("@pay",  method)
                });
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