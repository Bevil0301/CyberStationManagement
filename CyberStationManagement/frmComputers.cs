using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;

namespace CyberStationManagement.Forms
{
    public partial class frmComputers : Form
    {
        private List<Computer> _computers = new List<Computer>();
        private List<Session> _sessions = new List<Session>();

        public frmComputers()
        {
            InitializeComponent();
            SetupGrid();
            SetupFilter();
        }

        // ── Khởi tạo cột DataGridView ────────────────────────────
        private void SetupGrid()
        {
            dgvComputers.AutoGenerateColumns = false;
            dgvComputers.Font = new Font("Segoe UI", 9.5f);
            dgvComputers.RowTemplate.Height = 34;
            dgvComputers.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            dgvComputers.Columns.Clear();
            dgvComputers.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                    { Name="colCode",   HeaderText="Mã máy",      DataPropertyName="ComputerCode", Width=90 },
                new DataGridViewTextBoxColumn
                    { Name="colArea",   HeaderText="Khu vực",     DataPropertyName="AreaName",     Width=75 },
                new DataGridViewTextBoxColumn
                    { Name="colSpec",   HeaderText="Cấu hình",    Width=200 },
                new DataGridViewTextBoxColumn
                    { Name="colPrice",  HeaderText="Giá/giờ",     DataPropertyName="PricePerHour", Width=80 },
                new DataGridViewTextBoxColumn
                    { Name="colStatus", HeaderText="Trạng thái",  Width=100 },
                new DataGridViewTextBoxColumn
                    { Name="colTime",   HeaderText="Thời gian",   Width=85 },
                new DataGridViewTextBoxColumn
                    { Name="colMoney",  HeaderText="Tạm tính",    Width=90 },
            });

            // Can giữa header
            foreach (DataGridViewColumn col in dgvComputers.Columns)
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void SetupFilter()
        {
            cboFilter.Items.AddRange(new[] {
                "Tất cả", "Available", "InUse", "Maintenance", "Broken" });
            cboFilter.SelectedIndex = 0;
        }

        // ── Load dữ liệu ─────────────────────────────────────────
        private void frmComputers_Load(object sender, EventArgs e)
        {
            LoadData();
            timerRefresh.Start();
        }

        private void LoadData()
        {
            _computers = ComputerDAL.GetAll();
            _sessions = SessionDAL.GetActiveSessions();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            string status = cboFilter.SelectedItem?.ToString();

            dgvComputers.Rows.Clear();

            foreach (var pc in _computers)
            {
                // Lọc theo từ khóa
                bool matchKeyword = string.IsNullOrEmpty(keyword)
                    || pc.ComputerCode.ToLower().Contains(keyword)
                    || pc.AreaName.ToLower().Contains(keyword)
                    || (pc.CPU ?? "").ToLower().Contains(keyword);

                // Lọc theo trạng thái
                bool matchStatus = status == "Tất cả" || pc.Status == status;

                if (!matchKeyword || !matchStatus) continue;

                // Tìm session đang active của máy này
                var s = _sessions.Find(x => x.ComputerID == pc.ComputerID);

                string timeStr = s != null ? s.Duration.ToString(@"h\:mm\:ss") : "—";
                string moneyStr = s != null ? $"{s.CurrentAmount:N0}đ" : "—";
                string spec = $"{pc.CPU} / {pc.RAM} / {pc.GPU}";

                int idx = dgvComputers.Rows.Add(
                    pc.ComputerCode,
                    pc.AreaName,
                    spec,
                    $"{pc.PricePerHour:N0}đ",
                    StatusToVietnamese(pc.Status),
                    timeStr,
                    moneyStr
                );

                var row = dgvComputers.Rows[idx];
                row.Tag = pc;
                ColorRow(row, pc.Status);
            }
        }

