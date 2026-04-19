using DAL.Interfaces;
using BLL;
using CyberStationManagement.BLL;
using CyberStationManagement.DAL;
using CyberStationManagement.Forms;
using CyberStationManagement.Utils;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberStationManagement
{
    public partial class frmMain : Form
    {
        // ✅ KHỞI TẠO TẬP TRUNG — đổi DAL implementation tại đây là xong
        private readonly ComputerBLL _computerBLL = new ComputerBLL(new ComputerDAL());
        private readonly CustomerBLL _customerBLL = new CustomerBLL(new CustomerDAL());
        private readonly ProductBLL _productBLL = new ProductBLL(new ProductDAL());
        private readonly ReportBLL _reportBLL = new ReportBLL(new ReportDAL());
        private readonly StaffBLL _staffBLL = new StaffBLL(new StaffDAL());
        private readonly MaintenanceBLL _maintenanceBLL = new MaintenanceBLL();

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            if (SessionManager.CurrentUser != null)
                this.Text = $"Quan ly tiem Net — Xin chao: {SessionManager.CurrentUser.FullName}";

            OpenChildForm(new frmComputers(_computerBLL));
            HighlightButton(btnComputers);
        }

        // ================================================================
        // ĐIỀU HƯỚNG SIDEBAR
        // ================================================================
        private void btnComputers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmComputers(_computerBLL));
            HighlightButton((Button)sender);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmCustomers(_customerBLL));
            HighlightButton((Button)sender);
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmProducts(_productBLL));
            HighlightButton((Button)sender);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmReport(_reportBLL));
            HighlightButton((Button)sender);
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmStaff(_staffBLL));
            HighlightButton((Button)sender);
        }

        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmMaintenance(_maintenanceBLL, _computerBLL));
            HighlightButton((Button)sender);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Ban co chac muon dang xuat?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Logout();
                new frmLogin().Show();
                this.Hide();
            }
        }

        // ================================================================
        // HELPER
        // ================================================================
        private void OpenChildForm(Form childForm)
        {
            foreach (Control c in pnlContent.Controls)
            {
                if (c is Form f) { f.Close(); f.Dispose(); }
            }
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightButton(Button active)
        {
            // Lấy tất cả button trong sidebar
            Button[] all = { btnComputers, btnCustomers, btnProducts,
                             btnReport, btnStaff, btnMaintenance, btnLogout };
            foreach (var btn in all)
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            active.BackColor = Color.FromArgb(55, 138, 221);
            active.ForeColor = Color.White;
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void pnlContent_Paint(object sender, PaintEventArgs e) { }
    }
}


