using CyberStationManagement.BLL;
using CyberStationManagement.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    public partial class frmAddMaintenance : Form
    {
        private readonly MaintenanceBLL _mainBLL;
        private readonly Computer _pc;

        public frmAddMaintenance(MaintenanceBLL mainBLL, Computer pc)
        {
            InitializeComponent();
            _mainBLL = mainBLL;
            _pc = pc;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            lblPcInfo.Text = $"Máy tính: {_pc.ComputerCode}  |  Khu vực: {_pc.AreaName}  |  Trạng thái: {_pc.Status}";
            cboType.Items.AddRange(new[] { "Preventive", "Corrective", "Upgrade" });
            cboType.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var m = new MaintenanceModel
            {
                ComputerID = _pc.ComputerID,
                MaintenanceType = cboType.Text,
                Issue = txtIssue.Text.Trim(),
                Note = txtNote.Text.Trim(),
                Cost = numCost.Value,
                Status = "Pending"
            };

            var (ok, msg) = _mainBLL.CreateMaintenance(m);
            if (ok)
            {
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

    
}