        // ── Timer tick mỗi giây — cập nhật thời gian & tiền ─────
        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            _sessions = SessionDAL.GetActiveSessions();
            foreach (DataGridViewRow row in dgvComputers.Rows)
            {
                var pc = row.Tag as Computer;
                if (pc == null) continue;

                var s = _sessions.Find(x => x.ComputerID == pc.ComputerID);
                row.Cells["colTime"].Value = s != null
                    ? s.Duration.ToString(@"h\:mm\:ss") : "—";
                row.Cells["colMoney"].Value = s != null
                    ? string.Format("{0:N0}đ", s.CurrentAmount) : "—";
            }
        }

        // ── Màu dòng theo trạng thái ─────────────────────────────
        private void ColorRow(DataGridViewRow row, string status)
        {
            Color bg;
            switch (status)
            {
                case "Available": bg = Color.FromArgb(234, 243, 222); break;
                case "InUse": bg = Color.FromArgb(238, 237, 254); break;
                case "Maintenance": bg = Color.FromArgb(250, 238, 218); break;
                case "Broken": bg = Color.FromArgb(252, 235, 235); break;
                default: bg = Color.White; break;
            }
            row.DefaultCellStyle.BackColor = bg;
        }

        private string StatusToVietnamese(string status)
        {
            switch (status)
            {
                case "Available": return "Trống";
                case "InUse": return "Đang dùng";
                case "Maintenance": return "Bảo trì";
                case "Broken": return "Hỏng";
                default: return status;
            }
        }

        // ── Lấy máy đang được chọn ───────────────────────────────
        private Computer GetSelectedComputer()
        {
            if (dgvComputers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một máy tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            var pc = dgvComputers.CurrentRow.Tag as Computer;
            if (pc == null)
                MessageBox.Show("Vui lòng chọn một máy tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return pc;
        }

        // ── Nút Mở phiên ─────────────────────────────────────────
        private void btnOpen_Click(object sender, EventArgs e)
        {
            Computer pc = GetSelectedComputer();
            if (pc == null) return;

            if (pc.Status != "Available")
            {
                MessageBox.Show("Máy " + pc.ComputerCode + " không ở trạng thái trống!\nTrạng thái: "
                    + StatusToVietnamese(pc.Status),
                    "Không thể mở phiên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmOpenSession form = new frmOpenSession(pc);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        // ── Nút Kết thúc phiên ───────────────────────────────────
        private void btnClose_Click(object sender, EventArgs e)
        {
            Computer pc = GetSelectedComputer();
            if (pc == null) return;

            if (pc.Status != "InUse")
            {
                MessageBox.Show("Máy " + pc.ComputerCode + " chưa có phiên nào!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmCloseSession form = new frmCloseSession(pc);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        // ── Nút Bảo trì ──────────────────────────────────────────
        private void btnMaintain_Click(object sender, EventArgs e)
        {
            Computer pc = GetSelectedComputer();
            if (pc == null) return;

            if (pc.Status == "InUse")
            {
                MessageBox.Show("Máy đang có người dùng, không thể chuyển bảo trì!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string newStatus = pc.Status == "Maintenance" ? "Available" : "Maintenance";
            string msg = newStatus == "Maintenance"
                ? "Chuyển " + pc.ComputerCode + " sang Bảo trì?"
                : "Xác nhận " + pc.ComputerCode + " đã sửa xong, chuyển về Trống?";

            if (MessageBox.Show(msg, "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ComputerDAL.UpdateStatus(pc.ComputerID, newStatus);
                LoadData();
            }
        }

        // ── Nút Thêm máy ─────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEditComputer form = new frmAddEditComputer(null);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        // ── Nút Sửa máy ──────────────────────────────────────────
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Computer pc = GetSelectedComputer();
            if (pc == null) return;
            frmAddEditComputer form = new frmAddEditComputer(pc);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        // ── Tìm kiếm / lọc realtime ──────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
            => ApplyFilter();

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
            => ApplyFilter();

        // ── Double click vào dòng → mở nhanh nếu trống, đóng nếu đang dùng
        private void dgvComputers_CellDoubleClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var pc = dgvComputers.Rows[e.RowIndex].Tag as Computer;
            if (pc == null) return;

            if (pc.Status == "Available") btnOpen_Click(sender, e);
            else if (pc.Status == "InUse") btnClose_Click(sender, e);
        }
    }
}