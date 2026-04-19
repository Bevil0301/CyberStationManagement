using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmCustomers : Form
    {
        private readonly CustomerBLL _customerBLL;
        private List<Customer> _customers = new List<Customer>();
        private Customer _selectedCustomer = null;

        public frmCustomers(CustomerBLL customerBLL)
        {
            InitializeComponent();
            _customerBLL = customerBLL;
            InitCustomUI();
        }

        // ================================================================
        // KHỞI TẠO UI (KHÔNG được đặt trong InitializeComponent)
        // ================================================================
        private void InitCustomUI()
        {
            SetupGrid();
        }

        private void SetupGrid()
        {
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.Font = new Font("Segoe UI", 9.5f);
            dgvCustomers.RowTemplate.Height = 34;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            dgvCustomers.Columns.Clear();
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name="colCode",    HeaderText="Mã KH",       DataPropertyName="CustomerCode",   Width=90 },
                new DataGridViewTextBoxColumn { Name="colName",    HeaderText="Họ và tên",   DataPropertyName="FullName",        Width=160 },
                new DataGridViewTextBoxColumn { Name="colPhone",   HeaderText="Điện thoại",  DataPropertyName="PhoneNumber",     Width=110 },
                new DataGridViewTextBoxColumn { Name="colEmail",   HeaderText="Email",       DataPropertyName="Email",           Width=160 },
                new DataGridViewTextBoxColumn { Name="colBalance", HeaderText="Số dư (đ)",   DataPropertyName="Balance",         Width=110 },
                new DataGridViewTextBoxColumn { Name="colLevel",   HeaderText="Hạng thành viên", DataPropertyName="MembershipLevel", Width=120 },
                new DataGridViewTextBoxColumn { Name="colSpent",   HeaderText="Tổng chi (đ)",DataPropertyName="TotalSpent",      Width=120 },
                new DataGridViewTextBoxColumn { Name="colPoints",  HeaderText="Điểm tích",   DataPropertyName="LoyaltyPoints",   Width=80  },
                new DataGridViewTextBoxColumn { Name="colStatus",  HeaderText="Trạng thái",  Width=90 },
            });

            // Format cột số tiền
            dgvCustomers.Columns["colBalance"].DefaultCellStyle.Format = "N0";
            dgvCustomers.Columns["colSpent"].DefaultCellStyle.Format = "N0";
            dgvCustomers.Columns["colBalance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCustomers.Columns["colSpent"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn col in dgvCustomers.Columns)
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // ================================================================
        // LOAD DỮ LIỆU
        // ================================================================
        private void frmCustomers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _customers = _customerBLL.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string kw = txtSearch.Text.Trim().ToLower();
            dgvCustomers.Rows.Clear();

            foreach (var c in _customers)
            {
                bool match = string.IsNullOrEmpty(kw)
                    || c.CustomerCode.ToLower().Contains(kw)
                    || c.FullName.ToLower().Contains(kw)
                    || (c.PhoneNumber ?? "").ToLower().Contains(kw)
                    || (c.Email ?? "").ToLower().Contains(kw);

                if (!match) continue;

                int idx = dgvCustomers.Rows.Add(
                    c.CustomerCode,
                    c.FullName,
                    c.PhoneNumber,
                    c.Email,
                    c.Balance,
                    MembershipToVietnamese(c.MembershipLevel),
                    c.TotalSpent,
                    c.LoyaltyPoints,
                    c.IsLocked ? "Bị khoá" : (c.IsActive ? "Hoạt động" : "Vô hiệu")
                );

                var row = dgvCustomers.Rows[idx];
                row.Tag = c;
                ColorRowByMembership(row, c.MembershipLevel);

                if (c.IsLocked)
                    row.DefaultCellStyle.ForeColor = Color.Red;
            }

            lblCount.Text = $"Tổng: {dgvCustomers.Rows.Count} khách hàng";
        }

        private void ColorRowByMembership(DataGridViewRow row, string level)
        {
            Color bg;
            switch (level)
            {
                case "Platinum": bg = Color.FromArgb(240, 248, 255); break;
                case "Gold": bg = Color.FromArgb(255, 252, 235); break;
                case "Silver": bg = Color.FromArgb(245, 245, 245); break;
                default: bg = Color.White; break;
            }
            row.DefaultCellStyle.BackColor = bg;
        }

        private string MembershipToVietnamese(string level)
        {
            switch (level)
            {
                case "Bronze": return "Đồng";
                case "Silver": return "Bạc";
                case "Gold": return "Vàng";
                case "Platinum": return "Bạch kim";
                default: return level;
            }
        }

        // ================================================================
        // SỰ KIỆN TÌM KIẾM
        // ================================================================
        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();

        // ================================================================
        // CHỌN DÒNG
        // ================================================================
        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            _selectedCustomer = dgvCustomers.CurrentRow.Tag as Customer;
            if (_selectedCustomer == null) return;

            // Hiển thị thông tin ở panel bên phải
            lblDetailCode.Text = _selectedCustomer.CustomerCode;
            lblDetailName.Text = _selectedCustomer.FullName;
            lblDetailPhone.Text = _selectedCustomer.PhoneNumber ?? "—";
            lblDetailEmail.Text = _selectedCustomer.Email ?? "—";
            lblDetailBalance.Text = $"{_selectedCustomer.Balance:N0} đ";
            lblDetailLevel.Text = MembershipToVietnamese(_selectedCustomer.MembershipLevel);
            lblDetailSpent.Text = $"{_selectedCustomer.TotalSpent:N0} đ";
            lblDetailPoints.Text = $"{_selectedCustomer.LoyaltyPoints} điểm";

            // ✅ FIX: Cập nhật text nút Khoá/Mở theo trạng thái thực tế
            if (_selectedCustomer.IsLocked)
            {
                btnToggleLock.Text = "Mo khoa";
                btnToggleLock.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            }
            else
            {
                btnToggleLock.Text = "Khoa TK";
                btnToggleLock.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            }
        }

        private void dgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private Customer GetSelectedCustomer()
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvCustomers.CurrentRow.Tag as Customer;
        }

        // ================================================================
        // THÊM KHÁCH HÀNG
        // ================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new frmAddEditCustomer(_customerBLL, null);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        // ================================================================
        // SỬA KHÁCH HÀNG
        // ================================================================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            var c = GetSelectedCustomer();
            if (c == null) return;

            var form = new frmAddEditCustomer(_customerBLL, c);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        // ================================================================
        // XOÁ KHÁCH HÀNG
        // ================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            var c = GetSelectedCustomer();
            if (c == null) return;

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xoá khách hàng\n\"{c.FullName}\" ({c.CustomerCode})?",
                "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = _customerBLL.Delete(c.UserID);
            if (ok)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // NẠP TIỀN
        // ================================================================
        private void btnTopUp_Click(object sender, EventArgs e)
        {
            var c = GetSelectedCustomer();
            if (c == null) return;

            var form = new frmTopUp(_customerBLL, c);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        // ================================================================
        // XEM LỊCH SỬ NẠP TIỀN
        // ================================================================
        private void btnHistory_Click(object sender, EventArgs e)
        {
            var c = GetSelectedCustomer();
            if (c == null) return;

            var dt = _customerBLL.GetTopUpHistory(c.CustomerID);

            var dlg = new Form
            {
                Text = $"Lịch sử nạp tiền - {c.FullName}",
                Size = new Size(700, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dt,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 9f)
            };
            dlg.Controls.Add(dgv);
            dlg.ShowDialog();
        }

        // ================================================================
        // KHOÁ / MỞ KHOÁ TÀI KHOẢN
        // ================================================================
        private void btnToggleLock_Click(object sender, EventArgs e)
        {
            var c = GetSelectedCustomer();
            if (c == null) return;

            string action = c.IsLocked ? "mở khoá" : "khoá";
            var confirm = MessageBox.Show(
                $"Xác nhận {action} tài khoản \"{c.FullName}\"?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // Gọi Update — đổi IsLocked
            c.IsLocked = !c.IsLocked;
            var (ok, msg) = _customerBLL.Update(c);
            if (ok)
            {
                MessageBox.Show($"Đã {action} tài khoản thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // LÀM MỚI
        // ================================================================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }
    }
}