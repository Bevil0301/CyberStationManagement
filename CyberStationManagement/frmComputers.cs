using BLL;
using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmComputers : Form
    {
        private List<Computer> _computers = new List<Computer>();
        private List<Session> _sessions = new List<Session>();

        private readonly ComputerBLL _computerBLL;
        private readonly ProductBLL _productBLL = new ProductBLL(new ProductDAL());
        private readonly SessionDAL _sessionDAL = new SessionDAL();

        public frmComputers(ComputerBLL computerBll)
        {
            InitializeComponent();
            _computerBLL = computerBll;
            SetupGrid();
            SetupFilter();
        }

        private void SetupGrid()
        {
            dgvComputers.AutoGenerateColumns = false;
            dgvComputers.Font = new Font("Segoe UI", 9.5f);
            dgvComputers.RowTemplate.Height = 34;
            dgvComputers.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dgvComputers.BackgroundColor = Color.White;
            dgvComputers.BorderStyle = BorderStyle.None;
            dgvComputers.RowHeadersVisible = false;
            dgvComputers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComputers.MultiSelect = false;

            dgvComputers.Columns.Clear();
            dgvComputers.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name="colCode",   HeaderText="Ma may",     Width=90  },
                new DataGridViewTextBoxColumn { Name="colArea",   HeaderText="Khu vuc",    Width=80  },
                new DataGridViewTextBoxColumn { Name="colSpec",   HeaderText="Cau hinh",   Width=220 },
                new DataGridViewTextBoxColumn { Name="colPrice",  HeaderText="Gia/gio",    Width=90  },
                new DataGridViewTextBoxColumn { Name="colStatus", HeaderText="Trang thai", Width=110 },
                new DataGridViewTextBoxColumn { Name="colTime",   HeaderText="Thoi gian",  Width=90  },
                new DataGridViewTextBoxColumn { Name="colMoney",  HeaderText="Tam tinh",   Width=100 },
            });

            foreach (DataGridViewColumn col in dgvComputers.Columns)
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void SetupFilter()
        {
            cboFilter.Items.Clear();
            cboFilter.Items.AddRange(new[] { "Tat ca", "Available", "InUse", "Maintenance", "Broken" });
            cboFilter.SelectedIndex = 0;
        }

        // ================================================================
        // LOAD — có try-catch để không nuốt lỗi im lặng
        // ================================================================
        private void frmComputers_Load(object sender, EventArgs e)
        {
            try
            {
                LoadData();
                timerRefresh.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai du lieu may tinh:\n" + ex.Message,
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            _computers = _computerBLL.GetAllComputers();
            _sessions = _sessionDAL.GetActiveSessions();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            string status = cboFilter.SelectedItem?.ToString();
            dgvComputers.Rows.Clear();

            foreach (var pc in _computers)
            {
                bool matchKw = string.IsNullOrEmpty(keyword)
                    || pc.ComputerCode.ToLower().Contains(keyword)
                    || pc.AreaName.ToLower().Contains(keyword)
                    || (pc.CPU ?? "").ToLower().Contains(keyword);
                bool matchStatus = status == "Tat ca" || pc.Status == status;
                if (!matchKw || !matchStatus) continue;

                var s = _sessions.Find(x => x.ComputerID == pc.ComputerID);
                string time = s != null ? s.Duration.ToString(@"h\:mm\:ss") : "—";
                string money = s != null ? $"{s.CurrentAmount:N0}d" : "—";
                string spec = $"{pc.CPU} / {pc.RAM} / {pc.GPU}";

                int idx = dgvComputers.Rows.Add(
                    pc.ComputerCode, pc.AreaName, spec,
                    $"{pc.PricePerHour:N0}d",
                    StatusToVn(pc.Status), time, money);

                var row = dgvComputers.Rows[idx];
                row.Tag = pc;
                ColorRow(row, pc.Status);
            }
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            try
            {
                _sessions = _sessionDAL.GetActiveSessions();
                foreach (DataGridViewRow row in dgvComputers.Rows)
                {
                    var pc = row.Tag as Computer; if (pc == null) continue;
                    var s = _sessions.Find(x => x.ComputerID == pc.ComputerID);
                    row.Cells["colTime"].Value = s != null ? s.Duration.ToString(@"h\:mm\:ss") : "—";
                    row.Cells["colMoney"].Value = s != null ? $"{s.CurrentAmount:N0}d" : "—";
                }
            }
            catch { /* timer tick - bo qua loi refresh */ }
        }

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

        private string StatusToVn(string status)
        {
            switch (status)
            {
                case "Available": return "Trong";
                case "InUse": return "Dang dung";
                case "Maintenance": return "Bao tri";
                case "Broken": return "Hong";
                default: return status ?? "";
            }
        }

        private Computer GetSelectedComputer()
        {
            if (dgvComputers.CurrentRow == null)
            {
                MessageBox.Show("Vui long chon mot may tinh!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvComputers.CurrentRow.Tag as Computer;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            var pc = GetSelectedComputer(); if (pc == null) return;
            if (pc.Status != "Available")
            {
                MessageBox.Show($"May {pc.ComputerCode} khong o trang thai trong!", "Canh bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var form = new frmOpenSession(pc);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var pc = GetSelectedComputer(); if (pc == null) return;
            if (pc.Status != "InUse")
            {
                MessageBox.Show($"May {pc.ComputerCode} chua co phien nao!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var form = new frmCloseSession(pc);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnOrderFood_Click(object sender, EventArgs e)
        {
            var pc = GetSelectedComputer(); if (pc == null) return;
            if (pc.Status != "InUse")
            {
                MessageBox.Show("Chi co the dat do an khi may dang co phien!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var session = _sessionDAL.GetActiveSessions().Find(s => s.ComputerID == pc.ComputerID);
            if (session == null)
            {
                MessageBox.Show("Khong tim thay phien dang hoat dong!", "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            new frmOrderFood(session, _productBLL).ShowDialog();
        }

        private void btnMaintain_Click(object sender, EventArgs e)
        {
            var pc = GetSelectedComputer(); if (pc == null) return;
            if (pc.Status == "InUse")
            {
                MessageBox.Show("May dang co nguoi dung!", "Canh bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string newStatus = pc.Status == "Maintenance" ? "Available" : "Maintenance";
            if (MessageBox.Show("Xac nhan doi trang thai may?", "Hoi", MessageBoxButtons.YesNo)
                == DialogResult.Yes)
            {
                _computerBLL.UpdateComputerStatus(pc.ComputerID, newStatus);
                LoadData();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new frmAddEditComputer(_computerBLL);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var pc = GetSelectedComputer(); if (pc == null) return;
            var form = new frmAddEditComputer(_computerBLL);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilter();

        private void dgvComputers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var pc = dgvComputers.Rows[e.RowIndex].Tag as Computer; if (pc == null) return;
            if (pc.Status == "Available") btnOpen_Click(sender, e);
            else if (pc.Status == "InUse") btnClose_Click(sender, e);
        }
    }
}