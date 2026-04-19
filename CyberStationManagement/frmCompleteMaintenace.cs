using CyberStationManagement.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement.Forms
{
    /// <summary>
    /// Dialog nhập chi phí thực tế và giải pháp khi hoàn thành bảo trì.
    /// </summary>
    public partial class frmCompleteMaintenace : Form
    {
        public decimal FinalCost { get; private set; }
        public string Solution { get; private set; }

        private readonly MaintenanceModel _m;

        public frmCompleteMaintenace(MaintenanceModel m)
        {
            InitializeComponent();
            _m = m;
            InitCustomUI();
        }

        private void InitCustomUI()
        {
            lblInfo.Text = $"Máy: {_m.ComputerCode}  |  Vấn đề: {_m.Issue ?? "—"}";
            numFinalCost.Value = _m.Cost;
            txtSolution.Text = _m.Solution ?? "";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSolution.Text))
            {
                MessageBox.Show("Vui lòng nhập giải pháp xử lý!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FinalCost = numFinalCost.Value;
            Solution = txtSolution.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

    
}