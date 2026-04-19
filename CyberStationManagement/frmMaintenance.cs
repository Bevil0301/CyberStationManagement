using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;

namespace CyberStationManagement.Forms
{
    public partial class frmMaintenance : Form
    {
        private readonly MaintenanceBLL _mainBLL;
        private readonly ComputerBLL _computerBLL;
        private List<MaintenanceModel> _list = new List<MaintenanceModel>();

        public frmMaintenance(MaintenanceBLL mainBLL, ComputerBLL computerBLL)
        {
            InitializeComponent();
            _mainBLL = mainBLL;
            _computerBLL = computerBLL;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            SetupGrid();
            cboStatusFilter.Items.AddRange(new[] { "Tất cả", "Đang chờ", "Đang tiến hành", "Hoàn thành" });
            cboStatusFilter.SelectedIndex = 0;
            LoadComputerList();
        }

        private void SetupGrid()
        {
            dgvMaintenance.AutoGenerateColumns = false;
            dgvMaintenance.Font = new Font("Segoe UI", 9.5f);
            dgvMaintenance.RowTemplate.Height = 32;
            dgvMaintenance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMaintenance.MultiSelect = false;
            dgvMaintenance.ReadOnly = true;
            dgvMaintenance.BackgroundColor = Color.White;
            dgvMaintenance.BorderStyle = BorderStyle.None;
            dgvMaintenance.RowHeadersVisible = false;

            dgvMaintenance.Columns.Clear();
            dgvMaintenance.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name="colMID",   HeaderText="ID",          Width=50 },
                new DataGridViewTextBoxColumn { Name="colMPC",   HeaderText="Máy tính",    Width=100 },
                new DataGridViewTextBoxColumn { Name="colMType", HeaderText="Loại",        Width=100 },
                new DataGridViewTextBoxColumn { Name="colMIss",  HeaderText="Vấn đề",      Width=200 },
                new DataGridViewTextBoxColumn { Name="colMStaff",HeaderText="Kỹ thuật viên",Width=130 },
                new DataGridViewTextBoxColumn { Name="colMStart",HeaderText="Bắt đầu",     Width=130 },
                new DataGridViewTextBoxColumn { Name="colMDur",  HeaderText="Thời gian",   Width=90  },
                new DataGridViewTextBoxColumn { Name="colMCost", HeaderText="Chi phí (đ)", Width=100 },
                new DataGridViewTextBoxColumn { Name="colMStat", HeaderText="Trạng thái",  Width=90  },
            });
            dgvMaintenance.Columns["colMCost"].DefaultCellStyle.Format = "N0";
            dgvMaintenance.Columns["colMCost"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void LoadComputerList()
        {
            var computers = _computerBLL.GetAllComputers();
            cboComputer.Items.Clear();
            cboComputer.Items.Add("-- Chọn máy --");
            foreach (var c in computers)
                cboComputer.Items.Add($"{c.ComputerCode} ({c.AreaName}) - {c.Status}");

            // Store computers separately for Tag lookup
            cboComputer.Tag = computers;
            cboComputer.SelectedIndex = 0;
        }

        // ================================================================
        // LOAD DỮ LIỆU
        // ================================================================
        private void frmMaintenance_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            string filter = cboStatusFilter.SelectedItem?.ToString();
            _list = _mainBLL.GetAll(filter == "Tất cả" ? null : filter);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvMaintenance.Rows.Clear();
            foreach (var m in _list)
            {
                int idx = dgvMaintenance.Rows.Add(
                    m.MaintenanceID,
                    m.ComputerCode,
                    m.MaintenanceType,
                    m.Issue ?? "—",
                    m.StaffName,
                    m.StartTime.ToString("dd/MM/yyyy HH:mm"),
                    m.DurationStr,
                    m.Cost,
                    m.Status
                );
                var row = dgvMaintenance.Rows[idx];
                row.Tag = m;
                ColorRow(row, m.Status);
            }
            lblCount.Text = $"Tổng: {dgvMaintenance.Rows.Count} bản ghi";
        }

        private void ColorRow(DataGridViewRow row, string status)
        {
            switch (status)
            {
                case "Đang chờ": row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205); break;
                case "Đang tiến hành": row.DefaultCellStyle.BackColor = Color.FromArgb(207, 226, 255); break;
                case "Hoàn thành": row.DefaultCellStyle.BackColor = Color.FromArgb(212, 237, 218); break;
            }
        }

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => LoadData();

        // ================================================================
        // TẠO YÊU CẦU BẢO TRÌ MỚI
        // ================================================================
        private void btnCreate_Click(object sender, EventArgs e)
        {
            var computers = cboComputer.Tag as List<Computer>;
            int selIdx = cboComputer.SelectedIndex - 1; // -1 vì item đầu là placeholder
            if (selIdx < 0 || computers == null)
            {
                MessageBox.Show("Vui lòng chọn máy tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pc = computers[selIdx];
            var form = new frmAddMaintenance(_mainBLL, pc);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
                LoadComputerList();
            }
        }

        // ================================================================
        // CẬP NHẬT TRẠNG THÁI → InProgress
        // ================================================================
        private void btnStartWork_Click(object sender, EventArgs e)
        {
            var m = GetSelected();
            if (m == null) return;
            if (m.Status != "Đang chờ")
            {
                MessageBox.Show("Chỉ có thể bắt đầu yêu cầu đang ở trạng thái Đang chờ!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (ok, msg) = _mainBLL.UpdateStatus(m.MaintenanceID, m.ComputerID,
                "InProgress", m.Cost, m.Solution);
            ShowResult(ok, msg);
        }

        // ================================================================
        // HOÀN THÀNH BẢO TRÌ
        // ================================================================
        private void btnComplete_Click(object sender, EventArgs e)
        {
            var m = GetSelected();
            if (m == null) return;
            if (m.Status == "Hoàn thành")
            {
                MessageBox.Show("Yêu cầu này đã hoàn thành!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var form = new frmCompleteMaintenace(m);
            if (form.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg) = _mainBLL.UpdateStatus(
                    m.MaintenanceID, m.ComputerID, "Hoàn thành",
                    form.FinalCost, form.Solution);
                ShowResult(ok, msg);
                if (ok) LoadComputerList();
            }
        }

        // ================================================================
        // XOÁ
        // ================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            var m = GetSelected();
            if (m == null) return;
            if (m.Status == "Đang tiến hành")
            {
                MessageBox.Show("Không thể xóa bản ghi đang xử lý!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Xóa bản ghi bảo trì này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            var (ok, msg) = _mainBLL.Delete(m.MaintenanceID);
            ShowResult(ok, msg);
        }

        // ================================================================
        // BÁO CÁO CHI PHÍ
        // ================================================================
        private void btnCostReport_Click(object sender, EventArgs e)
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            var dt = _mainBLL.GetCostReport(month, year);

            var dlg = new Form
            {
                Text = $"Báo cáo chi phí bảo trì - {month}/{year}",
                Size = new Size(700, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dt,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5f)
            };
            dlg.Controls.Add(dgv);
            dlg.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

        // ================================================================
        // HELPERS
        // ================================================================
        private MaintenanceModel GetSelected()
        {
            if (dgvMaintenance.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một bản ghi!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvMaintenance.CurrentRow.Tag as MaintenanceModel;
        }

        private void ShowResult(bool ok, string msg)
        {
            if (ok)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}