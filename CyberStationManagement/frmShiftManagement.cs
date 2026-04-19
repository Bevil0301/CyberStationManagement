using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmShiftManagement : Form
    {
        private readonly StaffBLL _staffBLL;
        private readonly StaffModel _staff;

        public frmShiftManagement(StaffBLL bll, StaffModel staff)
        {
            InitializeComponent();
            _staffBLL = bll;
            _staff = staff;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            this.Text = $"Ca làm việc - {_staff.FullName}";
            lblStaffName.Text = $"Nhân viên: {_staff.FullName} ({_staff.StaffCode})";
            numMonth.Value = DateTime.Now.Month;
            numYear.Value = DateTime.Now.Year;
            cboShiftName.Items.AddRange(new[] { "Ca sáng", "Ca chiều", "Ca tối", "Ca đêm" });
            cboShiftName.SelectedIndex = 0;
            dtpWorkDate.Value = DateTime.Today;
            txtShiftStart.Text = "08:00";
            txtShiftEnd.Text = "16:00";
            LoadShifts();
        }

        private void LoadShifts()
        {
            var dt = _staffBLL.GetShifts(_staff.StaffID, (int)numMonth.Value, (int)numYear.Value);
            dgvShifts.DataSource = dt;
            if (dgvShifts.Columns.Contains("ShiftLogID"))
                dgvShifts.Columns["ShiftLogID"].Visible = false;

            // Tính tổng
            int present = 0; decimal totalHours = 0;
            foreach (System.Data.DataRow r in dt.Rows)
            {
                string s = r["Status"].ToString();
                if (s == "Present" || s == "Late") { present++; }
                if (r["ActualHours"] != System.DBNull.Value)
                    totalHours += Convert.ToDecimal(r["ActualHours"]);
            }
            lblSummary.Text = $"Số ca: {present}  |  Tổng giờ: {totalHours:N1}";
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadShifts();

        private void btnAddShift_Click(object sender, EventArgs e)
        {
            var (ok, msg) = _staffBLL.AddShift(
                _staff.StaffID,
                cboShiftName.Text,
                dtpWorkDate.Value,
                txtShiftStart.Text.Trim(),
                txtShiftEnd.Text.Trim());

            if (ok)
            {
                MessageBox.Show(msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShifts();
            }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}


