using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CyberStationManagement.Utils;
using CyberStationManagement.Forms;

namespace CyberStationManagement
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }       

        private void frmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmComputers());
            HighlightButton(btnComputers);
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnComputers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmComputers());
            HighlightButton((Button)sender);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển!", "Thông báo",
               MessageBoxButtons.OK, MessageBoxIcon.Information);
            HighlightButton((Button)sender);
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            HighlightButton((Button)sender);
        }
        private void btnReport_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new Forms.frmReport());
            MessageBox.Show("Chức năng đang phát triển!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            HighlightButton((Button)sender);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Logout();
                new frmLogin().Show();
                this.Close();
            }
        }
        private void OpenChildForm(Form childForm)
        {
            foreach (Control c in pnlContent.Controls)
                c.Dispose();
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        // ── Helper: làm nổi button đang active ──────────────────
        private void HighlightButton(Button active)
        {
            Button[] all = { btnComputers, btnCustomers,
                             btnProducts,  btnReport, btnLogout };

            foreach (var btn in all)
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }

            active.BackColor = Color.FromArgb(55, 138, 221); // xanh dương nổi bật
            active.ForeColor = Color.White;
        }
    }

}
