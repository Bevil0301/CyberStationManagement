using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmStaff : Form
    {
        private readonly StaffBLL _staffBLL;
        private List<StaffModel> _staffList = new List<StaffModel>();
        private StaffModel _selected = null;

        public frmStaff(StaffBLL staffBLL)
        {
            InitializeComponent();
            _staffBLL = staffBLL;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            SetupGrid();
        }

        private void SetupGrid()
        {
            dgvStaff.AutoGenerateColumns = false;
            dgvStaff.Font = new Font("Segoe UI", 9.5f);
            dgvStaff.RowTemplate.Height = 34;
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.MultiSelect = false;
            dgvStaff.ReadOnly = true;
            dgvStaff.BackgroundColor = Color.White;
            dgvStaff.BorderStyle = BorderStyle.None;
            dgvStaff.RowHeadersVisible = false;

            dgvStaff.Columns.Clear();
            dgvStaff.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name="colCode",     HeaderText="Mã NV",       DataPropertyName="StaffCode",    Width=80  },
                new DataGridViewTextBoxColumn { Name="colName",     HeaderText="Họ và tên",   DataPropertyName="FullName",      Width=160 },
                new DataGridViewTextBoxColumn { Name="colPosition", HeaderText="Chức vụ",     DataPropertyName="Position",      Width=120 },
                new DataGridViewTextBoxColumn { Name="colPhone",    HeaderText="Điện thoại",  DataPropertyName="PhoneNumber",   Width=110 },
                new DataGridViewTextBoxColumn { Name="colSalary",   HeaderText="Lương cơ bản",DataPropertyName="BaseSalary",    Width=110 },
                new DataGridViewTextBoxColumn { Name="colContract", HeaderText="Loại HĐ",     DataPropertyName="ContractType",  Width=90  },
                new DataGridViewTextBoxColumn { Name="colHire",     HeaderText="Ngày vào làm",Width=110 },
                new DataGridViewTextBoxColumn { Name="colStatus",   HeaderText="Trạng thái",  Width=90  },
            });
            dgvStaff.Columns["colSalary"].DefaultCellStyle.Format = "N0";
            dgvStaff.Columns["colSalary"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void frmStaff_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            _staffList = _staffBLL.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string kw = txtSearch.Text.Trim().ToLower();
            dgvStaff.Rows.Clear();

            foreach (var s in _staffList)
            {
                bool match = string.IsNullOrEmpty(kw)
                    || s.StaffCode.ToLower().Contains(kw)
                    || s.FullName.ToLower().Contains(kw)
                    || (s.PhoneNumber ?? "").ToLower().Contains(kw)
                    || s.Position.ToLower().Contains(kw);
                if (!match) continue;

                int idx = dgvStaff.Rows.Add(
                    s.StaffCode, s.FullName, s.Position, s.PhoneNumber,
                    s.BaseSalary, s.ContractType,
                    s.HireDate.ToString("dd/MM/yyyy"),
                    s.IsLocked ? "Bị khóa" : (s.IsActive ? "Hoạt động" : "Nghỉ việc")
                );
                var row = dgvStaff.Rows[idx];
                row.Tag = s;
                if (s.IsLocked) row.DefaultCellStyle.ForeColor = Color.Red;
                else if (!s.IsActive) row.DefaultCellStyle.ForeColor = Color.Gray;
            }

            lblCount.Text = $"Tổng: {dgvStaff.Rows.Count} nhân viên";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void dgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null) return;
            _selected = dgvStaff.CurrentRow.Tag as StaffModel;
        }

        private void dgvStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private StaffModel GetSelected()
        {
            if (dgvStaff.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvStaff.CurrentRow.Tag as StaffModel;
        }

        // ── CRUD ───────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new frmAddEditStaff(_staffBLL, null);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var s = GetSelected();
            if (s == null) return;
            var form = new frmAddEditStaff(_staffBLL, s);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var s = GetSelected();
            if (s == null) return;
            if (MessageBox.Show($"Xóa nhân viên \"{s.FullName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var (ok, msg) = _staffBLL.Delete(s.UserID);
            if (ok) { MessageBox.Show(msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ── CA LÀM VIỆC ────────────────────────────────────────────────────
        private void btnShifts_Click(object sender, EventArgs e)
        {
            var s = GetSelected();
            if (s == null) return;
            var form = new frmShiftManagement(_staffBLL, s);
            form.ShowDialog();
        }

        // ── TÍNH LƯƠNG ─────────────────────────────────────────────────────
        private void btnSalary_Click(object sender, EventArgs e)
        {
            var s = GetSelected();
            if (s == null) return;

            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            var (luong, soCa, tongGio) = _staffBLL.CalculateSalary(s.StaffID, month, year);

            MessageBox.Show(
                $"LƯƠNG THÁNG {month}/{year}\n" +
                $"Nhân viên: {s.FullName}\n" +
                $"Lương cơ bản: {s.BaseSalary:N0} d\n" +
                $"Số ca đã làm: {soCa}\n" +
                $"Tổng giờ: {tongGio:N1} giờ\n\n" +
                $"Lương ước tính: {luong:N0} d",
                "Tính lương", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }
    }
}